using Microsoft.Playwright;

namespace Jobsy.Tests;

/// <summary>Blazor circuit or NoBlazor banenkaart SSR readiness for Playwright smoke.</summary>
internal static class PlaywrightBanenkaartWait
{
    private static PageWaitForFunctionOptions Fn(int timeoutMs)
        => new() { Timeout = timeoutMs };

    private static PageWaitForSelectorOptions Sel(int timeoutMs)
        => new() { Timeout = timeoutMs };

    internal static async Task WaitForInteractiveAsync(IPage page, int timeoutMs = 60_000)
    {
        await page.WaitForFunctionAsync(
            """
            () => {
              if (document.querySelector('[data-banenkaart-ssr="1"]')) {
                const root = document.querySelector('[data-testid=banenkaart-ssr-root], [data-banenkaart-ssr="1"]');
                if (!root) return false;
                const canvas = document.querySelector('#job-map canvas, #job-map .maplibregl-canvas');
                if (canvas) {
                  const r = canvas.getBoundingClientRect();
                  if (r.width > 8 && r.height > 8) return true;
                }
                if (document.querySelector('[data-testid=kb-list-row], article.kb-list-row, .vacancy-list .job-card')) {
                  return true;
                }
                return !!(document.querySelector('.kb-filter-bar, .jobsy-chrome') && window.jobMap);
              }
              if (!(window.Blazor && window.Blazor._internal)) return false;
              const blazorCanvas = document.querySelector('#job-map canvas, #job-map .maplibregl-canvas');
              if (blazorCanvas) {
                const br = blazorCanvas.getBoundingClientRect();
                return br.width > 8 && br.height > 8;
              }
              return !!document.querySelector('.vacancy-pane, .kb-filter-bar');
            }
            """,
            null,
            Fn(timeoutMs));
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
            Fn(timeoutMs));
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

        await WaitForSsrListModeAsync(page);
    }

    internal static async Task WaitForListRowsOrEmptyAsync(IPage page, int timeoutMs = 30_000)
    {
        await page.WaitForSelectorAsync(
            "[data-testid=kb-list-row]:visible, article.kb-list-row:visible, .vacancy-list .job-card:visible, [data-testid=kb-empty-travel]:visible",
            Sel(timeoutMs));
    }

    internal static async Task WaitForStartPromptDismissedAsync(IPage page, int timeoutMs = 8_000)
    {
        await page.WaitForFunctionAsync(
            """
            () => {
              const root = document.querySelector('.jobsy-discovery');
              if (!root || !root.classList.contains('kb-start-prompt-open')) return true;
              const prompt = document.querySelector('.kb-start-prompt');
              return !prompt || prompt.offsetParent === null;
            }
            """,
            null,
            Fn(timeoutMs));
    }

    internal static async Task WaitForSsrListModeAsync(IPage page, int timeoutMs = 15_000)
    {
        await page.WaitForFunctionAsync(
            """
            () => {
              const root = document.querySelector('[data-banenkaart-ssr="1"]');
              return !!(root && (root.classList.contains('show-list') || root.getAttribute('data-kb-view') === 'list'));
            }
            """,
            null,
            Fn(timeoutMs));
    }

    internal static async Task WaitForClusterSheetHiddenAsync(IPage page, int timeoutMs = 5_000)
    {
        await page.WaitForFunctionAsync(
            """
            () => {
              const sheet = document.querySelector('.map-cluster-sheet');
              if (!sheet) return true;
              if (sheet.hasAttribute('hidden')) return true;
              const style = window.getComputedStyle(sheet);
              if (style.display === 'none' || style.visibility === 'hidden') return true;
              const r = sheet.getBoundingClientRect();
              return r.height < 2;
            }
            """,
            null,
            Fn(timeoutMs));
    }

    internal static async Task WaitForFilterSheetHiddenAsync(IPage page, int timeoutMs = 10_000)
    {
        var sheet = page.Locator("#discovery-filters");
        if (await sheet.CountAsync() == 0)
        {
            return;
        }

        await sheet.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = timeoutMs });
    }
}
