namespace Jobsy.Core.Scholen;

/// <summary>Themed job paintings for groep 7/8 cards (no stock portraits). Shared by web tiles and passport photos.</summary>
public static class PupilG78JobPaintCatalog
{
    /// <summary>Path under wwwroot, e.g. <c>/leerling/werelden/img/jobs/zorg-dieren.jpg</c>.</summary>
    public static string PaintImagePath(string jobKey)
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
            _ => PaintStemFromBeroepssoort(jobKey)
        };

        var file = hero ? $"{stem}-hero.jpg" : $"{stem}.jpg";
        return $"/leerling/werelden/img/jobs/{file}";
    }

    /// <summary>Filename only (<c>zorg-dieren-hero.jpg</c>) for embedded passport assets.</summary>
    public static string? PaintFileName(string? jobKey)
    {
        if (string.IsNullOrWhiteSpace(jobKey))
        {
            return null;
        }

        // Passport embeds only for real groep 7/8 dream jobs; unknown keys keep the web card fallback.
        if (PupilG78JobProfileCatalog.TryGet(jobKey) is null)
        {
            return null;
        }

        var path = PaintImagePath(jobKey);
        return path[(path.LastIndexOf('/') + 1)..];
    }

    private static (string Stem, bool Hero) PaintStemFromBeroepssoort(string jobKey)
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
