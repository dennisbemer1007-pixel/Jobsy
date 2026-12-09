using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Enums;
using Jobsy.Core.Options;

namespace Jobsy.Core.Security;

/// <summary>
/// MFA gate for school staff before pupil outcomes (leraar, schoolbeheerder).
/// Acceptatie may set <see cref="AuthOptions.SkipMfaForSeedAccounts"/> for @jobsy.local only.
/// </summary>
public static class SchoolStaffMfaGate
{
    public static bool IsSchoolStaffRole(UserRole role)
        => role is UserRole.Teacher or UserRole.SchoolAdmin;

    public static bool IsMfaSatisfiedInSession(ClaimsPrincipal user)
    {
        if (string.Equals(
                user.FindFirst(JobsyClaimTypes.MfaVerified)?.Value,
                "1",
                StringComparison.Ordinal))
        {
            return true;
        }

        var authMethod = user.FindFirst("auth_method")?.Value ?? string.Empty;
        return authMethod.StartsWith("external", StringComparison.OrdinalIgnoreCase);
    }

    public static bool CanAccessPupilOutcomes(ClaimsPrincipal user, AuthOptions authOptions)
    {
        if (!TryGetSchoolStaffRole(user, out _))
        {
            return true;
        }

        if (IsMfaSatisfiedInSession(user))
        {
            return true;
        }

        var email = user.FindFirst(ClaimTypes.Email)?.Value
                    ?? user.FindFirst("email")?.Value;
        return MfaPolicy.ShouldSkipMandatoryMfaForSeedAccount(email, authOptions.SkipMfaForSeedAccounts);
    }

    public static bool TryGetSchoolStaffRole(ClaimsPrincipal user, out UserRole role)
    {
        var raw = user.FindFirst(ClaimTypes.Role)?.Value ?? user.FindFirst("role")?.Value;
        if (Enum.TryParse(raw, ignoreCase: true, out role) && IsSchoolStaffRole(role))
        {
            return true;
        }

        role = default;
        return false;
    }
}
