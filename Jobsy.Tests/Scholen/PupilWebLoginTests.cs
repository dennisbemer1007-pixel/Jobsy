using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Web.Auth;
using Jobsy.Web.Hosting;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Jobsy.Tests.Scholen;

public class PupilWebLoginTests : IClassFixture<RoleFunctionalWebAppFactory>
{
    private readonly RoleFunctionalWebAppFactory _api;

    public PupilWebLoginTests(RoleFunctionalWebAppFactory api) => _api = api;

    [Fact]
    public async Task Web_login_with_a_valid_code_sets_the_pupil_cookie()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();

        using var web = new PupilWebFactory(_api.Server.CreateHandler());
        using var client = web.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });

        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["schoolId"] = seed.SchoolId.ToString("D"),
            ["classId"] = seed.ClassId.ToString("D"),
            ["code"] = seed.PlainCode
        });
        var response = await client.PostAsync("/leerling/login", body);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(
            response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found,
            $"expected redirect, got {(int)response.StatusCode} {text}");
        var location = response.Headers.Location?.ToString() ?? "";
        Assert.Contains("/leerling/wereld", location, StringComparison.Ordinal);
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies!, c => c.StartsWith(PupilAuthDefaults.CookieName + "=", StringComparison.Ordinal));
        Assert.Contains(cookies!, c => c.StartsWith(PupilApiSessionCookie.Name + "=", StringComparison.Ordinal));
        var webTicket = CookieValue(cookies!, PupilAuthDefaults.CookieName);
        var apiTicket = CookieValue(cookies!, PupilApiSessionCookie.Name);
        Assert.False(string.IsNullOrWhiteSpace(webTicket));
        Assert.False(string.IsNullOrWhiteSpace(apiTicket));
        Assert.NotEqual(webTicket, apiTicket);
    }

    [Fact]
    public async Task Logged_in_pupil_loads_start_and_progress_across_separate_hosts()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name);
        Assert.False(string.IsNullOrWhiteSpace(apiTicket));

        var wereld = await client.GetAsync("/leerling/wereld");
        var html = await wereld.Content.ReadAsStringAsync();
        Assert.True(wereld.StatusCode == HttpStatusCode.OK, $"wereld returned {(int)wereld.StatusCode} {html[..Math.Min(html.Length, 400)]}");
        Assert.DoesNotContain("/login", wereld.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Kies jouw wereld", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Inloggen bij Lobsy", html, StringComparison.Ordinal);

        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };
        var progress = await GetProgressAsync(api, apiTicket!);
        Assert.Equal(HttpStatusCode.OK, progress.Status);
        Assert.False(progress.Body!.Completed);
        Assert.Equal(60, progress.Body.TotalItems);
    }

    [Fact]
    public async Task Groep78_verder_respects_theme_gate_and_resume()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var verder = await client.GetAsync("/leerling/verder");
        Assert.Equal(HttpStatusCode.Redirect, verder.StatusCode);
        Assert.Contains("/leerling/wereld", verder.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        var resume = await client.GetAsync("/leerling/verder");
        Assert.Equal(HttpStatusCode.Redirect, resume.StatusCode);
        Assert.Contains("/leerling/start", resume.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_wereld_shows_g78_3_question_bank_counts_for_new_pupil()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassWithScoringVersionAsync(PupilG78ScoringVersions.V3);
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var wereld = await client.GetAsync("/leerling/wereld");
        var html = await wereld.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, wereld.StatusCode);
        Assert.Contains("Samen zijn dat 80 vragen", html, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(4, CountOccurrences(html, "20 vragen"));
        Assert.Contains("Ongeveer 45 tot 60 minuten", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Samen zijn dat 60 vragen", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Groep78_wereld_shows_g78_2_question_bank_counts_when_session_pinned()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassWithScoringVersionAsync(PupilG78ScoringVersions.V2);
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var wereld = await client.GetAsync("/leerling/wereld");
        var html = await wereld.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, wereld.StatusCode);
        Assert.Contains("Samen zijn dat 60 vragen", html, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(4, CountOccurrences(html, "15 vragen"));
        Assert.Contains("Ongeveer 30 minuten", html, StringComparison.Ordinal);
        Assert.DoesNotContain("80 vragen", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_wereld_hides_stray_theme_until_explicit_choice()
    {
        await EnableSchoolsAsync();
        var seed = await SeedStrayThemeProgressAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var wereld = await client.GetAsync("/leerling/wereld");
        var html = await wereld.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, wereld.StatusCode);
        Assert.DoesNotContain("class=\"wcard sel", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Gekozen", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_without_theme_gets_redirected_from_reis_to_wereld()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Contains("/leerling/wereld", login.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var reis = await client.GetAsync("/leerling/reis");
        Assert.Equal(HttpStatusCode.Redirect, reis.StatusCode);
        Assert.Contains("/leerling/wereld", reis.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_with_theme_start_begin_links_to_reis()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.Eilandtuin),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        var start = await client.GetAsync("/leerling/start");
        var html = await start.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, start.StatusCode);
        Assert.Contains("href=\"/leerling/reis\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_with_theme_can_load_reis()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.Eilandtuin),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        var reis = await client.GetAsync("/leerling/reis");
        var html = await reis.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, reis.StatusCode);
        Assert.DoesNotContain("/leerling/wereld", reis.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        Assert.DoesNotContain("Inloggen bij Lobsy", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pupil_can_pause_and_resume_the_same_question()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        var theme = await api.SendAsync(themeReq);
        Assert.Equal(HttpStatusCode.OK, theme.StatusCode);
        var first = await GetProgressAsync(api, apiTicket);
        Assert.Equal(HttpStatusCode.OK, first.Status);
        var itemId = first.Body!.CurrentItemId;
        Assert.False(string.IsNullOrWhiteSpace(itemId));

        var saved = await PutAnswerAsync(api, apiTicket, itemId!, 3);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);

        var stop = await client.PostAsync("/leerling/pauze", new FormUrlEncodedContent([]));
        Assert.Equal(HttpStatusCode.Redirect, stop.StatusCode);
        Assert.Contains("/leerling/stop", stop.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var again = await PostLoginAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, again.StatusCode);
        Assert.Contains("/leerling/reis", again.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        var resumedTicket = CookieValue(again.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var resumed = await GetProgressAsync(api, resumedTicket);
        Assert.Equal(HttpStatusCode.OK, resumed.Status);
        Assert.Equal(1, resumed.Body!.AnsweredCount);
        Assert.Equal(3, resumed.Body.Answers[itemId!]);

        var reis = await client.GetAsync("/leerling/reis");
        var reisHtml = await reis.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, reis.StatusCode);
        Assert.DoesNotContain("/login", reis.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Inloggen bij Lobsy", reisHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Pauze_survives_stale_header_antiforgery_after_web_reis_answer_save()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebRealAntiforgeryFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginWithPageAntiforgeryAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        var first = await GetProgressAsync(api, apiTicket);
        Assert.Equal(HttpStatusCode.OK, first.Status);
        var itemId = first.Body!.CurrentItemId;
        Assert.False(string.IsNullOrWhiteSpace(itemId));

        var reis = await client.GetAsync("/leerling/reis");
        var html = await reis.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, reis.StatusCode);
        var tokenField = ExtractFormFieldName(html, "hidden")!;
        var stalePauseToken = ExtractHiddenInput(html, tokenField)!;
        var pauseFields = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [tokenField] = stalePauseToken,
        };
        foreach (var name in new[] { "g78", "theme", "jn", "ja", "jt", "jc" })
        {
            var value = ExtractHiddenInput(html, name);
            if (!string.IsNullOrEmpty(value))
            {
                pauseFields[name] = value;
            }
        }

        var saved = await PutAnswerAsync(api, apiTicket, itemId!, 3);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        // Sync the web cookie jar with the API session ticket before pausing.
        var refreshReis = await client.GetAsync("/leerling/reis");
        Assert.Equal(HttpStatusCode.OK, refreshReis.StatusCode);

        var pause = await client.PostAsync(
            "/leerling/pauze",
            new FormUrlEncodedContent(pauseFields));
        Assert.Equal(HttpStatusCode.Redirect, pause.StatusCode);
        Assert.Contains("/leerling/stop", pause.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        var stopLocation = pause.Headers.Location?.ToString() ?? "";
        Assert.Contains("done=1", stopLocation, StringComparison.Ordinal);
        Assert.Contains("ja=1", stopLocation, StringComparison.Ordinal);

        var stop = await client.GetAsync(pause.Headers.Location!);
        var stopHtml = await stop.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, stop.StatusCode);
        Assert.Contains("data-testid=\"leerling-stop-pause\"", stopHtml, StringComparison.Ordinal);
        Assert.Contains("Goed gedaan", stopHtml, StringComparison.Ordinal);
        Assert.Contains("1 van 60", stopHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("ll-g78-coach-mobile", stopHtml, StringComparison.Ordinal);

        var relogin = await PostLoginWithPageAntiforgeryAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, relogin.StatusCode);
        Assert.Contains("/leerling/reis", relogin.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        var resumedTicket = CookieValue(relogin.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        await client.GetAsync(relogin.Headers.Location!);
        var after = await GetProgressAsync(api, resumedTicket);
        Assert.Equal(HttpStatusCode.OK, after.Status);
        Assert.Equal(1, after.Body!.AnsweredCount);
        Assert.NotEqual(itemId, after.Body.CurrentItemId);
        var resumed = await client.GetAsync("/leerling/reis");
        Assert.Equal(HttpStatusCode.OK, resumed.StatusCode);
        var resumedHtml = await resumed.Content.ReadAsStringAsync();
        Assert.Equal(after.Body.CurrentItemId, ExtractHiddenInput(resumedHtml, "ItemId"));
    }

    [Fact]
    public async Task Pupil_cookie_challenge_with_a_leftover_api_ticket_shows_expired()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        using var web = new PupilWebFactory(_api.Server.CreateHandler());
        using var client = web.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name);
        Assert.False(string.IsNullOrWhiteSpace(apiTicket));

        var stale = new HttpRequestMessage(HttpMethod.Get, "/leerling/start");
        stale.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        stale.Headers.Accept.ParseAdd("text/html");
        var expired = await client.SendAsync(stale);
        Assert.Equal(HttpStatusCode.Redirect, expired.StatusCode);
        Assert.Contains("error=expired", expired.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        Assert.Equal("no-store", expired.Headers.CacheControl?.ToString());
        Assert.True(expired.Headers.TryGetValues("Set-Cookie", out var cleared));
        Assert.Contains(cleared!, c => c.StartsWith(PupilApiSessionCookie.Name + "=", StringComparison.Ordinal));

        var first = new HttpRequestMessage(HttpMethod.Get, "/leerling/start");
        first.Headers.Accept.ParseAdd("text/html");
        var fresh = await client.SendAsync(first);
        var location = fresh.Headers.Location?.ToString() ?? "";
        Assert.Equal(HttpStatusCode.Redirect, fresh.StatusCode);
        Assert.Contains("/leerling", location, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("error=expired", location, StringComparison.Ordinal);
        Assert.DoesNotContain("/login", location, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Pupil_reis_keepalive_get_refreshes_session_without_expired_redirect()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        await SetJourneyThemeAsync(api, apiTicket, PupilJourneyTheme.ZeeExpeditie);

        var keepalive = new HttpRequestMessage(HttpMethod.Get, "/leerling/reis?_=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        keepalive.Headers.TryAddWithoutValidation("Accept", "text/html");
        keepalive.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
        var pulse = await client.SendAsync(keepalive);
        Assert.Equal(HttpStatusCode.OK, pulse.StatusCode);
        Assert.Equal("no-store", pulse.Headers.CacheControl?.ToString());
        Assert.DoesNotContain("error=expired", pulse.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Stale_api_ticket_with_valid_web_cookie_shows_session_lost_without_expired_redirect()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        using var web = new PupilWebFactory(_api.Server.CreateHandler());
        using var client = web.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");

        var login = await PostLoginAsync(client, seed);
        var webTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilAuthDefaults.CookieName);
        Assert.False(string.IsNullOrWhiteSpace(webTicket));

        var broken = new HttpRequestMessage(HttpMethod.Get, "/leerling/reis");
        broken.Headers.TryAddWithoutValidation(
            "Cookie",
            PupilAuthDefaults.CookieName + "=" + webTicket + "; "
            + PupilApiSessionCookie.Name + "=not-a-valid-api-ticket");
        broken.Headers.Accept.ParseAdd("text/html");
        var reis = await client.SendAsync(broken);
        Assert.Equal(HttpStatusCode.Redirect, reis.StatusCode);
        var location = reis.Headers.Location?.ToString() ?? "";
        Assert.Contains("error=expired", location, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("/leerling", location, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("/login", location, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Pupil_web_and_api_idle_timeout_both_thirty_minutes()
    {
        Assert.Equal(TimeSpan.FromMinutes(30), PupilAuthDefaults.IdleTimeout);
        Assert.Equal(TimeSpan.FromMinutes(120), PupilAuthDefaults.AbsoluteTimeout);
    }

    [Fact]
    public async Task Groep78_island_through_vuurtoren_q35_progress_and_reis_never_save_failed()
    {
        await EnableSchoolsAsync();
        var seed = await SeedGroep78AtIslandGateAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        var login = await PostLoginAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var eiland = await client.GetAsync("/leerling/eiland");
        var eilandHtml = await eiland.Content.ReadAsStringAsync();
        var tokenField = ExtractFormFieldName(eilandHtml, "hidden")!;
        var token = ExtractHiddenInput(eilandHtml, tokenField)!;
        Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync(
            "/leerling/eiland/save",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["Likes"] = "sport",
                ["Dislikes"] = "rekenen",
            }))).StatusCode);

        var answeredViaWeb = 0;
        for (var step = 0; step < 10; step++)
        {
            var reis = await client.GetAsync("/leerling/reis");
            var reisHtml = await reis.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.OK, reis.StatusCode);
            Assert.DoesNotContain("Niet bewaard — probeer opnieuw", reisHtml, StringComparison.Ordinal);
            if (reisHtml.Contains("data-testid=\"leerling-reis-klaar\"", StringComparison.Ordinal))
            {
                break;
            }

            var reisTokenField = ExtractFormFieldName(reisHtml, "hidden")!;
            var reisToken = ExtractHiddenInput(reisHtml, reisTokenField)!;
            var itemId = ExtractHiddenInput(reisHtml, "ItemId")!;
            Assert.False(string.IsNullOrWhiteSpace(itemId));

            var save = await PostWebReisAnswerAsync(client, reisTokenField, reisToken, itemId, 4);
            Assert.Equal(HttpStatusCode.OK, save.StatusCode);
            answeredViaWeb++;
            if (answeredViaWeb >= 5)
            {
                break;
            }
        }

        Assert.True(answeredViaWeb >= 5, "expected at least five vuurtoren answers after island");
        var finalReis = await client.GetAsync("/leerling/reis");
        var finalHtml = await finalReis.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, finalReis.StatusCode);
        Assert.DoesNotContain("Niet bewaard — probeer opnieuw", finalHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_paspoort_before_journey_done_shows_friendly_page_not_500()
    {
        await EnableSchoolsAsync();
        var seed = await SeedGroep78AtIslandGateAsync();
        using var web = new PupilWebFactory(_api.Server.CreateHandler(), new PassportV2SchoolsOnFlags());
        using var client = HtmlClient(web);
        Assert.Equal(HttpStatusCode.Redirect, (await PostLoginAsync(client, seed)).StatusCode);

        var paspoort = await client.GetAsync("/leerling/paspoort");
        var html = await paspoort.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, paspoort.StatusCode);
        Assert.Contains("leerling-paspoort-incomplete", html, StringComparison.Ordinal);
        Assert.DoesNotContain("LB-BKH9", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_web_eiland_save_then_json_answer_after_island_does_not_session_lost()
    {
        await EnableSchoolsAsync();
        var seed = await SeedGroep78AtIslandGateAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var eiland = await client.GetAsync("/leerling/eiland");
        var eilandHtml = await eiland.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, eiland.StatusCode);
        var tokenField = ExtractFormFieldName(eilandHtml, "hidden")!;
        var token = ExtractHiddenInput(eilandHtml, tokenField)!;

        var saveIsland = await client.PostAsync(
            "/leerling/eiland/save",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["Likes"] = "sport",
                ["Dislikes"] = "rekenen",
            }));
        Assert.Equal(HttpStatusCode.Redirect, saveIsland.StatusCode);
        Assert.Contains("/leerling/reis", saveIsland.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var reisAfter = await client.GetAsync("/leerling/reis");
        var reisHtml = await reisAfter.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, reisAfter.StatusCode);
        Assert.DoesNotContain("sessie is verlopen", reisHtml, StringComparison.OrdinalIgnoreCase);

        tokenField = ExtractFormFieldName(reisHtml, "hidden")!;
        token = ExtractHiddenInput(reisHtml, tokenField)!;
        var itemId = ExtractHiddenInput(reisHtml, "ItemId")!;
        Assert.False(string.IsNullOrWhiteSpace(itemId));

        var saveAnswer = await PostWebReisAnswerAsync(client, tokenField, token, itemId, 4);
        Assert.Equal(HttpStatusCode.OK, saveAnswer.StatusCode);

        var pulse = await client.GetAsync("/leerling/reis?_=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.Equal(HttpStatusCode.OK, pulse.StatusCode);
        var pulseHtml = await pulse.Content.ReadAsStringAsync();
        Assert.DoesNotContain("sessie is verlopen", pulseHtml, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logged_in_pupil_downloads_the_story_pdf()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        await FinishJourneyAsync(api, apiTicket);

        var pdf = await client.GetAsync("/leerling/pdf");
        var bytes = await pdf.Content.ReadAsByteArrayAsync();
        Assert.True(pdf.StatusCode == HttpStatusCode.OK, $"pdf returned {(int)pdf.StatusCode}");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.True(bytes.Length > 4 && bytes[0] == (byte)'%' && bytes[1] == (byte)'P' && bytes[2] == (byte)'D' && bytes[3] == (byte)'F');
        Assert.DoesNotContain("/login", pdf.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Reis_answer_form_post_advances_to_next_question()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        var firstItem = (await GetProgressAsync(api, apiTicket)).Body!.CurrentItemId;
        Assert.False(string.IsNullOrWhiteSpace(firstItem));

        var reisGet = await client.GetAsync("/leerling/reis");
        var html = await reisGet.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, reisGet.StatusCode);
        Assert.Contains("ll-answers-form", html, StringComparison.Ordinal);
        Assert.Contains("name=\"ItemId\"", html, StringComparison.Ordinal);
        var artifactDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "artifacts", "scholen-ssr-final-qa");
        Directory.CreateDirectory(artifactDir);
        await File.WriteAllTextAsync(Path.Combine(artifactDir, "reis-sample.html"), html);
        var tokenField = ExtractFormFieldName(html, "hidden");
        Assert.False(string.IsNullOrWhiteSpace(tokenField));
        var token = ExtractHiddenInput(html, tokenField!)
                    ?? ExtractHiddenInputReversed(html, tokenField!);
        Assert.False(string.IsNullOrWhiteSpace(token));

        var post = await client.PostAsync(
            "/leerling/reis/answer",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField!] = token!,
                ["ItemId"] = firstItem!,
                ["Value"] = "3"
            }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        Assert.Contains("/leerling/reis", post.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);
        Assert.DoesNotContain("error=save", post.Headers.Location?.ToString() ?? "", StringComparison.Ordinal);

        var reisGet2 = await client.GetAsync("/leerling/reis");
        var html2 = await reisGet2.Content.ReadAsStringAsync();
        var token2 = ExtractHiddenInput(html2, tokenField!)
                    ?? ExtractHiddenInputReversed(html2, tokenField!);
        var secondItem = ExtractHiddenInput(html2, "ItemId");
        Assert.False(string.IsNullOrWhiteSpace(token2));
        Assert.False(string.IsNullOrWhiteSpace(secondItem));
        var jsonReq = new HttpRequestMessage(HttpMethod.Post, "/leerling/reis/answer")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField!] = token2!,
                ["ItemId"] = secondItem!,
                ["Value"] = "4"
            })
        };
        jsonReq.Headers.TryAddWithoutValidation("Accept", "application/json");
        jsonReq.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
        var jsonPost = await client.SendAsync(jsonReq);
        Assert.Equal(HttpStatusCode.OK, jsonPost.StatusCode);
        var jsonBody = await jsonPost.Content.ReadFromJsonAsync<PupilReisAnswerSaveJson>(
            JobsyApiClient.ApiJson);
        Assert.NotNull(jsonBody);
        Assert.True(jsonBody!.Ok);
        Assert.False(string.IsNullOrWhiteSpace(jsonBody.RedirectPath));
        Assert.False(string.IsNullOrWhiteSpace(jsonBody.AntiforgeryToken));

        var progress = await GetProgressAsync(api, apiTicket);
        Assert.Equal(2, progress.Body!.AnsweredCount);
        Assert.NotEqual(firstItem, progress.Body.CurrentItemId);
        Assert.NotEqual(secondItem, progress.Body.CurrentItemId);
    }

    private static string? ExtractFormFieldName(string html, string type)
    {
        var marker = $"type=\"{type}\" name=\"";
        var idx = html.IndexOf(marker, StringComparison.Ordinal);
        if (idx < 0)
        {
            return null;
        }

        idx += marker.Length;
        var end = html.IndexOf('"', idx);
        return end < 0 ? null : html[idx..end];
    }

    private static string? ExtractHiddenInput(string html, string name)
    {
        var marker = $"name=\"{name}\" value=\"";
        var idx = html.IndexOf(marker, StringComparison.Ordinal);
        if (idx < 0)
        {
            return null;
        }

        idx += marker.Length;
        var end = html.IndexOf('"', idx);
        return end < 0 ? null : html[idx..end];
    }

    private static string? ExtractHiddenInputReversed(string html, string name)
    {
        var nameMarker = $"name=\"{name}\"";
        var idx = html.IndexOf(nameMarker, StringComparison.Ordinal);
        if (idx < 0)
        {
            return null;
        }

        var windowStart = Math.Max(0, idx - 120);
        var chunk = html[windowStart..idx];
        var valIdx = chunk.LastIndexOf("value=\"", StringComparison.Ordinal);
        if (valIdx < 0)
        {
            return null;
        }

        valIdx += windowStart + "value=\"".Length;
        var end = html.IndexOf('"', valIdx);
        return end < 0 ? null : html[valIdx..end];
    }

    private static HttpClient HtmlClient(WebWebApplicationFactory web)
    {
        var client = web.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");
        return client;
    }

    private static Task<HttpResponseMessage> PostLoginAsync(HttpClient client, Seed seed)
        => client.PostAsync("/leerling/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["schoolId"] = seed.SchoolId.ToString("D"),
            ["classId"] = seed.ClassId.ToString("D"),
            ["code"] = seed.PlainCode
        }));

    private static async Task<HttpResponseMessage> PostLoginWithPageAntiforgeryAsync(HttpClient client, Seed seed)
    {
        var page = await client.GetAsync(
            $"/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}");
        var html = await page.Content.ReadAsStringAsync();
        var field = ExtractFormFieldName(html, "hidden")!;
        var token = ExtractHiddenInput(html, field)!;
        return await client.PostAsync("/leerling/login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [field] = token,
            ["schoolId"] = seed.SchoolId.ToString("D"),
            ["classId"] = seed.ClassId.ToString("D"),
            ["code"] = seed.PlainCode
        }));
    }

    private static string? CookieValue(IEnumerable<string> setCookies, string name)
    {
        foreach (var header in setCookies)
        {
            var pair = header.Split(';', 2)[0].Trim();
            var eq = pair.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }

            if (string.Equals(pair[..eq].Trim(), name, StringComparison.Ordinal))
            {
                return pair[(eq + 1)..].Trim();
            }
        }

        return null;
    }

    private static async Task<(HttpStatusCode Status, PupilProgressStateDto? Body)> GetProgressAsync(
        HttpClient api,
        string apiTicket)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/pupil/progress");
        request.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        var response = await api.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            return (response.StatusCode, null);
        }

        var body = await response.Content.ReadFromJsonAsync<PupilProgressStateDto>(JobsyApiClient.ApiJson);
        return (response.StatusCode, body);
    }

    private static Task<HttpResponseMessage> PostWebReisAnswerAsync(
        HttpClient client,
        string tokenField,
        string token,
        string itemId,
        int value)
    {
        var jsonReq = new HttpRequestMessage(HttpMethod.Post, "/leerling/reis/answer")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["ItemId"] = itemId,
                ["Value"] = value.ToString(CultureInfo.InvariantCulture)
            })
        };
        jsonReq.Headers.TryAddWithoutValidation("Accept", "application/json");
        jsonReq.Headers.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
        return client.SendAsync(jsonReq);
    }

    private static async Task<HttpResponseMessage> PutAnswerAsync(
        HttpClient api,
        string apiTicket,
        string itemId,
        int value)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Put,
            "/api/pupil/progress/answers/" + Uri.EscapeDataString(itemId))
        {
            Content = JsonContent.Create(new PupilAnswerRequest(value), options: JobsyApiClient.ApiJson)
        };
        request.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        return await api.SendAsync(request);
    }

    private static async Task FinishJourneyAsync(HttpClient api, string apiTicket)
    {
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(
                new PupilJourneyThemeRequest(PupilJourneyTheme.ZeeExpeditie),
                options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);

        for (var step = 0; step < 80; step++)
        {
            var progress = await GetProgressAsync(api, apiTicket);
            Assert.Equal(HttpStatusCode.OK, progress.Status);
            if (progress.Body!.Completed)
            {
                return;
            }

            if (progress.Body.NeedsIsland || progress.Body.NextStep == "island")
            {
                var chips = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/chips")
                {
                    Content = JsonContent.Create(
                        new PupilChipsRequest(["sport"], ["rekenen"], null, null),
                        options: JobsyApiClient.ApiJson)
                };
                chips.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
                var savedChips = await api.SendAsync(chips);
                Assert.Equal(HttpStatusCode.OK, savedChips.StatusCode);
                continue;
            }

            if (string.Equals(progress.Body.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(progress.Body.NextPuzzleKey))
            {
                var puzzle = new HttpRequestMessage(
                    HttpMethod.Put,
                    "/api/pupil/progress/puzzles/" + Uri.EscapeDataString(progress.Body.NextPuzzleKey))
                {
                    Content = JsonContent.Create(new PupilPuzzleRequest("done"), options: JobsyApiClient.ApiJson)
                };
                puzzle.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
                var savedPuzzle = await api.SendAsync(puzzle);
                Assert.Equal(HttpStatusCode.OK, savedPuzzle.StatusCode);
                continue;
            }

            if (string.Equals(progress.Body.NextStep, "vakken", StringComparison.OrdinalIgnoreCase))
            {
                var inputs = PupilVakScores.AllSubjectKeys
                    .Select(k => new PupilVakScoreInput(k, 4, 4))
                    .ToList();
                var vakken = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/vakscores")
                {
                    Content = JsonContent.Create(new PupilVakScoresRequest(inputs), options: JobsyApiClient.ApiJson)
                };
                vakken.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
                var savedVakken = await api.SendAsync(vakken);
                Assert.Equal(HttpStatusCode.OK, savedVakken.StatusCode);
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.Body.CurrentItemId));
            var saved = await PutAnswerAsync(api, apiTicket, progress.Body.CurrentItemId!, 3);
            Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        }

        Assert.Fail("Pupil journey did not finish.");
    }

    private async Task EnableSchoolsAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            db.PlatformFeatureSettings.Add(new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
                SchoolsEnabled = true,
                PupilPassportV2Enabled = true
            });
        }
        else
        {
            row.SchoolsEnabled = true;
            row.PupilPassportV2Enabled = true;
        }

        await db.SaveChangesAsync();
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }

    [Fact]
    public async Task Groep78_full_journey_alternating_two_web_instances_never_save_failed()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        var sharedKeys = Path.Combine(Path.GetTempPath(), "jobsy-dp-dual-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(sharedKeys);

        await using var webA = new PupilWebFactory(apiHandler, sharedDataProtectionKeysPath: sharedKeys);
        await using var webB = new PupilWebFactory(apiHandler, sharedDataProtectionKeysPath: sharedKeys);

        using var bootstrap = webA.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false
        });
        var login = await PostLoginAsync(bootstrap, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        Assert.True(login.Headers.TryGetValues("Set-Cookie", out var setCookies));

        var cookieHandler = new LoadBalancedCookieHandler(
            new AlternatingWebHandler(webA.Server.CreateHandler(), webB.Server.CreateHandler()),
            setCookies);
        using var client = new HttpClient(cookieHandler, disposeHandler: true)
        {
            BaseAddress = new Uri("http://localhost/")
        };
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html");

        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };
        var apiTicket = CookieValue(setCookies, PupilApiSessionCookie.Name)!;
        await SetJourneyThemeAsync(api, apiTicket, PupilJourneyTheme.ZeeExpeditie);

        for (var step = 0; step < 160; step++)
        {
            var progress = await GetProgressAsync(api, apiTicket);
            Assert.Equal(HttpStatusCode.OK, progress.Status);
            if (progress.Body!.Completed || string.Equals(progress.Body.NextStep, "done", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.Equals(progress.Body.NextStep, "vakken", StringComparison.OrdinalIgnoreCase))
            {
                await CompleteVakkenViaWebAsync(client);
                break;
            }

            if (progress.Body.NeedsIsland || progress.Body.NextStep == "island")
            {
                await SaveChipsViaWebAsync(client);
                continue;
            }

            if (string.Equals(progress.Body.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(progress.Body.NextPuzzleKey))
            {
                await SavePuzzleViaWebAsync(client, progress.Body.NextPuzzleKey!);
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.Body.CurrentItemId));
            var reisGet = await client.GetAsync("/leerling/reis");
            var html = await reisGet.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.OK, reisGet.StatusCode);
            Assert.DoesNotContain("Niet bewaard — probeer opnieuw", html, StringComparison.Ordinal);
            await AssertWebReisAnswerOkAsync(client, progress.Body.CurrentItemId!);
        }

        var klaar = await client.GetAsync("/leerling/reis");
        var klaarHtml = await klaar.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Niet bewaard — probeer opnieuw", klaarHtml, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-reis-klaar\"", klaarHtml, StringComparison.Ordinal);

        var paspoort = await client.GetAsync("/leerling/paspoort");
        var paspoortHtml = await paspoort.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, paspoort.StatusCode);
        Assert.DoesNotContain("Niet bewaard", paspoortHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Groep78_full_journey_web_json_answers_and_reis_get_never_return_500()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        await SetJourneyThemeAsync(api, apiTicket, PupilJourneyTheme.ZeeExpeditie);

        await RunGroep78WebJsonJourneyToKlaarAsync(client, api, apiTicket, assertSchatgrot9026: true);
    }

    [Fact]
    public async Task Groep78_parallel_answer_save_at_schatgrot_9026_and_reis_get_never_return_500()
    {
        await EnableSchoolsAsync();
        var seed = await SeedGroep78AtSchatgrot9026Async();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;

        var (beforeRace, beforeHtml) = await GetReisPageAsync(client);
        Assert.NotEqual(HttpStatusCode.InternalServerError, beforeRace.StatusCode);
        Assert.Equal(HttpStatusCode.OK, beforeRace.StatusCode);
        Assert.Contains("9026", beforeHtml, StringComparison.Ordinal);

        async Task<HttpResponseMessage> Save9026Async(int value)
        {
            var req = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/answers/9026")
            {
                Content = JsonContent.Create(new PupilAnswerRequest(value), options: JobsyApiClient.ApiJson)
            };
            req.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
            return await api.SendAsync(req);
        }

        var apiResults = await Task.WhenAll(
            Save9026Async(3),
            Save9026Async(3),
            Save9026Async(4),
            Save9026Async(3));
        Assert.All(apiResults, r => Assert.NotEqual(HttpStatusCode.InternalServerError, r.StatusCode));

        var progress = await GetProgressAsync(api, apiTicket);
        Assert.Equal(HttpStatusCode.OK, progress.Status);
        Assert.False(string.IsNullOrWhiteSpace(progress.Body!.CurrentItemId));

        var (reisGet, reisHtml) = await GetReisPageAsync(client);
        Assert.NotEqual(HttpStatusCode.InternalServerError, reisGet.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reisGet.StatusCode);
        Assert.Contains(progress.Body.CurrentItemId!, reisHtml, StringComparison.Ordinal);

        var tokenField = ExtractFormFieldName(reisHtml, "hidden")!;
        var token = ExtractHiddenInput(reisHtml, tokenField)!;
        var parallelWeb = Enumerable.Range(0, 4)
            .Select(_ => PostWebReisAnswerAsync(client, tokenField, token, "9026", 4))
            .ToArray();
        var webResults = await Task.WhenAll(parallelWeb);
        Assert.All(webResults, r => Assert.NotEqual(HttpStatusCode.InternalServerError, r.StatusCode));

        var afterGet = await client.GetAsync("/leerling/reis");
        Assert.NotEqual(HttpStatusCode.InternalServerError, afterGet.StatusCode);
    }

    [Fact]
    public async Task Groep78_web_json_journey_with_pause_and_prev_through_klaar_without_500()
    {
        await EnableSchoolsAsync();
        var seed = await SeedOpenClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);
        using var api = new HttpClient(apiHandler, disposeHandler: false) { BaseAddress = new Uri("http://localhost/") };

        var login = await PostLoginAsync(client, seed);
        var apiTicket = CookieValue(login.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
        await SetJourneyThemeAsync(api, apiTicket, PupilJourneyTheme.ZeeExpeditie);

        var answersViaWeb = 0;
        var pauseDone = false;
        var prevDone = false;

        for (var step = 0; step < 160; step++)
        {
            var progress = await GetProgressAsync(api, apiTicket);
            Assert.Equal(HttpStatusCode.OK, progress.Status);
            if (progress.Body!.Completed || string.Equals(progress.Body.NextStep, "done", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.Equals(progress.Body.NextStep, "vakken", StringComparison.OrdinalIgnoreCase))
            {
                await CompleteVakkenViaWebAsync(client);
                break;
            }

            if (progress.Body.G78V3PendingOffer
                || string.Equals(progress.Body.NextStep, PupilG78V3SessionFlow.NextStepOffer, StringComparison.OrdinalIgnoreCase))
            {
                await DeclineG78V3ReviewOfferViaWebAsync(client);
                continue;
            }

            if (progress.Body.NeedsIsland || progress.Body.NextStep == "island")
            {
                await SaveChipsViaWebAsync(client);
                continue;
            }

            if (string.Equals(progress.Body.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(progress.Body.NextPuzzleKey))
            {
                await SavePuzzleViaWebAsync(client, progress.Body.NextPuzzleKey!);
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.Body.CurrentItemId));

            if (answersViaWeb == 5 && !pauseDone)
            {
                var pauseForm = await client.GetAsync("/leerling/reis");
                var pauseHtml = await pauseForm.Content.ReadAsStringAsync();
                var pauseField = ExtractFormFieldName(pauseHtml, "hidden")!;
                var pauseToken = ExtractHiddenInput(pauseHtml, pauseField)!;
                var pause = await client.PostAsync(
                    "/leerling/pauze",
                    new FormUrlEncodedContent(new Dictionary<string, string> { [pauseField] = pauseToken }));
                Assert.Equal(HttpStatusCode.Redirect, pause.StatusCode);
                var relogin = await PostLoginAsync(client, seed);
                Assert.Equal(HttpStatusCode.Redirect, relogin.StatusCode);
                apiTicket = CookieValue(relogin.Headers.GetValues("Set-Cookie"), PupilApiSessionCookie.Name)!;
                pauseDone = true;
                continue;
            }

            if (answersViaWeb == 11 && !prevDone)
            {
                var prevGet = await client.GetAsync("/leerling/reis?prev=1");
                Assert.NotEqual(HttpStatusCode.InternalServerError, prevGet.StatusCode);
                Assert.Equal(HttpStatusCode.OK, prevGet.StatusCode);
                var prevHtml = await prevGet.Content.ReadAsStringAsync();
                var prevField = ExtractFormFieldName(prevHtml, "hidden")!;
                var prevToken = ExtractHiddenInput(prevHtml, prevField)!;
                var prevItem = ExtractHiddenInput(prevHtml, "ItemId")!;
                var prevSave = await PostWebReisAnswerAsync(client, prevField, prevToken, prevItem, 5);
                Assert.Equal(HttpStatusCode.OK, prevSave.StatusCode);
                prevDone = true;
                answersViaWeb++;
                continue;
            }

            if (string.Equals(progress.Body.CurrentItemId, "9026", StringComparison.Ordinal))
            {
                var (schatgrot, schatHtml) = await GetReisPageAsync(client);
                Assert.NotEqual(HttpStatusCode.InternalServerError, schatgrot.StatusCode);
                Assert.Equal(HttpStatusCode.OK, schatgrot.StatusCode);
                Assert.Contains("9026", schatHtml, StringComparison.Ordinal);
                Assert.Contains("Schatgrot", schatHtml, StringComparison.OrdinalIgnoreCase);
            }

            await AssertWebReisAnswerOkAsync(client, progress.Body.CurrentItemId!);
            answersViaWeb++;
        }

        await AssertGroep78KlaarReisAsync(client, api, apiTicket);
    }

    private static async Task RunGroep78WebJsonJourneyToKlaarAsync(
        HttpClient client,
        HttpClient api,
        string apiTicket,
        bool assertSchatgrot9026 = false)
    {
        for (var step = 0; step < 160; step++)
        {
            var progress = await GetProgressAsync(api, apiTicket);
            Assert.Equal(HttpStatusCode.OK, progress.Status);
            if (progress.Body!.Completed || string.Equals(progress.Body.NextStep, "done", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.Equals(progress.Body.NextStep, "vakken", StringComparison.OrdinalIgnoreCase))
            {
                await CompleteVakkenViaWebAsync(client);
                break;
            }

            if (progress.Body.G78V3PendingOffer
                || string.Equals(progress.Body.NextStep, PupilG78V3SessionFlow.NextStepOffer, StringComparison.OrdinalIgnoreCase))
            {
                await DeclineG78V3ReviewOfferViaWebAsync(client);
                continue;
            }

            if (progress.Body.NeedsIsland || progress.Body.NextStep == "island")
            {
                await SaveChipsViaWebAsync(client);
                continue;
            }

            if (string.Equals(progress.Body.NextStep, "puzzle", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(progress.Body.NextPuzzleKey))
            {
                await SavePuzzleViaWebAsync(client, progress.Body.NextPuzzleKey!);
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.Body.CurrentItemId));

            if (assertSchatgrot9026 && string.Equals(progress.Body.CurrentItemId, "9026", StringComparison.Ordinal))
            {
                var (schatgrot, schatHtml) = await GetReisPageAsync(client);
                Assert.NotEqual(HttpStatusCode.InternalServerError, schatgrot.StatusCode);
                Assert.Equal(HttpStatusCode.OK, schatgrot.StatusCode);
                Assert.Contains("9026", schatHtml, StringComparison.Ordinal);
                Assert.Contains("Schatgrot", schatHtml, StringComparison.OrdinalIgnoreCase);
            }

            await AssertWebReisAnswerOkAsync(client, progress.Body.CurrentItemId!);
        }

        await AssertGroep78KlaarReisAsync(client, api, apiTicket);
    }

    private static async Task AssertGroep78KlaarReisAsync(HttpClient client, HttpClient api, string apiTicket)
    {
        var finalProgress = await GetProgressAsync(api, apiTicket);
        Assert.True(
            finalProgress.Body!.Completed
            || string.Equals(finalProgress.Body.NextStep, "done", StringComparison.OrdinalIgnoreCase),
            "Expected journey completed through vakken.");

        if (finalProgress.Body.G78V3PendingOffer
            || string.Equals(finalProgress.Body.NextStep, PupilG78V3SessionFlow.NextStepOffer, StringComparison.OrdinalIgnoreCase))
        {
            await DeclineG78V3ReviewOfferViaWebAsync(client);
        }

        var (klaar, klaarHtml) = await GetReisPageAsync(client);
        Assert.NotEqual(HttpStatusCode.InternalServerError, klaar.StatusCode);
        if (klaarHtml.Contains("data-testid=\"leerling-reis-klaar\"", StringComparison.Ordinal))
        {
            Assert.Equal(HttpStatusCode.OK, klaar.StatusCode);
            return;
        }

        var resultPage = await client.GetAsync("/leerling/dit-ben-jij");
        Assert.NotEqual(HttpStatusCode.InternalServerError, resultPage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resultPage.StatusCode);
    }

    private static async Task<(HttpResponseMessage Response, string Html)> GetReisPageAsync(
        HttpClient client,
        string? query = null)
    {
        var path = string.IsNullOrEmpty(query) ? "/leerling/reis" : "/leerling/reis?" + query;
        var response = await client.GetAsync(path);
        for (var hop = 0; hop < 4 && response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found; hop++)
        {
            var location = response.Headers.Location?.ToString();
            if (string.IsNullOrEmpty(location)
                || !location.StartsWith("/leerling/", StringComparison.Ordinal))
            {
                break;
            }

            response = await client.GetAsync(location);
        }

        var html = await response.Content.ReadAsStringAsync();
        return (response, html);
    }

    private static async Task DeclineG78V3ReviewOfferViaWebAsync(HttpClient client)
    {
        var (page, html) = await GetReisPageAsync(client);
        Assert.NotEqual(HttpStatusCode.InternalServerError, page.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var tokenField = ExtractFormFieldName(html, "hidden")!;
        var token = ExtractHiddenInput(html, tokenField)!;
        var decline = await client.PostAsync(
            PupilLeerlingJourneyEndpoints.G78V3ReviewOfferPath,
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["accept"] = "0",
            }));
        Assert.True(decline.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);
    }

    private static async Task AssertWebReisAnswerOkAsync(HttpClient client, string itemId)
    {
        var (reisGet, html) = await GetReisPageAsync(client);
        Assert.NotEqual(HttpStatusCode.InternalServerError, reisGet.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reisGet.StatusCode);
        var tokenField = ExtractFormFieldName(html, "hidden")!;
        var token = ExtractHiddenInput(html, tokenField) ?? ExtractHiddenInputReversed(html, tokenField)!;
        var jsonPost = await PostWebReisAnswerAsync(client, tokenField, token, itemId, 3);
        Assert.NotEqual(HttpStatusCode.InternalServerError, jsonPost.StatusCode);
        Assert.Equal(HttpStatusCode.OK, jsonPost.StatusCode);
        var saved = await jsonPost.Content.ReadFromJsonAsync<PupilReisAnswerSaveJson>(JobsyApiClient.ApiJson);
        Assert.NotNull(saved);
        Assert.True(saved!.Ok);
    }

    private static async Task SetJourneyThemeAsync(HttpClient api, string apiTicket, string themeKey)
    {
        var themeReq = new HttpRequestMessage(HttpMethod.Put, "/api/pupil/progress/journey-theme")
        {
            Content = JsonContent.Create(new PupilJourneyThemeRequest(themeKey), options: JobsyApiClient.ApiJson)
        };
        themeReq.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
        Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(themeReq)).StatusCode);
    }

    private static async Task CompleteVakkenViaWebAsync(HttpClient client)
    {
        for (var page = 1; page <= 2; page++)
        {
            var path = page == 1 ? "/leerling/vakken" : "/leerling/vakken?page=2";
            var get = await client.GetAsync(path);
            var html = await get.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            var tokenField = ExtractFormFieldName(html, "hidden")!;
            var token = ExtractHiddenInput(html, tokenField)!;
            var fields = new Dictionary<string, string> { [tokenField] = token, ["Page"] = page.ToString(CultureInfo.InvariantCulture) };
            foreach (var key in PupilVakScores.KeysForPage(page))
            {
                fields[$"Leuk.{key}"] = "4";
                fields[$"Goed.{key}"] = "4";
            }

            var save = await client.PostAsync(PupilLeerlingJourneyEndpoints.VakkenSavePath, new FormUrlEncodedContent(fields));
            Assert.True(save.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);
        }
    }

    [Fact]
    public async Task Vo_paspoort_page_includes_school_styles_and_form()
    {
        await EnableSchoolsAsync();
        var seed = await SeedVoClassAsync();
        var apiHandler = _api.Server.CreateHandler();
        using var web = new PupilWebFactory(apiHandler);
        using var client = HtmlClient(web);

        var login = await PostLoginAsync(client, seed);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var page = await client.GetAsync("/leerling/vo-paspoort");
        var html = await page.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("css/features/scholen.css", html, StringComparison.Ordinal);
        Assert.Contains("css/app.min.css?v=" + AssetVersions.Version("css/app.min.css"), html, StringComparison.Ordinal);
        Assert.Contains(
            "js/leerling-journey-ssr.js?v=" + AssetVersions.Version("js/leerling-journey-ssr.js"),
            html,
            StringComparison.Ordinal);
        Assert.Contains("data-testid=\"leerling-vo-paspoort\"", html, StringComparison.Ordinal);
    }

    private async Task<Seed> SeedStrayThemeProgressAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Stray Theme " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        var code = await db.PupilCodes.Include(c => c.Progress).FirstAsync(c => c.Id == generated[0].Id);
        code.Progress = new PupilProgress
        {
            PupilCodeId = code.Id,
            JourneyThemeKey = PupilJourneyTheme.Sterrenkust,
            JourneyThemeChosenAtUtc = null,
            StartedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };
        await db.SaveChangesAsync();
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private async Task<Seed> SeedGroep78AtIslandGateAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var registry = scope.ServiceProvider.GetRequiredService<IPupilQuestionSetRegistry>();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Island gate " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        const int answered = 30;
        var bank = def.Bank;
        var answers = bank.AllItems.Take(answered).ToDictionary(i => i.Id, _ => 4);
        var puzzles = new Dictionary<string, int>
        {
            ["schelpenrij"] = (int)PupilPuzzleStatus.Done,
            ["schatkaart"] = (int)PupilPuzzleStatus.Done,
        };
        var now = DateTime.UtcNow;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            AnswersJson = JsonSerializer.Serialize(answers),
            PuzzlesJson = JsonSerializer.Serialize(puzzles),
            CurrentIndex = answered,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = now,
            LikesJson = "[]",
            DislikesJson = "[]",
            StartedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now
        });
        await db.SaveChangesAsync();
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private async Task<Seed> SeedGroep78AtSchatgrot9026Async()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var registry = scope.ServiceProvider.GetRequiredService<IPupilQuestionSetRegistry>();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Schatgrot race " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "8B",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        const int answered = 25;
        var bank = def.Bank;
        var answers = bank.AllItems.Take(answered).ToDictionary(i => i.Id, _ => 4);
        var puzzles = new Dictionary<string, int> { ["schelpenrij"] = (int)PupilPuzzleStatus.Done };
        var now = DateTime.UtcNow;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            AnswersJson = JsonSerializer.Serialize(answers),
            PuzzlesJson = JsonSerializer.Serialize(puzzles),
            CurrentIndex = answered,
            QuestionScoringVersion = PupilG78ScoringVersions.V1,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = now,
            LikesJson = "[]",
            DislikesJson = "[]",
            StartedAtUtc = now.AddMinutes(-10),
            UpdatedAtUtc = now
        });
        await db.SaveChangesAsync();
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private async Task<Seed> SeedOpenClassAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Web Login " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "7A",
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private async Task<Seed> SeedOpenClassWithScoringVersionAsync(string scoringVersion)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Web Login " + Guid.NewGuid().ToString("N")[..6],
            City = "Naaldwijk",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "7A",
            Level = SchoolLevel.Groep78,
            Year = 7,
            QuestionSet = PupilQuestionSet.Groep78,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        var now = DateTime.UtcNow;
        db.PupilProgresses.Add(new PupilProgress
        {
            PupilCodeId = generated[0].Id,
            QuestionScoringVersion = scoringVersion,
            LikesJson = "[]",
            DislikesJson = "[]",
            StartedAtUtc = now,
            UpdatedAtUtc = now
        });
        await db.SaveChangesAsync();
        var plain = codes.Unprotect(generated[0].CodeProtected)!;
        Assert.DoesNotContain("2V3-3RG", plain, StringComparison.OrdinalIgnoreCase);
        return new Seed(school.Id, cls.Id, plain);
    }

    private async Task<Seed> SeedVoClassAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Web VO " + Guid.NewGuid().ToString("N")[..6],
            City = "Amersfoort",
            AllowedEmailDomains = "[\"voorbeeldcollege.nl\"]",
            IsActive = true,
            ProcessorAgreementSignedOn = DateOnly.FromDateTime(DateTime.UtcNow),
            ProcessorAgreementVersion = "1.0",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = _api.AdminId
        };
        var cls = new SchoolClass
        {
            Id = Guid.NewGuid(),
            SchoolId = school.Id,
            Name = "4B",
            Level = SchoolLevel.Havo,
            Year = 4,
            QuestionSet = PupilQuestionSet.Vo,
            SchoolYearStart = SchoolYear.Current(DateOnly.FromDateTime(DateTime.UtcNow)),
            PupilCount = 1,
            TestWindow = TestWindowState.Open,
            ParentalInfoConfirmedAtUtc = DateTime.UtcNow,
            ParentalInfoConfirmedByUserId = _api.AdminId,
            ParentalInfoTextVersion = "1",
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Schools.Add(school);
        db.SchoolClasses.Add(cls);
        await db.SaveChangesAsync();
        var generated = await codes.GenerateAsync(1, cls);
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private sealed record Seed(Guid SchoolId, Guid ClassId, string PlainCode);

    private static async Task SaveChipsViaWebAsync(HttpClient client)
    {
        var eiland = await client.GetAsync("/leerling/eiland");
        var html = await eiland.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, eiland.StatusCode);
        var tokenField = ExtractFormFieldName(html, "hidden")!;
        var token = ExtractHiddenInput(html, tokenField)!;
        var save = await client.PostAsync(
            "/leerling/eiland/save",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["Likes"] = "sport",
                ["Dislikes"] = "rekenen",
            }));
        Assert.Equal(HttpStatusCode.Redirect, save.StatusCode);
    }

    private static async Task SavePuzzleViaWebAsync(HttpClient client, string puzzleKey)
    {
        var page = await client.GetAsync("/leerling/puzzel/" + Uri.EscapeDataString(puzzleKey));
        var html = await page.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var tokenField = ExtractFormFieldName(html, "hidden")!;
        var token = ExtractHiddenInput(html, tokenField)!;
        var save = await client.PostAsync(
            "/leerling/puzzel/" + Uri.EscapeDataString(puzzleKey) + "/save",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [tokenField] = token,
                ["Outcome"] = "done",
            }));
        Assert.True(save.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.OK);
    }

    private sealed class LoadBalancedCookieHandler : DelegatingHandler
    {
        private readonly CookieContainer _cookies = new();
        private static readonly Uri Origin = new("http://localhost/");

        public LoadBalancedCookieHandler(HttpMessageHandler inner, IEnumerable<string> seedSetCookies)
        {
            InnerHandler = inner;
            foreach (var raw in seedSetCookies)
            {
                try
                {
                    _cookies.SetCookies(Origin, raw);
                }
                catch (CookieException)
                {
                    // Parsed from responses when seeding fails.
                }
            }
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var uri = request.RequestUri ?? Origin;
            var cookieHeader = _cookies.GetCookieHeader(uri);
            if (!string.IsNullOrEmpty(cookieHeader))
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
            }

            var response = await base.SendAsync(request, cancellationToken);
            if (response.Headers.TryGetValues("Set-Cookie", out var setCookies))
            {
                foreach (var raw in setCookies)
                {
                    try
                    {
                        _cookies.SetCookies(uri, raw);
                    }
                    catch (CookieException)
                    {
                        // Ignore malformed test cookies.
                    }
                }
            }

            return response;
        }
    }

    private sealed class AlternatingWebHandler : DelegatingHandler
    {
        private readonly HttpMessageInvoker _a;
        private readonly HttpMessageInvoker _b;
        private int _n;

        public AlternatingWebHandler(HttpMessageHandler a, HttpMessageHandler b)
        {
            _a = new HttpMessageInvoker(a, disposeHandler: false);
            _b = new HttpMessageInvoker(b, disposeHandler: false);
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var invoker = Interlocked.Increment(ref _n) % 2 == 1 ? _a : _b;
            return invoker.SendAsync(request, cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _a.Dispose();
                _b.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    private sealed class PupilWebRealAntiforgeryFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;

        public PupilWebRealAntiforgeryFactory(HttpMessageHandler api) => _api = api;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new SchoolsOnFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new ForwardFactory(_api));
                services.RemoveAll<JobsyApiClient>();
                services.AddScoped(sp =>
                {
                    var auth = new JobsyApiAuthHandler(
                        sp.GetRequiredService<IHttpContextAccessor>(),
                        sp.GetRequiredService<AuthenticationStateProvider>(),
                        sp,
                        sp.GetRequiredService<IConfiguration>(),
                        sp.GetRequiredService<JobsyAccessTokenIssuer>())
                    {
                        InnerHandler = new ForwardHandler(_api)
                    };
                    var http = new HttpClient(auth, disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/")
                    };
                    return new JobsyApiClient(http);
                });
            });
        }
    }

    private sealed class PupilWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private readonly IFeatureFlags? _flags;
        private readonly string? _sharedDataProtectionKeysPath;

        public PupilWebFactory(
            HttpMessageHandler api,
            IFeatureFlags? flags = null,
            string? sharedDataProtectionKeysPath = null)
        {
            _api = api;
            _flags = flags;
            _sharedDataProtectionKeysPath = sharedDataProtectionKeysPath;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem
                });
            });
            builder.ConfigureTestServices(services =>
            {
                if (!string.IsNullOrWhiteSpace(_sharedDataProtectionKeysPath))
                {
                    services.RemoveAll<IConfigureOptions<KeyManagementOptions>>();
                    services.AddDataProtection()
                        .SetApplicationName("Jobsy.Web")
                        .PersistKeysToFileSystem(new DirectoryInfo(_sharedDataProtectionKeysPath));
                }

                services.RemoveAll<IAntiforgery>();
                services.AddSingleton<IAntiforgery>(new AlwaysValidAntiforgery());
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(_flags ?? new SchoolsOnFlags());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new ForwardFactory(_api));
                services.RemoveAll<JobsyApiClient>();
                services.AddScoped(sp =>
                {
                    var auth = new JobsyApiAuthHandler(
                        sp.GetRequiredService<IHttpContextAccessor>(),
                        sp.GetRequiredService<AuthenticationStateProvider>(),
                        sp,
                        sp.GetRequiredService<IConfiguration>(),
                        sp.GetRequiredService<JobsyAccessTokenIssuer>())
                    {
                        InnerHandler = new ForwardHandler(_api)
                    };
                    var http = new HttpClient(auth, disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/")
                    };
                    return new JobsyApiClient(http);
                });
            });
        }
    }

    private sealed class PassportV2SchoolsOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(
            false,
            false,
            PupilPassportV2Enabled: true,
            SchoolsEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class SchoolsOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(false, false, SchoolsEnabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class ForwardFactory : IHttpClientFactory, IDisposable
    {
        private readonly HttpMessageHandler _handler;

        public ForwardFactory(HttpMessageHandler api) => _handler = new ForwardHandler(api);

        public HttpClient CreateClient(string name)
            => new(_handler, disposeHandler: false)
            {
                BaseAddress = new Uri("http://api.test/")
            };

        public void Dispose() => _handler.Dispose();
    }

    private sealed class ForwardHandler : HttpMessageHandler
    {
        private readonly HttpMessageInvoker _api;

        public ForwardHandler(HttpMessageHandler api)
            => _api = new HttpMessageInvoker(api, disposeHandler: false);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // The Web client calls http://api.test/. The test server only accepts localhost.
            var path = request.RequestUri?.PathAndQuery ?? "/";
            if (!path.StartsWith('/'))
            {
                path = "/" + path;
            }

            using var clone = new HttpRequestMessage(request.Method, new Uri("http://localhost" + path));
            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            if (request.Content is not null)
            {
                var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
                clone.Content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            return await _api.SendAsync(clone, cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _api.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    private sealed class AlwaysValidAntiforgery : IAntiforgery
    {
        public AntiforgeryTokenSet GetAndStoreTokens(HttpContext httpContext)
            => new("req", "cookie", "form", "header");

        public AntiforgeryTokenSet GetTokens(HttpContext httpContext) => GetAndStoreTokens(httpContext);

        public Task<bool> IsRequestValidAsync(HttpContext httpContext) => Task.FromResult(true);

        public void ValidateRequest(HttpContext httpContext)
        {
            _ = httpContext;
        }

        public Task ValidateRequestAsync(HttpContext httpContext)
        {
            _ = httpContext;
            return Task.CompletedTask;
        }

        public void SetCookieTokenAndHeader(HttpContext httpContext)
        {
            _ = httpContext;
        }
    }
}
