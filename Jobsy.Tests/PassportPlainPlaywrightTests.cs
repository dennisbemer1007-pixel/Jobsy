using System.Text.Json;
using Jobsy.Core.Rules;
using Jobsy.Tests.E2e;
using Jobsy.Web.Models;
using Microsoft.Playwright;

namespace Jobsy.Tests;

/// <summary>
/// Plain kandidaat paspoort (new + halfway) and the plain Tests page at 1280 and 390:
/// one navigation, no worlds or metaphors, real result fields only, every link reachable.
/// </summary>
[Collection("PlaywrightSmoke")]
public sealed class PassportPlainPlaywrightTests : IAsyncLifetime
{
    private static readonly string[] Metaphors =
        ["Strand", "Kust", "Rotsen", "Diepte", "schelp", "Schelp", "Kompas", "lagen schild", "Moment 0", "schaal", "Ontdekkingsreis"];

    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public async ValueTask InitializeAsync()
    {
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
    }

    [Theory]
    [InlineData(1280, 800, false)]
    [InlineData(390, 844, true)]
    public async Task New_candidate_sees_welcome_and_one_big_first_step(int width, int height, bool mobile)
    {
        await using var factory = CreateFactory(halfway: false);
        var page = await OpenAsync(factory, width, height, mobile, "/candidate/paspoort");

        var title = await page.GetByTestId("passport-home-title").InnerTextAsync();
        Assert.StartsWith("Welkom, Sanne", title, StringComparison.Ordinal);
        var cta = page.GetByTestId("passport-next-step-cta");
        Assert.Contains("Stap 1: Doe de korte test", await cta.InnerTextAsync(), StringComparison.Ordinal);
        Assert.Equal(0, await page.GetByTestId("passport-progress").CountAsync());
        Assert.Equal(0, await page.GetByTestId("passport-results").CountAsync());
        Assert.Equal(4, await page.Locator("[data-testid=passport-steps] li").CountAsync());

        await AssertPlainPageAsync(page, mobile);
        await CaptureAsync(page, "paspoort-nieuw", width);

        await cta.ClickAsync();
        await page.WaitForURLAsync(u => !u.EndsWith("/candidate/paspoort", StringComparison.Ordinal), new() { Timeout = 60_000 });
        Assert.Contains("step=7", page.Url, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(1280, 800, false)]
    [InlineData(390, 844, true)]
    public async Task Halfway_candidate_sees_progress_next_step_and_real_results(int width, int height, bool mobile)
    {
        await using var factory = CreateFactory(halfway: true);
        var page = await OpenAsync(factory, width, height, mobile, "/candidate/paspoort");

        Assert.StartsWith("Welkom terug, Sanne", await page.GetByTestId("passport-home-title").InnerTextAsync(), StringComparison.Ordinal);
        Assert.Contains("2 van 4 stappen klaar", await page.GetByTestId("passport-progress").InnerTextAsync(), StringComparison.Ordinal);
        Assert.Contains("stap 3", await page.GetByTestId("passport-next-step-cta").InnerTextAsync(), StringComparison.OrdinalIgnoreCase);
        var results = await page.GetByTestId("passport-results").InnerTextAsync();
        Assert.Contains("Dit kwam uit je korte test", results, StringComparison.Ordinal);
        Assert.Equal(2, await page.Locator("[data-testid=passport-steps] li.is-done").CountAsync());

        var card = await page.Locator(".pp-passport").InnerTextAsync();
        Assert.Contains("Middelburg", card, StringComparison.Ordinal);
        Assert.Contains("Sanne de Vries", card, StringComparison.Ordinal);
        Assert.Equal("SV", (await page.Locator(".pp-avatar").InnerTextAsync()).Trim());
        Assert.Equal("Gegevens aanpassen", (await page.GetByTestId("passport-edit-data").InnerTextAsync()).Trim());

        await AssertPlainPageAsync(page, mobile);
        await CaptureAsync(page, "paspoort-halverwege", width);

        foreach (var (tab, expectedTitle) in new[] { ("tests", "Mijn tests"), ("proof", "Bewijzen en cv"), ("fit", "Past deze baan bij mij?") })
        {
            var link = page.Locator($"[data-testid=passport-side-links] a[data-passport-link={tab}]");
            await link.ClickAsync();
            await page.WaitForURLAsync(u => u.Contains("tab=" + tab, StringComparison.OrdinalIgnoreCase), new() { Timeout = 60_000 });
            await page.Locator($"[data-testid=passport-page-ssr][data-passport-view={tab}]").WaitForAsync(new() { Timeout = 60_000 });
            Assert.Equal(expectedTitle, (await page.Locator("#passport-sub-title").InnerTextAsync()).Trim());
            await AssertPlainPageAsync(page, mobile);
            await page.GetByTestId("passport-back-home").ClickAsync();
            await page.GetByTestId("passport-home-title").WaitForAsync(new() { Timeout = 60_000 });
        }
    }

    [Theory]
    [InlineData(1280, 800, false)]
    [InlineData(390, 844, true)]
    public async Task Tests_nav_item_opens_plain_list_of_tests_with_status(int width, int height, bool mobile)
    {
        await using var factory = CreateFactory(halfway: true);
        factory.DiscoveryOverviewCompetencyAnswered = 25;
        factory.DiscoveryOverviewCareerAnswered = OnboardingWizardCatalog.MiniLevelCount;
        factory.DiscoveryOverviewCultureAnswered = 2;
        factory.DiscoveryOverviewValuesAnswered = 0;
        var page = await OpenAsync(factory, width, height, mobile, "/candidate/paspoort");

        var nav = mobile
            ? page.Locator("nav.bottom-nav a[href='/candidate/ontdekkingsreis']")
            : page.Locator("[data-testid=candidate-header-nav] a[href='/candidate/ontdekkingsreis']");
        Assert.Equal("Tests", (await nav.InnerTextAsync()).Trim());
        await nav.ClickAsync();
        await page.GetByTestId("discovery-overview-route").WaitForAsync(new() { Timeout = 60_000 });

        Assert.Equal("Jouw tests", (await page.Locator("[data-testid=discovery-overview-route] h1").InnerTextAsync()).Trim());
        var rows = page.Locator("[data-testid=discovery-tests-list] li");
        Assert.Equal(4, await rows.CountAsync());
        var list = await page.GetByTestId("discovery-tests-list").InnerTextAsync();
        Assert.Contains("Klaar", list, StringComparison.Ordinal);
        Assert.Contains("2 van", list, StringComparison.Ordinal);
        Assert.Contains("Nog niet gedaan", list, StringComparison.Ordinal);

        await AssertPlainPageAsync(page, mobile);
        await CaptureAsync(page, "tests-pagina", width);

        var start = rows.Nth(3).Locator("a.pp-btn").First;
        await start.ClickAsync();
        await page.WaitForURLAsync(u => u.Contains("stap=10", StringComparison.OrdinalIgnoreCase), new() { Timeout = 60_000 });
    }

    private static OnboardingClientStepsPlaywrightSupport.ClientStepsWebFactory CreateFactory(bool halfway)
    {
        var factory = new OnboardingClientStepsPlaywrightSupport.ClientStepsWebFactory
        {
            WelcomeDismissed = true,
            FinishReached = true,
            OnboardingComplete = true,
            CandidatePassportEnabled = true,
            SavedStep = 10,
        };
        factory.StubLikedVacancyIds.Clear();
        factory.StoredProfile.FirstName = "Sanne";
        factory.StoredProfile.LastName = "de Vries";
        factory.StoredProfile.FullName = "Sanne de Vries";
        factory.StoredProfile.Preferences ??= new();

        if (halfway)
        {
            factory.StoredProfile.TestAiConsentAt = DateTime.UtcNow;
            factory.StoredProfile.Preferences.HomeAddress = "Middelburg";
            factory.StoredProfile.Preferences.MinHoursPerWeek = 24;
            factory.StoredProfile.Preferences.MaxHoursPerWeek = 32;
            factory.StoredProfile.Preferences.MaxTravelMinutes = 30;
            factory.StoredProfile.Preferences.PreferredTransport = TransportLabels.Bike;
            var kompas = PassportDeepOnboardingScreenshotTests.BuildKompas(completed: true);
            kompas.Profile = factory.StoredProfile;
            var json = JsonSerializer.Serialize(kompas, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            factory.KompasJsonOverride = path => path.Contains("/kompas/dna", StringComparison.OrdinalIgnoreCase) ? null : json;
        }
        else
        {
            var empty = JsonSerializer.Serialize(
                new CandidateKompasState { Profile = factory.StoredProfile },
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
            factory.KompasJsonOverride = path => path.Contains("/kompas/dna", StringComparison.OrdinalIgnoreCase) ? null : empty;
        }

        return factory;
    }

    private async Task<IPage> OpenAsync(
        OnboardingClientStepsPlaywrightSupport.ClientStepsWebFactory factory,
        int width,
        int height,
        bool mobile,
        string path)
    {
        var root = factory.EnsureServerAddress();
        var context = await _browser!.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new() { Width = width, Height = height },
            HasTouch = mobile,
            IsMobile = mobile,
            Locale = "nl-NL",
        });
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync(root + "/__test/sign-in?return=" + Uri.EscapeDataString(path));
        await page.GetByTestId("passport-page-ssr").WaitForAsync(new() { Timeout = 90_000 });

        var started = DateTime.UtcNow;
        await page.GotoAsync(root + path, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.GetByTestId("passport-page-ssr").WaitForAsync();
        var elapsed = (DateTime.UtcNow - started).TotalMilliseconds;
        Assert.True(elapsed < 3000, $"{path} took {elapsed:0} ms (max 3000).");
        return page;
    }

    private static async Task AssertPlainPageAsync(IPage page, bool mobile)
    {
        var main = await page.Locator(".pp-plain").First.InnerTextAsync();
        foreach (var word in Metaphors)
        {
            Assert.DoesNotContain(word, main, StringComparison.Ordinal);
        }

        var header = page.Locator("[data-testid=candidate-header-nav]");
        var bottom = page.Locator("nav.bottom-nav");
        if (mobile)
        {
            Assert.True(await bottom.IsVisibleAsync(), "Mobile keeps the bottom bar.");
        }
        else
        {
            Assert.True(await header.IsVisibleAsync(), "Desktop shows the top bar.");
            Assert.False(await bottom.IsVisibleAsync(), "Desktop must not show a second (bottom) bar.");
        }

        var navText = mobile ? await bottom.InnerTextAsync() : await header.InnerTextAsync();
        Assert.True(CountOccurrences(navText, "Carrière") <= 1, "Carrière must appear at most once in the navigation.");
        Assert.Equal(0, await page.Locator("[data-passport-tab-order], .passport-tabs, [data-testid=passport-footer-nav]").CountAsync());

        var emptyLinks = await page.Locator(".pp-plain a").EvaluateAllAsync<int>(
            "els => els.filter(a => !a.getAttribute('href') || a.getAttribute('href') === '#').length");
        Assert.Equal(0, emptyLinks);

        var overflow = await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth + 1");
        Assert.False(overflow, "Page must not scroll sideways.");

        await AssertCoachPlacementAsync(page);
    }

    /// <summary>Shared lobster coach: bottom-right, fully visible, never over a control; content keeps full width.</summary>
    private static async Task AssertCoachPlacementAsync(IPage page)
    {
        await CoachVariantBOverlapAuditSupport.WaitForCoachChromeAsync(page, "passport-plain");
        Assert.Equal(1, await page.Locator("#lobsy-coach-btn").CountAsync());
        Assert.Equal(0, await page.Locator("#lobsy-assistant-launcher-btn").CountAsync());

        var fit = await CoachVariantBOverlapAuditSupport.EvaluateCoachViewportFitAsync(page);
        Assert.False(fit.Skip, "Coach must be shown: " + fit.Reason);
        Assert.True(fit.Ok, "Coach must be fully in view: " + fit.Reason);

        var overlap = await CoachVariantBOverlapAuditSupport.EvaluateOverlapAsync(page);
        Assert.False(overlap.Skip, "Coach must be shown: " + overlap.Reason);
        Assert.True(overlap.Ok, "Coach covers a control: " + overlap.Reason);

        var layout = await page.EvaluateAsync<JsonElement>(
            """
            () => {
              const coach = document.querySelector('#lobsy-coach-btn').getBoundingClientRect();
              const main = document.querySelector('.app-main').getBoundingClientRect();
              return { vw: window.innerWidth, vh: window.innerHeight, coachRight: coach.right, coachBottom: coach.bottom,
                       mainLeft: main.left, mainWidth: main.width };
            }
            """);
        var vw = layout.GetProperty("vw").GetDouble();
        Assert.True(layout.GetProperty("coachRight").GetDouble() > vw * 0.75, "Coach sits on the right.");
        Assert.True(layout.GetProperty("coachBottom").GetDouble() > layout.GetProperty("vh").GetDouble() * 0.6, "Coach sits at the bottom.");
        if (vw < 700)
        {
            Assert.True(layout.GetProperty("mainLeft").GetDouble() <= 1, "Main must start at the left edge.");
            Assert.True(layout.GetProperty("mainWidth").GetDouble() >= vw - 1, "Main must use the full width; coach only adds bottom space.");
        }
    }

    private static int CountOccurrences(string text, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }

    private static async Task CaptureAsync(IPage page, string name, int width)
    {
        var dir = Path.Combine(TestRepo.FindRoot(), "artifacts", "paspoort-na-rebase");
        Directory.CreateDirectory(dir);

        // Viewport shots keep the fixed coach and bottom bar where the user sees them.
        await page.EvaluateAsync("() => window.scrollTo(0, 0)");
        await page.ScreenshotAsync(new() { Path = Path.Combine(dir, $"{name}-{width}.png") });
        await page.EvaluateAsync("() => window.scrollTo(0, document.documentElement.scrollHeight)");
        await page.WaitForTimeoutAsync(150);
        await page.ScreenshotAsync(new() { Path = Path.Combine(dir, $"{name}-{width}-onderaan.png") });
        await page.EvaluateAsync("() => window.scrollTo(0, 0)");
    }
}
