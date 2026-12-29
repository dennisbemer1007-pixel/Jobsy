using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using System.Security.Claims;
using System.Text.Json;

namespace Jobsy.Tests.Scholen;

/// <summary>Layout evidence: G78 and VO reis imagine panel at 390 / 768 / 1440.</summary>
[Collection("PlaywrightSmoke")]
public sealed class PupilReisImagineLayoutPlaywrightTests
{
    [Fact]
    public void Leerling_reis_ssr_stylesheet_bundle_includes_scholen_css_for_vo_and_g78()
    {
        var sheets = PageAssetCatalog.StylesheetsForPupilSsr("/leerling/reis");
        Assert.Contains(sheets, s => s.Contains("scholen.css", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(sheets, s => s.Contains("tokens.css", StringComparison.OrdinalIgnoreCase));

        var g78Extra = PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/reis");
        Assert.Single(g78Extra);
        Assert.Contains("leerling-werelden-kies.css", g78Extra[0], StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(true, 390, 844, "g78-390")]
    [InlineData(true, 768, 1024, "g78-768")]
    [InlineData(true, 1440, 900, "g78-1440")]
    [InlineData(false, 390, 844, "vo-390")]
    [InlineData(false, 768, 1024, "vo-768")]
    [InlineData(false, 1440, 900, "vo-1440")]
    public async Task Imagine_panel_layout_no_overlap_with_speak_or_answers(bool groep78, int width, int height, string label)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var repoRoot = RepoRoot();
        var artifactDir = Path.Combine("/opt/cursor/artifacts", "g78-vo-imagine-polish", label);
        Directory.CreateDirectory(artifactDir);

        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.Get(groep78 ? PupilQuestionSet.Groep78 : PupilQuestionSet.Vo);
        var itemId = groep78 ? "9001" : "9101";
        var state = groep78
            ? new PupilProgressStateDto(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "7A",
                "TEST-1",
                PupilCodeStatus.InProgress,
                0,
                60,
                0,
                0,
                false,
                itemId,
                "koraalrif",
                new Dictionary<string, int>(),
                true,
                false,
                false,
                false,
                false,
                [],
                [],
                null,
                null,
                PupilQuestionSet.Groep78,
                JourneyThemeKey: PupilJourneyTheme.ZeeExpeditie)
            : new PupilProgressStateDto(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                "4HAVO",
                "TEST-2",
                PupilCodeStatus.InProgress,
                0,
                100,
                0,
                0,
                false,
                itemId,
                "koraalrif",
                new Dictionary<string, int>(),
                true,
                false,
                false,
                false,
                false,
                [],
                [],
                null,
                null,
                PupilQuestionSet.Vo);

        var body = PupilReisSsrHtml.BuildBody(
            state,
            def,
            culture,
            registry,
            "",
            "/leerling/reis/answer",
            null,
            groep78,
            groep78 ? PupilJourneyTheme.ZeeExpeditie : null);

        var bodyClass = groep78 ? "ll-g78-shell t-zee" : "ll-reis-page";
        var html = "<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\">"
            + "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">"
            + "<base href=\"http://127.0.0.1/\">"
            + "</head><body class=\"" + bodyClass + "\">" + body + "</body></html>";

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        await InstallWwwrootRoutingAsync(page, repoRoot);
        await page.SetContentAsync(html);
        await AddPupilReisStylesAsync(page, repoRoot, groep78);
        await page.AddScriptTagAsync(new PageAddScriptTagOptions
        {
            Path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js")
        });

        var answersStyled = await page.EvaluateAsync<bool>(
            """
            () => {
              const answers = document.querySelector('.answers .ans, .ll-chip');
              const answersOk = !answers || getComputedStyle(answers).borderRadius !== '0px'
                || getComputedStyle(answers).borderTopWidth !== '0px';
              return answersOk;
            }
            """);
        Assert.True(answersStyled, label + " pupil reis styles did not load");

        if (groep78)
        {
            Assert.Equal(0, await page.Locator(".ll-question__head .ll-info-btn").CountAsync());
            Assert.Equal(0, await page.Locator("[data-testid=ll-question-imagine]").CountAsync());
            await page.Locator("[data-testid=ll-g78-coach-imagine]").First.WaitForAsync();

            var coachOverlap = await page.EvaluateAsync<bool>(
                """
                () => {
                  const bubble = document.querySelector('[data-testid=ll-g78-coach]:not([hidden]) .bubble')
                    || document.querySelector('[data-testid=ll-g78-coach-mobile]:not([hidden]) .bubble');
                  const answers = document.querySelector('.answers');
                  const contrast = document.querySelector('.ll-g78-contrast');
                  if (!bubble) return true;
                  const br = bubble.getBoundingClientRect();
                  const targets = [...(answers?.querySelectorAll('.ans') || []), ...(contrast?.querySelectorAll('.ll-g78-contrast__opt') || [])];
                  const gap = 4;
                  for (const el of targets) {
                    const r = el.getBoundingClientRect();
                    const overlapX = r.left < br.right - gap && r.right > br.left + gap;
                    const overlapY = r.top < br.bottom - gap && r.bottom > br.top + gap;
                    if (overlapX && overlapY) return true;
                  }
                  return false;
                }
                """);
            Assert.False(coachOverlap, label + " lobster bubble overlaps answers or statements");

            var imagineBody = await page.Locator(".ll-g78-coach-imagine__body").First.InnerTextAsync();
            Assert.True(imagineBody.Length > 0 && char.IsUpper(imagineBody.Trim()[0]), label + " imagine body should start with a capital letter");

            var lobsterOk = await page.EvaluateAsync<bool>(
                """
                () => {
                  const img = document.querySelector('.ll-g78-coach .lob');
                  return !!img && img.naturalWidth > 0;
                }
                """);
            Assert.True(lobsterOk, label + " coach lobster image should load");
        }
        else
        {
            var stylesLoaded = await page.EvaluateAsync<bool>(
                """
                () => {
                  const btn = document.querySelector('.ll-info-btn');
                  if (!btn) return false;
                  const radius = parseFloat(getComputedStyle(btn).borderRadius);
                  const w = btn.getBoundingClientRect().width;
                  return radius >= w * 0.45;
                }
                """);
            Assert.True(stylesLoaded, label + " VO info button styles did not load");

            await page.Locator(".ll-question__head .ll-info-btn").ClickAsync();
            var panel = page.Locator("#ll-imagine-" + itemId);
            await panel.WaitForAsync();
            await page.WaitForTimeoutAsync(280);

            var overlap = await page.EvaluateAsync<bool>(
                """
                () => {
                  const panel = document.querySelector('.ll-info.is-open, .ll-info:not([hidden])');
                  const speak = document.querySelector('[data-testid="ll-g78-speak-row"]')
                    || document.querySelector('[data-speech-key^="ll-q-"]')?.closest('.qrow');
                  const answers = document.querySelector('.answers, .ll-chips');
                  if (!panel) return false;
                  const pr = panel.getBoundingClientRect();
                  const gap = 4;
                  const speakOk = !speak || speak.getBoundingClientRect().bottom <= pr.top + gap;
                  const answersOk = !answers || answers.getBoundingClientRect().top >= pr.bottom - gap;
                  return !(speakOk && answersOk);
                }
                """);

            Assert.False(overlap, label + " imagine panel overlaps speak row or answers");

            var panelMetrics = await page.EvaluateAsync<JsonElement>(
                """
                () => {
                  const panel = document.querySelector('.ll-info:not([hidden])');
                  const text = panel?.querySelector('.ll-info__text');
                  const lead = panel?.querySelector('.ll-info__lead strong');
                  const btn = document.querySelector('.ll-question__head .ll-info-btn');
                  if (!panel || !text || !btn) {
                    return { ok: false };
                  }
                  const rgb = (css) => {
                    const m = css.match(/rgba?\(\s*(\d+),\s*(\d+),\s*(\d+)/);
                    return m ? [+m[1], +m[2], +m[3]] : [0, 0, 0];
                  };
                  const lum = ([r, g, b]) => {
                    const lin = [r, g, b].map((v) => {
                      const c = v / 255;
                      return c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4);
                    });
                    return 0.2126 * lin[0] + 0.7152 * lin[1] + 0.0722 * lin[2];
                  };
                  const ratio = (fg, bg) => {
                    const L1 = lum(rgb(fg)) + 0.05;
                    const L2 = lum(bg) + 0.05;
                    return L1 > L2 ? L1 / L2 : L2 / L1;
                  };
                  const panelBg = [244, 235, 221];
                  const bodyColor = getComputedStyle(text).color;
                  const leadColor = lead ? getComputedStyle(lead).color : bodyColor;
                  return {
                    ok: true,
                    bodyContrast: ratio(bodyColor, panelBg),
                    leadContrast: ratio(leadColor, panelBg),
                    bodyText: (text.textContent || '').trim()
                  };
                }
                """);

            Assert.True(panelMetrics.GetProperty("ok").GetBoolean(), label + " panel metrics missing");
            Assert.True(panelMetrics.GetProperty("bodyContrast").GetDouble() >= 4.5, label + " body contrast");
            var bodyText = panelMetrics.GetProperty("bodyText").GetString() ?? "";
            Assert.DoesNotContain("Stel je voor:", bodyText, StringComparison.OrdinalIgnoreCase);
            Assert.True(bodyText.Length > 0 && char.IsUpper(bodyText[0]), label + " imagine body should start with a capital letter");
        }

        if (!groep78)
        {
            var coachCueOk = await page.EvaluateAsync<bool>(
                """
                () => {
                  const cue = document.querySelector('[data-testid="ll-coach-cue"]');
                  const card = document.querySelector('.ll-card.ll-question');
                  if (!cue || !card || !card.contains(cue)) return false;
                  const display = getComputedStyle(cue).display;
                  if (window.innerWidth >= 900) return display === 'none';
                  return display !== 'none';
                }
                """);
            Assert.True(coachCueOk, label + " coach cue should live in the card and hide on desktop");

            if (width >= 900)
            {
                var boxesAligned = await page.EvaluateAsync<bool>(
                    """
                    () => {
                      const boxes = [...document.querySelectorAll('.ll-answer--vo .ll-answer__box')];
                      if (boxes.length < 5) return false;
                      const tops = boxes.map((b) => b.getBoundingClientRect().top);
                      return Math.max(...tops) - Math.min(...tops) <= 2;
                    }
                    """);
                Assert.True(boxesAligned, label + " VO answer checkboxes should share one row");
            }
        }

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(artifactDir, groep78 ? "coach-imagine.png" : "imagine-open.png"),
            FullPage = false
        });

        if (!groep78)
        {
            await page.Locator(".ll-info__close").ClickAsync();
            await page.WaitForTimeoutAsync(280);
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(artifactDir, "imagine-closed.png"),
                FullPage = false
            });
        }
    }

    /// <summary>Dennis variant A — SVG tail ends at Lobsy mouth (zee + tuin) at 390 and 1280.</summary>
    [Theory]
    [InlineData(PupilJourneyTheme.ZeeExpeditie, "t-zee", "zee")]
    [InlineData(PupilJourneyTheme.Eilandtuin, "t-tuin", "tuin")]
    public async Task G78_coach_variant_a_tail_reaches_mouth_evidence(string journeyThemeKey, string themeClass, string slug)
    {
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);

        var repoRoot = RepoRoot();
        var artifactDir = Path.Combine("/opt/cursor/artifacts/g78-coach-variant-a");
        Directory.CreateDirectory(artifactDir);

        var culture = NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var def = registry.Get(PupilQuestionSet.Groep78);
        const string itemId = "9001";
        var state = new PupilProgressStateDto(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "7A",
            "TEST-1",
            PupilCodeStatus.InProgress,
            0,
            60,
            0,
            0,
            false,
            itemId,
            "koraalrif",
            new Dictionary<string, int>(),
            true,
            false,
            false,
            false,
            false,
            [],
            [],
            null,
            null,
            PupilQuestionSet.Groep78,
            JourneyThemeKey: journeyThemeKey);

        var body = PupilReisSsrHtml.BuildBody(
            state,
            def,
            culture,
            registry,
            "",
            "/leerling/reis/answer",
            null,
            groep78: true,
            journeyThemeKey);

        var bodyClass = "ll-g78-shell " + themeClass;
        var html = "<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\">"
            + "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">"
            + "<base href=\"http://127.0.0.1/\">"
            + "</head><body class=\"" + bodyClass + "\">" + body + "</body></html>";

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });

        foreach (var (width, height, tag) in new[] { (390, 844, "390"), (1280, 900, "1280") })
        {
            var page = await browser.NewPageAsync(new BrowserNewPageOptions
            {
                ViewportSize = new ViewportSize { Width = width, Height = height }
            });
            await InstallWwwrootRoutingAsync(page, repoRoot);
            await page.SetContentAsync(html);
            await AddPupilReisStylesAsync(page, repoRoot, groep78: true);
            await page.AddScriptTagAsync(new PageAddScriptTagOptions
            {
                Path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "g78-coach-bubble-a.js")
            });
            await page.AddScriptTagAsync(new PageAddScriptTagOptions
            {
                Path = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot", "js", "leerling-journey-ssr.js")
            });

            await page.WaitForFunctionAsync("() => document.fonts.ready.then(() => true)");

            await page.WaitForFunctionAsync(
                """
                async () => {
                  const visible = (el) => {
                    if (!el || el.hidden) return false;
                    const s = getComputedStyle(el);
                    if (s.display === 'none' || s.visibility === 'hidden') return false;
                    const r = el.getBoundingClientRect();
                    return r.width > 8 && r.height > 8;
                  };
                  const mobileRoot = document.querySelector('[data-testid=ll-g78-coach-mobile]');
                  const desktopRoot = document.querySelector('[data-testid=ll-g78-coach]');
                  const coachRoot = visible(mobileRoot) ? mobileRoot : desktopRoot;
                  const lob = coachRoot?.querySelector('.lob');
                  if (!lob) return false;
                  if (!lob.complete || lob.naturalWidth <= 0) {
                    await new Promise((resolve, reject) => {
                      lob.addEventListener('load', resolve, { once: true });
                      lob.addEventListener('error', reject, { once: true });
                    });
                  }
                  if (window.llG78CoachBubbleRedraw) window.llG78CoachBubbleRedraw();
                  return !!document.querySelector('[data-ll-g78-coach-bubble-ready="1"]');
                }
                """,
                null,
                new PageWaitForFunctionOptions { Timeout = 30_000 });

            var tailMetrics = await ReadCoachTailMetricsAsync(page);
            if (!tailMetrics.GetProperty("ok").GetBoolean()
                && tailMetrics.TryGetProperty("reason", out var retryReason)
                && retryReason.GetString() is { } reasonText
                && reasonText.Contains("missing", StringComparison.Ordinal))
            {
                await page.EvaluateAsync(
                    "() => window.llG78CoachBubbleRedraw && window.llG78CoachBubbleRedraw()");
                await page.WaitForTimeoutAsync(350);
                tailMetrics = await ReadCoachTailMetricsAsync(page);
            }

            Assert.True(tailMetrics.GetProperty("ok").GetBoolean(), $"{slug}-{tag}: tail should end at mouth (dist={tailMetrics})");
            Assert.False(
                tailMetrics.TryGetProperty("overlapsAnswers", out var ov) && ov.GetBoolean(),
                $"{slug}-{tag}: mobile coach bubble must not cover answer chips");
            Assert.Contains("184", tailMetrics.GetProperty("labelRgb").GetString() ?? "", StringComparison.Ordinal);

            if (tag == "1280")
            {
                var titleStyle = await page.Locator("#ll-q-title").EvaluateAsync<string>(
                    """
                    (el) => {
                      const s = getComputedStyle(el);
                      return s.fontWeight + '|' + s.fontFamily;
                    }
                    """);
                Assert.Contains("700", titleStyle, StringComparison.Ordinal);
                Assert.Contains("Nunito Sans", titleStyle, StringComparison.OrdinalIgnoreCase);

                var cardBox = await page.Locator(".ll-reis--g78 .q-layout > .card").BoundingBoxAsync();
                var bubbleBox = await page.Locator(".ll-g78-coach .bubble--variant-a").BoundingBoxAsync();
                var lobBox = await page.Locator(".ll-g78-coach .lob--variant-a").BoundingBoxAsync();
                Assert.NotNull(cardBox);
                Assert.InRange(cardBox.Width, 460, 520);
                Assert.NotNull(bubbleBox);
                Assert.InRange(bubbleBox.Width, 380, 440);
                Assert.NotNull(lobBox);
                Assert.InRange(lobBox.Width, 300, 340);
                Assert.InRange(lobBox.Height, 280, 360);
            }
            else
            {
                var mobBubble = await page.Locator(".ll-g78-coach-mobile .bubble--variant-a").BoundingBoxAsync();
                var mobLob = await page.Locator(".ll-g78-coach-mobile .lob--variant-a").BoundingBoxAsync();
                Assert.NotNull(mobBubble);
                Assert.True(mobBubble.Width >= 290);
                Assert.NotNull(mobLob);
                Assert.InRange(mobLob.Width, 210, 250);
            }

            var shotPath = Path.Combine(artifactDir, $"coach-variant-a-{slug}-{tag}.png");
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = shotPath,
                FullPage = true
            });

            var mockupName = (slug, tag) switch
            {
                ("tuin", "390") => "coach-variant-a-tuin-390.png",
                ("tuin", "1280") => "coach-variant-a-zee-1280.png",
                (_, "1280") => "variant-a-1280.png",
                _ => "variant-a-390.png",
            };
            var mockupPath = Path.Combine("/home/ubuntu/.cursor/projects/agent-repos-Jobsy/assets", mockupName);
            if (File.Exists(mockupPath))
            {
                File.Copy(
                    mockupPath,
                    Path.Combine(artifactDir, $"mockup-reference-{tag}.png"),
                    overwrite: true);
            }

            await page.CloseAsync();
        }
    }

    private static async Task InstallWwwrootRoutingAsync(IPage page, string repoRoot)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        await page.RouteAsync("**/*", async route =>
        {
            var uri = new Uri(route.Request.Url);
            if (!string.Equals(uri.Host, "127.0.0.1", StringComparison.Ordinal))
            {
                await route.FallbackAsync();
                return;
            }

            var relative = uri.AbsolutePath.TrimStart('/');
            if (string.IsNullOrEmpty(relative))
            {
                await route.FallbackAsync();
                return;
            }

            var file = Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(file))
            {
                await route.FulfillAsync(new RouteFulfillOptions { Path = file });
                return;
            }

            await route.FallbackAsync();
        });
    }

    private static async Task AddPupilReisStylesAsync(IPage page, string repoRoot, bool groep78)
    {
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var url in PageAssetCatalog.StylesheetsForPupilSsr("/leerling/reis"))
        {
            var relative = url.Split('?')[0].TrimStart('/');
            var path = Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = path });
            }
        }

        if (!groep78)
        {
            return;
        }

        foreach (var url in PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/reis"))
        {
            var relative = url.Split('?')[0].TrimStart('/');
            var path = Path.Combine(wwwroot, relative.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new PageAddStyleTagOptions { Path = path });
            }
        }
    }

    private static Task<JsonElement> ReadCoachTailMetricsAsync(IPage page)
        => page.EvaluateAsync<JsonElement>(
            """
            () => {
              const visible = (el) => {
                if (!el || el.hidden) return false;
                const s = getComputedStyle(el);
                if (s.display === 'none' || s.visibility === 'hidden') return false;
                const r = el.getBoundingClientRect();
                return r.width > 8 && r.height > 8;
              };
              const mobileRoot = document.querySelector('[data-testid=ll-g78-coach-mobile]');
              const desktopRoot = document.querySelector('[data-testid=ll-g78-coach]');
              const coachRoot = visible(mobileRoot) ? mobileRoot : desktopRoot;
              const fig = coachRoot?.querySelector('[data-ll-g78-coach-bubble]');
              if (!fig) return { ok: false, reason: 'no figure' };
              const path = fig.querySelector('.ll-g78-coach-bubble-svg path');
              const lob = fig.querySelector('.lob');
              const who = fig.querySelector('.bubble--variant-a .who');
              if (!path || !lob || !who) return { ok: false, reason: 'missing path, lob or label' };
              const labelColor = getComputedStyle(who).color;
              const rootRect = fig.getBoundingClientRect();
              const lr = lob.getBoundingClientRect();
              const mx = lr.left - rootRect.left + lr.width * 0.505;
              const my = lr.top - rootRect.top + lr.height * 0.266;
              const total = path.getTotalLength();
              let dist = Infinity;
              for (let i = 0; i <= 40; i++) {
                const pt = path.getPointAtLength((total * i) / 40);
                dist = Math.min(dist, Math.hypot(pt.x - mx, pt.y - my));
              }
              const answers = document.querySelector('.answers');
              const bubble = fig.querySelector('.bubble--variant-a');
              let overlapsAnswers = false;
              if (answers && bubble && window.innerWidth < 720) {
                const br = bubble.getBoundingClientRect();
                for (const el of answers.querySelectorAll('.ans')) {
                  const r = el.getBoundingClientRect();
                  const gap = 4;
                  if (r.left < br.right - gap && r.right > br.left + gap
                    && r.top < br.bottom - gap && r.bottom > br.top + gap) {
                    overlapsAnswers = true;
                    break;
                  }
                }
              }
              return {
                ok: dist <= 30,
                dist,
                overlapsAnswers,
                labelRgb: labelColor,
                hasVariantA: fig.querySelector('.bubble--variant-a') !== null
              };
            }
            """);

    private static string RepoRoot()
        => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

    private static CultureState NlCulture()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IJSRuntime, NoJs>();
        services.AddSingleton<AuthenticationStateProvider>(new AnonymousAuth());
        services.AddSingleton(sp => new CultureState(
            sp.GetRequiredService<IJSRuntime>(),
            sp,
            sp.GetRequiredService<AuthenticationStateProvider>()));
        var culture = services.BuildServiceProvider().GetRequiredService<CultureState>();
        culture.SetLanguageAsync("nl").GetAwaiter().GetResult();
        return culture;
    }

    private sealed class NoJs : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => default;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
            => default;
    }

    private sealed class AnonymousAuth : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
            => Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
    }
}
