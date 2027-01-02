namespace Jobsy.Tests;

public class ChatAssistantRestyleGuardTests
{
    [Fact]
    public void Candidate_and_business_skins_use_brand_assets_and_context_flag()
    {
        var root = FindRepoRoot();
        var coach = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/LobsyCoach.razor"));
        var chat = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/LobsyAssistantChat.razor"));
        var css = File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/app.css"));
        var gate = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Features/ChatContextGreetingGate.cs"));
        var render = File.ReadAllText(Path.Combine(root, "render.yaml"));

        Assert.Contains("Lobsy-hulp", coach, StringComparison.Ordinal);
        Assert.Contains("lobsy-assistant--skin-warm", chat, StringComparison.Ordinal);
        Assert.Contains(CoachVariantBGuardSupport.DockComponent, chat, StringComparison.Ordinal);
        Assert.Contains(CoachVariantBGuardSupport.LobsterBtnClass, coach, StringComparison.Ordinal);
        Assert.DoesNotContain("UseMascot", chat, StringComparison.Ordinal);
        Assert.Contains("ContextGreetingGate", chat, StringComparison.Ordinal);
        Assert.Contains("CandidateChatContextBuilder", chat, StringComparison.Ordinal);
        Assert.Contains("ChatContextGreetingEnabled", gate, StringComparison.Ordinal);
        Assert.Contains("ChatContextGreetingEnabled", render, StringComparison.Ordinal);
        Assert.Contains("lobsy-assistant__chip", chat, StringComparison.Ordinal);
        Assert.Contains("Assistant.HumanLink", chat, StringComparison.Ordinal);

        var admin = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/Layout/AdminLayout.razor"));
        Assert.Contains("LobsyAssistantChat", admin, StringComparison.Ordinal);
        Assert.Contains("lobsy-coach-global-placement.css", File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/App.razor")), StringComparison.Ordinal);

        var mock = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/MockInterviewModal.razor"));
        var vacancy = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Components/Pages/VacancyDetail.razor"));
        Assert.Contains("mock-interview-modal--warm", mock, StringComparison.Ordinal);
        Assert.Contains(CoachVariantBGuardSupport.CoachAvatarAsset, mock, StringComparison.Ordinal);
        Assert.DoesNotContain("LobsyCoachAvatar", mock, StringComparison.Ordinal);
        Assert.Contains("VacancyMockInterviewCta", vacancy, StringComparison.Ordinal);
        Assert.Contains("lobsy-coach-cta--kb-rail", File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/features/kandidaat-banen.css")), StringComparison.Ordinal);
        Assert.DoesNotContain(".app-shell:has(.kb-detail) .lobsy-coach-cta", File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/features/kandidaat-banen.css")), StringComparison.Ordinal);
        Assert.Contains("mock-interview-modal__disclaimer-link", mock, StringComparison.Ordinal);
        Assert.Contains("Never use numeric scores", File.ReadAllText(Path.Combine(root, "Jobsy.Infrastructure/Services/MockInterviewService.cs")), StringComparison.Ordinal);
        Assert.Contains("mock-interview-compose__restart", mock, StringComparison.Ordinal);

        Assert.Contains(".app-shell:has(.kb-detail) .lobsy-coach-dock", css, StringComparison.Ordinal);
        Assert.DoesNotContain(".app-shell:has(.kb-detail) .lobsy-coach-cta", css, StringComparison.Ordinal);
        Assert.Contains("resize: vertical", css, StringComparison.Ordinal);
        var ctaMedallionIdx = css.IndexOf(".lobsy-coach-cta__medallion", StringComparison.Ordinal);
        Assert.True(ctaMedallionIdx >= 0);
        var ctaMedallionBlock = css.Substring(ctaMedallionIdx, Math.Min(220, css.Length - ctaMedallionIdx));
        Assert.Contains("position: static", ctaMedallionBlock, StringComparison.Ordinal);
        Assert.DoesNotContain("inset-inline-start: -6px", ctaMedallionBlock, StringComparison.Ordinal);
        var kbCss = File.ReadAllText(Path.Combine(root, "Jobsy.Web/wwwroot/css/features/kandidaat-banen.css"));
        Assert.Contains(".kb-detail__photo img", kbCss, StringComparison.Ordinal);
        Assert.Contains("object-fit: cover", kbCss, StringComparison.Ordinal);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Jobsy.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("Jobsy.sln not found.");
    }
}
