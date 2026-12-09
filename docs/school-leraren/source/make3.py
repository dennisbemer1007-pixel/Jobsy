import os
from part3 import teacher_export, school_results
from shoot import run
D = os.path.dirname(os.path.abspath(__file__))
jobs = []
for fn, name in ((teacher_export,'leraar'),(school_results,'schoolbeheerder')):
    h = f'{D}/export-{name}.html'
    open(h,'w').write(fn())
    jobs.append((h, f'{D}/3-export-{name}-desktop.png', 1280, 1))
    jobs.append((h, f'{D}/3-export-{name}-mobiel.png', 390, 2))
run(jobs)
