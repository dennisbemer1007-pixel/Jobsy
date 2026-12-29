namespace Jobsy.Core.Scholen;

/// <summary>
/// Local photorealistic job photos for groep 7/8 cards (young workers, Pexels).
/// Shared by web tiles and passport embeds. See docs/scholen/g78-job-photo-licenses.md.
/// </summary>
public static class PupilG78JobPhotoCatalog
{
    /// <summary>Path under wwwroot, e.g. <c>/leerling/werelden/img/jobs/helpen.webp</c>.</summary>
    public static string PhotoImagePath(string jobKey)
    {
        var key = jobKey.ToLowerInvariant();
        var (stem, hero) = key switch
        {
            "dierenverzorger" => ("zorg-dieren", false),
            "dierenarts" => ("zorg-dieren", true),
            "bioloog" or "wetenschapper" => ("onderzoek", false),
            "boswachter" => ("onderzoek", true),
            "grafisch-ontwerper" or "muzikant" => ("creatief", false),
            "fotograaf" or "contentmaker" or "acteur" => ("creatief", true),
            "hovenier" => ("buiten-groen", false),
            "brandweer" or "verpleegkundige" => ("helpen", false),
            "politie" => ("helpen", true),
            "fysiotherapeut" => ("zorg-dieren", true),
            "personal-trainer" => ("sport", false),
            "profsporter" => ("sport", true),
            "kok" or "bakker" => ("creatief", true),
            "programmeur" or "ict-medewerker" or "game-developer" => ("onderzoek", true),
            _ => PhotoStemFromBeroepssoort(jobKey)
        };

        var file = hero ? $"{stem}-hero.webp" : $"{stem}.webp";
        return $"/leerling/werelden/img/jobs/{file}";
    }

    /// <summary>Backward-compatible alias for tests and droombaan paint CSS class names.</summary>
    public static string PaintImagePath(string jobKey) => PhotoImagePath(jobKey);

    /// <summary>Filename only (<c>helpen.webp</c>) for embedded passport assets.</summary>
    public static string? PhotoFileName(string? jobKey)
    {
        if (string.IsNullOrWhiteSpace(jobKey))
        {
            return null;
        }

        if (PupilG78JobProfileCatalog.TryGet(jobKey) is null)
        {
            return null;
        }

        var path = PhotoImagePath(jobKey);
        return path[(path.LastIndexOf('/') + 1)..];
    }

    public static string? PaintFileName(string? jobKey) => PhotoFileName(jobKey);

    private static (string Stem, bool Hero) PhotoStemFromBeroepssoort(string jobKey)
    {
        var beroep = PupilG78CareerScoring.PrimaryBeroepssoortKey(jobKey);
        return beroep switch
        {
            "dieren-leven" or "zorg-mensen" => ("zorg-dieren", false),
            "exact-wetenschap" => ("onderzoek", false),
            "creatief-design" => ("creatief", false),
            "media-digital" => ("creatief", true),
            "natuur-buiten" => ("buiten-groen", false),
            "veiligheid-hulp" => ("helpen", false),
            "sport-bewegen" => ("sport", false),
            _ => ("onderzoek", false)
        };
    }
}
