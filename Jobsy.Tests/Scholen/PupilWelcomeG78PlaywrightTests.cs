using Jobsy.Core.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

[Collection("PlaywrightSmoke")]
public sealed class PupilWelcomeG78PlaywrightTests
{
    public static TheoryData<int> ViewportWidths => new() { 360, 375, 390, 1280 };

    [Theory]
    [MemberData(nameof(ViewportWidths))]
    public async Task Welcome_page_fits_viewport_without_horizontal_scroll(int width)
    {
        await using var session = await OpenAsync(width, 900);
        await AssertNoHorizontalOverflowAsync(session.Page);
    }

    [Theory]
    [MemberData(nameof(ViewportWidths))]
    public async Task Welcome_with_nickname_fits_viewport(int width)
    {
        await using var session = await OpenAsync(width, 900);
        await SaveNicknameAsync(session.Page, "Sam");
        await AssertNoHorizontalOverflowAsync(session.Page);
    }

    [Theory]
    [MemberData(nameof(ViewportWidths))]
    public async Task Welcome_with_validation_error_fits_viewport(int width)
    {
        await using var session = await OpenAsync(width, 900);
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await AssertNoHorizontalOverflowAsync(session.Page);
    }

    [Theory]
    [MemberData(nameof(ViewportWidths))]
    public async Task Welcome_with_lobster_bubble_open_fits_viewport(int width)
    {
        await using var session = await OpenAsync(width, 900);
        await session.Page.Locator("[data-lob-btn]").ClickAsync();
        await session.Page.Locator(".lob-talk.is-open").WaitForAsync();
        await AssertNoHorizontalOverflowAsync(session.Page);
    }

    [Fact]
    public async Task Lobster_button_never_overlaps_interactive_elements_while_scrolling_on_wide_layout()
    {
        await using var session = await OpenAsync(1280, 1200);
        var maxScroll = await session.Page.EvaluateAsync<double>(
            "Math.max(0, document.documentElement.scrollHeight - window.innerHeight)");
        for (var y = 0d; y <= maxScroll; y += 150)
        {
            await session.Page.EvaluateAsync($"window.scrollTo(0, {y.ToString(System.Globalization.CultureInfo.InvariantCulture)})");
            await session.Page.WaitForTimeoutAsync(30);
            Assert.False(await LobsterOverlapsInteractiveAsync(session.Page));
        }
    }

    [Fact]
    public async Task Dock_layout_keeps_focused_controls_above_dock()
    {
        await using var session = await OpenAsync(390, 844);
        await session.Page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
        await session.Page.WaitForTimeoutAsync(80);
        var dockHeight = await session.Page.Locator(".lob-btn").EvaluateAsync<double>(
            "el => el.getBoundingClientRect().height");
        var innerHeight = await session.Page.EvaluateAsync<double>("() => window.innerHeight");
        var lastFooter = session.Page.Locator("footer a").Last;
        await lastFooter.ScrollIntoViewIfNeededAsync();
        var footerBottom = await lastFooter.EvaluateAsync<double>("el => el.getBoundingClientRect().bottom");
        Assert.True(footerBottom <= innerHeight - dockHeight + 4);
        var worldButton = session.Page.Locator("button.wcard").First;
        await worldButton.ScrollIntoViewIfNeededAsync();
        await worldButton.FocusAsync();
        var worldBottom = await worldButton.EvaluateAsync<double>("el => el.getBoundingClientRect().bottom");
        Assert.True(worldBottom <= innerHeight - dockHeight + 4);
    }

    [Fact]
    public async Task Dock_height_shrinks_after_scroll_on_narrow_layout()
    {
        await using var session = await OpenAsync(390, 844);
        var dockBtn = session.Page.Locator(".lob-btn");
        var tall = await dockBtn.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        await session.Page.EvaluateAsync("window.scrollTo(0, 400)");
        await session.Page.WaitForTimeoutAsync(120);
        var small = await dockBtn.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        Assert.True(tall >= 100 && tall <= 108, $"expected ~104px dock at top, got {tall}");
        Assert.True(
            await session.Page.Locator(".lob-coach.is-small").CountAsync() > 0,
            "dock should shrink after scroll");
        Assert.InRange(small, 70, 80);
    }

    [Fact]
    public async Task Nickname_never_leaves_the_device()
    {
        await using var session = await OpenAsync(390, 844);
        var nickname = "Zoë-Bo'b 7";
        var payloads = new List<string>();
        session.Page.Request += (_, req) =>
        {
            payloads.Add(req.Url);
            if (req.PostData is not null)
            {
                payloads.Add(req.PostData);
            }
        };

        await SaveNicknameAsync(session.Page, nickname);
        await session.Page.Locator("[data-wk-nick-change]").ClickAsync();
        await SaveNicknameAsync(session.Page, "Sam");
        await session.Page.Locator("[data-wk-nick-clear]").ClickAsync();
        await session.Page.Locator("[data-lob-btn]").ClickAsync();
        await session.Page.EvaluateAsync("() => { var f = document.querySelector('form'); if (f) f.requestSubmit(); }");

        var joined = string.Join('\n', payloads);
        Assert.DoesNotContain(nickname, joined, StringComparison.Ordinal);
        Assert.DoesNotContain("Sam", joined, StringComparison.OrdinalIgnoreCase);
        var inForm = await session.Page.EvaluateAsync<bool>(
            "!!document.querySelector('[data-wk-nick-input]') && document.querySelector('[data-wk-nick-input]').closest('form') == null");
        Assert.True(inForm);
    }

    [Fact]
    public async Task Nickname_cleared_on_pause_form_submit()
    {
        await using var session = await OpenAsync(390, 844);
        await SaveNicknameAsync(session.Page, "Sam");
        await session.Page.EvaluateAsync(
            """document.querySelector('.ll-g78-shell header').insertAdjacentHTML('beforeend', '<form data-ll-pause-form method="post"><button type="submit">Pauze</button></form>');""");
        await session.Page.Locator("form[data-ll-pause-form] button").ClickAsync();
        var keysLeft = await session.Page.EvaluateAsync<int>(
            """() => { var n = 0; try { for (var i = 0; i < localStorage.length; i++) { if (localStorage.key(i).startsWith('ll.nick.')) n++; } } catch (e) {} return n; }""");
        Assert.Equal(0, keysLeft);
    }

    [Fact]
    public async Task Nickname_validation_shows_errors_for_empty_invalid_and_too_long()
    {
        await using var session = await OpenAsync(390, 844);
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await session.Page.Locator("#wkNickError:not([hidden])").WaitForAsync();

        await session.Page.Locator("#wkNickInput").FillAsync("<b>x</b>");
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await session.Page.Locator("#wkNickError:not([hidden])").WaitForAsync();

        await session.Page.EvaluateAsync(
            "() => { var input = document.querySelector('#wkNickInput'); input.value = 'aaaaaaaaaaaaaaaaaaaaa'; }");
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await session.Page.Locator("#wkNickError:not([hidden])").WaitForAsync();

        await session.Page.Locator("#wkNickInput").FillAsync("Zoë-7");
        await session.Page.Locator("[data-wk-nick-save]").ClickAsync();
        await session.Page.WaitForFunctionAsync(
            "() => document.querySelector('[data-wk-title]')?.textContent === 'Welkom, Zoë-7!'");
    }

    [Fact]
    public async Task Nickname_expires_after_seven_days()
    {
        await using var session = await OpenAsync(390, 844);
        var remaining = await session.Page.EvaluateAsync<string?>(
            "() => {"
            + $" localStorage.setItem('ll.nick.{PupilWelcomeG78Harness.DemoCode}', JSON.stringify({{ n: 'oud', t: Date.now() - 8 * 24 * 60 * 60 * 1000 }}));"
            + " return window.lobsyLeerlingNick.get();"
            + " }");
        Assert.Null(remaining);
    }

    [Fact]
    public async Task Nickname_renders_as_plain_text_not_html()
    {
        await using var session = await OpenAsync(390, 844);
        await session.Page.EvaluateAsync(
            "() => {"
            + $" localStorage.setItem('ll.nick.{PupilWelcomeG78Harness.DemoCode}', JSON.stringify({{ n: 'a&b', t: Date.now() }}));"
            + " document.dispatchEvent(new CustomEvent('ll:nick-changed', { detail: { nick: 'a&b', reason: 'saved' } }));"
            + " }");
        Assert.Equal("Welkom, a&b!", await session.Page.Locator("[data-wk-title]").InnerTextAsync());
        Assert.Equal("a&b", await session.Page.Locator("[data-wk-nick-name]").InnerTextAsync());
    }

    [Fact]
    public async Task Reduced_motion_disables_lobster_animation()
    {
        await using var session = await OpenAsync(390, 844, reducedMotion: true);
        var animationName = await session.Page.Locator(".lob-stage").EvaluateAsync<string>(
            "el => getComputedStyle(el).animationName");
        Assert.Equal("none", animationName);
    }

    [Fact]
    public async Task Keyboard_reaches_nickname_lobster_and_escape_closes_bubble()
    {
        await using var session = await OpenAsync(1280, 900);
        await session.Page.Locator("#wkNickInput").FocusAsync();
        await session.Page.Keyboard.PressAsync("Tab");
        await session.Page.Locator("[data-wk-nick-save]").FocusAsync();
        await session.Page.Keyboard.PressAsync("Tab");
        await session.Page.Locator("[data-lob-btn]").FocusAsync();
        await session.Page.Keyboard.PressAsync("Enter");
        await session.Page.Locator(".lob-talk.is-open").WaitForAsync();
        await session.Page.Keyboard.PressAsync("Escape");
        await session.Page.WaitForFunctionAsync("() => !document.querySelector('.lob-talk.is-open')");
        var focused = await session.Page.EvaluateAsync<bool>("document.activeElement?.matches('[data-lob-btn]') === true");
        Assert.True(focused);
    }

    private static async Task SaveNicknameAsync(IPage page, string value)
    {
        await page.Locator("#wkNickInput").FillAsync(value);
        await page.Locator("[data-wk-nick-save]").ClickAsync();
        await page.WaitForTimeoutAsync(80);
    }

    private static async Task AssertNoHorizontalOverflowAsync(IPage page)
    {
        var fits = await page.EvaluateAsync<bool>(
            "() => document.documentElement.scrollWidth <= window.innerWidth + 1");
        Assert.True(fits);
    }

    private static async Task<bool> LobsterOverlapsInteractiveAsync(IPage page)
        => await page.EvaluateAsync<bool>(
            """
            () => {
              const coach = document.querySelector('[data-lob-coach]');
              const btn = document.querySelector('[data-lob-btn]');
              if (!coach || !btn) return false;
              const r = btn.getBoundingClientRect();
              const els = document.querySelectorAll('main a[href], main button, main input, main select, main textarea, .ll-g78-shell footer a');
              for (const el of els) {
                if (coach.contains(el)) continue;
                const b = el.getBoundingClientRect();
                if (b.width === 0 || b.height === 0) continue;
                if (b.left < r.right && b.right > r.left && b.top < r.bottom && b.bottom > r.top) return true;
              }
              return false;
            }
            """);

    private static async Task<BrowserSession> OpenAsync(int width, int height, bool reducedMotion = false)
    {
        _ = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = width, Height = height },
            ReducedMotion = reducedMotion ? ReducedMotion.Reduce : ReducedMotion.NoPreference,
        });
        var page = await context.NewPageAsync();
        var repoRoot = PupilWelcomeG78Harness.RepoRoot();
        await PupilWelcomeG78Harness.SetupWwwrootRoutingAsync(page, repoRoot);
        var html = PupilWelcomeG78Harness.RenderHtml(PupilWelcomeG78Harness.CreateCulture());
        await page.RouteAsync("http://127.0.0.1/leerling/wereld", route => route.FulfillAsync(new()
        {
            Body = html,
            ContentType = "text/html; charset=utf-8",
        }));
        await page.GotoAsync("http://127.0.0.1/leerling/wereld", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        var wwwroot = Path.Combine(repoRoot, "Jobsy.Web", "wwwroot");
        foreach (var url in Jobsy.Web.Hosting.PageAssetCatalog.StylesheetsForPupilSsr("/leerling/wereld")
                     .Concat(Jobsy.Web.Hosting.PageAssetCatalog.LeerlingGroep78ThemeStylesheets("/leerling/wereld")))
        {
            var path = Path.Combine(wwwroot, url.Split('?')[0].TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                await page.AddStyleTagAsync(new() { Path = path });
            }
        }

        foreach (var script in new[]
                 {
                     "js/jobsy-dom-safe.js",
                     "js/read-aloud.js",
                     "js/leerling-journey-ssr.js",
                     "js/leerling-g78-nickname.js",
                     "js/leerling-g78-welkom.js",
                     "js/leerling-g78-lobster.js",
                 })
        {
            await page.AddScriptTagAsync(new() { Path = Path.Combine(wwwroot, script) });
        }

        await page.WaitForTimeoutAsync(reducedMotion ? 50 : 650);
        return new BrowserSession(playwright, browser, context, page);
    }

    private sealed class BrowserSession(
        IPlaywright playwright,
        IBrowser browser,
        IBrowserContext context,
        IPage page) : IAsyncDisposable
    {
        public IPage Page { get; } = page;

        public async ValueTask DisposeAsync()
        {
            await context.CloseAsync();
            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
