using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Jobsy.Tests;

[Collection("PlaywrightSmoke")]
public sealed class BeroepenVacatureEvidenceScreenshotTests : IAsyncLifetime
{
    private static readonly string ArtifactsDir = "/opt/cursor/artifacts/beroepen-pr1496";

    private IllustratedPagesWebFactory? _web;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public async ValueTask InitializeAsync()
    {
        IllustratedPagesApiStub.BeroepenPhotoEvidence = true;
        var exit = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        Assert.Equal(0, exit);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
        _web = new IllustratedPagesWebFactory();
        _ = _web.ServerAddress;
        Directory.CreateDirectory(ArtifactsDir);
    }

    public async ValueTask DisposeAsync()
    {
        IllustratedPagesApiStub.BeroepenPhotoEvidence = false;
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        _web?.Dispose();
    }

    [Fact]
    public async Task Capture_detail_kok_example_photo()
    {
        await CaptureDetailAsync(1440, 900, "vacature-detail-kok-1440.png");
        await CaptureDetailAsync(390, 844, "vacature-detail-kok-390.png");
    }

    [Fact]
    public async Task Capture_vacancy_card_kok_example_photo()
    {
        await CaptureListCardAsync(1440, 900, "vacaturekaart-kok-1440.png");
        await CaptureListCardAsync(390, 844, "vacaturekaart-kok-390.png");
    }

    [Fact]
    public async Task Capture_werkgever_wizard_foto_step()
    {
        await CaptureWizardStep2Async(1440, 900, "werkgever-wizard-foto-1440.png");
        await CaptureWizardStep2Async(390, 844, "werkgever-wizard-foto-390.png");
    }

    private async Task CaptureDetailAsync(int width, int height, string fileName)
    {
        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        var returnUrl = Uri.EscapeDataString($"/vacancies/{IllustratedPagesApiStub.SampleVacancyId:D}");
        await page.GotoAsync($"{_web!.ServerAddress}/__test/sign-in?return={returnUrl}&role=candidate");
        await page.GotoAsync(
            $"{_web.ServerAddress}/vacancies/{IllustratedPagesApiStub.SampleVacancyId:D}",
            new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.WaitForSelectorAsync(".kb-detail__photo .vacancy-photo__example-label", new() { Timeout = 15000 });
        var label = page.Locator(".kb-detail__photo .vacancy-photo__example-label");
        var box = await label.BoundingBoxAsync();
        Assert.NotNull(box);
        var photo = page.Locator(".kb-detail__photo .vacancy-photo");
        var photoBox = await photo.BoundingBoxAsync();
        Assert.NotNull(photoBox);
        Assert.True(box!.Y + box.Height <= photoBox!.Y + photoBox.Height + 2,
            "Voorbeeldfoto-label moet binnen de foto zitten.");
        await page.Locator(".kb-detail__photo").ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });
    }

    private async Task CaptureListCardAsync(int width, int height, string fileName)
    {
        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        const string companyPath = "/71001001/0001";
        await page.GotoAsync($"{_web!.ServerAddress}{companyPath}", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.WaitForSelectorAsync(".job-card", new() { Timeout = 25000 });
        await page.WaitForSelectorAsync(".job-card .vacancy-photo__example-label", new() { Timeout = 25000 });
        var card = page.Locator(".job-card").Filter(new() { HasText = "Kok" }).First;
        await card.WaitForAsync(new() { Timeout = 10000 });
        var label = card.Locator(".vacancy-photo__example-label");
        await label.WaitForAsync();
        var labelBox = await label.BoundingBoxAsync();
        var photoBox = await card.Locator(".vacancy-photo").BoundingBoxAsync();
        Assert.NotNull(labelBox);
        Assert.NotNull(photoBox);
        Assert.True(labelBox!.Y >= photoBox!.Y && labelBox.Y + labelBox.Height <= photoBox.Y + photoBox.Height + 2);
        await card.Locator(".job-card__media").ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });
    }

    private async Task CaptureWizardStep2Async(int width, int height, string fileName)
    {
        await using var context = await _browser!.NewContextAsync(new()
        {
            ViewportSize = new ViewportSize { Width = width, Height = height }
        });
        var page = await context.NewPageAsync();
        var returnUrl = Uri.EscapeDataString("/werkgever/vacatures/nieuw");
        await page.GotoAsync($"{_web!.ServerAddress}/__test/sign-in?return={returnUrl}&role=employer");
        await page.GotoAsync($"{_web.ServerAddress}/werkgever/vacatures/nieuw", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await page.WaitForSelectorAsync("[data-testid=vacancy-wizard]", new() { Timeout = 15000 });
        await FillWizardStep1KokAsync(page);
        await page.GetByRole(AriaRole.Button, new() { NameRegex = new Regex("Volgende", RegexOptions.IgnoreCase) }).First.ClickAsync();
        await page.WaitForSelectorAsync("[data-testid=vac-wizard-step-2]", new() { Timeout = 15000 });
        await page.WaitForSelectorAsync("[data-testid=vac-wizard-photo]", new() { Timeout = 15000 });
        await page.Locator("[data-testid=vac-wizard-photo]").ScreenshotAsync(new()
        {
            Path = Path.Combine(ArtifactsDir, fileName)
        });
    }

    private static async Task FillWizardStep1KokAsync(IPage page)
    {
        await page.Locator("[data-testid=vac-wizard-step-1] input[required]").FillAsync("Kok");
        var categoryPicker = page.Locator("[data-testid=vacancy-category-picker] .lobsy-choice-tile");
        if (await categoryPicker.CountAsync() > 0)
        {
            await categoryPicker.First.ClickAsync();
        }
        else
        {
            var categorySelect = page.Locator("[data-testid=vac-wizard-step-1] select").First;
            if (await categorySelect.CountAsync() > 0)
            {
                await categorySelect.SelectOptionAsync(new SelectOptionValue { Index = 1 });
            }
        }

        var contractTiles = page.Locator("[data-testid=vac-wizard-step-1] fieldset .lobsy-choice-tile");
        if (await contractTiles.CountAsync() > 0)
        {
            await contractTiles.First.ClickAsync();
        }

        await page.Locator("[data-testid=vac-wizard-step-1] fieldset:has(legend:has-text('Branche')) .lobsy-choice-tile")
            .First.ClickAsync();
    }
}
