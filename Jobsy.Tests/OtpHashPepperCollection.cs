using Jobsy.Core.Security;

namespace Jobsy.Tests;

/// <summary>
/// Serializes tests that depend on <see cref="VerificationCodes"/> pepper so parallel hosts do not change hashes mid-run.
/// </summary>
[CollectionDefinition(nameof(OtpHashPepperCollection), DisableParallelization = true)]
public sealed class OtpHashPepperCollection : ICollectionFixture<OtpHashPepperFixture>;

public sealed class OtpHashPepperFixture : IDisposable
{
    public OtpHashPepperFixture()
        => VerificationCodes.ConfigurePepper("Jobsy.Tests.OtpHashCollection.v1");

    public void Dispose()
        => VerificationCodes.ConfigurePepper(null);
}
