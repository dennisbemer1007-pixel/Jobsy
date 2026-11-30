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
        var catalog = OccupationPhotoCatalog.Shared;
        var explicitId = ParseEscoId(escoIdOrUri);
        var titleId = ParseEscoId(VacancyOccupationEsco.Resolve(vacancyTitle, categoryFields: null));

        foreach (var candidate in OrderedDistinct(explicitId, titleId))
        {
            if (catalog.HasPhoto(candidate))
            {
                return UrlFor(candidate);
            }
        }

        var fallbackKey = explicitId ?? titleId;
        if (fallbackKey is null)
        {
            return null;
        }

        if (catalog.TryGetGroupFallback(fallbackKey, out var groupRep))
        {
            return UrlFor(groupRep);
        }

        if (catalog.TryGetIscoPeer(fallbackKey, out var iscoPeer))
        {
            return UrlFor(iscoPeer);
        }

        return null;
    }

    private static IEnumerable<string> OrderedDistinct(string? first, string? second)
    {
        if (!string.IsNullOrWhiteSpace(first))
        {
            yield return first;
        }

        if (!string.IsNullOrWhiteSpace(second)
            && !string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
        {
            yield return second;
        }
    }
}
