# Betaalde diepteanalyse — itembank status

**Status (oktober 2026):** itembanks **150 / 200 / 150 / 150** geïmplementeerd in `DeepAnalysisCatalog` + embedded NL + `Data/DeepItems/*-{en,pl,ro,ar}.json`.  
**Normen / α:** nog te bepalen met pilotdata (**n≈300** per instrument) — zie `VALIDATIE_STUDIEPLAN.md`.

## Instrumenten

| Instrument | Items | Construct | Constructmatrix |
|------------|-------|-----------|-----------------|
| Competentie (Big Five / facetten) | 150 | IPIP-NEO-achtig, werkcontext B1 | `COMPETENCE_DEEP_CONSTRUCT_MATRIX.md` |
| Carrière RIASEC | 200 | Holland R–I–A–S–E–C | `RIASEC_DEEP_CONSTRUCT_MATRIX.md` |
| Waarden | 150 | Schwartz workplace drivers | `VALUES_DEEP_CONSTRUCT_MATRIX.md` |
| Werkcultuur | 150 | 6 cultuurdimensies × 25, alleen de werkplek (geen persoonlijkheid) | `CULTURE_DEEP_CONSTRUCT_MATRIX.md` |

## Kwaliteitscontroles (CI)

- `DeepAnalysisItemBankQualityTests` — unieke stems, reverse-balans per domein, near-duplicate vs free Quick-Scan v3, taal-heuristieken.
- `CultureDeepConstructPurityTests` — werkcultuur meet geen persoonlijkheid; antwoorden op de eerste versie (id 1–150) scoren onveranderd.
- `TestItemTranslationParityTests` — volledige id-dekking en geen NL-fallback in shipped talen.
- Regeneratie vertalingen: `docs/psychometrie/scripts/regenerate_deep_item_locales.py` + `validate_deep_locales.py` (niet voor werkcultuur: die teksten zijn per taal geschreven).

## Product

- Free tier v3: max 25 items (`QuickScanFreeTierV3`); **anker op v2-id’s**, geen overlap met deep-stems (score-vergelijkbaarheid via domeinen).
- Bottom-tier: bestaande deep flow; betaling/consent zoals `DeepAnalysis.razor`.
- Match-evidence: `AssessmentMatchEvidence.DeepAnalysis` na voltooide deep set.
- Feature flag: `TestsV2Enabled` (Quick-Scan v3); deep catalog ongewijzigd qua versioning t.o.v. Quick-Scan.

## Open (post-pilot)

- [ ] Native review vertalingen (Argos-batch → menselijke B1-pass).
- [ ] Factorstructuur / item-trash analyse op pilotdata.
- [ ] Module-merge architectuur (Persoon+Werkstijl) — **geen** nieuwe items zonder nieuwe constructmatrix.
