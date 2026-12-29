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
}
