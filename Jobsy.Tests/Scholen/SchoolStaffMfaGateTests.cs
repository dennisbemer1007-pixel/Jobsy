using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Enums;
using Jobsy.Core.Options;
using Jobsy.Core.Security;

namespace Jobsy.Tests.Scholen;

public sealed class SchoolStaffMfaGateTests
{
    [Fact]
    public void Teacher_without_mfa_is_blocked_unless_seed_skip()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Role, nameof(UserRole.Teacher)),
            new Claim(ClaimTypes.Email, "leraar@example.com"),
        ], "test"));

        var strict = new AuthOptions { SkipMfaForSeedAccounts = false };
        Assert.False(SchoolStaffMfaGate.CanAccessPupilOutcomes(user, strict));

        var seed = new AuthOptions { SkipMfaForSeedAccounts = true };
        Assert.False(SchoolStaffMfaGate.CanAccessPupilOutcomes(user, seed));

        var local = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Role, nameof(UserRole.Teacher)),
            new Claim(ClaimTypes.Email, "leraar@jobsy.local"),
        ], "test"));
        Assert.True(SchoolStaffMfaGate.CanAccessPupilOutcomes(local, seed));
    }

    [Fact]
    public void Teacher_with_mfa_claim_is_allowed()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Role, nameof(UserRole.Teacher)),
            new Claim(JobsyClaimTypes.MfaVerified, "1"),
        ], "test"));

        Assert.True(SchoolStaffMfaGate.CanAccessPupilOutcomes(user, new AuthOptions()));
    }
}
