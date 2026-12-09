import os
from part1 import build
from shoot import run
D = os.path.dirname(os.path.abspath(__file__))
jobs = []
for st, name in (('open','groepsbeeld'),('locked','vergrendeld')):
    h = f'{D}/lerarendashboard-{name}.html'
    open(h,'w').write(build(st))
    jobs.append((h, f'{D}/1-lerarendashboard-{name}-desktop.png', 1280, 1))
    jobs.append((h, f'{D}/1-lerarendashboard-{name}-mobiel.png', 390, 2))
run(jobs)
