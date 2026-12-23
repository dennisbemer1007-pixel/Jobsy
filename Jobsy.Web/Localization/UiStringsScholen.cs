using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;

namespace Jobsy.Web.Localization;

/// <summary>
/// Dutch-only Scholen UI strings (D12). Other languages fall back to nl via <see cref="UiStrings.Get"/>.
/// Prefixes School. / Leraar. / Leerling. / AdminScholen. are exempt from localization parity.
/// </summary>
public static class UiStringsScholen
{
    public static void MergeNl(Dictionary<string, string> nl)
    {
        // —— School shell ——
        nl["School.LoadFailed"] = "De schoolpagina kon niet geladen worden. Probeer het opnieuw.";
        nl["Leraar.LoadFailed"] = "De klasgegevens konden niet geladen worden. Probeer het opnieuw.";
        nl["Leerling.Login.NoOpenSchool"] = "Je leraar zet de test open. Daarna kun je hier je school kiezen.";
        nl["AdminScholen.Agreement.Current"] = "Huidige registratie: {0} · versie {1}.";
        nl["School.ProductLabel"] = "Lobsy voor scholen";
        nl["School.RoleChip"] = "Schoolbeheerder";
        nl["School.DashboardTitle"] = "Dashboard";
        nl["School.DashboardEmpty"] = "Nog geen klassen. Maak je eerste klas aan.";
        nl["School.DashboardLead"] = "Klassen, codes en resultaten verschijnen hier zodra je klassen aanmaakt.";
        nl["School.DashboardIntro"] = "Lobsy bewaart geen namen. Codes koppel je zelf aan leerlingen.";
        nl["School.Cancel"] = "Annuleren";
        nl["School.Save"] = "Opslaan";
        nl["School.Filter.All"] = "Alle";

        nl["School.Kpi.Classes"] = "Klassen";
        nl["School.Kpi.Codes"] = "Leerlingcodes";
        nl["School.Kpi.CodesNote"] = "geen namen bij Lobsy";
        nl["School.Kpi.Completed"] = "Test afgerond";
        nl["School.Kpi.Teachers"] = "Leraren";
        nl["School.Kpi.TeachersNoMfa"] = "{0} zonder 2FA";

        nl["School.Dash.TestsPerClass"] = "Tests per klas";
        nl["School.Dash.Todo"] = "Te doen";
        nl["School.Dash.TodoAll"] = "Alles bekijken";
        nl["School.Dash.Interests"] = "Interesses hele school";
        nl["School.Dash.InterestsEmpty"] = "Zichtbaar vanaf 5 afgeronde tests.";

        nl["School.Todo.Title"] = "Te doen";
        nl["School.Todo.Lead"] = "Acties die aandacht vragen op school.";
        nl["School.Todo.Empty"] = "Alles bij.";

        nl["School.Col.Class"] = "Klas";
        nl["School.Col.Level"] = "Niveau";
        nl["School.Col.Year"] = "Leerjaar";
        nl["School.Col.QuestionSet"] = "Vragenlijst";
        nl["School.QuestionSet.Groep78"] = "Vragenlijst groep 7/8 (80 vragen)";
        nl["School.QuestionSet.Groep78.V2"] = "Vragenlijst groep 7/8 (60 vragen)";
        nl["School.QuestionSet.Groep78.V3"] = "Vragenlijst groep 7/8 (80 vragen)";
        nl["School.QuestionSet.Vo"] = "Vragenlijst VO (100 vragen)";
        nl["School.QuestionSet.MboHbo"] = "Vragenlijst MBO/HBO (5 testen)";
        nl["School.Results.TestSwitch"] = "Vragenlijst";
        nl["School.Col.Teacher"] = "Leraar";
        nl["School.Col.Codes"] = "Codes";
        nl["School.Col.Started"] = "Gestart";
        nl["School.Col.Completed"] = "Afgerond";
        nl["School.Col.Progress"] = "Voortgang";
        nl["School.Col.Window"] = "Testvenster";
        nl["School.Col.Parents"] = "Ouders";
        nl["School.Col.Code"] = "Code";
        nl["School.Col.Status"] = "Status";
        nl["School.Col.LastActive"] = "Laatst actief";

        nl["School.Level.VmboB"] = "Vmbo-b";
        nl["School.Level.VmboK"] = "Vmbo-k";
        nl["School.Level.VmboGt"] = "Vmbo-gt";
        nl["School.Level.Mavo"] = "Mavo";
        nl["School.Level.Havo"] = "Havo";
        nl["School.Level.Vwo"] = "Vwo";
        nl["School.Level.Mix"] = "Gemengd";
        nl["School.Level.Anders"] = "Anders";
        nl["School.Level.Groep78"] = "Groep 7/8";
        nl["School.Level.Mbo1"] = "Mbo niveau 1";
        nl["School.Level.Mbo2"] = "Mbo niveau 2";
        nl["School.Level.Mbo3"] = "Mbo niveau 3";
        nl["School.Level.Mbo4"] = "Mbo niveau 4";
        nl["School.Level.Hbo"] = "Hbo";

        nl["School.Class.Title"] = "Klassen & codes";
        nl["School.Class.Lead"] = "Maak klassen aan, print de codelijst en beheer het testvenster.";
        nl["School.Class.New"] = "Nieuwe klas";
        nl["School.Class.Edit"] = "Bewerken";
        nl["School.Class.Empty"] = "Nog geen klassen dit schooljaar.";
        nl["School.Class.NotFound"] = "Klas niet gevonden.";
        nl["School.Class.Field.Name"] = "Klasnaam";
        nl["School.Class.NameCount"] = "{0} van 12 tekens";
        nl["School.Class.Field.Kind"] = "Soort klas";
        nl["School.Class.Kind.Primary"] = "Basisschool";
        nl["School.Class.Kind.PrimaryHint"] = "Groep 7 of groep 8";
        nl["School.Class.Kind.Secondary"] = "Middelbare school";
        nl["School.Class.Kind.SecondaryHint"] = "Vmbo, mavo, havo, vwo";
        nl["School.Class.Kind.MboHbo"] = "MBO / HBO";
        nl["School.Class.Kind.MboHboHint"] = "Vijf testen · paspoort na afloop";
        nl["School.Class.SetNote.MboHbo.Title"] = "Vragenlijst: MBO/HBO";
        nl["School.Class.SetNote.MboHbo.Body"] = "5 testen (vakken, interesse, competentie, beroepen, werkwaarden) · ongeveer 45 tot 60 minuten totaal.";
        nl["School.Class.Field.Group"] = "Groep";
        nl["School.Class.Group.7"] = "Groep 7";
        nl["School.Class.Group.8"] = "Groep 8";
        nl["School.Class.Field.Level"] = "Niveau";
        nl["School.Class.Field.Year"] = "Leerjaar";
        nl["School.Class.Field.Count"] = "Aantal leerlingen";
        nl["School.Class.Field.Teachers"] = "Leraar(en)";
        nl["School.Class.CodesNote"] = "Lobsy maakt voor elke leerling een code. Namen vul je zelf in op de geprinte lijst.";
        nl["School.Class.SetNote.Shared"] = "Elke leerlingcode van deze klas krijgt deze vragenlijst. Leerlingen kiezen zelf niets.";
        nl["School.Class.SetNote.G78.Title"] = "Vragenlijst: Groep 7/8";
        nl["School.Class.SetNote.G78.Body"] = "80 vragen (Nee … Ja!) · 1 pauze-eiland · " + PupilSessionDuration.Groep78V3 + ".";
        nl["School.Class.SetNote.G78.Body.V2"] = "60 vragen (Nee … Ja!) · 1 pauze-eiland · " + PupilSessionDuration.Groep78 + ".";
        nl["School.Class.SetNote.Vo.Title"] = "Vragenlijst: Middelbare school";
        nl["School.Class.SetNote.Vo.Body"] = "100 vragen (Klopt niet … Klopt helemaal) · " + PupilSessionDuration.VoLessons + ". Pauze na het Pauze-eiland: daar kan de les stoppen.";
        nl["School.Class.LevelLocked"] = "Soort klas ligt vast. Er zijn al leerlingen van deze klas begonnen. Wisselen tussen basisschool en middelbare school kan niet meer, want dan passen hun antwoorden niet bij de vragenlijst. Niveau en leerjaar binnen dezelfde soort kun je wel aanpassen.";
        nl["School.Class.Danger"] = "Klas verwijderen";
        nl["School.Class.Delete"] = "Klas verwijderen";
        nl["School.Class.DeleteConfirm"] = "Typ de klasnaam ter bevestiging";

        nl["School.CodeList.Pdf"] = "Codelijst printen (PDF)";
        nl["School.CodeList.Csv"] = "Download CSV";
        nl["School.CodeList.Add"] = "Codes erbij";

        nl["School.Codes.Title"] = "Leerlingcodes";
        nl["School.Codes.Empty"] = "Nog geen codes.";
        nl["School.Codes.Replace"] = "Nieuwe code";
        nl["School.Codes.Delete"] = "Code verwijderen";
        nl["School.Codes.ReplaceConfirm"] = "De oude code werkt dan niet meer. De antwoorden blijven bewaard.";
        nl["School.Codes.DeleteConfirm"] = "Alle antwoorden en uitkomsten van deze code worden direct verwijderd. Gebruik dit bij bezwaar van ouders of leerling. Dit kan niet ongedaan worden.";

        nl["School.Status.NotStarted"] = "Nog niet gestart";
        nl["School.Status.LoggedIn"] = "Ingelogd";
        nl["School.Status.InProgress"] = "Bezig";
        nl["School.Status.Completed"] = "Afgerond";

        nl["School.Parents.Title"] = "Ouders informeren";
        nl["School.Parents.Body"] = "Lobsy is een hulpmiddel van school. De school is verantwoordelijk voor de gegevens; Lobsy verwerkt ze in opdracht. Informeer ouders vóór de test en geef ze de kans bezwaar te maken.";
        nl["School.Parents.LetterLink"] = "Ouderbrief (voorbeeld)";
        nl["School.Parents.ConfirmCheckbox"] = "Ik bevestig: ouders van klas {0} zijn geïnformeerd";
        nl["School.Parents.Confirm"] = "Bevestigen";
        nl["School.Parents.Confirmed"] = "Bevestigd";
        nl["School.Parents.Pending"] = "Nog bevestigen";
        nl["School.Parents.ConfirmedOn"] = "Bevestigd op";
        nl["School.Parents.By"] = "door";
        nl["School.Parents.Withdraw"] = "Bevestiging intrekken";

        nl["School.TestWindow.Title"] = "Testvenster";
        nl["School.TestWindow.Lead"] = "Leerlingen kunnen alleen inloggen terwijl het venster open is.";
        nl["School.TestWindow.Open"] = "Openen";
        nl["School.TestWindow.Close"] = "Sluiten";
        nl["School.TestWindow.Reopen"] = "Opnieuw openen";
        nl["School.TestWindow.ClosesOn"] = "Sluit op (optioneel)";
        nl["School.TestWindow.Until"] = "t/m";
        nl["School.TestWindow.StatusOpen"] = "Open";
        nl["School.TestWindow.StatusClosed"] = "Dicht";
        nl["School.TestWindow.StatusNotOpen"] = "Nog niet open";
        nl["School.TestWindow.FixLink"] = "Naar de oplossing";

        nl["School.Teachers.Title"] = "Leraren";
        nl["School.Teachers.Lead"] = "2FA is verplicht voor iedereen met toegang tot resultaten.";
        nl["School.Teachers.Invite"] = "Leraar uitnodigen";
        nl["School.Teachers.InviteLead"] = "De leraar ontvangt een e-mail en stelt eerst 2FA in.";
        nl["School.Teachers.Empty"] = "Nog geen leraren.";
        nl["School.Teachers.Col.Name"] = "Naam";
        nl["School.Teachers.Col.Email"] = "E-mail";
        nl["School.Teachers.Col.Classes"] = "Eigen klassen";
        nl["School.Teachers.Col.Mfa"] = "2FA";
        nl["School.Teachers.Col.Status"] = "Status";
        nl["School.Teachers.Col.LastLogin"] = "Laatst ingelogd";
        nl["School.Teachers.MfaOn"] = "Aan";
        nl["School.Teachers.MfaOff"] = "Nog instellen";
        nl["School.Teachers.StatusInvited"] = "Uitgenodigd";
        nl["School.Teachers.StatusActive"] = "Actief";
        nl["School.Teachers.Assign"] = "Klassen wijzigen";
        nl["School.Teachers.Resend"] = "Opnieuw uitnodigen";
        nl["School.Teachers.Remove"] = "Verwijderen";
        nl["School.Teachers.Field.Name"] = "Naam";
        nl["School.Teachers.Field.Email"] = "School-e-mail";
        nl["School.Teachers.Field.Classes"] = "Klassen";
        nl["School.Teachers.DomainHint"] = "moet eindigen op @{0}";
        nl["School.Teachers.ScopeNote"] = "Een leraar ziet alleen de klassen die je hier aanvinkt. Uitslagen per code, verhaal en PDF: alleen van die klassen.";
        nl["School.Teachers.MfaLocked"] = "Tweestapsverificatie · Verplicht";
        nl["School.Teachers.MfaLockedHelp"] = "Na de eerste keer inloggen stelt de leraar een authenticator-app in. Inloggen met Microsoft of Google van school telt ook.";
        nl["School.Teachers.SendInvite"] = "Uitnodiging versturen";

        nl["School.Results.Title"] = "Resultaten";
        nl["School.Results.Lead"] =
            "Per code zie je alleen of de test klaar is. Uitkomsten zie je als totaal per klas, vanaf 5 afgeronde tests. Namen zie je hier nooit.";
        nl["School.Results.PickClass"] = "Kies een klas.";
        nl["School.Results.ClassFailed"] = "De resultaten van deze klas konden niet geladen worden. Probeer het opnieuw.";
        nl["School.Results.Totals"] = "Totalen per klas";
        nl["School.Results.TotalsHidden"] = "Zichtbaar vanaf 5 afgeronde tests.";
        nl["School.Results.Riasec"] = "RIASEC top-3";
        nl["School.Results.Values"] = "Top-drijfveren";
        nl["School.Results.DreamJobs"] = "Droombanen";
        nl["School.Results.PerCode"] = "Per code";
        nl["School.Results.Interest"] = "Interessecode";
        nl["School.Results.TopValue"] = "Top-drijfveer";
        nl["School.Results.DreamJob"] = "Droombaan";
        nl["School.Results.WhatSchoolSees"] = "Wat de school ziet";
        nl["School.Results.PerCodeOn"] = "Per code: aan";
        nl["School.Results.PerCodeOff"] = "Per code: uit";
        nl["School.Results.PerCodeOnNote"] = "Lobsy-beheer kan 'resultaten per code' uitzetten. Dan zie je alleen totalen per klas (vanaf 5 leerlingen).";
        nl["School.Results.PerCodeOffNote"] = "Je ziet alleen totalen per klas. Resultaten per code ziet de leraar.";
        nl["School.Results.TeacherOnlyNote"] = "Verhaal, likes en PDF per code ziet alleen de leraar van de klas.";

        nl["School.Details.Title"] = "Schoolgegevens";
        nl["School.Details.Lead"] = "Alleen-lezen. Wijzigingen via Lobsy.";
        nl["School.Details.Name"] = "Naam";
        nl["School.Details.City"] = "Plaats";
        nl["School.Details.Brin"] = "BRIN";
        nl["School.Details.Domains"] = "E-maildomeinen";
        nl["School.Details.ContactLobsy"] = "Wijzigen? Neem contact op met Lobsy.";

        nl["School.Privacy.Title"] = "Privacy & ouders";
        nl["School.Privacy.Lead"] = "Verwerkersovereenkomst, bewaartermijn en ouderbrief.";
        nl["School.Privacy.Agreement"] = "Verwerkersovereenkomst";
        nl["School.Privacy.AgreementMissing"] = "Nog niet geregistreerd";
        nl["School.Privacy.Roles"] = "De school is verwerkingsverantwoordelijke; Lobsy is verwerker.";
        nl["School.Privacy.Retention"] = "Leerlinggegevens worden op {0} na het schooljaar {1} verwijderd. Anonieme totalen (vanaf 5 leerlingen) blijven voor rapportage.";
        nl["School.Privacy.Confirmations"] = "Bevestigingen per klas";
        nl["School.Privacy.Ouderbrief"] = "Ouderbrief";
        nl["School.Privacy.Copy"] = "Tekst kopiëren";
        nl["School.Privacy.Copied"] = "Gekopieerd";
        nl["School.Privacy.AgreementLink"] = "Bekijk de verwerkersovereenkomst";
        nl["School.Privacy.DeleteYear"] = "Alle leerlinggegevens van dit schooljaar nu verwijderen";
        nl["School.Privacy.DeleteYearHelp"] = "Maakt eerst anonieme totalen (vanaf 5) en verwijdert daarna klassen, codes en resultaten van dit schooljaar. Typ VERWIJDER ter bevestiging.";
        nl["School.Privacy.DeleteYearConfirm"] = "Bevestiging";
        nl["School.Privacy.DeleteYearDone"] = "Leerlinggegevens van dit schooljaar zijn verwijderd.";
        nl["School.Retention.Banner"] = "Op {0} worden de leerlinggegevens van {1} verwijderd. Download wat je nodig hebt.";

        nl["School.Material.Title"] = "Lesbrief & materiaal";
        nl["School.Material.Lead"] = "Lesbrief en hoe leerlingen inloggen.";
        nl["School.Material.Lesbrief"] = "Lesbrief";
        nl["School.Material.LesbriefBody"] = "Korte handleiding voor in de les: codes uitdelen, testvenster, pauze en afronden.";
        nl["School.Material.OpenLesbrief"] = "Lesbrief openen";
        nl["School.Material.Handleiding"] = "Handleiding (PDF)";
        nl["School.Material.LoginSteps"] = "Zo loggen leerlingen in";
        nl["School.Material.Step1"] = "Ga naar lobsy.nl/leerling";
        nl["School.Material.Step2"] = "Kies school en klas";
        nl["School.Material.Step3"] = "Vul de code van de papieren lijst in";
        nl["School.Material.Step4"] = "Start de ontdekkingsreis (groep 7/8: " + PupilSessionDuration.Groep78V3 + ", VO: " + PupilSessionDuration.VoLessons + ")";

        nl["School.Nav.Overview"] = "Overzicht";
        nl["School.Nav.Dashboard"] = "Dashboard";
        nl["School.Nav.Todo"] = "Te doen";
        nl["School.Nav.Pupils"] = "Leerlingen";
        nl["School.Nav.Classes"] = "Klassen & codes";
        nl["School.Nav.ClassesBottom"] = "Klassen";
        nl["School.Nav.Results"] = "Resultaten";
        nl["School.Nav.Team"] = "Team";
        nl["School.Nav.Teachers"] = "Leraren";
        nl["School.Nav.School"] = "School";
        nl["School.Nav.Details"] = "Schoolgegevens";
        nl["School.Nav.Privacy"] = "Privacy & ouders";
        nl["School.Nav.Materials"] = "Lesbrief & materiaal";
        nl["School.Nav.More"] = "Meer";
        nl["School.Nav.Help"] = "Hulp voor scholen";
        nl["School.Footer.NoNames"] = "Lobsy kent geen leerlingnamen. Alleen codes. De namenlijst houdt de school zelf.";
        nl["School.FeatureDisabled"] = "Scholen is nog niet ingeschakeld.";
        nl["LeerlingPassport.FeatureDisabled"] = "Het DNA-paspoort is nog niet ingeschakeld op dit platform.";
        nl["LeerlingPassport.NotReady"] = "Je DNA-paspoort is er pas als je hele reis klaar is.";
        nl["LeerlingPassport.ContinueJourney"] = "Verder met je reis";

        // —— Leraar shell ——
        nl["Leraar.RoleChip"] = "Leraar";
        nl["Leraar.DashboardTitle"] = "Mijn klas";
        nl["Leraar.DashboardEmpty"] = "Hier komt je dashboard";
        nl["Leraar.NoClass"] = "Je hebt nog geen klas. Vraag je schoolbeheerder om je aan een klas te koppelen.";
        nl["Leraar.Nav.MyClass"] = "Mijn klas";
        nl["Leraar.Nav.Overview"] = "Klasoverzicht";
        nl["Leraar.Nav.Codes"] = "Leerlingcodes";
        nl["Leraar.Nav.Group"] = "Groepsresultaten";
        nl["Leraar.Nav.DreamJobs"] = "Droombanen";
        nl["Leraar.Nav.InClass"] = "In de les";
        nl["Leraar.Nav.TestWindow"] = "Testvenster";
        nl["Leraar.Nav.Materials"] = "Codelijst & lesbrief";
        nl["Leraar.Nav.MyClasses"] = "Mijn klassen";
        nl["Leraar.Nav.ClassItem"] = "Klas";
        nl["Leraar.Nav.More"] = "Meer";
        nl["Leraar.Nav.MoreSheet"] = "Meer in je klas";
        nl["Leraar.Nav.Overview.Short"] = "Overzicht";
        nl["Leraar.Nav.Codes.Short"] = "Codes";
        nl["Leraar.Nav.Group.Short"] = "Groep";
        nl["Leraar.Nav.More.Short"] = "Meer";

        nl["Leraar.Overview.Title"] = "Klasoverzicht";
        nl["Leraar.Class.NotFound"] = "Klas niet gevonden.";
        nl["Leraar.Code.NotFound"] = "Code niet gevonden.";
        nl["Leraar.Kpi.Codes"] = "Codes";
        nl["Leraar.Kpi.Pupils"] = "Leerlingen";
        nl["Leraar.Kpi.Completed"] = "Afgerond";
        nl["Leraar.Kpi.InProgress"] = "Bezig";
        nl["Leraar.Kpi.NotStarted"] = "Nog niet gestart";
        nl["Leraar.Kpi.AvgTime"] = "Gem. tijd";
        nl["Leraar.Overview.ProgressTitle"] = "Voortgang van de klas";
        nl["Leraar.Overview.ProgressLegend.Completed"] = "Afgerond";
        nl["Leraar.Overview.ProgressLegend.InProgress"] = "Bezig";
        nl["Leraar.Overview.ProgressLegend.NotStarted"] = "Nog niet gestart";
        nl["Leraar.Overview.Chart.Status"] = "Voortgang van de klas";
        nl["Leraar.Overview.Chart.Interests"] = "Interesses in de klas";
        nl["Leraar.Overview.Chart.Tests"] = "Voortgang per test";
        nl["Leraar.Overview.Chart.Empty"] = "Nog geen gegevens";
        nl["Leraar.Overview.Insights"] = "Groepsbeeld";
        nl["Leraar.Pending.Title"] = "Nog niet klaar";
        nl["Leraar.Pending.Subtitle"] = "{0} codes · zoek de naam op je eigen lijst";
        nl["Leraar.Pending.Partial"] = "Eerste {0} van {1} · zoek de naam op je eigen lijst";
        nl["Leraar.Pending.NotLoggedIn"] = "nog niet ingelogd";
        nl["Leraar.Pending.InProgress"] = "Bezig · {0}/{1}";

        nl["Leraar.Codes.Title"] = "Leerlingcodes";
        nl["Leraar.Codes.All"] = "Alle codes";
        nl["Leraar.Codes.View"] = "Bekijk";
        nl["Leraar.Codes.NamesNote"] = "Namen staan op jouw eigen lijst.";
        nl["Leraar.Codes.Filter"] = "Zoek op code of nummer";
        nl["Leraar.Codes.DeleteHint"] = "Code verwijderen bij bezwaar? Vraag je schoolbeheerder.";
        nl["Leraar.Codes.OpenPassport"] = "Open paspoort";
        nl["Leraar.Codes.PassportLater"] = "Paspoort komt na afronden";
        nl["Leraar.Codes.PassportCol"] = "Paspoort";
        nl["Leraar.Codes.NoRanking"] = "De volgorde is de volgorde van de codes. Er is geen ranglijst.";
        nl["Leraar.Codes.SwipeHint"] = "← veeg opzij voor meer →";
        nl["Leraar.Codes.FilterAll"] = "Alle";
        nl["Leraar.Codes.FilterCompleted"] = "Afgerond";
        nl["Leraar.Codes.FilterInProgress"] = "Bezig";
        nl["Leraar.Codes.FilterNotStarted"] = "Nog niet gestart";
        nl["Leraar.Status.Busy"] = "Bezig";
        nl["Leraar.Kpi.CompletedSub"] = "{0} van {1} leerlingen";
        nl["Leraar.Nav.Download"] = "Downloaden";
        nl["Leraar.Nav.Export"] = "Exporteren";
        nl["Leraar.ClassStatus.Title"] = "Zo staat de klas ervoor";
        nl["Leraar.ClassStatus.Summary"] = "{0} van de {1} leerlingen zijn klaar. {2} {3}. {4} {5}.";
        nl["Leraar.ClassStatus.SummaryOne"] = "1 van de {1} leerlingen is klaar. {2} {3}. {4} {5}.";
        nl["Leraar.ClassStatus.TileDone"] = "Klaar";
        nl["Leraar.ClassStatus.LegendDone"] = "Klaar: tik om het paspoort te openen";
        nl["Leraar.ClassStatus.LegendBusy"] = "Bezig";
        nl["Leraar.ClassStatus.LegendNotStarted"] = "Nog niet gestart";
        nl["Leraar.GroupOverview.Title"] = "Groepsbeeld van de klas";
        nl["Leraar.GroupOverview.AnonymousBadge"] = "Anoniem · vanaf 5 afgeronde tests";
        nl["Leraar.GroupOverview.VisibleLead"] = "Dit zijn de antwoorden van de {0} leerlingen die klaar zijn. Je ziet geen namen en niet wie wat koos.";
        nl["Leraar.GroupOverview.ProgressDots"] = "{0} van {1} afgeronde tests";
        nl["Leraar.GroupOverview.NeedMore"] = "Nog {0} afgeronde tests nodig.";
        nl["Leraar.GroupOverview.PrivacyNote"] = "Dan verschijnt hier het groepsbeeld. We wachten op 5 kinderen, zodat je nooit kunt zien wat één kind koos. Dit is om de privacy van de kinderen.";
        nl["Leraar.GroupOverview.AllResults"] = "Alle groepsresultaten";
        nl["Leraar.GroupOverview.InterestsHint"] = "Hoeveel leerlingen dit noemen. Een kind kan meer dan één interesse hebben.";
        nl["Leraar.GroupOverview.DriversHint"] = "Wat leerlingen het belangrijkst vinden.";
        nl["Leraar.GroupOverview.DreamJobsHint"] = "Wat leerlingen zelf kozen.";

        nl["Leraar.Group.Title"] = "Groepsresultaten";
        nl["Leraar.Group.Interests"] = "Interesses in de klas";
        nl["Leraar.Group.Drivers"] = "Wat drijft de klas";
        nl["Leraar.Group.DreamJobs"] = "Droombanen";
        nl["Leraar.Group.Cultures"] = "Voorkeurssfeer";
        nl["Leraar.Group.Competence"] = "Competentiebanden";
        nl["Leraar.Group.Discussion"] = "Gesprek in de klas";
        nl["Leraar.Group.Hidden"] = "Zichtbaar vanaf 5 afgeronde tests. Nu: {0}.";
        nl["Leraar.Group.InterestsHint"] = "Hoeveel leerlingen scoorden hoog op elke interesse";
        nl["Leraar.Group.CompetenceHint"] = "Waar de klas zichzelf ziet";
        nl["Leraar.Group.DriversHint"] = "Top drijfveren";
        nl["Leraar.Group.CulturesHint"] = "Waar de klas zich prettig bij voelt";
        nl["Leraar.Group.DreamJobsHint"] = "Meest gekozen droombanen in de klas";
        nl["Leraar.Group.Prompt1"] = "Welke interesses herkennen jullie in de klas?";
        nl["Leraar.Group.Prompt2"] = "Wat is voor jullie belangrijk in werk of school?";
        nl["Leraar.Group.Prompt3"] = "Welke droombanen verrassen jullie?";

        nl["Leraar.Riasec.R"] = "Maken";
        nl["Leraar.Riasec.I"] = "Onderzoeken";
        nl["Leraar.Riasec.A"] = "Creatief";
        nl["Leraar.Riasec.S"] = "Helpen";
        nl["Leraar.Riasec.E"] = "Leiden";
        nl["Leraar.Riasec.C"] = "Ordenen";
        nl["Leraar.Riasec.Unknown"] = "Overig";

        nl["Leraar.DreamJobs.Title"] = "Droombanen";
        nl["Leraar.DreamJobs.Lead"] = "Alleen banen met minstens 2 leerlingen. Minder dan 2 gaat naar Overig. Geen codes bij banen.";
        nl["Leraar.DreamJobs.Undecided"] = "Weet ik nog niet";
        nl["Leraar.DreamJobs.NotFilled"] = "Nog niet ingevuld";

        nl["Leraar.Detail.Title"] = "Codedetail";
        nl["Leraar.Detail.InProgress"] = "Deze code is nog bezig ({0}/{1}).";
        nl["Leraar.Detail.ResultPending"] = "Bezig met afronden";
        nl["Leraar.Detail.CompletedOn"] = "klaar op";
        nl["Leraar.Detail.Questions"] = "vragen";
        nl["Leraar.Detail.OwnWord"] = "eigen woord";
        nl["Leraar.Detail.Pdf"] = "PDF downloaden";
        nl["Leraar.Detail.NoNameNote"] = "Je ziet een code, geen naam. Zoek de naam op je eigen lijst. Losse antwoorden zie je niet, alleen de uitkomst.";
        nl["Leraar.Detail.OwnListHint"] = "Weet je wie dit is? Kijk op je eigen codelijst.";
        nl["Leraar.Detail.StoryTitle"] = "Dit ben jij";
        nl["Leraar.Detail.StoryPlaceholder"] = "Het verhaal zoals de leerling het zag verschijnt hier zodra de sjablonen klaar zijn.";
        nl["Leraar.Detail.Likes"] = "Vindt het leuk";
        nl["Leraar.Detail.Dislikes"] = "Vindt het niet leuk";
        nl["Leraar.Detail.Starters"] = "Gespreksstarters";
        nl["Leraar.Detail.Starter1"] = "Wat herken je het meest in dit verhaal?";
        nl["Leraar.Detail.Starter2"] = "Welke hobby of activiteit past het best bij jou?";
        nl["Leraar.Detail.Starter3"] = "Wat wil je nog ontdekken over je droombaan?";
        nl["Leraar.Detail.DreamTitle"] = "Droombaan";
        nl["Leraar.Detail.DreamLead"] = "Ingevuld door leerling";
        nl["Leraar.Detail.DreamProgress"] = "{0} van {1} heb je al";
        nl["Leraar.Detail.DreamStubNote"] = "Route en checklist volgen in een volgende versie. Geen opleidingslinks, werkgevers of vacatures.";
        nl["Leraar.Detail.NoLinksNote"] = "Geen opleidingslinks, werkgevers of vacatures voor leerlingen.";

        nl["Leraar.TestWindow.ParentsMissing"] = "De schoolbeheerder moet eerst bevestigen dat ouders zijn geïnformeerd.";

        nl["Leraar.Material.Title"] = "Codelijst & lesbrief";
        nl["Leraar.Material.HowItWorks"] = "Zo werkt het in de les";
        nl["Leraar.Material.Step1"] = "Deel de kaartjes uit.";
        nl["Leraar.Material.Step2"] = "Leerlingen gaan naar lobsy.nl/leerling.";
        nl["Leraar.Material.Step3"] = "Kiezen school, klas en typen de code.";

        // —— Leerling ——
        nl["Leerling.LoginTitle"] = "Inloggen met code";
        nl["Leerling.Login.Heading"] = "Start met je code";
        nl["Leerling.Login.Lead"] = "Kies je school en je klas. Zet daarna de code van je kaartje erin.";
        nl["Leerling.Login.Bubble"] = "Hoi! Ik ben Lobsy. Samen ontdekken we wat bij jou past.";
        nl["Leerling.Login.School"] = "Jouw school";
        nl["Leerling.Login.SchoolPlaceholder"] = "Kies je school";
        nl["Leerling.Login.Class"] = "Jouw klas";
        nl["Leerling.Login.ClassPlaceholder"] = "Kies je klas";
        nl["Leerling.Login.Code"] = "Jouw code";
        nl["Leerling.Login.NoName"] = "Je naam hoeft niet. Lobsy kent alleen je code.";
        nl["Leerling.Login.Start"] = "Start je reis";
        nl["Leerling.Login.ChooseSchool"] = "Kies";
        nl["Leerling.Login.StaffOther"] = "medewerker";
        nl["Leerling.Login.StaffBusy"] = "Je bent ingelogd als {0}. Log eerst uit om als leerling te starten.";
        nl["Leerling.Login.AlreadyIn"] = "Je bent al ingelogd";
        nl["Leerling.Login.AlreadyLead"] = "Ga verder of stop. Je code blijft werken.";
        nl["Leerling.Login.Continue"] = "Ga verder";
        nl["Leerling.Login.Stop"] = "Stoppen";
        nl["Leerling.Login.Error.Invalid"] = "Die code klopt niet bij deze klas. Kijk goed op je kaartje of vraag je leraar.";
        nl["Leerling.Login.Error.Invalid.Vo"] = "Die code klopt niet bij deze klas. Kijk goed op je kaartje of vraag je docent.";
        nl["Leerling.Login.Error.Cooldown"] = "Even pauze. Probeer het over een kwartier opnieuw of vraag je leraar.";
        nl["Leerling.Login.Error.Cooldown.Vo"] = "Even pauze. Probeer het over een kwartier opnieuw of vraag je docent.";
        nl["Leerling.Login.Error.Window"] = "Het testvenster van je klas is dicht. Je leraar zet het weer open.";
        nl["Leerling.Login.Error.Window.Vo"] = "Het testvenster van je klas is dicht. Je docent zet het weer open.";
        nl["Leerling.Login.Error.Staff"] = "Log eerst uit om als leerling te starten.";
        nl["Leerling.Login.Error.Retry"] = "Probeer het opnieuw.";
        nl["Leerling.Login.Error.Expired"] = "Je was even weg. Vul je code opnieuw in — dan ga je verder waar je was.";
        nl["Leerling.Pause"] = "Pauze";
        nl["Leerling.Start.Title"] = "Zo werkt het";
        nl["Leerling.Start.Lead"] = "Je gaat op reis door 4 werelden. Lobsy leert jou kennen — zonder namen.";
        nl["Leerling.Start.NoteTime"] = "Duurt " + PupilSessionDuration.Groep78 + ".";
        nl["Leerling.Start.NoteTime.G78V3"] = "Duurt " + PupilSessionDuration.Groep78V3 + ".";
        nl["Leerling.Vo.Start.NoteTime"] = "Duurt " + PupilSessionDuration.VoLessons + ".";
        nl["Leerling.MboHbo.Start.NoteTime"] = "Duurt " + PupilSessionDuration.MboHbo + ".";
        nl["Leerling.Start.NoteNoWrong"] = "Er zijn geen foute antwoorden.";
        nl["Leerling.Start.NotePause"] = "Je kunt stoppen en later verder.";
        nl["Leerling.Start.Begin"] = "Beginnen";
        nl["Leraar.Codes.Add"] = "Code toevoegen";
        nl["Leerling.Theme.Tuin.Reef.Title"] = "Bloemenbaai";
        nl["Leerling.Theme.Tuin.Cave.Title"] = "Kruidentuin";
        nl["Leerling.Theme.Tuin.Lighthouse.Title"] = "Waterval";
        nl["Leerling.Theme.Tuin.Lagoon.Title"] = "Zonnelagune";
        nl["Leerling.Theme.Tuin.World.Sub"] = "In de eilandtuin";
        nl["Leerling.Theme.Ster.Reef.Title"] = "Duinpad";
        nl["Leerling.Theme.Ster.Cave.Title"] = "Maangrot";
        nl["Leerling.Theme.Ster.Lighthouse.Title"] = "Sterrentoren";
        nl["Leerling.Theme.Ster.Lagoon.Title"] = "Sterrenbaai";
        nl["Leerling.Theme.Ster.World.Sub"] = "Langs de sterrenkust";
        nl["Leerling.Puzzle.Zee.Schatkaart.Lead"] = "Draai kaarten om en vind de paren.";
        nl["Leerling.Puzzle.Zee.Vuurtoren.Lead"] = "Onthoud het lichtpatroon en tik het na.";
        nl["Leerling.Puzzle.Tuin.Schelpenrij.Title"] = "Schelpenrij";
        nl["Leerling.Puzzle.Tuin.Schelpenrij.Lead"] = "Vind het patroon in de rij schelpen in de koraaltuin.";
        nl["Leerling.Puzzle.Tuin.Schatkaart.Title"] = "Schatkaart";
        nl["Leerling.Puzzle.Tuin.Schatkaart.Lead"] = "Draai kaarten om en vind de paren.";
        nl["Leerling.Puzzle.Tuin.Vuurtoren.Title"] = "Vuurtorenlampen";
        nl["Leerling.Puzzle.Tuin.Vuurtoren.Lead"] = "Onthoud het lichtpatroon en tik het na.";
        nl["Leerling.Puzzle.Ster.Schelpenrij.Title"] = "Schelpenrij";
        nl["Leerling.Puzzle.Ster.Schelpenrij.Lead"] = "Zet de schelpen van klein naar groot langs het strand.";
        nl["Leerling.Puzzle.Ster.Schatkaart.Title"] = "Schatkaart";
        nl["Leerling.Puzzle.Ster.Schatkaart.Lead"] = "Draai sterrenkaarten om en vind de paren.";
        nl["Leerling.Puzzle.Ster.Vuurtoren.Title"] = "Vuurtorenlampen";
        nl["Leerling.Puzzle.Ster.Vuurtoren.Lead"] = "Onthoud het sterrenlicht en tik het patroon na.";
        nl["Leerling.Puzzle.Replay"] = "Bekijk opnieuw";
        nl["Leerling.G78.Journey.Here"] = "Hier ben je";
        nl["Leerling.G78.Journey.QuestionMeta"] = "Vraag {0} van {1}";
        nl["Leerling.G78.Journey.SceneQuestionMeta"] = "vraag {0} van {1}";
        nl["Leerling.G78.Journey.PartMeta"] = "deel {0} van {1}";
        nl["Leerling.G78.ReadQuestion"] = "Lobsy leest de vraag voor";
        nl["Leerling.G78.Coach.Question"] = "Ik lees elke vraag voor. Tik op de luidspreker om het nog eens te horen.";
        nl["Leerling.G78.ThemeShort.Zee"] = "Expeditie";
        nl["Leerling.G78.ThemeShort.Tuin"] = "Eilandtuin";
        nl["Leerling.G78.ThemeShort.Ster"] = "Sterrenkust";
        nl["Leerling.G78.Route.Title"] = "De route";
        nl["Leerling.G78.Route.Sub.Zee"] = "Zo vaar je van de haven naar jouw eiland.";
        nl["Leerling.G78.Route.Sub.Tuin"] = "Zo ga je van de steiger naar jouw eiland.";
        nl["Leerling.G78.Route.Sub.Ster"] = "Je route is een sterrenbeeld. Elke ster is een stop.";
        nl["Leerling.G78.Route.Bubble"] = "Elke 15 vragen wacht er een korte puzzel. Halverwege rust je uit op het eiland.";
        nl["Leerling.G78.Route.Bubble.ZeeTuin"] = "Na elke {0} vragen wacht er een korte puzzel. Halverwege rust je even uit op het Pauze-eiland.";
        nl["Leerling.G78.Route.Bubble.Ster"] = "Na elke {0} vragen wacht er een korte puzzel. Halverwege rust je even uit in het Sterrenkamp.";
        nl["Leerling.G78.Route.ToFirst"] = "Naar het {0}";
        nl["Leerling.G78.Route.ToFirstDe"] = "Naar de {0}";
        nl["Leerling.G78.Route.ChangeWorld"] = "Andere wereld kiezen";
        nl["Leerling.G78.Route.Start"] = "Start";
        nl["Leerling.G78.Route.Here"] = "Hier ben je";
        nl["Leerling.G78.Route.Start.Zee"] = "Haven";
        nl["Leerling.G78.Route.Start.Tuin"] = "Steiger";
        nl["Leerling.G78.Route.Start.Ster"] = "Strandpaal";
        nl["Leerling.G78.Route.WorldQuestions"] = "Vraag {0} tot {1}";
        nl["Leerling.G78.Route.PuzzleN"] = "Puzzel {0}";
        nl["Leerling.G78.Route.IslandSub"] = "Wat vind jij leuk?";
        nl["Leerling.G78.Route.FinalSub"] = "Jouw eiland";
        nl["Leerling.G78.Answer.Yes"] = "Ja!";
        nl["Leerling.G78.Contrast.Or"] = "of";
        nl["Leerling.G78.Contrast.Pick"] = "Wat past het beste bij jou?";
        nl["Leerling.G78.Contrast.Answer.1"] = "Veel meer A";
        nl["Leerling.G78.Contrast.Answer.2"] = "Een beetje meer A";
        nl["Leerling.G78.Contrast.Answer.3"] = "Allebei even";
        nl["Leerling.G78.Contrast.Answer.4"] = "Een beetje meer B";
        nl["Leerling.G78.Contrast.Answer.5"] = "Veel meer B";
        nl["Leerling.G78.Strip.koraalrif"] = "Koraalrif";
        nl["Leerling.G78.Strip.schatgrot"] = "Schatgrot";
        nl["Leerling.G78.Strip.vuurtoren"] = "Vuurtoren";
        nl["Leerling.G78.Strip.lagune"] = "Lagune";
        nl["Leerling.G78.Strip.pauze-eiland"] = "Pauze-eiland";
        nl["Leerling.G78.Strip.dit-ben-jij"] = "Dit ben jij";
        nl["Leerling.G78.Strip.lampen"] = "Lampen";
        nl["Leerling.G78.Strip.vuurtorenlampen"] = "Vuurtorenlampen";
        nl["Leerling.G78.Strip.Tuin.koraalrif"] = "Bloemenbaai";
        nl["Leerling.G78.Strip.Tuin.schatgrot"] = "Kruidentuin";
        nl["Leerling.G78.Strip.Tuin.vuurtoren"] = "Waterval";
        nl["Leerling.G78.Strip.Tuin.lagune"] = "Zonnelagune";
        nl["Leerling.G78.Strip.Tuin.pauze-eiland"] = "Pauze-eiland";
        nl["Leerling.G78.Strip.Tuin.dit-ben-jij"] = "Dit ben jij";
        nl["Leerling.G78.Strip.Tuin.schelpenrij"] = "Schelpenrij";
        nl["Leerling.G78.Strip.Tuin.schatkaart"] = "Tuinkaart";
        nl["Leerling.G78.Strip.Tuin.vuurtorenlampen"] = "Lampionnen";
        nl["Leerling.G78.Strip.Ster.koraalrif"] = "Duinpad";
        nl["Leerling.G78.Strip.Ster.schatgrot"] = "Maangrot";
        nl["Leerling.G78.Strip.Ster.vuurtoren"] = "Sterrentoren";
        nl["Leerling.G78.Strip.Ster.lagune"] = "Sterrenbaai";
        nl["Leerling.G78.Strip.Ster.pauze-eiland"] = "Sterrenkamp";
        nl["Leerling.G78.Strip.Ster.dit-ben-jij"] = "Dit ben jij";
        nl["Leerling.G78.Strip.Ster.schelpenrij"] = "Schelpenrij";
        nl["Leerling.G78.Strip.Ster.schatkaart"] = "Sterrenkaart";
        nl["Leerling.G78.Strip.Ster.vuurtorenlampen"] = "Sterrenlicht";
        nl["Leerling.G78.Route.Puzzle.Vuurtorenlampen"] = "Vuurtorenlampen";
        nl["Leerling.G78.Puzzle.JourneyMeta"] = "<b>Puzzel {0} van 3</b> · {1} · na vraag {2}";
        nl["Leerling.G78.Puzzle.IntroSub.Zee"] = "Vind het patroon in de rij schelpen op het rif.";
        nl["Leerling.G78.Puzzle.IntroSub.Tuin"] = "Vind het patroon in de rij schelpen in de kruidentuin.";
        nl["Leerling.G78.Puzzle.IntroSub.Ster"] = "Vind het patroon in de rij schelpen op het maanstrand.";
        nl["Leerling.G78.Puzzle.Lampen.TryAgain"] = "Bijna! Kijk nog eens goed.";
        nl["Leerling.G78.Puzzle.PatternRow.Aria"] = "Voorbeeldrij: {0}, en dan een open plek. Welke hoort op de open plek?";
        nl["Leerling.G78.Puzzle.ShellName.1"] = "sint-jakobsschelp";
        nl["Leerling.G78.Puzzle.ShellName.2"] = "wenteltrap";
        nl["Leerling.G78.Puzzle.ShellName.3"] = "kokkel";
        nl["Leerling.G78.Puzzle.ShellName.Fallback"] = "de schelp";
        nl["Leerling.G78.Puzzle.ShellChoice.NamedAria"] = "Kies de {0}";
        nl["Leerling.G78.Puzzle.PatternDone"] = "Goed! Je hebt het patroon gevonden.";
        nl["Leerling.G78.Puzzle.IntroBubble"] = "Eerste deel klaar. Even je hoofd gebruiken.";
        nl["Leerling.G78.Puzzle.IntroBubble.Schatkaart"] = "Halverwege! Even goed opletten.";
        nl["Leerling.G78.Puzzle.IntroBubble.Vuurtoren"] = "Bijna klaar. Onthoud het licht goed.";
        nl["Leerling.G78.Puzzle.Step1"] = "Kijk goed naar de rij.";
        nl["Leerling.G78.Puzzle.Step2"] = "Zoek wat er steeds terugkomt.";
        nl["Leerling.G78.Puzzle.Step3"] = "Kies welke schelp erna komt.";
        nl["Leerling.G78.Puzzle.Schatkaart.Step1"] = "Bekijk de kaarten op tafel.";
        nl["Leerling.G78.Puzzle.Schatkaart.Step2"] = "Draai twee kaarten tegelijk om.";
        nl["Leerling.G78.Puzzle.Schatkaart.Step3"] = "Vind alle acht de paren.";
        nl["Leerling.G78.Puzzle.Schatkaart.Done"] = "Goed! Alle paren gevonden.";
        nl["Leerling.G78.Puzzle.Vuurtoren.Step1"] = "Kijk hoe de lampen oplichten.";
        nl["Leerling.G78.Puzzle.Vuurtoren.Step2"] = "Onthoud de volgorde goed.";
        nl["Leerling.G78.Puzzle.Vuurtoren.Step3"] = "Tik daarna de lampen na.";
        nl["Leerling.G78.Puzzle.FactNoClock"] = "Geen klok";
        nl["Leerling.G78.Puzzle.FactSkip"] = "Weet je het niet? Ga gewoon verder";
        nl["Leerling.G78.Puzzle.ShellChoice.Aria"] = "Kies schelp {0}";
        nl["Leerling.G78.Puzzle.CardChoice.Aria"] = "Draai kaart {0} om";
        nl["Leerling.G78.AnswerChoice.Aria"] = "{0}: {1}, {2} van 5";
        nl["Leerling.Vakken.ScaleChoice.Aria"] = "{0}: {1}, {2} van 5";
        nl["Leerling.G78.Puzzle.ReadIntro"] = "Laat de uitleg voorlezen";
        nl["Leerling.G78.Puzzle.Start"] = "Start de puzzel";
        nl["Leerling.G78.Island.Step"] = "Stap {0} van 2";
        nl["Leerling.G78.Island.LikesTitle"] = "Wat jij leuk vindt";
        nl["Leerling.G78.Island.LikesLead"] = "Even rust. Waar word jij blij van?";
        nl["Leerling.G78.Island.DislikesTitle"] = "Wat jij niet leuk vindt";
        nl["Leerling.G78.Island.DislikesLead"] = "Even verder. Kies wat jíj liever niet doet — mag ook helemaal niets.";
        nl["Leerling.G78.Island.CoachLikes"] = "Je bent halverwege. Kies wat jij leuk vindt. Je mag ook niks kiezen.";
        nl["Leerling.G78.Island.CoachDislikes"] = "Kies wat jij niet leuk vindt. Ook leeg mag.";
        nl["Leerling.G78.Island.Done"] = "Klaar, verder!";
        nl["Leerling.G78.Island.MetaProgress"] = "30 van 60 klaar";
        nl["Leerling.G78.Island.MetaProgress.G78V3"] = "40 van 80 klaar";
        nl["Leerling.G78.Island.JourneyMeta"] = "<b>Pauze-eiland</b> · 30 van 60 klaar · even rust · stap {0} van 2";
        nl["Leerling.G78.Island.JourneyMeta.G78V3"] = "<b>Pauze-eiland</b> · 40 van 80 klaar · even rust · stap {0} van 2";
        nl["Leerling.G78.Result.JourneyMeta"] = "<b>Klaar</b> · alle {0} vragen · jouw verhaal";
        nl["Leerling.G78.Result.JourneyMeta.G78V3"] = "<b>Klaar</b> · alle {0} vragen · jouw verhaal";
        nl["Leerling.G78.ReisDone.JourneyMeta"] = "<b>Klaar</b> · alle vragen beantwoord";
        nl["Leerling.G78.ReisDone.Kicker"] = "Alle vragen af";
        nl["Leerling.G78.ReisDone.Title"] = "Klaar!";
        nl["Leerling.G78.ReisDone.Coach"] = "Super! Nu zie je straks jouw verhaal.";
        nl["Leerling.G78V3.ReisDone.Coach"] = "Wauw, jij was snel! Wil je een paar vragen nog even rustig bekijken?";
        nl["Leerling.G78V3.Review.Yes"] = "Ja, even kijken";
        nl["Leerling.G78V3.Review.No"] = "Nee, ik ben klaar";
        nl["Leraar.G78V3.Chip"] = "Misschien snel ingevuld";
        nl["Leraar.G78V3.Legend"] = "Zacht signaal: misschien snel ingevuld";
        nl["Leraar.G78V3.Note.Title"] = "Misschien snel ingevuld";
        nl["Leraar.G78V3.Redo"] = "Laat opnieuw doen";
        nl["Leraar.G78V3.Redo.Hint"] = "Dit hoeft niet. Je beslist zelf.";
        nl["Leraar.G78V3.Dialog.Title"] = "Weet je het zeker?";
        nl["Leraar.G78V3.Dialog.Body"] = "De antwoorden van deze leerling worden gewist. De code blijft hetzelfde.";
        nl["Leraar.G78V3.Dialog.Confirm"] = "Ja, opnieuw laten doen";
        nl["Leraar.G78V3.Dialog.Cancel"] = "Annuleren";
        nl["Leerling.G78.Journey.PauseMeta"] = "{0} · {1} van {2} vragen · even pauze";
        nl["Leerling.G78.ReadAloud"] = "Laat dit voorlezen";
        nl["Leerling.G78.Result.ReadStory"] = "Laat jouw verhaal voorlezen";
        nl["Leerling.G78.Result.JobsTitle"] = "Beroepen om eens te bekijken";
        nl["Leerling.G78.Result.ReadJobs"] = "Laat de beroepen voorlezen";
        nl["Leerling.G78.Result.TeacherNote"] =
            "Je leraar kan jouw resultaat zien.";
        nl["Leerling.G78.Result.HomeNote"] =
            "Thuis kunnen ze ook jouw verhaal en antwoorden bekijken met een eigen strookje van school.";
        nl["Leerling.G78.Result.WhoSeesAria"] = "Wie dit kan zien";
        nl["Leerling.G78.Result.HeroTitle"] = "Dit ben jij!";
        nl["Leerling.G78.Result.Badge"] = "Jouw {0}-overzicht";
        nl["Leerling.G78.Result.CoachWho"] = "Lobsy zegt";
        nl["Leerling.G78.Result.LobsterAlt"] = "Lobsy de kreeft zwaait vrolijk";
        nl["Leerling.G78.Result.ThemesKicker"] = "Uit jouw antwoorden";
        nl["Leerling.G78.Result.ThemesTitle"] = "Wat jou zo sterk maakt";
        nl["Leerling.G78.Result.ThemesSub"] = "Vier kanten van jou, kort en helder op een rij.";
        nl["Leerling.G78.Result.Theme.Competence"] = "Zo ben jij";
        nl["Leerling.G78.Result.Theme.Competence.Sub"] = "Hoe jij werkt en samenwerkt";
        nl["Leerling.G78.Result.Theme.Riasec"] = "Dit doe je graag";
        nl["Leerling.G78.Result.Theme.Riasec.Sub"] = "Waar jij energie van krijgt";
        nl["Leerling.G78.Result.Theme.Values"] = "Dit vind je belangrijk";
        nl["Leerling.G78.Result.Theme.Values.Sub"] = "Wat voor jou telt";
        nl["Leerling.G78.Result.Theme.Culture"] = "Hier voel je je thuis";
        nl["Leerling.G78.Result.Theme.Culture.Sub"] = "Welke plek bij jou past";
        nl["Leerling.G78.Result.ReadCard"] = "Lees voor";
        nl["Leerling.G78.Result.StrengthsMoreTitle"] = "Meer over wat jij goed kunt";
        nl["Leerling.G78.Result.GrowthMoreTitle"] = "Meer over waar je in kunt groeien";
        nl["Leerling.G78.Result.OwnAnswers"] = "Dit zie je terug in jouw antwoorden:";
        nl["Leerling.G78.Result.HappyTitle"] = "Waar jij blij van wordt";
        nl["Leerling.G78.Result.Subject"] = "Favoriet schoolvak";
        nl["Leerling.G78.Result.Subjects"] = "Favoriete schoolvakken";
        nl["Leerling.G78.Result.FreeTime"] = "In je vrije tijd";
        nl["Leerling.G78.Result.JobsKicker"] = "Inspiratie voor later";
        nl["Leerling.G78.Result.JobsSub"] = "Deze beroepen passen mooi bij wat jij graag doet en waar je sterk in bent.";
        nl["Leerling.G78.Result.JobsSub.Open"] = "Kijk eens rustig rond. Je hoeft nog niets te kiezen.";
        nl["Leerling.G78.Result.JobPhotoAlt"] = "{0} aan het werk";
        nl["Leerling.G78.Result.NextAria"] = "Verder kijken";
        nl["School.Results.VisibilityNote"] =
            "De leraar van de klas ziet het volledige verhaal. Ouders zien alleen hun eigen kind, met de leerlingcode én de oudercode.";
        nl["School.Parents.LetterPrivacy"] =
            "Ouders bekijken het paspoort en de antwoorden van hun eigen kind op lobsy.nl/ouder. " +
            "Daarvoor hebben ze de leerlingcode én de oudercode nodig. Die staan op het ouderstrookje. " +
            "De leraar ziet de uitkomsten per code. De schoolbeheerder ziet per code alleen de voortgang, en uitkomsten als totaal vanaf 5 leerlingen.";
        nl["Leerling.G78.Result.Passport"] = "Jouw DNA-paspoort";
        nl["Leerling.G78.Result.Coach"] = "Kijk, dit ben jij.";
        nl["Leerling.G78.Result.Coach.AllebeiEven"] =
            "Je koos vaak 'Allebei even'. Dat mag! Daardoor weet ik nog niet zo veel over jou. Wat ik wél weet, zie je hieronder.";
        nl["Leerling.G78.Result.GrowthTitle"] = "Hier kun je nog in groeien";
        nl["Leerling.G78.Result.GrowthInfoAria"] = "Meer uitleg";
        nl["LeerlingPassport.G78.Growth.Title"] = "Hier kun je nog in groeien";
        nl["Leerling.G78.Dream.Intro.One"] = "Dit beroep past bij jouw antwoorden.";
        nl["Leerling.G78.Dream.Intro.Many"] = "Deze {0} beroepen passen bij jouw antwoorden.";
        nl["Leerling.G78.Dream.Intro.None"] = "Uit je antwoorden weet ik nog niet welk beroep bij je past. Dat is helemaal niet erg.";
        nl["Leerling.G78.Dream.Intro"] = "Dit beroep past bij jouw antwoorden.";
        nl["Leerling.G78.Dream.Kicker"] = "Droombaan";
        nl["Leerling.G78.Dream.PickOne"] = "Kies 1";
        nl["Leerling.G78.Dream.Title"] = "Welk beroep past bij jou?";
        nl["Leerling.G78.Dream.Title.None"] = "Welk beroep lijkt jou leuk?";
        nl["Leerling.G78.Job.WhyTitle"] = "Waarom past dit bij jou?";
        nl["Leerling.G78.Dream.Hint"] = "Kies 1 beroep. Of kies: Ik vind er geen leuk.";
        nl["Leerling.G78.Dream.ReadIntro"] = "Lobsy leest de uitleg voor";
        nl["Leerling.G78.Dream.ConfirmHint"] = "Druk op Bevestigen als je iets hebt gekozen.";
        nl["Leerling.G78.Dream.Confirm"] = "Bevestigen";
        nl["Leerling.G78.Dream.None"] = "Ik vind er geen leuk";
        nl["Leerling.G78.Dream.NoneBlurb"] = "Niets voor jou? Dat mag. Je gaat gewoon verder.";
        nl["Leerling.G78.Dream.ExploreTitle"] = "Om eens te bekijken";
        nl["Leerling.G78.Dream.ExploreLead"] = "Deze beroepen passen niet speciaal bij je antwoorden. Ze zijn wel leuk om te ontdekken.";
        nl["Leerling.G78.Dream.NoneNext"] = "Dan ga je naar <b>Check je droombaan</b>. Daar zoek je zelf een beroep. Dat mag — je hoeft nu niet te kiezen.";
        nl["Leerling.G78.Dream.JourneyMeta"] = "<b>Klaar!</b> · tijd om een beroep te kiezen";
        nl["Leerling.G78.Dream.Coach"] = "Kijk rustig naar deze beroepen. Tik op een beroep om te lezen waarom het bij je past. Kies er één, of tik op: Ik vind er geen leuk. Druk daarna op Bevestigen.";
        nl["Leerling.G78.Dream.Coach.None"] = "Dat weet ik nog niet! Je antwoorden wijzen nog niet één kant op. Dat mag. Kijk eens bij deze beroepen, of zoek zelf een beroep dat je leuk lijkt.";
        nl["Leerling.G78.Dream.CheckJourneyMeta"] = "<b>Check je droombaan</b> · zoek of kies";
        nl["Leerling.G78.Dream.CheckKicker"] = "Zoek of kies";
        nl["Leerling.G78.Dream.CheckCoach"] = "Typ een beroep of kies er één uit de lijst. Druk op Bewaar. Dan zie je wat je al hebt en wat je nog kunt leren.";
        nl["Leerling.G78.Dream.ReadCheck"] = "Lobsy leest de uitleg voor";
        nl["Leerling.G78.Dream.SuggestionsLead"] = "Deze beroepen passen bij jouw antwoorden:";
        nl["Leerling.G78.Dream.PickSuggestion"] = "Kies dit beroep";
        nl["Leerling.G78.Dream.ChangePick"] = "Andere keuze";
        nl["Leerling.G78.Dream.ContinuePassport"] = "Verder naar paspoort";
        nl["Leerling.Wereld.HeaderGrade"] = "Groep 7 en 8";
        nl["Leerling.Welkom.DocumentTitle"] = "Welkom bij Lobsy";
        nl["Leerling.Welkom.Title.Anon"] = "Welkom!";
        nl["Leerling.Welkom.Title.Named"] = "Welkom, {0}!";
        nl["Leerling.Welkom.Lead"] = "Fijn dat je er bent! Vandaag ga je op ontdekkingsreis. Onderweg leer je jezelf beter kennen.";
        nl["Leerling.Welkom.Nick.Label"] = "Hoe wil je genoemd worden?";
        nl["Leerling.Welkom.Nick.Placeholder"] = "Typ een bijnaam";
        nl["Leerling.Welkom.Nick.Optional"] = "Dit hoeft niet. Je mag ook gewoon verder gaan.";
        nl["Leerling.Welkom.Nick.Save"] = "Opslaan";
        nl["Leerling.Welkom.Nick.Hint"] = "Kies een bijnaam, niet je echte naam.";
        nl["Leerling.Welkom.Nick.Privacy"] = "Je bijnaam blijft op dit apparaat. Lobsy en je school zien hem niet. Stop je? Dan wissen we hem.";
        nl["Leerling.Welkom.Nick.Set"] = "Ik noem je {0}. Dat blijft alleen op dit apparaat.";
        nl["Leerling.Welkom.Nick.Change"] = "Andere bijnaam";
        nl["Leerling.Welkom.Nick.Clear"] = "Wissen";
        nl["Leerling.Welkom.Nick.Error.Empty"] = "Typ eerst een bijnaam. Of ga gewoon verder zonder.";
        nl["Leerling.Welkom.Nick.Error.Chars"] = "Gebruik alleen letters, cijfers en spaties.";
        nl["Leerling.Welkom.Nick.Error.TooLong"] = "Een bijnaam mag maximaal 20 tekens zijn.";
        nl["Leerling.Welkom.Nick.Error.Storage"] = "Je bijnaam kan nu niet worden bewaard. Dat is niet erg. Je kunt gewoon verder.";
        nl["Leerling.Welkom.Why.Title"] = "Waarom doe je dit?";
        nl["Leerling.Welkom.Why.Sub"] = "De vragen gaan over jou. Er zijn geen foute antwoorden.";
        nl["Leerling.Welkom.Why.1"] = "Je leert jezelf beter kennen.";
        nl["Leerling.Welkom.Why.2"] = "Je ziet waar je goed in bent en waar je nog in kunt groeien.";
        nl["Leerling.Welkom.Why.3"] = "Het helpt je kiezen: welke school na groep 8 en welk werk je leuk lijkt.";
        nl["Leerling.Welkom.Why.4"] = "Je juf of meester en je ouders kunnen je daardoor beter helpen.";
        nl["Leerling.Welkom.Parts.Title"] = "Dit ga je ontdekken";
        nl["Leerling.Welkom.Parts.Sub"] = "Je reis heeft 4 delen. Samen zijn dat {0} vragen.";
        nl["Leerling.Welkom.Part.Label"] = "Deel {0}";
        nl["Leerling.Welkom.Part.Count"] = "{0} vragen";
        nl["Leerling.Welkom.Part.1.Title"] = "Hoe ben jij?";
        nl["Leerling.Welkom.Part.1.Body"] = "Hoe jij samenwerkt, plant en iets nieuws probeert. En wat je doet als iets niet lukt.";
        nl["Leerling.Welkom.Part.2.Title"] = "Wat doe je graag?";
        nl["Leerling.Welkom.Part.2.Body"] = "Wat voor werk bij je past: iets maken, onderzoeken, bedenken, helpen, leiden of ordenen.";
        nl["Leerling.Welkom.Part.3.Title"] = "Wat vind je belangrijk?";
        nl["Leerling.Welkom.Part.3.Body"] = "Zelf kiezen, samen zijn, iets bereiken, rust en zekerheid, of iets goeds doen voor anderen.";
        nl["Leerling.Welkom.Part.4.Title"] = "Waar voel je je thuis?";
        nl["Leerling.Welkom.Part.4.Body"] = "Op wat voor plek je je fijn voelt: samen of alleen, vrij of met duidelijke regels, nieuw of bekend.";
        nl["Leerling.Welkom.Extra.Puzzles"] = "Tussendoor 3 korte spelletjes";
        nl["Leerling.Welkom.Extra.Island"] = "Halverwege een pauze-eiland";
        nl["Leerling.Welkom.Extra.Duration"] = "{0}";
        nl["Leerling.Welkom.Extra.Stop"] = "Stoppen en later verder mag";
        nl["Leerling.Lobster.Name"] = "Lobsy";
        nl["Leerling.Lobster.Aria"] = "Lobsy, je maatje. Tik om te horen wat ik zeg.";
        nl["Leerling.Lobster.Hint"] = "Tik op mij";
        nl["Leerling.Lobster.Close"] = "Sluit wat Lobsy zegt";
        nl["Leerling.Lobster.Next"] = "Volgende";
        nl["Leerling.Lobster.Progress"] = "Tip {0} van {1}";
        nl["Leerling.Welkom.Lobster.1.Named"] = "Hoi {0}! Ik ben Lobsy. Fijn dat je er bent.";
        nl["Leerling.Welkom.Lobster.1.Anon"] = "Hoi! Ik ben Lobsy. Fijn dat je er bent.";
        nl["Leerling.Welkom.Lobster.2"] = "Ik ga met je mee op je reis. Snap je iets niet? Vraag het aan je juf of meester.";
        nl["Leerling.Welkom.Lobster.3"] = "Er zijn geen foute antwoorden. Kies wat bij jou past.";
        nl["Leerling.Welkom.Lobster.4"] = "Klaar om te beginnen? Kies hieronder een wereld. Stoppen mag altijd.";
        nl["Leerling.Welkom.Lobster.Saved"] = "Leuk je te ontmoeten, {0}!";
        nl["Leerling.Welkom.Lobster.Cleared"] = "Geen probleem. Je kunt ook zonder bijnaam verder.";
        nl["Leerling.Wereld.Title"] = "Kies jouw wereld";
        nl["Leerling.Wereld.Heading"] = "Kies jouw wereld.";
        nl["Leerling.Wereld.Lead"] = "Kies wat jij mooi vindt. Tik op een wereld.";
        nl["Leerling.Wereld.ReadAloud"] = "Lees voor";
        nl["Leerling.Wereld.ChooseGo"] = "Kies deze wereld";
        nl["Leerling.Wereld.SameBold"] = "Zelfde vragen en spellen, alleen een andere wereld.";
        nl["Leerling.Wereld.SameRest"] = "Wisselen kan later altijd, via Pauze. Je antwoorden blijven bewaard.";
        nl["Leerling.Wereld.Zee.Title"] = "Zee-expeditie";
        nl["Leerling.Wereld.Zee.Desc"] = "Varen langs riffen, grotten en een vuurtoren. Stoer en avontuurlijk.";
        nl["Leerling.Wereld.Tuin.Title"] = "Eilandtuin";
        nl["Leerling.Wereld.Tuin.Desc"] = "Bloemen, koraal en warme baaien. Kleurrijk en zonnig.";
        nl["Leerling.Wereld.Ster.Title"] = "Sterrenkust";
        nl["Leerling.Wereld.Ster.Desc"] = "Een rustige kust in de nacht. Je route is een sterrenbeeld.";
        nl["Leerling.Wereld.VoOnly"] = "Deze pagina is voor groep 7/8.";
        nl["Leerling.World.Label"] = "Wereld";
        nl["Leerling.World.Reef.Title"] = "Koraalrif";
        nl["Leerling.World.Reef.Sub"] = "Hoe ben jij?";
        nl["Leerling.World.Cave.Title"] = "Schatgrot";
        nl["Leerling.World.Cave.Sub"] = "Wat doe je graag?";
        nl["Leerling.World.Island.Title"] = "Pauze-eiland";
        nl["Leerling.World.Island.Title.Ster"] = "Sterrenkamp";
        nl["Leerling.World.Island.Sub"] = "Wat vind jij leuk?";
        nl["Leerling.World.Lighthouse.Title"] = "Vuurtoren";
        nl["Leerling.World.Lighthouse.Sub"] = "Wat vind je belangrijk?";
        nl["Leerling.World.Lagoon.Title"] = "Lagune";
        nl["Leerling.World.Lagoon.Sub"] = "Waar voel je je thuis?";
        nl["Leerling.World.Lagoon.Sub.G78V3"] = "Nog meer over jou";
        nl["Leerling.Answer.No"] = "Nee";
        nl["Leerling.Answer.NotReally"] = "Niet echt";
        nl["Leerling.Answer.Sometimes"] = "Soms";
        nl["Leerling.Answer.Quite"] = "Best wel";
        nl["Leerling.Answer.Yes"] = "Ja";
        nl["Leerling.Vo.Answer.1"] = "Klopt niet";
        nl["Leerling.Vo.Answer.2"] = "Klopt meestal niet";
        nl["Leerling.Vo.Answer.3"] = "Klopt deels";
        nl["Leerling.Vo.Answer.4"] = "Klopt meestal";
        nl["Leerling.Vo.Answer.5"] = "Klopt helemaal";
        nl["Leerling.Lobster.Name"] = "Lobsy";
        nl["Leerling.Lobster.Aria"] = "Lobsy, je maatje. Tik om te horen wat ik zeg.";
        nl["Leerling.Lobster.Hint"] = "Tik op mij";
        nl["Leerling.Lobster.Close"] = "Sluit wat Lobsy zegt";
        nl["Leerling.Lobster.Next"] = "Volgende";
        nl["Leerling.Lobster.Progress"] = "Tip {0} van {1}";
        nl["Leerling.Welkom.Lobster.1.Named"] = "Hoi {0}! Ik ben Lobsy. Fijn dat je er bent.";
        nl["Leerling.Welkom.Lobster.1.Anon"] = "Hoi! Ik ben Lobsy. Fijn dat je er bent.";
        nl["Leerling.Welkom.Lobster.2"] = "Ik ga met je mee op je reis. Snap je iets niet? Vraag het aan je juf of meester.";
        nl["Leerling.Welkom.Lobster.3"] = "Er zijn geen foute antwoorden. Kies wat bij jou past.";
        nl["Leerling.Welkom.Lobster.4"] = "Klaar om te beginnen? Kies hieronder een wereld. Stoppen mag altijd.";
        nl["Leerling.Welkom.Lobster.Saved"] = "Leuk je te ontmoeten, {0}!";
        nl["Leerling.Welkom.Lobster.Cleared"] = "Geen probleem. Je kunt ook zonder bijnaam verder.";
        nl["Leerling.Reis.Title"] = "Jouw reis";
        nl["Leerling.Reis.Journey"] = "Jouw reis";
        nl["Leerling.Reis.WorldOf"] = "Wereld {0} van {1}";
        nl["Leerling.Reis.QuestionOf"] = "Vraag {0} van {1}";
        nl["Leerling.Reis.Imagine"] = "Stel je voor…";
        nl["Leerling.Reis.Answers"] = "Jouw antwoord";
        nl["Leerling.Reis.AnswerPosition"] = "{0} van {1}";
        nl["Leerling.Reis.Saved"] = "Bewaard";
        nl["Leerling.Reis.SaveFailed"] = "Niet bewaard — probeer opnieuw";
        nl["Leerling.Reis.ResultPending"] = "Je antwoorden zijn bewaard. We maken je verhaal klaar.";
        nl["Leerling.Reis.ResultPending.Wait"] = "Even geduld… deze pagina kijkt vanzelf of je verhaal al klaar is.";
        nl["Leerling.Reis.ResultPending.Overview"] = "Naar mijn overzicht";
        nl["Leerling.Reis.ResultPending.Timeout"] = "Het duurt wat langer. Tik op Opnieuw proberen of ga naar je overzicht.";
        nl["Leerling.Reis.ResultBuildFailed"] = "Er ging iets mis bij het maken van je verhaal. Je antwoorden zijn bewaard. Vraag je juf of meester om hulp of probeer het later nog eens.";
        nl["Leerling.Reis.RetryResult"] = "Probeer opnieuw";
        nl["Leerling.Reis.Retry"] = "Opnieuw proberen";
        nl["Leerling.Reis.Offline"] = "Even geen verbinding. Probeer opnieuw.";
        nl["Leerling.Reis.RateLimited"] = "Even geduld — probeer het zo opnieuw.";
        nl["Leerling.Reis.Prev"] = "Vorige";
        nl["Leerling.Reis.Bubble"] = "Goed bezig! Elke 6 vragen valt er een schaaltje af.";
        nl["Leerling.Reis.Bubble.Vo"] = "Elke 10 vragen valt er een schaaltje af. Je antwoorden worden bewaard.";
        nl["Leerling.Reis.PlatesGone"] = "Dit is het schild van Lobsy.";
        nl["Leerling.Reis.Progress"] = "Voortgang";
        nl["Leerling.Reis.WorldProgress"] = "Wereldvoortgang";
        nl["Leerling.Reis.Done"] = "Klaar";
        nl["Leerling.Reis.DoneLead"] = "Je hebt alle vragen beantwoord.";
        nl["Leerling.Reis.ToResult"] = "Dit ben jij";
        nl["Leerling.WindowClosed.Title"] = "Even pauze";
        nl["Leerling.WindowClosed.Body"] = "Je antwoorden zijn bewaard. Je leraar zet de test weer open.";
        nl["Leerling.WindowClosed.Body.Vo"] = "Je antwoorden zijn bewaard. Je docent zet de test weer open.";
        nl["Leerling.Session.Lost"] = "Je sessie is verlopen. Log opnieuw in met je code.";
        nl["Leerling.Stop.AskTitle"] = "Wil je stoppen?";
        nl["Leerling.Stop.AskBody"] = "Druk op pauze. Je antwoorden blijven dan bewaard.";
        nl["Leerling.Stop.Title"] = "Goed gedaan!";
        nl["Leerling.Stop.Body"] = "Je antwoorden zijn bewaard. Log de volgende keer weer in met dezelfde code.";
        nl["Leerling.Vo.Stop.Part1Body"] = "Volgende keer log je weer in met je code. Je gaat dan verder bij de vuurtoren.";
        nl["Leerling.Vo.PartBreak.Title"] = "Deel 1 is klaar!";
        nl["Leerling.Vo.PartBreak.Body"] = "Goed gedaan. Je antwoorden zijn bewaard. Je docent zegt of je nu verdergaat of in een volgende les.";
        nl["Leerling.Vo.PartBreak.Continue"] = "Verder met deel 2";
        nl["Leerling.Vo.PartBreak.Stop"] = "Stoppen voor nu";
        nl["Leerling.Stop.Again"] = "Terug naar inloggen";
        nl["Leerling.Result.Title"] = "Dit ben jij";
        nl["Leerling.Result.Placeholder"] = "Klaar! Je verhaal komt eraan.";
        nl["Leerling.Result.DoneLead"] = "Klaar! Je verhaal komt eraan.";

        // —— Groep 7/8 puzzelpauzes ——
        nl["Leerling.Puzzle.Title"] = "Puzzelpauze";
        nl["Leerling.Puzzle.Lead"] = "Even iets anders doen, daarna ga je verder met je reis.";
        nl["Leerling.Puzzle.Break"] = "Puzzelpauze";
        nl["Leerling.Puzzle.Coach"] = "Los de puzzel op — of kies overslaan als het even niet lukt.";
        nl["Leerling.Puzzle.Continue"] = "Verder met de reis";
        nl["Leerling.Puzzle.Skip"] = "Overslaan";
        nl["Leerling.Puzzle.BackReis"] = "Terug naar de reis";
        nl["Leerling.Puzzle.WrongStep"] = "Deze puzzel is nu niet aan de beurt.";
        nl["Leerling.Puzzle.Unknown"] = "Deze puzzel bestaat niet.";
        nl["Leerling.Puzzle.SaveFailed"] = "Opslaan lukte niet. Probeer het nog eens.";
        nl["Leerling.Puzzle.Schelpenrij.Short"] = "Schelpenrij";
        nl["Leerling.Puzzle.Schatkaart.Short"] = "Schatkaart";
        nl["Leerling.Puzzle.Vuurtoren.Short"] = "Vuurtorenlampen";
        nl["Leerling.Puzzle.Schelpenrij.Title"] = "Schelpenrij";
        nl["Leerling.Puzzle.Schelpenrij.Lead"] = "Zet de schelpen van klein naar groot.";
        nl["Leerling.Puzzle.Schelpenrij.Hint"] = "Tik twee schelpen om ze te wisselen.";
        nl["Leerling.Puzzle.ShellSize"] = "Schelp maat {0}";
        nl["Leerling.Puzzle.Schatkaart.Title"] = "Schatkaart";
        nl["Leerling.Puzzle.Schatkaart.Lead"] = "Vind de bij elkaar horende symbolen.";
        nl["Leerling.Puzzle.Schatkaart.Hint"] = "Tik twee kaarten om ze om te draaien.";
        nl["Leerling.Puzzle.Vuurtoren.Title"] = "Vuurtorenlampen";
        nl["Leerling.Puzzle.Vuurtoren.Lead"] = "Onthoud het lichtpatroon en tik het na.";
        nl["Leerling.Puzzle.Vuurtoren.Hint"] = "Kijk goed, daarna tik jij de lampen in dezelfde volgorde.";
        nl["Leerling.Puzzle.Vuurtoren.Watch"] = "Kijk goed…";
        nl["Leerling.Puzzle.Vuurtoren.YourTurn"] = "Jouw beurt";
        nl["Leerling.Puzzle.Vuurtoren.Done"] = "Goed gedaan. Het patroon klopt.";
        nl["Leerling.Puzzle.Vuurtoren.Lamp"] = "Lamp {0}";
        // —— Pauze-eiland chips ——
        nl["Leerling.Island.Title"] = "Pauze-eiland";
        nl["Leerling.Island.Lead"] = "Even uitrusten. Waar word jij blij van?";
        nl["Leerling.Island.Likes"] = "Wat vind jij leuk?";
        nl["Leerling.Island.Dislikes"] = "Wat vind je níet leuk?";
        nl["Leerling.Island.Continue"] = "Klaar, verder";
        nl["Leerling.Island.ProgressLabel"] = "Voortgang reis";
        nl["Leerling.Island.ToWorld3"] = "Door naar wereld 3";
        nl["Leerling.Island.NameRejected"] = "Dat lijkt op een naam. Kies liever een knop.";
        nl["Leerling.Island.InvalidOther"] = "Gebruik alleen letters, spaties of een streepje (max. 24).";
        nl["Leerling.Island.Bubble"] = "Even uitrusten op het eiland. Waar word jij blij van?";
        nl["Leerling.Island.Progress"] = "{0} van {1} klaar";
        nl["Leerling.Island.Between"] = "Pauze tussen wereld {0} en {1}";
        nl["Leerling.Chip.Sport"] = "Sport";
        nl["Leerling.Chip.Buiten"] = "Buiten zijn";
        nl["Leerling.Chip.Dieren"] = "Dieren";
        nl["Leerling.Chip.Gamen"] = "Gamen";
        nl["Leerling.Chip.Tekenen"] = "Tekenen";
        nl["Leerling.Chip.Muziek"] = "Muziek";
        nl["Leerling.Chip.Koken"] = "Koken of bakken";
        nl["Leerling.Chip.FietsenRepareren"] = "Fietsen repareren";
        nl["Leerling.Chip.Bouwen"] = "Bouwen & knutselen";
        nl["Leerling.Chip.Techniek"] = "Techniek";
        nl["Leerling.Chip.Lezen"] = "Lezen";
        nl["Leerling.Chip.Dansen"] = "Dansen";
        nl["Leerling.Chip.Theater"] = "Theater";
        nl["Leerling.Chip.Filmpjes"] = "Filmpjes maken";
        nl["Leerling.Chip.Mode"] = "Mode";
        nl["Leerling.Chip.KleineKinderen"] = "Kleine kinderen";
        nl["Leerling.Chip.Natuur"] = "Natuur";
        nl["Leerling.Chip.Autos"] = "Auto's & motoren";
        nl["Leerling.Chip.Computers"] = "Computers";
        nl["Leerling.Chip.Puzzels"] = "Puzzels";
        nl["Leerling.Chip.Rekenen"] = "Rekenen";
        nl["Leerling.Chip.Talen"] = "Talen";
        nl["Leerling.Chip.Reizen"] = "Reizen";
        nl["Leerling.Chip.Programmeren"] = "Programmeren";
        nl["Leerling.Chip.VoorDeKlas"] = "Voor de klas praten";
        nl["Leerling.Chip.LangStilzitten"] = "Lang stilzitten";
        nl["Leerling.Chip.HardWerkenKou"] = "Hard werken in de kou";
        nl["Leerling.Chip.VeelLezen"] = "Veel lezen";
        nl["Leerling.Chip.AlleenWerken"] = "Alleen werken";
        nl["Leerling.Chip.DrukLawaai"] = "Druk en lawaai";
        nl["Leerling.Chip.ViesWorden"] = "Vies worden";

        nl["Leerling.Placeholder.Q.koraalrif.1"] = "Ik vind het fijn om nieuwe mensen te leren kennen.";
        nl["Leerling.Placeholder.Q.koraalrif.2"] = "Ik heb graag een plan voordat ik iets doe.";
        nl["Leerling.Placeholder.Q.koraalrif.3"] = "Ik blijf rustig als er iets tegenzit.";
        nl["Leerling.Placeholder.Q.schatgrot.1"] = "Ik wil graag weten hoe dingen werken.";
        nl["Leerling.Placeholder.Q.schatgrot.2"] = "Ik bedenk graag zelf iets nieuws.";
        nl["Leerling.Placeholder.Q.schatgrot.3"] = "Ik help anderen graag.";
        nl["Leerling.Placeholder.Q.vuurtoren.1"] = "Ik wil later iets doen waar de wereld beter van wordt.";
        nl["Leerling.Placeholder.Q.vuurtoren.2"] = "Ik vind het belangrijk dat iedereen eerlijk is.";
        nl["Leerling.Placeholder.Q.vuurtoren.3"] = "Ik wil graag vrijheid om zelf te kiezen.";
        nl["Leerling.Placeholder.Q.lagune.1"] = "Ik voel me thuis in een klein team.";
        nl["Leerling.Placeholder.Q.lagune.2"] = "Ik vind duidelijke afspraken fijn.";
        nl["Leerling.Placeholder.Q.lagune.3"] = "Ik wil graag afwisseling in wat ik doe.";
        nl["Leerling.Placeholder.Imagine.koraalrif.1"] = "Stel je voor… je komt in een nieuwe klas. Je praat meteen met iemand die je nog niet kent.";
        nl["Leerling.Placeholder.Imagine.koraalrif.2"] = "Stel je voor… je hebt een project. Je schrijft eerst op wat je gaat doen.";
        nl["Leerling.Placeholder.Imagine.koraalrif.3"] = "Stel je voor… je wedstrijd gaat niet goed. Je blijft toch vriendelijk.";
        nl["Leerling.Placeholder.Imagine.schatgrot.1"] = "Stel je voor… je ziet een filmpje over een vulkaan. Daarna zoek je er nog drie op.";
        nl["Leerling.Placeholder.Imagine.schatgrot.2"] = "Stel je voor… je bouwt iets van karton dat nog niemand heeft bedacht.";
        nl["Leerling.Placeholder.Imagine.schatgrot.3"] = "Stel je voor… een klasgenoot snapt de som niet. Jij legt het uit.";
        nl["Leerling.Placeholder.Imagine.vuurtoren.1"] = "Stel je voor… je school houdt een actie voor de voedselbank. Jij wilt meteen meedoen.";
        nl["Leerling.Placeholder.Imagine.vuurtoren.2"] = "Stel je voor… iemand liegt over een spel. Jij vindt dat niet oké.";
        nl["Leerling.Placeholder.Imagine.vuurtoren.3"] = "Stel je voor… je mag zelf kiezen welk klusje je doet. Dat vind je fijn.";
        nl["Leerling.Placeholder.Imagine.lagune.1"] = "Stel je voor… je werkt met drie vrienden aan een poster. Dat voelt goed.";
        nl["Leerling.Placeholder.Imagine.lagune.2"] = "Stel je voor… de leraar zegt precies wat er moet gebeuren. Dat helpt jou.";
        nl["Leerling.Placeholder.Imagine.lagune.3"] = "Stel je voor… elke week doe je iets anders. Saai wordt het nooit.";

        nl["Leerling.Vakken.Title"] = "Vakkentest";
        nl["Leerling.Vakken.Kicker"] = "Even andere vragen";
        nl["Leerling.Vakken.Heading"] = "Hoe vind jij je vakken?";
        nl["Leerling.Vakken.Intro1"] = "Kies per vak twee antwoorden. Er is geen goed of fout.";
        nl["Leerling.Vakken.Intro2"] = "Nog {0} vakken. Hetzelfde: hoe leuk en hoe goed ben je erin?";
        nl["Leerling.Vakken.Leuk"] = "Hoe leuk vind ik het?";
        nl["Leerling.Vakken.Goed"] = "Hoe goed ben ik erin?";
        nl["Leerling.Vakken.ScaleLow"] = "Niet zo";
        nl["Leerling.Vakken.ScaleHigh"] = "Heel erg";
        nl["Leerling.Vakken.PageRemaining"] = "Nog {0} vakken op deze pagina";
        nl["Leerling.Vakken.PageAllDone"] = "Alles ingevuld";
        nl["Leerling.Vakken.PageOf"] = "Pagina {0} van {1}";
        nl["Leerling.Vakken.PageProgressCount"] = "{0}/{1}";
        nl["Leerling.Vakken.Progress"] = "Voortgang reis";
        nl["Leerling.Vakken.Bubble"] = "Nog 6 vakken… je bent bijna klaar!";
        nl["Leerling.Vakken.Bubble.Progress"] = "Nog {0} vakken op deze pagina…";
        nl["Leerling.Vakken.Bubble.PageDone"] = "Alles ingevuld op deze pagina. Ga maar door!";
        nl["Leerling.Vakken.Back"] = "← Terug";
        nl["Leerling.Vakken.Next"] = "Zwem verder →";
        nl["Leerling.Vakken.Finish"] = "Klaar!";
        nl["Leerling.Vakken.SaveFailed"] = "Opslaan lukte niet. Probeer het nog eens.";
        nl["Leerling.Vakken.Subject.rekenen"] = "Rekenen";
        nl["Leerling.Vakken.Subject.lezen"] = "Lezen";
        nl["Leerling.Vakken.Subject.spelling"] = "Spelling";
        nl["Leerling.Vakken.Subject.taal"] = "Taal";
        nl["Leerling.Vakken.Subject.engels"] = "Engels";
        nl["Leerling.Vakken.Subject.schrijven"] = "Schrijven";
        nl["Leerling.Vakken.Subject.aardrijkskunde"] = "Aardrijkskunde";
        nl["Leerling.Vakken.Subject.geschiedenis"] = "Geschiedenis";
        nl["Leerling.Vakken.Subject.natuur-techniek"] = "Natuur & techniek";
        nl["Leerling.Vakken.Subject.tekenen"] = "Tekenen/handvaardigheid";
        nl["Leerling.Vakken.Subject.handvaardigheid"] = "Handvaardigheid";
        nl["Leerling.Vakken.Subject.muziek"] = "Muziek";
        nl["Leerling.Vakken.Subject.gym"] = "Gym";

        nl["Leraar.LoginPause.Title"] = "Inloggen gepauzeerd";
        nl["Leraar.LoginPause.Body"] = "Er waren te veel foute codes. Inloggen staat tijdelijk stil.";
        nl["Leraar.LoginPause.Clear"] = "Pauze opheffen";

        // —— Admin Scholen ——
        nl["AdminScholen.Nav"] = "Scholen";
        nl["AdminScholen.ListTitle"] = "Scholen";
        nl["AdminScholen.ListLead"] = "Maak scholen aan, registreer de verwerkersovereenkomst en nodig schoolbeheerders uit.";
        nl["AdminScholen.Add"] = "School toevoegen";
        nl["AdminScholen.Col.Name"] = "Naam";
        nl["AdminScholen.Col.City"] = "Plaats";
        nl["AdminScholen.Col.Brin"] = "BRIN";
        nl["AdminScholen.Col.Status"] = "Status";
        nl["AdminScholen.Col.Agreement"] = "Verwerkersovereenkomst";
        nl["AdminScholen.Col.Classes"] = "Klassen";
        nl["AdminScholen.Col.Teachers"] = "Leraren";
        nl["AdminScholen.Status.Active"] = "Actief";
        nl["AdminScholen.Status.Inactive"] = "Inactief";
        nl["AdminScholen.Agreement.Missing"] = "Ontbreekt";
        nl["AdminScholen.Empty"] = "Nog geen scholen.";
        nl["AdminScholen.Drawer.Title"] = "School toevoegen";
        nl["AdminScholen.Field.Name"] = "Naam";
        nl["AdminScholen.Field.City"] = "Plaats";
        nl["AdminScholen.Field.Brin"] = "BRIN (optioneel)";
        nl["AdminScholen.Field.Domains"] = "E-maildomeinen";
        nl["AdminScholen.Field.DomainsHelp"] = "Bijv. voorbeeldcollege.nl — komma of Enter om toe te voegen.";
        nl["AdminScholen.Field.Active"] = "Actief";
        nl["AdminScholen.Save"] = "Opslaan";
        nl["AdminScholen.Cancel"] = "Annuleren";
        nl["AdminScholen.Drawer.SaveAndAccounts"] = "Opslaan en door naar accounts";
        nl["AdminScholen.Drawer.SaveOnly"] = "Alleen opslaan";
        nl["AdminScholen.Drawer.Later"] = "Later doen";
        nl["AdminScholen.Drawer.SaveFailed"] = "Opslaan mislukt.";
        nl["AdminScholen.Detail.Title"] = "School";
        nl["AdminScholen.Tab.Details"] = "Gegevens";
        nl["AdminScholen.Tab.Agreement"] = "Verwerkersovereenkomst";
        nl["AdminScholen.Tab.Admins"] = "Schoolbeheerders";
        nl["AdminScholen.Tab.Overview"] = "Overzicht";
        nl["AdminScholen.Agreement.Note"] = "De school is verwerkingsverantwoordelijke, Lobsy is verwerker.";
        nl["AdminScholen.Agreement.Date"] = "Ondertekend op";
        nl["AdminScholen.Agreement.Version"] = "Versie";
        nl["AdminScholen.Agreement.Save"] = "Registreren";
        nl["AdminScholen.Invite.Title"] = "Schoolbeheerder uitnodigen";
        nl["AdminScholen.Invite.Name"] = "Naam";
        nl["AdminScholen.Invite.Email"] = "E-mail";
        nl["AdminScholen.Invite.Send"] = "Uitnodigen";
        nl["AdminScholen.Invite.MfaOn"] = "2FA actief";
        nl["AdminScholen.Invite.MfaOff"] = "2FA ontbreekt";
        nl["AdminScholen.Field.School"] = "School";
        nl["AdminScholen.Accounts.Lead"] = "Nodig schoolbeheerders en leraren uit. Zij regelen 2FA zelf bij eerste inlog.";
        nl["AdminScholen.Accounts.CreateTitle"] = "Account aanmaken";
        nl["AdminScholen.Accounts.SchoolAdmin"] = "Schoolbeheerder";
        nl["AdminScholen.Accounts.TeacherRole"] = "Leraar";
        nl["AdminScholen.Accounts.Teachers"] = "Leraren (optioneel)";
        nl["AdminScholen.Accounts.TeachersHelp"] = "Eén e-mailadres per regel";
        nl["AdminScholen.Accounts.TwoFaNote"] = "Schoolbeheerders en leraren stellen 2FA zelf in bij de eerste inlog.";
        nl["AdminScholen.Accounts.Send"] = "Uitnodigingen versturen";
        nl["AdminScholen.Accounts.ListTitle"] = "Accounts van scholen";
        nl["AdminScholen.Accounts.PickSchool"] = "Kies eerst een school.";
        nl["AdminScholen.Accounts.Sent"] = "Uitnodigingen verstuurd.";
        nl["AdminScholen.Deactivate"] = "School deactiveren";
        nl["AdminScholen.Deactivate.Confirm"] = "Weet je zeker dat je deze school wilt deactiveren? Staff en leerlingen kunnen niet meer inloggen. Data blijft tot de bewaartermijn.";
        nl["AdminScholen.Overview.Classes"] = "Klassen";
        nl["AdminScholen.Overview.Codes"] = "Codes";
        nl["AdminScholen.Overview.Completed"] = "Afgerond";
        nl["AdminScholen.Settings.Group"] = "Scholen";
        nl["AdminScholen.Settings.Enabled"] = "Scholen inschakelen";
        nl["AdminScholen.Settings.EnabledHelp"] = "Zet scholen, leraren en leerlingen aan of uit. Bewaartermijn blijft altijd draaien.";
        nl["AdminScholen.Settings.PerCode"] = "Resultaten per code voor schoolbeheerder";
        nl["AdminScholen.Settings.PerCodeHelp"] = "Schoolbeheerders zien resultaten per code. Uit: alleen totalen per klas (vanaf 5 leerlingen). Leraren zien altijd hun eigen klas.";
        nl["AdminScholen.Settings.Retention"] = "Bewaartermijn-afkapdatum";
        nl["AdminScholen.Settings.RetentionHelp"] = "Op deze dag worden alle leerlinggegevens van het afgelopen schooljaar verwijderd. Anonieme totalen blijven.";
        nl["AdminScholen.Settings.Month"] = "Maand";
        nl["AdminScholen.Settings.Day"] = "Dag";
        nl["AdminScholen.Settings.Impact"] = "Dit verwijdert bij de volgende run de gegevens van {0} klassen.";
        nl["AdminScholen.Settings.ImpactConfirm"] = "Weet je zeker dat je de afkapdatum wilt vervroegen?";
        nl["AdminScholen.Nav.Report"] = "Scholen-rapportage";
        nl["AdminScholen.Nav.Downloads"] = "Downloads";
        nl["AdminScholen.DownloadsLead"] = "School-downloads uit het AVG-log (exports, codelijsten, paspoorten).";
        nl["AdminScholen.Report.Title"] = "Scholen-rapportage";
        nl["AdminScholen.Report.Lead"] = "Anonieme totalen (k≥5) per schooljaar. Geen koppeling naar codes of leerlingen.";
        nl["AdminScholen.Report.LoadFailed"] = "Het rapport kon niet geladen worden. Probeer het opnieuw.";
        nl["AdminScholen.Report.Tab.Overview"] = "Overzicht";
        nl["AdminScholen.Report.Tab.Retention"] = "Bewaartermijn";
        nl["AdminScholen.Report.Filter.Year"] = "Schooljaar";
        nl["AdminScholen.Report.Filter.School"] = "School";
        nl["AdminScholen.Report.Filter.AllSchools"] = "Alle scholen";
        nl["AdminScholen.Report.Filter.Level"] = "Niveau";
        nl["AdminScholen.Report.Filter.Leerjaar"] = "Leerjaar";
        nl["AdminScholen.Report.Filter.QuestionSet"] = "Vragenlijst";
        nl["AdminScholen.Report.Kpi.Schools"] = "Scholen actief";
        nl["AdminScholen.Report.Kpi.Classes"] = "Klassen";
        nl["AdminScholen.Report.Kpi.Started"] = "Leerlingen gestart";
        nl["AdminScholen.Report.Kpi.Completed"] = "Afgerond";
        nl["AdminScholen.Report.Lt5"] = "< 5";
        nl["AdminScholen.Report.Riasec"] = "RIASEC top-3";
        nl["AdminScholen.Report.Values"] = "Top drijfveren";
        nl["AdminScholen.Report.Culture"] = "Top sfeer";
        nl["AdminScholen.Report.DreamJobs"] = "Droombanen top-10";
        nl["AdminScholen.Report.PerLevel"] = "Per niveau / leerjaar";
        nl["AdminScholen.Report.Export"] = "CSV exporteren";
        nl["AdminScholen.Report.Refresh"] = "Totalen nu bijwerken";
        nl["AdminScholen.Report.CsvHelp"] = "CSV bevat alleen aggregaten. Waarde \"< 5\" wanneer de telling onder de drempel ligt.";
        nl["AdminScholen.Retention.Next"] = "Volgende afkapdatum";
        nl["AdminScholen.Retention.Runs"] = "Laatste runs";
        nl["AdminScholen.Retention.DryRun"] = "Nu uitvoeren (proefdraai)";
        nl["AdminScholen.Retention.DryRunResult"] = "Proefdraai: {0} klassen, {1} codes, {2} resultaten zouden worden verwijderd.";
        nl["AdminScholen.Delete.Title"] = "School verwijderen";
        nl["AdminScholen.Delete.Help"] = "Maakt anonieme totalen, verwijdert alle klassen/codes/resultaten en staff-accounts, en deactiveert de school. Typ de schoolnaam ter bevestiging.";
        nl["AdminScholen.Delete.Confirm"] = "Schoolnaam";
        nl["AdminScholen.Delete.Action"] = "School verwijderen";
    }

    /// <summary>English pupil/school copy where NL scholen strings would otherwise leak through fallback.</summary>
    public static void MergeEn(Dictionary<string, string> en)
    {
        var registry = new PupilQuestionSetRegistry();
        var g78V2Total = PupilG78SessionCopy.TotalQuestions(registry, PupilG78ScoringVersions.V2);
        var g78V3Total = PupilG78SessionCopy.TotalQuestions(registry, PupilG78ScoringVersions.V3);
        var g78V2Island = PupilG78SessionCopy.IslandCheckpointAnswered(PupilG78ScoringVersions.V2);
        var g78V3Island = PupilG78SessionCopy.IslandCheckpointAnswered(PupilG78ScoringVersions.V3);

        en["Leerling.Start.NoteTime"] = "Takes " + PupilSessionDuration.Groep78En + ".";
        en["Leerling.Start.NoteTime.G78V3"] = "Takes " + PupilSessionDuration.Groep78V3En + ".";
        en["Leerling.MboHbo.Start.NoteTime"] = "Takes " + PupilSessionDuration.MboHboEn + ".";

        en["School.Class.SetNote.G78.Body"] =
            $"{g78V3Total} questions (No … Yes!) · 1 pause island · {PupilSessionDuration.Groep78V3En}.";
        en["School.Class.SetNote.G78.Body.V2"] =
            $"{g78V2Total} questions (No … Yes!) · 1 pause island · {PupilSessionDuration.Groep78En}.";
        en["School.Class.SetNote.MboHbo.Body"] =
            "5 tests (subjects, interest, skills, jobs, values) · " + PupilSessionDuration.MboHboEn + ".";
        en["School.Class.SetNote.Shared"] =
            "Every pupil code in this class gets this questionnaire. Pupils do not choose it themselves.";

        en["Leerling.Login.Error.Cooldown"] =
            "Short break. Try again in a quarter of an hour or ask your teacher.";
        en["Leerling.Login.Error.Cooldown.Vo"] =
            "Short break. Try again in a quarter of an hour or ask your teacher.";

        en["Leerling.G78.Island.MetaProgress"] = $"{g78V2Island} of {g78V2Total} done";
        en["Leerling.G78.Island.MetaProgress.G78V3"] = $"{g78V3Island} of {g78V3Total} done";
        en["Leerling.G78.Island.JourneyMeta.G78V3"] =
            $"<b>Pause island</b> · {g78V3Island} of {g78V3Total} done · short rest · step {{0}} of 2";
    }

    /// <summary>Pupil-tile words for value and culture codes, in every language.</summary>
    public static void MergeDimensions(
        Dictionary<string, string> nl,
        Dictionary<string, string> en,
        Dictionary<string, string> pl,
        Dictionary<string, string> ro,
        Dictionary<string, string> ar)
    {
        void Add(string key, string nlText, string enText, string plText, string roText, string arText)
        {
            nl[key] = nlText;
            en[key] = enText;
            pl[key] = plText;
            ro[key] = roText;
            ar[key] = arText;
        }

        Add("Leerling.Reis.Retry", "Opnieuw proberen", "Try again", "Spróbuj ponownie", "Încearcă din nou", "حاول مرة أخرى");
        Add(
            "Leerling.Reis.ResultBuildFailed",
            "Er ging iets mis bij het maken van je verhaal. Je antwoorden zijn bewaard. Vraag je juf of meester om hulp of probeer het later nog eens.",
            "Something went wrong making your story. Your answers are saved. Ask your teacher for help or try again later.",
            "Coś poszło nie tak przy tworzeniu twojej historii. Twoje odpowiedzi są zapisane. Poproś nauczyciela o pomoc lub spróbuj później.",
            "Ceva nu a mers la construirea poveștii tale. Răspunsurile tale sunt salvate. Cere ajutorul profesorului sau încearcă mai târziu.",
            "حدث خطأ أثناء إعداد قصتك. إجاباتك محفوظة. اطلب المساعدة من معلمك أو حاول لاحقًا.");
        Add("Leerling.Reis.RetryResult", "Probeer opnieuw", "Try again", "Spróbuj ponownie", "Încearcă din nou", "حاول مرة أخرى");
        Add("Leerling.Reis.More", "Meer uitleg", "More help", "Więcej pomocy", "Mai mult ajutor", "مزيد من الشرح");
        Add("Leerling.Login.AlreadyTitle", "Je bent al ingelogd", "You are already logged in", "Jesteś już zalogowany", "Ești deja conectat", "أنت مسجّل الدخول بالفعل");
        Add("Leerling.Vo.PartBreak.DocumentTitle", "Deel 1 is klaar", "Part 1 is done", "Część 1 gotowa", "Partea 1 e gata", "انتهى الجزء 1");
        Add("Leraar.DreamJobs.NotFilled", "Nog niet ingevuld", "Not filled in yet", "Jeszcze nie wypełnione", "Încă necompletat", "لم يُملأ بعد");
        Add("Leerling.Coach.Close", "Tip sluiten", "Close the tip", "Zamknij podpowiedź", "Închide sfatul", "أغلق التلميح");
        Add("Leerling.Wereld.HeaderGrade", "Groep 7 en 8", "Year 7 and 8", "Klasa 7 i 8", "Clasa a 7-a și a 8-a", "الصف 7 و8");
        Add("Leerling.Wereld.Title", "Kies jouw wereld", "Choose your world", "Wybierz swój świat", "Alege-ți lumea", "اختر عالمك");
        Add("Leerling.Wereld.Heading", "Kies jouw wereld.", "Choose your world.", "Wybierz swój świat.", "Alege-ți lumea.", "اختر عالمك.");
        Add("Leerling.Wereld.Lead", "Kies wat jij mooi vindt. Tik op een wereld.", "Pick what you like. Tap a world.", "Wybierz to, co lubisz. Dotknij świata.", "Alege ce-ți place. Atinge o lume.", "اختر ما يعجبك. اضغط على عالم.");
        Add("Leerling.Wereld.ReadAloud", "Lees voor", "Read aloud", "Czytaj na głos", "Citește cu voce tare", "اقرأ بصوت");
        Add("Leerling.Wereld.ChooseGo", "Kies deze wereld", "Choose this world", "Wybierz ten świat", "Alege această lume", "اختر هذا العالم");
        Add("Leerling.Wereld.SameBold", "Zelfde vragen en spellen, alleen een andere wereld.", "Same questions and games, just a different world.", "Te same pytania i gry, inny świat.", "Aceleași întrebări și jocuri, altă lume.", "نفس الأسئلة والألعاب، عالم مختلف فقط.");
        Add("Leerling.Wereld.SameRest", "Wisselen kan later altijd, via Pauze. Je antwoorden blijven bewaard.", "You can switch later via Pause. Your answers stay saved.", "Możesz zmienić później przez Pauzę. Odpowiedzi zostają.", "Poți schimba mai târziu prin Pauză. Răspunsurile rămân.", "يمكنك التبديل لاحقاً عبر الإيقاف. تبقى إجاباتك محفوظة.");
        Add("Leerling.Wereld.Zee.Title", "Zee-expeditie", "Sea expedition", "Wyprawa morska", "Expediție pe mare", "رحلة بحرية");
        Add("Leerling.Wereld.Zee.Desc", "Varen langs riffen, grotten en een vuurtoren. Stoer en avontuurlijk.", "Sail past reefs, caves and a lighthouse. Bold and adventurous.", "Żeglowanie obok raf, jaskiń i latarni. Odważnie i pełne przygód.", "Pe lângă recife, peșteri și un far. Curajos și plin de aventură.", "إبحار بجانب الشعاب والكهوف ومنارة. جريء ومغامر.");
        Add("Leerling.Wereld.Tuin.Title", "Eilandtuin", "Island garden", "Ogród na wyspie", "Grădina insulei", "حديقة الجزيرة");
        Add("Leerling.Wereld.Tuin.Desc", "Bloemen, koraal en warme baaien. Kleurrijk en zonnig.", "Flowers, coral and warm bays. Colourful and sunny.", "Kwiaty, koral i ciepłe zatoki. Kolorowo i słonecznie.", "Flori, corali și golfuri calde. Colorat și însorit.", "زهور ومرجان وخلجان دافئة. ملون ومشمس.");
        Add("Leerling.Wereld.Ster.Title", "Sterrenkust", "Star coast", "Gwiezdna wybrzeże", "Coastă stelară", "ساحل النجوم");
        Add("Leerling.Wereld.Ster.Desc", "Een rustige kust in de nacht. Je route is een sterrenbeeld.", "A calm coast at night. Your route is a constellation.", "Spokojne wybrzeże w nocy. Trasa to gwiazdozbiór.", "O coastă liniștită noaptea. Ruta ta e o constelație.", "ساحل هادئ في الليل. مسارك كوكبة.");
        Add("LeerlingPassport.FeatureDisabled",
            "Het DNA-paspoort is nog niet ingeschakeld op dit platform.",
            "The DNA passport is not enabled on this platform yet.",
            "Paszport DNA nie jest jeszcze włączony na tej platformie.",
            "Pașaportul DNA nu este încă activ pe această platformă.",
            "جواز الحمض النووي غير مفعّل على هذه المنصة بعد.");
        Add("LeerlingPassport.NotReady",
            "Je DNA-paspoort is er pas als je hele reis klaar is.",
            "Your DNA passport is ready when your whole journey is complete.",
            "Paszport DNA jest gotowy, gdy cała twoja podróż jest ukończona.",
            "Pașaportul DNA e gata când întreaga ta călătorie e completă.",
            "جواز الحمض النووي يصبح جاهزاً عندما تكتمل رحلتك بالكامل.");
        Add("LeerlingPassport.ContinueJourney",
            "Verder met je reis",
            "Continue your journey",
            "Kontynuuj podróż",
            "Continuă călătoria",
            "تابع رحلتك");
        Add("Leerling.Coach.Start", "Klaar voor de reis?", "Ready for the trip?", "Gotowy na podróż?", "Gata de drum?", "هل أنت مستعد للرحلة؟");
        Add("Leerling.Coach.Reis", "Kies wat bij je past.", "Choose what fits you.", "Wybierz to, co do ciebie pasuje.", "Alege ce ți se potrivește.", "اختر ما يناسبك.");
        Add("Leerling.Coach.Part", "Goed gedaan!", "Well done!", "Dobra robota!", "Bravo!", "أحسنت!");
        Add("Leerling.Coach.Stop", "Tot snel!", "See you soon!", "Do zobaczenia!", "Pe curând!", "إلى اللقاء!");
        Add("Leerling.Coach.Back", "Je bent er weer.", "You are back.", "Znowu tu jesteś.", "Ai revenit.", "لقد عدت.");
        Add("Leerling.Coach.Island", "Even pauze. Je doet het goed.", "A short break. You are doing well.", "Krótka przerwa. Dobrze ci idzie.", "O pauză scurtă. Te descurci bine.", "استراحة قصيرة. أنت تبلي حسناً.");
        Add("Leerling.Coach.Story", "Kijk, dit ben jij.", "Look, this is you.", "Spójrz, to ty.", "Uite, acesta ești tu.", "انظر، هذا أنت.");
        Add("Leerling.Coach.Dream", "Welk beroep past bij jou?", "Which job fits you?", "Jaki zawód do ciebie pasuje?", "Ce meserie ți se potrivește?", "أي مهنة تناسبك؟");
        Add("School.Dim.Val.Autonomy", "Zelf kiezen", "Choose for yourself", "Sam wybierasz", "Alegi singur", "تختار بنفسك");
        Add("School.Dim.Val.Connection", "Samen met anderen", "Together with others", "Razem z innymi", "Împreună cu alții", "مع الآخرين");
        Add("School.Dim.Val.Achievement", "Iets goed afmaken", "Finish something well", "Dobrze coś kończysz", "Termini ceva bine", "تنهي شيئاً جيداً");
        Add("School.Dim.Val.Stability", "Rust en duidelijkheid", "Calm and clear", "Spokój i jasność", "Liniște și claritate", "هدوء ووضوح");
        Add("School.Dim.Val.Impact", "Verschil maken", "Make a difference", "Robisz różnicę", "Faci o diferență", "تصنع فرقاً");
        Add("School.Dim.Cult.Autonomy", "Zelfstandig en vrij", "Free to choose", "Sam i swobodnie", "Liber să alegi", "حر في الاختيار");
        Add("School.Dim.Cult.Informal", "Informeel en open", "Informal and open", "Swobodnie i otwarcie", "Liber și deschis", "غير رسمي ومنفتح");
        Add("School.Dim.Cult.Collaboration", "Samen in een team", "Together in a team", "Razem w zespole", "Împreună în echipă", "معاً في فريق");
        Add("School.Dim.Cult.Flexibility", "Flexibel en soepel", "Plans can change", "Elastycznie", "Planuri se pot schimba", "خطط يمكن أن تتغير");
        Add("School.Dim.Cult.Innovation", "Ruimte voor ideeën", "Room for new ideas", "Miejsce na pomysły", "Loc pentru idei", "مساحة للأفكار");
        Add("School.Dim.Cult.PeopleFirst", "Klein groepje, rustig", "Small group, calm", "Mała grupa, spokojnie", "Grup mic, liniștit", "مجموعة صغيرة وهادئة");
    }

    /// <summary>True when the key belongs to the Dutch-only Scholen modules (D12).</summary>
    public static bool IsNlOnlyPrefix(string key) =>
        key.StartsWith("School.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("Leraar.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("Leerling.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("LeerlingQ.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("LeerlingStory.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("LeerlingDroom.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("LeerlingPdf.", StringComparison.OrdinalIgnoreCase)
        || key.StartsWith("AdminScholen.", StringComparison.OrdinalIgnoreCase);
}
