using Jobsy.Core.Features;
using Jobsy.Infrastructure;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Ops;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace Jobsy.Tests.Gemeente;

/// <summary>
/// The real infrastructure registrations (match scoring, snapshots, feature flags) on an in-memory store,
/// so the Zeeland demo seed runs the same services as on acceptatie.
/// </summary>
internal sealed class ZeelandDemoHost : IAsyncDisposable
{
    private static readonly InMemoryDatabaseRoot Root = new();

    private ZeelandDemoHost(string name, ServiceProvider provider, IConfiguration configuration)
    {
        Name = name;
        Provider = provider;
        Configuration = configuration;
    }

    public string Name { get; }

    public ServiceProvider Provider { get; }

    public IConfiguration Configuration { get; }

    public static ZeelandDemoHost Create(bool acceptatie = true, bool municipalitiesEnabled = true)
    {
        var name = Guid.NewGuid().ToString("N");
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Lobsy:DeploymentEnvironment"] = acceptatie ? "Acceptatie" : "Production",
                ["ConnectionStrings:JobsyDb"] = "Host=127.0.0.1;Port=5432;Database=JobsyTest;Username=postgres;Password=postgres",
            })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddMemoryCache();
        services.AddInfrastructure(configuration);
        services.RemoveAll<IHostedService>();
        foreach (var d in services.Where(IsJobsyDbRegistration).ToList())
        {
            services.Remove(d);
        }

        services.AddDbContext<JobsyDbContext>(o => o.UseInMemoryDatabase(name, Root));
        services.RemoveAll<IFeatureFlags>();
        services.AddSingleton<IFeatureFlags>(new Flags(municipalitiesEnabled));
        return new ZeelandDemoHost(name, services.BuildServiceProvider(), configuration);
    }

    public JobsyDbContext Open()
        => new(new DbContextOptionsBuilder<JobsyDbContext>().UseInMemoryDatabase(Name, Root).Options);

    public async Task<bool> SeedAsync(DateTime now)
    {
        await using var scope = Provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<JobsyDbContext>();
        return await AcceptatieGemeenteZeelandDemoEnsurer.TryEnsureAsync(
            db, Configuration, NullLogger.Instance, now, scope.ServiceProvider);
    }

    public ValueTask DisposeAsync() => Provider.DisposeAsync();

    private static bool IsJobsyDbRegistration(ServiceDescriptor d)
        => d.ServiceType == typeof(JobsyDbContext)
           || d.ServiceType == typeof(DbContextOptions<JobsyDbContext>)
           || d.ServiceType == typeof(DbContextOptions)
           || (d.ServiceType.IsGenericType
               && d.ServiceType.GetGenericTypeDefinition() == typeof(IDbContextOptionsConfiguration<>)
               && d.ServiceType.GenericTypeArguments[0] == typeof(JobsyDbContext))
           || (d.ServiceType.IsGenericType
               && d.ServiceType.GetGenericTypeDefinition().Name.Contains("DbContext", StringComparison.Ordinal)
               && d.ServiceType.GenericTypeArguments.Contains(typeof(JobsyDbContext)))
           || d.ImplementationType?.FullName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true;

    private sealed class Flags(bool municipalities) : IFeatureFlags
    {
        private readonly FeatureFlagSnapshot _snapshot = FeatureFlagSnapshot.Defaults with { MunicipalitiesEnabled = municipalities };

        public ValueTask<FeatureFlagSnapshot> GetAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(_snapshot);

        public ValueTask<bool> IsEnabledAsync(PlatformFeature feature, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(_snapshot.IsEnabled(feature));

        public void Invalidate()
        {
        }
    }
}
