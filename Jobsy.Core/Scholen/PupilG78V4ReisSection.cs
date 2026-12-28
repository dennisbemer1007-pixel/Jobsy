namespace Jobsy.Core.Scholen;

/// <summary>
/// Pupil-facing section titles on g78-4 journey screens. One label per world (main block), never per-item construct codes.
/// </summary>
public static class PupilG78V4ReisSection
{
    public static string KickerKey(string worldKey)
        => $"Leerling.G78V4.ReisSection.{worldKey.ToLowerInvariant()}";
}
