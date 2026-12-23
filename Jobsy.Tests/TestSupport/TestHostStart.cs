using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Jobsy.Tests;

internal static class TestHostStart
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Web factories that also open a real Kestrel port build two hosts from one builder. Those hosts share the
    /// builder's "started" signal, so <c>Start()</c> on the second one can return before it is really up and the
    /// first request fails with "The server has not been started". This waits for the host's own signal.
    /// </summary>
    public static void StartAndWait(this IHost host)
    {
        host.Start();
        var started = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStarted;
        if (!started.WaitHandle.WaitOne(Limit))
        {
            throw new TimeoutException($"The in-memory test server did not start within {Limit.TotalSeconds:0} seconds.");
        }
    }
}
