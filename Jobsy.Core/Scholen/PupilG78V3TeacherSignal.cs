namespace Jobsy.Core.Scholen;

/// <summary>Teacher-facing parse/copy for g78-3 soft consistency signals (no raw answers).</summary>
public static class PupilG78V3TeacherSignal
{
    public sealed record View(
        bool Clear,
        bool TooFast,
        bool Straightline,
        bool AttentionWrong,
        bool InconsistentPairs,
        bool ReviewDone);

    public static View? TryParseView(string? consistencyFlagsJson)
    {
        if (!PupilG78V3ConsistencyDetector.TryParse(consistencyFlagsJson, out var flags) || !flags.Clear)
        {
            return null;
        }

        return new View(
            flags.Clear,
            flags.TooFast,
            flags.Straightline,
            flags.AttentionWrong,
            flags.Pairs.Count > 0,
            flags.ReviewDone);
    }

    /// <summary>First sentence of the teacher note per PROMPT step 7.</summary>
    public static string LeadSentence(View signal)
    {
        if (signal.TooFast)
        {
            return "De antwoorden van deze leerling kwamen heel snel achter elkaar.";
        }

        if (signal.Straightline)
        {
            return "Deze leerling koos heel vaak hetzelfde antwoord.";
        }

        if (signal.InconsistentPairs)
        {
            return "Bij twee bijna gelijke vragen gaf deze leerling heel verschillende antwoorden.";
        }

        if (signal.AttentionWrong)
        {
            return "Bij de leesvraag koos deze leerling niet de middelste knop.";
        }

        return "De antwoorden van deze leerling kwamen heel snel achter elkaar.";
    }

    public const string TailSentence = "Dat kan toeval zijn. Het paspoort past dan misschien minder goed.";

    public const string TeacherMutedLine =
        "De leerling heeft hier niets van gezien. Alleen een vriendelijke vraag van Lobsy. Je ziet geen losse antwoorden.";
}
