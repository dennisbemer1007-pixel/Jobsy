using Jobsy.Core.Contracts.Scholen;
using Jobsy.Infrastructure.Scholen.Passport;
using UglyToad.PdfPig;
using Xunit;

namespace Jobsy.Tests.Scholen;

public sealed class ParentConversationCardPdfTests
{
    [Fact]
    public void Render_produces_non_empty_pdf_without_percent()
    {
        var comparison = new ParentQuestionnaireComparisonDto(
            true,
            20,
            14,
            6,
            "Je kent je kind goed — en er zijn 6 mooie gesprekspunten",
            "Bij 14 van de 20 vragen dachten jullie hetzelfde.",
            [],
            [
                new ParentQuestionnaireComparisonItemDto(
                    "9063",
                    4,
                    "Vraag 4",
                    "Als er veel tegelijk moet",
                    new ParentQuestionnaireComparisonPickDto("Wat Sanne koos", "Veel meer B", "\"B\""),
                    new ParentQuestionnaireComparisonPickDto("Wat jij koos", "Een beetje meer A", "\"A\""),
                    "Note")
            ],
            [],
            "Keep note");
        var bytes = new ParentConversationCardPdfService().Render(comparison, "Sanne", "nl");
        Assert.NotEmpty(bytes);
        Assert.True(bytes.Length > 500);
        using var doc = PdfDocument.Open(bytes);
        var text = string.Join("\n", doc.GetPages().Select(p => p.Text));
        Assert.Contains("14 van de 20", text, StringComparison.Ordinal);
        Assert.DoesNotContain("%", text, StringComparison.Ordinal);
    }
}
