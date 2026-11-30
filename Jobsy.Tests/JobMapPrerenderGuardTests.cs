namespace Jobsy.Tests;

/// <summary>
/// Homepage prerenders a sized map shell and starts MapLibre immediately
/// so the first paint is a filled map, not an empty placeholder.
/// </summary>
public class JobMapPrerenderGuardTests
{
    [Fact]
    public void Home_does_not_chain_map_assets_from_the_document()
    {
        var home = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "Pages", "BanenkaartSsr.razor"));
        Assert.Contains("ExcludeFromInteractiveRouting", home);
        Assert.Contains("NoBlazorRuntime", home);
        Assert.DoesNotContain("images/maps/nl-preview.webp", home);
        Assert.DoesNotContain("prerender: false", home);
        Assert.DoesNotContain("/lib/leaflet/leaflet.min.js", home);
        Assert.DoesNotContain("/lib/leaflet/leaflet.css", home);
        Assert.DoesNotContain("lib/maplibre/maplibre-gl.css", home);
        Assert.DoesNotContain("lib/maplibre/maplibre-gl-csp.js", home);
        Assert.DoesNotContain("jobMap.min.js", home);

        var maps = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("lib/maplibre/maplibre-gl-csp.js", maps);
        Assert.Contains("jobMap.min.js", maps);
        Assert.Contains("ensure: ensure", maps);
        Assert.Contains("link.media = \"print\"", maps);
        Assert.Contains("loadScriptsParallel", maps);
        Assert.Contains("preloadScripts", maps);
        Assert.Contains("fetchpriority\", \"high\"", maps);
        Assert.Contains("jobMap.boot", maps);
        Assert.Contains("jobsyMapLibre.min.js?v=", maps);
        Assert.DoesNotContain("warmDiscovery", maps);
        Assert.DoesNotContain("jobsyMapsAfterFirstPaint", maps);
    }

    [Fact]
    public void Job_map_exposes_isAlive_for_detached_map_containers()
    {
        var js = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobMap.js"));
        Assert.Contains("function isAlive()", js);
        Assert.Contains("NL_BOUNDS", js);
        Assert.Contains("removeOutsideVisibleBounds: false", js);
        Assert.Contains("NL_CENTER", js);
        Assert.DoesNotContain("map.setView([52.07, 4.28], 11)", js);
        Assert.DoesNotContain("center: NL_CENTER", js);
        Assert.DoesNotContain("map.fitBounds(NL_BOUNDS", js);
        Assert.DoesNotContain("map.setView(NL_CENTER", js);
        Assert.Contains("function boot(", js);
        Assert.Contains("readBootPayload", js);
        Assert.Contains("jobsy-map-boot", js);
        Assert.Contains("let live", js);
        Assert.Contains("alreadyPinned", js);
        Assert.Contains("adoptMapContainer", js);
        Assert.Contains("pinsCachedPayload", js);
        Assert.Contains("mapCreateCount", js);
        Assert.Contains("__testGetMapCreateCount", js);
        Assert.Contains("pinsEtag = null", js);
        Assert.Contains("Start the map from #jobsy-map-boot", js);
        Assert.Contains("fitMapToVacancies", js);
        Assert.Contains("lockCamera", js);
        Assert.Contains("openingCamera", js);
        Assert.Contains("readFilledOrigin", js);
        Assert.Contains("FILLED_LOCATION_ZOOM = 12", js);
        Assert.Contains("preferFilledLocation", js);
        Assert.Contains("jumpToLocation", js);
        Assert.Contains("safeJumpTo", js);
        Assert.Contains("safeEaseTo", js);
        Assert.Contains("fitToOriginRings", js);
        Assert.Contains("ROAD_CIRCUITY", js);
        Assert.Contains("Fiets: 1.7", js);
        Assert.Contains("overlayFitPadding", js);
        Assert.Contains("scheduleTravelRingRedraw", js);
        Assert.Contains("onTravelRingStyleData", js);
        Assert.Contains("deferMapReveal", js);
        Assert.Contains("finishOpeningFrame", js);
        Assert.Contains("jobsy-travel-rings", js);
        Assert.Contains("sourceId + \"-halo\"", js);
        Assert.Contains("highlight-carousel--map", js);
        Assert.Contains("collectVacancyPoints", js);
        Assert.Contains("ensureVacancyTiles", js);
        Assert.Contains("firstSizedFit", js);
        Assert.DoesNotContain("openingViewUntil", js);
        Assert.DoesNotContain("No default NL view", js);
        var initIdx = js.IndexOf("function init(elementId, vacancies, options)", StringComparison.Ordinal);
        var initEnd = js.IndexOf("function locateIconHtml", initIdx, StringComparison.Ordinal);
        Assert.True(initIdx > 0 && initEnd > initIdx);
        var initFn = js[initIdx..initEnd];
        Assert.DoesNotContain("jumpToLocation", initFn);
        Assert.DoesNotContain("fitMapToVacancies", initFn);
        Assert.Contains("setOrigin(filledOrigin.lat", initFn);
        Assert.Contains("pinsUrl", initFn);
        Assert.Contains("fetchPins", initFn);
        Assert.Contains("normalizePin", js);
        var setVacanciesInInit = js.IndexOf("setVacancies(seedPins)", initIdx, StringComparison.Ordinal);
        if (setVacanciesInInit < 0)
        {
            setVacanciesInInit = js.IndexOf("setVacancies(", initIdx, StringComparison.Ordinal);
        }
        var tilesAfterVacancies = js.IndexOf("ensureVacancyTiles();", setVacanciesInInit, StringComparison.Ordinal);
        Assert.True(setVacanciesInInit > initIdx && tilesAfterVacancies > setVacanciesInInit);

        var setStart = js.IndexOf("function setVacancies(vacancies)", StringComparison.Ordinal);
        var setEnd = js.IndexOf("function reloadPins", StringComparison.Ordinal);
        if (setEnd < 0)
        {
            setEnd = js.IndexOf("function ensureOriginMarker", StringComparison.Ordinal);
        }
        Assert.True(setStart > 0 && setEnd > setStart);
        Assert.DoesNotContain("fitMapToVacancies", js[setStart..setEnd]);

        var originStart = js.IndexOf("function setOrigin(lat, lng, travel)", StringComparison.Ordinal);
        var originEnd = js.IndexOf("function setTravelOptions", StringComparison.Ordinal);
        Assert.True(originStart > 0 && originEnd > originStart);
        Assert.DoesNotContain("fitMapToVacancies", js[originStart..originEnd]);
        Assert.Contains("fitToOriginRings", js[originStart..originEnd]);
        Assert.Contains("container.isConnected", js);
        var exportStart = js.IndexOf("    return {\n        boot,", StringComparison.Ordinal);
        Assert.True(exportStart > 0, "jobMap public export block");
        Assert.Contains("isAlive", js[exportStart..], StringComparison.Ordinal);
        Assert.Contains("maplibregl", js);
        Assert.Contains("Bekijk deze baan", js);
        Assert.Contains("map-popup--calm", js);
    }

    [Fact]
    public void Job_map_popups_anchor_bottom_and_center_on_the_marker()
    {
        var js = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobMap.js"));
        Assert.Contains("anchor: \"bottom\"", js);
        Assert.Contains("JOB_POPUP_OFFSET", js);
        Assert.Contains("CLUSTER_POPUP_OFFSET", js);
        Assert.Contains("bottom: [0, -18]", js);
        Assert.Contains("bottom: [0, -23]", js);
        Assert.Contains("popup.setOffset", js);
        Assert.DoesNotContain("offset: 22", js);
        Assert.Contains("function centerPopupInView", js);
        Assert.Contains("isFeaturedVacancy", js);
        Assert.Contains("job-map-popup--featured", js);
        Assert.Contains("featured-job", js);
        Assert.Contains("syncFeaturedPopupClass", js);
        Assert.Contains("v.highlighted === true || v.isFeatured === true", js);
        Assert.Contains("map.panBy", js);
        Assert.Contains("highlight-carousel--map", js);
        Assert.Contains("map-popup__type-chip", js);
        Assert.Contains("job-map-popup--with-type", js);
        Assert.DoesNotContain("map-popup__badge--type", js);

        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "app.css"));
        Assert.Contains("maplibregl-popup-anchor-bottom .maplibregl-popup-tip", css);
        Assert.Contains("align-self: center", css);
        Assert.Contains("border-top-color: var(--surface)", css);
        Assert.Contains(".map-popup__type-chip", css);
        Assert.Contains(".job-map-popup--with-wages > .map-popup__type-chip", css);
        Assert.Contains("right: 62px", css);

        var bindStart = js.IndexOf("function bindClusterPopupInteractions", StringComparison.Ordinal);
        var bindEnd = js.IndexOf("function eventTargetInsidePopup", StringComparison.Ordinal);
        Assert.True(bindStart >= 0 && bindEnd > bindStart);
        var bindFn = js[bindStart..bindEnd];
        Assert.DoesNotContain("centerPopupInView", bindFn);
        Assert.Contains("job-popup-featured-glow", css);
        var banenkaart = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "features", "banenkaart.css"));
        Assert.Contains("max-height: min(60vh, 420px)", banenkaart);
        Assert.Contains("height: auto", banenkaart);
        Assert.Contains(".job-map-popup--featured .map-popup::before", css);
        Assert.Contains("pointer-events: none", css[css.IndexOf(".job-map-popup--featured .map-popup::before", StringComparison.Ordinal)..]);
    }

    [Fact]
    public void Job_map_uses_openfreemap_vector_styles_and_keeps_osm_attribution()
    {
        var helper = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobsyMapLibre.js"));
        Assert.Contains("https://tiles.openfreemap.org/styles/liberty", helper);
        Assert.DoesNotContain("https://tiles.openfreemap.org/styles/bright", helper);
        Assert.Contains("fill-extrusion", helper);
        Assert.Contains("pitch: 50", helper);
        // ODbL: compact attribution with OpenStreetMap credit (desktop expands via syncAttributionCompact).
        Assert.Contains("customAttribution", helper);
        Assert.Contains("openstreetmap.org/copyright", helper);
        Assert.Contains("preferCompactAttribution", helper);
        Assert.Contains("maplibreLogo: false", helper);
        Assert.Contains("cooperativeGestures: false", helper);
        Assert.Contains("dragPan: true", helper);
        Assert.Contains("touchAction", helper);
        Assert.Contains("3D-kaart", helper);
        Assert.DoesNotContain("3D / Bright", helper);
        Assert.Contains("syncStyleToggle", helper);
        Assert.Contains("return \"liberty\"", helper);
        // Logo may be stripped; attribution must not be removed from the DOM.
        var hideStart = helper.IndexOf("function hideChrome(map)", StringComparison.Ordinal);
        var hideEnd = helper.IndexOf("function findBuildingSourceLayer", hideStart, StringComparison.Ordinal);
        Assert.True(hideStart > 0 && hideEnd > hideStart);
        var hideFn = helper[hideStart..hideEnd];
        Assert.Contains("maplibregl-ctrl-logo", hideFn);
        Assert.DoesNotContain("maplibregl-ctrl-attrib", hideFn);

        var createStart = helper.IndexOf("function createMap(container, options)", StringComparison.Ordinal);
        var createEnd = helper.IndexOf("        return map;", createStart, StringComparison.Ordinal);
        Assert.True(createStart > 0 && createEnd > createStart);
        var createFn = helper[createStart..createEnd];
        Assert.Contains("center: options.center", createFn);
        Assert.Contains("zoom: options.zoom", createFn);
        Assert.Contains("controlsPosition", createFn);
        Assert.Contains("options.controls !== false", createFn);
        Assert.Contains("options.touchZoomRotate !== false", createFn);
        Assert.DoesNotContain("applyCameraForStyle", createFn);

        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "app.css"));
        Assert.Contains("maplibregl-ctrl-attrib", css);
        // Logo stays hidden; attribution rules must not force display:none on .maplibregl-ctrl-attrib.
        var attribRuleStart = css.IndexOf(".job-map .maplibregl-ctrl-attrib,", StringComparison.Ordinal);
        Assert.True(attribRuleStart >= 0);
        var attribBlock = css[attribRuleStart..(attribRuleStart + 400)];
        Assert.DoesNotContain("display: none !important", attribBlock);
        Assert.Contains(".job-map .maplibregl-ctrl-logo", css);
        Assert.Contains("job-map-style-switch", css);
        Assert.Contains("maplibregl-ctrl-bottom-right", css);
        Assert.Contains("bottom: 58px", css);
        Assert.Contains(".job-map-style-switch__btn.is-on", css);
        Assert.Contains("touch-action: none", css);
        Assert.Contains("#job-map", css);
        Assert.Contains("min-height: 55dvh", css);

        var app = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "App.razor"));
        Assert.DoesNotContain(".maplibregl-ctrl-attrib, .maplibregl-compact { display: none", app);
    }

    [Fact]
    public void Logo_images_have_a_lobsy_onerror_fallback()
    {
        var app = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "App.razor"));
        Assert.Contains("jobsyLogoFallback", app);
        Assert.Contains("/images/brand/lobsy-256.webp", app);
        Assert.Contains("/images/brand/lobsy-128.png", app);

        var photo = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "VacancyPhoto.razor"));
        Assert.Contains("data-logo-fallback=\"photo\"", photo);
        Assert.Contains("data-fallback-src", photo);
        Assert.DoesNotContain("onerror=", photo);

        var logo = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "LobsyLogo.razor"));
        Assert.Contains("data-logo-fallback", logo);
        Assert.DoesNotContain("onerror=", logo);

        var js = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobMap.js"));
        Assert.Contains("data-logo-fallback=\\\"photo\\\"", js);
        Assert.Contains("data-fallback-src", js);
        Assert.DoesNotContain("onerror=", js);

        Assert.Contains("isPhotoFallback", app);
        Assert.Contains("data-fallback-src", app);
    }

    [Fact]
    public void App_shell_does_not_load_unpkg_or_map_engine_on_every_page()
    {
        var app = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "App.razor"));
        var critical = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "critical.css"));
        Assert.DoesNotContain("unpkg.com", app);
        Assert.Contains("js/app-core.js", app);
        Assert.Contains("defer", app);
        Assert.True(
            app.Contains("js/app-core.js?v=", StringComparison.Ordinal)
            || app.Contains("WwwrootAssetCatalog.Url(\"js/app-core.js\")", StringComparison.Ordinal),
            "App.razor must reference versioned app-core.js");
        Assert.Equal(
            AssetVersions.Version("js/app-core.js"),
            Jobsy.Web.Hosting.WwwrootAssetCatalog.Version("js/app-core.js"));
        Assert.Contains("css/app.min.css", app);
        Assert.Contains("css/critical.css", app);
        Assert.DoesNotContain("<style", app, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("media=\"print\"", app);
        Assert.Contains("data-app-css", app);
        Assert.Contains("jobsyLogoFallback", app);
        Assert.Contains("#job-map", critical);
        Assert.Contains("min-height: 55dvh", critical);
        Assert.Contains("--map-land:#f8f4f0", critical);
        Assert.Contains(".map-stage.is-live .job-map-placeholder", critical);
        Assert.Contains(".lobsy-watermarks { display: none; }", critical);
        Assert.Contains(".app-shell:has(.jobsy-discovery) .lobsy-watermarks", critical);
        Assert.Contains("maplibregl-ctrl-logo", critical);
        Assert.Contains(".jobsy-chrome { display: none; }", critical);
        Assert.DoesNotContain("lib/leaflet/leaflet.min.js", app);
        Assert.DoesNotContain("lib/leaflet/leaflet.css", app);
        Assert.DoesNotContain("lib/maplibre/maplibre-gl.js", app);
        Assert.DoesNotContain("rel=\"stylesheet\" href=\"/lib/maplibre/maplibre-gl.css", app, StringComparison.Ordinal);
        Assert.DoesNotContain("rel=\"stylesheet\" href=\"lib/maplibre/maplibre-gl.css", app, StringComparison.Ordinal);
        Assert.DoesNotContain("<script src=\"https://unpkg.com/leaflet", app);

        var bundle = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "app-core.js"));
        Assert.Contains("pending[kind] = null", bundle);
        Assert.Contains("discovery", bundle);
        Assert.Contains("maplibre-gl-csp.js", bundle);
        Assert.Contains("fetchpriority", bundle);
        // MapLibre boot waits for Blazor circuit or idle (Safari: 1500 ms fallback).
        Assert.Contains("whenAfterFirstPaint", bundle);
        Assert.Contains("whenCircuitReady", bundle);
        Assert.Contains("requestIdleCallback", bundle);
        Assert.DoesNotContain("ensureAfterPaint", bundle);
    }

    [Fact]
    public void Discovery_reinitializes_map_when_leaflet_node_is_dead()
    {
        var discovery = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "VacancyDiscovery.razor"));
        Assert.Contains("jobMap.isAlive", discovery);
        Assert.Contains("Keep going — map init must not wait on geo helpers.", discovery);

        var afterRender = discovery.IndexOf("OnAfterRenderAsync(bool firstRender)", StringComparison.Ordinal);
        Assert.True(afterRender > 0);
        Assert.Contains("_mapHostReady", discovery);
        Assert.Contains("ResolveOpeningView", discovery);
        Assert.Contains("LoadMapViewAsync", discovery);
        Assert.Contains("[\"view\"]", discovery);
        Assert.Contains("preferFilledLocation", discovery);
        Assert.Contains("VacancyMapViewCalculator.ResolveOpening", discovery);
        Assert.Contains("CenterMapOnFilledLocationAsync", discovery);
        Assert.Contains("fitToOriginRings", discovery);
        Assert.Contains("RegionHost.EnsureInitializedAsync", discovery);
        Assert.DoesNotContain("await RegionHost.EnsureInitializedAsync();", discovery);
        Assert.Contains("FilledLocationZoom", discovery);
        var afterRenderEnd = discovery.IndexOf("private async Task MeasureViewportAsync", afterRender, StringComparison.Ordinal);
        Assert.True(afterRenderEnd > afterRender);
        var afterRenderFn = discovery[afterRender..afterRenderEnd];
        var measureCall = afterRenderFn.IndexOf("await MeasureViewportAsync();", StringComparison.Ordinal);
        var firstInit = afterRenderFn.IndexOf("await TryInitJobMapAsync();", StringComparison.Ordinal);
        var extraInit = afterRenderFn.IndexOf("await TryInitJobMapAsync();", firstInit + 1, StringComparison.Ordinal);
        Assert.True(measureCall >= 0 && firstInit > measureCall && extraInit < 0);
        var geoHydrate = discovery.IndexOf("ResolveLaunchOriginAsync", afterRender, StringComparison.Ordinal);
        Assert.True(geoHydrate > afterRender);
        var launchDone = discovery.IndexOf("_launchHydrationDone = true", geoHydrate, StringComparison.Ordinal);
        Assert.True(launchDone > geoHydrate);
        Assert.DoesNotContain("CenterMapOnFilledLocationAsync", discovery[geoHydrate..launchDone]);
        // Session/home/stored origin resolution (and ensureLocationOnLaunch) lives in ResolveLaunchOriginAsync.
        Assert.Contains("jobsyGeo.ensureLocationOnLaunch", discovery, StringComparison.Ordinal);
        Assert.Contains("jobsyGeo.getSessionOrigin", discovery, StringComparison.Ordinal);
        var hydrateCatch = discovery.IndexOf("catch (JSException)", launchDone, StringComparison.Ordinal);
        Assert.True(hydrateCatch > launchDone);
        var hydrateSlice = discovery[hydrateCatch..(hydrateCatch + 180)];
        Assert.DoesNotContain("return;", hydrateSlice);

        var isAliveIdx = discovery.IndexOf("jobMap.isAlive", afterRender, StringComparison.Ordinal);
        Assert.True(isAliveIdx > afterRender);
        var aliveCatch = discovery.IndexOf("catch (JSException)", isAliveIdx, StringComparison.Ordinal);
        Assert.True(aliveCatch > isAliveIdx);
        var aliveCatchSlice = discovery[aliveCatch..(aliveCatch + 220)];
        Assert.Contains("do not tear down a live map", aliveCatchSlice);
        Assert.DoesNotContain("_mapReady = false", aliveCatchSlice);
    }

    [Fact]
    public void Vacancy_detail_map_is_a_square_block_centered_on_the_vacancy()
    {
        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "app.css"));
        var wrapStart = -1;
        for (var searchFrom = 0; ;)
        {
            var hit = css.IndexOf(".vacancy-location__map-wrap {", searchFrom, StringComparison.Ordinal);
            if (hit < 0)
            {
                break;
            }

            var wrapEnd = css.IndexOf('}', hit);
            var candidate = css[hit..wrapEnd];
            if (candidate.Contains("aspect-ratio: 1 / 1", StringComparison.Ordinal))
            {
                wrapStart = hit;
                break;
            }

            searchFrom = hit + 1;
        }

        Assert.True(wrapStart > 0);
        var wrapEndFinal = css.IndexOf('}', wrapStart);
        var wrap = css[wrapStart..wrapEndFinal];
        Assert.Contains("aspect-ratio: 1 / 1", wrap);
        Assert.Contains("min(100%, 16.5rem)", wrap);
        Assert.DoesNotContain("height: 240px", wrap);

        Assert.Contains(".vacancy-media--split", css);
        Assert.Contains("minmax(0, 1fr) 16.5rem", css);
        Assert.Contains(".vacancy-media:not(.vacancy-media--split) .detail-card__image", css);
        Assert.Contains("max-height: 16.5rem", css);
        Assert.Contains("align-items: center", css[css.IndexOf(".vacancy-location__actions {", StringComparison.Ordinal)..]);
        Assert.Contains(".vacancy-location__eta", css);
        Assert.Contains(".apply-panel--guest", css);
        Assert.DoesNotContain("text-transform: uppercase", css[css.IndexOf(".vacancy-location__transport {", StringComparison.Ordinal)..(css.IndexOf(".vacancy-location__transport {", StringComparison.Ordinal) + 400)]);

        var detail = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "Components", "Pages", "VacancyDetail.razor"));
        Assert.Contains("kb-detail", detail, StringComparison.Ordinal);
        Assert.Contains("kb-travel-card", detail, StringComparison.Ordinal);
        Assert.Contains("vacancy-detail-map", detail, StringComparison.Ordinal);
        Assert.Contains("detail-card--pending", detail);
        Assert.Contains("PersistentComponentState", detail);
        Assert.Contains("panel-page--vacancy", detail);
        Assert.Contains("keepPrerendered", detail);
        Assert.Contains("GetVacancyTravelAsync", detail);
        Assert.Contains("apply-panel--guest", detail);
        Assert.DoesNotContain("Vacancy.ProximityWink", detail);
        Assert.DoesNotContain("± @_vacancy.TravelMinutes", detail);
        // File 06 layout: photo → title → travel slot → description.
        var photoIdx = detail.IndexOf("kb-detail__photo", StringComparison.Ordinal);
        var titleIdx = detail.IndexOf("<h1>@_vacancy.Title</h1>", StringComparison.Ordinal);
        var travelSlotIdx = detail.IndexOf("@TravelCardFragment", StringComparison.Ordinal);
        var bodyIdx = detail.IndexOf("detail-card__body", StringComparison.Ordinal);
        Assert.True(photoIdx > 0 && titleIdx > photoIdx && travelSlotIdx > titleIdx && bodyIdx > travelSlotIdx,
            "Photo, title, travel card and description must follow the kb-detail order.");

        var kbCss = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "css", "features", "kandidaat-banen.css"));
        Assert.Contains(".kb-travel-card__map", kbCss, StringComparison.Ordinal);

        var js = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "vacancyDetailMap.js"));
        Assert.Contains("styleKey: \"liberty\"", js);
        Assert.Contains("controls: false", js);
        Assert.Contains("touchZoomRotate: false", js);
        Assert.Contains("vacancy-detail-marker", js);
        Assert.Contains("center: [useLng, useLat]", js);
        Assert.Contains("setLngLat([currentLng, currentLat])", js);
        Assert.DoesNotContain("minHeight = \"200px\"", js);
    }

    [Fact]
    public void Job_map_keeps_3d_toggle_with_zoom_above_locate()
    {
        var js = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobMap.js"));
        Assert.Contains("controlsPosition: \"bottom-right\"", js);

        var helper = File.ReadAllText(Path.Combine(FindRepoRoot(), "Jobsy.Web", "wwwroot", "js", "jobsyMapLibre.js"));
        Assert.Contains("StyleSwitchControl", helper);
        Assert.Contains("maplibregl-ctrl-group job-map-style-switch", helper);
        Assert.Contains("bottom-right", helper);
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
