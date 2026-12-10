using System.Globalization;
using System.Net;
using System.Text;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Scholen;

/// <summary>School › Team › Leraren mockup sections.</summary>
public static class SchoolTeachersSsrHtml
{
    public static void AppendTeamOverview(
        StringBuilder sb,
        IReadOnlyList<SchoolPortalTeacherListItemDto> teachers,
        IReadOnlyList<SchoolPortalClassListItemDto> classes,
        string antiforgery)
    {
        sb.Append("<section class=\"sch-card\"><h2>Wie mag wat?</h2><p>");
        sb.Append(E("Een leraar of een schoolbeheerder. Je kiest dit als je iemand uitnodigt. Je kunt het later wijzigen."));
        sb.Append("</p><p><strong>Schoolbeheerder:</strong> ");
        sb.Append(E("Regelt klassen, codes, leraren en privacy. Ziet alle klassen en de totalen van de school."));
        sb.Append("</p><p><strong>Leraar:</strong> ");
        sb.Append(E("Ziet alleen de eigen klassen: codes, voortgang en paspoorten van de leerlingen."));
        sb.Append("</p></section>");

        sb.Append("<section class=\"sch-card\"><h2>Waarom 2FA?</h2><div class=\"sch-mfa-steps\">");
        AppendMfaStep(sb, "1", "Wachtwoord", "Zoals altijd.");
        sb.Append("<span class=\"sch-mfa-steps__arrow\" aria-hidden=\"true\">›</span>");
        AppendMfaStep(sb, "2", "Code uit de app", "Op je telefoon.");
        sb.Append("<span class=\"sch-mfa-steps__arrow\" aria-hidden=\"true\">›</span>");
        AppendMfaStep(sb, "3", "Binnen", "Klaar!");
        sb.Append("</div><p class=\"muted\">");
        sb.Append(E("Inloggen met Microsoft of Google van school telt ook."));
        sb.Append("</p></section>");

        var mfaOn = teachers.Count(t => t.AuthenticatorEnabled);
        var total = teachers.Count;
        if (total > 0)
        {
            var need = total - mfaOn;
            sb.Append("<div class=\"sch-banner-info sch-banner-info--gold\">");
            sb.Append(E(DutchCount.MfaCollegaBanner(mfaOn, total)));
            if (need > 0)
            {
                sb.Append(" · ");
                var needWord = need == 1 ? "collega" : "collega's";
                var needVerb = need == 1 ? "moet" : "moeten";
                sb.Append(E(
                    $"{need} {needWord} {needVerb} het nog instellen. Dat kan in 2 minuten."));
            }

            sb.Append("</div>");
        }

        var noTeacher = classes.Where(c => c.TeacherNames.Count == 0).ToList();
        if (noTeacher.Count == 1)
        {
            var c = noTeacher[0];
            sb.Append("<div class=\"sch-banner-info\">");
            sb.Append(E("1 klas zonder leraar"));
            sb.Append(" · ");
            sb.Append(E($"Klas {c.ClassName} heeft nog geen leraar."));
            sb.Append(" <a class=\"btn-compact\" href=\"/school/klassen/");
            sb.Append(c.Id.ToString("D"));
            sb.Append("\">");
            sb.Append(E("Leraar kiezen"));
            sb.Append("</a></div>");
        }

        _ = antiforgery;
    }

    public static string RolePillHtml(SchoolPortalTeacherListItemDto teacher)
    {
        var isAdmin = string.Equals(teacher.StaffRole, JobsyRoles.SchoolAdmin, StringComparison.OrdinalIgnoreCase);
        var sb = new StringBuilder();
        sb.Append("<span class=\"sch-pill ");
        sb.Append(isAdmin ? "sch-pill--gold" : "sch-pill--muted");
        sb.Append("\">");
        sb.Append(E(isAdmin ? "Schoolbeheerder" : "Leraar"));
        sb.Append("</span>");
        if (teacher.Classes.Count == 0 && !isAdmin)
        {
            sb.Append(" <span class=\"sch-chip\">");
            sb.Append(E("Nog geen klas"));
            sb.Append("</span>");
        }

        return sb.ToString();
    }

    public static string RoleChangeFormHtml(SchoolPortalTeacherListItemDto teacher, string antiforgery)
    {
        var isAdmin = string.Equals(teacher.StaffRole, JobsyRoles.SchoolAdmin, StringComparison.OrdinalIgnoreCase);
        var confirm = isAdmin
            ? $"Rol wijzigen voor {teacher.DisplayName}? {teacher.DisplayName} ziet dan alleen de eigen klassen."
            : $"Rol wijzigen voor {teacher.DisplayName}? {teacher.DisplayName} ziet dan alle klassen en kan leraren beheren.";
        var sb = new StringBuilder();
        sb.Append("<form method=\"post\" action=\"/school/leraren/");
        sb.Append(teacher.UserId.ToString("D"));
        sb.Append("/role\" class=\"sch-inline-form\" data-sch-confirm=\"");
        sb.Append(E(confirm));
        sb.Append("\">");
        sb.Append(antiforgery);
        sb.Append("<input type=\"hidden\" name=\"role\" value=\"");
        sb.Append(E(isAdmin ? JobsyRoles.Teacher : JobsyRoles.SchoolAdmin));
        sb.Append("\" /><button type=\"submit\" class=\"btn-compact\">");
        sb.Append(E("Rol wijzigen"));
        sb.Append("</button></form>");
        return sb.ToString();
    }

    private static void AppendMfaStep(StringBuilder sb, string n, string title, string body)
    {
        sb.Append("<div class=\"sch-mfa-step\"><span class=\"sch-mfa-step__n\">");
        sb.Append(E(n));
        sb.Append("</span><strong>");
        sb.Append(E(title));
        sb.Append("</strong><span class=\"muted\">");
        sb.Append(E(body));
        sb.Append("</span></div>");
    }

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
}
