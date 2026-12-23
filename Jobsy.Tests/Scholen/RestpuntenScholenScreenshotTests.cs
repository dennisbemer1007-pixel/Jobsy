using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Jobsy.Tests.TestSupport;
using Jobsy.Web.Auth;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>Viewport evidence for restpunten PR (lobster dock + vakken). Set JOBSY_CAPTURE_RESTPUNTEN=1.</summary>
public sealed class RestpuntenScholenScreenshotTests : IClassFixture<RoleFunctionalWebAppFactory>, IAsyncLifetime
{
    private readonly RoleFunctionalWebAppFactory _api;
    private RestpuntenWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public RestpuntenScholenScreenshotTests(RoleFunctionalWebAppFactory api) => _api = api;

    public async ValueTask InitializeAsync()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_RESTPUNTEN"), "1", StringComparison.Ordinal))
        {
            return;
        }

        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        _web?.Dispose();
    }

    [Fact]
    public async Task Capture_restpunten_viewport_screenshots()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("JOBSY_CAPTURE_RESTPUNTEN"), "1", StringComparison.Ordinal))
        {
            return;
        }

        await EnableSchoolsAsync();
        var seed = await SeedG78V3ClassAsync();
        var baseUrl = EnsureWeb();
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "restpunten");
        Directory.CreateDirectory(artifactDir);

        foreach (var (width, height, tag) in new[] { (390, 844, "390"), (1280, 900, "1280") })
        {
            await using var context = await _browser!.NewContextAsync(new()
            {
                ViewportSize = new ViewportSize { Width = width, Height = height }
            });
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);

            await LoginAsync(page, $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}", seed.PlainCode, seed.ClassId);

            await page.Locator("[data-lob-coach]").WaitForAsync();
            await page.GetByText("vragen").First.WaitForAsync();
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"leerling-start-{tag}.png"),
                FullPage = false,
            });

            await page.GotoAsync($"{baseUrl}/leerling/reis", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.Locator("[data-testid=\"leerling-g78-journey\"]").WaitForAsync(new() { Timeout = 90_000 });
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"leerling-vraag-{tag}.png"),
                FullPage = false,
            });

            var apiTicket = await ApiTicketFromPageAsync(page);
            using var api = new HttpClient(_api.Server.CreateHandler(), disposeHandler: false)
            {
                BaseAddress = new Uri("http://localhost/")
            };
            await AdvanceUntilStepAsync(api, apiTicket!, "vakken");

            await page.GotoAsync($"{baseUrl}/leerling/vakken?page=2", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.Locator(".ll-vakken-g78-grid--page2").WaitForAsync();
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"leerling-vakken-p2-{tag}.png"),
                FullPage = false,
            });

            await page.GotoAsync($"{baseUrl}/leerling/start", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            await page.Locator("h1.rk-h").WaitForAsync();
            await page.ScreenshotAsync(new()
            {
                Path = Path.Combine(artifactDir, $"leerling-route-start-{tag}.png"),
                FullPage = false,
            });
        }
    }

    private string EnsureWeb()
    {
        if (_web is not null)
        {
            return _web.ServerAddress.TrimEnd('/');
        }

        _web = new RestpuntenWebFactory(_api.Server.CreateHandler());
        _ = _web.CreateClient();
        return _web.ServerAddress.TrimEnd('/');
    }

    private static async Task LoginAsync(IPage page, string loginUrl, string code, Guid classId)
    {
        var classValue = classId.ToString("D");
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(loginUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.EvaluateAsync(
            """
            ([id, code]) => {
              const select = document.querySelector('select[name=classId]');
              const input = document.querySelector('input[name=code]');
              const option = select && [...select.options].find(o => o.value === id);
              if (!select || !input || !option) throw new Error('login form missing');
              option.selected = true;
              select.value = id;
              input.value = code;
              const form = input.closest('form');
              if (typeof form.requestSubmit === 'function') form.requestSubmit();
              else form.submit();
            }
            """,
            new[] { classValue, code });
        await page.WaitForURLAsync(
            url => url.Contains("/leerling/wereld", StringComparison.OrdinalIgnoreCase)
                   || url.Contains("/leerling/start", StringComparison.OrdinalIgnoreCase),
            new() { WaitUntil = WaitUntilState.Commit, Timeout = 60_000 });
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

    private async Task<Seed> SeedG78V3ClassAsync()
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        var school = new School
        {
            Id = Guid.NewGuid(),
            Name = "Restpunten " + Guid.NewGuid().ToString("N")[..6],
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
            QuestionScoringVersion = PupilG78ScoringVersions.V3,
            JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie,
            JourneyThemeChosenAtUtc = now,
            LikesJson = "[]",
            DislikesJson = "[]",
            StartedAtUtc = now,
            UpdatedAtUtc = now
        });
        await db.SaveChangesAsync();
        return new Seed(school.Id, cls.Id, codes.Unprotect(generated[0].CodeProtected)!);
    }

    private static async Task<string?> ApiTicketFromPageAsync(IPage page)
    {
        var cookies = await page.Context.CookiesAsync();
        return cookies.FirstOrDefault(c => c.Name == PupilApiSessionCookie.Name)?.Value;
    }

    private static async Task AdvanceUntilStepAsync(HttpClient api, string apiTicket, string targetStep)
    {
        for (var step = 0; step < 90; step++)
        {
            var progress = await GetProgressAsync(api, apiTicket);
            Assert.Equal(HttpStatusCode.OK, progress.Status);
            Assert.NotNull(progress.Body);
            if (string.Equals(progress.Body.NextStep, targetStep, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (progress.Body.Completed)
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
                Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(chips)).StatusCode);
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
                Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(puzzle)).StatusCode);
                continue;
            }

            Assert.False(string.IsNullOrWhiteSpace(progress.Body.CurrentItemId));
            var answer = new HttpRequestMessage(
                HttpMethod.Put,
                "/api/pupil/progress/answers/" + Uri.EscapeDataString(progress.Body.CurrentItemId!))
            {
                Content = JsonContent.Create(new PupilAnswerRequest(3), options: JobsyApiClient.ApiJson)
            };
            answer.Headers.TryAddWithoutValidation("Cookie", PupilApiSessionCookie.Name + "=" + apiTicket);
            Assert.Equal(HttpStatusCode.OK, (await api.SendAsync(answer)).StatusCode);
        }

        throw new InvalidOperationException($"Could not reach step {targetStep} within iteration budget.");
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

    private sealed record Seed(Guid SchoolId, Guid ClassId, string PlainCode);

    private sealed class RestpuntenWebFactory : WebWebApplicationFactory
    {
        private readonly HttpMessageHandler _api;
        private IHost? _kestrel;

        public RestpuntenWebFactory(HttpMessageHandler api) => _api = api;

        public string ServerAddress { get; private set; } = "";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["G78ContrastQuestionsEnabled"] = "true",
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
                        sp.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>(),
                        sp.GetRequiredService<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(),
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

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var testHost = builder.Build();
            builder.ConfigureWebHost(webHostBuilder =>
            {
                webHostBuilder.UseKestrel();
                webHostBuilder.UseUrls("http://127.0.0.1:0");
            });
            _kestrel = builder.Build();
            _kestrel.Start();
            var addresses = _kestrel.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>();
            ServerAddress = addresses!.Addresses.First(a => a.StartsWith("http://", StringComparison.Ordinal));
            testHost.StartAndWait();
            return testHost;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _kestrel?.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    private sealed class SchoolsOnFlags : IFeatureFlags
    {
        private static readonly FeatureFlagSnapshot Snap = new(
            false,
            false,
            SchoolsEnabled: true,
            PupilPassportV2Enabled: true);

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Snap.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }

    private sealed class ForwardFactory(HttpMessageHandler api) : IHttpClientFactory, IDisposable
    {
        private readonly HttpMessageHandler _handler = new ForwardHandler(api);

        public HttpClient CreateClient(string name)
            => new(_handler, disposeHandler: false)
            {
                BaseAddress = new Uri("http://api.test/")
            };

        public void Dispose() => _handler.Dispose();
    }

    private sealed class ForwardHandler(HttpMessageHandler api) : HttpMessageHandler
    {
        private readonly HttpMessageInvoker _api = new(api, disposeHandler: false);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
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
}
