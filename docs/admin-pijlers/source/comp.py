import json,os,sys
sys.path.insert(0,'/workspace/admin-mockups')
from shot import shoot
H='/workspace/admin-mockups/'
z=json.load(open(H+'zones.json'))
pages=[('Scholen','02-scholen-dashboard'),('Onboarding','08-onboarding-dashboard'),('Vacatures','12-vacatures-dashboard')]
S=0.5
colors={'maintabs':('#b3541e','1'),'header':('#2f6fb0','2'),'subtabs':('#6a3fa0','3'),'kpis':('#3a8a4a','4'),'attention':('#c8901a','5'),'table':('#c8901a','5'),'links':('#9a2f6a','6')}
cols=''
for name,f in pages:
    zz=z[H+f+'.png']
    boxes=''
    for k,(c,n) in colors.items():
        x,y,w,h=zz[k]
        if k=='maintabs': x,w=0,1280
        boxes+=f'<div class="bx" style="left:{x*S}px;top:{y*S}px;width:{w*S}px;height:{h*S}px;border-color:{c}"><span style="background:{c}">{n}</span></div>'
    cols+=f'<div class="col"><h2>{name}</h2><div class="shot"><img src="{f}.png" width="{1280*S}">{boxes}</div></div>'
leg=[('1','Hoofdtabs','Algemeen · Scholen · Onboarding · Vacatures. Altijd bovenaan, op dezelfde plek.'),('2','Titel + knop','Titel links. Rechtsboven altijd één knop om iets aan te maken: “+ School / + Kandidaat / + Vacature aanmaken”.'),('3','Sub-tabs','Dashboard · Beheren · Accounts · Instellingen. Kleiner en lichter dan de hoofdtabs, zelfde volgorde.'),('4','Vier cijferkaarten','Zelfde kaartstijl en zelfde plek. Alleen de cijfers verschillen.'),('5','Aandacht nodig + tabel','Links wat actie vraagt, rechts één overzichtstabel.'),('6','Snel naar','De bestaande beheerpagina’s van deze pijler.')]
lg=''.join(f'<li><i style="background:{colors[{"1":"maintabs","2":"header","3":"subtabs","4":"kpis","5":"attention","6":"links"}[n]][0]}">{n}</i><div><b>{t}</b><br>{d}</div></li>' for n,t,d in leg)
html=f'''<!doctype html><meta charset="utf-8"><style>
body{{margin:0;background:#f8f3e7;font-family:Nunito,sans-serif;color:#2e2a22;width:2080px;padding:28px 40px 36px;box-sizing:border-box}}
h1{{font-family:Fraunces,serif;color:#0a2044;font-size:34px;margin:0 0 4px}}p.s{{margin:0 0 20px;color:#74694f;font-size:17px}}
.row{{display:flex;gap:40px}}.col h2{{font-family:Fraunces,serif;color:#0a2044;font-size:24px;margin:0 0 8px}}
.shot{{position:relative;border:1px solid #eadfc4;border-radius:12px;overflow:hidden;width:640px;background:#fff}}.shot img{{display:block}}
.bx{{position:absolute;border:2.5px dashed;border-radius:6px;box-sizing:border-box;pointer-events:none}}.bx span{{position:absolute;right:-1px;top:-1px;color:#fff;font:800 13px Nunito;padding:1px 8px;border-radius:0 5px 0 6px}}
ul{{list-style:none;display:grid;grid-template-columns:repeat(3,1fr);gap:14px 30px;margin:24px 0 0;padding:0}}li{{display:flex;gap:12px;font-size:15px;line-height:1.35}}li i{{flex:none;width:26px;height:26px;border-radius:50%;color:#fff;font:800 14px Nunito;font-style:normal;display:grid;place-items:center}}
.vb{{display:inline-block;font:800 11px Nunito;color:#8a6a1f;background:#fbf1d6;border:1px dashed #c8a04a;border-radius:99px;padding:1px 9px;margin-left:10px;vertical-align:middle}}
</style><h1>Drie pijlers, één opzet <span class="vb">VOORBEELD · verzonnen cijfers</span></h1><p class="s">Scholen, Onboarding en Vacatures hebben precies dezelfde pagina. Alleen de inhoud verschilt. De gekleurde vakken laten zien wat overal gelijk is.</p>
<div class="row">{cols}</div><ul>{lg}</ul>'''
open(H+'17-vergelijking-drie-pijlers.html','w').write(html)
shoot([(H+'17-vergelijking-drie-pijlers.html',2080,H+'17-vergelijking-drie-pijlers.png')])
