using Jobsy.Core.Authorization;

namespace Jobsy.Web.Auth;

public static class AuthRoleNormalization
{
    public static string Normalize(string role) => role.Trim().ToLowerInvariant() switch
    {
        "branchmanager" or "manager" or "ondernemer" or "filiaalmanager" => "BranchManager",
        "regionalmanager" or "regiomanager" => "RegionalManager",
        "enterprisemanager" or "bedrijfsmanager" => "EnterpriseManager",
        "intermediary" or "intermediair" => "Intermediary",
        "admin" or "administrator" => "Admin",
        "salesmanager" or "sales" => "SalesManager",
        "ambassadeur" or "ambassador" => "Ambassadeur",
        "schooladmin" or "schoolbeheerder" => "SchoolAdmin",
        "teacher" or "leraar" => "Teacher",
        "municipality" or "gemeente" => JobsyRoles.Municipality,
        "province" or "provincie" => JobsyRoles.Province,
        "candidate" or "kandidaat" => JobsyRoles.Candidate,
        _ when string.Equals(role.Trim(), JobsyRoles.Municipality, StringComparison.OrdinalIgnoreCase) => JobsyRoles.Municipality,
        _ when string.Equals(role.Trim(), JobsyRoles.Province, StringComparison.OrdinalIgnoreCase) => JobsyRoles.Province,
        _ => JobsyRoles.Candidate
    };
}
