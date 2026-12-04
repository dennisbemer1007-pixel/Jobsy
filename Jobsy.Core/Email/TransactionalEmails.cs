using System.Threading;
using Jobsy.Core.Email.Localization;
using Jobsy.Core.Email.Model;
using Jobsy.Core.Privacy;
using Jobsy.Core.Reminders;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Email;

public sealed record EmailTemplateInfo(
    string Key,
    string Title,
    string Audience,
    string Description,
    string Category,
    bool RequiresEmployers = false);

/// <summary>
/// Canonical composers for every transactional Lobsy mail.
/// </summary>
public static partial class TransactionalEmails
{
    public const string SampleOtp = "123456";
    public const string SampleSetPasswordPath = "/account/wachtwoord-instellen?t=voorbeeld";
    public const string SampleRevealPath = "/koppeling/sleutel?t=voorbeeld";

    public static IReadOnlyList<EmailTemplateInfo> Templates { get; } =
        EmailTemplateRegistry.All
            .Select(d => new EmailTemplateInfo(
                d.Key, d.Title, d.Audience, d.Description, d.Category, d.RequiresEmployers))
            .ToList();

    public static bool TryGet(string? key, out EmailTemplateInfo info)
    {
        info = Templates.FirstOrDefault(t =>
            string.Equals(t.Key, key, StringComparison.OrdinalIgnoreCase))!;
        return info is not null;
    }

    private static EmailLinks Links(string? baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new ArgumentException("Public web base URL is required for email links.", nameof(baseUrl));
        }

        return EmailLinks.For(baseUrl);
    }

    private static EmailBrand Brand(string? baseUrl)
        => EmailBrand.ForBaseUrl(JobsyPublicUrl.NormalizeOrigin(
            string.IsNullOrWhiteSpace(baseUrl)
                ? throw new ArgumentException("Public web base URL is required.", nameof(baseUrl))
                : baseUrl));

    private static readonly AsyncLocal<EmailRenderMode> RenderModeOverride = new();

    /// <summary>Temporarily force preview render mode (admin dark preview).</summary>
    public static IDisposable UseRenderMode(EmailRenderMode mode)
    {
        var previous = RenderModeOverride.Value;
        RenderModeOverride.Value = mode;
        return new RenderModeScope(() => RenderModeOverride.Value = previous);
    }

    private sealed class RenderModeScope(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }

    private static ComposedEmail Finish(EmailDocument doc, string? baseUrl)
        => ComposedEmail.Render(doc, Brand(baseUrl), mode: RenderModeOverride.Value);

    private static EmailDocument Doc(
        string key,
        string subject,
        string preheader,
        string heading,
        IReadOnlyList<EmailBlock> blocks,
        EmailCta? cta = null,
        string? greeting = null,
        EmailEyebrow? eyebrow = null,
        bool showMascot = false,
        string? signOff = null,
        EmailCulture? culture = null,
        string? reasonText = null)
    {
        var c = culture ?? EmailCulture.Nl;
        var def = EmailTemplateRegistry.GetRequired(key);
        return new EmailDocument(
            TemplateKey: key,
            Kind: def.Kind,
            Culture: c,
            Subject: subject,
            Preheader: preheader,
            Heading: heading,
            Blocks: blocks,
            ReasonText: reasonText ?? EmailStrings.Reason(c, def.ReasonKey),
            SignOff: signOff ?? EmailStrings.Get(c, "Email.Common.SignOff"),
            Eyebrow: eyebrow,
            Greeting: greeting,
            Cta: def.Kind == EmailKind.Security ? null : cta,
            ShowMascot: showMascot && def.GoodNews,
            AccountBecause: AccountBecauseLine(c, def));
    }

    /// <summary>
    /// Account holders get one plain line on essential mail. Parents, referees and
    /// people who only asked for a code do not have an account, so they keep their own reason.
    /// </summary>
    private static string? AccountBecauseLine(EmailCulture culture, EmailTemplateDefinition def)
    {
        if (def.Kind == EmailKind.Optional)
        {
            return null;
        }

        if (def.ReasonKey is "ParentAsked" or "ReferenceAsked" or "ApplyCode" or "Reported")
        {
            return null;
        }

        return EmailStrings.Get(culture, "Email.Common.AccountBecause");
    }

    private static string S(EmailCulture c, string key) => EmailStrings.Get(c, key);
    private static string Sf(EmailCulture c, string key, params object[] args) => EmailStrings.FormatRaw(c, key, args);
    private static EmailText T(EmailCulture c, string key, params EmailArg[] args) => EmailStrings.Format(c, key, args);
    private static string GreetCandidate(EmailCulture c, string? name)
    {
        var first = NameParts.FirstName(name);
        return string.IsNullOrWhiteSpace(first)
            ? S(c, "Email.Common.GreetingCandidateFallback")
            : Sf(c, "Email.Common.GreetingCandidate", EmailBidi.Isolate(c, first));
    }

    private static string GreetOther(EmailCulture c, string? name)
    {
        var first = NameParts.FirstName(name);
        return string.IsNullOrWhiteSpace(first)
            ? S(c, "Email.Common.GreetingOtherFallback")
            : Sf(c, "Email.Common.GreetingOther", EmailBidi.Isolate(c, first));
    }

    private static EmailText Plain(string text) => EmailText.Plain(text);
    private static ParagraphBlock P(string text) => new(Plain(text));
    private static ParagraphBlock P(EmailText text) => new(text);
    private static NoteBlock N(string text, EmailLink? link = null) => new(Plain(text), link);
    private static NoteBlock N(EmailText text, EmailLink? link = null) => new(text, link);
    private static FactsBlock F(IEnumerable<(string Label, string Value)> rows, EmailTone tone = EmailTone.Sky)
        => new(rows.Select(r => (r.Label, Plain(r.Value))).ToList(), tone);
    private static CodeBlock C(string digits, string validity) => new(digits, validity);
    private static EmailCta Button(string label, string url) => new(label, url);

    public static ComposedEmail Compose(string key, EmailSampleContext ctx, EmailCulture? culture = null)
    {
        if (!TryGet(key, out _))
            throw new ArgumentException($"Onbekend mailtype: {key}");

        var c = culture ?? EmailCulture.Nl;
        var links = Links(ctx.PublicWebBaseUrl);
        return key.ToLowerInvariant() switch
        {
            "mailtest" => MailTest(ctx.PublicWebBaseUrl, "acceptatie", "Resend", DateTime.UtcNow, c),
            "applicationconfirmation" => ApplicationConfirmation(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, c),
            "applicationverificationcode" => ApplicationVerificationCode(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.VacancyId, ctx.OtpCode, c),
            "applicationcvviewed" => ApplicationCvViewed(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, ctx.ApplicationId, c),
            "applicationmutualyes" => ApplicationMutualYes(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, ctx.ApplicationId, c),
            "employerreactionaccepted" => EmployerReactionAccepted(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, c),
            "employerreactionrejected" => EmployerReactionRejected(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, c),
            "employercontacting" => EmployerContacting(ctx.PublicWebBaseUrl, ctx.VacancyTitle, ctx.RecipientName, ctx.CompanyName, c),
            "applicationhired" => ApplicationHired(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, ctx.ApplicationId, links.WithdrawOthers(ctx.ApplicationId), c),
            "applicationfilledelsewhere" => ApplicationFilledElsewhere(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, c),
            "employernewapplication" => EmployerNewApplication(
                ctx.PublicWebBaseUrl, ctx.VacancyTitle, ctx.RecipientName, ctx.CompanyName, ctx.ApplicationId,
                DateTime.UtcNow, 86, ctx.CompanyName, c),
            "candidatewithdrawn" => CandidateWithdrawn(ctx.PublicWebBaseUrl, ctx.VacancyTitle, culture: c),
            "candidatewithdrawnotherjob" => CandidateWithdrawnOtherJob(ctx.PublicWebBaseUrl, ctx.VacancyTitle, culture: c),
            "pushbom" => PushBom(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName, ctx.VacancyId, ctx.LocationLabel, ctx.DistanceKm, ctx.TravelMinutes, ctx.HourlyWage, "Uurloon", links.SetUnavailable, c),
            "pendingapproval" => PendingApproval(ctx.PublicWebBaseUrl, ctx.VacancyTitle, ctx.CompanyName, culture: c),
            "vacancyengagementreminder" => VacancyEngagementReminder(
                ctx.PublicWebBaseUrl, ctx.VacancyTitle, ctx.VacancyId, 42, 18, 3, 5, 2,
                VacancyEngagementReminderRules.BuildHeuristicTipKind(42, 18, 3, 5, 2), ctx.CompanyName, ctx.RecipientName, c),
            "draftvacancycleanupwarning" => DraftVacancyCleanupWarning(
                ctx.PublicWebBaseUrl, ctx.VacancyTitle, ctx.CompanyName, ctx.VacancyId,
                new DateTime(2026, 10, 7, 12, 0, 0, DateTimeKind.Utc), culture: c),
            "companyreengagement" => CompanyReEngagement(ctx.PublicWebBaseUrl, ctx.CompanyName, culture: c),
            "registrationactivation" => RegistrationActivation(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.EstablishmentName, ctx.OtpCode, c),
            "registrationcredentials" => RegistrationCredentials(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.EstablishmentName, ctx.ContactEmail, ctx.SetPasswordUrl, c),
            "companyverificationreminder" => CompanyVerificationReminder(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, 7, null, c),
            "companyverified" => CompanyVerified(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, true, [ctx.VacancyTitle], c),
            "companybusinessemailverification" => CompanyBusinessEmailVerification(ctx.CompanyName, ctx.OtpCode, ctx.PublicWebBaseUrl, c),
            "companyverificationrejected" => CompanyVerificationRejected(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, ctx.RoleLabel, c),
            "engagementclaimremoved" => EngagementClaimRemoved(ctx.PublicWebBaseUrl, ctx.CompanyName, "duurzaamheid", ctx.RoleLabel, c),
            "companyunverifieddeleted" => CompanyUnverifiedDeleted(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, c),
            "takeoveremailverification" => TakeoverEmailVerification(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, ctx.OtpCode, c),
            "takeoverrequest" => TakeoverRequest(
                ctx.PublicWebBaseUrl, ctx.CompanyName, ctx.KvkEstablishmentId, ctx.RecipientName, ctx.ContactEmail,
                DateTime.UtcNow, c),
            "takeoversubmitted" => TakeoverSubmitted(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, culture: c),
            "takeoverapproved" => TakeoverApproved(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, ctx.ContactEmail, ctx.SetPasswordUrl, true, c),
            "takeoverrejected" => TakeoverRejected(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, c),
            "userinvite" => UserInvite(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.RoleLabel, ctx.ContactEmail, ctx.SetPasswordUrl, false,
                "Joris", ctx.CompanyName, new DateTime(2026, 10, 7, 0, 0, 0, DateTimeKind.Utc), c),
            "salesmanagerinvite" => SalesManagerInvite(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.ContactEmail, null, c),
            "ambassadeurinvite" => AmbassadeurInvite(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.ContactEmail, null, c),
            "companyapikeycredentials" => CompanyApiKeyCredentials(ctx.PublicWebBaseUrl, ctx.CompanyName, ctx.ApiBaseUrl, ctx.SampleRevealUrl, new DateTime(2026, 10, 3, 14, 0, 0, DateTimeKind.Utc), c),
            "accountunsubscribeverification" => AccountUnsubscribeVerification(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.OtpCode, 10, c),
            "mfaresetbyadmin" => MfaResetByAdmin(ctx.PublicWebBaseUrl, ctx.RecipientName, c),
            "emailsignupcode" => EmailSignUpCode(ctx.PublicWebBaseUrl, ctx.OtpCode, c.Language),
            "emailsignincode" => EmailSignInCode(ctx.PublicWebBaseUrl, ctx.OtpCode, c.Language),
            "emailcodeusepassword" => EmailCodeUsePassword(ctx.PublicWebBaseUrl, c.Language),
            "parentalconsent" => ParentalConsent(ctx.PublicWebBaseUrl, "Sanne", links.ParentalConsent("voorbeeld"), new DateTime(2026, 10, 7, 12, 0, 0, DateTimeKind.Utc), c),
            "supportaccessrequested" => SupportAccessRequested(ctx.PublicWebBaseUrl, "Admin Demo", "Voorbeeldreden", new DateTime(2026, 9, 30, 18, 0, 0, DateTimeKind.Utc), "Persoonsgegevens", c),
            "systemadminlogin" => SystemAdminLogin(
                ctx.PublicWebBaseUrl,
                new DateTime(2026, 10, 11, 8, 0, 0, DateTimeKind.Utc),
                "password",
                "203.0.113.10",
                c),
            "accountlockout" => AccountLockout(
                ctx.PublicWebBaseUrl, 5, new DateTime(2026, 10, 2, 11, 5, 0, DateTimeKind.Utc), TimeSpan.FromMinutes(15), c),
            "mfalockout" => MfaLockout(ctx.PublicWebBaseUrl, c),
            "recoverycodeused" => RecoveryCodeUsed(ctx.PublicWebBaseUrl, 9, c),
            "recoverycodesregenerated" => RecoveryCodesRegenerated(ctx.PublicWebBaseUrl, c),
            "passwordreset" => PasswordReset(ctx.PublicWebBaseUrl, "voorbeeld-token", c),
            "passwordresetexternalonly" => PasswordResetExternalOnly(ctx.PublicWebBaseUrl, "Microsoft", c),
            "passwordchanged" => PasswordChanged(ctx.PublicWebBaseUrl, new DateTime(2026, 9, 30, 19, 3, 0, DateTimeKind.Utc), c),
            "accessrequestemailverification" => AccessRequestEmailVerification(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, ctx.OtpCode, c),
            "accessrequestsubmitted" => AccessRequestSubmitted(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, c),
            "accessrequesttomanager" => AccessRequestToManager(ctx.PublicWebBaseUrl, ctx.CompanyName, ctx.RecipientName, ctx.RoleLabel, ctx.ContactEmail, ctx.RoleLabel, c),
            "accessrequestreminder" => AccessRequestReminder(ctx.PublicWebBaseUrl, ctx.CompanyName, ctx.RecipientName, c),
            "accessrequestrejected" => AccessRequestRejected(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, "Niet goedgekeurd", c),
            "accessrequestexpired" => AccessRequestExpired(ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, c),
            "ownershiptransfermanagersnotify" => OwnershipTransferManagersNotify(ctx.PublicWebBaseUrl, ctx.CompanyName, c),
            "intermediaryclientselfmanaged" => IntermediaryClientSelfManaged(ctx.PublicWebBaseUrl, ctx.CompanyName, c),
            "deep_test_receipt" => DeepTestReceipt(
                ctx.PublicWebBaseUrl, ctx.RecipientName, "Competenties", 2.99m, new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc),
                "LOB-KT-2026-0001", "competence", c, Jobsy.Core.Legal.LegalDocumentVersions.Terms.Version),
            "reportreceived" => ReportReceived(
                ctx.PublicWebBaseUrl, ctx.VacancyTitle, "Klopt niet / nep", new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc), c),
            "reportdecided" => ReportDecided(
                ctx.PublicWebBaseUrl, ctx.VacancyTitle, "Weggehaald", "De tekst vraagt om gegevens die niet mogen.",
                new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc), c),
            "partnerconsentreconfirmreminder" => PartnerConsentReconfirmReminder(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, c),
            "referenceconfirmation" => ReferenceConfirmationRequest(
                ctx.PublicWebBaseUrl, "Jan de Vries", ctx.RecipientName, ctx.CompanyName, "vakkenvuller", links.ReferenceConfirmation("voorbeeld"), c),
            "workexperiencereference" => WorkExperienceReferenceRequest(
                ctx.PublicWebBaseUrl, ctx.RecipientName, "Jan de Vries", ctx.CompanyName, "vakkenvuller",
                links.WorkExperienceReference("voorbeeld"), c),
            "workexperiencereferencereminder" => WorkExperienceReferenceReminder(
                ctx.PublicWebBaseUrl, ctx.RecipientName, "Jan de Vries", ctx.CompanyName,
                links.WorkExperienceReference("voorbeeld"), c),
            "contentremoved" => ContentRemoved(
                ctx.PublicWebBaseUrl, ctx.CompanyName, ctx.VacancyTitle, "Weggehaald",
                "De tekst vraagt om gegevens die niet mogen.", new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc), c),
            "comebackreminder" => ComebackReminder(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ComebackReminderKinds.LookAgain, c),
            "comebackremindertests" => ComebackReminder(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ComebackReminderKinds.BasicTests, c, "ComebackReminderTests"),
            "externalvacancyapplication" => ExternalVacancyApplication(
                ctx.PublicWebBaseUrl,
                ctx.RecipientName,
                ctx.VacancyTitle,
                ctx.CompanyName,
                "Ik werk graag met mijn handen en ben altijd op tijd.",
                [("Rijbewijs B", "Ja"), ("Direct beschikbaar", "Ja")],
                links.Absolute("/register/externe-sollicitatie?token=voorbeeld"),
                links.Absolute("/api/public/external-vacancy/unsubscribe?token=voorbeeld"),
                culture: c),
            "proactivematchsuggestion" => ProactiveMatchSuggestion(
                ctx.VacancyTitle,
                ctx.CompanyName,
                "Past bij je profiel en voorkeuren.",
                87,
                c,
                ctx.PublicWebBaseUrl),
            "kandidatenkaartinvitebundled" => KandidatenkaartInviteBundled(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.CompanyName, ctx.VacancyTitle, 82,
                Links(ctx.PublicWebBaseUrl).Absolute("/vacatures/voorbeeld"), c),
            "kandidatenkaartinvitereminder" => KandidatenkaartInviteReminder(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName,
                Links(ctx.PublicWebBaseUrl).Absolute("/vacatures/voorbeeld"), c),
            "kandidatenkaartinactivitycheck" => KandidatenkaartInactivityCheck(
                ctx.PublicWebBaseUrl, ctx.RecipientName,
                Links(ctx.PublicWebBaseUrl).Absolute("/candidate/settings/kandidatenkaart"), c),
            "kandidatenkaartmissedout" => KandidatenkaartMissedOut(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName,
                [(ctx.VacancyTitle, ctx.CompanyName)], Links(ctx.PublicWebBaseUrl).Absolute("/"), c),
            "kandidatenkaartinvitewithdrawn" => KandidatenkaartInviteWithdrawn(
                ctx.PublicWebBaseUrl, ctx.RecipientName, ctx.VacancyTitle, ctx.CompanyName,
                Links(ctx.PublicWebBaseUrl).Absolute("/"), c),
            "applicationstatusalert" => ApplicationStatusAlert(
                ctx.PublicWebBaseUrl,
                ctx.RecipientName,
                "Status update",
                "Je sollicitatie heeft een nieuwe status.",
                "/candidate/applications/voorbeeld",
                c),
            "skillconfirmation" => SkillConfirmationRequest(
                ctx.PublicWebBaseUrl,
                ctx.RecipientName,
                "Jan de Vries",
                ["Klanten helpen", "Op tijd komen"],
                links.SkillConfirmation(new string('a', 64)),
                new DateTime(2027, 1, 19, 23, 59, 0, DateTimeKind.Utc),
                c),
            "skillconfirmationreminder" => SkillConfirmationReminder(
                ctx.PublicWebBaseUrl,
                ctx.RecipientName,
                "Jan de Vries",
                ["Klanten helpen", "Op tijd komen"],
                links.SkillConfirmation(new string('b', 64)),
                new DateTime(2027, 1, 19, 23, 59, 0, DateTimeKind.Utc),
                c),
            _ => throw new ArgumentException($"Onbekend mailtype: {key}")
        };
    }

    /// <summary>Build a one-off notice mail (sales/scholen) through the shared renderer.</summary>
    public static ComposedEmail AdHoc(
        string key,
        string category,
        EmailKind kind,
        string? baseUrl,
        string subject,
        string preheader,
        string heading,
        IReadOnlyList<EmailBlock> blocks,
        EmailCta? cta = null,
        string? greeting = null,
        string? reasonText = null,
        string? signOff = null,
        EmailCulture? culture = null)
    {
        var c = culture ?? EmailCulture.Nl;
        var doc = new EmailDocument(
            TemplateKey: key,
            Kind: kind,
            Culture: c,
            Subject: subject,
            Preheader: preheader,
            Heading: heading,
            Blocks: blocks,
            ReasonText: reasonText ?? EmailStrings.Get(c, "Email.Reason.Fallback"),
            SignOff: signOff ?? EmailStrings.Get(c, "Email.Common.SignOff"),
            Greeting: greeting,
            Cta: kind == EmailKind.Security ? null : cta,
            ShowMascot: false,
            AccountBecause: kind == EmailKind.Optional
                ? null
                : EmailStrings.Get(c, "Email.Common.AccountBecause"));
        return ComposedEmail.Render(doc, Brand(baseUrl), category);
    }

}
