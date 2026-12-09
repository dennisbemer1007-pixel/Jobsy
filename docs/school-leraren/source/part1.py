from common import *

def donut(done, busy, idle):
    tot = done + busy + idle
    C = 2 * 3.14159 * 54
    segs = [(done, '#33505f'), (busy, '#c4552a'), (idle, '#ddd8cf')]
    out, off = '', 0
    for n, col in segs:
        if n == 0: continue
        ln = C * n / tot
        out += f'<circle r="54" cx="70" cy="70" fill="none" stroke="{col}" stroke-width="20" stroke-dasharray="{ln:.1f} {C-ln:.1f}" stroke-dashoffset="{-off:.1f}" transform="rotate(-90 70 70)"/>'
        off += ln
    return f'<svg width="140" height="140" viewBox="0 0 140 140" role="img" aria-label="{done} afgerond, {busy} bezig, {idle} nog niet gestart">{out}</svg>'

PUPILS_OPEN = [
 ('VB7-A1K','d',60,'03-12 10:14'),('VB7-B2M','d',60,'03-12 10:20'),('VB7-C3P','d',60,'04-12 09:02'),
 ('VB7-D4R','d',60,'04-12 09:11'),('VB7-E5T','d',60,'04-12 11:45'),('VB7-F6W','b',34,'08-12 13:30'),
 ('VB7-G7X','n',0,'—'),('VB7-H8Z','n',0,'—')]
PUPILS_LOCK = [
 ('VB7-A1K','d',60,'03-12 10:14'),('VB7-B2M','d',60,'03-12 10:20'),('VB7-F6W','b',34,'08-12 13:30'),
 ('VB7-G7X','n',0,'—'),('VB7-H8Z','n',0,'—'),('VB7-J9Q','n',0,'—')]

ST = {'d':('Afgerond','ok'),'b':('Bezig','busy'),'n':('Nog niet gestart','')}
def tile(i, p):
    code, s, q, last = p
    lab = {'d': I['check']+'Klaar', 'b': I['clock']+'Bezig', 'n': I['dot']+'Nog niet gestart'}[s]
    return f'<a class="tile {s}"><span class="c">{code}</span><span class="s">{lab}</span></a>'

def interest_rows():
    rows = [('Praktisch',4),('Onderzoekend',3),('Creatief',3),('Helpend',2),('Ondernemend',1),('Ordenend',1)]
    o = ''
    for n, v in rows:
        dots = ''.join(f'<i class="{"f" if k < v else ""}"></i>' for k in range(5))
        o += f'<div class="hb"><span>{n}</span><span class="dots" aria-hidden="true">{dots}</span><span class="t">{v} van 5</span></div>'
    return o

def groepsbeeld_open():
    return f'''
<section class="card is-new mt" aria-labelledby="gb">
 <div style="display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap;align-items:center">
  <h2 id="gb" style="margin:0">Groepsbeeld van de klas {NEW}</h2>
  <span class="lock">{I['lock']} Anoniem · vanaf 5 afgeronde tests</span>
 </div>
 <p class="hint">Dit zijn de antwoorden van de 5 leerlingen die klaar zijn. Je ziet geen namen en niet wie wat koos.</p>
 <div class="grid g3">
  <div>
   <h3 style="font-size:15px">Interesses in de klas</h3>
   <p class="note" style="margin:2px 0 6px">Hoeveel leerlingen dit noemen. Een kind kan meer dan één interesse hebben.</p>
   {interest_rows()}
  </div>
  <div>
   <h3 style="font-size:15px">Wat drijft de klas</h3>
   <p class="note" style="margin:2px 0 8px">Wat leerlingen het belangrijkst vinden.</p>
   <span class="pill">Iets goed afmaken <b>3</b></span><span class="pill">Samenwerken <b>2</b></span><span class="pill">Anderen helpen <b>2</b></span><span class="pill">Buiten zijn <b>1</b></span>
  </div>
  <div>
   <h3 style="font-size:15px">Droombanen</h3>
   <p class="note" style="margin:2px 0 8px">Wat leerlingen zelf kozen.</p>
   <span class="pill">Dierenverzorger <b>2</b></span><span class="pill">Bakker <b>1</b></span><span class="pill">Timmerman <b>1</b></span><span class="pill">Nog niet gekozen <b>1</b></span>
  </div>
 </div>
 <div class="cream" style="border-radius:12px;padding:12px 16px;margin-top:14px">
  <b style="color:var(--brand)">Gesprek in de klas</b>
  <ul class="list" style="margin-top:4px"><li>• Welke interesses herkennen jullie in de klas?</li><li>• Wat is voor jullie belangrijk in werk of school?</li><li>• Welke droombanen verrassen jullie?</li></ul>
 </div>
 <p style="margin:12px 0 0"><a class="btn sm">Alle groepsresultaten</a></p>
</section>'''

def groepsbeeld_locked(n=2):
    dots = ''.join(f'<i class="{"f" if k < n else ""}"></i>' for k in range(5))
    return f'''
<section class="card cream is-new mt" aria-labelledby="gb">
 <div style="display:flex;justify-content:space-between;gap:10px;flex-wrap:wrap;align-items:center">
  <h2 id="gb" style="margin:0">Groepsbeeld van de klas {NEW}</h2>
  <span class="lock">{I['lock']} Anoniem · vanaf 5 afgeronde tests</span>
 </div>
 <div style="display:flex;gap:18px;align-items:center;flex-wrap:wrap;margin-top:12px">
  <div><span class="dots" style="gap:7px">{dots.replace('<i','<i style="width:20px;height:20px"')}</span>
  <div class="note" style="margin-top:6px">{n} van 5 afgeronde tests</div></div>
  <div style="flex:1;min-width:230px"><b style="color:var(--brand)">Nog {5-n} afgeronde tests nodig.</b><br>
  <span class="note" style="font-size:13.5px">Dan verschijnt hier het groepsbeeld. We wachten op 5 kinderen, zodat je nooit kunt zien wat één kind koos. Dit is om de privacy van de kinderen.</span></div>
 </div>
</section>'''

def build(state):
    P = PUPILS_OPEN if state == 'open' else PUPILS_LOCK
    n_done = sum(1 for p in P if p[1]=='d'); n_busy = sum(1 for p in P if p[1]=='b'); n_idle = sum(1 for p in P if p[1]=='n')
    tot = len(P)
    summary = f'<b>{n_done} van de {tot} leerlingen zijn klaar.</b> {n_busy} is bezig. {n_idle} moeten nog beginnen.'
    tiles = ''.join(tile(i, p) for i, p in enumerate(P))
    rows = ''
    for i, (code, s, q, last) in enumerate(P, 1):
        lab, cls = ST[s]
        bar = f'<span class="bar{" b" if s=="b" else ""}"><i style="width:{q/60*100:.0f}%"></i></span>{q}/60'
        act = (f'<a class="btn sm gold">{I["file"]} Open paspoort</a>' if s=='d'
               else '<span class="note">Paspoort komt na afronden</span>')
        rows += f'<tr><td>{i}</td><td class="mono">{code}</td><td><span class="chip {cls}">{lab}</span></td><td style="white-space:nowrap">{bar}</td><td style="white-space:nowrap">{last}</td><td>{act}</td></tr>'
    todo = ''.join(f'<li style="display:flex;justify-content:space-between;align-items:center;padding:9px 0;border-bottom:1px solid #eee7d8"><span><span class="mono">{c}</span><br><span class="note">{"nog niet ingelogd" if s=="n" else "bezig, laatst 08-12"}</span></span><span class="chip {"busy" if s=="b" else ""}">{ST[s][0]}</span></li>' for c,s,q,l in P if s!='d')
    gb = groepsbeeld_open() if state=='open' else groepsbeeld_locked(n_done)
    main = f'''
<div class="crumbs">Mijn klas / Klasoverzicht</div>
<h1>Klas 7A</h1>
<p class="sub">Groep 7 · 2026–2027 · {tot} codes</p>
<div class="btns"><a class="btn">Testvenster</a><a class="btn">Codelijst printen (PDF)</a><a class="btn">Download CSV</a><a class="btn gold">{I['dl']} Exporteren{NEW}</a></div>

<section class="card cream is-new" aria-label="Zo staat de klas ervoor">
 <h2 style="margin-bottom:2px">Zo staat de klas ervoor {NEW}</h2>
 <p style="margin:0 0 12px;font-size:15.5px">{summary}</p>
 <div class="tiles{" t8" if tot==8 else ""}">{tiles}</div>
 <div class="legend-row"><span><i style="background:#2c6b4c"></i>Klaar: tik om het paspoort te openen</span><span><i style="background:#c4552a"></i>Bezig</span><span><i style="background:#c9c3b4"></i>Nog niet gestart</span></div>
</section>

<div class="grid g4 mt">
 <div class="card kpi"><small>Leerlingen</small><b>{tot}</b></div>
 <div class="card kpi"><small>Afgerond {CHG}</small><b>{n_done}/{tot}</b><span>{n_done} van {tot} leerlingen</span></div>
 <div class="card kpi"><small>Bezig</small><b>{n_busy}</b></div>
 <div class="card kpi"><small>Gem. tijd</small><b>14 min</b></div>
</div>

<div class="grid g2 mt">
 <div class="card"><h2>Voortgang van de klas</h2>
  <div style="display:flex;gap:22px;align-items:center;flex-wrap:wrap">{donut(n_done,n_busy,n_idle)}
   <div style="font-size:14px;flex:1;min-width:170px">
    <div style="display:flex;justify-content:space-between;margin:5px 0"><span><i style="display:inline-block;width:10px;height:10px;background:#33505f;border-radius:2px;margin-right:8px"></i>Afgerond</span><b>{n_done}</b></div>
    <div style="display:flex;justify-content:space-between;margin:5px 0"><span><i style="display:inline-block;width:10px;height:10px;background:#c4552a;border-radius:2px;margin-right:8px"></i>Bezig</span><b>{n_busy}</b></div>
    <div style="display:flex;justify-content:space-between;margin:5px 0"><span><i style="display:inline-block;width:10px;height:10px;background:#ddd8cf;border-radius:2px;margin-right:8px"></i>Nog niet gestart</span><b>{n_idle}</b></div>
   </div></div></div>
 <div class="card"><h2>Nog niet klaar</h2>
  <div style="display:flex;justify-content:space-between"><span class="hint" style="margin:0">{n_busy+n_idle} codes · zoek de naam op je eigen lijst</span><a class="note" style="color:var(--brand);font-weight:700">Alle codes</a></div>
  <ul style="list-style:none;margin:6px 0 0;padding:0">{todo}</ul></div>
</div>

{gb}

<section class="card mt" aria-labelledby="lc">
 <div style="display:flex;justify-content:space-between;align-items:center;gap:8px;flex-wrap:wrap"><h2 id="lc" style="margin:0">Leerlingcodes</h2><a class="note" style="color:var(--brand);font-weight:700">Alle codes</a></div>
 <p class="hint">Namen staan op jouw eigen lijst. Je ziet een code, geen naam.</p>
 <div class="searchrow is-new"><div class="input ph">Zoek op code of nummer {NEW}</div><span style="display:flex;gap:6px;flex-wrap:wrap"><span class="chip gold">Alle</span><span class="chip">Afgerond</span><span class="chip">Bezig</span><span class="chip">Nog niet gestart</span></span></div>
 <div class="swipe">← veeg opzij voor meer →</div><div class="tw"><table style="min-width:760px"><thead><tr><th>#</th><th>Code</th><th>Status</th><th>Voortgang</th><th>Laatst actief</th><th>Paspoort {CHG}</th></tr></thead><tbody>{rows}</tbody></table></div>
 <p class="note" style="margin:10px 0 0">De volgorde is de volgorde van de codes. Er is geen ranglijst.{NEW}</p>
</section>
'''
    tip = ('Het groepsbeeld verschijnt als 5 leerlingen klaar zijn. Zo blijft elk kind anoniem.' if state=='open'
           else 'Nog even geduld. Bij 5 afgeronde tests laat ik het groepsbeeld zien.')
    return doc('teacher', 'overzicht', main, tip, 'Lerarendashboard')
