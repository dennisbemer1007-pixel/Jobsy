using System.Net;
using System.Text;
using System.Text.Json;
using Jobsy.Web.Auth;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Playwright;

namespace Jobsy.Tests.E2e;

internal static class CoachVariantBOverlapAuditSupport
{
    internal sealed record AuditPage(string Name, string Path, string? LoginEmail);

    internal static readonly AuditPage[] Pages =
    [
        new("candidate-home", "/home", KbE2e.DefaultCompleteEmail),
        new("candidate-applications", "/candidate/applications", KbE2e.DefaultCompleteEmail),
        new("onboarding-step-1", "/candidate/start?step=1", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-2", "/candidate/start?step=2", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-3", "/candidate/start?step=3", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-4", "/candidate/start?step=4", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-5", "/candidate/start?step=5", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-6", "/candidate/start?step=6", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-7", "/candidate/start?step=7", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-8", "/candidate/start?step=8", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-9", "/candidate/start?step=9", "onboarding.e2e@jobsy.local"),
        new("onboarding-step-10", "/candidate/start?step=10", "onboarding.e2e@jobsy.local"),
        new("onboarding-kompas-ready", "/candidate/start/kompas", "onboarding.e2e@jobsy.local"),
        new("candidate-paspoort", "/candidate/paspoort", KbE2e.DefaultCompleteEmail),
        new("candidate-tests", "/candidate/ontdekkingsreis", KbE2e.DefaultCompleteEmail),
        new("candidate-banenkaart", "/banenkaart", KbE2e.DefaultCompleteEmail),
        new("candidate-saved", "/candidate/liked", KbE2e.DefaultCompleteEmail),
        new("candidate-settings", "/candidate/settings", KbE2e.DefaultCompleteEmail),
        new("employer-home", "/werkgever", VacancyWizardE2e.EmployerEmail),
        new("public-banenkaart", "/banenkaart", null),
        new("login", "/login", null),
        new("status-404", "/status/404", null),
        new("gemeente", "/home", "gemeente@jobsy.local"),
        new("loopbaan-apk-login", "/loopbaan-apk", null),
        new("admin-dashboard", "/admin", "admin@jobsy.local"),
        new("werkgever-sollicitaties-lijst", "/werkgever/sollicitaties?view=lijst", VacancyWizardE2e.EmployerEmail),
        new("intermediair", "/intermediary", "intermediair@jobsy.local"),
        new("school", "/school", "schoolbeheer@jobsy.local"),
        new("admin", "/admin/organisaties", "admin@jobsy.local"),
        new("leraar", "/leraar", "leraar@jobsy.local"),
        new("mbo-overzicht", "/leerling/mbo-hbo/overzicht", null),
        new("mbo-uitleg", "/leerling/mbo-hbo/uitleg", null),
        new("mbo-test-vakken", "/leerling/mbo-hbo/test/vakken", null),
        new("mbo-test-interesse", "/leerling/mbo-hbo/test/interesse", null),
        new("mbo-test-werkwaarden", "/leerling/mbo-hbo/test/werkwaarden", null),
        new("mbo-uitkomst-vakken", "/leerling/mbo-hbo/uitkomst/vakken", null),
        new("mbo-paspoort", "/leerling/mbo-hbo/paspoort", null),
    ];

    internal sealed class OverlapAuditDto
    {
        public bool Ok { get; set; }
        public bool Skip { get; set; }
        public string Reason { get; set; } = "";
        public List<string> Hits { get; set; } = [];
    }

    internal static async Task<bool> LoginAsync(IPage page, string baseUrl, string email, string password = KbE2e.DefaultPassword)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            if (await KbE2e.TryLoginAsync(page, baseUrl, email, password))
            {
                return true;
            }

            await page.WaitForTimeoutAsync(1200);
        }

        return false;
    }

    internal static async Task EnsureSchoolsEnabledAsync()
    {
        await PatchPlatformFeaturesAsync(s => s.SchoolsEnabled = true);
    }

    internal static async Task EnsureEmployersEnabledAsync()
    {
        await PatchPlatformFeaturesAsync(s => s.EmployersEnabled = true);
    }

    internal static async Task EnsureMunicipalitiesEnabledAsync()
    {
        await PatchPlatformFeaturesAsync(s => s.MunicipalitiesEnabled = true);
    }

    internal static async Task EnsureEmployerLoopbaanApkEnabledAsync()
    {
        await PatchPlatformFeaturesAsync(s => s.EmployerLoopbaanApkEnabled = true);
    }

    internal static async Task EnsureZeelandMunicipalityDemoAsync()
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return;
        }

        await EnsureMunicipalitiesEnabledAsync();
        await EnsureSchoolsEnabledAsync();

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Lobsy:DeploymentEnvironment"] = "Acceptatie",
                ["JobsyFeatures:SchoolsEnabled"] = "true",
            })
            .Build();
        await Jobsy.Infrastructure.Ops.AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(
            db,
            config,
            Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);
    }

    internal static async Task RestartCiWebAsync()
    {
        var script = Path.Combine(KbE2e.FindRepoRoot(), ".github", "scripts", "restart-ci-web.sh");
        if (!File.Exists(script))
        {
            return;
        }

        using var process = System.Diagnostics.Process.Start(
            new System.Diagnostics.ProcessStartInfo
            {
                FileName = "bash",
                ArgumentList = { script },
                WorkingDirectory = KbE2e.FindRepoRoot(),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });
        if (process is null)
        {
            return;
        }

        await process.WaitForExitAsync();
        for (var i = 0; i < 60; i++)
        {
            if (await KbE2e.IsReachableAsync("http://127.0.0.1:5201"))
            {
                return;
            }

            await Task.Delay(1000);
        }
    }

    private static async Task PatchPlatformFeaturesAsync(Action<PlatformFeatureSettings> patch)
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return;
        }

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var row = await db.PlatformFeatureSettings.FirstOrDefaultAsync();
        if (row is null)
        {
            row = new PlatformFeatureSettings
            {
                Id = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
            };
            db.PlatformFeatureSettings.Add(row);
        }

        patch(row);
        await db.SaveChangesAsync();
    }

    internal static async Task<(Guid SchoolId, Guid ClassId, string Code)?> SeedCompletedGroep78DitBenJijPupilAsync()
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return null;
        }

        await EnsureSchoolsEnabledAsync();
        var repoRoot = KbE2e.FindRepoRoot();
        var contentRoot = Path.Combine(repoRoot, "Jobsy.Web");
        var keyPath = Path.Combine(contentRoot, "scholen-code-hmac.key");
        var keySource = Path.Combine(repoRoot, "Jobsy.Api", "scholen-code-hmac.key");
        if (!File.Exists(keyPath) && File.Exists(keySource))
        {
            File.Copy(keySource, keyPath);
        }

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var schoolClass = await db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == DemoSchoolIds.ClassGroep78Id);
        if (schoolClass is null)
        {
            return null;
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            schoolClass.TestWindow = TestWindowState.Open;
            await db.SaveChangesAsync();
        }

        var config = new ConfigurationBuilder().Build();
        var env = new E2eWebContentHostEnvironment(contentRoot);
        var dp = DataProtectionProvider.Create(Path.Combine(contentRoot, "dp-keys-e2e-audit"));
        var codes = new PupilCodeService(db, dp, config, env);
        var created = await codes.GenerateAsync(1, schoolClass);
        var codeRow = created[0];

        var registry = new PupilQuestionSetRegistry();
        var def = registry.Get(PupilQuestionSet.Groep78);
        var bank = def.Bank;
        var answers = bank.AllItems.ToDictionary(i => i.Id, _ => 4);
        var vakMap = PupilVakScores.AllSubjectKeys.ToDictionary(k => k, _ => (3, 3));
        var now = DateTime.UtcNow;
        var progress = codeRow.Progress;
        if (progress is null)
        {
            progress = new PupilProgress
            {
                PupilCodeId = codeRow.Id,
                LikesJson = "[]",
                DislikesJson = "[]",
                StartedAtUtc = now,
                UpdatedAtUtc = now,
            };
            db.PupilProgresses.Add(progress);
        }

        progress.QuestionScoringVersion = PupilG78ScoringVersions.V3;
        progress.AnswersJson = JsonSerializer.Serialize(answers);
        progress.PuzzlesJson = BuildG78PuzzlesJson(def, bank.AllItems.Count, completeActiveGate: true);
        progress.VakScoresJson = PupilVakScores.Serialize(vakMap);
        progress.CurrentIndex = bank.AllItems.Count;
        progress.JourneyThemeKey = PupilJourneyTheme.ZeeExpeditie;
        progress.JourneyThemeChosenAtUtc = now;
        progress.ChipsSavedAtUtc = now;
        progress.LikesJson = """["lezen","dieren"]""";
        progress.DislikesJson = """["lang-stilzitten"]""";
        progress.DreamJobKey = "kok";
        progress.CompletedAtUtc = now;
        progress.UpdatedAtUtc = now;
        codeRow.Status = PupilCodeStatus.Completed;
        await db.SaveChangesAsync();
        if (codeRow.Result is null)
        {
            var builder = new PupilResultBuilder(db, registry, new AlwaysOffG78ContrastGate());
            await builder.BuildAsync(codeRow.Id);
        }

        var plain = codes.Unprotect(codeRow.CodeProtected);
        return string.IsNullOrWhiteSpace(plain)
            ? null
            : (DemoSchoolIds.SchoolId, DemoSchoolIds.ClassGroep78Id, PupilCodeFormat.Display(plain!.Trim()));
    }

    private static string BuildG78PuzzlesJson(PupilQuestionSetDef def, int answered, bool completeActiveGate)
    {
        var map = new Dictionary<string, int>();
        foreach (var slot in def.PuzzleSlots)
        {
            if (slot.AfterItem < answered
                || (completeActiveGate && slot.AfterItem <= answered))
            {
                map[slot.PuzzleKey] = (int)PupilPuzzleStatus.Done;
            }
        }

        return JsonSerializer.Serialize(map);
    }

    private sealed class AlwaysOffG78ContrastGate : IG78ContrastQuestionsGate
    {
        public Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
    }

    internal static async Task<(Guid SchoolId, Guid ClassId, string Code)?> SeedFreshMboPupilAsync(
        IBrowser browser,
        string baseUrl)
    {
        _ = browser;
        _ = baseUrl;
        await EnsureSchoolsEnabledAsync();
        return await SeedFreshMboPupilViaDatabaseAsync();
    }

    internal static async Task<(Guid SchoolId, Guid ClassId, string Code)?> SeedFreshMboPupilViaDatabaseAsync()
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return null;
        }

        var repoRoot = KbE2e.FindRepoRoot();
        var contentRoot = Path.Combine(repoRoot, "Jobsy.Web");
        var keyPath = Path.Combine(contentRoot, "scholen-code-hmac.key");
        var keySource = Path.Combine(repoRoot, "Jobsy.Api", "scholen-code-hmac.key");
        if (!File.Exists(keyPath) && File.Exists(keySource))
        {
            File.Copy(keySource, keyPath);
        }

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var schoolClass = await db.SchoolClasses
            .FirstOrDefaultAsync(c => c.Id == DemoSchoolIds.ClassMbo2Id);
        if (schoolClass is null)
        {
            return null;
        }

        if (schoolClass.TestWindow != TestWindowState.Open)
        {
            schoolClass.TestWindow = TestWindowState.Open;
            await db.SaveChangesAsync();
        }

        var config = new ConfigurationBuilder().Build();
        var env = new E2eWebContentHostEnvironment(contentRoot);
        var dp = DataProtectionProvider.Create(Path.Combine(contentRoot, "dp-keys-e2e-audit"));
        var codes = new PupilCodeService(db, dp, config, env);
        var created = await codes.GenerateAsync(1, schoolClass);
        var plain = codes.Unprotect(created[0].CodeProtected);
        if (string.IsNullOrWhiteSpace(plain))
        {
            return null;
        }

        var display = PupilCodeFormat.Display(plain);
        await EnsureVakkenBlockCompletedAsync(created[0].Id);
        return (DemoSchoolIds.SchoolId, DemoSchoolIds.ClassMbo2Id, display);
    }

    internal static async Task EnsureVakkenBlockCompletedAsync(Guid pupilCodeId)
    {
        var conn = Environment.GetEnvironmentVariable("ConnectionStrings__JobsyDb");
        if (string.IsNullOrWhiteSpace(conn))
        {
            return;
        }

        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseNpgsql(conn, npgsql => npgsql.UseNetTopologySuite())
            .Options;
        await using var db = new JobsyDbContext(options);
        var progress = await db.PupilProgresses.FirstOrDefaultAsync(p => p.PupilCodeId == pupilCodeId);
        if (progress is null)
        {
            progress = new PupilProgress
            {
                PupilCodeId = pupilCodeId,
                MboHboProgressJson = new PupilMboHboProgressState().ToJson(),
                StartedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow,
            };
            db.PupilProgresses.Add(progress);
        }

        var state = PupilMboHboProgressState.Parse(progress.MboHboProgressJson);
        state.IntroSeen = true;
        state.BlocksCompleted[PupilMboHboProgressState.BlockKey(PupilMboHboBlock.Vakken)] =
            DateTime.UtcNow.ToString("O", System.Globalization.CultureInfo.InvariantCulture);
        progress.MboHboProgressJson = state.ToJson();
        await db.SaveChangesAsync();
    }

    internal static async Task<bool> PupilLoginHttpAsync(
        IBrowserContext context,
        string baseUrl,
        Guid schoolId,
        Guid classId,
        string plainCode)
    {
        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var http = new HttpClient(handler) { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/") };
        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["schoolId"] = schoolId.ToString("D"),
            ["classId"] = classId.ToString("D"),
            ["code"] = plainCode,
        });
        using var response = await http.PostAsync("leerling/login", body);
        if (response.StatusCode is not HttpStatusCode.Redirect and not HttpStatusCode.Found)
        {
            return false;
        }

        if (!response.Headers.TryGetValues("Set-Cookie", out var setCookies))
        {
            return false;
        }

        var playwrightCookies = new List<Microsoft.Playwright.Cookie>();
        foreach (var header in setCookies)
        {
            var parts = header.Split(';', 2)[0].Split('=', 2);
            if (parts.Length != 2)
            {
                continue;
            }

            playwrightCookies.Add(new Microsoft.Playwright.Cookie
            {
                Name = parts[0].Trim(),
                Value = parts[1].Trim(),
                Domain = "127.0.0.1",
                Path = "/",
                Url = baseUrl,
            });
        }

        if (playwrightCookies.Count == 0)
        {
            return false;
        }

        await context.AddCookiesAsync(playwrightCookies);
        return true;
    }

    internal static async Task<bool> PupilLoginAsync(IPage page, string baseUrl, Guid schoolId, Guid classId, string plainCode)
    {
        var loginUrl = $"{baseUrl}/leerling?schoolId={schoolId:D}&classId={classId:D}";
        var classValue = classId.ToString("D");
        await page.Context.ClearCookiesAsync();
        await page.GotoAsync(loginUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.EvaluateAsync(
            """
            ([id, code]) => new Promise((resolve, reject) => {
              const deadline = performance.now() + 30000;
              const tick = () => {
                const select = document.querySelector('select[name=classId]');
                const input = document.querySelector('input[name=code]');
                const classInput = document.querySelector('input[name=classId]');
                if (input) {
                  if (select) {
                    const option = [...select.options].find(o => o.value === id);
                    if (!option) { setTimeout(tick, 50); return; }
                    option.selected = true;
                    select.value = id;
                  } else if (classInput) {
                    classInput.value = id;
                  }
                  input.value = code;
                  const form = input.closest('form');
                  if (!form) { reject(new Error('no form')); return; }
                  if (typeof form.requestSubmit === 'function') form.requestSubmit();
                  else form.submit();
                  resolve(true);
                  return;
                }
                if (performance.now() > deadline) reject(new Error('login timeout'));
                else setTimeout(tick, 50);
              };
              tick();
            })
            """,
            new object[] { classValue, plainCode });
        await page.WaitForURLAsync(
            url => !url.Contains("/leerling?", StringComparison.OrdinalIgnoreCase)
                || url.Contains("error=", StringComparison.OrdinalIgnoreCase),
            new() { Timeout = 90_000 });
        if (page.Url.Contains("error=", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    internal static async Task WaitForCoachChromeAsync(IPage page, string pageName)
    {
        await PlaywrightCookieConsent.AcceptOnPageAsync(page);

        if (pageName.Contains("dit-ben-jij", StringComparison.Ordinal))
        {
            try
            {
                await page.WaitForSelectorAsync(
                    "[data-testid=leerling-dit-ben-jij], [data-testid=ll-g78-coach], [data-testid=ll-g78-coach-mobile], #lobsy-coach-btn",
                    new() { Timeout = 90_000, State = WaitForSelectorState.Attached });
                await page.WaitForTimeoutAsync(600);
            }
            catch
            {
                // evaluated in viewport audit
            }

            return;
        }

        if (pageName.StartsWith("mbo-", StringComparison.Ordinal))
        {
            try
            {
                await page.WaitForSelectorAsync(
                    "#lobsy-coach-btn.lobsy-coach-dock__btn--lobster-b, .mhbo-foot-coach img",
                    new() { Timeout = 45_000, State = WaitForSelectorState.Visible });
            }
            catch
            {
                // evaluated in overlap audit
            }

            return;
        }

        if (string.Equals(pageName, "vacancy-mock-interview", StringComparison.Ordinal))
        {
            try
            {
                await page.WaitForSelectorAsync("[data-testid=kb-detail]", new() { Timeout = 60_000, State = WaitForSelectorState.Attached });
                await page.WaitForSelectorAsync(
                    "[data-testid=vacancy-mock-interview-cta] .lobsy-coach-cta__btn",
                    new() { Timeout = 90_000, State = WaitForSelectorState.Visible });
            }
            catch
            {
                // evaluated below
            }

            return;
        }

        try
        {
            await page.WaitForSelectorAsync(
                "#lobsy-coach-btn, #lobsy-assistant-launcher-btn, .lobsy-coach-cta--variant-b",
                new() { Timeout = 45_000, State = WaitForSelectorState.Visible });
            await page.EvaluateAsync(
                """
                () => {
                  if (typeof window.jobsyCoachDock?.syncBottomNavHeight === 'function') {
                    window.jobsyCoachDock.syncBottomNavHeight();
                  }
                  if (typeof window.jobsyCoachDock?.syncStickyFooters === 'function') {
                    window.jobsyCoachDock.syncStickyFooters();
                  }
                  document.querySelectorAll('.bottom-nav, nav.bottom-nav').forEach(nav => {
                    if (!nav || !window.jobsyCoachDock?.bind) return;
                    const h = Math.ceil(nav.getBoundingClientRect().height);
                    if (h > 0) {
                      document.documentElement.style.setProperty('--bottom-nav-h', h + 'px');
                    }
                  });
                }
                """);
            await page.WaitForTimeoutAsync(400);
        }
        catch
        {
            // no-coach surfaces as test failure
        }

        if (page.Url.Contains("/banenkaart", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                await page.WaitForSelectorAsync(
                    ".maplibregl-ctrl-zoom-in, .job-map-locate",
                    new() { Timeout = 45_000, State = WaitForSelectorState.Attached });
                await page.WaitForTimeoutAsync(600);
            }
            catch
            {
                // overlap audit will surface map chrome issues
            }
        }
    }

    internal static async Task<OverlapAuditDto> EvaluateOverlapAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(
            """
            () => JSON.stringify((() => {
              const interactiveSelector = 'a, button, input, select, textarea, [role=button]';
              const coachBtn = document.querySelector('#lobsy-coach-btn');
              const coachRoot = coachBtn?.closest('.lobsy-coach-dock, .lobsy-coach-dock--variant-b')
                || document.querySelector('.lobsy-coach-dock, .lobsy-coach-dock--variant-b');
              if (!coachRoot) {
                return { ok: true, skip: true, reason: 'no-coach', hits: [] };
              }
              const rootSt = getComputedStyle(coachRoot);
              if (rootSt.display === 'none' || rootSt.visibility === 'hidden' || Number(rootSt.opacity) < 0.05) {
                return { ok: true, skip: true, reason: 'no-coach', hits: [] };
              }
              if (coachBtn) {
                const btnSt = getComputedStyle(coachBtn);
                if (btnSt.display === 'none' || btnSt.visibility === 'hidden' || Number(btnSt.opacity) < 0.05) {
                  return { ok: true, skip: true, reason: 'no-coach', hits: [] };
                }
              }
              const coachNodes = new Set();
              coachRoot.querySelectorAll('*').forEach(n => coachNodes.add(n));
              coachNodes.add(coachRoot);

              const boxFrom = (r) => ({ left: r.left, top: r.top, right: r.right, bottom: r.bottom });
              const centerInside = (target, box) => {
                const cx = (target.left + target.right) / 2;
                const cy = (target.top + target.bottom) / 2;
                return cx >= box.left && cx <= box.right && cy >= box.top && cy <= box.bottom;
              };
              const labelFor = (el) => {
                const tag = (el.tagName || '').toLowerCase();
                const id = el.id ? '#' + el.id : '';
                const testid = el.getAttribute('data-testid');
                const cls = el.classList && el.classList.length
                  ? '.' + Array.from(el.classList).slice(0, 2).join('.')
                  : '';
                return tag + id + (testid ? '[data-testid=' + testid + ']' : '') + cls;
              };
              const isInteractiveTarget = (el) => {
                if (!el || coachNodes.has(el)) return false;
                if (el.closest('.lobsy-coach-dock, #lobsy-assistant-ssr-shell, #lobsy-assistant-panel')) return false;
                if (el.closest('.pub-skip')) return false;
                if (el.closest('.job-map .maplibregl-ctrl, .job-map-locate, .job-map-style-switch')) return false;
                if (el.closest('.bottom-nav, .sch-bottom-nav, .wg-bottom-nav')) return false;
                const st = getComputedStyle(el);
                if (st.display === 'none' || st.visibility === 'hidden' || Number(st.opacity) < 0.05) return false;
                const r = el.getBoundingClientRect();
                if (r.width < 6 || r.height < 6) return false;
                return true;
              };

              const scrollMax = () => Math.max(
                document.documentElement.scrollHeight - window.innerHeight,
                document.body.scrollHeight - window.innerHeight,
                0);
              const scrollYs = [0];
              const maxY = scrollMax();
              if (maxY > 4) scrollYs.push(maxY);

              const hits = [];
              const seen = new Set();
              const savedY = window.scrollY;
              const coachHit = coachBtn || coachRoot;
              for (const y of scrollYs) {
                window.scrollTo(0, y);
                const cr = coachHit.getBoundingClientRect();
                const cbox = boxFrom(cr);
                document.querySelectorAll(interactiveSelector).forEach(el => {
                  if (!isInteractiveTarget(el)) return;
                  const r = el.getBoundingClientRect();
                  if (!centerInside(boxFrom(r), cbox)) return;
                  const key = labelFor(el) + '|' + Math.round(y);
                  if (seen.has(key)) return;
                  seen.add(key);
                  hits.push(labelFor(el) + '@scroll' + Math.round(y));
                });
                document.querySelectorAll('.cookie-consent button, .cookie-consent a').forEach(el => {
                  if (!isInteractiveTarget(el)) return;
                  const r = el.getBoundingClientRect();
                  if (!centerInside(boxFrom(r), cbox)) return;
                  const key = 'cookie|' + labelFor(el) + '|' + Math.round(y);
                  if (seen.has(key)) return;
                  seen.add(key);
                  hits.push('cookie⨯' + labelFor(el) + '@scroll' + Math.round(y));
                });
              }
              window.scrollTo(0, savedY);

              return { ok: hits.length === 0, skip: false, reason: hits.length ? hits.slice(0, 12).join('; ') : 'ok', hits };
            })())
            """);

        return JsonSerializer.Deserialize<OverlapAuditDto>(json, JsonOpts()) ?? new OverlapAuditDto();
    }

    internal static async Task<bool> IsFloatingCoachHiddenAsync(IPage page)
    {
        return await page.EvaluateAsync<bool>(
            """
            () => {
              const dock = document.querySelector('.lobsy-coach-dock, .lobsy-coach-dock--variant-b');
              if (!dock) return true;
              const st = getComputedStyle(dock);
              return st.visibility === 'hidden' || st.display === 'none' || Number(st.opacity) < 0.05;
            }
            """);
    }

    internal static async Task<OverlapAuditDto> EvaluateOnboardingCoachOverlapAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(
          """
      () => JSON.stringify((() => {
        const coachBtn = document.querySelector('#lobsy-coach-btn.lobsy-coach-dock__btn--lobster-b, #lobsy-coach-btn');
        if (!coachBtn) return { ok: true, skip: true, reason: 'no-coach', hits: [] };
        const dock = coachBtn.closest('.lobsy-coach-dock');
        const st = getComputedStyle(coachBtn);
        const dockSt = dock ? getComputedStyle(dock) : st;
        if (st.display === 'none' || st.visibility === 'hidden' || st.opacity === '0'
            || dockSt.display === 'none' || dockSt.visibility === 'hidden' || dockSt.opacity === '0') {
          return { ok: true, skip: true, reason: 'no-coach', hits: [] };
        }
        const coachRect = coachBtn.getBoundingClientRect();
        const coachBox = {
          left: coachRect.left,
          top: coachRect.top,
          right: coachRect.right,
          bottom: coachRect.bottom
        };
        if (coachRect.width < 8 || coachRect.height < 8) {
          return { ok: true, skip: true, reason: 'coach-tiny', hits: [] };
        }
        const coachRoots = new Set();
        dock?.querySelectorAll('*').forEach(n => coachRoots.add(n));
        coachRoots.add(coachBtn);
        const inter = (a, b) => a.left < b.right && a.right > b.left && a.top < b.bottom && a.bottom > b.top;
        const hits = [];
        const targets = document.querySelectorAll(
          '.ob-v3-info-banner, .ob-v3-info-banner__text, .ob-v3-chrome__meta, .ob-v3-chrome__saved, ' +
          '.ob-v3-step__title, .ob-finale__lead, .ob-finale h1, ' +
          '.ob-rustig__kompas-tests p, .ob-rustig__kompas-directions p, ' +
          '[data-testid=onboarding-kompas-go-passport], [data-testid=onboarding-kompas-complete], ' +
          '.ob-v3-dfoot__next, [data-testid=onboarding-next], [data-testid=onboarding-skip], ' +
          '[data-testid=onboarding-back], .ob-v3-dream-unknown-mobile, [data-testid=onboarding-dream-unknown-mobile], ' +
          'button, a, input, select, textarea, [role=button], [role=link]');
        targets.forEach(el => {
          if (coachRoots.has(el) || el.closest('.lobsy-coach-dock, #lobsy-assistant-ssr-shell')) return;
          const cs = getComputedStyle(el);
          if (cs.display === 'none' || cs.visibility === 'hidden' || cs.opacity === '0') return;
          const r = el.getBoundingClientRect();
          if (r.width < 8 || r.height < 8) return;
          const box = { left: r.left, top: r.top, right: r.right, bottom: r.bottom };
          if (!inter(coachBox, box)) return;
          const id = el.id ? '#' + el.id : '';
          const testId = el.getAttribute('data-testid');
          const tag = (el.tagName || '').toLowerCase();
          hits.push(tag + id + (testId ? '[data-testid=' + testId + ']' : ''));
        });
        return { ok: hits.length === 0, skip: false, reason: hits.length ? hits.join('; ') : 'ok', hits };
      })())
      """);
        return JsonSerializer.Deserialize<OverlapAuditDto>(json, JsonOpts()) ?? new OverlapAuditDto();
    }

    internal static async Task<OverlapAuditDto> EvaluateCoachViewportFitAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(
            """
            () => JSON.stringify((() => {
              const btn = document.querySelector('#lobsy-coach-btn.lobsy-coach-dock__btn--lobster-b, #lobsy-coach-btn');
              const root = btn?.closest('.lobsy-coach-dock, .lobsy-coach-dock--variant-b')
                || document.querySelector('.lobsy-coach-dock, .lobsy-coach-dock--variant-b');
              const inline = document.querySelector('[data-testid=ll-g78-coach], [data-testid=ll-g78-coach-mobile]');
              const el = btn || root || inline;
              if (!el) return { ok: false, skip: true, reason: 'no-coach', hits: [] };
              const st = getComputedStyle(el);
              if (st.display === 'none' || st.visibility === 'hidden' || Number(st.opacity) < 0.05) {
                return { ok: false, skip: true, reason: 'no-coach', hits: [] };
              }
              const r = el.getBoundingClientRect();
              if (r.width < 6 || r.height < 6) {
                return { ok: false, skip: true, reason: 'coach-tiny', hits: [] };
              }
              const m = 2;
              const w = window.innerWidth;
              const h = window.innerHeight;
              const checkAt = (y) => {
                window.scrollTo(0, y);
                const rr = el.getBoundingClientRect();
                const local = [];
                if (rr.left < m) local.push('clip-left@' + y);
                if (rr.top < m) local.push('clip-top@' + y);
                if (rr.right > w - m) local.push('clip-right@' + y);
                if (rr.bottom > h - m) local.push('clip-bottom@' + y);
                return local;
              };
              const savedY = window.scrollY;
              const isInlineOnly = !!inline && !root && !btn;
              const maxY = Math.max(
                document.documentElement.scrollHeight - window.innerHeight,
                document.body.scrollHeight - window.innerHeight,
                0);
              const hits = [...checkAt(0)];
              if (!isInlineOnly && maxY > 4) hits.push(...checkAt(maxY));
              window.scrollTo(0, savedY);
              return { ok: hits.length === 0, skip: false, reason: hits.length ? hits.join(';') : 'ok', hits };
            })())
            """);

        return JsonSerializer.Deserialize<OverlapAuditDto>(json, JsonOpts()) ?? new OverlapAuditDto();
    }

    internal static async Task<OverlapAuditDto> EvaluateVakkenViewportFitAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(
            """
            () => JSON.stringify((() => {
              window.scrollTo(0, 0);
              const foot = document.querySelector('[data-testid=mhbo-test-nav]');
              if (!foot) return { ok: false, skip: false, reason: 'no-footer', hits: [] };
              const fr = foot.getBoundingClientRect();
              const margin = 2;
              const ok = fr.bottom <= window.innerHeight - margin;
              const reason = ok
                ? 'ok'
                : 'footer-below-fold:' + Math.round(fr.bottom) + '>' + Math.round(window.innerHeight);
              return { ok, skip: false, reason, hits: ok ? [] : ['scroll-required'] };
            })())
            """);

        return JsonSerializer.Deserialize<OverlapAuditDto>(json, JsonOpts()) ?? new OverlapAuditDto();
    }

    private static JsonSerializerOptions JsonOpts() => new()
    {
        PropertyNameCaseInsensitive = true,
    };

    internal static async Task WriteSummaryMarkdownAsync(
        string outDir,
        IEnumerable<(string Page, int Viewport, bool Pass, string Note)> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Coach variant B overlap audit");
        sb.AppendLine();
        sb.AppendLine("| Pagina | VP | PASS | Notitie |");
        sb.AppendLine("|--------|-----|------|---------|");
        foreach (var row in rows.OrderBy(r => r.Page).ThenBy(r => r.Viewport))
        {
            sb.AppendLine($"| {row.Page} | {row.Viewport} | {(row.Pass ? "PASS" : "FAIL")} | {row.Note} |");
        }

        await File.WriteAllTextAsync(Path.Combine(outDir, "OVERLAP-AUDIT.md"), sb.ToString());
    }

    internal sealed class E2eWebContentHostEnvironment(string contentRoot) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Jobsy.Web";
        public string ContentRootPath { get; set; } = contentRoot;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

}
