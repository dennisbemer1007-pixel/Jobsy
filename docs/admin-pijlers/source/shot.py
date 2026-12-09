import sys
from playwright.sync_api import sync_playwright
def shoot(jobs):
    # jobs: list of (html_path, width, out_png, extra_js_return_zones)
    res={}
    with sync_playwright() as pw:
        br=pw.chromium.launch(headless=True, executable_path="/usr/bin/google-chrome", args=["--no-sandbox"])
        for f,w,out in jobs:
            c=br.new_context(viewport={"width":w,"height":900 if w>600 else 844}, device_scale_factor=1, is_mobile=w<600)
            p=c.new_page(); p.goto("file://"+f, wait_until="networkidle"); p.wait_for_timeout(500)
            p.screenshot(path=out, full_page=True)
            res[out]=p.evaluate(("""()=>{const o={};document.querySelectorAll('[data-zone]').forEach(e=>{const r=e.getBoundingClientRect();o[e.dataset.zone]=[r.left+scrollX,r.top+scrollY,r.width,r.height]});
              o._overflow=document.documentElement.scrollWidth>%W%; return o}""").replace('%W%',str(w)))
            c.close()
        br.close()
    return res
