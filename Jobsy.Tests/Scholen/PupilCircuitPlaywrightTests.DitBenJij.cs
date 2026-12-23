using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace Jobsy.Tests.Scholen;

/// <summary>"Dit ben jij" through the real API, result builder and web host, checked against the approved mockup.</summary>
public sealed partial class PupilCircuitPlaywrightTests
{
    [Theory(Timeout = 300_000)]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task G78_dit_ben_jij_matches_the_approved_mockup(int width, int height)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        var pupil = PupilG78V3PortraitFixtures.Mockup().Progress;
        var seed = await SeedCompletedG78PupilAsync(pupil, PupilJourneyTheme.Sterrenkust);
        var baseUrl = EnsureWeb();
        await using var context = await _browser!.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        var failedImages = new List<string>();
        page.Response += (_, r) =>
        {
            if (r.Request.ResourceType == "image" && r.Status >= 400)
            {
                failedImages.Add(r.Url);
            }
        };
        await LoginAsync(page, $"{baseUrl}/leerling?schoolId={seed.SchoolId:D}&classId={seed.ClassId:D}", seed.PlainCode, seed.ClassId);
        await page.GotoAsync($"{baseUrl}/leerling/dit-ben-jij", new() { WaitUntil = WaitUntilState.Load });
        var root = page.Locator("[data-testid=leerling-dit-ben-jij]");
        Assert.True(await root.IsVisibleAsync(), $"No result page at {page.Url}: {await page.Locator("body").InnerTextAsync()}");
        await ScrollThroughAsync(page);
        Directory.CreateDirectory("/opt/cursor/artifacts");
        await page.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/dit-ben-jij-live-{width}.png", FullPage = true });

        Assert.Equal("Jouw Sterrenkust-overzicht", (await page.Locator(".dbj-hero__badge").TextContentAsync())?.Trim());
        Assert.Equal(4, await page.Locator("[data-testid=ll-g78-result-tiles] .dbj-theme-card").CountAsync());
        Assert.Equal(4, await page.Locator("[data-testid=ll-g78-result-tiles] .dbj-theme-card [data-read-aloud-text]").CountAsync());
        Assert.Equal(4, await page.Locator("[data-testid=ll-g78-result-job]").CountAsync());
        Assert.Equal(4, await page.Locator("[data-testid=ll-g78-result-job] .dbj-job-card__tag").CountAsync());
        Assert.Contains("Thuis kunnen ze ook", await page.Locator(".note-teacher").InnerTextAsync(), StringComparison.Ordinal);
        var text = await root.InnerTextAsync();
        Assert.DoesNotContain("%", text, StringComparison.Ordinal);
        Assert.DoesNotContain("ouders", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("**", text, StringComparison.Ordinal);
        Assert.Empty(failedImages);

        var layoutJson = await page.EvaluateAsync<string>(
            """
            () => {
              const box = (el) => el.getBoundingClientRect();
              const hits = (a, b) => !(a.right <= b.left + 1 || a.left >= b.right - 1 || a.bottom <= b.top + 1 || a.top >= b.bottom - 1);
              const jobs = [...document.querySelectorAll('[data-testid=ll-g78-result-job]')];
              const images = [...document.querySelectorAll('.dbj-job-card__img')];
              const lobster = document.querySelector('.dbj-hero__lobster');
              const bubble = document.querySelector('.dbj-coach-bubble');
              const others = [...document.querySelectorAll('.dbj-hero__content > *, .dbj button, .dbj a')];
              const luminance = (rgb) => {
                const m = rgb.match(/[\d.]+/g).map(Number);
                return m.length > 3 && m[3] < 0.5 ? 255 : 0.2126 * m[0] + 0.7152 * m[1] + 0.0722 * m[2];
              };
              return JSON.stringify({
                overflow: document.documentElement.scrollWidth - document.documentElement.clientWidth,
                jobColumns: new Set(jobs.map((j) => Math.round(box(j).left))).size,
                photosLoaded: images.filter((i) => i.complete && i.naturalWidth > 0).length,
                photoRatios: images.every((i) => Math.abs(box(i.parentElement).width / box(i.parentElement).height - 4 / 3) < 0.02),
                photoPosition: getComputedStyle(images[0]).objectPosition,
                coachOverlaps: others.filter((o) => hits(box(lobster), box(o)) || hits(box(bubble), box(o))).length,
                floatingCoach: document.querySelectorAll('.ll-g78-lobster, [data-testid=ll-g78-lobster]').length,
                darkBlocks: [...document.querySelectorAll('.ll-g78-shell, .ll-g78-shell *')]
                  .filter((e) => box(e).width * box(e).height > 6000 && luminance(getComputedStyle(e).backgroundColor) < 90).length,
                tallestSpeakButton: Math.max(...[...document.querySelectorAll('.dbj-speak-btn')].map((b) => box(b).height)),
                headingFont: getComputedStyle(document.querySelector('.dbj-hero__title')).fontFamily,
                bodyFont: getComputedStyle(document.querySelector('.dbj-theme-card__body')).fontFamily,
                pageColor: getComputedStyle(document.querySelector('.ll-g78-shell')).backgroundColor,
              });
            }
            """);
        var layout = JsonSerializer.Deserialize<DitBenJijLayout>(layoutJson, JsonSerializerOptions.Web)!;
        Assert.True(layout.Overflow <= 0, $"page scrolls sideways by {layout.Overflow}px");
        Assert.Equal(width >= 780 ? 2 : 1, layout.JobColumns);
        Assert.Equal(4, layout.PhotosLoaded);
        Assert.True(layout.PhotoRatios);
        Assert.Equal("50% 12%", layout.PhotoPosition);
        Assert.Equal(0, layout.CoachOverlaps);
        Assert.Equal(0, layout.FloatingCoach);
        Assert.Equal(0, layout.DarkBlocks);
        Assert.InRange(layout.TallestSpeakButton, 30, 50);
        Assert.StartsWith("Fraunces", layout.HeadingFont.Trim('"'), StringComparison.Ordinal);
        Assert.StartsWith("Nunito Sans", layout.BodyFont.Trim('"'), StringComparison.Ordinal);
        Assert.Equal("rgb(250, 247, 240)", layout.PageColor);

        // Closed at first, like the mockup; one press shows the approved explanation per competency.
        var strengths = page.Locator("[data-testid=ll-g78-strengths-more]");
        await Assertions.Expect(strengths).ToBeHiddenAsync();
        var neighbour = page.Locator(".dbj-theme-card").Nth(1);
        var neighbourHeight = (await neighbour.BoundingBoxAsync())!.Height;
        await page.Locator("[aria-controls=ll-g78-strengths-more]").ClickAsync();
        await Assertions.Expect(strengths).ToBeVisibleAsync();
        await Assertions.Expect(strengths).ToContainTextAsync(PupilG78CompetencyCopyCatalog.ForCategory("Samenwerken")!.WhatIs);
        Assert.True((await neighbour.BoundingBoxAsync())!.Height <= neighbourHeight + 1, "opening one explanation stretches the card next to it");
        await page.Locator("[aria-controls=ll-g78-growth-more]").ClickAsync();
        await Assertions.Expect(page.Locator("#ll-g78-growth-more")).ToBeVisibleAsync();
        await Assertions.Expect(strengths).ToBeHiddenAsync();

        foreach (var href in new[] { "/leerling/paspoort", "/leerling/pdf", "/leerling/droombaan" })
        {
            Assert.Equal(1, await page.Locator($"[data-testid=ll-g78-result-next] a[href^=\"{href}\"]").CountAsync());
        }

        await page.Locator("[data-testid=ll-g78-result-next] a[href=\"/leerling/droombaan\"]").ClickAsync();
        await page.WaitForURLAsync("**/leerling/droombaan**", DomReady);
    }

    private static async Task ScrollThroughAsync(IPage page)
    {
        await page.EvaluateAsync(
            """
            async () => {
              for (const img of document.images) {
                img.scrollIntoView({ block: 'center' });
                if (!img.complete) await new Promise((done) => { img.onload = img.onerror = done; setTimeout(done, 5000); });
              }
              await document.fonts.ready;
              window.scrollTo(0, 0);
            }
            """);
    }

    private async Task<Seed> SeedCompletedG78PupilAsync(PupilProgress answered, string themeKey, string scoringVersion = PupilG78ScoringVersions.V3)
    {
        var seed = await SeedCompletedWithDreamJobAsync(PupilDreamJobFit.UndecidedKey, themeKey);
        await using var scope = _api.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var code = await db.PupilCodes.Include(c => c.Progress).Include(c => c.Result).SingleAsync(c => c.SchoolClassId == seed.ClassId);
        code.Progress!.AnswersJson = answered.AnswersJson;
        code.Progress.LikesJson = answered.LikesJson;
        code.Progress.VakScoresJson = answered.VakScoresJson;
        code.Progress.QuestionScoringVersion = scoringVersion;
        if (code.Result is not null)
        {
            db.PupilResults.Remove(code.Result);
        }

        await db.SaveChangesAsync();
        await scope.ServiceProvider.GetRequiredService<IPupilResultBuilder>().BuildAsync(code.Id);
        return seed;
    }

    private sealed record DitBenJijLayout(
        int Overflow,
        int JobColumns,
        int PhotosLoaded,
        bool PhotoRatios,
        string PhotoPosition,
        int CoachOverlaps,
        int FloatingCoach,
        int DarkBlocks,
        double TallestSpeakButton,
        string HeadingFont,
        string BodyFont,
        string PageColor);
}
