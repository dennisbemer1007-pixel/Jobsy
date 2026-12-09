import math, os
HERE=os.path.dirname(os.path.abspath(__file__))

def mini_gauge(zone, w=46):
    """very small half-circle gauge; needle in the middle of zone 0,1,2"""
    cx,cy,R,r=50,50,46,27
    def pt(rad,deg):
        a=math.radians(deg); return (cx+rad*math.cos(a), cy-rad*math.sin(a))
    zones=['#fbf1da','#f3d68c','#e0ad45']
    edges=['#e3d2aa','#cfae57','#b98d2c']
    s=''
    gap=3
    for i in range(3):
        a0=180-i*60-gap/2; a1=180-(i+1)*60+gap/2
        x0,y0=pt(R,a0); x1,y1=pt(R,a1); x2,y2=pt(r,a1); x3,y3=pt(r,a0)
        s+=f'<path d="M {x0:.1f} {y0:.1f} A {R} {R} 0 0 1 {x1:.1f} {y1:.1f} L {x2:.1f} {y2:.1f} A {r} {r} 0 0 0 {x3:.1f} {y3:.1f} Z" fill="{zones[i]}" stroke="{edges[i]}" stroke-width="1.2"/>'
    ang=180-(zone*60+30)
    nx,ny=pt(R-7,ang)
    perp=math.radians(ang+90); b=3.2
    bx1,by1=cx+b*math.cos(perp), cy-b*math.sin(perp)
    bx2,by2=cx-b*math.cos(perp), cy+b*math.sin(perp)
    s+=f'<path d="M {bx1:.1f} {by1:.1f} L {nx:.1f} {ny:.1f} L {bx2:.1f} {by2:.1f} Z" fill="#0a2044"/>'
    s+=f'<circle cx="{cx}" cy="{cy}" r="6" fill="#0a2044"/><circle cx="{cx}" cy="{cy}" r="2.4" fill="#f6e3b0"/>'
    h=w*56/100
    return f'<svg class="mg" viewBox="0 0 100 56" width="{w}" height="{h:.0f}" aria-hidden="true">{s}</svg>'

def dots(n):
    return '<span class="dots">'+''.join(f'<i class="{"on" if i<n else ""}"></i>' for i in range(3))+'</span>'

def chip_dots(text, n):
    return f'<span class="chip">{dots(n)}<span>{text}</span></span>'

def chip_word(text):
    return f'<span class="chip"><img class="chip-lob" src="assets/kreeft-portret.png" alt=""><span>{text}</span></span>'

def chip_meter(text, zone):
    return f'<span class="chip chip-meter">{mini_gauge(zone)}<span>{text}</span></span>'

CSS='''
@font-face{font-family:"Nunito Sans";src:url("assets/fonts/nunito-sans-latin-400-normal.woff2") format("woff2");font-weight:400}
@font-face{font-family:"Nunito Sans";src:url("assets/fonts/nunito-sans-latin-600-normal.woff2") format("woff2");font-weight:600}
@font-face{font-family:"Nunito Sans";src:url("assets/fonts/nunito-sans-latin-700-normal.woff2") format("woff2");font-weight:700}
@font-face{font-family:"Fraunces";src:url("assets/fonts/fraunces-latin-600-normal.woff2") format("woff2");font-weight:600}
@font-face{font-family:"Fraunces";src:url("assets/fonts/fraunces-latin-700-normal.woff2") format("woff2");font-weight:700}
*{box-sizing:border-box}
html,body{margin:0;padding:0;background:#fbf6ec;font-family:"Nunito Sans",sans-serif;color:#2b2a26}
.wrap{width:390px;padding:14px 14px 16px}
.vtag{display:flex;justify-content:space-between;align-items:center;margin:0 2px 10px}
.vtag b{font-family:"Fraunces",serif;color:#0a2044;font-size:17px;font-weight:700}
.vb{font-size:11px;font-weight:700;letter-spacing:.04em;text-transform:uppercase;color:#7a5a1e;background:#f6e6bd;border:1px solid #e2cb90;border-radius:999px;padding:3px 9px}
.card{background:#fffdf8;border:1px solid #e6dcc4;border-radius:22px;overflow:hidden;box-shadow:0 6px 18px rgba(122,90,30,.10)}
.photo{background:#f7efdc;border-bottom:1px solid #ece1c8;line-height:0}
.photo img{display:block;width:100%;height:auto}
.body{padding:14px 16px 16px}
.titlerow{display:flex;flex-direction:column;align-items:flex-start;gap:7px}
.jtitle{font-family:"Fraunces",serif;color:#0a2044;font-size:24px;font-weight:700;margin:0;line-height:1.15}
.metarow{display:flex;align-items:center;justify-content:space-between;gap:8px;margin-top:3px}
.jdom{margin:0;color:#8a6a2a;font-size:13.5px;font-weight:700}
.jblurb{margin:8px 0 0;font-size:15px;line-height:1.4;color:#3c3a34}
.chip{flex:none;display:inline-flex;align-items:center;gap:6px;height:28px;padding:0 10px 0 9px;border-radius:999px;border:1px solid #d9bd72;background:#fdf7e6;color:#0a2044;font-size:12.5px;font-weight:700;white-space:nowrap}
.dots{display:inline-flex;gap:3px}
.dots i{width:7px;height:7px;border-radius:50%;border:1.2px solid #c9a64a;background:transparent}
.dots i.on{background:#d9a93a;border-color:#c3932a}
.chip-lob{width:18px;height:18px;border-radius:50%;object-fit:cover}
.chip-meter{gap:6px;padding-left:8px}
.chiprow{display:flex;align-items:center;gap:8px}
.chip-hint{display:none}
.lob{display:flex;gap:8px;align-items:center;margin-top:12px;padding-top:11px;border-top:1px solid #efe5cf}
.lob img{width:32px;height:32px;border-radius:50%;background:#fff;border:1px solid #e6d5a8;flex:none;object-fit:cover}
.lob p{margin:0;font-size:13.5px;line-height:1.35;color:#4a463d}
'''

WHY='Je zei dat je graag buiten bent en dieren leuk vindt. Een dierenverzorger doet dat elke dag.'

def card(label, chip):
    return f'''<div class="wrap" id="v">
<div class="vtag"><b>{label}</b><span class="vb">Voorbeeld</span></div>
<div class="card">
<div class="photo"><img src="assets/dierenverzorger.webp" alt="Dierenverzorger met een konijn"></div>
<div class="body">
<p class="jtitle">Dierenverzorger</p>
<div class="metarow"><p class="jdom">Dieren en leven</p>{chip}</div>
<p class="jblurb">Je zorgt elke dag voor dieren: eten geven, verzorgen en kijken of ze gezond zijn.</p>
<div class="lob"><img src="assets/kreeft-portret.png" alt=""><p>{WHY}</p></div>
</div></div></div>'''

V={
 'subtiel-1-stipjes': card('Subtiel 1 · stipjes', chip_dots('Past goed bij jou', 2)),
 'subtiel-2-woord': card('Subtiel 2 · woord', chip_word('Past goed bij jou')),
 'subtiel-3-mini-meter': card('Subtiel 3 · mini-meter', chip_meter('Past goed bij jou', 1)),
}
for name, body in V.items():
    html=f'<!doctype html><html lang="nl"><head><meta charset="utf-8"><style>{CSS}</style></head><body>{body}</body></html>'
    open(os.path.join(HERE,f'{name}.html'),'w').write(html)
print('ok')
