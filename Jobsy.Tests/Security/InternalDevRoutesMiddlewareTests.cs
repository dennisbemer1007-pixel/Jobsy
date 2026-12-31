using Jobsy.Core.Authorization;
using Jobsy.Web.Middleware;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using System.Security.Claims;

namespace Jobsy.Tests.Security;

public sealed class InternalDevRoutesMiddlewareTests
{
    [Theory]
    [InlineData("/preview/uwv-mockups")]
    [InlineData("/__test/pwa-vacancy-apply-success")]
    public async Task Anonymous_non_development_gets_404(string path)
    {
        var context = CreateContext(path, authenticated: false);
        var nextCalled = false;
        var middleware = new InternalDevRoutesMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, new StubEnv(isDevelopment: false));

        await middleware.InvokeAsync(context);

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
    }

    [Fact]
    public async Task Admin_may_open_preview_on_acceptatie_stack()
    {
        var context = CreateContext("/preview/bedrijvenkaart/map", authenticated: true);
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, JobsyRoles.Admin)],
            authenticationType: "test"));

        var nextCalled = false;
        var middleware = new InternalDevRoutesMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, new StubEnv(isDevelopment: false));

        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Development_allows_preview_without_admin()
    {
        var context = CreateContext("/preview/uwv-mockups", authenticated: false);
        var nextCalled = false;
        var middleware = new InternalDevRoutesMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, new StubEnv(isDevelopment: true));

        await middleware.InvokeAsync(context);
        Assert.True(nextCalled);
    }

    [Fact]
    public void IsInternalPath_matches_preview_and_test_roots()
    {
        Assert.True(InternalDevRoutesMiddleware.IsInternalPath(new PathString("/preview/x")));
        Assert.True(InternalDevRoutesMiddleware.IsInternalPath(new PathString("/__test/throw")));
        Assert.False(InternalDevRoutesMiddleware.IsInternalPath(new PathString("/banenkaart")));
    }

    private static DefaultHttpContext CreateContext(string path, bool authenticated)
    {
        var context = new DefaultHttpContext();
        context.Request.Path = path;
        if (authenticated)
        {
            context.User = new ClaimsPrincipal(new ClaimsIdentity([], authenticationType: "test"));
        }

        return context;
    }

    private sealed class StubEnv(bool isDevelopment) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Jobsy.Tests";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "/";
        public string EnvironmentName { get; set; } = isDevelopment ? Environments.Development : Environments.Production;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = "/wwwroot";
    }
}
