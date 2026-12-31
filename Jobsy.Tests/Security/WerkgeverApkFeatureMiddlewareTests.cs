using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Web.Security;
using Microsoft.AspNetCore.Http;

namespace Jobsy.Tests.Security;

public sealed class WerkgeverApkFeatureMiddlewareTests
{
    [Fact]
    public async Task Feature_off_redirects_to_loopbaan_apk_off_page()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/werkgever/loopbaan-apk";
        context.RequestServices = new StubServices(new StubFlags(enabled: false));

        var nextCalled = false;
        var middleware = new WerkgeverApkFeatureMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        Assert.False(nextCalled);
        Assert.Contains("loopbaan-apk-off", context.Response.Headers.Location.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Vestigingsmanager_redirected_from_manager_portal()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/werkgever/loopbaan-apk/teams/" + Guid.NewGuid();
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, JobsyRoles.BranchManager)],
            authenticationType: "test"));
        context.RequestServices = new StubServices(new StubFlags(enabled: true));

        var middleware = new WerkgeverApkFeatureMiddleware(_ => Task.CompletedTask);
        await middleware.InvokeAsync(context);

        Assert.Contains("forbidden-role", context.Response.Headers.Location.ToString(), StringComparison.Ordinal);
    }

    private sealed class StubFlags(bool enabled) : IFeatureFlags
    {
        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default)
            => ValueTask.FromResult(FeatureFlagSnapshot.Defaults with
            {
                EmployersEnabled = true,
                EmployerLoopbaanApkEnabled = enabled
            });

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(feature == PlatformFeature.EmployerLoopbaanApk && enabled);

        public void Invalidate() { }
    }

    private sealed class StubServices(IFeatureFlags flags) : IServiceProvider
    {
        public object? GetService(Type serviceType)
            => serviceType == typeof(IFeatureFlags) ? flags : null;
    }
}
