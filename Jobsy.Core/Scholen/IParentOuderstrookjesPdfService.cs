namespace Jobsy.Core.Scholen;

public sealed record ParentOuderstrookjeRow(
    string PupilDisplayCode,
    string ParentDisplayCode,
    string AccessEndsLabel);

public interface IParentOuderstrookjesPdfService
{
    byte[] Render(IReadOnlyList<ParentOuderstrookjeRow> strips);
}
