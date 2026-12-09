from common import *

def mfa_chip(s):
    return {'on': f'<span class="chip ok">{I["check"]} Aan</span>',
            'off': '<span class="chip warn">Nog instellen</span>',
            'later': '<span class="chip">Na uitnodiging</span>'}[s]

def role_chip(r):
    return ('<span class="chip gold">Schoolbeheerder</span>' if r == 'admin' else '<span class="chip" style="background:#e9eef7;color:#2f4a78">Leraar</span>')

def classes_chips(cl):
    if cl == 'all': return '<span class="note">Alle klassen</span>'
    if not cl: return '<span class="chip warn">Nog geen klas</span>'
    return ''.join(f'<span class="chip cls" style="margin-right:4px">{c}</span>' for c in cl)

TEACHERS = [
 ('Anja Jansen','a.jansen@voorbeeldschool.nl','admin','all','on','Actief','09-12',['Rol wijzigen']),
 ('Bram Bakker','b.bakker@voorbeeldschool.nl','teacher',['7A','7B'],'on','Actief','08-12',['Klassen wijzigen','Rol wijzigen']),
 ('Fatma Yilmaz','f.yilmaz@voorbeeldschool.nl','teacher',['8A'],'off','Actief','08-12',['Klassen wijzigen','Herinnering 2FA']),
 ('Daan de Groot','d.degroot@voorbeeldschool.nl','teacher',[],'later','Uitgenodigd','—',['Klassen wijzigen','Opnieuw uitnodigen']),
]

def rows():
    o = ''
    for n, e, r, cl, m, st, last, acts in TEACHERS:
        btns = ''
        for a in acts:
            cls = 'btn sm gold' if a in ('Herinnering 2FA','Rol wijzigen') else 'btn sm'
            btns += f'<a class="{cls}" >{a}</a>'
        btns += '<a class="btn sm danger" >Verwijderen</a>'
        if m == 'later' or True:
            pass
        o += (f'<tr><td style="white-space:nowrap;position:sticky;left:0;background:var(--surface)"><b>{n}</b><br><span class="note">{e}</span><div class="mob" style="margin-top:5px">{mfa_chip(m)}</div></td>'
              f'<td>{role_chip(r)}</td><td>{classes_chips(cl)}</td><td>{mfa_chip(m)}</td>'
              f'<td><span class="chip {"ok" if st=="Actief" else ""}">{st}</span></td><td style="white-space:nowrap">{last}</td><td><div style="display:flex;flex-direction:column;align-items:flex-start;gap:4px;white-space:nowrap">{btns}</div></td></tr>')
    return o

def overview():
    main = f'''
<div class="crumbs">Team / Leraren</div>
<h1>Leraren {CHG}</h1>
<p class="sub">2FA is verplicht voor iedereen met toegang tot resultaten.</p>
<div class="btns"><a class="btn pri">Leraar uitnodigen</a></div>

<div class="grid g2">
 <section class="card cream is-new" aria-labelledby="rol">
  <h2 id="rol">Wie mag wat? {NEW}</h2>
  <p class="hint">Een leraar of een schoolbeheerder. Je kiest dit als je iemand uitnodigt. Je kunt het later wijzigen.</p>
  <div class="rowflex">
   <div class="radio" style="background:#fffaee"><div><b>Schoolbeheerder</b><span>Regelt klassen, codes, leraren en privacy. Ziet alle klassen en de totalen van de school.</span></div></div>
   <div class="radio" style="background:#fffaee"><div><b>Leraar</b><span>Ziet alleen de eigen klassen: codes, voortgang en paspoorten van de leerlingen.</span></div></div>
  </div>
 </section>
 <section class="card cream is-new" aria-labelledby="fa">
  <h2 id="fa">Waarom 2FA? {NEW}</h2>
  <p class="hint">Op deze pagina's staan gegevens van kinderen. Daarom log je in met twee stappen. Zo komt niemand anders binnen, ook niet met je wachtwoord.</p>
  <div class="steps">
   <div class="step"><span class="n">1</span><b>Wachtwoord</b>Zoals altijd.</div><span class="arrow">›</span>
   <div class="step"><span class="n">2</span><b>Code uit de app</b>Op je telefoon.</div><span class="arrow">›</span>
   <div class="step"><span class="n">3</span><b>Binnen</b>Klaar!</div>
  </div>
  <p class="note" style="margin:6px 0 0">Inloggen met Microsoft of Google van school telt ook.</p>
 </section>
</div>

<section class="card mt is-new" style="display:flex;gap:14px;align-items:center;flex-wrap:wrap;justify-content:space-between" aria-label="Stand van 2FA">
 <div style="display:flex;gap:12px;align-items:center"><span style="color:var(--ok)">{I['shield']}</span>
  <div><b style="color:var(--brand)">3 van 4 collega's hebben 2FA aan {NEW}</b><br><span class="note" style="font-size:13.5px">1 collega moet het nog instellen. Dat kan in 2 minuten.</span></div></div>
 <a class="btn gold">Stuur herinnering aan Fatma Yilmaz</a>
</section>

<section class="card mt is-new" style="padding:12px 16px" aria-label="Klassen zonder leraar">
 <div style="display:flex;gap:10px;align-items:center;flex-wrap:wrap;justify-content:space-between">
  <span><span class="chip warn">1 klas zonder leraar</span>&nbsp; <b>Klas 8B</b> heeft nog geen leraar. {NEW}</span>
  <a class="btn sm">Leraar kiezen</a></div>
</section>

<div style="display:flex;gap:12px;align-items:end;margin:20px 0 10px;flex-wrap:wrap">
 <div style="flex:1;min-width:200px;max-width:280px"><label style="display:block;font-weight:700;font-size:13.5px;margin-bottom:4px">Klas</label><div class="input">Alle <span>⌄</span></div></div>
</div>
<div class="swipe">← veeg opzij voor meer →</div>
<div class="tw"><table class="dense" style="min-width:860px"><thead><tr><th>Naam</th><th>Rol {NEW}</th><th>Eigen klassen</th><th>2FA</th><th>Status</th><th>Laatst ingelogd</th><th></th></tr></thead><tbody>{rows()}</tbody></table></div>
<p class="note" style="margin:10px 0 0">Een leraar ziet alleen de klassen die je aanvinkt. Een schoolbeheerder ziet alle klassen.</p>
'''
    return doc('school', 'leraren', main, 'Tip: nodig eerst de leraren uit en kies daarna hun klassen. Dan kunnen ze meteen beginnen.', 'Schoolrol: overzicht')

def invite():
    classes = [('7A',1,'ook: Bram Bakker'),('7B',1,'ook: Bram Bakker'),('8A',0,'Fatma Yilmaz'),('8B',0,'nog geen leraar')]
    cb = ''.join(f'<span class="cb {"on" if on else ""} {"warn" if "geen" in note else ""}">{c} <small>{note}</small></span>' for c, on, note in classes)
    # assign panel
    cls2 = [('7A',1,''),('7B',1,''),('8A',0,'Fatma Yilmaz'),('8B',0,'nog geen leraar')]
    cb2 = ''.join(f'<span class="cb {"on" if on else ""} {"warn" if "geen" in note else ""}">{c} <small>{note}</small></span>' for c, on, note in cls2)
    main = f'''
<div class="crumbs">Team / Leraren / Uitnodigen</div>
<h1>Leraar uitnodigen {CHG}</h1>
<p class="sub">De leraar ontvangt een e-mail en stelt eerst 2FA in.</p>

<div class="grid g21" style="align-items:start">
<section class="card" aria-labelledby="inv">
 <h2 id="inv">Nieuwe collega</h2>
 <div class="field is-new"><label>Rol {NEW}</label>
  <div class="rowflex">
   <div class="radio on"><span class="dot"></span><div><b>Leraar</b><span>Ziet alleen de eigen klassen.</span></div></div>
   <div class="radio"><span class="dot"></span><div><b>Schoolbeheerder</b><span>Ziet alle klassen en regelt het team.</span></div></div>
  </div></div>
 <div class="field"><label>Naam</label><div class="input">Daan de Groot</div></div>
 <div class="field"><label>School-e-mail</label><div class="input">d.degroot@voorbeeldschool.nl</div><span class="note">moet eindigen op @voorbeeldschool.nl</span></div>
 <div class="field"><label>Klassen</label>{cb}
  <p class="note" style="margin:0">Een leraar ziet alleen de klassen die je hier aanvinkt. Uitslagen per code, verhaal en PDF: alleen van die klassen.</p></div>
 <div class="field is-new"><label>Tweestapsverificatie {NEW}</label>
  <div class="tog"><span class="sw" aria-hidden="true"></span><div><b>Tweestapsverificatie · Verplicht</b><span>Na de eerste keer inloggen stelt de leraar een authenticator-app in. Inloggen met Microsoft of Google van school telt ook.</span></div></div></div>
 <div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:18px"><a class="btn pri">Uitnodiging versturen</a><a class="btn">Annuleren</a></div>
</section>

<div style="display:grid;gap:16px;grid-template-columns:minmax(0,1fr)">
 <section class="card cream is-new" aria-labelledby="zie">
  <h2 id="zie">Dit ziet Daan {NEW}</h2>
  <p class="hint" style="margin-bottom:2px">Met de rol <b>Leraar</b> en de klassen 7A en 7B:</p>
  <ul class="list">
   <li><span class="y">{I['check']}</span>Codes en voortgang van 7A en 7B</li>
   <li><span class="y">{I['check']}</span>Paspoort van elke leerling die klaar is</li>
   <li><span class="y">{I['check']}</span>Groepsbeeld (vanaf 5 afgeronde tests)</li>
   <li><span class="x">{I['x']}</span>Geen andere klassen</li>
   <li><span class="x">{I['x']}</span>Geen schoolgegevens of andere leraren</li>
   <li><span class="x">{I['x']}</span>Geen namen. Die houdt de school zelf bij</li>
  </ul>
 </section>
 <section class="card is-new" aria-labelledby="mail">
  <h2 id="mail">Wat gebeurt er daarna? {NEW}</h2>
  <ol style="margin:4px 0 0;padding-left:20px;font-size:14px"><li>Daan krijgt een e-mail met een knop.</li><li>Daan kiest een wachtwoord.</li><li>Daan zet 2FA aan met een app op de telefoon.</li><li>Daan ziet zijn klassen.</li></ol>
 </section>
</div>
</div>

<section class="card mt2 is-new" aria-labelledby="ass">
 <h2 id="ass">Klassen wijzigen voor Bram Bakker {NEW}</h2>
 <p class="hint">Vink de klassen aan die Bram mag zien. Je kunt dit altijd weer aanpassen.</p>
 <div>{cb2}</div>
 <div class="banner" style="margin-top:8px">{I['info']} <span><b>Klas 8B</b> heeft nog geen leraar. Kies een leraar, zodat de ouders en kinderen iemand hebben om te vragen.</span></div>
 <div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:14px"><a class="btn pri">Opslaan</a><a class="btn">Annuleren</a></div>
</section>
'''
    return doc('school', 'leraren', main, 'Tip: een schoolbeheerder hoeft geen klassen te kiezen. Die ziet alles.', 'Schoolrol: uitnodigen en klassen')
