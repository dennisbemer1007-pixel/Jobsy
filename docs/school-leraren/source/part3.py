from common import *

PRIV = f'''
<section class="card cream is-new" aria-labelledby="pv" style="border-left:4px solid var(--gold)">
 <div style="display:flex;gap:12px;align-items:flex-start">
  <span style="color:#8a6a1c;margin-top:2px">{I['shield']}</span>
  <div style="flex:1">
   <h2 id="pv" style="margin-bottom:4px">Dit zijn gegevens van kinderen {NEW}</h2>
   <div class="grid g2" style="gap:6px 28px">
    <ul class="list">
     <li><span class="y">{I['check']}</span><span>Je ziet <b>codes</b>, geen namen. De namenlijst houd je zelf.</span></li>
     <li><span class="y">{I['check']}</span><span>Alleen wat de leerling <b>zelf invulde</b>.</span></li>
     <li><span class="x">{I['x']}</span><span>Geen cijfers, geen percentages, geen ranglijst.</span></li>
    </ul>
    <ul class="list">
     <li><span class="y">{I['lock']}</span><span>Bewaar het bestand veilig: op de schoolschijf. Niet in een gewone e-mail of op een USB-stick.</span></li>
     <li><span class="y">{I['clock']}</span><span>Verwijder het bestand als je klaar bent.</span></li>
     <li><span class="y">{I['file']}</span><span>Lobsy schrijft op wie wat downloadt. Alleen de school kan dit lezen.</span></li>
    </ul>
   </div>
  </div>
 </div>
</section>'''

def dl_card(title, text, fmt, btn, new=False, existing_note='', disabled=False):
    n = NEW if new else ''
    cls = 'card is-new' if new else 'card'
    b = f'<a class="btn gold{" dis" if disabled else ""}">{I["dl"]} {btn}</a>'
    return (f'<div class="{cls}" style="display:flex;flex-direction:column;gap:6px"><div style="display:flex;justify-content:space-between;gap:8px;align-items:flex-start">'
            f'<h2 style="font-size:16px;margin:0">{title}{n}</h2><span class="chip">{fmt}</span></div>'
            f'<p class="hint" style="margin:0;flex:1">{text}</p><div>{b}</div></div>')

def preview_table():
    rows = [('VB7-A1K','Afgerond','03-12-2026','Praktisch, Onderzoekend, Creatief','Iets goed afmaken','Dierenverzorger'),
            ('VB7-B2M','Afgerond','03-12-2026','Helpend, Praktisch, Ordenend','Samenwerken','Bakker'),
            ('VB7-C3P','Afgerond','04-12-2026','Creatief, Onderzoekend, Praktisch','Anderen helpen','—'),
            ('VB7-F6W','Bezig','—','—','—','—')]
    tr = ''.join(f'<tr><td class="mono" style="white-space:nowrap">{a}</td><td>{b}</td><td style="white-space:nowrap">{c}</td><td>{d}</td><td>{e}</td><td>{f}</td></tr>' for a,b,c,d,e,f in rows)
    return (f'<div class="swipe">← veeg opzij voor meer →</div><div class="tw"><table class="dense" style="min-width:720px"><thead><tr><th>Code</th><th>Status</th><th>Afgerond op</th><th>Interesses</th><th>Wat je belangrijk vindt</th><th>Droombaan</th></tr></thead><tbody>{tr}</tbody></table></div>'
            '<p class="note" style="margin:8px 0 0">Geen naam-kolom. Voeg die zelf toe in Excel. De volgorde is de volgorde van de codes.</p>')

def teacher_export():
    finished = [('VB7-A1K','03-12 10:14'),('VB7-B2M','03-12 10:20'),('VB7-C3P','04-12 09:02'),('VB7-D4R','04-12 09:11'),('VB7-E5T','04-12 11:45')]
    rows = ''.join(f'<tr><td class="mono">{c}</td><td>Afgerond</td><td style="white-space:nowrap">{d}</td><td><a class="btn sm gold">{I["file"]} Paspoort (PDF)</a></td></tr>' for c, d in finished)
    main = f'''
<div class="crumbs">Mijn klas / Exporteren</div>
<h1>Exporteren {NEW}</h1>
<p class="sub">Klas 7A · Groep 7 · 2026–2027 · 8 codes, 5 klaar</p>

<div class="banner" style="margin-bottom:16px">{I['clock']}<span>Op <b>1 juli 2027</b> worden de leerlinggegevens van 2026–2027 verwijderd. Download wat je nodig hebt.</span></div>

{PRIV}

<h2 style="margin:26px 0 10px;font-size:19px">Hele klas</h2>
<div class="grid g3">
 {dl_card('Codelijst','Om uit te printen. Elk kind krijgt een code.','PDF','Codelijst printen')}
 {dl_card('Codelijst','Voor je eigen Excel-lijst met namen erbij.','CSV','Download CSV')}
 {dl_card('Klasoverzicht','Per code: status, interesses, wat belangrijk is en de droombaan.','CSV','Download klasoverzicht',new=True)}
 {dl_card('Alle paspoorten','Eén bestand met een paspoort per leerling die klaar is (nu 5). Handig voor oudergesprekken.','PDF','Download 5 paspoorten',new=True)}
 {dl_card('Groepsbeeld','Anoniem overzicht van de klas. Alleen als 5 of meer leerlingen klaar zijn. Nu: 5.','PDF','Download groepsbeeld',new=True)}
 <div class="card cream is-new" style="display:flex;flex-direction:column;gap:6px;justify-content:center"><b style="color:var(--brand)">Wat zit er niet in?</b><span class="note" style="font-size:13.5px">Namen, losse antwoorden, scores of percentages. Alleen de uitkomst die de leerling zelf zag.</span></div>
</div>

<h2 style="margin:26px 0 4px;font-size:19px">Eén leerling</h2>
<p class="sub" style="margin-top:0">Alleen leerlingen die klaar zijn hebben een paspoort. Je ziet een code, geen naam.</p>
<div class="swipe">← veeg opzij voor meer →</div>
<div class="tw"><table class="dense" style="min-width:520px"><thead><tr><th>Code</th><th>Status</th><th>Afgerond op</th><th>Paspoort</th></tr></thead><tbody>{rows}</tbody></table></div>

<h2 style="margin:26px 0 10px;font-size:19px">Zo ziet het klasoverzicht eruit {NEW}</h2>
<div>{preview_table()}</div>
<h2 style="margin:22px 0 10px;font-size:19px">Zo ziet een paspoort-PDF eruit {NEW}</h2>
<div style="max-width:460px">
 <div class="mini-pdf is-new" aria-label="Voorbeeld van een PDF"><div class="h"><span>Lobsy · Klas 7A</span><span>Paspoort VB7-A1K</span></div>
  <div style="color:#555">Dit ben jij · Wat ik leuk vind · Wat ik belangrijk vind · Mijn droombanen</div>
  <div class="wm">Vertrouwelijk · alleen voor school · gedownload op 09-12-2026</div></div>
</div>

<section class="card cream is-new mt2" aria-labelledby="ok">
 <h2 id="ok">Voor je downloadt {NEW}</h2>
 <div class="cb on" style="margin-top:6px">Ik bewaar dit bestand veilig en verwijder het als ik klaar ben.</div>
 <div style="display:flex;gap:8px;flex-wrap:wrap;align-items:center;margin-top:4px"><a class="btn pri">{I['dl']} Download klasoverzicht (CSV)</a><span class="note">Bestandsnaam: Lobsy_klas-7A_2026-12-09.csv</span></div>
</section>
'''
    return doc('teacher', 'export', main, 'Tip: download alleen wat je nodig hebt. Hoe minder bestanden, hoe veiliger voor de kinderen.', 'Export: leraar')

def school_results():
    def classrow(c, n, state):
        return ''
    rows = [('VB7-A1K','Afgerond','AIR','Praktisch · Onderzoekend · Creatief','Iets goed afmaken','Dierenverzorger'),
            ('VB7-B2M','Afgerond','SAC','Helpend · Creatief · Ordenend','Samenwerken','Bakker'),
            ('VB7-F6W','Bezig','—','—','—','—'),
            ('VB7-G7X','Nog niet gestart','—','—','—','—')]
    tr = ''
    for c, st, ic, words, d, j in rows:
        chip = f'<span class="chip {"ok" if st=="Afgerond" else ("busy" if st=="Bezig" else "")}">{st}</span>'
        icell = (f'<b class="mono">{ic}</b><br><span class="note" style="font-size:12px">{words}</span>' if ic != '—' else '—')
        tr += f'<tr><td class="mono">{c}</td><td>{chip}</td><td>{icell}</td><td>{d}</td><td>{j}</td></tr>'
    main = f'''
<div class="crumbs">Leerlingen / Resultaten</div>
<h1>Resultaten</h1>
<p class="sub">Per klas en per code. Namen zie je hier nooit. Die staan alleen op de eigen lijst van de leraar.</p>
<div style="display:flex;gap:8px;flex-wrap:wrap;margin-bottom:10px"><span class="chip gold" style="padding:7px 14px;font-size:13px">Vragenlijst groep 7/8 (60 vragen)</span><span class="chip" style="padding:7px 14px;font-size:13px;background:#fff;border:1px solid var(--border)">Vragenlijst VO (100 vragen)</span></div>
<div style="display:flex;gap:8px;flex-wrap:wrap;align-items:center;margin-bottom:16px"><span class="chip gold" style="padding:5px 14px;font-size:13px">7A</span><span class="chip" style="padding:5px 14px;font-size:13px;background:#fff;border:1px solid var(--border)">7B</span><span class="chip" style="padding:5px 14px;font-size:13px;background:#fff;border:1px solid var(--border)">8A</span>
 <span style="flex:1"></span>
 <a class="btn gold is-new">{I['dl']} Exporteren ⌄ {NEW}</a></div>

<div class="grid g21c" style="align-items:start">
 <div style="display:grid;gap:16px;grid-template-columns:minmax(0,1fr)">
  <section class="card">
   <p class="note" style="margin:0 0 6px">Vragenlijst groep 7/8 (60 vragen)</p>
   <h2>Totalen per klas</h2>
   <p class="hint">5 afgeronde tests in klas 7A. Alle getallen zijn aantallen kinderen.</p>
   <div class="grid g2" style="gap:6px 28px">
    <div><b style="font-size:13.5px;color:var(--brand)">Interesses</b><div class="note" style="margin-bottom:4px">Hoeveel kinderen dit noemen</div>
     <div class="hb"><span>Praktisch</span><span class="dots"><i class="f"></i><i class="f"></i><i class="f"></i><i class="f"></i><i></i></span><span class="t">4 van 5</span></div>
     <div class="hb"><span>Onderzoekend</span><span class="dots"><i class="f"></i><i class="f"></i><i class="f"></i><i></i><i></i></span><span class="t">3 van 5</span></div>
     <div class="hb"><span>Creatief</span><span class="dots"><i class="f"></i><i class="f"></i><i class="f"></i><i></i><i></i></span><span class="t">3 van 5</span></div></div>
    <div><b style="font-size:13.5px;color:var(--brand)">Klas 7B</b><div class="note" style="margin:4px 0 8px">Zichtbaar vanaf 5 afgeronde tests. Nu: 2.</div><span class="lock">{I['lock']} Anoniem · vanaf 5</span></div>
   </div>
  </section>
  <section class="card">
   <h2>Per code</h2>
   <div class="swipe">← veeg opzij voor meer →</div>
   <div class="tw"><table class="dense" style="min-width:560px"><thead><tr><th>Code</th><th>Status</th><th>Interessecode {CHG}</th><th>Top-drijfveer</th><th>Droombaan</th></tr></thead><tbody>{tr}</tbody></table></div>
   <p class="note" style="margin:8px 0 0">De letters (zoals AIR) staan nu zonder uitleg. In het voorstel staat er een woord bij.</p>
  </section>
 </div>
 <div style="display:grid;gap:16px;grid-template-columns:minmax(0,1fr)">
  <section class="card"><h2>Wat de school ziet</h2><span class="chip ok" style="margin-bottom:6px">Per code: aan</span>
   <p class="hint" style="margin:6px 0">Lobsy-beheer kan 'resultaten per code' uitzetten. Dan zie je alleen totalen per klas (vanaf 5 leerlingen).</p>
   <p class="hint" style="margin:0">Verhaal, likes en PDF per code ziet alleen de leraar van de klas.</p></section>
  <section class="card cream is-new" style="padding:0;overflow:hidden">
   <div style="padding:14px 18px 6px"><h2 style="margin:0">Exporteren {NEW}</h2><p class="hint" style="margin:4px 0 0">Kies wat je nodig hebt. Je downloadt alleen klas 7A.</p></div>
   <ul style="list-style:none;margin:0;padding:6px 8px 8px">
    <li style="padding:9px 10px;border-top:1px solid var(--gold-line);display:flex;justify-content:space-between;gap:8px"><span><b>Totalen per klas</b><br><span class="note">Alleen klassen met 5 of meer afgeronde tests</span></span><span class="chip">CSV</span></li>
    <li style="padding:9px 10px;border-top:1px solid var(--gold-line);display:flex;justify-content:space-between;gap:8px"><span><b>Per code (klas 7A)</b><br><span class="note">Status, interesses, drijfveer, droombaan</span></span><span class="chip">CSV</span></li>
    <li style="padding:9px 10px;border-top:1px solid var(--gold-line);display:flex;justify-content:space-between;gap:8px"><span><b>Schoolrapport</b><br><span class="note">Anonieme totalen van de hele school</span></span><span class="chip">PDF</span></li>
   </ul>
   <div style="padding:10px 18px 14px;border-top:1px solid var(--gold-line);font-size:13px;color:#5b4310;display:flex;gap:8px">{I['shield']}<span>Gegevens van kinderen. Geen namen en geen scores. Bewaar het bestand veilig. Lobsy schrijft op wie wat downloadt.</span></div>
  </section>
 </div>
</div>
'''
    return doc('school', 'res', main, 'Tip: totalen per klas zijn anoniem. Voor één kind open je het paspoort bij de leraar.', 'Export: schoolbeheerder')
