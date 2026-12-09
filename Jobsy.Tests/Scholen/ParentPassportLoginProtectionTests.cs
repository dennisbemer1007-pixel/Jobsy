using Jobsy.Core.Scholen;

namespace Jobsy.Tests.Scholen;

public sealed class ParentPassportLoginProtectionTests
{
    [Fact]
    public void Repeated_failures_trigger_cooldown()
    {
        var clock = new FakeClock(DateTimeOffset.UtcNow);
        var protection = new ParentPassportLoginProtection(clock);
        const string partition = "ABCD1234";

        for (var i = 0; i < ParentPassportLoginProtection.FailLimit; i++)
        {
            Assert.True(protection.TryAcquire(partition));
            protection.RecordFailure(partition);
        }

        Assert.True(protection.IsCoolingDown(partition, out var remaining));
        Assert.True(remaining > TimeSpan.Zero);
        Assert.False(protection.TryAcquire(partition));
    }

    private sealed class FakeClock(DateTimeOffset start) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => start;
    }
}
