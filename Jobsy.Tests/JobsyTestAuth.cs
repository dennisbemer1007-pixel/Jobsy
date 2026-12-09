using System.Net.Http.Headers;
using Jobsy.Core.Security;
using Jobsy.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jobsy.Tests;

/// <summary>Mints JobsyJwt bearer tokens for API integration tests.</summary>
public static class JobsyTestAuth
{
    public const string OriginSecret = "test-cloudflare-origin-secret";

    public static void ApplyStandardAuthSettings(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        // Prefer Development fallback keys (UseSetting mangles multiline PEM).
        // Explicit issuer/audience keep mint + validate aligned.
        builder.UseSetting("JobsyAuth:Jwt:Issuer", JobsyAccessToken.DefaultIssuer);
        builder.UseSetting("JobsyAuth:Jwt:Audience", JobsyAccessToken.DefaultAudience);
        builder.UseSetting("Training:TrackingSecret", "test-training-tracking-secret");
        // Suites that assumed "no settings row ⇒ employers ON" keep that behaviour.
        // Production and acceptatie do not set this key. An explicit DB false still wins.
        builder.UseSetting("Jobsy:TestEmployersEnabled", "true");
    }

    public static void ApplyProductionJwtSettings(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        // Single-line PEM with escaped newlines survives IConfiguration UseSetting.
        builder.UseSetting(
            "JobsyAuth:Jwt:PublicKeyPem",
            JobsyAccessToken.DevelopmentPublicKeyPem.Replace("\r\n", "\n", StringComparison.Ordinal)
                .Replace("\n", "\\n", StringComparison.Ordinal));
        builder.UseSetting(
            "JobsyAuth:Jwt:PrivateKeyPem",
            JobsyAccessToken.DevelopmentPrivateKeyPem.Replace("\r\n", "\n", StringComparison.Ordinal)
                .Replace("\n", "\\n", StringComparison.Ordinal));
        ApplyStandardAuthSettings(builder);
    }

    public static void ApplyProductionOriginSettings(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting("CLOUDFLARE_ORIGIN_SECRET", OriginSecret);
        builder.UseSetting("Cloudflare:OriginSecret", OriginSecret);
    }

    public static string Mint(Guid userId, int sessionVersion = 0, string? clientIp = null, bool mfaVerified = false)
        => JobsyAccessToken.Create(
            userId,
            sessionVersion,
            JobsyAccessToken.DevelopmentPrivateKeyPem,
            clientIp: clientIp,
            mfaVerified: mfaVerified);

    public static void Authorize(HttpClient client, Guid userId, int sessionVersion = 0, bool mfaVerified = false)
    {
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", Mint(userId, sessionVersion, mfaVerified: mfaVerified));
    }

    public static HttpClient CreateAuthenticatedClient<TEntry>(
        WebApplicationFactory<TEntry> factory,
        Guid userId,
        int sessionVersion = 0,
        bool includeOriginHeader = false,
        bool mfaVerified = false)
        where TEntry : class
    {
        var client = factory.CreateClient();
        Authorize(client, userId, sessionVersion, mfaVerified);
        if (includeOriginHeader)
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "X-Jobsy-Origin-Secret",
                OriginSecret);
        }

        return client;
    }

    public static async Task<HttpClient> CreateAuthenticatedClientByEmailAsync<TEntry>(
        WebApplicationFactory<TEntry> factory,
        string email,
        bool includeOriginHeader = false)
        where TEntry : class
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        var user = await db.Users.AsNoTracking()
            .FirstAsync(u => u.Email.ToLower() == email.ToLower());
        return CreateAuthenticatedClient(factory, user.Id, user.SessionVersion, includeOriginHeader);
    }
}
