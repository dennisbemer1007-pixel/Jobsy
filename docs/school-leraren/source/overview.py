import os
from shoot import run
D = os.path.dirname(os.path.abspath(__file__))
CSS = """
*{box-sizing:border-box}body{margin:0;background:#f6f2ea;font-family:Nunito,sans-serif;color:#1b2640;width:1500px;padding:36px 36px 44px}
h1{margin:0;color:#0a2044;font-size:34px}p.l{margin:6px 0 16px;color:#69738a;font-size:16px}
.new{display:flex;gap:12px;flex-wrap:wrap;margin:0 0 24px}.new span{background:#f8efd4;border:1px solid #e3cf94;border-radius:999px;padding:6px 14px;font-size:14px;color:#5b4310}
.new b{color:#7a5a12;font-size:11px;letter-spacing:.04em;margin-right:6px}
.row{display:flex;gap:32px;align-items:flex-start;margin-bottom:30px}
.f{flex:none}.f .cap{font-weight:800;color:#0a2044;margin:0 0 8px;font-size:15px}.f img{display:block;border:1px solid #e4dccb;border-radius:12px;box-shadow:0 4px 16px rgba(80,60,20,.1);background:#fff}
.d img{width:696px}
.m{position:relative;width:390px;height:1250px;overflow:hidden;border-radius:12px;border:1px solid #e4dccb;box-shadow:0 4px 16px rgba(80,60,20,.1)}
.m img{width:390px;border:0;border-radius:0;box-shadow:none;display:block}
.m::after{content:'';position:absolute;left:0;right:0;bottom:0;height:90px;background:linear-gradient(180deg,rgba(246,242,234,0),#f6f2ea)}
.hint{font-size:12.5px;color:#69738a;margin:6px 0 0}
.ft{color:#69738a;font-size:13px;margin-top:6px}
"""
def build(name, title, lead, news, desk, mob):
    d = ''.join(f'<div class="f d"><p class="cap">{c}</p><img src="{i}"></div>' for i, c in desk)
    m = ''.join(f'<div class="f"><p class="cap">{c}</p><div class="m"><img src="{i}"></div><p class="hint">Bovenste deel van de mobiele pagina (390 breed). Volledig: zie het losse bestand.</p></div>' for i, c in mob)
    n = ''.join(f'<span><b>NIEUW</b>{x}</span>' for x in news)
    h = f'<!doctype html><html><head><meta charset="utf-8"><style>{CSS}</style></head><body><h1>{title}</h1><p class="l">{lead}</p><div class="new">{n}</div><div class="row">{d}</div><div class="row">{m}</div><p class="ft">MOCKUP met voorbeeldgegevens · Lobsy groep 7/8 schoolportaal · acceptatie · geen scores of percentages van kinderen</p></body></html>'
    p = f'{D}/_ov-{name}.html'; open(p, 'w').write(h)
    return (p, f'{D}/0-overzicht-{name}.png', 1572, 1)

jobs = [
 build('1-lerarendashboard', 'Deel 1 · Lerarendashboard', 'Klas 7A van een leraar: wie is klaar, het anonieme groepsbeeld (vanaf 5) en het paspoort per leerling.',
   ['Klastegels met één zin: "5 van de 8 klaar"', 'Groepsbeeld met tellingen, zonder ranglijst', 'Duidelijke wachtstand bij minder dan 5', 'Knop "Open paspoort" per leerling'],
   [('1-lerarendashboard-groepsbeeld-desktop.png','Desktop · 5 of meer klaar: groepsbeeld zichtbaar'),('1-lerarendashboard-vergrendeld-desktop.png','Desktop · minder dan 5 klaar: groepsbeeld wacht')],
   [('1-lerarendashboard-groepsbeeld-mobiel.png','Mobiel · groepsbeeld zichtbaar'),('1-lerarendashboard-vergrendeld-mobiel.png','Mobiel · groepsbeeld wacht')]),
 build('2-schoolrol', 'Deel 2 · Schoolrol (Leraren en rollen)', 'De schoolbeheerder nodigt collega\'s uit, kiest een rol, wijst klassen toe en ziet wie 2FA nog moet instellen.',
   ['Rol: Schoolbeheerder of Leraar, met uitleg', '2FA in gewone taal in drie stappen', 'Klassen zonder leraar worden gemeld', '"Dit ziet deze persoon" bij het uitnodigen'],
   [('2-schoolrol-overzicht-desktop.png','Desktop · overzicht met rollen en 2FA'),('2-schoolrol-uitnodigen-klassen-desktop.png','Desktop · uitnodigen en klassen toewijzen')],
   [('2-schoolrol-overzicht-mobiel.png','Mobiel · overzicht'),('2-schoolrol-uitnodigen-klassen-mobiel.png','Mobiel · uitnodigen')]),
 build('3-export', 'Deel 3 · Exporteren', 'Eén plek om klasgegevens te downloaden, met een duidelijke privacy-uitleg voor je downloadt.',
   ['Nieuwe pagina "Exporteren" voor de leraar', 'Klasoverzicht (CSV) en alle paspoorten (PDF)', 'Privacykader + vinkje voor je downloadt', 'Export-menu bij Resultaten van de school'],
   [('3-export-leraar-desktop.png','Desktop · leraar: Exporteren'),('3-export-schoolbeheerder-desktop.png','Desktop · schoolbeheerder: Resultaten + export')],
   [('3-export-leraar-mobiel.png','Mobiel · leraar'),('3-export-schoolbeheerder-mobiel.png','Mobiel · schoolbeheerder')]),
]
run(jobs)
