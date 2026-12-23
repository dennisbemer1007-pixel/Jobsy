using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>A g78-4 pupil through the real API and web host: the pupil's page and what the parent sees with both codes.</summary>
public sealed partial class PupilCircuitPlaywrightTests
{
    [Theory(Timeout = 300_000)]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task G78_4_pupil_and_parent_see_personality_six_skills_and_four_sliders(int width, int height)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        await EnablePassportV2Async();
        var (_, answered) = PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker());
        answered.LikesJson = """["techniek","dieren","sport"]""";
        var seed = await SeedCompletedG78PupilAsync(answered, PupilJourneyTheme.Sterrenkust, PupilG78ScoringVersions.V4);
        var baseUrl = EnsureWeb();
        Directory.CreateDirectory("/opt/cursor/artifacts");

        await using (var context = await _browser!.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = height } }))
        {
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);
            await LoginAsync(page, $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}", seed.PlainCode, seed.ClassId);
            await page.GotoAsync($"{baseUrl}/leerling/dit-ben-jij", new() { WaitUntil = WaitUntilState.Load });
            await ScrollThroughAsync(page);
            await page.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/g78-4-dit-ben-jij-{width}.png", FullPage = true });

            Assert.Equal(5, await page.Locator("[data-testid=ll-g78-result-personality] .dbj-scale").CountAsync());
            Assert.Equal(6, await page.Locator("[data-testid=ll-g78-result-skills] [data-testid=g78-skill]").CountAsync());
            Assert.Equal(4, await page.Locator("[data-testid=ll-g78-result-work] .dbj-scale").CountAsync());
            Assert.Equal(4, await page.Locator(".dbj-job-card__img").CountAsync());
            await AssertG78ProfileLayoutAsync(page, "[data-testid=leerling-dit-ben-jij]", "dbj", width >= 780 ? 2 : 1);

            var pdf = await page.APIRequest.GetAsync($"{baseUrl}/leerling/pdf");
            Assert.True(pdf.Ok);
            await File.WriteAllBytesAsync("/opt/cursor/artifacts/g78-4-paspoort.pdf", await pdf.BodyAsync(), CancellationToken.None);
        }

        await using (var context = await _browser!.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = height } }))
        {
            var page = await context.NewPageAsync();
            page.SetDefaultTimeout(60_000);
            await page.GotoAsync($"{baseUrl}/ouder", new() { WaitUntil = WaitUntilState.Load });
            await page.Locator("input[name=pupilCode]").FillAsync(PupilCodeFormat.Display(seed.PlainCode));
            await page.Locator("input[name=parentCode]").FillAsync(await ParentCodeAsync(seed.ClassId));
            await page.Locator("[data-testid=ouder-login] button[type=submit]").ClickAsync();
            await page.Locator("[data-testid=leerling-paspoort-page]").WaitForAsync();
            await ScrollThroughAsync(page);
            await page.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/g78-4-ouder-{width}.png", FullPage = true });

            Assert.Equal(5, await page.Locator("[data-testid=leerling-paspoort-personality] .lp-g78-scale").CountAsync());
            Assert.Equal(6, await page.Locator("[data-testid=leerling-paspoort-skills] [data-testid=g78-skill]").CountAsync());
            Assert.Equal(4, await page.Locator("[data-testid=leerling-paspoort-work] .lp-g78-scale").CountAsync());
            await AssertG78ProfileLayoutAsync(page, "[data-testid=leerling-paspoort-g78]", "lp-g78", width >= 720 ? 2 : 1);

            foreach (var href in new[] { "/ouder/pdf", "/ouder/antwoorden/pdf" })
            {
                var pdf = await page.APIRequest.GetAsync(baseUrl + href);
                Assert.True(pdf.Ok, href);
                Assert.Equal("%PDF"u8.ToArray(), (await pdf.BodyAsync())[..4]);
            }
        }
    }

    private static async Task AssertG78ProfileLayoutAsync(IPage page, string root, string prefix, int columns)
    {
        Assert.DoesNotContain("%", await page.Locator(root).InnerTextAsync(), StringComparison.Ordinal);
        var problems = await page.EvaluateAsync<string[]>(
            """
            ([prefix, columns]) => {
              const problems = [];
              const box = (el) => el.getBoundingClientRect();
              if (document.documentElement.scrollWidth > document.documentElement.clientWidth) problems.push('page scrolls sideways');
              for (const kind of ['scale', 'skill']) {
                const lefts = new Set([...document.querySelectorAll(`.${prefix}-${kind}`)].map((c) => Math.round(box(c).left)));
                if (lefts.size !== Number(columns)) problems.push(`${kind}: ${lefts.size} columns`);
              }
              for (const card of document.querySelectorAll('.lp-g78__job, .lp-g78__world')) {
                if (card.scrollWidth > card.clientWidth + 1) problems.push(`${card.className} text runs out of its card`);
              }
              for (const dot of document.querySelectorAll(`.${prefix}-scale__dot`)) {
                const track = box(dot.parentElement);
                const middle = (box(dot).left + box(dot).right) / 2;
                const wanted = track.left + track.width * parseFloat(getComputedStyle(dot).getPropertyValue('--pos'));
                if (Math.abs(middle - wanted) > 1.5) problems.push('dot is not on its place');
              }
              return problems;
            }
            """,
            new[] { prefix, columns.ToString(System.Globalization.CultureInfo.InvariantCulture) });
        Assert.Empty(problems);
    }

    private async Task<string> ParentCodeAsync(Guid classId)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        var codes = scope.ServiceProvider.GetRequiredService<IPupilCodeService>();
        await codes.EnsureParentCodesForClassAsync(classId, CancellationToken.None);
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var row = await db.PupilCodes.AsNoTracking().SingleAsync(c => c.SchoolClassId == classId, CancellationToken.None);
        return ParentCodeFormat.Display(codes.UnprotectParent(row.ParentCodeProtected)!);
    }
}
