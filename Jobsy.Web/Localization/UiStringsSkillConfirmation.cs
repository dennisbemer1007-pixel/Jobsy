namespace Jobsy.Web.Localization;

internal static class UiStringsSkillConfirmation
{
    public static void MergeAll(
        IDictionary<string, string> nl,
        IDictionary<string, string> en,
        IDictionary<string, string> pl,
        IDictionary<string, string> ro,
        IDictionary<string, string> ar)
    {
        void Add(string key, string n, string e)
        {
            nl[key] = n;
            en[key] = e;
            pl[key] = e;
            ro[key] = e;
            ar[key] = e;
        }

        Add("Passport.Tab.Skills", "Vaardigheden", "Skills");
        Add("SkillConf.Passport.Lead",
            "Bij elke vaardigheid zie je waar die vandaan komt. Je kunt iemand vragen om te bevestigen.",
            "For each skill you see where it comes from. You can ask someone to confirm it.");
        Add("SkillConf.Passport.Legend.Title", "Waar komt een vaardigheid vandaan?", "Where does a skill come from?");
        Add("SkillConf.Passport.Legend.Self", "Jij hebt dit zelf ingevuld.", "You entered this yourself.");
        Add("SkillConf.Passport.Legend.Test", "Je deed hiervoor een test in Lobsy.", "You took a Lobsy test for this.");
        Add("SkillConf.Passport.Legend.Confirmed",
            "Iemand die jou kent heeft dit bevestigd. Je ziet de rol.",
            "Someone who knows you confirmed this. You see their role.");
        Add("SkillConf.Passport.Pill.self", "Zelf ingevuld", "Self-entered");
        Add("SkillConf.Passport.Pill.test", "Getest in Lobsy · {0}", "Tested in Lobsy · {0}");
        Add("SkillConf.Passport.Pill.ok", "Bevestigd", "Confirmed");
        Add("SkillConf.Passport.Pill.TestName", "Getest in Lobsy · {0}", "Tested in Lobsy · {0}");
        Add("SkillConf.Passport.ValidLine", "{0} · Geldig tot {1}", "{0} · Valid until {1}");
        Add("SkillConf.Passport.OnlyYou", "Alleen jij ziet dit", "Only you see this");
        Add("SkillConf.Passport.CtaLead",
            "Ken je iemand die heeft gezien wat jij kunt?",
            "Do you know someone who has seen what you can do?");
        Add("SkillConf.Passport.Cta", "Vraag iemand om te bevestigen", "Ask someone to confirm");
        Add("SkillConf.Passport.ExportBadge", "Exporteer als digitaal bewijs (Open Badge)", "Export as digital proof (Open Badge)");
        Add("SkillConf.Passport.Soon", "Binnenkort", "Coming soon");
        Add("SkillConf.Wait.Title", "{0} heeft nog niet geantwoord", "{0} has not answered yet");
        Add("SkillConf.Wait.Closes", "Het verzoek sluit op {0}.", "The request closes on {0}.");
        Add("SkillConf.Wait.AskOther", "Vraag iemand anders", "Ask someone else");
        Add("SkillConf.Ask.Title", "Vraag iemand om te bevestigen", "Ask someone to confirm");
        Add("SkillConf.Ask.WorkEmailNote", "Een werkmail van school of werk mag.", "A work or school email is fine.");
        Add("SkillConf.Ask.RoleLabel", "Hoe ken je deze persoon?", "How do you know this person?");
        Add("SkillConf.Ask.ConsentSend",
            "Ik ga akkoord met het versturen van dit verzoek. {0} ziet alleen mijn naam en de vaardigheden die ik kies.",
            "I agree to send this request. {0} only sees my name and the skills I pick.");
        Add("SkillConf.Ask.ConsentProfile",
            "Ik ga akkoord dat zijn/haar antwoord op mijn profiel in Lobsy kan komen, als hij/zij iets bevestigt. Ik bepaal later zelf of werkgevers dit zien.",
            "I agree their answer may appear on my Lobsy profile if they confirm something. I decide later whether employers see it.");
        Add("SkillConf.Public.Truth", "Ik bevestig dit naar waarheid.", "I confirm this truthfully.");
        Add("SkillConf.Public.Processing",
            "Ik ga akkoord dat Lobsy mijn naam, rol en antwoord bewaart voor het paspoort van {0}.",
            "I agree that Lobsy stores my name, role and answer for {0}'s passport.");
        Add("SkillConf.Partner.Title", "Bewezen vaardigheden", "Proven skills");
        Add("SkillConf.Partner.Note", "Je ziet alleen bevestigingen met ‘ja’.", "You only see confirmations with ‘yes’.");
        Add("SkillConf.Passport.Pill.wait", "Wacht op bevestiging", "Awaiting confirmation");
        Add("SkillConf.Passport.ManageLink", "Open vaardigheden", "Open skills");
        Add("SkillConf.Status.Title", "{0} heeft nog niet geantwoord", "{0} has not answered yet");
        Add("SkillConf.Status.Lead",
            "Je hebt {0} ({1}) op {2} gevraagd om {3} vaardigheden te bevestigen. Het verzoek sluit op {4}. Je kunt ook iemand anders vragen.",
            "You asked {0} ({1}) on {2} to confirm {3} skills. The request closes on {4}. You can ask someone else too.");
        Add("SkillConf.Status.Timeline.Sent", "Verzoek verstuurd", "Request sent");
        Add("SkillConf.Status.Timeline.Reminder1", "Herinnering 1 verstuurd", "Reminder 1 sent");
        Add("SkillConf.Status.Timeline.Reminder2", "Herinnering 2 verstuurd", "Reminder 2 sent");
        Add("SkillConf.Status.Timeline.Reminder3", "Herinnering 3 verstuurd", "Reminder 3 sent");
        Add("SkillConf.Status.Timeline.Reminder4", "Laatste herinnering", "Final reminder");
        Add("SkillConf.Status.Timeline.NextReminder", "Volgende herinnering", "Next reminder");
        Add("SkillConf.Status.Timeline.Close", "Verzoek sluit", "Request closes");
        Add("SkillConf.Actions.Renew", "Vernieuw", "Renew");
        Add("SkillConf.Actions.Hide", "Verberg voor werkgevers", "Hide from employers");
        Add("SkillConf.Actions.Show", "Toon voor werkgevers", "Show to employers");
        Add("SkillConf.Actions.Revoke", "Verzoek intrekken", "Withdraw request");
        Add("SkillConf.Actions.HiddenHint", "Alleen jij ziet dit", "Only you see this");
        Add("SkillConf.Ask.SentBanner", "Verzoek verstuurd", "Request sent");
        Add("AdminSettings.SkillConfirmationEnabled.Title", "Bewezen vaardigheden", "Proven skills");
        Add("AdminSettings.SkillConfirmationEnabled.Desc",
            "Uit = geen vaardigheden-tab, geen mails en geen bevestigingspagina.",
            "Off = no skills tab, no mails and no confirmation page.");
    }
}
