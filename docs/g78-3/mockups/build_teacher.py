# Bouwt de drie leraar-mockups (CONCEPT) met de echte CSS van de app (site/css/...).
import html
E=html.escape
CLASS="Klas 7A"
HEAD='''<!DOCTYPE html><html lang="nl"><head><meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
<title>CONCEPT · {title} · Lobsy</title>
<link rel="stylesheet" href="css/tokens.css" /><link rel="stylesheet" href="css/app.min.css" />
<link rel="stylesheet" href="css/features/stijl-a.css" /><link rel="stylesheet" href="css/features/form-fields.css" />
<link rel="stylesheet" href="css/features/enterprise-ui.css" /><link rel="stylesheet" href="css/features/scholen.css" />
<link rel="stylesheet" href="css/features/leerling-paspoort-g78.css" /><link rel="stylesheet" href="css/features/lobsy-coach-variant-b.css" />
<link rel="stylesheet" href="css/features/lobsy-coach-ssr-chrome.css" /><link rel="stylesheet" href="css/features/lobsy-assistant-panel.css" />
<style>
/* ===== CONCEPT-toevoegingen (alleen deze regels zijn nieuw; de rest is de echte app-CSS) ===== */
.mock-flag{display:block;text-align:center;background:#fbf3dc;border-bottom:1px solid #e3cf94;color:#5b4310;font:700 11px/1.3 "Nunito Sans",sans-serif;padding:5px 10px;letter-spacing:.04em}
.sch-flag-chip{display:inline-flex;align-items:center;gap:.3rem;margin-top:.35rem;padding:.12rem .5rem;border-radius:999px;background:#f8efd4;border:1px solid #e3cf94;color:#5b4310;font-size:.72rem;font-weight:700;line-height:1.25}
.sch-flag-chip::before{content:"";width:.45rem;height:.45rem;border-radius:50%;background:#c9a24a;flex:none}
.sch-class-status-legend__swatch--soft{background:#c9a24a}
.sch-soft-note{background:linear-gradient(180deg,#fffaf0,#fbf3dc);border:1px solid #e3cf94;border-radius:14px;padding:1rem 1.1rem;margin:0 0 1rem}
.sch-soft-note h2{margin:0 0 .35rem;font-size:1.05rem;color:#0a2044}
.sch-soft-note p{margin:.25rem 0}
.sch-soft-note__actions{display:flex;flex-wrap:wrap;gap:.6rem;align-items:center;margin-top:.8rem}
.sch-soft-note .btn-compact--gold{min-height:44px}
@media(min-width:1024px){.sch-shell .lobsy-coach-dock--variant-b .lobsy-coach-dock__btn--lobster-b{width:96px;height:120px;overflow:visible}.sch-shell .lobsy-coach-dock--variant-b .lobsy-coach-dock__lobster{height:120px;max-width:96px}}
.sch-skel{height:.7rem;border-radius:6px;background:#efe9da;margin:.55rem 0}
.sch-dialog h2{margin:0 0 .5rem;font-size:1.1rem;color:#0a2044}
.sch-dialog{background:#fffaf0;border:1px solid #e3cf94;box-shadow:0 12px 36px rgba(10,32,68,.18)}
.sch-dialog button,.sch-soft-note a{font-family:inherit}
.sch-dialog__actions{display:flex;flex-wrap:wrap;gap:.6rem;margin-top:1rem}
@media(max-width:640px){.sch-dialog__actions .btn-primary,.sch-dialog__actions .btn-compact{width:100%}}
</style></head><body>
<span class="mock-flag">CONCEPT · zo kan het eruitzien · geen echte leerlingen · geen losse antwoorden zichtbaar</span>
<div class="sch-shell" lang="nl">
<header class="sch-topbar"><a class="sch-topbar__brand" href="#">Lobsy voor scholen</a><div class="sch-topbar__scope"><div class="sch-topbar__scope-text"><span class="sch-topbar__scope-name">Basisschool De Regenboog</span><span class="sch-topbar__scope-role">Leraar</span></div></div><div class="sch-topbar__account"><span class="sch-topbar__role">Leraar</span><a class="sch-topbar__link" href="#">Uitloggen</a></div></header>
<div class="sch-body">
<aside class="sch-sidebar" aria-label="Hoofdmenu">
<p class="sch-sidebar__group">Mijn klas</p><ul class="sch-sidebar__list">
<li><a class="sch-sidebar__link{a1}" href="#">Klasoverzicht</a></li><li><a class="sch-sidebar__link{a2}" href="#">Leerlingcodes</a></li><li><a class="sch-sidebar__link" href="#">Groepsresultaten</a></li><li><a class="sch-sidebar__link" href="#">Droombanen</a></li></ul>
<p class="sch-sidebar__group">In de les</p><ul class="sch-sidebar__list"><li><a class="sch-sidebar__link" href="#">Testvenster</a></li><li><a class="sch-sidebar__link" href="#">Codelijst &amp; lesbrief</a></li></ul>
<p class="sch-sidebar__group">Downloaden</p><ul class="sch-sidebar__list"><li><a class="sch-sidebar__link" href="#">Exporteren</a></li></ul>
<p class="sch-sidebar__group">Mijn klassen</p><ul class="sch-sidebar__list"><li><a class="sch-sidebar__link" href="#">Klas 7A</a></li></ul>
<div class="sch-sidebar__footer"><p class="sch-sidebar__note">Lobsy kent geen leerlingnamen. Alleen codes. De namenlijst houdt de school zelf.</p></div></aside>
<main class="sch-main">
'''
TAIL='''</main></div>
<nav class="sch-bottom-nav" aria-label="Hoofdmenu"><a class="sch-bottom-nav__item{b1}" href="#">Overzicht</a><a class="sch-bottom-nav__item{b2}" href="#">Codes</a><a class="sch-bottom-nav__item" href="#">Groep</a><a class="sch-bottom-nav__item" href="#">Meer</a></nav>
<footer class="sch-legal"><a href="#">Privacy</a><a href="#">Toegankelijkheid</a></footer>
<div class="lobsy-coach-dock lobsy-coach-dock--variant-b lobsy-coach-dock--has-nav" data-lobsy-coach data-ssr-coach="business"><p class="lobsy-coach-dock__teaser" role="status">Hoi! Ik help je op weg.</p><button type="button" class="lobsy-coach-dock__btn lobsy-coach-dock__btn--lobster-b" aria-label="Open Lobsy"><img class="lobsy-coach-dock__lobster" src="images/brand/lobsy-coach-b.png" alt="Lobsy" width="140" height="200" /></button></div>
{modal}
</div></body></html>'''

def page(title, body, a1="", a2="", b1="", b2="", modal=""):
    return (HEAD.replace("{title}",title).replace("{a1}",a1).replace("{a2}",a2)+body+TAIL.replace("{b1}",b1).replace("{b2}",b2).replace("{modal}",modal))

# ---------- b. klasoverzicht ----------
tiles=[("BRQ-4TN","done",0),("H7K-2MD","done",0),("T3X-9PA","done",1),("W5C-8LQ","done",0),("M2D-6RV","done",0),("P9F-3GH","done",0),
       ("Z4N-7BJ","done",0),("C8S-1WE","done",0),("L6Y-5KU","busy",0),("G1V-4QT","busy",0),("R3H-9DX","idle",0),("S7A-2FN","idle",0)]
lab={"done":"Klaar","busy":"Bezig","idle":"Nog niet gestart"}
t=""
for code,st,flag in tiles:
    inner=f'<span class="sch-class-status-tile__code">{code}</span><span class="sch-class-status-tile__state">{lab[st]}</span>'
    if flag: inner+='<span class="sch-flag-chip" data-testid="leraar-flag-chip">Misschien snel ingevuld</span>'
    tag=("a",' href="leraar-leerling.html"') if st=="done" else ("div","")
    t+=f'<{tag[0]} class="sch-class-status-tile sch-class-status-tile--{st}"{tag[1]}>{inner}</{tag[0]}>'
overview=f'''<header class="sch-page-header"><h1>{CLASS}</h1><p class="muted">Groep 8 · <span class="sch-pill sch-pill--ok">Vragenlijst groep 7/8 (80 vragen)</span> · 2026/2027 · 12 Codes</p>
<div class="sch-admin-toolbar sch-toolbar-wrap"><a class="btn-compact" href="#">Testvenster</a><a class="btn-compact btn-compact--gold" href="#">Exporteren</a></div></header>
<section class="sch-card sch-card--cream sch-class-status" data-testid="leraar-class-status"><h2>Zo staat de klas ervoor</h2>
<p class="sch-class-status__summary"><strong>8 van de 12 leerlingen zijn klaar. 2 zijn bezig. 2 moeten nog beginnen.</strong></p>
<div class="sch-class-status-tiles">{t}</div>
<div class="sch-class-status-legend"><span><i class="sch-class-status-legend__swatch sch-class-status-legend__swatch--done"></i>Klaar: tik om het paspoort te openen</span><span><i class="sch-class-status-legend__swatch sch-class-status-legend__swatch--busy"></i>Bezig</span><span><i class="sch-class-status-legend__swatch sch-class-status-legend__swatch--idle"></i>Nog niet gestart</span><span><i class="sch-class-status-legend__swatch sch-class-status-legend__swatch--soft"></i>Zacht signaal: misschien snel ingevuld</span></div></section>
<div class="sch-kpi-row sch-kpi-row--overview" data-testid="leraar-kpi-row">
<div class="ent-kpi-card"><p class="ent-kpi-card__label">Leerlingen</p><p class="ent-kpi-card__value">12</p></div>
<div class="ent-kpi-card"><p class="ent-kpi-card__label">Afgerond</p><p class="ent-kpi-card__value">8/12</p><p class="ent-kpi-card__subline muted">8 van 12 leerlingen</p><p class="ent-kpi-card__delta ent-kpi-card__delta--positive">67%</p></div>
<div class="ent-kpi-card"><p class="ent-kpi-card__label">Bezig</p><p class="ent-kpi-card__value">2</p></div>
<div class="ent-kpi-card"><p class="ent-kpi-card__label">Gem. tijd</p><p class="ent-kpi-card__value">24 min</p></div></div>
'''
open("site/leraar-klas.html","w").write(page("Klasoverzicht",overview,a1=" is-active",b1=" is-active"))

# ---------- c. leerlingdetail ----------
note='''<section class="sch-soft-note" data-testid="leraar-soft-note" role="note"><h2>Misschien snel ingevuld</h2>
<p>De antwoorden van deze leerling kwamen heel snel achter elkaar. Dat kan toeval zijn. Het paspoort past dan misschien minder goed.</p>
<p class="muted">De leerling heeft hier niets van gezien. Alleen een vriendelijke vraag van Lobsy. Je ziet geen losse antwoorden.</p>
<div class="sch-soft-note__actions"><a class="btn-compact btn-compact--gold" href="#bevestig" data-testid="leraar-redo-btn">Laat opnieuw doen</a><span class="muted">Dit hoeft niet. Je beslist zelf.</span></div></section>'''
detail=f'''<header class="sch-page-header" data-testid="leraar-code-detail"><p class="sch-breadcrumb"><a href="leraar-klas.html">{CLASS}</a> / <a href="#">Leerlingcodes</a> / T3X-9PA</p>
<h1>T3X-9PA</h1><p class="muted">Klas 7A · klaar op 04-12-2026 · 80 vragen · 6 min</p>
<div class="sch-admin-toolbar"><a class="btn-primary" href="#">PDF downloaden</a></div>
<p class="sch-banner-info">Je ziet een code, geen naam. Zoek de naam op je eigen lijst. Losse antwoorden zie je niet, alleen de uitkomst.</p>
<p class="muted">Weet je wie dit is? Kijk op je eigen codelijst.</p></header>
{note}
<section class="sch-card"><h2>Paspoort</h2><p class="muted">Hier staat het paspoort van de leerling, zoals het nu al is. In dit voorbeeld niet nagetekend.</p><div class="sch-skel" style="width:90%"></div><div class="sch-skel" style="width:75%"></div><div class="sch-skel" style="width:82%"></div><div class="sch-skel" style="width:60%"></div></section>
<section class="sch-card"><h2>Gespreksvragen</h2><ul><li>Wat herken je het meest in dit verhaal?</li><li>Welke hobby of activiteit past het best bij jou?</li></ul></section>
'''
modal='''<div class="sch-dialog-backdrop" role="presentation"><div class="sch-dialog" role="dialog" aria-modal="true" aria-labelledby="redo-title" data-testid="leraar-redo-dialog"><h2 id="redo-title">Weet je het zeker?</h2>
<p>De antwoorden van deze leerling worden gewist. De code blijft hetzelfde.</p>
<div class="sch-dialog__actions"><button type="button" class="btn-primary">Ja, opnieuw laten doen</button><button type="button" class="btn-compact">Annuleren</button></div></div></div>'''
open("site/leraar-leerling.html","w").write(page("Leerling T3X-9PA",detail,a2=" is-active",b2=" is-active"))
open("site/leraar-leerling-bevestig.html","w").write(page("Leerling T3X-9PA",detail,a2=" is-active",b2=" is-active",modal=modal))
