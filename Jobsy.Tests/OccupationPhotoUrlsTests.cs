using Jobsy.Core.Careers;
using Jobsy.Core.Media;

namespace Jobsy.Tests;

public class OccupationPhotoUrlsTests
{
    private const string KokEscoId = "90f75f67-495d-49fa-ab57-2f320e251d7e";
    private static readonly string KokPhoto = $"{OccupationPhotoUrls.LocalPrefix}{KokEscoId}{OccupationPhotoUrls.Extension}";

    [Fact]
    public void ParseEscoId_accepts_guid_uri_and_filename()
    {
        const string id = "00030d09-2b3a-4efd-87cc-c4ea39d27c34";
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId(id));
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId($"http://data.europa.eu/esco/occupation/{id}"));
        Assert.Equal(id, OccupationPhotoUrls.ParseEscoId($"{id}.webp"));
    }

    [Theory]
    [InlineData("kok", KokEscoId)]
    [InlineData("Kok", KokEscoId)]
    [InlineData("kapper", "099c6bb0-22d3-4c5d-8bf5-70910af381ef")]
    [InlineData("timmerman", "2a22ff9e-de3b-408d-b312-5034896cc4f4")]
    [InlineData("vrachtwagenchauffeur", "45037d43-a8f5-4f46-b332-b2935bc305f4")]
    [InlineData("schoonmaker gebouwen", "303a1e34-cb16-4054-b323-81e5eec17397")]
    public void Title_resolves_to_occupation_own_photo_not_group_peer(string title, string expectedEscoId)
    {
        var url = OccupationPhotoUrls.ResolveUrl(null, title);
        Assert.NotNull(url);
        Assert.EndsWith($"{expectedEscoId}{OccupationPhotoUrls.Extension}", url, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("00030d09-2b3a-4efd-87cc-c4ea39d27c34", url, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Kok_vacancy_card_uses_chef_photo_url()
    {
        var id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var card = VacancyImageUrls.ForCard(null, null, id, "Horeca", vacancyTitle: "Kok");
        Assert.Equal(KokPhoto, card);
        Assert.Equal("example", VacancyImageUrls.ForCardKind(card, null));
    }

    [Fact]
    public void Explicit_esco_with_own_photo_beats_title_when_both_have_photos()
    {
        var kapper = OccupationCatalog.Shared.Get("099c6bb0-22d3-4c5d-8bf5-70910af381ef")!;
        var url = OccupationPhotoUrls.ResolveUrl(kapper.Id, "Kok");
        Assert.EndsWith($"{kapper.Id}{OccupationPhotoUrls.Extension}", url, StringComparison.OrdinalIgnoreCase);
        Assert.NotEqual(KokPhoto, url);
    }

    [Fact]
    public void Verpleegkundige_search_hit_gets_own_photo_when_unique()
    {
        var hits = OccupationCatalog.Shared.Search("verpleegkundige", 1);
        Assert.NotEmpty(hits);
        var hit = hits[0];
        var url = OccupationPhotoUrls.ResolveUrl(hit.EscoId, "Verpleegkundige");
        Assert.NotNull(url);
        Assert.True(OccupationPhotoCatalog.Shared.HasPhoto(hit.EscoId));
        Assert.EndsWith($"{hit.EscoId}{OccupationPhotoUrls.Extension}", url, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Work_type_seed_photo_does_not_block_occupation_fallback()
    {
        var id = Guid.NewGuid();
        var seeded = VacancyImageUrls.Placeholder(id, "Horeca");
        var card = VacancyImageUrls.ForCard(seeded, null, id, "Horeca", vacancyTitle: "Kok");
        Assert.Equal(KokPhoto, card);
    }
}
