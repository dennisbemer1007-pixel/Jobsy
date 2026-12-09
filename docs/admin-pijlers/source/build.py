# -*- coding: utf-8 -*-
import os, json, html as H
HERE = os.path.dirname(os.path.abspath(__file__))

CSS = r"""
*{box-sizing:border-box}
:root{--bg:#f8f3e7;--card:#fffdf8;--line:#eadfc4;--line2:#f0e7d0;--gold:#c8a04a;--gold-d:#8a6a1f;--gold-bg:#fbf1d6;--navy:#0a2044;--ink:#2e2a22;--muted:#74694f;--ok:#4f7f45;--warn:#a8601a;--warn-bg:#fdf0dc}
html,body{margin:0;padding:0}
body{font-family:'Nunito','Inter',sans-serif;font-size:15px;line-height:1.45;color:var(--ink);background:var(--bg);position:relative}
h1,h2,h3{font-family:'Fraunces',Georgia,serif;color:var(--navy);margin:0;font-weight:700}
a{color:inherit;text-decoration:none}
.top{display:flex;align-items:center;gap:18px;height:50px;padding:0 28px;border-bottom:1px solid var(--line);background:#fffaf0}
.brand{font-family:'Fraunces',serif;font-weight:800;color:var(--navy);font-size:20px;letter-spacing:.2px}
.brand small{font-family:'Nunito';font-weight:600;color:var(--gold-d);font-size:13px;margin-left:6px}
.env{font-size:12px;font-weight:700;color:var(--gold-d);background:var(--gold-bg);border:1px solid var(--line);border-radius:99px;padding:3px 10px}
.search{margin-left:auto;display:flex;align-items:center;gap:8px;border:1px solid var(--line);background:var(--card);border-radius:10px;padding:6px 12px;color:#9a8f72;font-size:13px;width:340px}
.search kbd{margin-left:auto;font:600 11px 'Nunito';border:1px solid var(--line);border-radius:5px;padding:0 5px;color:var(--muted)}
.user{font-size:13px;color:var(--muted);white-space:nowrap}
.user b{color:var(--navy)}
.mtwrap{position:relative}
.maintabs{display:flex;gap:6px;padding:14px 28px 0;border-bottom:1px solid var(--line);background:#fffaf0}
.maintab{display:flex;align-items:center;gap:8px;padding:11px 20px 12px;font-weight:800;font-size:16px;color:var(--muted);border:1px solid transparent;border-bottom:none;border-radius:12px 12px 0 0;white-space:nowrap;position:relative;top:1px}
.maintab svg{width:18px;height:18px;stroke:currentColor;fill:none;stroke-width:1.8;stroke-linecap:round;stroke-linejoin:round}
.maintab.on{color:var(--navy);background:var(--bg);border-color:var(--line);border-bottom:1px solid var(--bg)}
.maintab.on::after{content:"";position:absolute;left:14px;right:14px;top:-1px;height:3px;border-radius:3px;background:var(--gold)}
.pill{font-size:11px;font-weight:800;background:var(--gold-bg);color:var(--gold-d);border:1px solid var(--line);border-radius:99px;padding:0 7px;line-height:18px}
.wrap{padding:22px 28px 120px;max-width:1280px}
.crumb{font-size:12px;color:var(--muted);margin-bottom:6px}
.crumb b{color:var(--navy)}
.head{display:flex;align-items:flex-start;gap:20px}
.head h1{font-size:30px;line-height:1.15}
.head p{margin:6px 0 0;color:var(--muted);max-width:720px;min-height:2.9em}
.head .act{margin-left:auto;padding-top:2px}
.btn{display:inline-flex;align-items:center;gap:6px;font:800 14px 'Nunito';padding:9px 16px;border-radius:10px;border:1px solid var(--line);background:var(--card);color:var(--navy);white-space:nowrap}
.btn.pri{background:var(--navy);border-color:var(--navy);color:#fff}
.btn.sm{padding:6px 11px;font-size:13px}
.btn.gold{background:var(--gold-bg);border-color:var(--gold);color:var(--gold-d)}
.subtabs{display:flex;align-items:center;gap:6px;margin:18px 0 18px}
.subtab{font-weight:700;font-size:13.5px;padding:6px 14px;border-radius:99px;color:var(--muted);border:1px solid transparent;white-space:nowrap}
.subtab.on{background:var(--card);border-color:var(--gold);color:var(--navy);box-shadow:0 1px 0 var(--line)}
.subtabs .sp{margin-left:auto;display:flex;gap:4px;align-items:center;font-size:12.5px;color:var(--muted)}
.per{padding:4px 10px;border-radius:99px;border:1px solid var(--line);background:var(--card);font-weight:700}
.per.on{border-color:var(--gold);color:var(--navy)}
.card{background:var(--card);border:1px solid var(--line);border-radius:16px;padding:16px 18px}
.card h2{font-size:18px;margin-bottom:4px}
.card .lead{color:var(--muted);font-size:13.5px;margin:0 0 10px}
.vb{font:800 10.5px 'Nunito';letter-spacing:.6px;color:var(--gold-d);background:var(--gold-bg);border:1px dashed var(--gold);border-radius:99px;padding:1px 8px;white-space:nowrap}
.new{font:800 10.5px 'Nunito';letter-spacing:.5px;color:#fff;background:var(--gold);border-radius:99px;padding:1px 8px;white-space:nowrap}
.row{display:flex;gap:14px}
.grid4{display:grid;grid-template-columns:repeat(4,1fr);gap:14px}
.grid3{display:grid;grid-template-columns:repeat(3,1fr);gap:16px}
.grid2{display:grid;grid-template-columns:1.1fr 1fr;gap:16px}
.kpi{background:var(--card);border:1px solid var(--line);border-radius:16px;padding:14px 16px;min-height:112px;display:flex;flex-direction:column}
.kpi .l{font-size:13px;font-weight:700;color:var(--muted);display:flex;gap:6px;align-items:center;justify-content:space-between}
.kpi .n{font-family:'Fraunces',serif;font-size:38px;font-weight:700;color:var(--navy);line-height:1.1;margin-top:6px}
.kpi .s{font-size:12.5px;color:var(--muted);margin-top:auto;padding-top:4px}
.sect-h{display:flex;align-items:center;gap:10px;margin:0 0 10px}
.sect-h h2{font-size:17px}
ul.todo{list-style:none;margin:0;padding:0}
ul.todo li{display:flex;gap:10px;align-items:center;padding:9px 0;border-top:1px solid var(--line2)}
ul.todo li:first-child{border-top:none}
ul.todo .dot{width:8px;height:8px;border-radius:50%;background:var(--gold);flex:none}
ul.todo .go{margin-left:auto;color:var(--gold-d);font-weight:800;font-size:13px;white-space:nowrap}
table{width:100%;border-collapse:collapse;font-size:14px}
th{text-align:left;font-size:12px;letter-spacing:.3px;color:var(--muted);font-weight:800;padding:8px 10px;border-bottom:1px solid var(--line)}
td{padding:9px 10px;border-bottom:1px solid var(--line2)}
td.t,th.t{text-align:right;font-variant-numeric:tabular-nums}
tr:last-child td{border-bottom:none}
.nw td,.nw th{white-space:nowrap}
.acc{grid-template-columns:5fr 6fr}
.mask{color:var(--muted);font-style:italic}
.tag{font-size:12px;font-weight:800;border-radius:99px;padding:2px 9px;border:1px solid var(--line);display:inline-block;white-space:nowrap}
.tag.ok{background:#eef6e9;color:var(--ok);border-color:#cfe3c5}
.tag.warn{background:var(--warn-bg);color:var(--warn);border-color:#f0d3a6}
.tag.mut{background:#f4efe2;color:var(--muted)}
.links{display:flex;flex-wrap:wrap;gap:10px}
.link{display:flex;flex-direction:column;border:1px solid var(--line);border-radius:12px;padding:10px 14px;background:#fffefa;min-width:210px}
.link b{color:var(--navy);font-size:14px}
.link span{font-size:12px;color:var(--muted)}
.chips{display:flex;gap:8px;flex-wrap:wrap;margin-bottom:12px}
.chip{font-weight:700;font-size:13px;padding:5px 13px;border-radius:99px;border:1px solid var(--line);background:var(--card);color:var(--muted)}
.chip.on{border-color:var(--gold);background:var(--gold-bg);color:var(--navy)}
.toolbar{display:flex;gap:10px;align-items:center;margin-bottom:12px}
.inp{border:1px solid var(--line);background:#fff;border-radius:10px;padding:8px 12px;font:600 14px 'Nunito';color:var(--ink);min-width:0}
.inp.ph{color:#a39879}
label.f{display:block;font-size:13px;font-weight:800;color:var(--navy);margin:0 0 12px}
label.f .inp{display:block;margin-top:5px;width:100%}
label.f small{display:block;font-weight:500;color:var(--muted);margin-top:4px;font-size:12.5px}
.note{background:var(--gold-bg);border:1px solid var(--line);border-radius:12px;padding:10px 12px;font-size:13px;color:#5b4a1d;display:flex;gap:10px}
.note svg{flex:none;width:18px;height:18px;stroke:var(--gold-d);fill:none;stroke-width:1.8}
.sw{width:42px;height:24px;border-radius:99px;background:#e3dac2;position:relative;flex:none;border:1px solid #d8cdae}
.sw::after{content:"";position:absolute;top:2px;left:2px;width:18px;height:18px;border-radius:50%;background:#fff;box-shadow:0 1px 2px rgba(0,0,0,.2)}
.sw.on{background:var(--gold);border-color:var(--gold)}
.sw.on::after{left:20px}
.trow{display:flex;gap:16px;align-items:flex-start;padding:12px 0;border-top:1px solid var(--line2)}
.trow:first-of-type{border-top:none}
.trow .tx{flex:1;min-width:0}
.trow b{color:var(--navy);font-size:14.5px}
.trow p{margin:2px 0 0;color:var(--muted);font-size:13px}
.trow .imp{margin-top:6px;font-size:12.5px;color:var(--warn);background:var(--warn-bg);border-radius:8px;padding:4px 9px;display:inline-block}
.trow .val{display:flex;gap:8px;align-items:center;font-weight:700;color:var(--muted)}
.trow .val .inp{width:90px;text-align:right}
.mirror{font-size:11.5px;font-weight:800;color:var(--gold-d);background:var(--gold-bg);border:1px solid var(--line);border-radius:99px;padding:1px 9px;white-space:nowrap;margin-left:8px}
.coach{z-index:8;position:absolute;right:22px;bottom:22px;width:62px;height:62px;border-radius:50%;background:#fffaf0;border:1px solid var(--gold);overflow:hidden;box-shadow:0 4px 14px rgba(120,90,20,.18)}
.coach img{width:150%;margin:-6px 0 0 -25%}
.overlay{position:absolute;inset:0;background:rgba(248,243,231,.72);z-index:5}
.drawer{position:absolute;top:0;bottom:0;right:0;width:470px;background:var(--card);border-left:1px solid var(--gold);z-index:6;box-shadow:-12px 0 30px rgba(120,90,20,.12);padding:22px 24px}
.drawer h2{font-size:22px}
.steps{display:flex;gap:8px;margin:12px 0 16px}
.step{display:flex;align-items:center;gap:8px;font-weight:800;font-size:13px;color:var(--muted)}
.step i{font-style:normal;width:24px;height:24px;border-radius:50%;display:grid;place-items:center;border:1px solid var(--line);background:#fff;font-size:12px}
.step.on{color:var(--navy)}
.step.on i{background:var(--gold);border-color:var(--gold);color:#fff}
.step.done i{background:#eef6e9;border-color:#cfe3c5;color:var(--ok)}
.stepline{flex:0 0 26px;height:1px;background:var(--line);align-self:center}
.tiles{display:grid;grid-template-columns:repeat(3,1fr);gap:14px}
.tile{border:1px solid var(--line);border-radius:14px;padding:14px 16px;background:var(--card)}
.tile b{color:var(--navy);font-family:'Fraunces',serif;font-size:16px}
.tile p{margin:3px 0 0;color:var(--muted);font-size:13px}
.pcard{background:var(--card);border:1px solid var(--line);border-radius:18px;padding:18px 20px;display:flex;flex-direction:column;gap:12px}
.pcard .ph{display:flex;align-items:center;gap:10px}
.pcard .ic{width:38px;height:38px;border-radius:12px;background:var(--gold-bg);border:1px solid var(--line);display:grid;place-items:center}
.pcard .ic svg{width:20px;height:20px;stroke:var(--gold-d);fill:none;stroke-width:1.8;stroke-linecap:round;stroke-linejoin:round}
.pcard h2{font-size:20px}
.pcard .d{color:var(--muted);font-size:13.5px;margin:0}
.mini{display:grid;grid-template-columns:repeat(3,1fr);gap:8px}
.mini div{border-top:1px solid var(--line2);padding-top:8px}
.mini .n{font-family:'Fraunces',serif;font-size:25px;color:var(--navy);font-weight:700;line-height:1.1}
.mini .l{font-size:12px;color:var(--muted);font-weight:700}
.pcard .foot{display:flex;align-items:center;gap:10px;margin-top:auto;padding-top:4px}
.pcard .foot a{font-weight:800;color:var(--navy);font-size:14px}
.pcard .foot .pill{margin-left:auto}
.hint{font-size:12.5px;color:var(--muted)}
@media (max-width:640px){
 body{font-size:14.5px}
 .top{padding:0 14px;gap:10px;height:46px}.search,.env{display:none}.user{margin-left:auto}
 .maintabs{padding:10px 14px 0;overflow-x:auto;gap:4px;-webkit-overflow-scrolling:touch;scrollbar-width:none}
 .maintab{padding:9px 13px 10px;font-size:15px}.maintab svg{display:none}.maintab:not(.on) .pill{display:none}
 .mtwrap::after{content:'›';position:absolute;right:0;top:10px;bottom:0;width:38px;background:linear-gradient(90deg,rgba(255,250,240,0),#fffaf0 70%);display:flex;align-items:center;justify-content:flex-end;padding-right:8px;color:var(--gold-d);font-weight:800;font-size:20px;pointer-events:none}
 .wrap{padding:16px 14px 110px}
 .head{flex-direction:column;gap:12px}.head h1{font-size:26px}.head .act{margin-left:0;width:100%}.head .act .btn{width:100%;justify-content:center}
 .grid4,.grid3,.grid2,.tiles{grid-template-columns:1fr 1fr;gap:10px}
 .grid3,.grid2{grid-template-columns:1fr}
 .subtabs{overflow-x:auto;scrollbar-width:none;margin:14px -14px;padding:0 14px}
 .subtabs .sp{display:none}
 .kpi .n{font-size:30px}.kpi{min-height:100px;padding:12px}
 .coach{right:12px;bottom:12px;width:52px;height:52px}
 .links .link{min-width:0;width:100%}
 .mini .n{font-size:22px}
 table{font-size:12.5px}th,td{padding:7px 4px}th{font-size:11px}.card{min-width:0;overflow-x:auto}
 .tiles{grid-template-columns:1fr}.acc{grid-template-columns:1fr}
}
"""

ICO = {
 'algemeen': '<svg viewBox="0 0 24 24"><rect x="3" y="3" width="7.5" height="7.5" rx="2"/><rect x="13.5" y="3" width="7.5" height="7.5" rx="2"/><rect x="3" y="13.5" width="7.5" height="7.5" rx="2"/><rect x="13.5" y="13.5" width="7.5" height="7.5" rx="2"/></svg>',
 'scholen': '<svg viewBox="0 0 24 24"><path d="M3 10 12 4l9 6"/><path d="M5 10v9h14v-9"/><path d="M10 19v-5h4v5"/></svg>',
 'onboarding': '<svg viewBox="0 0 24 24"><circle cx="12" cy="8" r="3.5"/><path d="M5 20c0-3.6 3-6 7-6s7 2.4 7 6"/></svg>',
 'vacatures': '<svg viewBox="0 0 24 24"><rect x="3" y="7" width="18" height="13" rx="2"/><path d="M9 7V5a2 2 0 0 1 2-2h2a2 2 0 0 1 2 2v2"/><path d="M3 13h18"/></svg>',
}
INFO = '<svg viewBox="0 0 24 24"><circle cx="12" cy="12" r="9"/><path d="M12 11v5M12 8h.01"/></svg>'

P = {
 'scholen': dict(name='Scholen', ic='scholen', create='+ School aanmaken', pill='3',
   lead='Scholen, klassen en leerlingen van groep 7/8 en het VO. Hier maak je scholen en accounts aan en zie je hoeveel tests er zijn gemaakt.'),
 'onboarding': dict(name='Onboarding', ic='onboarding', create='+ Kandidaat aanmaken', pill='4',
   lead='Mensen die met Lobsy starten: aanmelden, onboarding en tests.'),
 'vacatures': dict(name='Vacatures', ic='vacatures', create='+ Vacature aanmaken', pill='10',
   lead='Vacatures, werkgevers en sollicitaties.'),
}
SUB = ['Dashboard', 'Beheren', 'Accounts', 'Instellingen']

def e(s): return H.escape(s)

def top():
    return f'''<div class="top" data-zone="topbar"><div class="brand">Lobsy<small>Beheer</small></div><span class="env">Je werkt in Acceptatie</span>
<div class="search">⌕ Zoek gebruiker, bedrijf, vacature of factuur…<kbd>Ctrl K</kbd></div><div class="user"><b>Beheerder</b> · 2FA actief</div></div>'''

def maintabs(active):
    out = '<div class="mtwrap"><div class="maintabs" data-zone="maintabs">'
    items = [('algemeen','Algemeen','14')] + [(k,v['name'],v['pill']) for k,v in P.items()]
    for k,n,c in items:
        out += f'<a class="maintab {"on" if k==active else ""}">{ICO[k]}{n}<span class="pill">{c}</span></a>'
    return out + '</div></div>'

def subtabs(items, active, right=''):
    out = '<div class="subtabs" data-zone="subtabs">'
    for it in items:
        out += f'<a class="subtab {"on" if it==active else ""}">{e(it)}</a>'
    return out + (f'<div class="sp">{right}</div>' if right else '') + '</div>'

PERIOD = '<span>Periode</span><span class="per">Vandaag</span><span class="per on">7 dagen</span><span class="per">30 dagen</span><span class="per">Kwartaal</span>'

def head(crumb, title, lead, btn=None):
    b = f'<div class="act"><a class="btn pri">{e(btn)}</a></div>' if btn else ''
    return f'''<div class="crumb">Beheer › <b>{crumb}</b></div><div class="head" data-zone="header"><div><h1>{title}</h1><p>{lead}</p></div>{b}</div>'''

def page(active, body, width=1280, drawer='', title=''):
    mob = width < 640
    return f'''<!doctype html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{e(title)}</title><style>{CSS}</style></head>
<body style="width:{width}px;min-height:{ '844' if mob else '900'}px">{top()}{maintabs(active)}<div class="wrap">{body}</div>{drawer}<div class="coach" data-zone="coach"><img src="src/kreeft.png" alt="Lobsy-coach"></div></body></html>'''

def kpi(l, n, s, new=False):
    return f'<div class="kpi"><div class="l"><span>{e(l)}</span>{"<span class=new>NIEUW</span>" if new else ""}</div><div class="n">{n}</div><div class="s">{e(s)}</div></div>'

def todo(items):
    return '<ul class="todo">' + ''.join(f'<li><span class="dot"></span><span>{t}{" <span class=new>NIEUW</span>" if n else ""}</span><span class="go">{g} →</span></li>' for t,g,n in items) + '</ul>'

def linkbox(items):
    return '<div class="links">' + ''.join(f'<a class="link"><b>{a}</b><span>{b}</span></a>' for a,b in items) + '</div>'

# ----------------------------------------------------------------- data
KPIS = {
 'scholen': [('Scholen actief','12','2 zonder verwerkersovereenkomst',0),('Klassen','48','31 leraren',0),('Tests gestart','431','door leerlingen · 540 codes uitgegeven',0),('Tests afgerond','389','van de 431 die startten',0)],
 'onboarding': [('Actieve kandidaten','1.284','nu actief op Lobsy',0),('Open voor werk','412','zichtbaar voor werkgevers',0),('Onboarding afgerond','640','van 802 die startten',1),('Tests afgerond','1.915','alle soorten samen',1)],
 'vacatures': [('Vacatures live','236','18 nog als concept',0),('Actieve werkgevers','74','waarvan 6 intermediairs',0),('Sollicitaties','1.092','37 wachten op reactie',0),('Wacht op moderatie','5','eerst AI-controle',0)],
}
ATT = {
 'scholen': [('<b>2 scholen</b> hebben nog geen verwerkersovereenkomst','Beheren',0),('<b>1 school</b> heeft nog geen schoolbeheerder','Accounts',0),('Volgende opruiming bewaartermijn: <b>31 juli</b>','Instellingen',0)],
 'onboarding': [('<b>38 mensen</b> stopten bij stap 3 van de onboarding','Bekijken',1),('<b>4 nieuwe</b> feedbackberichten over de onboarding','Feedback',0),('<b>1 aanvraag</b> van een paspoortpartner wacht','Beheren',0)],
 'vacatures': [('<b>5 vacatures</b> wachten op moderatie','Moderatie',0),('<b>3 aanvragen</b> van organisaties','Aanvragen',0),('<b>2 werkgevers</b> wachten op verificatie','Beheren',0),('<b>18 vacatures</b> staan nog als concept','Beheren',0)],
}
LINKS = {
 'scholen': [('Scholen-rapportage','Totalen per schooljaar, met export'),('Bewaartermijn','Wanneer oude gegevens worden opgeruimd'),('Alle scholen','De volledige lijst met scholen')],
 'onboarding': [('Kandidaten','Zoek en bekijk alle kandidaten'),('Testonderzoek','Anoniem onderzoek naar de tests'),('Paspoortpartners','Partners die het paspoort gebruiken')],
 'vacatures': [('Vacatures','Alle vacatures zoeken en beheren'),('ATS-import','Vacatures van andere sites nakijken'),('Moderatie','Vacatures die gecontroleerd moeten worden'),('Categorieën & salaris','Soorten vacatures en minimumloon'),('Bedrijven & vestigingen','Werkgevers en hun vestigingen'),('Aanvragen','Nieuwe organisaties die willen meedoen')],
}

def table_dash(k):
    if k=='scholen':
        h='<table><tr><th>Niveau</th><th>Leerjaar</th><th class="t">Klassen</th><th class="t">Gestart</th><th class="t">Afgerond</th></tr>'
        rows=[('Groep 7/8','Groep 7','14','188','171'),('Groep 7/8','Groep 8','16','201','180'),('VO','Brugklas','9','42','38'),('VO','Leerjaar 2',None,None,None)]
        for r in rows:
            if r[2] is None: h+=f'<tr><td>{r[0]}</td><td>{r[1]}</td>'+'<td class="t mask">&lt; 5</td>'*3+'</tr>'
            else: h+=f'<tr><td>{r[0]}</td><td>{r[1]}</td><td class="t">{r[2]}</td><td class="t">{r[3]}</td><td class="t">{r[4]}</td></tr>'
        return ('Per niveau en leerjaar','Alleen groepstotalen. Bij minder dan 5 zie je “&lt; 5”. Geen namen, geen scores.',h+'</table>',0)
    if k=='onboarding':
        h='<table><tr><th>Soort test</th><th class="t">Gestart</th><th class="t">Afgerond</th></tr>'
        for r in [('Competenties','702','611'),('Cultuur & persoonlijkheid','655','580'),('Beroepen','590','502'),('Waarden','418','355')]:
            h+=f'<tr><td>{r[0]}</td><td class="t">{r[1]}</td><td class="t">{r[2]}</td></tr>'
        return ('Tests per soort','Hoeveel mensen een test begonnen en afrondden. Alleen aantallen, geen uitslagen.',h+'</table>',1)
    h='<table><tr><th>Soort vacature</th><th class="t">Live</th><th class="t">Concept</th></tr>'
    for r in [('Gewone vacatures','190','12'),('ATS-import','31','4'),('Via intermediairs','15','2')]:
        h+=f'<tr><td>{r[0]}</td><td class="t">{r[1]}</td><td class="t">{r[2]}</td></tr>'
    return ('Vacatures per soort','Hoeveel vacatures er live staan en hoeveel nog concept zijn.',h+'</table>',0)

def dashboard(k):
    p=P[k]
    tt,tl,th,tn=table_dash(k)
    cards=''.join(kpi(a,b,c,d) for a,b,c,d in KPIS[k])
    return head(p['name'], p['name'], p['lead'], p['create']) + subtabs(SUB,'Dashboard',PERIOD) + f'''
<div class="sect-h"><h2>Cijfers</h2><span class="vb">VOORBEELD · verzonnen cijfers</span></div>
<div class="grid4" data-zone="kpis">{cards}</div>
<div class="grid2" style="margin-top:16px">
 <div class="card" data-zone="attention"><div class="sect-h"><h2>Aandacht nodig</h2><span class="vb">VOORBEELD</span></div>{todo(ATT[k])}</div>
 <div class="card" data-zone="table"><div class="sect-h"><h2>{tt}</h2>{"<span class=new>NIEUW</span>" if tn else ""}<span class="vb">VOORBEELD</span></div><p class="lead">{tl}</p>{th}</div>
</div>
<div class="card" style="margin-top:16px" data-zone="links"><div class="sect-h"><h2>Snel naar</h2></div><p class="lead">Bestaande beheerpagina’s van deze pijler. Ze staan nu verspreid in het menu.</p>{linkbox(LINKS[k])}</div>
'''

# ----- Beheren
def beheren(k, drawer=False):
    p=P[k]
    if k=='scholen':
        chips=['Scholen','Verwerkersovereenkomsten','Rapportage']
        tb='''<div class="toolbar"><div class="inp ph" style="width:300px">Zoek school of plaats…</div><div class="inp">Status: alle ▾</div><span class="hint" style="margin-left:auto">12 scholen</span></div>'''
        rows=[('Basisschool De Regenboog','Naaldwijk','12AB','ok','21-08-2026','6','5'),('OBS Het Palet','Monster','34CD','ok','03-09-2026','4','3'),('CBS De Vlieger','Delft','56EF','warn','','3','2'),('VO Westland College','’s-Gravenzande','78GH','ok','15-09-2026','9','8'),('Basisschool De Wiek','Poeldijk','90IJ','warn','','2','1')]
        t='<table><tr><th>Naam</th><th>Plaats</th><th>BRIN</th><th>Status</th><th>Overeenkomst</th><th class="t">Klassen</th><th class="t">Leraren</th></tr>'
        for r in rows:
            ov = f'<span class="tag ok">{r[4]}</span>' if r[3]=='ok' else '<span class="tag warn">Ontbreekt</span>'
            t+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b></td><td>{r[1]}</td><td>{r[2]}</td><td><span class="tag ok">Actief</span></td><td>{ov}</td><td class="t">{r[5]}</td><td class="t">{r[6]}</td></tr>'
        t+='</table>'
        cap='Scholen'; note='Dit is de bestaande lijst op /admin/scholen. De kolommen blijven gelijk. Alleen de knop “+ School aanmaken” staat nu bovenaan, op dezelfde plek als bij Onboarding en Vacatures.'
    elif k=='onboarding':
        chips=['Kandidaten','Testonderzoek','Paspoortpartners']
        tb='''<div class="toolbar"><div class="inp ph" style="width:300px">Zoek op naam of e-mail…</div><div class="inp">Onboarding: alle ▾</div><div class="inp">Open voor werk: alle ▾</div><span class="hint" style="margin-left:auto">1.284 kandidaten</span></div>'''
        t='<table><tr><th>Kandidaat</th><th>Aangemeld</th><th>Onboarding</th><th class="t">Tests afgerond</th><th>Open voor werk</th></tr>'
        for r in [('Kandidaat A','02-12-2026','Afgerond','4','Ja'),('Kandidaat B','01-12-2026','Stap 3 van 7','1','Nee'),('Kandidaat C','28-11-2026','Afgerond','3','Ja'),('Kandidaat D','27-11-2026','Gestart','0','Nee'),('Kandidaat E','25-11-2026','Afgerond','5','Ja')]:
            tg = 'ok' if r[2]=='Afgerond' else 'mut'
            t+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b> <span class="hint">naam@voorbeeld.nl</span></td><td>{r[1]}</td><td><span class="tag {tg}">{r[2]}</span></td><td class="t">{r[3]}</td><td>{r[4]}</td></tr>'
        t+='</table>'
        cap='Kandidaten'; note='Bestaande lijst op /admin/kandidaten. De kolom Onboarding en Tests afgerond zijn nieuw. Er staan geen scores of uitslagen in, alleen of iets af is.'
    else:
        chips=['Vacatures','ATS-import','Moderatie','Categorieën & salaris','Werkgevers','Aanvragen']
        tb='''<div class="toolbar"><div class="inp ph" style="width:300px">Zoek op titel of bedrijf…</div><div class="inp">Status: alle ▾</div><div class="inp">Soort: alle ▾</div><span class="hint" style="margin-left:auto">236 vacatures live</span></div>'''
        t='<table><tr><th>Titel</th><th>Bedrijf</th><th>Plaats</th><th>Soort</th><th>Status</th><th>Geplaatst</th></tr>'
        for r in [('Medewerker kassa','Fresh Market','Naaldwijk','Regulier','Live','05-12-2026'),('Chauffeur bezorging','Van Dijk Transport','Monster','Regulier','Live','04-12-2026'),('Productiemedewerker','Kas & Co','Honselersdijk','ATS','In afwachting','03-12-2026'),('Stagiair horeca','Strandpaviljoen Zuid','Kijkduin','Stage','Live','01-12-2026'),('Magazijnmedewerker','Westland Logistiek','’s-Gravenzande','Regulier','Concept','30-11-2026')]:
            tg={'Live':'ok','In afwachting':'warn','Concept':'mut'}[r[4]]
            t+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b></td><td>{r[1]}</td><td>{r[2]}</td><td>{r[3]}</td><td><span class="tag {tg}">{r[4]}</span></td><td>{r[5]}</td></tr>'
        t+='</table>'
        cap='Vacatures'; note='Bestaande lijst op /admin/vacatures. De andere onderdelen (ATS-import, Moderatie, Categorieën, Werkgevers, Aanvragen) zijn bestaande pagina’s die nu als knoppen bij elkaar staan.'
    ch='<div class="chips">'+''.join(f'<span class="chip {"on" if i==0 else ""}">{c}</span>' for i,c in enumerate(chips))+'</div>'
    body = head(p['name'],p['name'],p['lead'],p['create']) + subtabs(SUB,'Beheren') + ch + f'''
<div class="card" data-zone="table"><div class="sect-h"><h2>{cap}</h2><span class="vb">VOORBEELD · verzonnen gegevens</span></div>{tb}{t}</div>
<p class="hint" style="margin-top:10px"><b>Opmerking bij deze mockup:</b> {note}</p>'''
    return body

# ----- Accounts
def accounts(k):
    p=P[k]
    mfa_note=f'<div class="note">{INFO}<div><b>2FA (tweestapsverificatie).</b> Dit is een extra code uit een app op de telefoon. De persoon stelt dit zelf in bij de eerste keer inloggen. Daarna zie je hier “2FA aan”.</div></div>'
    if k=='scholen':
        form=f'''<h2>Account aanmaken</h2><p class="lead">Kies de school en maak een schoolbeheerder en leraren aan. Zij krijgen een e-mail met een link.</p>
<label class="f">School<span class="inp">Basisschool De Regenboog (Naaldwijk) ▾</span></label>
<div class="row"><label class="f" style="flex:1">Naam schoolbeheerder<span class="inp ph">Voor- en achternaam</span></label><label class="f" style="flex:1">E-mailadres<span class="inp ph">naam@school.nl</span></label></div>
<label class="f">Leraren uitnodigen <span class="new">NIEUW</span><span class="inp ph" style="min-height:74px">Eén e-mailadres per regel<br>juf.anna@school.nl<br>meester.piet@school.nl</span><small>Het e-mailadres moet bij een toegestaan domein van de school horen.</small></label>
{mfa_note}<div style="margin-top:14px;display:flex;gap:10px"><a class="btn pri">Uitnodigingen versturen</a><a class="btn">Annuleren</a></div>'''
        lst='<table class="nw"><tr><th>Naam</th><th>Rol</th><th>E-mail</th><th>2FA</th></tr>'
        for r in [('Anna Voorbeeld','Schoolbeheerder','anna@school.nl','Aan'),('Piet Voorbeeld','Leraar','piet@school.nl','Aan'),('Mila Voorbeeld','Leraar','mila@school.nl','Nog niet'),('Jan Voorbeeld','Leraar','jan@school.nl','Aan')]:
            lst+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b></td><td>{r[1]}</td><td>{r[2]}</td><td><span class="tag {"ok" if r[3]=="Aan" else "warn"}">{r[3]}</span></td></tr>'
        lst+='</table>'
        ttl='Accounts van deze school'
    elif k=='onboarding':
        form=f'''<h2>Account aanmaken</h2><p class="lead">Nodig een kandidaat uit of maak een testaccount aan. De kandidaat krijgt een e-mail met een link.</p>
<div class="row"><label class="f" style="flex:1">Naam<span class="inp ph">Voor- en achternaam</span></label><label class="f" style="flex:1">E-mailadres<span class="inp ph">naam@voorbeeld.nl</span></label></div>
<label class="f">Soort account<span class="inp">Kandidaat ▾</span></label>
<label class="f">Doorsturen naar<span class="inp">Onboarding (start) ▾</span></label>
{mfa_note.replace('De persoon stelt dit zelf in bij de eerste keer inloggen.','Voor kandidaten is 2FA niet verplicht.')}<div style="margin-top:14px;display:flex;gap:10px"><a class="btn pri">Uitnodiging versturen</a><a class="btn">Annuleren</a></div>'''
        lst='<table class="nw"><tr><th>Naam</th><th>E-mail</th><th>Laatst actief</th><th></th></tr>'
        for r in [('Kandidaat A','a@voorbeeld.nl','vandaag'),('Kandidaat B','b@voorbeeld.nl','gisteren'),('Kandidaat C','c@voorbeeld.nl','3 dagen')]:
            lst+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b></td><td>{r[1]}</td><td>{r[2]}</td><td class="t"><a class="btn sm">2FA resetten</a> <a class="btn sm">Support</a></td></tr>'
        lst+='</table>'
        ttl='Kandidaat-accounts'
    else:
        form=f'''<h2>Account aanmaken</h2><p class="lead">Kies het bedrijf en de rol. De persoon krijgt een e-mail met een link.</p>
<label class="f">Bedrijf<span class="inp">Fresh Market (Naaldwijk) ▾</span><small>Staat het bedrijf er niet bij? Kies <b>“+ Bedrijf aanmaken”</b> bovenaan de lijst.</small></label>
<div class="row"><label class="f" style="flex:1">Naam<span class="inp ph">Voor- en achternaam</span></label><label class="f" style="flex:1">E-mailadres<span class="inp ph">naam@bedrijf.nl</span></label></div>
<label class="f">Rol<span class="inp">Vestigingsmanager ▾</span><small>Keuze: Bedrijfsmanager · Vestigingsmanager · Regiomanager · Intermediair</small></label>
{mfa_note.replace('De persoon stelt dit zelf in bij de eerste keer inloggen.','Werkgevers met een wachtwoord stellen 2FA in bij de eerste keer inloggen.')}<div style="margin-top:14px;display:flex;gap:10px"><a class="btn pri">Uitnodiging versturen</a><a class="btn">Annuleren</a></div>'''
        lst='<table class="nw"><tr><th>Naam</th><th>Rol</th><th>Bedrijf</th><th>2FA</th></tr>'
        for r in [('Sanne Voorbeeld','Bedrijfsmanager','Fresh Market','Aan'),('Tom Voorbeeld','Vestigingsmanager','Fresh Market','Aan'),('Lisa Voorbeeld','Intermediair','Kas & Co','Nog niet')]:
            lst+=f'<tr><td><b style="color:var(--navy)">{r[0]}</b></td><td>{r[1]}</td><td>{r[2]}</td><td><span class="tag {"ok" if r[3]=="Aan" else "warn"}">{r[3]}</span></td></tr>'
        lst+='</table>'
        ttl='Werkgever-accounts'
    return head(p['name'],p['name'],p['lead'],p['create']) + subtabs(SUB,'Accounts') + f'''
<div class="grid2 acc"><div class="card" data-zone="form">{form}</div>
<div class="card" data-zone="table"><div class="sect-h"><h2>{ttl}</h2><span class="vb">VOORBEELD · verzonnen gegevens</span></div>{lst}</div></div>'''

# ----- Instellingen
def sw(on): return f'<span class="sw {"on" if on else ""}"></span>'
def trow(t,d,on=None,imp=None,val=None,unit=None,wide=False):
    right = sw(on) if on is not None else f'<span class="val"><span class="inp" style="{"width:130px" if wide else ""}">{val}</span>{unit or ""}</span>'
    im = f'<div><span class="imp">{imp}</span></div>' if imp else ''
    return f'<div class="trow"><div class="tx"><b>{t}</b><p>{d}</p>{im}</div>{right}</div>'

SET = {
 'scholen': ('Instellingen voor scholen', [
   trow('Scholen-portalen actief','School-, leraar- en leerlingportalen. De bewaartermijn draait altijd, ook als dit uit staat.',True,'Uit: school- en leerlingportalen zijn niet bereikbaar.'),
   trow('Leerling-paspoort v2','DNA-paspoort (PDF) voor groep 7/8 en VO.',True),
   trow('Student-paspoort','DNA-paspoort voor studenten en stagiairs met stages.',False),
   trow('Groep 7/8: contrastvragen (A/B)','Nieuwe vragenlijst voor groep 7/8. Uit = de oude vragenlijst voor nieuwe sessies.',True),
   trow('Resultaten per code voor schoolbeheer','Aan: schoolbeheerders zien korte uitkomsten per code. Uit: alleen groepsresultaten (vanaf 5).',False),
   trow('Bewaartermijn: maand','Maand van de jaarlijkse opruiming (1–12). Standaard juli.',val='7'),
   trow('Bewaartermijn: dag','Dag van de maand. Standaard 31.',val='31'),
 ], 'SchoolsEnabled · PupilPassportV2Enabled · StudentPassportEnabled · G78ContrastQuestionsEnabled · SchoolPerCodeResultsEnabled · SchoolRetentionCutoffMonth/Day', 7, 0),
 'onboarding': ('Instellingen voor onboarding', [
   trow('Mijn Paspoort en Ontdekkingsreis','Nieuwe navigatie voor kandidaten: Ontdekkingsreis, Mijn Paspoort en meer.',True),
   trow('Onboarding-finale v2','Nieuwe afsluitkaarten na de onboarding-wizard.',False),
   trow('Illustratie testreis (stap 7)','Toont de plaatjes-intro vóór de toestemming in de onboarding.',True),
   trow('Quick-Scan v2','Nieuwe vragenlijsten voor nieuwe test-sessies.',True),
   trow('Voorbeelden per testvraag','Een oefenvoorbeeld bij elke testvraag.',False),
   trow('Voortgang & beeld (Quick-Scan)','Motiverende tekst en “Jouw beeld tot nu toe” tijdens de test.',False),
   trow('Tests gratis voor iedereen','Kandidaten mogen de basistests gratis doen.',True,'Uit: kandidaten moeten betalen voor de tests.'),
   trow('UWV werkmap','Kansberoepen, ondernemerstest en drijfveren voor de UWV-adviseur.',True),
 ], 'CandidatePassportEnabled · OnboardingFinaleV2Enabled · TestJourneyIllustrationEnabled · TestsV2Enabled · TestItemExamplesEnabled · TestProgressInsightEnabled · FreeCandidateTestsEnabled · UwvFeaturesEnabled', 8, 16),
 'vacatures': ('Instellingen voor vacatures', [
   trow('Werkgevers actief','Kandidaten zien banen en de banenkaart. Werkgevers kunnen vacatures plaatsen.',True,'Uit: kandidaten zien geen banen meer. Werkgevers kunnen niet plaatsen.'),
   trow('AI-vacaturemoderatie','Een AI-controle voordat een vacature live gaat.',True),
   trow('Gratis publiceren tot','Tot deze datum is plaatsen gratis.',val='31-12-2026',wide=True),
   trow('Externe vacatures (kandidaat)','Kandidaten delen, bewaren en solliciteren op vacatures van andere sites.',False),
   trow('Proactieve matching','Lobsy zoekt voor de kandidaat en maakt een shortlist voor werkgevers.',False),
   trow('Na de match','Gesprek plannen, berichten en uitkomst.',True),
   trow('Bedrijvenkaart en “Ik wil hier werken”','Kandidaten kunnen bij een bedrijf aangeven dat ze er willen werken.',True),
   trow('Sollicitaties per dag','Maximum per kandidaat. Het account wordt niet geblokkeerd.',val='20',unit='per dag'),
 ], 'EmployersEnabled · VacancyContentModerationEnabled · FreePublishUntil · CandidateExternalVacanciesEnabled · ProactiveMatchingEnabled · AfterMatchEnabled · CompanyMapInitiativeEnabled · CandidateApplyPerDayLimit', 8, 14),
}

def instellingen(k):
    p=P[k]; ttl,rows,keys,shown,more = SET[k]
    moretxt = f'<div class="trow" style="color:var(--gold-d);font-weight:800">Nog {more} instellingen van {p["name"].lower()} tonen ▾</div>' if more else ''
    return head(p['name'],p['name'],p['lead'],p['create']) + subtabs(SUB,'Instellingen') + f'''
<div class="card" data-zone="settings"><div class="sect-h"><h2>{ttl}</h2><span class="new">NIEUW</span><span class="vb">VOORBEELD-standen</span></div>
<div class="note" style="margin-bottom:6px">{INFO}<div>Dit zijn <b>dezelfde schakelaars</b> als bij <b>Algemeen › Instellingen</b>. Zet je er hier één om, dan staat hij daar ook om. Er is maar één waarde.</div></div>
{''.join(rows)}{moretxt}
<div style="margin-top:12px;display:flex;gap:10px;align-items:center"><a class="btn pri">Wijzigingen opslaan</a><a class="btn">Alle platforminstellingen →</a></div></div>'''

# ----- Algemeen
ALG_SUB = ['Overzicht','Instellingen','Gebruikers & rollen','Financiën','Content','Beveiliging & systeem']
def algemeen_overview():
    def pc(k,nums,desc,todo_n):
        p=P[k]; m=''.join(f'<div><div class="n">{n}</div><div class="l">{l}</div></div>' for n,l in nums)
        return f'''<div class="pcard" data-zone="pcard-{k}"><div class="ph"><div class="ic">{ICO[p["ic"]]}</div><h2>{p["name"]}</h2></div><p class="d">{desc}</p><div class="mini">{m}</div><div class="foot"><a>Naar {p["name"]} →</a><span class="pill">{todo_n} te doen</span></div></div>'''
    cards = pc('scholen',[('12','scholen'),('48','klassen'),('389','tests af')],'Scholen, klassen en leerlingen.',3)+pc('onboarding',[('1.284','kandidaten'),('640','onboarding af'),('1.915','tests af')],'Starten met Lobsy en tests doen.',4)+pc('vacatures',[('236','vacatures live'),('74','werkgevers'),('1.092','sollicitaties')],'Vacatures, werkgevers en reacties.',10)
    tiles=[('Instellingen','Alle schakelaars van het platform op één plek.'),('Gebruikers & rollen','Beheerders, sales en ambassadeurs, rechten.'),('Financiën','Omzet, prijzen, tokens en uitbetalingen.'),('Content','Flyer, opleidingen, stamgegevens en e-mails.'),('Beveiliging & systeem','Auditlog, 2FA, privacy, logs en koppelingen.'),('Te doen & feedback','Takenlijst en feedback van gebruikers.')]
    th=''.join(f'<div class="tile"><b>{a}</b><p>{b}</p></div>' for a,b in tiles)
    return head('Algemeen','Goedemorgen','Alles wat vandaag aandacht vraagt, op één plek. Kies een pijler voor meer.') + subtabs(ALG_SUB,'Overzicht',PERIOD) + f'''
<div class="sect-h"><h2>De drie pijlers</h2><span class="vb">VOORBEELD · verzonnen cijfers</span></div>
<div class="grid3" data-zone="kpis">{cards}</div>
<div class="grid2" style="margin-top:16px">
 <div class="card" data-zone="attention"><div class="sect-h"><h2>Te doen</h2><span class="vb">VOORBEELD</span></div>{todo([('<b>5 vacatures</b> wachten op moderatie','Vacatures',0),('<b>3 aanvragen</b> van organisaties','Vacatures',0),('<b>2 scholen</b> zonder verwerkersovereenkomst','Scholen',0),('<b>2 uitbetalingen</b> wachten op akkoord','Financiën',0)])}</div>
 <div class="card" data-zone="table"><div class="sect-h"><h2>Systeemstatus</h2><span class="vb">VOORBEELD</span></div><p class="lead">Alles draait. Laatste controle 07:40.</p><table><tr><td>Fouten (7 dagen)</td><td class="t">0</td></tr><tr><td>Platform-modus</td><td class="t"><span class="tag ok">Acceptatie</span></td></tr><tr><td>Koppelingen</td><td class="t"><span class="tag ok">Alle aan</span></td></tr></table></div>
</div>
<div class="sect-h" style="margin-top:20px"><h2>Algemeen beheer</h2></div><p class="lead" style="margin:-4px 0 10px">Dit hoort bij geen pijler. Je vindt het ook onder de sub-tabs hierboven.</p>
<div class="tiles" data-zone="links">{th}</div>'''

def algemeen_settings():
    def sec(title, tag, rows):
        return f'<div class="card" style="margin-bottom:14px"><div class="sect-h"><h2>{title}</h2>{tag}</div>{"".join(rows)}</div>'
    def mr(t,d,on,k):
        return f'<div class="trow"><div class="tx"><b>{t}</b><span class="mirror">Ook onder {k} ↗</span><p>{d}</p></div>{sw(on)}</div>'
    s1=sec('Scholen','<span class="hint">7 instellingen · ook onder Scholen › Instellingen</span>',[mr('Scholen-portalen actief','School-, leraar- en leerlingportalen.',True,'Scholen'),mr('Leerling-paspoort v2','DNA-paspoort (PDF) voor groep 7/8 en VO.',True,'Scholen'),mr('Groep 7/8: contrastvragen (A/B)','Nieuwe vragenlijst voor groep 7/8.',True,'Scholen'),'<div class="trow hint">Nog 4 instellingen ▾</div>'])
    s2=sec('Onboarding','<span class="hint">24 instellingen · ook onder Onboarding › Instellingen</span>',[mr('Mijn Paspoort en Ontdekkingsreis','Nieuwe navigatie voor kandidaten.',True,'Onboarding'),mr('Quick-Scan v2','Nieuwe vragenlijsten voor nieuwe test-sessies.',True,'Onboarding'),mr('Tests gratis voor iedereen','Kandidaten mogen de basistests gratis doen.',True,'Onboarding'),'<div class="trow hint">Nog 21 instellingen ▾</div>'])
    s3=sec('Vacatures','<span class="hint">22 instellingen · ook onder Vacatures › Instellingen</span>',[mr('Werkgevers actief','Kandidaten zien banen. Werkgevers kunnen plaatsen.',True,'Vacatures'),mr('AI-vacaturemoderatie','Een AI-controle voordat een vacature live gaat.',True,'Vacatures'),mr('Proactieve matching','Lobsy zoekt voor de kandidaat.',False,'Vacatures'),'<div class="trow hint">Nog 19 instellingen ▾</div>'])
    s4=sec('Alleen hier (hoort bij geen pijler)','<span class="hint">Sales · Beveiliging · Demo & test · Algemeen</span>',[
        f'<div class="trow"><div class="tx"><b>Ambassadeurs-programma</b><p>Partnerprogramma voor ambassadeurs.</p></div>{sw(False)}</div>',
        f'<div class="trow"><div class="tx"><b>2FA-beleid</b><p>Wie moet 2FA gebruiken bij inloggen met een wachtwoord.</p></div><span class="val"><span class="inp" style="width:170px;text-align:left">Beheerders en scholen ▾</span></span></div>',
        f'<div class="trow"><div class="tx"><b>Sessie sluit na</b><p>Automatisch uitloggen bij geen activiteit.</p></div><span class="val"><span class="inp">30</span>min</span></div>',
        f'<div class="trow"><div class="tx"><b>Publieke website-URL</b><p>Wordt gebruikt in e-mails en links.</p></div><span class="val"><span class="inp" style="width:220px;text-align:left">https://acceptatie.lobsy.nl</span></span></div>'])
    return head('Algemeen › Instellingen','Instellingen','Alle schakelaars van het platform, nu gegroepeerd per pijler. Schakelaars van een pijler staan ook in die pijler.') + subtabs(ALG_SUB,'Instellingen') + f'''
<div class="note" style="margin-bottom:14px" data-zone="header2">{INFO}<div>De label <span class="mirror" style="margin:0">Ook onder Scholen ↗</span> betekent: dezelfde schakelaar staat ook in het Scholen-tab. Er is één waarde, op twee plekken te zien. <span class="vb">VOORBEELD-standen</span></div></div>
{s1}{s2}{s3}{s4}'''

def drawer1():
    return f'''<div class="overlay"></div><div class="drawer" data-zone="drawer"><h2>School aanmaken</h2>
<div class="steps"><div class="step on"><i>1</i>School</div><div class="stepline"></div><div class="step"><i>2</i>Accounts</div></div>
<label class="f">Naam van de school<span class="inp">Basisschool De Zonnebloem</span></label>
<label class="f">Plaats<span class="inp">Wateringen</span></label>
<div class="row"><label class="f" style="flex:1">BRIN-code <span class="hint">(mag leeg)</span><span class="inp ph">bijv. 12AB</span></label><label class="f" style="flex:1">Actief<span class="inp" style="display:flex;gap:8px;align-items:center">{sw(True)} Ja</span></label></div>
<label class="f">E-maildomeinen van de school <span class="hint">(mag leeg)</span><span class="inp">dezonnebloem.nl</span><small>Alleen e-mailadressen met dit domein kunnen later een account krijgen. Meer domeinen? Zet er een komma tussen.</small></label>
<div class="note">{INFO}<div>Na het opslaan kun je meteen de schoolbeheerder en leraren uitnodigen. Of je doet dat later onder het tab <b>Accounts</b>.</div></div>
<div style="margin-top:18px;display:flex;gap:10px;flex-wrap:wrap"><a class="btn pri">Opslaan en door naar accounts</a><a class="btn">Alleen opslaan</a></div><div style="margin-top:12px"><a class="hint" style="text-decoration:underline">Annuleren</a></div></div>'''

def drawer2():
    return f'''<div class="overlay"></div><div class="drawer" data-zone="drawer"><h2>Accounts aanmaken</h2>
<div class="steps"><div class="step done"><i>✓</i>School</div><div class="stepline"></div><div class="step on"><i>2</i>Accounts</div></div>
<p class="lead" style="margin-top:0;color:var(--muted)">School <b style="color:var(--navy)">Basisschool De Zonnebloem</b> is opgeslagen.</p>
<div style="font-weight:800;color:var(--navy);margin-bottom:6px">Schoolbeheerder <span class="hint">(aanbevolen)</span></div>
<div class="row"><label class="f" style="flex:1">Naam<span class="inp">Maria Voorbeeld</span></label><label class="f" style="flex:1">E-mailadres<span class="inp">maria@dezonnebloem.nl</span></label></div>
<div style="font-weight:800;color:var(--navy);margin:2px 0 6px">Leraren <span class="hint">(mag leeg)</span> <span class="new">NIEUW</span></div>
<label class="f"><span class="inp" style="min-height:84px;font-weight:600">juf.sanne@dezonnebloem.nl<br>meester.kees@dezonnebloem.nl</span><small>Eén e-mailadres per regel. Je kunt later meer leraren toevoegen.</small></label>
<div class="note">{INFO}<div><b>2FA (tweestapsverificatie)</b> is een extra code uit een app op de telefoon. Schoolbeheerders en leraren stellen dit zelf in bij de eerste keer inloggen. Jij hoeft niets te doen.</div></div>
<div style="margin-top:18px;display:flex;gap:10px"><a class="btn pri">Uitnodigingen versturen</a><a class="btn">Later doen</a></div></div>'''

def write(name, html): open(os.path.join(HERE,name+'.html'),'w').write(html)

if __name__=='__main__':
    D=1280
    jobs=[]
    out=lambda n:os.path.join(HERE,n+'.png')
    def add(n,active,body,w=D,drawer=''):
        write(n,page(active,body,w,drawer,n)); jobs.append((os.path.join(HERE,n+'.html'),w,out(n)))
    add('01-algemeen-overzicht','algemeen',algemeen_overview())
    add('01b-algemeen-overzicht-mobiel','algemeen',algemeen_overview(),390)
    add('01c-scholen-dashboard-mobiel','scholen',dashboard('scholen'),390)
    for i,k in enumerate(['scholen','onboarding','vacatures']):
        n=2+i*0
    add('02-scholen-dashboard','scholen',dashboard('scholen'))
    add('03-scholen-beheren','scholen',beheren('scholen'))
    add('04-scholen-school-aanmaken-stap1','scholen',beheren('scholen'),D,drawer1())
    add('05-scholen-school-aanmaken-stap2-accounts','scholen',beheren('scholen'),D,drawer2())
    add('06-scholen-accounts','scholen',accounts('scholen'))
    add('07-scholen-instellingen','scholen',instellingen('scholen'))
    add('08-onboarding-dashboard','onboarding',dashboard('onboarding'))
    add('09-onboarding-beheren','onboarding',beheren('onboarding'))
    add('10-onboarding-accounts','onboarding',accounts('onboarding'))
    add('11-onboarding-instellingen','onboarding',instellingen('onboarding'))
    add('12-vacatures-dashboard','vacatures',dashboard('vacatures'))
    add('13-vacatures-beheren','vacatures',beheren('vacatures'))
    add('14-vacatures-accounts','vacatures',accounts('vacatures'))
    add('15-vacatures-instellingen','vacatures',instellingen('vacatures'))
    add('16-algemeen-instellingen','algemeen',algemeen_settings())
    import sys; sys.path.insert(0,HERE)
    from shot import shoot
    res=shoot(jobs)
    json.dump(res,open(os.path.join(HERE,'zones.json'),'w'),indent=1)
    for k,v in res.items(): print(os.path.basename(k),'overflowX' if v.get('_overflow') else 'ok')

# ======================= v2: alle instellingen gegroepeerd + bevestigingspopup =======================
CSS2 = r"""
.grp{margin-bottom:16px}
.grp .gh{display:flex;align-items:baseline;gap:10px;margin:0 0 3px}
.grp .gh h2{font-size:18px}
.grp .gd{margin:0 0 10px;color:var(--muted);font-size:13.5px}
.sg{border:1px solid var(--line);border-radius:16px;background:var(--card);padding:14px 18px 6px;margin-bottom:14px;break-inside:avoid}
.sg h3{font-size:16px;font-family:'Nunito';font-weight:800;color:var(--navy);margin:0}
.sg .sd{margin:2px 0 4px;color:var(--muted);font-size:12.5px}
.cols2{column-count:2;column-gap:16px}
.key{font:600 11px 'Inter',sans-serif;color:#a09578;display:block;margin-top:3px}
.popup{position:absolute;z-index:7;left:50%;top:190px;transform:translateX(-50%);width:520px;background:var(--card);border:1px solid var(--gold);border-radius:20px;padding:24px 26px 22px;box-shadow:0 20px 50px rgba(80,60,10,.22)}
.popup h2{font-size:23px}
.popup .pl{margin:6px 0 14px;color:var(--muted);font-size:14px}
.pu-dir{display:flex;align-items:center;gap:10px;font-weight:800;color:var(--navy);margin-bottom:12px}
.pu-box{border:1px solid var(--line);border-radius:14px;padding:12px 14px;background:#fffefa;margin-top:10px}
.pu-box b{color:var(--navy)}
.pu-box ul{margin:6px 0 0;padding-left:20px}
.pu-box li{margin:3px 0}
.pu-box.off{background:#fdf6e8}
.arr{font-size:20px;color:var(--gold-d)}
.pu-btn{display:flex;gap:10px;margin-top:18px;justify-content:flex-end}
"""

# rows: (label, B1 description, key, on, impact)
SCH_GROUPS = [
 ("Scholen aan of uit", "De hoofdschakelaar voor alles van scholen.", [
   ("Scholen-portalen actief","Zet de pagina's voor scholen, leraren en leerlingen aan of uit.","SchoolsEnabled",True,"Uit: school- en leerlingportalen zijn niet meer bereikbaar."),
 ]),
 ("Paspoorten", "Het DNA-paspoort van leerlingen en studenten.", [
   ("Leerling-paspoort v2","Het paspoort (PDF) voor groep 7/8 en het VO.","PupilPassportV2Enabled",True,None),
   ("Student-paspoort","Het paspoort voor studenten en stagiairs met stages.","StudentPassportEnabled",False,None),
 ]),
 ("Vragen en resultaten", "Hoe leerlingen de vragen zien en wat de school kan zien.", [
   ("Groep 7/8: contrastvragen (A/B)","Nieuwe vragenlijst voor groep 7/8. Uit = de oude vragenlijst voor nieuwe sessies.","G78ContrastQuestionsEnabled",True,None),
   ("Resultaten per code voor schoolbeheer","Aan: schoolbeheerders zien korte uitkomsten per code. Uit: alleen groepsresultaten (vanaf 5 leerlingen).","SchoolPerCodeResultsEnabled",False,None),
 ]),
]
SCH_RET = ("Bewaartermijn", "Wanneer oude schoolgegevens elk jaar worden opgeruimd.", [
   ("Bewaartermijn: maand","Maand van de jaarlijkse opruiming (1–12). Standaard juli.","SchoolRetentionCutoffMonth","7",None),
   ("Bewaartermijn: dag","Dag van de maand. Standaard 31.","SchoolRetentionCutoffDay","31",None),
])

ONB_GROUPS = [
 ("Starten met Lobsy", "De onboarding en het paspoort voor kandidaten.", [
   ("Mijn Paspoort en Ontdekkingsreis","Nieuwe navigatie voor kandidaten: Ontdekkingsreis, Mijn Paspoort en Zoeken.","CandidatePassportEnabled",True,None),
   ("Onboarding-finale v2","Nieuwe afsluitkaarten na de onboarding.","OnboardingFinaleV2Enabled",False,None),
   ("Illustratie testreis (stap 7)","Toont de plaatjes-intro vóór de toestemming in de onboarding.","TestJourneyIllustrationEnabled",True,None),
 ]),
 ("Tests en rapporten", "De tests die kandidaten maken en de rapporten die ze krijgen.", [
   ("Quick-Scan v2","Nieuwe vragenlijsten voor nieuwe test-sessies.","TestsV2Enabled",True,None),
   ("Voorbeelden per testvraag","Een oefenvoorbeeld bij elke testvraag.","TestItemExamplesEnabled",False,None),
   ("Voortgang & beeld (Quick-Scan)","Motiverende tekst en “Jouw beeld tot nu toe” tijdens de test.","TestProgressInsightEnabled",False,None),
   ("Tests gratis voor iedereen","Kandidaten mogen de basistests gratis doen.","FreeCandidateTestsEnabled",True,"Uit: kandidaten moeten betalen voor de tests."),
   ("Korte testrapporten","Ongeveer 4 pagina's in plaats van het lange rapport.","CompactTestPdfEnabled",False,None),
   ("Paspoort PDF v2","Nieuwe vorm van het DNA-paspoort (PDF).","PassportPdfV2Enabled",False,None),
   ("Paspoort-PDF: DNA-blokken","Toont de DNA-blokken in het paspoort (PDF).","PassportPdfDnaBlocksEnabled",True,None),
   ("Testdiepte meerwaarde (mockup)","Mini-spiegel bij 5 en 10 vragen, kaarten die opengaan en een rapport zonder cijfers.","TestDepthValueMockupEnabled",True,None),
 ]),
 ("Vertrouwen en privacy", "Wat er op het paspoort van de kandidaat staat.", [
   ("Bewezen vaardigheden","De kandidaat kan op het paspoort laten zien dat een vaardigheid is bevestigd.","SkillConfirmationEnabled",False,None),
   ("Geverifieerde referenties","Een referentiekaart bij het einde van de onboarding en op het paspoort.","ReferenceVerificationEnabled",False,None),
   ("Gevoelige werkervaring afschermen","De kandidaat kan gevoelige werkervaring verbergen.","SensitiveExperienceEnabled",False,None),
 ]),
 ("Contact en herinneringen", "Berichten en controles voor kandidaten.", [
   ("Telefoon bevestigen","De kandidaat bevestigt zijn telefoonnummer.","PhoneVerificationEnabled",False,None),
   ("WhatsApp-herinneringen","Herinneringen via WhatsApp. Alleen als de kandidaat dit zelf wil.","WhatsAppRemindersEnabled",False,None),
   ("Mijn activiteiten (UWV)","De kandidaat houdt zijn eigen activiteiten bij.","ActivityLogEnabled",False,None),
 ]),
 ("Advies en coach", "Hulp en advies voor de kandidaat.", [
   ("Coach-toon voorkeuren","De kandidaat kiest hoe de coach met hem praat.","CandidateCoachTonePreferencesEnabled",False,None),
   ("Eerlijk advies","Opgeslagen loopbaanadvies bij een baan. Geen live AI.","HonestAdviceEnabled",False,None),
   ("Werk met toekomst","Toekomstkansen op Functiefit en Carrière, uit de eigen test van de kandidaat.","FutureJobsForYouEnabled",False,None),
   ("UWV werkmap","Kansberoepen, ondernemerstest, drijfveren en delen met de adviseur.","UwvFeaturesEnabled",True,None),
 ]),
 ("Onderzoek en partners", "Onderzoek en partners rond het paspoort.", [
   ("Testonderzoek (toestemming)","Kandidaten kunnen anoniem meedoen aan onderzoek naar de tests.","ResearchConsentEnabled",False,None),
   ("Dag in het leven","Links naar verhalen over beroepen bij een baan.","OccupationDayInLifeEnabled",True,None),
   ("Paspoortpartners","Partnerportaal, partnercodes en toestemming.","PassportPartnersEnabled",False,"Uit: partnerpagina's, codes en toestemming blijven verborgen. Er wordt niets verwijderd."),
 ]),
]

VAC_GROUPS = [
 ("Vacatures aan of uit", "De hoofdschakelaar voor banen en werkgevers.", [
   ("Werkgevers actief","Kandidaten zien banen en de banenkaart. Werkgevers kunnen vacatures plaatsen.","EmployersEnabled",True,"Uit: kandidaten zien geen banen meer. Werkgevers kunnen niet plaatsen."),
   ("Werkgevers fase 2 (Maqqie)","Extra stappen voor werkgevers. Werkt alleen als “Werkgevers actief” aan staat.","EmployerPhase2Enabled",False,None),
 ]),
 ("Plaatsen en controleren", "Hoe vacatures geplaatst en gecontroleerd worden.", [
   ("AI-vacaturemoderatie","Een AI-controle voordat een vacature live gaat.","VacancyContentModerationEnabled",True,"Uit: vacatures gaan zonder deze controle live."),
   ("Gratis publiceren tot","Tot deze datum is plaatsen gratis.","FreePublishUntil","31-12-2026",None),
   ("Externe vacatures (kandidaat)","Kandidaten delen, bewaren en solliciteren op vacatures van andere sites.","CandidateExternalVacanciesEnabled",False,None),
 ]),
 ("Matching en na de match", "Kandidaten en werkgevers bij elkaar brengen.", [
   ("Proactieve matching","Lobsy zoekt voor de kandidaat en maakt een shortlist voor werkgevers.","ProactiveMatchingEnabled",False,None),
   ("Matchkalibratie V1","Fijn afstellen hoe de match wordt berekend.","MatchCalibrationV1Enabled",False,None),
   ("Na de match","Gesprek plannen, berichten en uitkomst.","AfterMatchEnabled",True,None),
   ("Team- en vacaturefit","Vragenlijsten over de werkplek en het team, voor een betere match.","EmployerFitQuestionnairesEnabled",False,None),
 ]),
 ("Werkgevers en bedrijven", "Extra's voor werkgevers en bedrijven.", [
   ("Bedrijvenkaart en “Ik wil hier werken”","Kandidaten kunnen bij een bedrijf aangeven dat ze er willen werken.","CompanyMapInitiativeEnabled",True,None),
   ("Kandidatenkaart (betaald)","Werkgevers zoeken zelf kandidaten.","KandidatenkaartEnabled",False,None),
   ("Kandidaatinzichten beschikbaar","Werkgevers kunnen inzichten over kandidaten ontgrendelen met tokens.","CandidateInsightsEnabled",True,None),
   ("Looptijd ontgrendeling","Hoe lang een betaalde ontgrendeling geldig blijft.","CandidateInsightsUnlockDays","30","dagen"),
   ("Ontgrendelen per vestiging","Per vestiging betaalt de vestigingsmanager. Anders alleen de bedrijfsmanager.","CandidateInsightsUnlockPerBranch",False,None),
   ("Opleidingspartners","Opleidingen en workshops van partners.","TrainingPartnersEnabled",False,None),
 ]),
 ("Loopbaan-APK", "De Loopbaan-APK voor teams bij werkgevers.", [
   ("Loopbaan-APK aan","Teamcodes en de medewerkersflow.","EmployerLoopbaanApkEnabled",False,None),
   ("Loopbaan-APK: prijs Basis","Leeg = “Prijs op aanvraag”.","LoopbaanApkBasisPrice","",None),
   ("Loopbaan-APK: prijs Uitgebreid","Meestal hoger dan Basis. Leeg = “Prijs op aanvraag”.","LoopbaanApkUitgebreidPrice","",None),
   ("Loopbaan-APK: prijseenheid","Vrije tekst, bijvoorbeeld “per medewerker”.","LoopbaanApkPriceUnit","",None),
 ]),
 ("Grenzen tegen misbruik", "Maximaal aantal sollicitaties per kandidaat.", [
   ("Anti-bot: sollicitaties per minuut","Korte limiet tegen scripts. Normale kandidaten merken dit zelden.","CandidateApplyPerMinuteLimit","5","per minuut"),
   ("Sollicitaties per uur","Maximum per ingelogde kandidaat. Het account wordt niet geblokkeerd.","CandidateApplyPerHourLimit","10","per uur"),
   ("Sollicitaties per dag","Daglimiet per kandidaat. Het account wordt niet geblokkeerd.","CandidateApplyPerDayLimit","20","per dag"),
 ]),
]

ALG_GROUPS = [
 ("Sales", "Partnerprogramma's.", [
   ("Ambassadeursprogramma","Uit (standaard): geen pagina's, links of nieuwe commissie. Bestaande gegevens blijven bewaard.","AmbassadorsEnabled",False,None),
 ]),
 ("Beveiliging", "Inloggen, sessies en toegang tot persoonsgegevens.", [
   ("Tweestapsverificatie (2FA)","Verplicht voor beheerders en managers bij inloggen met wachtwoord.","MfaPolicy","Verplicht ▾",None),
   ("Sessie sluit na","Automatisch uitloggen bij geen activiteit.","SessionInactivityTimeoutMinutes","30","min"),
   ("Beheerders melden bij support-toegang","Alle beheerders krijgen een e-mail als iemand tijdelijk persoonsgegevens inziet.","SupportAccessNotifyAdmins",True,None),
   ("Gebruiker informeren bij support-toegang","De gebruiker ziet op zijn privacypagina dat support zijn gegevens heeft ingezien.","SupportAccessNotifySubject",True,None),
 ]),
 ("Demo & test", "Hulpmiddelen die nooit in Productie aan mogen.", [
   ("Antwoorden wijzigen (tests)","Toont “Antwoorden wijzigen” op afgeronde tests.","TestEditModeEnabled",False,None),
   ("Voorbeeld-PDF (tests)","Toont “Bekijk voorbeeld-PDF” op testresultaten.","SamplePdfEnabled",False,None),
   ("Authenticator bij sollicitatie","Laat kandidaten bij solliciteren een extra code gebruiken. Staat los van 2FA bij inloggen.","AuthenticatorEnabled",False,None),
 ]),
 ("Algemeen", "Adres en herinneringen.", [
   ("Publieke URL","Adres van de website. Wordt gebruikt in links in e-mails.","PublicWebBaseUrl","https://acceptatie.lobsy.nl",None),
   ("Werkgevers opnieuw benaderen","Na hoeveel dagen zonder activiteit krijgt een werkgever één herinneringsmail?","InactiveCompanyDays","30","dagen"),
   ("Onderhoudsmodus","Zet de website tijdelijk op onderhoud, met een melding voor bezoekers.","Maintenance (panel)",False,None),
 ]),
]

def srow(r, mirror=None, key_show=True):
    t,d,key = r[0],r[1],r[2]
    v = r[3]; imp = r[4] if len(r)>4 else None
    if isinstance(v,bool):
        right = sw(v)
    else:
        unit = ''
        if imp and imp in ('dagen','min','per minuut','per uur','per dag'): unit, imp = imp, None
        w = 'width:190px' if ('http' in v or '▾' in v or len(v)>6) else 'width:90px'
        right = f'<span class="val"><span class="inp" style="{w};text-align:{"left" if ("http" in v or "▾" in v) else "right"}">{v}</span>{unit}</span>'
    im = f'<div><span class="imp">{imp}</span></div>' if imp else ''
    mr = f'<span class="mirror">Ook onder {mirror} ↗</span>' if mirror else ''
    kk = f'<span class="key">{key}</span>' if key_show else ''
    return f'<div class="trow"><div class="tx"><b>{t}</b>{mr}<p>{d}</p>{im}{kk}</div>{right}</div>'

def subcard(g, mirror=None):
    title,desc,rows = g
    return f'<div class="sg"><h3>{title}</h3><p class="sd">{desc}</p>{"".join(srow(r,mirror) for r in rows)}</div>'

def banner(txt):
    return f'<div class="note" style="margin-bottom:14px">{INFO}<div>{txt}</div></div>'

def instellingen_v2(k):
    p = P[k]
    groups = {'scholen':SCH_GROUPS,'onboarding':ONB_GROUPS,'vacatures':VAC_GROUPS}[k]
    cards = ''.join(subcard(g) for g in groups)
    if k=='scholen':
        cards += subcard(SCH_RET)
    n = sum(len(g[2]) for g in groups) + (2 if k=='scholen' else 0)
    return head(p['name'],p['name'],p['lead'],p['create']) + subtabs(SUB,'Instellingen') + f'''
<div class="sect-h"><h2>Instellingen voor {p["name"].lower()}</h2><span class="new">NIEUW</span><span class="vb">VOORBEELD-standen · {n} instellingen, allemaal getoond</span></div>
{banner(f'Dit zijn <b>dezelfde instellingen</b> als bij <b>Algemeen › Instellingen</b>. Er is maar één waarde. <b>Elke schakelaar vraagt eerst “Weet je het zeker?”</b> met uitleg over de gevolgen. Pas daarna verandert hij.')}
<div class="cols2" data-zone="settings">{cards}</div>'''

def algemeen_settings_v2():
    def block(name, groups):
        n = sum(len(g[2]) for g in groups)
        return f'<div class="grp"><div class="gh"><h2>{name}</h2><span class="hint">{n} instellingen · ook onder {name} › Instellingen</span></div><div class="cols2">{"".join(subcard(g,name) for g in groups)}</div></div>'
    only = f'<div class="grp"><div class="gh"><h2>Alleen hier (hoort bij geen pijler)</h2><span class="hint">{sum(len(g[2]) for g in ALG_GROUPS)} instellingen</span></div><div class="cols2">{"".join(subcard(g) for g in ALG_GROUPS)}</div></div>'
    return head('Algemeen › Instellingen','Instellingen','Alle schakelaars van het platform, gegroepeerd per pijler. Schakelaars van een pijler staan ook in die pijler.') + subtabs(ALG_SUB,'Instellingen') + f'''
{banner('Het label <span class="mirror" style="margin:0">Ook onder Scholen ↗</span> betekent: dezelfde instelling staat ook in het Scholen-tab. Er is één waarde, op twee plekken te zien. Elke schakelaar vraagt eerst om bevestiging. <span class="vb">VOORBEELD-standen</span>')}
{block('Scholen',SCH_GROUPS+[SCH_RET])}{block('Onboarding',ONB_GROUPS)}{block('Vacatures',VAC_GROUPS)}{only}'''

def popup():
    return f'''<div class="overlay" style="background:rgba(60,50,30,.35)"></div>
<div class="popup" data-zone="popup"><h2>Weet je het zeker?</h2>
<p class="pl">Je staat op het punt een instelling te veranderen.</p>
<div class="pu-dir">Instelling: <b>Scholen-portalen actief</b></div>
<div class="pu-dir"><span class="sw on"></span><span>Aan</span><span class="arr">→</span><span class="sw"></span><span>Uit</span></div>
<div class="pu-box off"><b>Wat gebeurt er als je dit uitzet?</b><ul><li>Scholen, leraren en leerlingen kunnen hun eigen pagina's niet meer openen.</li><li>Er wordt niets verwijderd. Als je dit weer aanzet, is alles terug.</li><li>Het opruimen van oude gegevens (bewaartermijn) gaat gewoon door.</li></ul></div>
<div class="pu-box"><b>Wie merkt het?</b><ul><li>Alle scholen en leerlingen die nu Lobsy gebruiken.</li></ul></div>
<div class="pu-btn"><a class="btn">Annuleren</a><a class="btn pri">Ja, zet uit</a></div></div>'''

def popup_page_body():
    return instellingen_v2('scholen')

if __name__=='__main__':
    pass

def page2(active, body, width=1280, drawer='', title=''):
    h = page(active, body, width, drawer, title)
    return h.replace('</style>', CSS2 + '</style>', 1)

def run_v2():
    D=1280
    jobs=[]
    def add(n,active,body,w=D,drawer=''):
        write(n,page2(active,body,w,drawer,n)); jobs.append((os.path.join(HERE,n+'.html'),w,os.path.join(HERE,n+'.png')))
    add('07-scholen-instellingen','scholen',instellingen_v2('scholen'))
    add('11-onboarding-instellingen','onboarding',instellingen_v2('onboarding'))
    add('15-vacatures-instellingen','vacatures',instellingen_v2('vacatures'))
    add('16-algemeen-instellingen','algemeen',algemeen_settings_v2())
    add('18-bevestig-schakelaar','scholen',instellingen_v2('scholen'),D,popup())
    from shot import shoot
    res=shoot(jobs)
    old=json.load(open(os.path.join(HERE,'zones.json')))
    old.update(res); json.dump(old,open(os.path.join(HERE,'zones.json'),'w'),indent=1)
    for k,v in res.items(): print(os.path.basename(k),'overflowX' if v.get('_overflow') else 'ok')
