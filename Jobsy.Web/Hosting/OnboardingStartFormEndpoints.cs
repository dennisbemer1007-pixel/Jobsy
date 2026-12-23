using Jobsy.Core.Rules;
using System.Text.Json;
using Jobsy.Core.Features;
using Jobsy.Web.Components.Candidate.Onboarding;
using Jobsy.Web.Localization;
using Jobsy.Web.Models;
using Jobsy.Web.Navigation;
using Jobsy.Web.Onboarding;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Jobsy.Web.Hosting;

/// <summary>Full-page POST for onboarding steps 1–10 (303 redirect, no Blazor circuit).</summary>
public static class OnboardingStartFormEndpoints
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    public static IEndpointRouteBuilder MapOnboardingStartFormEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = new AuthorizeAttribute { Roles = "Candidate" };
        app.MapPost("/candidate/start", PostAsync).RequireAuthorization(auth);
        app.MapPost("/candidate/start/step-1/volgende", Step1VolgendeAsync).RequireAuthorization(auth);
        app.MapPost("/candidate/start/step-6/volgende", Step6VolgendeAsync).RequireAuthorization(auth);
        app.MapPost("/candidate/start/step-7/consent-volgende", Step7ConsentVolgendeAsync).RequireAuthorization(auth);

        return app;
    }

    private static async Task<IResult> Step6DreamUnknownAsync(
        JobsyApiClient api,
        IGeocodingClient geocoder,
        IFeatureFlags featureFlags,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        try
        {
            try
            {
                await api.SaveOnboardingDreamJobAsync(null, cancellationToken);
            }
            catch
            {
                // Dream clear is best-effort when the candidate picks "Weet ik nog niet".
            }

            using var emptyDoc = JsonDocument.Parse("""{"advance":true,"skipOptional":true}""");
            var body = ForceEmptyDreamPayload(emptyDoc.RootElement);
            var merged = MergeNavFlags(body, advance: true, goBack: false, skipOptional: true);
            var (stepStatus, stepPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
                6,
                merged,
                api,
                geocoder,
                featureFlags,
                culture,
                cancellationToken);
            api.InvalidateMeCache(JobsyApiClient.OnboardingCacheKey);
            return ToRedirect(stepStatus, stepPayload, 6, advance: true, goBack: false, culture);
        }
        catch (Exception)
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(6), culture["Common.Error.TryAgain"]));
        }
    }

    private static async Task<IResult> Step1VolgendeAsync(
        HttpContext http,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        IGeocodingClient geocoder,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(1), culture["Common.Error.TryAgain"]));
        }

        var req = OnboardingSsrStepFormInteract.BuildStep1RequestFromForm(http.Request.Form, advance: true);
        var (step1Status, step1Payload) = await OnboardingClientStep1Saver.SaveAsync(
            req,
            api,
            geocoder,
            culture,
            cancellationToken);
        return ToRedirect(step1Status, step1Payload, 1, advance: true, goBack: false, culture);
    }

    private static async Task<IResult> Step6VolgendeAsync(
        HttpContext http,
        [FromForm] string? dream,
        [FromForm] string? obPayload,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        IGeocodingClient geocoder,
        IFeatureFlags featureFlags,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(6), culture["Common.Error.TryAgain"]));
        }

        var form = http.Request.Form;
        var obNav = form["obNav"].ToString();
        if (string.Equals(obNav, "dreamUnknown", StringComparison.OrdinalIgnoreCase))
        {
            return await Step6DreamUnknownAsync(api, geocoder, featureFlags, culture, cancellationToken);
        }

        dream = ResolveDreamFromRequest(form, dream, obPayload);
        if (string.IsNullOrWhiteSpace(dream))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(6), culture["Onboarding.Validation.Dream"]));
        }

        var body = BuildStep6Body(dream, obPayload);
        var merged = MergeNavFlags(body, advance: true, goBack: false, skipOptional: false);
        var (stepStatus, stepPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
            6,
            merged,
            api,
            geocoder,
            featureFlags,
            culture,
            cancellationToken);
        return ToRedirect(stepStatus, stepPayload, 6, advance: true, goBack: false, culture);
    }

    private static async Task<IResult> Step7ConsentVolgendeAsync(
        HttpContext http,
        [FromForm] string? consentRequested,
        [FromForm] string? obPayload,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        IGeocodingClient geocoder,
        IFeatureFlags featureFlags,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(7), culture["Common.Error.TryAgain"]));
        }

        var form = http.Request.Form;
        if (!form.ContainsKey("consentRequested")
            && !string.Equals(consentRequested, "true", StringComparison.OrdinalIgnoreCase))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(7), culture["Onboarding.Validation.Consent"]));
        }

        var body = BuildMiniBlockBody(http, 7, consentRequested ?? "true", null, obPayload);
        var merged = MergeNavFlags(body, advance: true, goBack: false, skipOptional: false);
        var (stepStatus, stepPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
            7,
            merged,
            api,
            geocoder,
            featureFlags,
            culture,
            cancellationToken);
        return ToRedirect(stepStatus, stepPayload, 7, advance: true, goBack: false, culture);
    }

    private static async Task<IResult> PostAsync(
        HttpContext http,
        [FromForm] string? obNav,
        [FromForm] string? obPayload,
        [FromForm] string? dream,
        [FromForm] string? obDreamPick,
        [FromForm] string? obMiniPick,
        [FromForm] string? consentRequested,
        [FromQuery] int? step,
        IAntiforgery antiforgery,
        JobsyApiClient api,
        IGeocodingClient geocoder,
        IFeatureFlags featureFlags,
        CultureState culture,
        CancellationToken cancellationToken)
    {
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            var fallback = step is >= 1 and <= 10 ? step.Value : 1;
            if (string.Equals(obNav, "begin", StringComparison.OrdinalIgnoreCase))
            {
                return SeeOther(WithError(OnboardingRoutes.ClassicStartPath, culture["Common.Error.TryAgain"]));
            }

            return SeeOther(WithError(OnboardingRoutes.StepUrl(fallback), culture["Common.Error.TryAgain"]));
        }

        if (string.Equals(obNav, "begin", StringComparison.OrdinalIgnoreCase))
        {
            var (beginStatus, beginPayload) = await OnboardingClientStepBffSaver.BeginWelcomeAsync(api, culture, cancellationToken);
            return ToRedirect(beginStatus, beginPayload, 1, advance: true, goBack: false, culture);
        }

        var form = http.Request.Form;

        var currentStep = step is >= 1 and <= 10 ? step.Value : 1;
        if (form.TryGetValue("step", out var stepField)
            && int.TryParse(stepField.ToString(), out var stepFromBody)
            && stepFromBody is >= 1 and <= 10)
        {
            currentStep = stepFromBody;
        }
        var advance = form.ContainsKey("onboarding-advance");
        var skipOptional = form.ContainsKey("onboarding-skip");
        var dreamUnknown = form.ContainsKey("onboarding-dream-unknown");

        if (string.IsNullOrWhiteSpace(obNav) && form.TryGetValue("obNav", out var navValues))
        {
            obNav = navValues.ToString();
        }

        if (!string.IsNullOrWhiteSpace(obNav) && obNav.Contains(',', StringComparison.Ordinal))
        {
            obNav = obNav.Split(',')[0].Trim();
        }

        if (!advance)
        {
            advance = string.Equals(obNav, "next", StringComparison.OrdinalIgnoreCase);
        }

        if (!skipOptional)
        {
            skipOptional = string.Equals(obNav, "skip", StringComparison.OrdinalIgnoreCase);
        }

        if (!dreamUnknown)
        {
            dreamUnknown = string.Equals(obNav, "dreamUnknown", StringComparison.OrdinalIgnoreCase);
        }

        var goBack = string.Equals(obNav, "back", StringComparison.OrdinalIgnoreCase);
        var persist = string.Equals(obNav, "save", StringComparison.OrdinalIgnoreCase);

        if (goBack)
        {
            if (currentStep is >= 7 and <= 10)
            {
                var q = OnboardingSsrMiniNavigation.ReadQuestionFromRequest(http);
                if (q > 1)
                {
                    return SeeOther(OnboardingSsrMiniNavigation.StepQuestionUrl(currentStep, q - 1));
                }
            }

            if (currentStep > 1)
            {
                var priorStep = currentStep - 1;
                try
                {
                    await OnboardingClientProgressSaver.SaveStickyAsync(api, priorStep, ct: cancellationToken);
                    api.InvalidateMeCache(JobsyApiClient.OnboardingCacheKey);
                }
                catch (Exception)
                {
                    // Best-effort; still honor back navigation.
                }

                return SeeOther(OnboardingRoutes.StepUrl(priorStep));
            }

            return SeeOther(OnboardingRoutes.StepUrl(1));
        }

        if (!string.IsNullOrWhiteSpace(obMiniPick) && currentStep is >= 7 and <= 10)
        {
            var q = OnboardingSsrMiniNavigation.ReadQuestionFromRequest(http);
            var pickBody = BuildMiniBlockBody(http, currentStep, consentRequested, obMiniPick, obPayload);
            var mini = await OnboardingSsrMiniStepLoader.LoadAsync(
                currentStep,
                api,
                featureFlags,
                culture,
                cancellationToken);
            var total = mini.Questions.Count;
            var lastQuestionInBlock = total > 0 && q >= total;
            var pickMerged = MergeNavFlags(
                pickBody,
                advance: lastQuestionInBlock,
                goBack: false,
                skipOptional: false);
            var (pickStatus, pickPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
                currentStep,
                pickMerged,
                api,
                geocoder,
                featureFlags,
                culture,
                cancellationToken);
            if (pickStatus is >= 400)
            {
                return ToRedirect(pickStatus, pickPayload, currentStep, false, false, culture);
            }

            if (lastQuestionInBlock)
            {
                return ToRedirect(pickStatus, pickPayload, currentStep, advance: true, goBack: false, culture);
            }

            if (total > 0 && q < total)
            {
                return SeeOther(OnboardingSsrMiniNavigation.StepQuestionUrl(currentStep, q + 1));
            }

            return SeeOther(OnboardingRoutes.StepUrl(currentStep));
        }

        if (!string.IsNullOrWhiteSpace(obDreamPick) && currentStep == 6)
        {
            dream = obDreamPick.Trim();
            persist = true;
            advance = false;
            goBack = false;
        }

        if (dreamUnknown)
        {
            advance = true;
            skipOptional = true;
        }

        if (dreamUnknown && currentStep == 6)
        {
            return await Step6DreamUnknownAsync(api, geocoder, featureFlags, culture, cancellationToken);
        }

        if (skipOptional)
        {
            advance = true;
        }

        if (!advance
            && !goBack
            && !persist
            && !dreamUnknown
            && currentStep == 6
            && string.IsNullOrWhiteSpace(obDreamPick))
        {
            var resolvedDream = ResolveDreamFromRequest(form, dream, obPayload);
            if (!string.IsNullOrWhiteSpace(resolvedDream))
            {
                dream = resolvedDream;
                advance = true;
            }
        }

        if (IsSilentNoop(http.Request.Form, advance, goBack, persist, skipOptional, dreamUnknown))
        {
            var noopAnchor = OnboardingSsrStepFormInteract.ScrollAnchorFor(currentStep, http.Request.Form)
                             ?? (currentStep == 2 ? "#ob-start" : null);
            return SeeOther(StepUrlWithFragment(currentStep, noopAnchor));
        }

        if (OnboardingSsrStepFormInteract.HasInteract(currentStep, http.Request.Form))
        {
            MeProfile profile;
            try
            {
                profile = await api.GetMyProfileAsync(cancellationToken) ?? new MeProfile();
            }
            catch (Exception)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Common.Error.TryAgain"]));
            }

            var draft = OnboardingProfileDraftHydrator.FromProfile(profile);
            if (!OnboardingSsrStepFormInteract.TryApply(
                    currentStep,
                    http.Request.Form,
                    draft,
                    culture,
                    out var interactError))
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Onboarding.NotSaved"]));
            }

            if (interactError is not null)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), interactError));
            }

            var interactBody = OnboardingSsrStepFormInteract.BuildPersistBody(currentStep, draft);
            var interactMerged = MergeNavFlags(interactBody, advance: false, goBack: false, skipOptional: false);
            var (interactStatus, interactPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
                currentStep,
                interactMerged,
                api,
                geocoder,
                featureFlags,
                culture,
                cancellationToken);
            var scrollAnchor = OnboardingSsrStepFormInteract.ScrollAnchorFor(currentStep, http.Request.Form);
            return ToRedirect(
                interactStatus,
                interactPayload,
                currentStep,
                advance: false,
                goBack: false,
                culture,
                scrollAnchor);
        }

        if (!advance && currentStep == 7 && form.ContainsKey("consentRequested"))
        {
            advance = true;
        }

        if (advance && currentStep == 1 && string.IsNullOrWhiteSpace(obPayload))
        {
            var step1Req = OnboardingSsrStepFormInteract.BuildStep1RequestFromForm(http.Request.Form, advance: true);
            var (step1Status, step1Payload) = await OnboardingClientStep1Saver.SaveAsync(
                step1Req,
                api,
                geocoder,
                culture,
                cancellationToken);
            return ToRedirect(step1Status, step1Payload, 1, advance: true, goBack: false, culture);
        }

        if (!advance && !goBack && !persist)
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Onboarding.NotSaved"]));
        }

        JsonElement body;
        if (currentStep == 6)
        {
            body = BuildStep6Body(dream, obPayload);
        }
        else if (currentStep is >= 7 and <= 10)
        {
            body = BuildMiniBlockBody(http, currentStep, consentRequested, obMiniPick, obPayload);
        }
        else if (string.IsNullOrWhiteSpace(obPayload) && currentStep is >= 2 and <= 4)
        {
            MeProfile profileFromStore;
            try
            {
                profileFromStore = await api.GetMyProfileAsync(cancellationToken) ?? new MeProfile();
            }
            catch (Exception)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Common.Error.TryAgain"]));
            }

            var draftFromStore = OnboardingProfileDraftHydrator.FromProfile(profileFromStore);
            if (OnboardingSsrStepFormInteract.TryApply(
                    currentStep,
                    http.Request.Form,
                    draftFromStore,
                    culture,
                    out var inlineError)
                && inlineError is not null)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), inlineError));
            }

            OnboardingSsrStepFormInteract.MergeNavigationFields(
                currentStep,
                http.Request.Form,
                draftFromStore,
                culture);
            body = OnboardingSsrStepFormInteract.BuildPersistBody(currentStep, draftFromStore);
        }
        else if (string.IsNullOrWhiteSpace(obPayload) && currentStep == 1)
        {
            var req = OnboardingSsrStepFormInteract.BuildStep1RequestFromForm(http.Request.Form, advance);
            var (step1Status, step1Payload) = await OnboardingClientStep1Saver.SaveAsync(
                req,
                api,
                geocoder,
                culture,
                cancellationToken);
            return ToRedirect(step1Status, step1Payload, currentStep, advance, goBack, culture);
        }
        else if (string.IsNullOrWhiteSpace(obPayload) && currentStep == 5)
        {
            MeProfile profileStep5;
            try
            {
                profileStep5 = await api.GetMyProfileAsync(cancellationToken) ?? new MeProfile();
            }
            catch (Exception)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Common.Error.TryAgain"]));
            }

            var draftStep5 = OnboardingProfileDraftHydrator.FromProfile(profileStep5);
            body = OnboardingSsrStepFormInteract.BuildPersistBody(5, draftStep5);
        }
        else if (string.IsNullOrWhiteSpace(obPayload))
        {
            return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Onboarding.NotSaved"]));
        }
        else
        {
            try
            {
                using var doc = JsonDocument.Parse(obPayload);
                body = doc.RootElement.Clone();
            }
            catch (JsonException)
            {
                return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Onboarding.NotSaved"]));
            }

            if (currentStep is >= 2 and <= 4)
            {
                MeProfile profileFromPayload;
                try
                {
                    profileFromPayload = await api.GetMyProfileAsync(cancellationToken) ?? new MeProfile();
                }
                catch (Exception)
                {
                    return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), culture["Common.Error.TryAgain"]));
                }

                var draftFromPayload = OnboardingProfileDraftHydrator.FromProfile(profileFromPayload);
                OnboardingClientStepBridge.Apply(currentStep, draftFromPayload, obPayload);
                OnboardingSsrStepFormInteract.MergeNavigationFields(
                    currentStep,
                    http.Request.Form,
                    draftFromPayload,
                    culture);
                body = OnboardingSsrStepFormInteract.BuildPersistBody(currentStep, draftFromPayload);
            }
        }

        if (dreamUnknown && currentStep == 6)
        {
            body = ForceEmptyDreamPayload(body);
        }

        var merged = MergeNavFlags(body, advance, goBack, skipOptional);

        if (currentStep == 1)
        {
            var req = JsonSerializer.Deserialize<OnboardingClientStep1Request>(merged.GetRawText(), Json)
                ?? new OnboardingClientStep1Request();
            req.Advance = advance;
            var (status, payload) = await OnboardingClientStep1Saver.SaveAsync(req, api, geocoder, culture, cancellationToken);
            return ToRedirect(status, payload, currentStep, advance, goBack, culture);
        }

        var (stepStatus, stepPayload) = await OnboardingClientStepBffSaver.SaveStepAsync(
            currentStep,
            merged,
            api,
            geocoder,
            featureFlags,
            culture,
            cancellationToken);
        return ToRedirect(stepStatus, stepPayload, currentStep, advance, goBack, culture);
    }

    private static JsonElement BuildMiniBlockBody(
        HttpContext http,
        int step,
        string? consentRequested,
        string? obMiniPick,
        string? obPayload)
    {
        var answers = ReadMiniAnswersFromForm(http.Request.Form);
        if (!string.IsNullOrWhiteSpace(obMiniPick))
        {
            var parts = obMiniPick.Split(':', 2);
            if (parts.Length == 2
                && int.TryParse(parts[0], out var qid)
                && int.TryParse(parts[1], out var score)
                && AssessmentModuleCatalog.IsPossibleAnswer(score))
            {
                answers[qid] = score;
            }
        }

        if (answers.Count == 0 && !string.IsNullOrWhiteSpace(obPayload))
        {
            try
            {
                using var doc = JsonDocument.Parse(obPayload);
                foreach (var pair in OnboardingClientStepBridge.ParseMiniAnswers(doc.RootElement.GetRawText()))
                {
                    answers[pair.Key] = pair.Value;
                }

                if (doc.RootElement.TryGetProperty("consentRequested", out var consentProp)
                    && (consentProp.ValueKind == JsonValueKind.True || consentProp.ValueKind == JsonValueKind.False))
                {
                    consentRequested = consentProp.GetBoolean() ? "true" : "false";
                }
            }
            catch (JsonException)
            {
                // fall through
            }
        }

        var consent = step == 7
                      && (string.Equals(consentRequested, "true", StringComparison.OrdinalIgnoreCase)
                          || string.Equals(consentRequested, "on", StringComparison.OrdinalIgnoreCase));

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            if (step == 7)
            {
                writer.WriteBoolean("consentRequested", consent);
            }

            writer.WriteStartObject("answers");
            foreach (var (id, value) in answers.OrderBy(static p => p.Key))
            {
                writer.WriteNumber(id.ToString(), value);
            }

            writer.WriteEndObject();
            writer.WriteEndObject();
        }

        stream.Position = 0;
        using var outDoc = JsonDocument.Parse(stream);
        return outDoc.RootElement.Clone();
    }

    private static Dictionary<int, int> ReadMiniAnswersFromForm(IFormCollection form)
    {
        var answers = new Dictionary<int, int>();
        foreach (var key in form.Keys)
        {
            if (string.IsNullOrEmpty(key)
                || !key.StartsWith("miniAnswers[", StringComparison.Ordinal)
                || !key.EndsWith(']'))
            {
                continue;
            }

            var idText = key["miniAnswers[".Length..^1];
            if (!int.TryParse(idText, out var qid))
            {
                continue;
            }

            var raw = form[key].ToString();
            if (int.TryParse(raw, out var score) && AssessmentModuleCatalog.IsPossibleAnswer(score))
            {
                answers[qid] = score;
            }
        }

        return answers;
    }

    private static string? ResolveDreamFromRequest(IFormCollection? form, string? dream, string? obPayload)
    {
        var trimmed = dream?.Trim() ?? "";
        if (string.IsNullOrEmpty(trimmed) && form is not null && form.TryGetValue("dream", out var dreamValues))
        {
            trimmed = dreamValues.ToString().Trim();
        }

        if (string.IsNullOrEmpty(trimmed) && !string.IsNullOrWhiteSpace(obPayload))
        {
            try
            {
                using var doc = JsonDocument.Parse(obPayload);
                var root = doc.RootElement;
                if (root.TryGetProperty("dream", out var d) && d.ValueKind == JsonValueKind.String)
                {
                    trimmed = d.GetString()?.Trim() ?? "";
                }

                if (string.IsNullOrEmpty(trimmed)
                    && root.TryGetProperty("dreamSearch", out var ds)
                    && ds.ValueKind == JsonValueKind.String)
                {
                    trimmed = ds.GetString()?.Trim() ?? "";
                }
            }
            catch (JsonException)
            {
                // fall through
            }
        }

        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static JsonElement BuildStep6Body(string? dream, string? obPayload)
    {
        var trimmed = ResolveDreamFromRequest(null, dream, obPayload) ?? "";

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("dream", trimmed);
            writer.WriteString("dreamSearch", trimmed);
            writer.WriteEndObject();
        }

        stream.Position = 0;
        using var outDoc = JsonDocument.Parse(stream);
        return outDoc.RootElement.Clone();
    }

    private static JsonElement ForceEmptyDreamPayload(JsonElement body)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            var wroteDream = false;
            var wroteSearch = false;
            foreach (var prop in body.EnumerateObject())
            {
                if (prop.NameEquals("dream"))
                {
                    writer.WriteString("dream", "");
                    wroteDream = true;
                    continue;
                }

                if (prop.NameEquals("dreamSearch"))
                {
                    writer.WriteString("dreamSearch", "");
                    wroteSearch = true;
                    continue;
                }

                writer.WritePropertyName(prop.Name);
                prop.Value.WriteTo(writer);
            }

            if (!wroteDream)
            {
                writer.WriteString("dream", "");
            }

            if (!wroteSearch)
            {
                writer.WriteString("dreamSearch", "");
            }

            writer.WriteEndObject();
        }

        stream.Position = 0;
        using var doc = JsonDocument.Parse(stream);
        return doc.RootElement.Clone();
    }

    private static JsonElement MergeNavFlags(JsonElement body, bool advance, bool goBack, bool skipOptional)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            foreach (var prop in body.EnumerateObject())
            {
                writer.WritePropertyName(prop.Name);
                prop.Value.WriteTo(writer);
            }

            writer.WriteBoolean("advance", advance);
            writer.WriteBoolean("back", goBack);
            writer.WriteBoolean("skipOptional", skipOptional);
            writer.WriteEndObject();
        }

        stream.Position = 0;
        using var doc = JsonDocument.Parse(stream);
        return doc.RootElement.Clone();
    }

    private static RedirectHttpResult ToRedirect(
        int status,
        object payload,
        int currentStep,
        bool advance,
        bool goBack,
        CultureState culture,
        string? scrollAnchor = null)
    {
        if (status is >= 400)
        {
            var message = ReadJsonString(payload, "message") ?? culture["Onboarding.NotSaved"];
            return SeeOther(WithError(OnboardingRoutes.StepUrl(currentStep), message));
        }

        var redirectUrl = ReadJsonString(payload, "redirectUrl");
        if (!string.IsNullOrWhiteSpace(redirectUrl))
        {
            return SeeOther(redirectUrl);
        }

        if (goBack && currentStep > 1)
        {
            return SeeOther(OnboardingRoutes.StepUrl(currentStep - 1));
        }

        if (advance)
        {
            return SeeOther(OnboardingRoutes.StepUrl(currentStep + 1));
        }

        return SeeOther(StepUrlWithFragment(currentStep, scrollAnchor));
    }

    private static bool IsSilentNoop(
        IFormCollection form,
        bool advance,
        bool goBack,
        bool persist,
        bool skipOptional,
        bool dreamUnknown)
    {
        if (advance
            || goBack
            || persist
            || skipOptional
            || dreamUnknown
            || form.ContainsKey("onboarding-advance")
            || form.ContainsKey("onboarding-skip")
            || form.ContainsKey("onboarding-dream-unknown"))
        {
            return false;
        }

        return form.TryGetValue("obAction", out var action)
               && string.Equals(action.ToString(), "noop", StringComparison.OrdinalIgnoreCase);
    }

    private static string StepUrlWithFragment(int step, string? fragment)
    {
        var url = OnboardingRoutes.StepUrl(step);
        if (string.IsNullOrWhiteSpace(fragment))
        {
            return url;
        }

        return fragment.StartsWith('#') ? url + fragment : url + "#" + fragment;
    }

    private static RedirectHttpResult SeeOther(string url)
        => TypedResults.Redirect(url, permanent: false, preserveMethod: false);

    private static string? ReadJsonString(object payload, string property)
    {
        var json = JsonSerializer.Serialize(payload, Json);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty(property, out var prop) ? prop.GetString() : null;
    }

    private static string WithError(string url, string message)
    {
        var sep = url.Contains('?', StringComparison.Ordinal) ? "&" : "?";
        return url + sep + "obError=" + Uri.EscapeDataString(message);
    }
}
