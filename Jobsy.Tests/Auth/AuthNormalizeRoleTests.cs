using Jobsy.Core.Authorization;
using Jobsy.Web.Auth;

namespace Jobsy.Tests.Auth;

public sealed class AuthNormalizeRoleTests
{
    [Theory]
    [InlineData("Municipality", JobsyRoles.Municipality)]
    [InlineData("gemeente", JobsyRoles.Municipality)]
    [InlineData("Province", JobsyRoles.Province)]
    [InlineData("provincie", JobsyRoles.Province)]
    [InlineData("Candidate", JobsyRoles.Candidate)]
    public void Municipality_and_province_roles_are_not_mapped_to_candidate(string input, string expected)
        => Assert.Equal(expected, AuthRoleNormalization.Normalize(input));

    [Theory]
    [InlineData("Sam", "de Wit", "SW")]
    [InlineData("Sam", "Vries", "SV")]
    public void Display_initials_use_family_particle_last_word(string given, string family, string expected)
        => Assert.Equal(expected, AccountDisplay.LastNameInitial(family) is { } li
            ? $"{char.ToUpperInvariant(given[0])}{li}"
            : "?");
}
