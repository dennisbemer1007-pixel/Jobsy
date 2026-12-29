using Jobsy.Core.Media;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.Matching;
using Jobsy.Web.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class PupilGroep78JobPaintTests
{
    [Fact]
    public void Override_jobs_use_local_webp_others_use_esco()
    {
        var fotograaf = PupilGroep78JobPaint.PaintImagePath("fotograaf");
        Assert.Equal("/leerling/werelden/img/jobs/fotograaf.webp", fotograaf);

        var grafisch = PupilGroep78JobPaint.PaintImagePath("grafisch-ontwerper");
        Assert.NotEqual(fotograaf, grafisch);
        Assert.StartsWith(OccupationPhotoUrls.LocalPrefix, grafisch, StringComparison.Ordinal);

        Assert.True(PupilGroep78JobPaint.TryGetJobTileImage("grafisch-ontwerper", out _, out var esco));
        Assert.True(esco);
    }

    [Fact]
    public void Unknown_job_has_no_tile_image()
    {
        Assert.False(PupilGroep78JobPaint.TryGetJobTileImage("bestaat-niet", out _, out _));
    }

    [Theory]
    [InlineData("brandweer", true)]
    [InlineData("hovenier", true)]
    [InlineData("bioloog", false)]
    [InlineData("fotograaf", false)]
    public void Esco_contain_frame_only_for_default_esco_photos(string jobKey, bool useEscoFrame)
    {
        Assert.Equal(useEscoFrame, PupilGroep78JobPaint.UseEscoContainFrame(jobKey));
    }

    [Fact]
    public void Young_worker_override_job_pick_uses_cover_not_esco_mat()
    {
        var html = PupilGroep78MockHtml.JobPickPaintFigure("bioloog", null);
        Assert.DoesNotMatch("""class="[^"]*\bjpick-paint--esco\b""", html);
        Assert.Contains("/leerling/werelden/img/jobs/bioloog.webp", html, StringComparison.Ordinal);
    }
}
