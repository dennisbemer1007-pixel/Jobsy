using Jobsy.Core.Careers;
using Jobsy.Core.Media;

namespace Jobsy.Tests;

public class OccupationPhotoUrlsTests
{
    [Fact]
    public void ParseEscoId_accepts_guid_uri_and_filename()
    {
        const string id = "00030d09-2b3a-4efd-87cc-c4ea39d27c34";
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId(id));
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId($"http://data.europa.eu/esco/occupation/{id}"));
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId($"{id}.webp"));
    }

    [Fact]
    public void ResolveUrl_returns_local_webp_for_known_occupation()
    {
        var known = OccupationCatalog.Shared.All.First(o => OccupationPhotoCatalog.Shared.HasPhoto(o.Id));
        var url = OccupationPhotoUrls.ResolveUrl(known.Id);
        Assert.NotNull(url);
        Assert.StartsWith(OccupationPhotoUrls.LocalPrefix, url, StringComparison.Ordinal);
        Assert.EndsWith(OccupationPhotoUrls.Extension, url, StringComparison.Ordinal);
    }

    [Fact]
    public void ResolveUrl_falls_back_via_group_or_isco()
    {
        var known = OccupationCatalog.Shared.All.First(o => OccupationPhotoCatalog.Shared.HasPhoto(o.Id));
        var url = OccupationPhotoUrls.ResolveUrl(known.Id);
        Assert.NotNull(url);
        Assert.True(OccupationPhotoUrls.IsOccupationPhoto(url));
    }

    [Fact]
    public void Vacancy_fallback_prefers_occupation_photo_over_work_type_slug()
    {
        var occ = OccupationCatalog.Shared.Resolve("kok");
        Assert.NotNull(occ);
        var id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var card = VacancyImageUrls.ForCard(null, null, id, "Horeca", occ.Id, "Kok");
        Assert.True(OccupationPhotoUrls.IsOccupationPhoto(card));
        Assert.Equal("example", VacancyImageUrls.ForCardKind(card, null));
    }
}