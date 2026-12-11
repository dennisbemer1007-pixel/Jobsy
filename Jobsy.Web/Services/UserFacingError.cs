using Jobsy.Web.Diagnostics;
using Jobsy.Web.Localization;

namespace Jobsy.Web.Services;

/// <summary>
/// The one place that turns an exception into something a visitor may read (E7, errors 04 §04.5).
/// Visitors never see <c>ex.Message</c>, a stack trace, a path or an internal id: they get a
/// catalog key in their own language plus, when there is one, the <c>LB-XXXX</c> support code.
/// <para>
/// The exception itself is logged once here (with the support code), so pages can drop their own
/// logging when they switch over. The <c>NoRawExceptionMessageTests</c> ratchet keeps new
/// <c>ex.Message</c> assignments out of the UI.
/// </para>
/// </summary>
public sealed class UserFacingError
{
    private readonly ILogger<UserFacingError> _logger;
    private readonly CultureState _culture;
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public UserFacingError(
        ILogger<UserFacingError> logger,
        CultureState culture,
        IHttpContextAccessor? httpContextAccessor = null)
    {
        _logger = logger;
        _culture = culture;
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>Catalog key + support code for an exception. Logs the exception once.</summary>
    public UserFacingMessage From(Exception ex)
    {
        var key = MessageKeyFor(ex);
        var supportCode = SupportCodeFor(ex);

        _logger.LogError(
            ex,
            "User-facing error {SupportCode} {MessageKey} {ExceptionType}",
            supportCode,
            key,
            ex.GetType().Name);

        return new UserFacingMessage(key, supportCode, UserMessageFor(ex));
    }

    /// <summary>The text to show. A validation message the API wrote for users wins over the key.</summary>
    public string Describe(Exception ex)
    {
        var message = From(ex);
        var text = message.ApiUserMessage ?? _culture[message.MessageKey];
        if (!string.IsNullOrWhiteSpace(message.SupportCode)
            && !string.Equals(message.MessageKey, "Common.Error.Network", StringComparison.Ordinal))
        {
            return _culture.Format("Common.ErrorWithReference", text, message.SupportCode);
        }

        return text;
    }

    /// <summary>
    /// Pure mapping, without logging, so the table is testable:
    /// known <see cref="ApiErrorException.Code"/> → its key, network/timeout → <c>Common.Error.Network</c>,
    /// everything else → <c>Common.Error.TryAgain</c>.
    /// </summary>
    public static string MessageKeyFor(Exception ex) => ex switch
    {
        ApiErrorException api => KeyForCode(api.Code),
        HttpRequestException http when http.StatusCode is null => "Common.Error.Network",
        HttpRequestException http when http.StatusCode is { } status => KeyForHttpStatus(status),
        TaskCanceledException or TimeoutException => "Common.Error.Network",
        _ => "Common.Error.TryAgain"
    };

    private static string KeyForHttpStatus(System.Net.HttpStatusCode status) => (int)status switch
    {
        (int)System.Net.HttpStatusCode.BadRequest or 422 => "Common.Error.Validation",
        (int)System.Net.HttpStatusCode.NotFound or (int)System.Net.HttpStatusCode.Gone => "Common.Error.NotFound",
        (int)System.Net.HttpStatusCode.Forbidden or (int)System.Net.HttpStatusCode.Unauthorized => "Common.Error.Forbidden",
        429 => "Common.Error.RateLimited",
        (int)System.Net.HttpStatusCode.ServiceUnavailable => "Status.Maintenance.Short",
        >= 500 => "Common.Error.TryAgain",
        _ => "Common.Error.TryAgain"
    };

    private static string KeyForCode(string code) => code switch
    {
        ApiErrorException.RateLimited => "Common.Error.RateLimited",
        ApiErrorException.CandidateApplyRateLimited => "Apply.RateLimited",
        ApiErrorException.CandidateApplyRateLimitedBurst => "Apply.RateLimitedBurst",
        ApiErrorException.CandidateApplyRateLimitedDaily => "Apply.RateLimitedDaily",
        ApiErrorException.NotFound => "Common.Error.NotFound",
        ApiErrorException.Forbidden => "Common.Error.Forbidden",
        ApiErrorException.Validation => "Common.Error.Validation",
        // errors 05 §05.2: the maintenance wording lives with the 503 page.
        ApiErrorException.Maintenance => "Status.Maintenance.Short",
        "open_for_work_required" => "Kb.OpenForWork.Required",
        "vacancy_delete_not_allowed" => "AdminVacancy.DeleteOffline",
        "reset_reason_length" => "AdminUsers.ResetTestsReasonInvalid",
        "test_account_reset_only" => "AdminUsers.ResetTestsNotTest",
        "test_account_story_only" => "AdminUsers.RegenerateStoryNotTest",
        _ => "Common.Error.TryAgain"
    };

    private static string? UserMessageFor(Exception ex)
        => ex is ApiErrorException { UserMessage: { Length: > 0 } message } ? message : null;

    /// <summary>Localized visitor text without logging (BFF JSON, SSR redirects).</summary>
    public static string TextFor(Exception ex, CultureState culture)
    {
        var userMessage = UserMessageFor(ex);
        if (!string.IsNullOrWhiteSpace(userMessage))
        {
            return userMessage;
        }

        return culture[MessageKeyFor(ex)];
    }

    /// <summary>Acceptatie-only response header; never shown to production visitors.</summary>
    public static string AcceptatieDiagnostic(Exception ex)
    {
        var message = ex.Message;
        if (ex.InnerException is { } inner)
        {
            message += " | " + inner.GetType().Name + ": " + inner.Message;
        }

        message = message.Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Trim();
        if (message.Length > 480)
        {
            message = message[..480];
        }

        return ex.GetType().Name + ": " + message;
    }

    /// <summary>Pupil API conflict bodies are carried on <see cref="HttpRequestException"/> for routing.</summary>
    public static bool PupilHttpBodyContains(HttpRequestException ex, string token)
        => ex.Message.Contains(token, StringComparison.OrdinalIgnoreCase);

    /// <summary>The code the API already minted, else one code per request so support can match.</summary>
    private string SupportCodeFor(Exception ex)
        => ex is ApiErrorException { SupportCode: { Length: > 0 } fromApi }
            ? fromApi
            : SupportCode.GetOrCreate(_httpContextAccessor?.HttpContext);
}

/// <summary>What the UI may show: a catalog key, a support code, and an API user message.</summary>
public readonly record struct UserFacingMessage(
    string MessageKey,
    string? SupportCode,
    string? ApiUserMessage = null);
