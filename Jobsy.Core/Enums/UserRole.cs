namespace Jobsy.Core.Enums;

/// <summary>
/// Platform roles. Claim values use the enum name (e.g. "BranchManager").
/// </summary>
public enum UserRole
{
    Candidate = 0,
    BranchManager = 1,
    RegionalManager = 2,
    EnterpriseManager = 3,
    Intermediary = 4,
    Admin = 5,
    SalesManager = 6,
    /// <summary>Candidate-acquisition partner with tiered commission and flyers.</summary>
    Ambassadeur = 7,
    /// <summary>School administrator (Lobsy voor scholen). Mandatory 2FA.</summary>
    SchoolAdmin = 8,
    /// <summary>Teacher (Lobsy voor scholen). Mandatory 2FA; sees only assigned classes.</summary>
    Teacher = 9,

    /// <summary>Municipality dashboard (Lobsy voor gemeenten). Sees only anonymous totals for linked area.</summary>
    Municipality = 10,

    /// <summary>Province dashboard (Lobsy voor provincies). Read-only totals of its linked gemeenten.</summary>
    Province = 11
}
