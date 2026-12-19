using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Scholen.Passport;
using UglyToad.PdfPig;

namespace Jobsy.Tests.Scholen;

public sealed class ParentPassportConversationPdfTests
{
    [Fact]
    public void Conversation_pdf_is_valid_and_has_no_percent_sign()
    {
        var child = ParentQuestionnaireCatalog.ItemIds.ToDictionary(id => id, _ => 3);
        child[9063] = 4;
        var parent = ParentQuestionnaireCatalog.ItemIds.ToDictionary(id => id, _ => 3);
        parent[9063] = 2;
        var core = ParentQuestionnaireComparisonBuilder.Build(child, parent, "Sanne");
        var comparison = new ParentQuestionnaireComparisonPortalDto(
            Enabled: true,
            TotalQuestions: core.TotalItems,
            AgreementCount: core.AgreementCount,
            DifferenceCount: core.DifferenceCount,
            SummaryHeadline: $"Je kent Sanne goed - en er zijn {core.DifferenceCount} mooie gesprekspunten",
            SummaryLead: $"Van de {core.TotalItems} vragen dachten jullie bij {core.AgreementCount} hetzelfde.",
            Agreements: core.Agreements.Select(a =>
            {
                var def = ParentQuestionnaireCatalog.Find(a.ItemId)!;
                return new ParentQuestionnaireAgreementCardDto(
                    def.DisplayNumber,
                    $"Vraag {def.DisplayNumber}",
                    a.Headline,
                    a.Summary);
            }).ToList(),
            Differences: core.Differences.Select(d => new ParentQuestionnaireDifferenceCardDto(
                d.DisplayOrder,
                d.Headline,
                d.SubjectChoiceLabel,
                d.SubjectQuote,
                d.ObserverChoiceLabel,
                d.ObserverQuote,
                d.WarmNote)).ToList(),
            ConversationStarters: core.ConversationStarters
                .Select(s => new ParentQuestionnaireTalkCardDto(s.Category, s.Question))
                .ToList());

        var code = new PupilCode
        {
            SchoolClass = new SchoolClass
            {
                Name = "Groep 8",
                School = new School { Name = "Basisschool De Kustlijn" },
            },
        };

        var bytes = new ParentPassportConversationPdfService().Render(comparison, code, "Sanne", "nl");
        using var doc = PdfDocument.Open(bytes);
        Assert.True(doc.NumberOfPages >= 1);
        var text = string.Join(' ', doc.GetPages().SelectMany(p => p.GetWords()).Select(w => w.Text));
        Assert.DoesNotContain('%', text);
        Assert.Contains("Gesprekskaart", text, StringComparison.Ordinal);
        Assert.Contains("Sanne", text, StringComparison.Ordinal);
    }
}
