using Jobsy.Core.Scholen;

namespace Jobsy.Infrastructure.Scholen;

public interface ISchoolHandleidingPdfStore
{
    byte[] LeraarBytes { get; }
    byte[] BeheerderBytes { get; }
}

public sealed class SchoolHandleidingPdfStore : ISchoolHandleidingPdfStore
{
    public byte[] LeraarBytes { get; }
    public byte[] BeheerderBytes { get; }

    public SchoolHandleidingPdfStore()
    {
        LeraarBytes = ReadRequired(SchoolHandleidingFiles.LeraarDiskFileName);
        BeheerderBytes = ReadRequired(SchoolHandleidingFiles.BeheerderDiskFileName);
    }

    private static byte[] ReadRequired(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Resources", "Scholen", fileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"School handleiding PDF ontbreekt: {path}");
        }

        return File.ReadAllBytes(path);
    }
}
