using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jobsy.Core.Features;
using Jobsy.Tests.E2e;
using Jobsy.Web.Models;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests;

internal static class OnboardingClientStepsPlaywrightSupport
{
    internal const int MobileWidth = 390;
    internal const int MobileHeight = 844;

    internal static BrowserNewContextOptions ContextOptions(bool mobile)
        => new()
        {
            ViewportSize = new() { Width = mobile ? MobileWidth : 1280, Height = mobile ? MobileHeight : 900 },
            IsMobile = mobile,
            HasTouch = mobile,
            Locale = "nl-NL",
        };

    internal static async Task RunAddressSuggestMinThreeCharsAsync(IBrowser browser, bool mobile)
    {
        using var web = new ClientStepsWebFactory();
        var serverRoot = web.EnsureServerAddress();
        var suggestGetCount = 0;

        await using var context = await browser.NewContextAsync(ContextOptions(mobile));
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(120_000);

        page.Request += (_, request) =>
        {
            if (request.Method == "GET"
                && request.Url.Contains("/api/onboarding-client/address-suggest", StringComparison.OrdinalIgnoreCase))
            {
                Interlocked.Increment(ref suggestGetCount);
            }
        };

        await page.GotoAsync(serverRoot + "/__test/sign-in?return=" + Uri.EscapeDataString("/candidate/start"));
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);
        await FunctionalOnboardingInteractivityHelpers.WaitForCircuitReadyAsync(page, 120_000);
        await FunctionalOnboardingInteractivityHelpers.ClickBeginnenOnWelcomeAsync(page, mobile);
        await page.Locator("[data-ob-client-step=\"1\"]").WaitForAsync(new() { Timeout = 90_000 });

        var address = page.Locator("#onboarding-home-address");
        await address.FillAsync("");
        await address.PressSequentiallyAsync("ab", new() { Delay = 50 });
        await page.WaitForTimeoutAsync(450);
        Assert.Equal(0, suggestGetCount);

        await address.PressSequentiallyAsync("c", new() { Delay = 50 });
        await page.WaitForTimeoutAsync(450);
        Assert.True(suggestGetCount >= 1, "Expected at least one suggest fetch after 3+ characters.");
    }

    internal static async Task RunSteps1And2SaveOnceAsync(IBrowser browser, bool mobile)
    {
        using var web = new ClientStepsWebFactory();
        var serverRoot = web.EnsureServerAddress();

        await using var context = await browser.NewContextAsync(ContextOptions(mobile));
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(120_000);

        var baseUrl = serverRoot + "/__test/sign-in?return=" + Uri.EscapeDataString("/candidate/start");
        await page.GotoAsync(baseUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);
        await FunctionalOnboardingInteractivityHelpers.WaitForCircuitReadyAsync(page, 120_000);
        await FunctionalOnboardingInteractivityHelpers.ClickBeginnenOnWelcomeAsync(page, mobile);

        await page.Locator("[data-ob-client-step=\"1\"]").WaitForAsync(new() { Timeout = 90_000 });

        var address = page.Locator("#onboarding-home-address");
        await address.FillAsync("");
        await address.PressSequentiallyAsync("Jan van den Bosch", new() { Delay = mobile ? 60 : 80 });
        await Assertions.Expect(address).ToHaveValueAsync("Jan van den Bosch");

        var birth = page.Locator("[data-ob-client=birthDate]");
        await birth.FillAsync("");
        await birth.PressSequentiallyAsync("12031990", new() { Delay = mobile ? 60 : 80 });
        await Assertions.Expect(birth).ToHaveValueAsync("12-03-1990");

        var scholier = page.Locator(".work-status-chips .lobsy-choice-tile").Filter(new() { HasText = "Scholier" }).First;
        for (var i = 0; i < 20; i++)
        {
            await scholier.ClickAsync(new() { Timeout = 5_000 });
            await page.WaitForTimeoutAsync(mobile ? 100 : 150);
        }

        Assert.Equal(0, web.ProfilePutCount);

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.Locator("[data-ob-client-step=\"2\"]").WaitForAsync(new() { Timeout = 90_000 });
        Assert.Equal(1, web.ProfilePutCount);

        var custom = page.Locator("[data-ob-client=presetGrid] .lobsy-choice-tile").Filter(new() { HasText = "Zelf" }).First;
        var cell = page.Locator(".availability-matrix__cell--btn").First;
        for (var i = 0; i < 20; i++)
        {
            await custom.ClickAsync(new() { Timeout = 5_000 });
            await cell.ClickAsync(new() { Timeout = 5_000 });
            await page.WaitForTimeoutAsync(mobile ? 100 : 150);
        }

        Assert.Equal("true", await cell.GetAttributeAsync("aria-pressed"));
        Assert.Equal(1, web.ProfilePutCount);

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.Locator("[data-ob-client-step=\"3\"]").WaitForAsync(new() { Timeout = 90_000 });
        Assert.Equal(2, web.ProfilePutCount);

        var transport = page.Locator("[data-ob-client=transportGrid] .lobsy-choice-tile").First;
        for (var i = 0; i < 15; i++)
        {
            await transport.TapAsync(new() { Timeout = 5_000 });
            await page.WaitForTimeoutAsync(80);
        }

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.WaitForURLAsync("**/candidate/start?step=4**", new() { Timeout = 90_000 });
        await page.Locator("[data-ob-client-step=\"4\"]").WaitForAsync(new() { Timeout = 90_000 });
        Assert.Equal(3, web.ProfilePutCount);
        Assert.Equal(0, await page.Locator("script[src*='blazor.web.js']").CountAsync());

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.WaitForURLAsync("**/candidate/start?step=5**", new() { Timeout = 90_000 });
        Assert.Equal(0, await page.Locator("script[src*='blazor.web.js']").CountAsync());

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.WaitForURLAsync("**/candidate/start?step=6**", new() { Timeout = 90_000 });
        Assert.Equal(0, await page.Locator("script[src*='blazor.web.js']").CountAsync());

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Timeout = 15_000 });
        await page.WaitForURLAsync("**/candidate/start/wizard?step=7**", new() { Timeout = 90_000 });
        Assert.Equal("ready", await page.EvaluateAsync<string>(
            "() => document.documentElement.getAttribute('data-lobsy-circuit') || ''"));
    }

    internal static async Task RunHappyPathTowardDreamAsync(IBrowser browser, bool mobile)
    {
        using var web = new ClientStepsWebFactory();
        var serverRoot = web.EnsureServerAddress();
        await using var context = await browser.NewContextAsync(ContextOptions(mobile));
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(120_000);

        await page.GotoAsync(serverRoot + "/__test/sign-in?return=" + Uri.EscapeDataString("/candidate/start"));
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);
        await FunctionalOnboardingInteractivityHelpers.WaitForCircuitReadyAsync(page, 120_000);
        await FunctionalOnboardingInteractivityHelpers.ClickBeginnenOnWelcomeAsync(page, mobile);

        await CompleteStep1MinimalAsync(page);
        await page.GetByTestId("onboarding-next").ClickAsync();
        await page.Locator("[data-ob-client-step=\"2\"]").WaitForAsync(new() { Timeout = 90_000 });

        var preset = page.Locator("[data-ob-client=presetGrid] .lobsy-choice-tile").First;
        await preset.TapAsync();
        await page.GetByTestId("onboarding-next").ClickAsync();
        await page.Locator("[data-ob-client-step=\"3\"]").WaitForAsync(new() { Timeout = 90_000 });

        await page.Locator("[data-ob-client=transportGrid] .lobsy-choice-tile").First.TapAsync();
        await page.Locator("[data-ob-client=travelGrid] .lobsy-choice-tile").First.TapAsync();
        await page.GetByTestId("onboarding-next").ClickAsync();
        await page.WaitForURLAsync("**/candidate/start?step=4**", new() { Timeout = 90_000 });
        await page.Locator("[data-ob-client-step=\"4\"]").WaitForAsync(new() { Timeout = 90_000 });

        await page.GetByTestId("onboarding-next").ClickAsync(new() { Force = true });
        await page.WaitForURLAsync("**/candidate/start?step=5**", new() { Timeout = 90_000 });
        await page.Locator("[data-ob-client-step=\"5\"]").WaitForAsync(new() { Timeout = 90_000 });
        await page.GetByTestId("onboarding-next").ClickAsync(new() { Force = true });
        await page.WaitForURLAsync("**/candidate/start?step=6**", new() { Timeout = 90_000 });
        await page.Locator("[data-ob-client-step=\"6\"]").WaitForAsync(new() { Timeout = 90_000 });

        var dream = page.Locator("[data-ob-client=dreamInput]");
        await dream.FillAsync("Kassière");
        await Assertions.Expect(dream).ToHaveValueAsync("Kassière");
        await page.GetByTestId("onboarding-next").ClickAsync();
        await page.WaitForURLAsync("**/candidate/start/wizard?step=7**", new() { Timeout = 90_000 });
        await page.Locator("[data-ob-client-step=\"7\"]").WaitForAsync(new() { Timeout = 90_000 });

        Assert.True(web.ProfilePutCount >= 5);
    }

    private static async Task CompleteStep1MinimalAsync(IPage page)
    {
        await page.Locator("[data-ob-client-step=\"1\"]").WaitForAsync(new() { Timeout = 90_000 });
        var address = page.Locator("#onboarding-home-address");
        await address.FillAsync("2671GB");
        await page.Locator(".address-suggestions__item").First.ClickAsync(new() { Timeout = 15_000 });
        var birth = page.Locator("[data-ob-client=birthDate]");
        await birth.FillAsync("12-03-1990");
        await page.Locator(".work-status-chips .lobsy-choice-tile").First.TapAsync();
    }

    internal sealed class ClientStepsWebFactory : WebWebApplicationFactory
    {
        private readonly object _startLock = new();
        private IHost? _kestrel;
        internal int SavedStep { get; set; } = 1;
        internal int ProfilePutCount;
        internal bool WelcomeDismissed;
        internal MeProfile StoredProfile = new()
        {
            FirstName = "Onboarding",
            LastName = "Tester",
            Role = "Candidate",
            DateOfBirth = new DateOnly(2000, 6, 15),
            HasDateOfBirth = true,
        };
        internal string? StoredDreamTitle { get; set; }
        internal Func<string, string?>? KompasJsonOverride { get; set; }
        internal Dictionary<string, int> CompetencyAnswers { get; } = new(StringComparer.Ordinal);
        internal Dictionary<string, int> CareerAnswers { get; } = new(StringComparer.Ordinal);
        internal Dictionary<string, int> CultureAnswers { get; } = new(StringComparer.Ordinal);
        internal Dictionary<string, int> ValuesAnswers { get; } = new(StringComparer.Ordinal);
        internal bool FinishReached;
        internal bool OnboardingComplete;
        internal bool CandidatePassportEnabled;
        internal bool KandidatenkaartEnabled = true;
        internal int StubMatchingVacancyCount { get; set; }
        internal int StubNearbyVacancyCount { get; set; }
        internal int DiscoveryOverviewCompetencyAnswered { get; set; } = 25;
        internal int DiscoveryOverviewCareerAnswered { get; set; } = 25;
        internal int DiscoveryOverviewCultureAnswered { get; set; } = 25;
        internal int DiscoveryOverviewValuesAnswered { get; set; }
        internal HashSet<Guid> StubLikedVacancyIds { get; } =
        [
            IllustratedPagesApiStub.SampleVacancyId,
            IllustratedPagesApiStub.PhotoVacancyId,
        ];

        public string ServerAddress { get; private set; } = "";

        public string EnsureServerAddress()
        {
            if (!string.IsNullOrWhiteSpace(ServerAddress))
            {
                return ServerAddress;
            }

            lock (_startLock)
            {
                if (!string.IsNullOrWhiteSpace(ServerAddress))
                {
                    return ServerAddress;
                }

                InvalidOperationException? last = null;
                for (var attempt = 0; attempt < 4; attempt++)
                {
                    try
                    {
                        EnsureTestServerStarted();
                        return ServerAddress;
                    }
                    catch (InvalidOperationException ex)
                    {
                        last = ex;
                        Thread.Sleep(50 * (attempt + 1));
                    }
                }

                if (last is not null)
                {
                    throw last;
                }

                EnsureTestServerStarted();
                return ServerAddress;
            }
        }

        private void EnsureTestServerStarted()
        {
            _ = Services;
            _ = CreateClient();
        }

        internal JobsyApiClient CreateStubApiClient()
            => new(new HttpClient(new StubApiHandler(this), disposeHandler: false)
            {
                BaseAddress = new Uri("http://api.test/"),
            });

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem,
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.Configure<HostOptions>(o =>
                    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
                services.AddSingleton<IStartupFilter>(new SignInFilter());
                services.RemoveAll<IFeatureFlags>();
                services.AddSingleton<IFeatureFlags>(new StubFlags(this));
                services.RemoveAll<IGeocodingClient>();
                services.AddSingleton<IGeocodingClient>(new StubGeocoder());
                services.RemoveAll<IHttpClientFactory>();
                services.AddSingleton<IHttpClientFactory>(new StubHttpFactory(this));
                services.RemoveAll<JobsyApiClient>();
                services.AddScoped(_ => new JobsyApiClient(
                    new HttpClient(new StubApiHandler(this), disposeHandler: false)
                    {
                        BaseAddress = new Uri("http://api.test/"),
                    }));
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

    private sealed class StubGeocoder : IGeocodingClient
    {
        public async Task<IReadOnlyList<AddressSuggestion>> SuggestAsync(string query, CancellationToken cancellationToken = default)
        {
            await Task.Delay(80, cancellationToken);
            return [new AddressSuggestion($"{query} (test)", 52.1, 4.2)];
        }

        public Task<string?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
            => Task.FromResult<string?>("2671GB Den Haag");
    }

    private sealed class StubFlags(ClientStepsWebFactory factory) : IFeatureFlags
    {
        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(new FeatureFlagSnapshot(
                EmployersEnabled: true,
                CandidatePassportEnabled: factory.CandidatePassportEnabled,
                TestsV2Enabled: true,
                OnboardingFinaleV2Enabled: true,
                KandidatenkaartEnabled: factory.KandidatenkaartEnabled));

        public async ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => (await GetAsync(cancellationToken)).IsEnabled(feature);

        public void Invalidate()
        {
        }
    }

    private sealed class SignInFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
            => app =>
            {
                app.Use(async (ctx, nxt) =>
                {
                    if (!ctx.Request.Path.Equals("/__test/sign-in", StringComparison.OrdinalIgnoreCase))
                    {
                        await nxt();
                        return;
                    }

                    var identity = new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                        new Claim(ClaimTypes.Role, "Candidate"),
                        new Claim(ClaimTypes.Name, "Client Steps E2E"),
                    ],
                    CookieAuthenticationDefaults.AuthenticationScheme);
                    await ctx.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(identity));
                    var ret = ctx.Request.Query["return"].ToString();
                    if (string.IsNullOrWhiteSpace(ret) || !ret.StartsWith('/'))
                    {
                        ret = "/candidate/start";
                    }

                    ctx.Response.Redirect(ret);
                });
                next(app);
            };
    }

    private sealed class StubHttpFactory(ClientStepsWebFactory factory) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) =>
            new(new StubApiHandler(factory), disposeHandler: false) { BaseAddress = new Uri("http://api.test/") };
    }

    private sealed class StubApiHandler(ClientStepsWebFactory factory) : HttpMessageHandler
    {
        private static readonly JsonSerializerOptions Json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(80, cancellationToken);
            var path = request.RequestUri?.AbsolutePath ?? "";
            if (path.Contains("/test-ai-consent", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Post)
            {
                factory.StoredProfile.TestAiConsentAt = DateTime.UtcNow;
                factory.StoredProfile.TestAiConsentVersion = "2024-01";
                return JsonResponse(factory.StoredProfile);
            }

            if (path.Contains("/me/likes", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Get)
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(BuildStubLikesJson(factory), System.Text.Encoding.UTF8, "application/json"),
                };
            }

            if (path.Contains("/me/shares", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Get)
            {
                return JsonResponse(Array.Empty<object>());
            }

            if (path.Contains("/me/applications", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Get)
            {
                return JsonResponse(Array.Empty<object>());
            }

            const string vacancyLikePrefix = "/api/vacancies/";
            if (path.StartsWith(vacancyLikePrefix, StringComparison.OrdinalIgnoreCase)
                && path.EndsWith("/like", StringComparison.OrdinalIgnoreCase))
            {
                var idPart = path[vacancyLikePrefix.Length..^"/like".Length].Trim('/');
                _ = Guid.TryParse(idPart, out var vacancyId);
                if (vacancyId != Guid.Empty)
                {
                    if (request.Method == HttpMethod.Delete)
                    {
                        factory.StubLikedVacancyIds.Remove(vacancyId);
                    }
                    else if (request.Method == HttpMethod.Post)
                    {
                        factory.StubLikedVacancyIds.Add(vacancyId);
                    }
                }

                var liked = vacancyId != Guid.Empty && factory.StubLikedVacancyIds.Contains(vacancyId);
                return JsonResponse(new { liked });
            }

            if (path.Contains("/onboarding/dream-job", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Put)
            {
                using var dreamDoc = await JsonDocument.ParseAsync(
                    await request.Content!.ReadAsStreamAsync(cancellationToken),
                    cancellationToken: cancellationToken);
                if (dreamDoc.RootElement.TryGetProperty("dreamTitle", out var dreamTitleProp)
                    && dreamTitleProp.ValueKind == JsonValueKind.String)
                {
                    factory.StoredDreamTitle = dreamTitleProp.GetString();
                }

                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }

            if (path.Contains("/onboarding", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Put)
            {
                using var doc = await JsonDocument.ParseAsync(await request.Content!.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
                if (doc.RootElement.TryGetProperty("currentStep", out var stepProp))
                {
                    factory.SavedStep = stepProp.GetInt32();
                }

                if (doc.RootElement.TryGetProperty("source", out var sourceProp)
                    && string.Equals(sourceProp.GetString(), "welcome", StringComparison.OrdinalIgnoreCase))
                {
                    factory.WelcomeDismissed = true;
                }

                if (doc.RootElement.TryGetProperty("finishReached", out var finishProp)
                    && finishProp.ValueKind == JsonValueKind.True)
                {
                    factory.FinishReached = true;
                }

                return JsonResponse(BuildStubOnboardingPayload(factory));
            }

            if (path.Contains("/career-path", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Get)
            {
                return JsonResponse(new { dreamTitle = factory.StoredDreamTitle ?? "" });
            }

            if (path.Contains("/profile", StringComparison.OrdinalIgnoreCase) && request.Method == HttpMethod.Put)
            {
                Interlocked.Increment(ref factory.ProfilePutCount);
                try
                {
                    var body = await request.Content!.ReadAsStringAsync(cancellationToken);
                    MergeStubProfilePut(factory, body);
                }
                catch (JsonException)
                {
                    // Best-effort stub persistence.
                }

                return JsonResponse(factory.StoredProfile);
            }

            if (path.Contains("/competencies", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Method == HttpMethod.Put)
                {
                    await MergeCompetencyPutAsync(request, factory, cancellationToken);
                }

                return JsonResponse(new
                {
                    answers = factory.CompetencyAnswers,
                    quickScanVersion = factory.CompetencyAnswers.Count > 0 ? 3 : 0,
                });
            }

            if (path.Contains("/career-interests", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Method == HttpMethod.Put)
                {
                    await MergeAssessmentPutAsync(request, factory.CareerAnswers, cancellationToken);
                }

                return JsonResponse(new
                {
                    answers = factory.CareerAnswers,
                    quickScanVersion = factory.CareerAnswers.Count > 0 ? 3 : 0,
                });
            }

            if (path.Contains("/culture", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Method == HttpMethod.Put)
                {
                    await MergeAssessmentPutAsync(request, factory.CultureAnswers, cancellationToken);
                }

                return JsonResponse(new
                {
                    answers = factory.CultureAnswers,
                    quickScanVersion = factory.CultureAnswers.Count > 0 ? 3 : 0,
                });
            }

            if (path.Contains("/values", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Method == HttpMethod.Put)
                {
                    await MergeAssessmentPutAsync(request, factory.ValuesAnswers, cancellationToken);
                }

                return JsonResponse(new
                {
                    answers = factory.ValuesAnswers,
                    quickScanVersion = factory.ValuesAnswers.Count > 0 ? 3 : 0,
                });
            }

            if (path.Contains("kompas", StringComparison.OrdinalIgnoreCase)
                && request.Method == HttpMethod.Get)
            {
                var json = factory.KompasJsonOverride?.Invoke(path)
                           ?? IllustratedPagesApiStub.BuildJson(path, minimalPassportProfile: true);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
                };
            }

            if (JourneyBunitMiniResponses.IsDiscoveryOverviewPath(path))
            {
                return JsonResponse(new
                {
                    profileRevision = "playwright-stub",
                    competencyAnswered = factory.DiscoveryOverviewCompetencyAnswered,
                    careerAnswered = factory.DiscoveryOverviewCareerAnswered,
                    cultureAnswered = factory.DiscoveryOverviewCultureAnswered,
                    valuesAnswered = factory.DiscoveryOverviewValuesAnswered,
                });
            }

            if (path.Contains("nearby-signal", StringComparison.OrdinalIgnoreCase)
                && request.Method == HttpMethod.Get)
            {
                return JsonResponse(new
                {
                    count = factory.StubNearbyVacancyCount,
                    maxTravelMinutes = 30,
                    employersFeatureOff = false,
                    missingHomeLocation = false,
                });
            }

            object payload = path switch
            {
                var p when JourneyBunitMiniResponses.IsOnboardingStatePath(p) => BuildStubOnboardingPayload(factory),
                var p when p.Contains("/profile", StringComparison.OrdinalIgnoreCase) => factory.StoredProfile,
                var p when p.Contains("/site/status", StringComparison.OrdinalIgnoreCase) => new { maintenance = false },
                _ => new { },
            };

            return JsonResponse(payload);
        }

        private static HttpResponseMessage JsonResponse(object payload)
            => new(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload, Json), System.Text.Encoding.UTF8, "application/json"),
            };

        private static string BuildStubLikesJson(ClientStepsWebFactory factory)
        {
            var items = new List<object>();
            foreach (var id in factory.StubLikedVacancyIds)
            {
                items.Add(new
                {
                    vacancyId = id,
                    vacancyTitle = id == IllustratedPagesApiStub.PhotoVacancyId
                        ? "Horeca medewerker"
                        : "Medewerker dierenpension",
                    companyName = "De Kooger Dierenopvang",
                    locationLabel = "Zaandam",
                    fitBand = "Strong",
                    createdAt = "2026-10-10T10:00:00Z",
                    savedStateKind = "Open",
                });
            }

            return JsonSerializer.Serialize(items, Json);
        }

        private static object BuildStubOnboardingPayload(ClientStepsWebFactory factory)
        {
            object? impression = factory.FinishReached || factory.StubMatchingVacancyCount > 0
                ? new
                {
                    strengths = new[]
                    {
                        new { label = "Samen en aardig", sentence = "Je werkt graag samen en houdt rekening met anderen." },
                    },
                    riasec = new[]
                    {
                        new { label = "Praktisch bezig", sentence = "Je krijgt energie van doen, maken en aanpakken." },
                    },
                    cultureHighlight = new { label = "Informeel en warm", sentence = "Je voelt je op je gemak in een relaxte werksfeer." },
                    topValue = new { label = "Zinvol en betrokken", sentence = "Je wilt dat je werk ertoe doet voor anderen of de wereld." },
                    matchingVacancyCount = factory.StubMatchingVacancyCount,
                }
                : null;

            return new
            {
                currentStep = factory.SavedStep,
                shouldShow = true,
                finishReached = factory.FinishReached,
                isComplete = factory.OnboardingComplete,
                source = factory.WelcomeDismissed ? "welcome" : null,
                steps = factory.OnboardingComplete
                    ? Enumerable.Range(1, 10).Select(s => (object)new { step = s, completedAtUtc = "2026-04-01T12:00:00Z" }).ToArray()
                    : Array.Empty<object>(),
                impression,
            };
        }

        private static async Task MergeCompetencyPutAsync(
            HttpRequestMessage request,
            ClientStepsWebFactory factory,
            CancellationToken cancellationToken)
            => await MergeAssessmentPutAsync(request, factory.CompetencyAnswers, cancellationToken);

        private static async Task MergeAssessmentPutAsync(
            HttpRequestMessage request,
            Dictionary<string, int> target,
            CancellationToken cancellationToken)
        {
            using var doc = await JsonDocument.ParseAsync(await request.Content!.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            if (!doc.RootElement.TryGetProperty("answers", out var answers) || answers.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            foreach (var prop in answers.EnumerateObject())
            {
                if (prop.Value.TryGetInt32(out var score) && score is >= 1 and <= 5)
                {
                    target[prop.Name] = score;
                }
            }
        }

        private static void MergeStubProfilePut(ClientStepsWebFactory factory, string body)
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.TryGetProperty("firstName", out var fn) && fn.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.FirstName = fn.GetString();
            }

            if (root.TryGetProperty("lastName", out var ln) && ln.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.LastName = ln.GetString();
            }

            if (root.TryGetProperty("phoneNumber", out var phone) && phone.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.PhoneNumber = phone.GetString();
            }

            if (root.TryGetProperty("dateOfBirth", out var dob) && dob.ValueKind == JsonValueKind.String
                && DateOnly.TryParse(dob.GetString(), out var dobVal))
            {
                factory.StoredProfile.DateOfBirth = dobVal;
                factory.StoredProfile.HasDateOfBirth = true;
            }

            if (root.TryGetProperty("homeLatitude", out var lat)
                && lat.ValueKind == JsonValueKind.Number
                && lat.TryGetDouble(out var latV))
            {
                factory.StoredProfile.HomeLatitude = latV;
            }

            if (root.TryGetProperty("homeLongitude", out var lng)
                && lng.ValueKind == JsonValueKind.Number
                && lng.TryGetDouble(out var lngV))
            {
                factory.StoredProfile.HomeLongitude = lngV;
            }

            if (root.TryGetProperty("clearAvailableFromDate", out var clearFrom) && clearFrom.ValueKind == JsonValueKind.True)
            {
                factory.StoredProfile.AvailableFromDate = null;
            }

            if (root.TryGetProperty("availableFromDate", out var fromDate) && fromDate.ValueKind == JsonValueKind.String
                && DateOnly.TryParse(fromDate.GetString(), out var fromVal))
            {
                factory.StoredProfile.AvailableFromDate = fromVal;
            }

            if (!root.TryGetProperty("preferences", out var prefs) || prefs.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            if (prefs.TryGetProperty("homeAddress", out var home) && home.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.Preferences.HomeAddress = home.GetString();
            }

            if (prefs.TryGetProperty("workStatuses", out var workStatuses) && workStatuses.ValueKind == JsonValueKind.Array)
            {
                factory.StoredProfile.Preferences.WorkStatuses = workStatuses.EnumerateArray()
                    .Select(e => e.GetString() ?? "")
                    .Where(s => s.Length > 0)
                    .ToList();
            }

            if (prefs.TryGetProperty("aboutMe", out var about) && about.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.Preferences.AboutMe = about.GetString();
            }

            if (prefs.TryGetProperty("minHoursPerWeek", out var minH)
                && minH.ValueKind == JsonValueKind.Number
                && minH.TryGetDecimal(out var minVal))
            {
                factory.StoredProfile.Preferences.MinHoursPerWeek = minVal;
            }

            if (prefs.TryGetProperty("maxHoursPerWeek", out var maxH)
                && maxH.ValueKind == JsonValueKind.Number
                && maxH.TryGetDecimal(out var maxVal))
            {
                factory.StoredProfile.Preferences.MaxHoursPerWeek = maxVal;
            }

            if (prefs.TryGetProperty("preferredTransport", out var transport) && transport.ValueKind == JsonValueKind.String)
            {
                factory.StoredProfile.Preferences.PreferredTransport = transport.GetString();
            }

            if (prefs.TryGetProperty("maxTravelMinutes", out var travel)
                && travel.ValueKind == JsonValueKind.Number
                && travel.TryGetInt32(out var travelVal))
            {
                factory.StoredProfile.Preferences.MaxTravelMinutes = travelVal;
            }

            if (prefs.TryGetProperty("availabilityPresets", out var presetArr) && presetArr.ValueKind == JsonValueKind.Array)
            {
                factory.StoredProfile.Preferences.AvailabilityPresets = presetArr.EnumerateArray()
                    .Select(e => e.GetString() ?? "")
                    .Where(s => s.Length > 0)
                    .ToList();
            }

            if (prefs.TryGetProperty("availabilityPresetsOverridden", out var overridden)
                && (overridden.ValueKind == JsonValueKind.True || overridden.ValueKind == JsonValueKind.False))
            {
                factory.StoredProfile.Preferences.AvailabilityPresetsOverridden = overridden.GetBoolean();
            }

            if (prefs.TryGetProperty("availability", out var availability) && availability.ValueKind == JsonValueKind.Object)
            {
                var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var day in availability.EnumerateObject())
                {
                    if (day.Value.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }

                    map[day.Name] = day.Value.EnumerateArray()
                        .Select(e => e.GetString() ?? "")
                        .Where(s => s.Length > 0)
                        .ToList();
                }

                factory.StoredProfile.Preferences.Availability = map;
            }
        }
    }
}
