using System.Globalization;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Scholen;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

/// <summary>A parent of a g78-4 pupil answers the questions and sees the comparison, through the real API and web host.</summary>
public sealed partial class PupilCircuitPlaywrightTests
{
    [Theory(Timeout = 300_000)]
    [InlineData(1280, 900)]
    [InlineData(390, 844)]
    public async Task G78_4_parent_answers_21_questions_and_sees_the_comparison(int width, int height)
    {
        _ = TestContext.Current.CancellationToken;
        await EnableSchoolsAsync();
        await EnablePassportV2Async();
        await SetParentQuestionnaireAsync(false);
        var (_, answered) = PupilG78V4Fixtures.Completed(PupilG78V4Fixtures.Maker());
        answered.LikesJson = """["techniek","dieren","sport"]""";
        var seed = await SeedCompletedG78PupilAsync(answered, PupilJourneyTheme.Sterrenkust, PupilG78ScoringVersions.V4);
        var baseUrl = EnsureWeb();
        Directory.CreateDirectory("/opt/cursor/artifacts");

        await using var context = await _browser!.NewContextAsync(new() { ViewportSize = new() { Width = width, Height = height } });
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(60_000);
        await page.GotoAsync($"{baseUrl}/ouder", new() { WaitUntil = WaitUntilState.Load });
        await page.Locator("input[name=pupilCode]").FillAsync(PupilCodeFormat.Display(seed.PlainCode));
        await page.Locator("input[name=parentCode]").FillAsync(await ParentCodeAsync(seed.ClassId));
        await page.Locator("[data-testid=ouder-login] button[type=submit]").ClickAsync();
        await page.Locator("[data-testid=leerling-paspoort-page]").WaitForAsync();

        // Flag off: only the passport, and the address of the questions leads back to it.
        Assert.Equal(0, await page.Locator(".ouder-pq").CountAsync());
        await page.GotoAsync($"{baseUrl}/ouder/vragenlijst");
        Assert.EndsWith("/ouder", new Uri(page.Url).AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(1, await page.Locator("[data-testid=leerling-paspoort-page]").CountAsync());

        await SetParentQuestionnaireAsync(true);
        await page.GotoAsync($"{baseUrl}/ouder", new() { WaitUntil = WaitUntilState.Load });
        await ShootAsync("uitnodiging", fullPage: false);
        await page.Locator("[data-testid=ouder-pq-card] .btn-primary").ClickAsync();

        // The child: a maker who likes quiet. The parent mostly sees the same, but not everything.
        int[] answers = [4, 3, 5, 3, 4, 2, 4, 3, 2, 3, 2, 5, 3, 2, 4, 5, 3, 1, 3, 2, 4];
        for (var number = 1; number <= answers.Length; number++)
        {
            await page.WaitForURLAsync(url => number == 1 || url.EndsWith(string.Create(CultureInfo.InvariantCulture, $"vraag={number}"), StringComparison.Ordinal));
            if (number is 3 or 6 or 12)
            {
                await page.Locator(".ouder-pq-options label").Nth(answers[number - 1] - 1).ClickAsync();
                await ShootAsync($"vraag-{number}", fullPage: true);
            }

            await page.Locator(".ouder-pq-options label").Nth(answers[number - 1] - 1).ClickAsync();
            await page.Locator(".ouder-pq-card button[type=submit]").ClickAsync();
            if (number == 8)
            {
                await page.WaitForURLAsync(url => url.EndsWith("vraag=9", StringComparison.Ordinal));
                await page.GotoAsync($"{baseUrl}/ouder", new() { WaitUntil = WaitUntilState.Load });
                Assert.Contains("8 van de 21", await page.Locator("[data-testid=ouder-pq-card]").InnerTextAsync(), StringComparison.Ordinal);
                await ShootAsync("verder", fullPage: false);
                await page.Locator("[data-testid=ouder-pq-card] .btn-primary").ClickAsync();
                await page.WaitForURLAsync(url => url.EndsWith("/ouder/vragenlijst", StringComparison.Ordinal));
                await page.GotoAsync($"{baseUrl}/ouder/vragenlijst?vraag=9");
            }
        }

        var together = page.Locator("[data-testid=ouder-vergelijking]");
        await together.WaitForAsync();
        Assert.EndsWith("/ouder#samen", page.Url, StringComparison.Ordinal);
        Assert.Equal(21, await together.Locator("[data-dimension]").CountAsync());
        await page.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/ouder-klaar-{width}.png", FullPage = true });
        await together.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/ouder-vergelijking-{width}.png" });
        await CheckLayoutAsync();

        foreach (var (href, name) in new[] { ("/ouder/pdf", "ouder-paspoort"), ("/ouder/gesprekskaart/pdf", "ouder-gesprekskaart") })
        {
            var pdf = await page.APIRequest.GetAsync(baseUrl + href);
            var bytes = await pdf.BodyAsync();
            Assert.Equal("%PDF"u8.ToArray(), bytes[..4]);
            using var doc = PdfDocument.Open(bytes);
            var text = string.Concat(doc.GetPages().Select(p => p.Text)).Replace(" ", "", StringComparison.Ordinal);
            Assert.Contains("van de 21 dingen hetzelfde".Replace(" ", "", StringComparison.Ordinal), text, StringComparison.Ordinal);
            await File.WriteAllBytesAsync($"/opt/cursor/artifacts/{name}.pdf", bytes, CancellationToken.None);
        }

        await together.Locator("summary").ClickAsync();
        await together.Locator("details button").ClickAsync();
        await page.Locator("[data-testid=ouder-pq-card]").WaitForAsync();
        Assert.Equal(0, await page.Locator("[data-testid=ouder-vergelijking]").CountAsync());
        Assert.Equal(1, await page.Locator("[data-testid=leerling-paspoort-page]").CountAsync());

        async Task ShootAsync(string name, bool fullPage)
        {
            await CheckLayoutAsync();
            await page.ScreenshotAsync(new() { Path = $"/opt/cursor/artifacts/ouder-{name}-{width}.png", FullPage = fullPage });
        }

        async Task CheckLayoutAsync()
        {
            foreach (var part in await page.Locator(".ouder-pq").AllAsync())
            {
                Assert.DoesNotContain("%", await part.InnerTextAsync(), StringComparison.Ordinal);
            }

            Assert.Empty(await page.EvaluateAsync<string[]>(
                """
                () => {
                  const problems = [];
                  const root = document.documentElement;
                  if (root.scrollWidth > root.clientWidth) problems.push('page scrolls sideways');
                  for (const el of document.querySelectorAll('.ouder-pq, .ouder-pq *')) {
                    if (el.matches('.visually-hidden, .visually-hidden *, .ouder-pq-track, .ouder-pq-track *')) continue;
                    if (el.scrollWidth > el.clientWidth + 1 && getComputedStyle(el).display !== 'inline') problems.push(`${el.className || el.tagName} runs out`);
                  }
                  for (const el of document.querySelectorAll('.ouder-pq a, .ouder-pq button, .ouder-pq summary, .ouder-pq label')) {
                    const box = el.getBoundingClientRect();
                    if (box.height && box.height < 43.5) problems.push(`${el.textContent.trim()} is ${box.height} high`);
                  }
                  return problems;
                }
                """));
        }
    }

    private async Task SetParentQuestionnaireAsync(bool enabled)
    {
        await using var scope = _api.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IPlatformFeatureService>()
            .UpdateAsync(new PlatformFeatureUpdate(ParentQuestionnaireEnabled: enabled), CancellationToken.None);
    }
}
