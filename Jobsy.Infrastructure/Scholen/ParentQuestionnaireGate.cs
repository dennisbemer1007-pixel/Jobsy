using Jobsy.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Jobsy.Infrastructure.Scholen;

public interface IParentQuestionnaireGate
{
    Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Toggle for the 20-question parent questionnaire on /ouder. Default false.
/// </summary>
public sealed class ParentQuestionnaireGate : IParentQuestionnaireGate
{
    private readonly IConfiguration _configuration;
    private readonly IPlatformFeatureService _features;

    public ParentQuestionnaireGate(IConfiguration configuration, IPlatformFeatureService features)
    {
        _configuration = configuration;
        _features = features;
    }

    public async Task<bool> IsEnabledAsync(CancellationToken cancellationToken = default)
    {
        var snap = await _features.GetAsync(cancellationToken);
        if (snap.ParentQuestionnaireEnabled)
        {
            return true;
        }

        return _configuration.GetValue("ParentQuestionnaireEnabled", false);
    }
}
