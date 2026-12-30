using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jobsy.Api.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class MunicipalityFeatureGateAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var features = context.HttpContext.RequestServices.GetService(typeof(IPlatformFeatureService))
            as IPlatformFeatureService;
        if (features is null)
        {
            await next();
            return;
        }

        if (!await MunicipalityFeatureGate.IsEnabledAsync(features, context.HttpContext.RequestAborted))
        {
            context.Result = new NotFoundObjectResult(new { error = "feature_disabled" });
            return;
        }

        await next();
    }
}
