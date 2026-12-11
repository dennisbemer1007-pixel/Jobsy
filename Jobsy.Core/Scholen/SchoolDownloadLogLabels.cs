using Jobsy.Core.Authorization;

namespace Jobsy.Core.Scholen;

/// <summary>Dutch labels for school privacy download log (resource + action keys).</summary>
public static class SchoolDownloadLogLabels
{
    public const string DefaultDownloadNl = "Bestand gedownload";
    public const string SinglePassportNl = "Paspoort van één leerling (PDF) gedownload";
    public const string ParentCodeResetNl = "Nieuwe oudercode gemaakt";

    private static readonly Dictionary<(string Resource, string Action), string> Exact = new()
    {
        [("school.export.klasoverzicht-csv", "download")] = "Klasoverzicht (CSV) gedownload",
        [("school.export.groepsbeeld-pdf", "download")] = "Groepsbeeld (PDF) gedownload",
        [("school.export.alle-paspoorten-pdf", "download")] = "Alle paspoorten (PDF) gedownload",
        [("school.export.per-code-csv", "download")] = "Overzicht per code (CSV) gedownload",
        [("school.export.klassentotalen-csv", "download")] = "Totalen per klas (CSV) gedownload",
        [("school.export.codelijst-pdf", "download")] = "Codelijst (PDF) gedownload",
        [("school.export.codelijst-csv", "download")] = "Codelijst (CSV) gedownload",
        [("school.export.ouderstrookjes-pdf", "download")] = "Ouderstrookjes (PDF) gedownload",
        [("school.export.ouderstrookje-pdf", "download")] = "Ouderstrookje van één leerling (PDF) gedownload",
        [("school.codelist", "pdf")] = "Codelijst (PDF) gedownload",
        [("school.codelist", "csv")] = "Codelijst (CSV) gedownload",
        [("school.parent-code.reset", "reset")] = ParentCodeResetNl,
        [("school.pupil-code", "pdf")] = SinglePassportNl,
        [("school.docs.handleiding-leraar-pdf", "download")] = "Handleiding leraar (PDF) gedownload",
        [("school.docs.handleiding-beheerder-pdf", "download")] = "Handleiding schoolbeheerder (PDF) gedownload",
    };

    public static string Describe(string resource, string action)
    {
        var key = (resource.Trim(), action.Trim().ToLowerInvariant());
        if (Exact.TryGetValue(key, out var text))
        {
            return text;
        }

        if (resource.StartsWith("school.export.", StringComparison.Ordinal)
            && string.Equals(action, "download", StringComparison.OrdinalIgnoreCase))
        {
            return DefaultDownloadNl;
        }

        return DefaultDownloadNl;
    }

    public static string ActorRoleNl(string? actorRole) => actorRole switch
    {
        JobsyRoles.Teacher => "leraar",
        JobsyRoles.SchoolAdmin => "schoolbeheerder",
        _ => "collega",
    };

    public static string WhoColumn(string displayName, string? actorRole)
        => $"{displayName} ({ActorRoleNl(actorRole)})";
}
