using System.Text.Json;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Xunit;

namespace Jobsy.Tests.Scholen;

public sealed class ParentQuestionnaireSsrSnapshotTests
{
    [Fact]
    public void Comparison_builder_copy_uses_van_counts_without_percent()
    {
        var subject = ParentQuestionnaireCatalog.ItemIdsInOrder.ToDictionary(id => id, _ => 4);
        var observer = ParentQuestionnaireCatalog.ItemIdsInOrder.ToDictionary(id => id, id => id == "9063" ? 2 : 4);
        var dto = ParentQuestionnaireComparisonBuilder.Build(
            subject,
            observer,
            key => ParentQuestionnaireUi.Get(key, "nl"),
            "Sanne");
        var json = JsonSerializer.Serialize(dto);
        Assert.DoesNotContain('%', json);
        Assert.Contains("van de 20", dto.SummaryLead, StringComparison.Ordinal);
    }

    [Fact]
    public void Invite_strings_have_no_percent()
    {
        foreach (var key in new[] { "Ouder.PQ.Invite.Title", "Ouder.PQ.Invite.Lead", "Ouder.PQ.Invite.Pill1" })
        {
            var v = ParentQuestionnaireUi.Get(key, "nl");
            Assert.DoesNotContain('%', v);
        }
    }
}
