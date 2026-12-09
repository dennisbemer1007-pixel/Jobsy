# Build task: groep 7/8 mini-meter on the droombaan career cards (+ ESCO photos and mappings)

You are a Cursor cloud agent working in `dennisbemer1007-pixel/Jobsy`.

## Hard rules
- Base branch: **`acceptatie`**. Open a **pull request against `acceptatie`**. Never target `main`. Never merge.
- Do **not** edit anything under `.github/workflows/`.
- Do **not** weaken, skip or delete guard tests. If a test fails because of your change, fix the code, not the test (unless the test asserts the old illustration path; then update it and explain why in the PR).
- No percentages, scores or ranking anywhere a pupil sees. This is for children (groep 7/8, ages 10–12) and falls under the AI Act. The mini-meter shows **no numbers**.
- Pupil-facing text: simple Dutch (B1 or lower), no jargon.
- The explanation line may only use facts from the pupil's own answers. If there is no such fact, show no line. Never invent likes, skills or values.
- **Commit after each step** (steps 1–4 below), with a clear message.

## Reference files in this folder (`docs/g78-mini-meter/`)
- `subtiel-3-mini-meter.png`: the approved mockup (Dennis picked "Subtiel 3 · mini-meter"). Copy it literally: same colours, sizes, spacing and rounded shapes.
- `subtiel-vergelijk.png`: the three subtle variants side by side (1 dots, 2 word, 3 mini-meter). Only variant 3 is to be built.
- `source/subtiel-3-mini-meter.html`: the exact HTML + CSS the mockup was rendered from (fonts, photo and lobster image are in `source/assets/`).
- `source/mini-meter-1-een-beetje.svg`, `source/mini-meter-2-goed.svg`, `source/mini-meter-3-echt.svg`: the mini-meter with the needle in the left, middle and right zone.
- `source/build-subtiel.py`: generator of the HTML and the SVG gauges (geometry of the gauge).

Note: the mockup is a standalone card. The real card on `/leerling/droombaan?pick=1` has the photo on the left on desktop and on top on mobile, plus the info button "i" and the speaker button. Keep that existing card structure (header, journey bar, buttons, Lobsy coach, "Ik vind er geen leuk"). Only change what is described below.

---

## Step 1: mini-meter chip on the career cards

**Where**
- The groep 7/8 droombaan pick cards "Welk beroep past bij jou?" (`/leerling/droombaan?pick=1`), rendered by `PupilGroep78MockHtml.JobPickCard(...)` (called from `PupilDroombaanSsrHtml`).
- Any place where `/leerling/dit-ben-jij` shows the same career card. On acceptatie, "Dit ben jij" shows the job ideas as text chips (`ll-g78-result-jobs`), not as cards. Check this. If there is no career card there, do not add one; write that in the PR.

**What (copy the mockup literally)**
- A small pill chip, height **28px**, placed on the same row as the sector label (`jdom`, e.g. "Dieren en leven"), at the right side of that row (`display:flex; justify-content:space-between`).
- Pill style: `border-radius:999px; border:1px solid #d9bd72; background:#fdf7e6; color:#0a2044; font-size:12.5px; font-weight:700; padding:0 10px 0 8px; gap:6px; white-space:nowrap`.
- Inside the pill: the mini-meter SVG (**46×26px**, viewBox `0 0 100 56`) and the word label.
- Mini-meter: a half circle with 3 zones, left to right:
  - left zone `#fbf1da` (cream), stroke `#e3d2aa`
  - middle zone `#f3d68c` (light gold), stroke `#cfae57`
  - right zone `#e0ad45` (warm gold), stroke `#b98d2c`
  - needle and hub dark blue `#0a2044`, small hub dot `#f6e3b0`
  - Use the three SVG files in `source/` as-is (needle in the middle of its zone: 150°, 90°, 30°).
- Word labels (never a number):
  - 1 part matches → needle left → **"Past een beetje"**
  - 2 parts match → needle middle → **"Past goed bij jou"**
  - 3 parts match → needle right → **"Past echt bij jou"**
  - 0 parts match → **no chip**
- The chip must stay small and subtle. Do not make it bigger on desktop.

**How the needle is computed (only from the pupil's own answers)**
Count how many of these 3 parts match for that career, using the existing route needs in `PupilDreamJobRoutes` and the evaluation logic in `PupilDreamJobFit.Evaluate` (threshold default 60):
1. **Leuk vinden**: route needs with a RIASEC signal (`RiasecR…RiasecC`), a likes-chip signal (`Chip*`) or a subject signal (`Subject*`, using the `Leuk` side of `PupilVakScores`).
2. **Goed in**: route needs with a competence signal (`Competence*`), plus the `Goed` side of `PupilVakScores` for the matching subject.
3. **Belangrijk**: route needs with a value signal (`ValueAutonomy`, `ValueConnection`, `ValueAchievement`, `ValueStability`, `ValueImpact`), from the Vuurtoren values questions (`PupilResult.ValuesScoresJson`).

A part matches if at least one of its needs is met by the pupil's answers. Ignore `AlwaysCurious`. Build this as one small, testable, deterministic class (no AI), e.g. `PupilG78MiniMeter`, that returns 0–3 and the label. Add unit tests for 0, 1, 2 and 3.

Known gap: only 31 of the 58 routes have a value signal today (see step 4). Until step 4 is done, careers without a value signal can reach at most 2.

**Lobsy line below the card**
- One short line with the small lobster portrait, as in the mockup (`.lob`: lobster 32px round, text 13.5px, top border `1px solid #efe5cf`).
- Text only from the pupil's own answers, e.g. "Je zei dat je graag buiten bent en dieren leuk vindt. Een dierenverzorger doet dat elke dag."
- Reuse the existing deterministic sentences from `PupilG78JobMatchExplanation` (likes chips, answers, subjects, RIASEC). Do not add AI.
- If there is no fact from the pupil's answers for that career, show no line.

**Commit:** "G78 droombaan: mini-meter chip on career cards"

---

## Step 2: new ESCO photos on the career cards

- Today the cards use old illustrations per sector: `PupilGroep78JobPaint.PaintImagePath(jobKey)` → `/leerling/werelden/img/jobs/{stem}.jpg`.
- Replace them with the new photo-realistic ESCO photos from PR #1496: `Jobsy.Web/wwwroot/images/beroepen/{esco-id}.webp`, URL `/images/beroepen/{esco-id}.webp`.
- Get the ESCO id per droombaan career from `Jobsy.Core/Data/Scholen/Esco/pupil-dream-job-esco.json` (`PupilDreamJobEscoCatalog`). URL helper: `Jobsy.Core/Media/OccupationPhotoUrls`.
- **Frame:** square, the full photo, **not cropped**, so the job is recognisable (the animals, the tools). Use `object-fit: contain` on a soft cream background (`#f7efdc`), `aspect-ratio: 1 / 1`. On mobile the current CSS makes the photo full width but only 132px high (`leerling-werelden-kies.css`, `.card-deco .jpick-paint`), which crops it to a face. Fix that: keep it square on mobile too (for example about 200–240px wide, centred, or full width square).
- **Fallback:** if a career has no ESCO id or the photo file is missing, fall back to the current illustration from `PaintImagePath`. No broken image.
- All 58 droombaan careers have an ESCO id and all have a photo file (checked on acceptatie).

**Commit:** "G78 droombaan: use ESCO career photos with fallback"

---

## Step 3: fix wrong ESCO mappings for the 58 droombaan careers

File: `Jobsy.Core/Data/Scholen/Esco/pupil-dream-job-esco.json`. Only pick ESCO ids that exist in the 3,039 photos in `Jobsy.Web/wwwroot/images/beroepen/`. Titles below come from `Jobsy.Core/Data/Occupations/occupations.nl.json`. Look at each candidate photo before you choose.

Starting proposal (checked visually on acceptatie):

| Career | Current ESCO id | Current ESCO title | Proposed ESCO id | Proposed ESCO title | Status |
|---|---|---|---|---|---|
| dierenarts | 32ef07df-1b0a-439a-916e-8289eb9f4895 | paardentandarts (photo: man with horse) | eb6efbb9-9216-4e86-bc3b-de2223cd4667 | algemeen dierenarts (photo: vet with dog) | fix |
| schilder | 374d925a-107b-4c99-bc8b-75483441f062 | kunstschilder (photo: artist at easel) | 15620506-fb5d-49cd-87a2-1c9047fb406a | schilder bouw (photo: painter with roller and paint bucket) | fix |
| ondernemer | 2afdf635-3cdb-4914-ab61-5dd7d7d46792 | bedrijfsleider bakkerswinkel | 6c3fd65e-2d24-47d8-bc22-9e93512bdcc2 | algemeen directeur (photo: business person in office) | fix |
| verkoper | 6a163fef-dee8-4583-82b0-13b76d8a27b2 | verkoopspecialist motorvoertuigen (photo: car salesman) | 9ba74e8a-c40c-4228-9998-eb3c7a5c11df | verkoopmedewerker (photo: shop assistant in apron) | fix |
| installateur | 75b63949-1b93-4bf2-a777-ccf978dc3e8a | monteur zonnepanelen | 7259dc48-004a-4ceb-aa4e-5bbd548c2397 | verwarmingsmonteur (photo: installer at a boiler) | fix |
| game-developer | 18552245-3c36-4a52-b4c6-295cabb5c93b | ontwikkelaar wed-, loterij- en kansspelen | d68ff35f-e34d-4e32-88ab-d6c06a6c25b9 | digital games designer (photo: controller and game on screen) | review |
| apotheker | aa9c6416-6a17-4e2f-a7c4-6d47c205d480 | verkoopspecialist zorgartikelen en -hulpmiddelen | 7c132147-428b-4ea3-87e1-70f7abb691ce | apotheker (photo: pharmacist in white coat, medicine shelves) | review |
| militair | 555235ce-8c45-409b-a6c9-83e69c2d2bce | ingenieur defensie | bd5a2f44-fc06-45fd-909b-3a4001c8b8a3 | soldaat infanterie (photo: soldier in camouflage) | review |
| horecamedewerker | bf7d8b16-4e2c-48ef-b44e-dc25b2d0ab61 | barista | d5db9d5c-2ebf-4a54-a79a-1b7e7ff70471 | ober/serveerster (photo: waiter with tray of food) | review |
| automonteur | 444c9aa9-578d-4a9a-9949-99ef1bacb20e | technisch ingenieur motorvoertuigen (photo: mechanic with engine parts) | 4ad4024e-d1d3-4dea-b6d1-2c7948111dce | automonteur (photo: mechanic next to car with open hood) | review |
| bouwkundige | d7d986e1-7333-431b-9719-0c5c6939e360 | ingenieur civiele bouwkunde | keep d7d986e1-7333-431b-9719-0c5c6939e360 | (photo: person with helmet and drawings on a building site) | keep |
| ingenieur | d7d986e1-7333-431b-9719-0c5c6939e360 | ingenieur civiele bouwkunde (same id as bouwkundige) | 79fed799-ab3a-43d9-bd91-414c2c3b2f57 | ingenieur werktuigkunde | split duplicate |

- Check every other career of the 58 as well for an ESCO title that clearly does not fit the career.
- Do not change the droombaan career keys or titles, only the ESCO link.
- **In the PR:** a table with every change: career, old ESCO id + title, new ESCO id + title, reason. Mark "review" rows so Dennis can decide.

**Commit:** "G78 droombaan: fix ESCO mappings for career photos"

---

## Step 4: add missing values mappings in `PupilDreamJobRoutes`

- Each route has exactly 5 needs (`PupilDreamJobRoute R(...)` takes n1…n5; `NeedCount = 5`). 27 of the 58 routes have no value signal (`Value*`), so the "belangrijk" part can never count for them.
- **Do not add a 6th need.** Replace the least informative need in each of those 27 routes with one value need, and keep at least one "leuk" need (RIASEC/chip/subject) and one competence need in every route. If replacing would remove the only leuk or competence need, do not change that route and report it.
- Use only the 5 existing value signals: `ValueAutonomy` (zelf kiezen / vrijheid), `ValueConnection` (bij mensen horen / helpen), `ValueAchievement` (goed worden / presteren), `ValueStability` (rust / weten waar je aan toe bent), `ValueImpact` (iets betekenen voor anderen). The kid-language labels are in `PupilG78ValueShortLabels`.
- Starting proposal for Dennis to review:

| Career | Proposed value | Need key | Replace need (proposal) |
|---|---|---|---|
| dierenarts | ValueConnection | Helpen | BiologieInteresse (ChipDieren), keep RiasecS |
| leraar | ValueConnection | Helpen | Samen (CompetenceSamenwerken) |
| architect | ValueAutonomy | Vrijheid | Ideeën (CompetenceInnovatie) |
| kok | ValueAchievement | Netjes | Netjes (CompetenceResultaat) |
| brandweer | ValueImpact | Helpen | Sport (ChipSport) |
| game-developer | ValueAchievement | Doorzetten | Nieuw (CompetenceInnovatie) |
| astronaut | ValueAchievement | Doorzetten | Rekenen (ChipRekenen) |
| kapper | ValueAutonomy | Vrijheid | Mode (ChipTekenen) |
| programmeur | ValueAchievement | Doorzetten | Rekenen (SubjectRekenen) |
| bouwkundige | ValueAchievement | Doorzetten | Rekenen (ChipRekenen) |
| fysiotherapeut | ValueConnection | Helpen | Sport (ChipSport) |
| ingenieur | ValueAchievement | Doorzetten | Nieuw (CompetenceInnovatie) |
| elektricien | ValueStability | Betrouwbaar | Bouwen (ChipBouwen) |
| automonteur | ValueStability | Betrouwbaar | Autos (ChipBouwen) |
| hovenier | ValueAutonomy | Vrijheid | Dieren (ChipDieren) |
| bioloog | ValueImpact | Impact | Dieren (ChipDieren) |
| grafisch-ontwerper | ValueAutonomy | Vrijheid | Ideeën (CompetenceInnovatie) |
| acteur | ValueAutonomy | Vrijheid | Theater (ChipMuziek) |
| personal-trainer | ValueAchievement | Presteren | Lichaam (RiasecR) |
| contentmaker | ValueAutonomy | Vrijheid | Filmpjes (ChipGamen) |
| militair | ValueStability | Betrouwbaar | Sport (ChipSport) |
| pedagogisch-medewerker | ValueConnection | Helpen | Spelen (RiasecA) |
| dierenverzorger | ValueConnection | Zorgen | Natuur (ChipNatuur) |
| evenementenorganisator | ValueAchievement | Presteren | Team (CompetenceSamenwerken) |
| data-scientist | ValueAchievement | Netjes | Ordenen (RiasecC) |
| bakker | ValueAchievement | Netjes | Vroeg (CompetenceStress) |
| horecamedewerker | ValueConnection | Helpen | Koken (ChipKoken) |

- These proposals are for review. Check each one against the career and the route text. Changing a need can also change the "Dit heb je al / Wat heb je nodig?" list on Check je droombaan; mention that in the PR.
- **In the PR:** a table of all 27: career, replaced need (key + signal), new value need (key + signal), reason.

**Commit:** "G78 routes: add value needs for 27 careers (for review)"

---

## Gate (must pass before you open the PR)
1. `dotnet build -c Release` with **0 warnings**.
2. `dotnet format --verify-no-changes` (whitespace) clean.
3. Unit tests: **no new failures** compared with the acceptatie baseline. Record the baseline first (run the tests on `acceptatie`) and put both results in the PR.
4. Playwright screenshots of the droombaan pick card at **390px** and **1280px**, showing the mini-meter chip and the ESCO photo in a square frame. Attach them to the PR.

## Pull request
- Base: `acceptatie`. Do not merge.
- Title: "G78 droombaan: mini-meter (Subtiel 3), ESCO photos, ESCO and values mappings"
- Body:
  - what changed per step,
  - table of ESCO mapping changes (step 3),
  - table of value needs (step 4),
  - screenshots 390 and 1280 next to `docs/g78-mini-meter/subtiel-3-mini-meter.png`,
  - gate results,
  - open points for Dennis ("nog checken").
