using Microsoft.AspNetCore.Http;

namespace Jobsy.Tests;

/// <summary>
/// Guards the homepage against the TBT/DOM regression: prerendering every job card
/// (~6k nodes) and a late cookie-banner LCP.
/// </summary>
public class BanenkaartPagePerformanceGuardTests
{
    [Fact]
    public void First_paint_app_css_is_render_blocking_and_versioned()
    {
        var app = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "App.razor"));
        var appCssIdx = app.IndexOf("css/app.min.css", StringComparison.Ordinal);
        var appCssLinkStart = app.LastIndexOf("<link", appCssIdx, StringComparison.Ordinal);
        var appCssLinkEnd = app.IndexOf("/>", appCssIdx, StringComparison.Ordinal);
        var appCssLink = app[appCssLinkStart..(appCssLinkEnd + 2)];
        // Versioned app.css is cacheable — load render-blocking to avoid CLS from late styles.
        Assert.DoesNotContain("media=\"print\"", appCssLink);
        Assert.Contains("data-app-css", appCssLink);
        Assert.DoesNotContain("onload=", appCssLink);
        var catalog = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Hosting", "PageAssetCatalog.cs"));
        Assert.Contains("WwwrootAssetCatalog.Url(\"css/app.min.css\")", catalog, StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(Jobsy.Web.Hosting.WwwrootAssetCatalog.Version("css/app.min.css")));

        var home = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "Pages", "BanenkaartSsr.razor"));
        Assert.DoesNotContain("lib/maplibre/maplibre-gl.css", home);
        Assert.DoesNotContain("rel=\"preload\"", home);

        // Map CSS stays non-blocking (print→all) until Zoeken needs it.
        var bundle = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("link.media = \"print\"", bundle);
        Assert.DoesNotContain("link.setAttribute(\"fetchpriority\"", bundle);

        var program = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Program.cs"));
        Assert.Contains("VersionedAssetCacheMiddleware", program);
    }

    [Fact]
    public void Discovery_does_not_render_the_full_card_list_on_the_mobile_map()
    {
        var discovery = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "VacancyDiscovery.razor"));
        Assert.Contains("ShouldRenderVacancyCards", discovery);
        Assert.Contains("_mapPainted && !showMapOnMobile", discovery);
        Assert.Contains("_wideViewport", discovery);
        Assert.Contains("!_wideViewport && !showMapOnMobile", discovery);
        Assert.Contains("VisibleVacancies", discovery);
        Assert.Contains("RendererInfo.IsInteractive", discovery);
        Assert.DoesNotContain("photoEager", discovery);
        Assert.Contains("jobsyViewport.isWide", discovery);
        Assert.Contains("MeasureViewportAsync", discovery);
        Assert.Contains("VacancyCardPageSize = 20", discovery);
        Assert.DoesNotContain("@foreach (var vacancy in SortedVacancies)", discovery);
    }

    [Fact]
    public void First_paint_reserves_homepage_layout_to_avoid_cls()
    {
        var critical = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "critical.css"));
        Assert.Contains(".visually-hidden", critical);
        Assert.Contains(".cookie-consent { position: fixed", critical);
        Assert.Contains(".cookie-consent a { color: #fff; text-decoration: underline", critical);
        Assert.Contains(".bottom-nav { position: fixed", critical);
        Assert.Contains(".lobsy-logo--mark { width: 56px; height: 56px", critical);
        Assert.Contains(".lobsy-logo--horizontal { width: auto; height: 44px", critical);
        Assert.Contains("min-height: 10rem", critical);
        Assert.Contains(".app-header { min-height: 4.25rem; }", critical);
        Assert.Contains("contain: layout", critical);

        var logo = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "LobsyLogo.razor"));
        Assert.Contains("LobsyLogoVariant", logo);
        Assert.Contains("width=\"@Width\"", logo);
        Assert.Contains("height=\"@Height\"", logo);
        Assert.DoesNotContain("width=\"128\"", logo);
    }

    [Fact]
    public void Cookie_consent_hides_known_choice_before_paint()
    {
        var app = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "App.razor"));
        Assert.Contains("Jobsy.CookieConsent", app);
        Assert.Contains("cookie-consent-known", app);

        var banner = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "CookieConsentBanner.razor"));
        Assert.Contains("private bool _visible = true", banner);
        Assert.DoesNotContain("cookie-consent__mascot", banner);
        Assert.Contains("CookieConsent.", banner);
        Assert.DoesNotContain("Accepteer analytics", banner);
        Assert.Contains("cookie-consent__privacy", banner);
        Assert.DoesNotContain("class=\"auth-link\"", banner);

        var consentJs = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("cookie-consent-known", consentJs);
        Assert.Contains("jobsyViewport", consentJs);

        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "app.css"));
        Assert.Contains("html.cookie-consent-known .cookie-consent", css);
        Assert.Contains("contain: layout paint style", css);
        var privacyRule = css.IndexOf(".cookie-consent a.cookie-consent__privacy {", StringComparison.Ordinal);
        Assert.True(privacyRule > 0);
        var privacyBlock = css[privacyRule..(privacyRule + 180)];
        Assert.Contains("color: #fff", privacyBlock);
        Assert.Contains("text-decoration: underline", privacyBlock);
    }

    [Fact]
    public void Discovery_prerenders_a_map_shell_and_starts_maplibre_immediately()
    {
        var discovery = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "VacancyDiscovery.razor"));
        Assert.Contains("job-map-placeholder", discovery);
        Assert.DoesNotContain("images/maps/nl-preview.webp", discovery);
        Assert.DoesNotContain("job-map-placeholder__pins", discovery);
        Assert.DoesNotContain("MapPreviewPins", discovery);
        Assert.Contains("EnsureDiscoveryAsync", discovery);
        Assert.DoesNotContain("EnsureDiscoveryAfterPaintAsync", discovery);
        Assert.Contains("TryInitJobMapAsync", discovery);
        Assert.DoesNotContain("job-map-placeholder__status", discovery);
        Assert.Contains("if (!RendererInfo.IsInteractive)", discovery);
        Assert.Contains("jobsy-map-boot", discovery);
        Assert.Contains("MapBootPinsJson", discovery);
        // Prerender must not load/persist the full vacancy catalog (2 MB hub limit).
        Assert.DoesNotContain("PersistentComponentState", discovery);
        Assert.DoesNotContain("DiscoveryPersistState", discovery);
        var prerenderIdx = discovery.IndexOf("if (!RendererInfo.IsInteractive)", StringComparison.Ordinal);
        Assert.True(prerenderIdx >= 0);
        var interactiveResume = discovery.IndexOf("_ = regionHostTask", prerenderIdx, StringComparison.Ordinal);
        Assert.True(interactiveResume > prerenderIdx);
        var prerenderBlock = discovery[prerenderIdx..interactiveResume];
        Assert.Contains("LoadBootPinsAsync", prerenderBlock);
        Assert.Contains("LoadMapViewAsync", prerenderBlock);
        Assert.DoesNotContain("LoadVacanciesAsync", prerenderBlock);
        Assert.Contains("OperationCanceledException", discovery);
        Assert.Contains("_mapPainted = true", discovery);
        Assert.Contains("OnMapTilesReady", discovery);
        Assert.Contains("_mapPainted = true", discovery);

        var bundle = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.DoesNotContain("ensureAfterPaint", bundle);
        Assert.DoesNotContain("warmDiscovery", bundle);
        Assert.DoesNotContain("jobsyMapsAfterFirstPaint", bundle);
        // Pins HTTP still starts immediately; MapLibre create/style waits for circuit/idle.
        Assert.Contains("whenAfterFirstPaint", bundle);
        Assert.Contains("whenCircuitReady", bundle);
        Assert.Contains("requestIdleCallback", bundle);
        Assert.Contains("fetchpriority", bundle);
        Assert.Contains("loadScriptsParallel", bundle);
        Assert.Contains("first pins do not wait on the Blazor circuit", bundle);
        // Map-loader section must not use IntersectionObserver (list sentinel lives elsewhere in the bundle).
        var mapsStart = bundle.IndexOf("/* === maps-loader.js === */", StringComparison.Ordinal);
        var mapsEnd = bundle.IndexOf("/* === extras-loader.js === */", StringComparison.Ordinal);
        Assert.True(mapsStart >= 0 && mapsEnd > mapsStart);
        Assert.DoesNotContain("IntersectionObserver", bundle[mapsStart..mapsEnd]);

        var preview = Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "images", "maps", "nl-preview.webp");
        Assert.False(File.Exists(preview));

        var layout = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "Layout", "MainLayout.razor"));
        Assert.Contains("RendererInfo.IsInteractive", layout);
        Assert.DoesNotContain("lobsy-watermarks", layout);
        Assert.DoesNotContain("lobsy-watermark", layout);
        Assert.Contains("LobsyAssistantChat", layout);
        Assert.Contains("FeedbackWidget", layout);
    }

    [Fact]
    public void Map_loader_does_not_always_fetch_detail_and_discovery_scripts()
    {
        var maps = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("ensure: ensure", maps);
        Assert.DoesNotContain("ensureAfterPaint", maps);
        Assert.Contains("discoveryScripts", maps);
        Assert.Contains("detailScripts", maps);
        Assert.Contains("setWorkerUrl", maps);
        Assert.Contains("jobMap.min.js", maps);
        Assert.DoesNotContain("/js/jobMap.js?", maps);

        var mapScripts = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Hosting", "MapScripts.cs"));
        Assert.Contains("EnsureDiscoveryAsync", mapScripts);
        Assert.DoesNotContain("EnsureDiscoveryAfterPaintAsync", mapScripts);
        Assert.Contains("EnsureDetailAsync", mapScripts);

        var discovery = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "VacancyDiscovery.razor"));
        Assert.Contains("MapScripts.EnsureDiscoveryAsync(Js)", discovery);
        Assert.DoesNotContain("EnsureDiscoveryAfterPaintAsync", discovery);
        Assert.DoesNotContain("MapScripts.EnsureAsync(Js)", discovery);

        var detail = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "Pages", "VacancyDetail.razor"));
        Assert.Contains("EnsureDetailAsync", detail);
    }

    [Fact]
    public async Task Head_requests_are_rewritten_to_get_and_405_is_coerced()
    {
        string? seenMethod = null;
        var middleware = new Jobsy.Web.Hosting.HeadAsGetMiddleware(ctx =>
        {
            seenMethod = ctx.Request.Method;
            ctx.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
            return Task.CompletedTask;
        });

        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Head;
        await middleware.Invoke(context);

        Assert.Equal(HttpMethods.Get, seenMethod);
        Assert.Equal(HttpMethods.Head, context.Request.Method);
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    [Fact]
    public void Homepage_js_payload_skips_deferred_and_unminified_scripts()
    {
        var root = FindRepoRoot();
        var app = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Components", "App.razor"));
        Assert.Contains("js/app-core.js", app);
        Assert.DoesNotContain("js/feedback.js", app);
        Assert.DoesNotContain("js/app-extras.js", app);

        var core = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("jobsyExtras", core);
        Assert.Contains("lobsyFeedbackEnsure", core);
        Assert.Contains("setWorkerUrl", core);
        Assert.DoesNotContain("window.lobsySessionIdle =", core);
        Assert.DoesNotContain("window.jobsyDownload =", core);
        Assert.DoesNotContain("window.jobsyRichtext =", core);

        var extras = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "app-extras.js"));
        Assert.Contains("window.lobsySessionIdle =", extras);
        Assert.Contains("window.jobsyDownload =", extras);
        Assert.Contains("window.jobsyRichtext =", extras);

        var mapDir = Path.Combine(root, "Jobsy.Web", "wwwroot", "lib", "maplibre");
        Assert.False(File.Exists(Path.Combine(mapDir, "maplibre-gl.js")));
        Assert.True(File.Exists(Path.Combine(mapDir, "maplibre-gl-csp.js")));
        Assert.True(File.Exists(Path.Combine(mapDir, "maplibre-gl-csp-worker.js")));
        Assert.True(new FileInfo(Path.Combine(mapDir, "maplibre-gl-csp.js")).Length < 1_000_000);

        Assert.True(new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "jobMap.min.js")).Length
            < new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "jobMap.js")).Length);
        Assert.True(new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "jobsyMapLibre.min.js")).Length
            < new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "js", "jobsyMapLibre.js")).Length);
        Assert.True(new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "css", "app.min.css")).Length
            < new FileInfo(Path.Combine(root, "Jobsy.Web", "wwwroot", "css", "app.css")).Length);

        var appRazor = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Components", "App.razor"));
        Assert.Contains("css/app.min.css", appRazor);
        Assert.DoesNotContain("href=\"css/app.css?", appRazor);

        var home = File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Components", "Pages", "BanenkaartSsr.razor"));
        Assert.DoesNotContain("rel=\"preload\"", home);
        Assert.DoesNotContain("lib/maplibre/", home);
        Assert.DoesNotContain("jobMap.min.js", home);
        Assert.Contains("data-banenkaart-ssr", File.ReadAllText(Path.Combine(root, "Jobsy.Web", "Banenkaart", "BanenkaartSsrShells.cs")));

        Assert.False(Directory.Exists(Path.Combine(root, "Jobsy.Web", "wwwroot", "lib", "leaflet")));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found from test base directory.");
    }
}
