using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Web.Scholen;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>The four g78-4 question types on /leerling/reis at 1280 and 390 px.</summary>
[Collection("PlaywrightSmoke")]
public sealed class G78V4ReisPlaywrightTests
{
    private const string ArtifactDir = "/opt/cursor/artifacts/g78-4-reis";

    public static TheoryData<int, string, int, int> Screens()
    {
        var data = new TheoryData<int, string, int, int>();
        foreach (var (item, name) in new[] { (9401, "1-past-bij-jou"), (9421, "2-hoe-leuk"), (9447, "3-hoe-vaak"), (9473, "4-links-rechts") })
        {
            data.Add(item, name, 1280, 900);
            data.Add(item, name, 390, 844);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Screens))]
    public async Task Question_type_fits_without_overlap(int itemId, string name, int width, int height)
    {
        Assert.Equal(0, Microsoft.Playwright.Program.Main(["install", "chromium"]));
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        var page = await browser.NewPageAsync(new BrowserNewPageOptions { ViewportSize = new ViewportSize { Width = width, Height = height } });

        var culture = G78ContrastScreenshotHarness.NlCulture();
        var registry = new PupilQuestionSetRegistry();
        var state = G78ContrastScreenshotHarness.ReisStateForItem(itemId, PupilG78ScoringVersions.V4) with
        {
            Answers = new Dictionary<string, int> { [itemId.ToString(CultureInfo.InvariantCulture)] = 4 },
        };
        var body = PupilReisSsrHtml.BuildBody(
            state,
            registry.GetGroep78(PupilG78ScoringVersions.V4),
            culture,
            registry,
            antiforgeryHtml: "",
            answerSavePath: "/leerling/reis/antwoord",
            error: null,
            groep78: true,
            themeKey: PupilJourneyTheme.ZeeExpeditie);
        await G78ContrastScreenshotHarness.PrepareG78EvidenceScreenshotAsync(page, G78ContrastScreenshotHarness.RepoRoot(), body, "/leerling/reis", culture);
        await page.EvaluateAsync("() => document.fonts.ready");
        if (Directory.Exists("/opt/cursor/artifacts"))
        {
            Directory.CreateDirectory(ArtifactDir);
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(ArtifactDir, $"g78-4-{name}-{width}.png"),
                FullPage = true,
            });
        }

        var problems = await page.EvaluateAsync<string[]>(
            """
            () => {
              const out = [];
              const visible = e => e && e.getClientRects().length > 0;
              const box = e => e.getBoundingClientRect();
              const hit = (a, b) => a.left < b.right - 1 && b.left < a.right - 1 && a.top < b.bottom - 1 && b.top < a.bottom - 1;
              if (document.documentElement.scrollWidth > window.innerWidth + 1) out.push('page scrolls sideways');
              const card = document.querySelector('.card.ll-question');
              const bubbles = [...document.querySelectorAll('.bubble')].filter(visible);
              if (bubbles.length !== 1) out.push('visible bubbles: ' + bubbles.length);
              for (const b of bubbles) {
                if (hit(box(b), box(card))) out.push('bubble overlaps the question card');
                if (!b.innerText.includes('Stel je voor')) out.push('bubble without Stel je voor');
                if (box(b).left < 0 || box(b).right > window.innerWidth + 1) out.push('bubble outside the screen');
              }
              const answers = [...document.querySelectorAll('.answers .ans')];
              if (answers.length !== 5) out.push('answers: ' + answers.length);
              answers.forEach((a, i) => {
                if (a.scrollWidth > a.clientWidth + 1 || a.scrollHeight > a.clientHeight + 1) out.push('answer text does not fit: ' + a.innerText);
                if (box(a).height < 44) out.push('answer too small to tap: ' + a.innerText);
                if (i > 0 && hit(box(a), box(answers[i - 1]))) out.push('answers overlap');
              });
              const parts = [...card.querySelectorAll('.qtitle, .ll-g78-contrast__options, .qrow, .ll-g78-scale-prompt, .answers, .qfoot')];
              parts.forEach((p, i) => { if (i > 0 && hit(box(p), box(parts[i - 1]))) out.push('overlap: ' + p.className); });
              const sides = [...document.querySelectorAll('.ll-g78-contrast__opt')].map(box);
              if (sides.length === 2 && (Math.abs(sides[0].top - sides[1].top) > 1 || sides[1].left < sides[0].right)) out.push('left and right are not side by side');
              if (document.body.innerText.includes('%')) out.push('percent sign');
              return out;
            }
            """);
        Assert.True(problems.Length == 0, $"{name} {width}px: {JsonSerializer.Serialize(problems)}");
    }
}
