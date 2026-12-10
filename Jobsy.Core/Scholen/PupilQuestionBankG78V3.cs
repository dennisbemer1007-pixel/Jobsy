using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen;

/// <summary>G78 contrast question bank (scoring version g78-3). 80 items per docs/g78-3/items-g78-3.json.</summary>
public sealed class PupilQuestionBankG78V3 : PupilQuestionBankBase
{
    public const int ScoringVersion = 3;
    public const string ScoringVersionKey = "g78-3";
    public const int Count = 80;

    public PupilQuestionBankG78V3()
        : base(BuildQuestions(), ScoringVersion)
    {
    }

    private static IReadOnlyList<PupilQuestion> BuildQuestions()
        =>
        [
            Q(9010, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, role: PupilItemRole.Scored),
            Q(9203, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9007, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, role: PupilItemRole.Scored),
            Q(9064, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, role: PupilItemRole.Scored),
            Q(9216, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9081, PupilWorld.Koraalrif, AssessmentKind.Competence, "", role: PupilItemRole.ConsistencyPair1),
            Q(9061, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, role: PupilItemRole.Scored),
            Q(9063, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, role: PupilItemRole.Scored),
            Q(9206, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9006, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, role: PupilItemRole.Scored),
            Q(9004, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, role: PupilItemRole.Scored),
            Q(9208, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9062, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, role: PupilItemRole.Scored),
            Q(9202, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9005, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, role: PupilItemRole.Scored),
            Q(9013, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, role: PupilItemRole.Scored),
            Q(9211, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9214, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, role: PupilItemRole.Scored),
            Q(9205, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9003, PupilWorld.Koraalrif, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, role: PupilItemRole.Scored),
            Q(9066, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Enterprising, categoryB: Rules.CareerTestCatalog.Investigative, role: PupilItemRole.Scored),
            Q(9225, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Conventional, categoryB: Rules.CareerTestCatalog.Realistic, role: PupilItemRole.Scored),
            Q(9233, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Social, categoryB: Rules.CareerTestCatalog.Artistic, role: PupilItemRole.Scored),
            Q(9219, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Investigative, categoryB: Rules.CareerTestCatalog.Realistic, role: PupilItemRole.Scored),
            Q(9236, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Social, categoryB: Rules.CareerTestCatalog.Enterprising, role: PupilItemRole.Scored),
            Q(9231, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Conventional, categoryB: Rules.CareerTestCatalog.Investigative, role: PupilItemRole.Scored),
            Q(9082, PupilWorld.Schatgrot, AssessmentKind.Competence, "", role: PupilItemRole.ConsistencyPair2),
            Q(9221, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Artistic, categoryB: Rules.CareerTestCatalog.Realistic, role: PupilItemRole.Scored),
            Q(9228, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Investigative, categoryB: Rules.CareerTestCatalog.Social, role: PupilItemRole.Scored),
            Q(9234, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Artistic, categoryB: Rules.CareerTestCatalog.Enterprising, role: PupilItemRole.Scored),
            Q(9019, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Social, categoryB: Rules.CareerTestCatalog.Realistic, role: PupilItemRole.Scored),
            Q(9240, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Enterprising, categoryB: Rules.CareerTestCatalog.Conventional, role: PupilItemRole.Scored),
            Q(9218, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Realistic, categoryB: Rules.CareerTestCatalog.Investigative, role: PupilItemRole.Scored),
            Q(9232, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Artistic, categoryB: Rules.CareerTestCatalog.Social, role: PupilItemRole.Scored),
            Q(9224, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Realistic, categoryB: Rules.CareerTestCatalog.Conventional, role: PupilItemRole.Scored),
            Q(9227, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Artistic, categoryB: Rules.CareerTestCatalog.Investigative, role: PupilItemRole.Scored),
            Q(9237, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Enterprising, categoryB: Rules.CareerTestCatalog.Social, role: PupilItemRole.Scored),
            Q(9230, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Investigative, categoryB: Rules.CareerTestCatalog.Conventional, role: PupilItemRole.Scored),
            Q(9220, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Realistic, categoryB: Rules.CareerTestCatalog.Artistic, role: PupilItemRole.Scored),
            Q(9065, PupilWorld.Schatgrot, AssessmentKind.Career, Rules.CareerTestCatalog.Investigative, categoryB: Rules.CareerTestCatalog.Enterprising, role: PupilItemRole.Scored),
            Q(9247, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Autonomy, categoryB: Rules.SchwartzValuesCatalog.Impact, role: PupilItemRole.Scored),
            Q(9243, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Connection, categoryB: Rules.SchwartzValuesCatalog.Stability, role: PupilItemRole.Scored),
            Q(9229, PupilWorld.Vuurtoren, AssessmentKind.Career, Rules.CareerTestCatalog.Social, categoryB: Rules.CareerTestCatalog.Investigative, role: PupilItemRole.Scored),
            Q(9244, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Achievement, categoryB: Rules.SchwartzValuesCatalog.Impact, role: PupilItemRole.Scored),
            Q(9031, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Autonomy, categoryB: Rules.SchwartzValuesCatalog.Stability, role: PupilItemRole.Scored),
            Q(9043, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Achievement, categoryB: Rules.SchwartzValuesCatalog.Connection, role: PupilItemRole.Scored),
            Q(9223, PupilWorld.Vuurtoren, AssessmentKind.Career, Rules.CareerTestCatalog.Enterprising, categoryB: Rules.CareerTestCatalog.Realistic, role: PupilItemRole.Scored),
            Q(9083, PupilWorld.Vuurtoren, AssessmentKind.Competence, "", role: PupilItemRole.Attention),
            Q(9251, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Stability, categoryB: Rules.SchwartzValuesCatalog.Achievement, role: PupilItemRole.Scored),
            Q(9249, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Connection, categoryB: Rules.SchwartzValuesCatalog.Impact, role: PupilItemRole.Scored),
            Q(9252, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Achievement, categoryB: Rules.SchwartzValuesCatalog.Autonomy, role: PupilItemRole.Scored),
            Q(9242, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Stability, categoryB: Rules.SchwartzValuesCatalog.Connection, role: PupilItemRole.Scored),
            Q(9246, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Impact, categoryB: Rules.SchwartzValuesCatalog.Autonomy, role: PupilItemRole.Scored),
            Q(9032, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Connection, categoryB: Rules.SchwartzValuesCatalog.Achievement, role: PupilItemRole.Scored),
            Q(9241, PupilWorld.Vuurtoren, AssessmentKind.Career, Rules.CareerTestCatalog.Conventional, categoryB: Rules.CareerTestCatalog.Enterprising, role: PupilItemRole.Scored),
            Q(9034, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Stability, categoryB: Rules.SchwartzValuesCatalog.Autonomy, role: PupilItemRole.Scored),
            Q(9084, PupilWorld.Vuurtoren, AssessmentKind.Competence, "", role: PupilItemRole.ConsistencyPair1),
            Q(9245, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Impact, categoryB: Rules.SchwartzValuesCatalog.Achievement, role: PupilItemRole.Scored),
            Q(9248, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Autonomy, categoryB: Rules.SchwartzValuesCatalog.Connection, role: PupilItemRole.Scored),
            Q(9250, PupilWorld.Vuurtoren, AssessmentKind.Values, Rules.SchwartzValuesCatalog.Impact, categoryB: Rules.SchwartzValuesCatalog.Stability, role: PupilItemRole.Scored),
            Q(9068, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Realistic, categoryB: Rules.CareerTestCatalog.Social, role: PupilItemRole.Scored),
            Q(9067, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Artistic, categoryB: Rules.CareerTestCatalog.Conventional, role: PupilItemRole.Scored),
            Q(9207, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9222, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Realistic, categoryB: Rules.CareerTestCatalog.Enterprising, role: PupilItemRole.Scored),
            Q(9239, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Conventional, categoryB: Rules.CareerTestCatalog.Social, role: PupilItemRole.Scored),
            Q(9210, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9226, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Investigative, categoryB: Rules.CareerTestCatalog.Artistic, role: PupilItemRole.Scored),
            Q(9201, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9009, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, role: PupilItemRole.Scored),
            Q(9235, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Enterprising, categoryB: Rules.CareerTestCatalog.Artistic, role: PupilItemRole.Scored),
            Q(9217, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9213, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9238, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Social, categoryB: Rules.CareerTestCatalog.Conventional, role: PupilItemRole.Scored),
            Q(9085, PupilWorld.Lagune, AssessmentKind.Competence, "", role: PupilItemRole.ConsistencyPair2),
            Q(9209, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Stressbestendigheid, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9011, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Samenwerken, role: PupilItemRole.Scored),
            Q(9212, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Innovatie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9215, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Extraversie, highPole: PupilPole.B, role: PupilItemRole.Scored),
            Q(9204, PupilWorld.Lagune, AssessmentKind.Competence, Rules.CompetencyTestCatalog.Resultaatgerichtheid, role: PupilItemRole.Scored),
            Q(9027, PupilWorld.Lagune, AssessmentKind.Career, Rules.CareerTestCatalog.Conventional, categoryB: Rules.CareerTestCatalog.Artistic, role: PupilItemRole.Scored),
        ];

    private static PupilQuestion Q(
        int id,
        PupilWorld world,
        AssessmentKind model,
        string categoryA,
        string? categoryB = null,
        PupilPole highPole = PupilPole.A,
        PupilItemRole role = PupilItemRole.Scored)
        => new(
            id,
            world,
            model,
            categoryA,
            Reverse: false,
            TextKeyA: $"LeerlingQ.{id}.A",
            TextKeyB: $"LeerlingQ.{id}.B",
            ExampleKey: $"LeerlingQ.{id}.Voorbeeld",
            CategoryB: categoryB,
            HighPole: highPole,
            Role: role);
}
