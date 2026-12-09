import os
from part2 import overview, invite
from shoot import run
D = os.path.dirname(os.path.abspath(__file__))
jobs = []
for fn, name in ((overview,'overzicht'),(invite,'uitnodigen-klassen')):
    h = f'{D}/schoolrol-{name}.html'
    open(h,'w').write(fn())
    jobs.append((h, f'{D}/2-schoolrol-{name}-desktop.png', 1280, 1))
    jobs.append((h, f'{D}/2-schoolrol-{name}-mobiel.png', 390, 2))
run(jobs)
