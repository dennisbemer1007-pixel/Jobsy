using Jobsy.Infrastructure.Data;
using Jobsy.Tests.E2e;
using Microsoft.Playwright;

namespace Jobsy.Tests;

[Collection("PlaywrightSmoke")]
public sealed class SkillConfirmationPlaywrightTests
{
    private const string Password = "Jobsy123!";

    [Fact]
    public async Task Skills_page_shows_status_timeline_and_partner_preview()
    {
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        await using var browser = await (await Playwright.CreateAsync()).Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1440, Height = 900 },
            IgnoreHTTPSErrors = true
        });
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        await LoginAsync(page, baseUrl, ReferenceVerificationDemoIds.Email);

        await page.GotoAsync($"{baseUrl}/candidate/paspoort/vaardigheden", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60_000 });
        await page.WaitForSelectorAsync("[data-testid='skill-conf-status-card']", new() { Timeout = 20_000 });
        Assert.True(await page.Locator(".skill-conf-timeline__item").CountAsync() >= 4);

        await page.GotoAsync($"{baseUrl}/candidate/paspoort", new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60_000 });
        await page.WaitForSelectorAsync("[data-testid='skill-conf-partner-preview']", new() { Timeout = 20_000 });
        Assert.True(await page.Locator("[data-testid='skill-conf-partner-preview'] .skill-conf-pill--ok").CountAsync() > 0);
    }

    [Fact]
    public async Task Ask_flow_opens_from_skills_page()
    {
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        await using var browser = await (await Playwright.CreateAsync()).Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new() { IgnoreHTTPSErrors = true });
        await PlaywrightCookieConsent.AcceptAsync(context);
        var page = await context.NewPageAsync();
        await LoginAsync(page, baseUrl, ReferenceVerificationDemoIds.Email);

        await page.GotoAsync($"{baseUrl}/candidate/paspoort/vaardigheden", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.Locator("[data-testid='skill-conf-ask-cta']").ClickAsync();
        await page.WaitForURLAsync("**/vaardigheid/vraag**", new() { Timeout = 15_000 });
    }

    [Fact]
    public async Task Public_confirm_page_loads_for_demo_token()
    {
        var baseUrl = await KbE2e.TryReadyBaseUrlAsync();
        if (baseUrl is null)
        {
            return;
        }

        await using var browser = await (await Playwright.CreateAsync()).Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new() { IgnoreHTTPSErrors = true });
        var page = await context.NewPageAsync();
        await page.GotoAsync(
            $"{baseUrl}/vaardigheid-bevestiging/{SkillConfirmationDemoIds.OpenReferentToken}",
            new() { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60_000 });
        await page.WaitForSelectorAsync(".skill-conf-public", new() { Timeout = 20_000 });
    }

    private static async Task LoginAsync(IPage page, string baseUrl, string email)
    {
        await page.GotoAsync($"{baseUrl}/login?returnUrl=%2Fcandidate%2Fprofile", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        var emailInput = page.Locator("input[type=email], input[name=email], #login-email").First;
        await emailInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60_000 });
        await emailInput.FillAsync(email);
        await page.Locator("input[type=password], input[name=password]").First.FillAsync(Password);
        await page.Locator("button.login-submit, button.au-submit[type=submit], button[type=submit]").First.ClickAsync();
        await page.WaitForURLAsync(
            url => !url.Contains("/login", StringComparison.OrdinalIgnoreCase),
            new() { Timeout = 60_000 });
    }
}
