using System.Text.Json;
using Jobsy.Core.Careers;

namespace Jobsy.Core.Media;

/// <summary>ESCO beroepsfoto-index (embedded JSON from occupation photo batch).</summary>
public sealed class OccupationPhotoCatalog
{
    private static readonly JsonSerializerOptions IndexJson = new() { PropertyNameCaseInsensitive = true };

    private static OccupationPhotoCatalog? _shared;

    private readonly HashSet<string> _ids;
    private readonly Dictionary<string, string> _fallbackByEsco;
    private readonly Dictionary<string, string> _iscoPeer;

    private OccupationPhotoCatalog(
        HashSet<string> ids,
        Dictionary<string, string> fallbackByEsco,
        Dictionary<string, string> iscoPeer)
    {
        _ids = ids;
        _fallbackByEsco = fallbackByEsco;
        _iscoPeer = iscoPeer;
    }

    public static OccupationPhotoCatalog Shared => _shared ??= LoadEmbedded();

    public static void ResetForTests(OccupationPhotoCatalog? catalog = null) => _shared = catalog;

    public bool HasPhoto(string escoId)
        => !string.IsNullOrWhiteSpace(escoId)
           && _ids.Contains(NormalizeId(escoId));

    public bool TryGetGroupFallback(string escoId, out string representativeId)
    {
        representativeId = "";
        var id = NormalizeId(escoId);
        if (id.Length == 0)
        {
            return false;
        }

        if (_fallbackByEsco.TryGetValue(id, out var rep)
            && rep.Length > 0
            && _ids.Contains(rep)
            && !string.Equals(rep, id, StringComparison.OrdinalIgnoreCase))
        {
            representativeId = rep;
            return true;
        }

        return false;
    }

    public bool TryGetIscoPeer(string escoId, out string peerId)
    {
        peerId = "";
        var occ = OccupationCatalog.Shared.Get(escoId);
        if (occ is null || string.IsNullOrWhiteSpace(occ.Isco))
        {
            return false;
        }

        if (_iscoPeer.TryGetValue(occ.Isco, out var peer)
            && _ids.Contains(peer)
            && !string.Equals(peer, NormalizeId(escoId), StringComparison.OrdinalIgnoreCase))
        {
            peerId = peer;
            return true;
        }

        return false;
    }

    private static OccupationPhotoCatalog LoadEmbedded()
    {
        using var stream = typeof(OccupationPhotoCatalog).Assembly
            .GetManifestResourceStream("Jobsy.Core.Data.Occupations.occupation-photos.index.json")
            ?? throw new InvalidOperationException("occupation-photos.index.json is missing.");
        using var reader = new StreamReader(stream);
        var doc = JsonSerializer.Deserialize<IndexDto>(reader.ReadToEnd(), IndexJson)
                  ?? throw new InvalidOperationException("occupation-photos.index.json is empty.");

        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var fallback = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (doc.FallbackByEsco is not null)
        {
            foreach (var pair in doc.FallbackByEsco)
            {
                var id = NormalizeId(pair.Key);
                var rep = NormalizeId(pair.Value);
                if (id.Length > 0 && rep.Length > 0)
                {
                    fallback[id] = rep;
                    ids.Add(id);
                    ids.Add(rep);
                }
            }
        }

        var iscoPeer = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var photoId in ids)
        {
            var occ = OccupationCatalog.Shared.Get(photoId);
            if (occ is null || string.IsNullOrWhiteSpace(occ.Isco))
            {
                continue;
            }

            iscoPeer.TryAdd(occ.Isco, photoId);
        }

        return new OccupationPhotoCatalog(ids, fallback, iscoPeer);
    }

    private static string NormalizeId(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return "";
        }

        var t = raw.Trim();
        if (Guid.TryParse(t, out var guid))
        {
            return guid.ToString("D");
        }

        var last = t.LastIndexOf('/');
        if (last >= 0 && last + 1 < t.Length)
        {
            t = t[(last + 1)..];
        }

        return Guid.TryParse(t, out guid) ? guid.ToString("D") : "";
    }

    private sealed class IndexDto
    {
        public Dictionary<string, string>? GroupRep { get; set; }
        public Dictionary<string, string>? FallbackByEsco { get; set; }
    }
}
