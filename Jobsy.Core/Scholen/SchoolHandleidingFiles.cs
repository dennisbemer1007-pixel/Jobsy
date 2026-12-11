namespace Jobsy.Core.Scholen;

/// <summary>Approved school staff handleiding PDFs (API Resources/Scholen).</summary>
public static class SchoolHandleidingFiles
{
    public const string LeraarDiskFileName = "handleiding-leraar.pdf";
    public const string BeheerderDiskFileName = "handleiding-beheerder.pdf";

    public const string LeraarDownloadFileName = "lobsy-handleiding-leraar.pdf";
    public const string BeheerderDownloadFileName = "lobsy-handleiding-schoolbeheerder.pdf";

    public const string LeraarLogResource = "school.docs.handleiding-leraar-pdf";
    public const string BeheerderLogResource = "school.docs.handleiding-beheerder-pdf";

    /// <summary>SHA-256 of docs/handleiding-scholen/handleiding-leraar.pdf @ 6b21e6002.</summary>
    public const string LeraarSha256Hex = "f6361fec415d2f6b42104e3186b59adbbb57c3c820189830d49892b4b0a3a743";

    /// <summary>SHA-256 of docs/handleiding-scholen/handleiding-beheerder.pdf @ 6b21e6002.</summary>
    public const string BeheerderSha256Hex = "4d1954b75b5ee4d0a671f618f7937ffe04d862ac5de3f507a8927966f2c9ac23";
}
