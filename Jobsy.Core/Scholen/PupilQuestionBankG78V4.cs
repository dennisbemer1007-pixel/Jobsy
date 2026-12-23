using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>
/// G78 bank g78-4: 80 items, four independent constructs, one per world. Generated from docs/g78-4/blauwdruk-g78-4.md
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py. Id order is the round-robin display order.
/// </summary>
public sealed class PupilQuestionBankG78V4 : PupilQuestionBankBase
{
    public const int ScoringVersion = 4;
    public const int MinId = 9401;
    public const int MaxId = 9480;
    public const int Count = 80;

    public PupilQuestionBankG78V4()
        : base(BuildQuestions(), ScoringVersion)
    {
    }

    private static IReadOnlyList<PupilQuestion> BuildQuestions()
        =>
        [
            Q(9401, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Openheid),
            Q(9402, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Zorgvuldigheid),
            Q(9403, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Extraversie),
            Q(9404, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Vriendelijkheid),
            Q(9405, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Stabiliteit),
            Q(9406, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Openheid, reverse: true),
            Q(9407, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Zorgvuldigheid, reverse: true),
            Q(9408, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Extraversie, reverse: true),
            Q(9409, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Vriendelijkheid, reverse: true),
            Q(9410, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Stabiliteit, reverse: true),
            Q(9411, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Openheid),
            Q(9412, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Zorgvuldigheid),
            Q(9413, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Extraversie),
            Q(9414, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Vriendelijkheid),
            Q(9415, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Stabiliteit),
            Q(9416, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Openheid, reverse: true),
            Q(9417, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Zorgvuldigheid, reverse: true),
            Q(9418, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Extraversie, reverse: true),
            Q(9419, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Vriendelijkheid, reverse: true),
            Q(9420, PupilWorld.Koraalrif, AssessmentKind.Personality, PupilG78V4Dimensions.Stabiliteit, reverse: true),
            Q(9421, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Realistic),
            Q(9422, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Investigative),
            Q(9423, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Artistic),
            Q(9424, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Social),
            Q(9425, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Enterprising),
            Q(9426, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Conventional),
            Q(9427, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Realistic),
            Q(9428, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Investigative),
            Q(9429, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Artistic),
            Q(9430, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Social),
            Q(9431, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Enterprising),
            Q(9432, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Conventional),
            Q(9433, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Realistic),
            Q(9434, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Investigative),
            Q(9435, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Artistic),
            Q(9436, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Social),
            Q(9437, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Enterprising),
            Q(9438, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Conventional),
            Q(9439, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Realistic),
            Q(9440, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Investigative),
            Q(9441, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Artistic),
            Q(9442, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Social),
            Q(9443, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Enterprising),
            Q(9444, PupilWorld.Schatgrot, AssessmentKind.Career, CareerTestCatalog.Conventional),
            Q(9445, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Samenwerken),
            Q(9446, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.PlannenEnOrganiseren),
            Q(9447, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Communiceren),
            Q(9448, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Doorzetten),
            Q(9449, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.ProblemenOplossen),
            Q(9450, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.CreatiefDenken),
            Q(9451, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Samenwerken),
            Q(9452, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.PlannenEnOrganiseren),
            Q(9453, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Communiceren),
            Q(9454, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Doorzetten),
            Q(9455, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.ProblemenOplossen),
            Q(9456, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.CreatiefDenken),
            Q(9457, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Samenwerken),
            Q(9458, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.PlannenEnOrganiseren),
            Q(9459, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Communiceren),
            Q(9460, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Doorzetten),
            Q(9461, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.ProblemenOplossen),
            Q(9462, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.CreatiefDenken),
            Q(9463, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Samenwerken, reverse: true),
            Q(9464, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.PlannenEnOrganiseren, reverse: true),
            Q(9465, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Communiceren, reverse: true),
            Q(9466, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.Doorzetten, reverse: true),
            Q(9467, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.ProblemenOplossen, reverse: true),
            Q(9468, PupilWorld.Vuurtoren, AssessmentKind.Competence, PupilG78V4Dimensions.CreatiefDenken, reverse: true),
            Q(9469, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvSamenVsAlleen, bipolar: true),
            Q(9470, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvStructuurVsVrijheid, bipolar: true),
            Q(9471, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvRustVsDynamiek, bipolar: true),
            Q(9472, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvBetekenisVsResultaat, bipolar: true),
            Q(9473, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvSamenVsAlleen, bipolar: true),
            Q(9474, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvStructuurVsVrijheid, bipolar: true),
            Q(9475, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvRustVsDynamiek, bipolar: true),
            Q(9476, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvBetekenisVsResultaat, bipolar: true),
            Q(9477, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvSamenVsAlleen, bipolar: true),
            Q(9478, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvStructuurVsVrijheid, bipolar: true),
            Q(9479, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvRustVsDynamiek, bipolar: true),
            Q(9480, PupilWorld.Lagune, AssessmentKind.Culture, PupilG78V4Dimensions.EnvBetekenisVsResultaat, bipolar: true),
        ];

    private static PupilQuestion Q(
        int id,
        PupilWorld world,
        AssessmentKind model,
        string category,
        bool reverse = false,
        bool bipolar = false)
        => new(
            id,
            world,
            model,
            category,
            reverse,
            TextKeyA: bipolar ? $"LeerlingQ.{id}.A" : $"LeerlingQ.{id}",
            ExampleKey: $"LeerlingQ.{id}.Voorbeeld",
            TextKeyB: bipolar ? $"LeerlingQ.{id}.B" : null);
}
