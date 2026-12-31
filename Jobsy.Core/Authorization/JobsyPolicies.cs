namespace Jobsy.Core.Authorization;

public static class JobsyPolicies
{
    public const string RequireAdmin = "RequireAdmin";
    public const string RequireEmployer = "RequireEmployer";
    public const string RequireAdminOrEmployer = "RequireAdminOrEmployer";
    public const string RequireCandidate = "RequireCandidate";
    public const string RequireSalesManager = "RequireSalesManager";
    public const string RequireAdminOrSalesManager = "RequireAdminOrSalesManager";
    public const string RequireAmbassadeur = "RequireAmbassadeur";
    public const string RequireAdminOrAmbassadeur = "RequireAdminOrAmbassadeur";
    public const string RequireSchoolAdmin = "RequireSchoolAdmin";
    public const string RequireTeacher = "RequireTeacher";
    public const string RequireSchoolStaff = "RequireSchoolStaff";
    public const string RequireMunicipality = "RequireMunicipality";
    public const string RequireProvince = "RequireProvince";
    public const string RequireApiKey = "RequireApiKey";

    /// <summary>Pupil code session (scheme <c>Pupil</c> only — never staff/candidate cookies).</summary>
    public const string PupilSession = "PupilSession";

    /// <summary>Parent read-only passport session (scheme <c>ParentPassport</c> only).</summary>
    public const string ParentPassportSession = "ParentPassportSession";

    /// <summary>Employer Loopbaan-APK employee code session (scheme <c>WerkgeverApkEmployee</c> only).</summary>
    public const string WerkgeverApkEmployeeSession = "WerkgeverApkEmployeeSession";

    /// <summary>Admin, employer, sales manager and ambassadeur dashboards (manual cache refresh).</summary>
    public const string RequireDashboardAccess = "RequireDashboardAccess";
}
