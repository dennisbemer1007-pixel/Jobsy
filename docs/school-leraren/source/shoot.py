import sys, asyncio
from playwright.async_api import async_playwright
async def shoot(jobs):
    async with async_playwright() as p:
        b = await p.chromium.launch(headless=True, executable_path="/usr/bin/google-chrome")
        for html, out, w, scale in jobs:
            pg = await b.new_page(viewport={'width': w, 'height': 900}, device_scale_factor=scale)
            await pg.goto('file://' + html)
            await pg.wait_for_timeout(300)
            h = await pg.evaluate('document.documentElement.scrollHeight')
            await pg.set_viewport_size({'width': w, 'height': h})
            await pg.wait_for_timeout(200)
            h2 = await pg.evaluate('document.documentElement.scrollHeight')
            if h2 != h: await pg.set_viewport_size({'width': w, 'height': h2})
            await pg.screenshot(path=out, full_page=True)
            dims = await pg.evaluate('[document.documentElement.scrollWidth, document.documentElement.scrollHeight, innerWidth]')
            print(out, dims)
            await pg.close()
        await b.close()
def run(jobs): asyncio.run(shoot(jobs))
