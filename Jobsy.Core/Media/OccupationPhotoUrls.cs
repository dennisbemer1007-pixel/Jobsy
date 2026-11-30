using Jobsy.Core.Rules;

namespace Jobsy.Core.Media;

/// <summary>Public URLs for ESCO occupation photos (<c>/images/beroepen/{esco-id}.webp</c>).</summary>
public static class OccupationPhotoUrls
{
    public const string LocalPrefix = "/images/beroepen/";
    public const string Extension = ".webp";

    /// <summary>Extract ESCO UUID from id, URI or path.</summary>
    public static string? ParseEscoId(string? escoIdOrUri)
    {
        if (string.IsNullOrWhiteSpace(escoIdOrUri))
        {
            return null;
        }

        var t = escoIdOrUri.Trim();
        if (Guid.TryParse(t, out var guid))
        {
            return guid.ToString("D");
        }

        var last = t.LastIndexOf('/');
        if (last >= 0 && last + 1 < t.Length)
        {
            t = t[(last + 1)..];
        }

        if (t.EndsWith(Extension, StringComparison.OrdinalIgnoreCase))
        {
            t = t[..^Extension.Length];
        }

        return Guid.TryParse(t, out guid) ? guid.ToString("D") : null;
    }

    public static string? UrlFor(string escoId)
    {
        var id = ParseEscoId(escoId);
        return id is null ? null : $"{LocalPrefix}{id}{Extension}";
    }

    public static bool IsOccupationPhoto(string? url)
        => !string.IsNullOrWhiteSpace(url)
           && url.StartsWith(LocalPrefix, StringComparison.OrdinalIgnoreCase)
           && url.EndsWith(Extension, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Resolves a beroepsfoto: direct file → cluster fallback in beroepsgroep → ISCO peer → null.
    /// </summary>
    public static string? ResolveUrl(string? escoIdOrUri, string? vacancyTitle = null)
    {
        var id = ParseEscoId(escoIdOrUri)
                 ?? ParseEscoId(VacancyOccupationEsco.Resolve(vacancyTitle, categoryFields: null));
        if (id is null)
        {
            return null;
        }

        var catalog = OccupationPhotoCatalog.Shared;
        if (catalog.HasPhoto(id))
        {
            return UrlFor(id);
        }

        if (catalog.TryGetGroupFallback(id, out var groupRep))
        {
            return UrlFor(groupRep);
        }

        if (catalog.TryGetIscoPeer(id, out var iscoPeer))
        {
            return UrlFor(iscoPeer);
        }

        return null;
    }
}