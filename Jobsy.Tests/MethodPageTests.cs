using System.Net;
using System.Text.RegularExpressions;
using Jobsy.Tests.Uat;
using Jobsy.Web.Components.Public;
using Jobsy.Web.Hosting;
using Jobsy.Web.Navigation;
using Jobsy.Web.Seo;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Jobsy.Tests;

/// <summary>Public page <c>/methodiek</c> ("Hoe werkt Lobsy?").</summary>
public sealed class MethodPageTests
{
    [Fact]
    public async Task Anyone_can_open_the_page_and_reads_the_approved_text_word_for_word()
    {
        await using var factory = new MethodWebFactory();
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync("/methodiek");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("<html lang=\"nl\"", html, StringComparison.Ordinal);
        Assert.Contains("data-testid=\"method-page\"", html, StringComparison.Ordinal);
        Assert.Single(Regex.Matches(html, "<h1[ >]"));
        Assert.DoesNotContain("noindex", html, StringComparison.OrdinalIgnoreCase);

        var page = PlainText(html);
        var position = 0;
        foreach (var sentence in ApprovedText())
        {
            var found = page.IndexOf(sentence, position, StringComparison.Ordinal);
            Assert.True(found >= 0, $"Missing or out of order on /methodiek: {sentence}");
            position = found;
        }
    }

    [Fact]
    public async Task Page_makes_no_claim_of_validated_or_dutch_norms()
    {
        await using var factory = new MethodWebFactory();
        var page = PlainText(await factory.CreateClient().GetStringAsync("/methodiek"));

        Assert.Contains("geen COTAN-gevalideerde psychologische selectietest", page, StringComparison.Ordinal);
        Assert.Contains("geen buitenlandse normtabellen", page, StringComparison.Ordinal);
        Assert.DoesNotContain("IPIP-NEO", page, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Johnson", page, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/hoe-werkt-lobsy")]
    [InlineData("/wie-zijn-wij")]
    [InlineData("/privacy")]
    public async Task Public_pages_link_to_the_method(string path)
    {
        await using var factory = new MethodWebFactory();
        var html = await factory.CreateClient().GetStringAsync(path);
        Assert.Contains("href=\"/methodiek\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public void School_and_parent_pages_link_to_the_method()
    {
        foreach (var file in new[]
                 {
                     "Jobsy.Web/Components/Layout/SchoolLayout.razor",
                     "Jobsy.Web/Scholen/ScholenPortalSsrFrame.cs",
                     "Jobsy.Web/Scholen/OuderSsrHtml.cs",
                     "Jobsy.Web/Components/Layout/AppFooter.razor"
                 })
        {
            var path = Path.Combine(RepoRoot.Find(), file);
            Assert.True(File.Exists(path), file);
            Assert.Matches("PublicRoutes\\.Method|href=\"/methodiek\"", File.ReadAllText(path));
        }
    }

    [Fact]
    public void Page_is_in_the_sitemap()
    {
        Assert.Equal("/methodiek", PublicRoutes.Method);
        Assert.Contains("/methodiek", PageSeoCatalog.StaticIndexablePaths);
    }

    [Fact]
    public void Dark_blue_is_only_used_for_headings_and_small_accents()
    {
        var css = File.ReadAllText(Path.Combine(RepoRoot.Find(), "Jobsy.Web/wwwroot/css/features/methodiek.css"));
        Assert.Contains("#faf7f0", css, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("#f6efe1", css, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotMatch(new Regex(@"background[^;]*#0a2044", RegexOptions.IgnoreCase), css);
    }

    [Fact]
    public void Emphasis_markers_become_parts_without_losing_spaces()
    {
        var parts = EmphasizedText.Parts("Wat _doe_ je **zelf** hier?").ToList();

        Assert.Equal("Wat doe je zelf hier?", string.Concat(parts.Select(p => p.Value)));
        Assert.Equal("doe", parts.Single(p => p.Emphasis).Value);
        Assert.Equal("zelf", parts.Single(p => p.Strong).Value);
    }

    /// <summary>Every heading, label and paragraph of the approved text, without its markdown markers.</summary>
    private static IEnumerable<string> ApprovedText()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "methodiek-nl.md"))
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
        Assert.True(lines.Count > 15, "The approved text fixture is incomplete.");

        foreach (var line in lines)
        {
            var text = Regex.Replace(line.Trim(), @"^(#+|\d+\.|-)\s+", "");
            var label = Regex.Match(text, @"^\*\*(?<label>[^*]+:)\*\*\s*(?<rest>.+)$");
            if (label.Success)
            {
                yield return Plain(label.Groups["label"].Value);
                yield return Plain(label.Groups["rest"].Value);
            }
            else
            {
                yield return Plain(text);
            }
        }

        static string Plain(string markdown) => markdown.Replace("*", "", StringComparison.Ordinal).Trim();
    }

    private static string PlainText(string html)
    {
        var main = Regex.Replace(html, @"<(script|style)\b.*?</\1>", " ", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        main = Regex.Replace(main, @"</?(strong|em)>", "", RegexOptions.IgnoreCase);
        main = Regex.Replace(main, @"<!--.*?-->|<[^>]+>", " ", RegexOptions.Singleline);
        return Regex.Replace(WebUtility.HtmlDecode(main), @"\s+", " ");
    }

    private sealed class MethodWebFactory : WebWebApplicationFactory
    {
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
            });
        }

        private sealed class NoopForwarder : IVacancyMapApiForwarder
        {
            public Task ForwardAsync(HttpContext http, string apiPath, CancellationToken ct) => Task.CompletedTask;
        }
    }
}
