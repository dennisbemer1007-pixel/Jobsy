using Microsoft.Playwright;

namespace Jobsy.Tests;

/// <summary>Blazor circuit or NoBlazor banenkaart SSR readiness for Playwright smoke.</summary>
internal static class PlaywrightBanenkaartWait
{
    internal static async Task WaitForInteractiveAsync(IPage page, int timeoutMs = 60_000)
    {
        await page.WaitForFunctionAsync(
            """
            () => {
              if (document.querySelector('[data-banenkaart-ssr="1"]')) {
                const root = document.querySelector('[data-testid=banenkaart-ssr-root], [data-banenkaart-ssr="1"]');
                const map = document.querySelector('#job-map canvas, #job-map .maplibregl-canvas');
                return !!(root && (map || document.querySelector('.kb-filter-bar, .jobsy-chrome')));
              }
              return !!(window.Blazor && window.Blazor._internal);
            }
            """,
            null,
            new() { Timeout = timeoutMs });
    }

    internal static async Task WaitForFilterDelegationAsync(IPage page, int timeoutMs = 30_000)
    {
        if (await page.Locator("[data-banenkaart-ssr=\"1\"]").CountAsync() == 0)
        {
            return;
        }

        await page.WaitForFunctionAsync(
            """
            () => document.documentElement.dataset.banenkaartFilterDelegation === '1'
              || !!(window.jobsyBanenkaartCatalog && window.jobsyBanenkaartCatalog.isReady && window.jobsyBanenkaartCatalog.isReady());
            """,
            null,
            new() { Timeout = timeoutMs });
    }

    internal static async Task EnsureSsrListViewAsync(IPage page)
    {
        if (await page.Locator("[data-banenkaart-ssr=\"1\"]").CountAsync() == 0)
        {
            return;
        }

        var alreadyList = await page.EvaluateAsync<bool>(
            """
            () => {
              const root = document.querySelector('[data-banenkaart-ssr="1"]');
              return !!(root && (root.classList.contains('show-list') || root.getAttribute('data-kb-view') === 'list'));
            }
            """);
        if (alreadyList)
        {
            return;
        }

        var lijst = page.Locator("[data-testid=kb-view-lijst]").First;
        if (await lijst.CountAsync() > 0)
        {
            await lijst.ClickAsync();
        }
        else
        {
            await page.EvaluateAsync(
                """
                () => {
                  const root = document.querySelector('[data-banenkaart-ssr="1"]');
                  if (!root) return;
                  root.classList.add('show-list');
                  root.classList.remove('show-map');
                  root.setAttribute('data-kb-view', 'list');
                }
                """);
        }

        await page.WaitForFunctionAsync(
            """
            () => {
              const root = document.querySelector('[data-banenkaart-ssr="1"]');
              return !!(root && (root.classList.contains('show-list') || root.getAttribute('data-kb-view') === 'list'));
            }
            """,
            null,
            new() { Timeout = 15_000 });
    }

    internal static async Task WaitForListRowsOrEmptyAsync(IPage page, int timeoutMs = 30_000)
    {
        await page.WaitForSelectorAsync(
            "[data-testid=kb-list-row]:visible, article.kb-list-row:visible, .vacancy-list .job-card:visible, [data-testid=kb-empty-travel]:visible",
            new() { Timeout = timeoutMs });
    }
}
