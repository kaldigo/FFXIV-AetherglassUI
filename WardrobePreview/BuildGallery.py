"""Build a local before/after review index from CaptureGallery.ps1 output."""
import argparse, html, json
from pathlib import Path
parser=argparse.ArgumentParser()
parser.add_argument("output",type=Path)
args=parser.parse_args()
scenes=json.loads(Path(__file__).with_name("gallery-scenes.json").read_text(encoding="utf8"))
categories=list(dict.fromkeys(s["category"] for s in scenes))
root=args.output
for item in scenes:
    for phase in ("before","after"):
        if not (root/phase/(item["scene"]+".png")).is_file():raise SystemExit("Missing "+phase+" "+item["scene"])
rows=[]
for item in scenes:
    name=html.escape(item["title"]);category=html.escape(item["category"]);scene=item["scene"]
    figures="".join(f'<figure class="{phase}"><figcaption>{phase.title()}</figcaption><a href="{phase}/{scene}.png" target="_blank"><img loading="lazy" src="{phase}/{scene}.png" alt="{phase.title()}: {name}"></a></figure>' for phase in ("before","after"))
    rows.append(f'<article id="{scene}" data-category="{category}" data-search="{(category+" "+name).lower()}"><h2>{category} · {name} <a href="#{scene}">#</a></h2><div class="pair">{figures}</div></article>')
options="".join(f'<option>{html.escape(c)}</option>' for c in categories)
page="""<!doctype html><html lang="en"><meta charset="utf-8"><title>Aetherloom — UI polish review</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#171e2b;color:#e7ebee;font:15px system-ui,sans-serif}header{position:sticky;top:0;z-index:2;background:#111823f5;padding:16px 24px;border-bottom:1px solid #44535f}h1{font-size:23px;margin:0 0 8px}p{color:#b7c1cb;line-height:1.5;margin:8px 0}a{color:#84dece}nav{display:flex;gap:10px;flex-wrap:wrap;margin-top:12px}input,select{font:inherit;color:inherit;background:#1d2835;border:1px solid #566877;border-radius:7px;padding:8px 12px}input{min-width:250px}main{padding:0 24px 32px}article{scroll-margin-top:190px;margin:24px 0;border:1px solid #3e4b5b;border-radius:9px;overflow:hidden;background:#1c2533}h2{font-size:17px;margin:0;padding:13px 16px;border-bottom:1px solid #3e4b5b}.pair{display:flex;gap:1px;background:#3e4b5b}figure{flex:1;min-width:0;margin:0;background:#171e2b}figcaption{padding:8px 16px;font-weight:600;color:#b5c6d0}figure.after figcaption{color:#8ae0cc}img{display:block;width:100%;height:auto}body[data-view="after"] .before,body[data-view="before"] .after{display:none}[hidden]{display:none!important}@media(max-width:850px){.pair{display:block}header{position:relative}main{padding:0 10px}nav>*{width:100%}}
</style>
<header><h1>Aetherloom — UI polish review</h1><p>38 views, with the previous implementation and this polish pass at the same 1568 × 1000 canvas. Click any image for full resolution.</p><p>Real ImGui controls; static illustrative character/item artwork and sample data. These captures do not establish native Aetherform rendering or in-game acceptance. The before UI is from Aetherloom e569fdc / Aetherglass d444043; both use the same gallery stimulus/data additions.</p><nav><input id="search" placeholder="Find a page, picker or menu"><select id="category"><option>All views</option>OPTIONS</select><select id="view"><option value="both">Before and after</option><option value="after">After only</option><option value="before">Before only</option></select><span id="count"></span></nav></header><main>ROWS</main>
<script>const search=document.querySelector('#search'),category=document.querySelector('#category'),view=document.querySelector('#view');function update(){let n=0;document.querySelectorAll('article').forEach(el=>{el.hidden=!(el.dataset.search.includes(search.value.toLowerCase())&&(category.value==='All views'||category.value===el.dataset.category));if(!el.hidden)n++});document.body.dataset.view=view.value;document.querySelector('#count').textContent=n+' views'}[search,category,view].forEach(el=>el.addEventListener('input',update));update();</script></html>"""
(root/"index.html").write_text(page.replace("OPTIONS",options).replace("ROWS","".join(rows)),encoding="utf8")
md=["# Aetherloom UI polish review", "", "[Open the searchable before/after gallery](index.html)", "", "38 views at 1568 × 1000. Images show real controls with static illustrative character/item art and fixture data; native refits still need in-game verification. Before: Aetherloom `e569fdc`, Aetherglass `d444043`. Both use identical gallery data/stimulus hooks.", "", "[Agreed feature checklist](../../wardrobe-ui-plan.md#consolidated-feature-checklist--reviewed-5-december-2026)", ""]
for category in categories:
    md += ["## "+category,"","| View | Previous UI | Polished UI |","| --- | --- | --- |"]
    for item in scenes:
        if item["category"]==category:
            scene=item["scene"];md.append(f'| {item["title"]} | [Before](before/{scene}.png) | [After](after/{scene}.png) |')
    md.append("")
(root/"README.md").write_text("\n".join(md),encoding="utf8")
print("Built gallery with",len(scenes),"paired views")
