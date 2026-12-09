using System.Net;
using System.Text;
using System.Text.Json;
using Jobsy.Web.Auth;
using Jobsy.Web.Features;
using Jobsy.Web.Hosting;
using Jobsy.Tests.TestSupport;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Jobsy.Tests;

public sealed class SetPasswordEndpointTests
{
    [Fact]
    public async Task Post_invalid_token_redirects_with_error_not_server_error()
    {
        await using var factory = new SetPasswordWebFactory(stubMode: StubMode.AlwaysInvalid);
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        var get = await client.GetAsync("/account/wachtwoord-instellen?t=invite-preview-valid");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var html = await get.Content.ReadAsStringAsync();
        const string field = "__RequestVerificationToken";
        var tokenValue = Extract(html, "name=\"__RequestVerificationToken\" value=\"", "\"");
        Assert.False(string.IsNullOrEmpty(tokenValue));

        using var post = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [field] = tokenValue,
            ["t"] = "not-a-real-invite-token",
            ["password"] = "GoedWachtwoord12!",
            ["password2"] = "GoedWachtwoord12!"
        });
        var response = await client.PostAsync("/account/wachtwoord-instellen", post);

        Assert.True(
            response.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.RedirectMethod or HttpStatusCode.SeeOther,
            $"Expected redirect, got {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        var location = response.Headers.Location?.ToString() ?? string.Empty;
        Assert.Contains("error=invalid", location, StringComparison.Ordinal);
        Assert.DoesNotContain("LB-", location, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Post_valid_token_redirects_to_login_done()
    {
        await using var factory = new SetPasswordWebFactory(stubMode: StubMode.ValidForKnownToken);
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        const string inviteToken = "test-invite-token-valid";
        var get = await client.GetAsync($"/account/wachtwoord-instellen?t={inviteToken}");
        var html = await get.Content.ReadAsStringAsync();
        const string field = "__RequestVerificationToken";
        var anti = Extract(html, "name=\"__RequestVerificationToken\" value=\"", "\"");

        using var post = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            [field] = anti,
            ["t"] = inviteToken,
            ["password"] = "GoedWachtwoord12!",
            ["password2"] = "GoedWachtwoord12!"
        });
        var response = await client.PostAsync("/account/wachtwoord-instellen", post);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/login?setup=done", response.Headers.Location?.ToString());
    }

    [Fact]
    public void Set_password_post_wins_over_blazor_page_on_same_path()
    {
        var root = TestRepo.FindRoot();
        var source = File.ReadAllText(Path.Combine(root, "Jobsy.Web/Auth/PublicTokenEndpoints.cs"));
        Assert.Contains("MapPost(\"/account/wachtwoord-instellen\"", source, StringComparison.Ordinal);
        Assert.Contains(".WithOrder(-1000)", source, StringComparison.Ordinal);
        Assert.Contains("MapPost(\"/koppeling/sleutel\"", source, StringComparison.Ordinal);
    }

    private static string Extract(string source, string start, string end)
    {
        var i = source.IndexOf(start, StringComparison.Ordinal);
        Assert.True(i >= 0);
        i += start.Length;
        var j = source.IndexOf(end, i, StringComparison.Ordinal);
        Assert.True(j > i);
        return source[i..j];
    }

    private enum StubMode
    {
        AlwaysInvalid,
        ValidForKnownToken
    }

    private sealed class SetPasswordWebFactory : WebWebApplicationFactory
    {
        private readonly StubMode _stubMode;

        public SetPasswordWebFactory(StubMode stubMode) => _stubMode = stubMode;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiBaseUrl"] = "http://api.test/",
                    ["CLOUDFLARE_ORIGIN_SECRET"] = "",
                    ["JobsyAuth:Jwt:PrivateKeyPem"] = Jobsy.Core.Security.JobsyAccessToken.DevelopmentPrivateKeyPem
                });
            });
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IVacancyMapApiForwarder>();
                services.AddSingleton<IVacancyMapApiForwarder>(_ => new NoopForwarder());
                services.RemoveAll<IExternalAuthCredentialSource>();
                services.AddSingleton<IExternalAuthCredentialSource>(new FakeExternalAuth());
                services.RemoveAll<IEmployersSwitch>();
                services.AddSingleton<IEmployersSwitch>(new FixedEmployers());
                services.RemoveAll<Jobsy.Core.Features.IFeatureFlags>();
                services.AddSingleton<Jobsy.Core.Features.IFeatureFlags>(new FixedFlags());

                services.AddHttpClient(AuthApiClient.HttpClientName)
                    .ConfigurePrimaryHttpMessageHandler(() => new ApiStubHandler(_stubMode))
                    .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://api.test/"));
                services.RemoveAll<AuthApiClient>();
                services.AddSingleton<AuthApiClient>();
                services.RemoveAll<IHostedService>();
            });
        }

        private sealed class NoopForwarder : IVacancyMapApiForwarder
        {
            public Task ForwardAsync(HttpContext http, string apiPath, CancellationToken ct) => Task.CompletedTask;
        }

        private sealed class FakeExternalAuth : IExternalAuthCredentialSource
        {
            public Task<bool> IsEntraConfiguredAsync(CancellationToken ct = default) => Task.FromResult(false);
            public Task<bool> IsGoogleConfiguredAsync(CancellationToken ct = default) => Task.FromResult(false);
            public Task<ExternalOAuthCredentials?> GetEntraAsync(CancellationToken ct = default)
                => Task.FromResult<ExternalOAuthCredentials?>(null);
            public Task<ExternalOAuthCredentials?> GetGoogleAsync(CancellationToken ct = default)
                => Task.FromResult<ExternalOAuthCredentials?>(null);
        }

        private sealed class FixedEmployers : IEmployersSwitch
        {
            public ValueTask<bool> IsEnabledAsync(CancellationToken ct = default) => ValueTask.FromResult(true);
            public ValueTask<LandingVariant> VariantAsync(CancellationToken ct = default)
                => ValueTask.FromResult(LandingVariant.On);
        }

        private sealed class FixedFlags : Jobsy.Core.Features.IFeatureFlags
        {
            public ValueTask<Jobsy.Core.Features.FeatureFlagSnapshot> GetAsync(CancellationToken ct = default)
                => ValueTask.FromResult(new Jobsy.Core.Features.FeatureFlagSnapshot(true, false));

            public async ValueTask<bool> IsEnabledAsync(
                Jobsy.Core.Features.PlatformFeature feature,
                CancellationToken cancellationToken = default)
                => (await GetAsync(cancellationToken)).IsEnabled(feature);

            public void Invalidate()
            {
            }
        }

        private sealed class ApiStubHandler : HttpMessageHandler
        {
            private readonly StubMode _mode;

            public ApiStubHandler(StubMode mode) => _mode = mode;

            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                var path = request.RequestUri?.AbsolutePath ?? string.Empty;
                if (path.Contains("/api/account/setup-link", StringComparison.Ordinal))
                {
                    var query = request.RequestUri?.Query ?? string.Empty;
                    var validPreview = query.Contains("invite-preview-valid", StringComparison.Ordinal)
                                       || query.Contains("test-invite-token-valid", StringComparison.Ordinal);
                    var json = JsonSerializer.Serialize(new
                    {
                        valid = validPreview,
                        maskedEmail = validPreview ? "t***@jobsy.local" : (string?)null
                    });
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(json, Encoding.UTF8, "application/json")
                    };
                }

                if (path.Contains("/api/account/setup-password", StringComparison.Ordinal))
                {
                    var body = request.Content is null
                        ? "{}"
                        : await request.Content.ReadAsStringAsync(cancellationToken);
                    using var doc = JsonDocument.Parse(body);
                    var token = doc.RootElement.TryGetProperty("token", out var t) ? t.GetString() : null;
                    if (_mode == StubMode.ValidForKnownToken
                        && string.Equals(token, "test-invite-token-valid", StringComparison.Ordinal))
                    {
                        return new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new StringContent("""{"ok":true}""", Encoding.UTF8, "application/json")
                        };
                    }

                    return new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent(
                            """{"message":"invalid_or_expired"}""",
                            Encoding.UTF8,
                            "application/json")
                    };
                }

                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }
    }
}
