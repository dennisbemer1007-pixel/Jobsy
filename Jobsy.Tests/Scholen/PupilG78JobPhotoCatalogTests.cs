using Jobsy.Core.Media;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;

namespace Jobsy.Tests.Scholen;

public sealed class PupilG78JobPhotoCatalogTests
{
    [Fact]
    public void Every_catalog_job_has_esco_or_override_photos_on_web_and_in_embeds()
    {
        var root = RepoRoot();
        var webJobs = Path.Combine(root, "Jobsy.Web", "wwwroot", "leerling", "werelden", "img", "jobs");
        var webBeroepen = Path.Combine(root, "Jobsy.Web", "wwwroot", "images", "beroepen");
        var embedJob = Path.Combine(root, "Jobsy.Infrastructure", "Assets", "JobPhoto");
        var embedBeroepen = Path.Combine(root, "Jobsy.Infrastructure", "Assets", "Beroepen");

        foreach (var profile in PupilG78JobProfileCatalog.All)
        {
            var job = profile.JobKey;
            Assert.True(PupilG78JobPhotoCatalog.TryGetWebPhotoPath(job, out var webPath, out _), job);
            Assert.False(string.IsNullOrWhiteSpace(webPath), job);

            var file = PupilG78JobPhotoCatalog.PassportPhotoFileName(job);
            Assert.False(string.IsNullOrWhiteSpace(file), job);

            if (PupilG78JobPhotoCatalog.HasYoungWorkerOverride(job))
            {
                Assert.EndsWith($"{job.ToLowerInvariant()}.webp", webPath, StringComparison.Ordinal);
                var webOverride = Path.Combine(webJobs, file!);
                var embedOverride = Path.Combine(embedJob, file!);
                Assert.True(File.Exists(webOverride), $"Missing override wwwroot for {job}");
                Assert.True(File.Exists(embedOverride), $"Missing override embed for {job}");
                AssertBytesMatch(webOverride, embedOverride, job);
            }
            else
            {
                Assert.StartsWith(OccupationPhotoUrls.LocalPrefix, webPath, StringComparison.Ordinal);
                var escoId = OccupationPhotoUrls.ParseEscoId(PupilDreamJobEscoCatalog.TryGetUri(job));
                Assert.NotNull(escoId);
                Assert.Equal($"{escoId}{OccupationPhotoUrls.Extension}", file, StringComparer.OrdinalIgnoreCase);
                var webEsco = Path.Combine(webBeroepen, file!);
                var embedEsco = Path.Combine(embedBeroepen, file!);
                Assert.True(File.Exists(webEsco), $"Missing ESCO wwwroot for {job}: {webEsco}");
                Assert.True(File.Exists(embedEsco), $"Missing ESCO embed for {job}: {embedEsco}");
                AssertBytesMatch(webEsco, embedEsco, job);
            }
        }

    }

    private static void AssertBytesMatch(string webPath, string embedPath, string job)
    {
        var webBytes = File.ReadAllBytes(webPath);
        var embedBytes = File.ReadAllBytes(embedPath);
        Assert.True(webBytes.Length > 2048, $"{job}: photo too small ({webBytes.Length} bytes).");
        Assert.True(webBytes.AsSpan().SequenceEqual(embedBytes), $"{job}: web and embed bytes differ.");
    }

    private static string RepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        for (var i = 0; i < 8; i++)
        {
            if (Directory.Exists(Path.Combine(dir, "Jobsy.Core")))
            {
                return dir;
            }

            dir = Path.GetFullPath(Path.Combine(dir, ".."));
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
