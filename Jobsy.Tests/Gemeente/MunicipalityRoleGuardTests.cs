using Jobsy.Core.Authorization;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Jobsy.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Jobsy.Tests.Gemeente;

public sealed class MunicipalityRoleGuardTests
{
    [Theory]
    [InlineData("/werkgever")]
    [InlineData("/werkgever/sollicitaties")]
    [InlineData("/candidate/applications")]
    public async Task Municipality_user_redirected_from_employer_and_candidate_paths(string path)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Role, JobsyRoles.Municipality),
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
        ],
        authenticationType: "test"));

        var nextCalled = false;
        var middleware = new MunicipalityRoleGuardMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status302Found, context.Response.StatusCode);
        Assert.Contains("access-denied", context.Response.Headers.Location.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Municipality_user_with_portal_off_redirected_to_gemeente_off_page()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/candidate/geboortedatum";
        context.RequestServices = new FeatureServiceStub(false);
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, JobsyRoles.Municipality)],
            authenticationType: "test"));

        var middleware = new MunicipalityRoleGuardMiddleware(_ => Task.CompletedTask);
        await middleware.InvokeAsync(context);

        Assert.Contains("gemeente-off", context.Response.Headers.Location.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Municipality_user_may_open_gemeente_portal()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = FeatureRoutes.MunicipalityPortalPath;
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, JobsyRoles.Municipality)],
            authenticationType: "test"));

        var nextCalled = false;
        var middleware = new MunicipalityRoleGuardMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Admin_created_municipality_user_gets_set_password_link()
    {
        await using var db = CreateDb();
        var municipalityId = Guid.NewGuid();
        var companyId = Guid.NewGuid();
        db.Companies.Add(new Company
        {
            Id = companyId,
            Name = "G",
            KvkNumber = "11112233",
            Type = CompanyType.Employer,
            Location = new GeoPoint(52.0, 4.5),
            VerificationStatus = CompanyVerificationStatus.Verified
        });
        db.Municipalities.Add(new Municipality { Id = municipalityId, Name = "Test", CompanyId = companyId, IsActive = true });
        await db.SaveChangesAsync();

        var linkService = new OneTimeLinkService(
            db,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<OneTimeLinkService>.Instance);
        var admin = new Jobsy.Infrastructure.Gemeente.MunicipalityAdminService(
            db,
            linkService,
            new NoGeocoder(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<Jobsy.Infrastructure.Gemeente.MunicipalityAdminService>.Instance);

        var result = await admin.CreateUserAsync(
            municipalityId,
            new Jobsy.Core.Contracts.Gemeente.AdminCreateMunicipalityUserRequest("nieuw@gemeente.test", "Nieuw account"));

        Assert.True(result.Ok, result.Message);
        var user = await db.Users.SingleAsync(u => u.Email == "nieuw@gemeente.test");
        Assert.Equal(UserRole.Municipality, user.Role);
        Assert.Equal(municipalityId, user.MunicipalityId);
        Assert.Null(user.CompanyId);
        var row = await db.OneTimeLinks.SingleAsync(l => l.UserId == user.Id);
        Assert.Equal(OneTimeLinkPurpose.SetPassword, row.Purpose);
    }

    private sealed class NoGeocoder : Jobsy.Core.Interfaces.IGeocodingService
    {
        public Task<Jobsy.Core.Interfaces.GeocodingResult?> GeocodeAsync(string addressQuery, CancellationToken cancellationToken = default)
            => Task.FromResult<Jobsy.Core.Interfaces.GeocodingResult?>(null);
    }

    private sealed class FeatureServiceStub(bool municipalitiesOn) : IServiceProvider
    {
        private readonly FeatureStub _flags = new(municipalitiesOn);
        public object? GetService(Type serviceType)
            => serviceType == typeof(Jobsy.Core.Features.IFeatureFlags) ? _flags : null;
    }

    private sealed class FeatureStub(bool municipalitiesOn) : Jobsy.Core.Features.IFeatureFlags
    {
        public ValueTask<Jobsy.Core.Features.FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Jobsy.Core.Features.FeatureFlagSnapshot.Defaults with { MunicipalitiesEnabled = municipalitiesOn });

        public ValueTask<bool> IsEnabledAsync(Jobsy.Core.Features.PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(feature == Jobsy.Core.Features.PlatformFeature.Municipalities && municipalitiesOn);

        public void Invalidate() { }
    }

    private static JobsyDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<JobsyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new JobsyDbContext(options);
    }
}
