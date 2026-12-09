# Gedeelde stijl + schil voor de school-mockups (voorbeeldgegevens!)
CSS = r"""
*{box-sizing:border-box}
:root{--bg:#f6f2ea;--surface:#fffdf8;--border:#e4dccb;--text:#1b2640;--muted:#69738a;--brand:#0a2044;
--gold:#c19a3b;--gold-soft:#f8efd4;--gold-line:#e3cf94;--ok:#2c6b4c;--ok-bg:#e7f3ea;--warn:#8f5410;--warn-bg:#fbecd2;
--bad:#a3322c;--teal:#33505f;--busy:#c4552a;--idle:#ddd8cf;--r:12px}
html,body{margin:0;background:var(--bg);color:var(--text);font-family:Nunito,Inter,system-ui,sans-serif;font-size:15px;line-height:1.45}
h1,h2,h3{color:var(--brand);margin:0;font-weight:800}
a{color:inherit}
.legend{background:var(--gold-soft);border-bottom:1px solid var(--gold-line);padding:6px 16px;font-size:12px;color:#6b5420;display:flex;gap:14px;flex-wrap:wrap;align-items:center}
.legend b{font-weight:800}
.nw{display:inline-block;font-size:10.5px;font-weight:800;letter-spacing:.03em;text-transform:uppercase;color:#7a5a12;background:var(--gold-soft);border:1px solid var(--gold-line);border-radius:999px;padding:1px 8px;vertical-align:middle;margin-left:8px;white-space:nowrap}
.nw.chg{background:#eef2f8;border-color:#cdd7e8;color:#3d567f}
.is-new{outline:1.5px dashed var(--gold-line);outline-offset:3px;border-radius:var(--r)}
.shell{flex:1;display:flex;flex-direction:column}
.top{display:flex;align-items:center;gap:20px;min-height:56px;padding:0 20px;background:linear-gradient(180deg,#fffcfa 0%,#f7f4f0 55%,#faf6e8 100%);border-bottom:1px solid var(--border);color:var(--brand)}
.top .brand{font-weight:800;white-space:nowrap}
.top .scope{flex:1;display:flex;flex-direction:column;line-height:1.2;min-width:0}
.top .scope b{font-size:13.5px;font-weight:700;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.top .scope small{font-size:11.5px;color:var(--muted)}
.top .acc{display:flex;gap:14px;font-size:13px}
.body{display:flex;flex:1}
.side{width:248px;flex-shrink:0;background:var(--surface);border-right:1px solid var(--border);padding:16px;display:flex;flex-direction:column}
.side .grp{margin:14px 0 4px;font-size:11.5px;font-weight:700;letter-spacing:.05em;text-transform:uppercase;color:var(--muted)}
.side a{display:flex;align-items:center;justify-content:space-between;padding:8px 12px;border-radius:9px;text-decoration:none;font-size:14px;min-height:40px;color:var(--text)}
.side a.on{background:var(--gold-soft);color:var(--brand);font-weight:700;box-shadow:inset 3px 0 0 var(--gold)}
.side .foot{margin-top:auto;border-top:1px solid var(--border);padding-top:14px;font-size:12px;color:var(--muted)}
.side .foot b{display:block;color:var(--text);font-size:13.5px;margin-bottom:4px}
.main{flex:1;min-width:0;padding:26px 32px 170px}
.crumbs{font-size:12.5px;color:var(--muted);margin-bottom:6px}
h1{font-size:30px;line-height:1.15}
.sub{color:var(--muted);font-size:14px;margin:6px 0 14px}
.btns{display:flex;flex-wrap:wrap;gap:8px;margin:12px 0 20px}
.btn{display:inline-flex;align-items:center;gap:7px;padding:8px 14px;border:1px solid var(--border);background:var(--surface);border-radius:10px;font:600 13.5px Nunito,sans-serif;color:var(--text);text-decoration:none;min-height:38px}
.btn.pri{background:var(--brand);border-color:var(--brand);color:#fff}
.btn.sm{padding:5px 11px;min-height:32px;font-size:13px}
.btn.gold{background:var(--gold-soft);border-color:var(--gold-line);color:#5b4310}
.btn.dis{opacity:.5}
.btn.danger{color:var(--bad);border-color:#e6c3bf;background:#fff}
.card{background:var(--surface);border:1px solid var(--border);border-radius:var(--r);padding:18px 20px}
.card h2{font-size:17px;margin-bottom:6px}
.card .hint{color:var(--muted);font-size:13.5px;margin:2px 0 10px}
.cream{background:linear-gradient(180deg,#fffaf0,#fbf3dc);border:1px solid var(--gold-line)}
.grid{display:grid;gap:16px}
.g4{grid-template-columns:repeat(4,1fr)}
.g2{grid-template-columns:1fr 1fr}
.g21{grid-template-columns:1.1fr 1fr}
.g3{grid-template-columns:repeat(3,1fr)}
.grid>*,.rowflex>*{min-width:0}
.g21b{grid-template-columns:1fr 290px}
.g21c{grid-template-columns:1.7fr 1fr}
.chip{align-self:flex-start}
.mt{margin-top:16px}.mt2{margin-top:24px}
.kpi small{display:block;color:var(--muted);font-size:12.5px}
.kpi b{display:block;font-size:30px;color:var(--brand);line-height:1.15;margin:4px 0 2px}
.kpi span{font-size:12.5px;color:var(--muted)}
.chip{display:inline-flex;align-items:center;gap:5px;font-size:12px;font-weight:700;padding:2px 10px;border-radius:999px;background:#ecebe6;color:#4a4f5c;white-space:nowrap}
.chip.ok{background:var(--ok-bg);color:var(--ok)}.chip.busy{background:#fbe6dc;color:#9b3d18}.chip.warn{background:var(--warn-bg);color:var(--warn)}
.chip.gold{background:var(--gold-soft);color:#6b5420;border:1px solid var(--gold-line)}
.chip.cls{background:#efeee9;color:#2d3548;font-weight:600;font-size:12.5px}
.tw{overflow-x:auto;border:1px solid var(--border);border-radius:10px;background:var(--surface);position:relative}
table{border-collapse:collapse;width:100%;font-size:14px}
th{background:#faf6ea;text-align:left;font-weight:700;color:#4b5671;font-size:12.5px;padding:10px 12px;white-space:nowrap;border-bottom:1px solid var(--border)}
td{padding:11px 12px;border-bottom:1px solid #eee7d8;vertical-align:middle}
tr:last-child td{border-bottom:0}
table.dense th,table.dense td{padding:10px 8px}
table.dense .btn.sm{padding:4px 9px;font-size:12.5px;min-height:30px}
.mono{font-family:"JetBrains Mono",ui-monospace,monospace;font-size:13px;letter-spacing:.02em}
.bar{display:inline-block;width:86px;height:6px;border-radius:4px;background:var(--idle);vertical-align:middle;overflow:hidden;margin-right:8px}
.bar i{display:block;height:100%;background:var(--teal)}
.bar.b i{background:var(--busy)}
.dots{display:inline-flex;gap:4px}
.dots i{width:11px;height:11px;border-radius:50%;border:1.5px solid var(--gold);background:#fff}
.dots i.f{background:var(--gold)}
.tiles{display:grid;grid-template-columns:repeat(auto-fill,minmax(112px,1fr));gap:10px}
.tiles.t8{grid-template-columns:repeat(8,1fr)}
.tile{border:1px solid var(--border);border-radius:12px;padding:10px 10px 9px;background:#fff;font-size:12.5px;text-decoration:none;display:block;color:var(--text)}
.tile .c{font-family:"JetBrains Mono",monospace;font-weight:700;font-size:13px;display:block;margin-bottom:5px}
.tile.d{background:#f0f7f2;border-color:#bcd9c6}.tile.b{background:#fdf1ea;border-color:#efc9b4}.tile.n{background:#f7f5f0}
.tile .s{display:flex;align-items:center;gap:5px;color:var(--muted);font-size:12px}
.tile.d .s{color:var(--ok);font-weight:700}
.tile.b .s{color:#9b3d18;font-weight:700}
.ico{width:16px;height:16px;flex:none}
.lock{display:inline-flex;align-items:center;gap:5px;font-size:12px;font-weight:700;color:#6b5420;background:var(--gold-soft);border:1px solid var(--gold-line);border-radius:999px;padding:2px 10px}
.legend-row{display:flex;gap:14px;flex-wrap:wrap;font-size:12.5px;color:var(--muted);margin-top:10px}
.legend-row i{display:inline-block;width:10px;height:10px;border-radius:50%;margin-right:5px;vertical-align:middle}
.hb{display:grid;grid-template-columns:130px 1fr auto;gap:10px;align-items:center;margin:7px 0;font-size:13.5px}
.hb .t{color:var(--muted);font-size:12.5px;white-space:nowrap}
.pill{display:inline-block;background:#f1eee6;border-radius:999px;padding:3px 11px;font-size:13px;margin:3px 4px 3px 0}
.pill b{color:var(--brand)}
.note{font-size:12.5px;color:var(--muted)}
.steps{display:flex;gap:10px;align-items:stretch;margin:10px 0}
.step{flex:1;background:#fff;border:1px solid var(--gold-line);border-radius:12px;padding:10px 12px;font-size:13px}
.step b{display:block;color:var(--brand);margin-bottom:2px}
.step .n{display:inline-grid;place-items:center;width:22px;height:22px;border-radius:50%;background:var(--gold-soft);border:1px solid var(--gold-line);font-weight:800;font-size:12px;margin-bottom:6px;color:#6b5420}
.arrow{align-self:center;color:var(--gold)}
.field{display:block;margin:12px 0}
.field label{display:block;font-weight:700;font-size:13.5px;margin-bottom:4px}
.input{border:1px solid var(--border);background:#fff;border-radius:10px;padding:9px 12px;font:14px Nunito,sans-serif;color:var(--text);width:100%;min-height:42px;display:flex;align-items:center;justify-content:space-between}
.input.ph{color:#98a0b2}
.sel{max-width:260px}
.radio{display:flex;gap:12px;border:1.5px solid var(--border);border-radius:12px;padding:12px 14px;background:#fff;flex:1;min-width:0}
.radio.on{border-color:var(--gold);background:#fffaee}
.radio .dot{width:18px;height:18px;border-radius:50%;border:2px solid #b9b3a4;flex:none;margin-top:2px;display:grid;place-items:center}
.radio.on .dot{border-color:var(--gold)}
.radio.on .dot::after{content:"";width:8px;height:8px;border-radius:50%;background:var(--gold)}
.radio b{display:block;color:var(--brand)}
.radio span{font-size:13px;color:var(--muted)}
.cb{display:inline-flex;align-items:center;gap:8px;border:1px solid var(--border);border-radius:10px;padding:7px 12px;background:#fff;font-size:13.5px;margin:0 8px 8px 0}
.cb::before{content:"";width:16px;height:16px;border-radius:4px;border:1.5px solid #b9b3a4;flex:none}
.cb.on{background:#fffaee;border-color:var(--gold)}
.cb.on::before{background:var(--gold) url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'%3E%3Cpath d='M3.5 8.5l3 3 6-7' fill='none' stroke='white' stroke-width='2.2' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E");border-color:var(--gold)}
.cb small{color:var(--muted);font-size:12px}
.cb.warn{border-color:#e9c98f;background:#fff8ea}
.list{margin:6px 0 0;padding:0;list-style:none}
.list li{display:flex;gap:9px;margin:7px 0;font-size:14px}
.list .y{color:var(--ok)}.list .x{color:var(--bad)}
.list svg{flex:none;margin-top:3px}
.tog{display:flex;align-items:center;gap:12px;border:1px solid var(--gold-line);background:#fffaee;border-radius:12px;padding:12px 14px}
.tog .sw{width:42px;height:24px;border-radius:99px;background:var(--gold);position:relative;flex:none}
.tog .sw::after{content:"";position:absolute;right:3px;top:3px;width:18px;height:18px;border-radius:50%;background:#fff}
.tog b{display:block;color:var(--brand)}
.tog span{font-size:13px;color:var(--muted)}
.banner{display:flex;gap:10px;align-items:center;background:#fff8ea;border:1px solid #ecd49a;border-radius:12px;padding:10px 14px;font-size:13.5px;color:#6b4d0f}
.page{position:relative;min-height:100vh;display:flex;flex-direction:column}
.coach{position:absolute;right:22px;bottom:16px;display:flex;align-items:flex-end;gap:8px;z-index:8;pointer-events:none}
.coach img{width:104px;height:104px;object-fit:contain;filter:drop-shadow(0 4px 8px rgba(60,40,10,.18))}
.coach .bub{background:#fff;border:1px solid var(--gold-line);border-radius:14px 14px 4px 14px;padding:9px 12px;max-width:230px;font-size:12.5px;color:#3b3624;margin-bottom:34px;box-shadow:0 2px 6px rgba(80,60,10,.08)}
.coach .bub b{display:block;color:var(--brand);font-size:11.5px;margin-bottom:2px}
.bnav{display:none}
.mob{display:none}
.swipe{display:none;font-size:11.5px;color:var(--muted);margin:0 0 4px;text-align:right}
.searchrow{display:grid;grid-template-columns:1fr auto;align-items:center;margin-bottom:10px;gap:10px}
.mini-pdf{background:#fff;border:1px solid var(--border);border-radius:6px;padding:10px 12px;font-size:11px;box-shadow:0 2px 6px rgba(0,0,0,.06)}
.mini-pdf .h{display:flex;justify-content:space-between;color:var(--brand);font-weight:800;border-bottom:1px solid var(--gold-line);padding-bottom:5px;margin-bottom:6px}
.mini-pdf .wm{color:#a0824a;font-size:10px;margin-top:6px}
@media (max-width:760px){
 body{font-size:14.5px}
 .side{display:none}
 .legend{font-size:11px;gap:8px;padding:5px 12px}
 .legend .lg-x{display:none}
 .top{padding:0 14px;gap:10px;min-height:52px;flex-wrap:wrap;padding-top:6px;padding-bottom:6px}
 .top .scope{flex-basis:100%;order:3}
 .top .acc{margin-left:auto}
 .main{padding:18px 14px 150px}
 h1{font-size:26px}
 .g4{grid-template-columns:1fr 1fr}.g2,.g21,.g3,.g21b,.g21c{grid-template-columns:1fr}
 .grid{gap:12px}
 .btns .btn{flex:1 1 auto;justify-content:center}
 .kpi b{font-size:26px}
 .hb{grid-template-columns:100px 1fr auto}
 .steps{gap:4px}.step{padding:8px;font-size:12px}.arrow{display:none}
 .tiles,.tiles.t8{grid-template-columns:repeat(2,1fr)}
 .bnav{display:flex;position:absolute;left:0;right:0;bottom:0;height:62px;background:var(--surface);border-top:1px solid var(--border);z-index:6;padding-right:84px}
 .bnav a{flex:1;display:grid;place-items:center;font-size:12.5px;color:var(--muted);text-decoration:none;font-weight:600}
 .bnav a.on{color:var(--brand);font-weight:800;box-shadow:inset 0 3px 0 var(--gold)}
 .coach{right:6px;bottom:4px}
 .coach img{width:76px;height:76px}
 .coach .bub{display:none}
 .desk-only{display:none!important}
 .swipe{display:block}
 .searchrow{grid-template-columns:1fr}
 .mob{display:block}
 .radio{flex-basis:100%}
 .rowflex{flex-direction:column}
}
.rowflex{display:flex;gap:12px}
"""

ICON = {
 'lock':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="5" y="11" width="14" height="9" rx="2"/><path d="M8 11V8a4 4 0 018 0v3"/></svg>',
 'check':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12.5l4.5 4.5L19 7.5"/></svg>',
 'x':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round"><path d="M6 6l12 12M18 6L6 18"/></svg>',
 'dl':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 4v11M7 11l5 5 5-5M5 20h14"/></svg>',
 'file':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 3H7a2 2 0 00-2 2v14a2 2 0 002 2h10a2 2 0 002-2V8z"/><path d="M14 3v5h5"/></svg>',
 'user':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="8" r="4"/><path d="M4 21c0-4 4-6 8-6s8 2 8 6"/></svg>',
 'dot':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4"><circle cx="12" cy="12" r="3"/></svg>',
 'clock':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><circle cx="12" cy="12" r="8"/><path d="M12 8v4l3 2"/></svg>',
 'info':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><circle cx="12" cy="12" r="9"/><path d="M12 11v5M12 8h.01"/></svg>',
 'shield':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3l7 3v6c0 4.5-3 7.5-7 9-4-1.5-7-4.5-7-9V6z"/><path d="M9 12l2.2 2.2L15.5 10"/></svg>',
 'phone':'<svg class="ico" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="7" y="3" width="10" height="18" rx="2"/><path d="M11 18h2"/></svg>',
}
I = ICON

NEW = '<span class="nw">Nieuw</span>'
CHG = '<span class="nw chg">Aangepast</span>'

LEGEND = ('<div class="legend"><b>MOCKUP · voorbeeldgegevens</b> (alle namen, codes en getallen zijn verzonnen)'
          '<span><span class="nw" style="margin:0">Nieuw</span> = voorstel</span>'
          '<span><span class="nw chg" style="margin:0">Aangepast</span> = bestaand onderdeel dat verandert</span>'
          '<span class="lg-x">Zonder label = staat nu al zo op acceptatie</span></div>')

def top(kind):
    if kind == 'teacher':
        scope, role = ('Klas 7A', 'Leraar')
        acc = '<span>Leraar</span><span>Uitloggen</span>'
        return f'<header class="top"><span class="brand">Lobsy voor scholen</span><div class="scope"><b>{scope}</b><small>{role}</small></div><div class="acc">{acc}</div></header>'
    return ('<header class="top"><span class="brand">Lobsy voor scholen</span><div class="scope"><b>Anja Jansen (voorbeeld)</b>'
            '<small>Schoolbeheerder · Voorbeeldschool</small></div><div class="acc"><span>Schoolbeheerder</span><span>Uitloggen</span></div></header>')

def side(kind, active):
    def a(label, key, extra=''):
        return f'<a class="{"on" if key==active else ""}">{label}{extra}</a>'
    if kind == 'teacher':
        s = ('<div class="grp">Mijn klas</div>' + a('Klasoverzicht','overzicht') + a('Leerlingcodes','codes') + a('Groepsresultaten','groep') + a('Droombanen','droom')
             + '<div class="grp">In de les</div>' + a('Testvenster','tv') + a('Codelijst &amp; lesbrief','cl')
             + '<div class="grp">Downloaden</div>' + a('Exporteren','export', NEW)
             + '<div class="grp">Mijn klassen</div>' + a('Klas 7A','k7a') + a('Klas 7B','k7b'))
    else:
        s = ('<div class="grp">Overzicht</div>' + a('Dashboard','dash') + a('Te doen','todo')
             + '<div class="grp">Leerlingen</div>' + a('Klassen &amp; codes','klassen') + a('Resultaten','res')
             + '<div class="grp">Team</div>' + a('Leraren','leraren')
             + '<div class="grp">School</div>' + a('Schoolgegevens','sg') + a('Privacy &amp; ouders','priv') + a('Lesbrief &amp; materiaal','lb'))
    return f'<aside class="side">{s}<div class="foot"><b>Hulp voor scholen</b>Lobsy kent geen leerlingnamen. Alleen codes. De namenlijst houdt de school zelf.</div></aside>'

def bnav(kind, active):
    items = {'teacher': [('Overzicht','overzicht'),('Codes','codes'),('Groep','groep'),('Meer','meer')],
             'school': [('Dashboard','dash'),('Klassen','klassen'),('Resultaten','res'),('Meer','meer')]}[kind]
    return '<nav class="bnav">' + ''.join(f'<a class="{"on" if k==active else ""}">{l}</a>' for l,k in items) + '</nav>'

def coach(tip):
    return ('<div class="coach"><div class="bub"><b>Lobsy</b>'+tip+'</div><img src="img/kreeft-portret.png" alt=""></div>')

def doc(kind, active, main, tip, title='Mockup'):
    return (f'<!doctype html><html lang="nl"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">'
            f'<title>{title}</title><style>{CSS}</style></head><body>{LEGEND}<div class="page"><div class="shell">{top(kind)}<div class="body">{side(kind,active)}'
            f'<main class="main">{main}</main></div></div>{bnav(kind,active)}{coach(tip)}</div></body></html>')
