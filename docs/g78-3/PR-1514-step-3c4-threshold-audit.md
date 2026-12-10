# G78-3 threshold audit (Step 3c.4)

Dennis decision 2026-12-09: **unchanged** for pilot; this list is for post-pilot review.

## Named constants (`PupilG78V3ConsistencyThresholds.cs`)

| Constant | Value | Role |
|---|---|---|
| `InconsistentPairGap` | 3 | Pair answers differ by ≥3 → flag |
| `StraightlineMinRun` | 12 | Straight-line run length |
| `StraightlineMajorityFraction` | 0.80 | Majority side fraction |
| `TooFastMedianSeconds` | 1.5 | Median response time |
| `TooFastShortAnswerFraction` | 0.30 | Share under 1.0 s |
| `TooFastShortAnswerSeconds` | 1.0 | “Short” answer cutoff |
| `AttentionExpectedAnswer` | 3 | Attention check item |

Control item ids: `9081`/`9084`, `9082`/`9085`, attention `9083`.

## Other fixed % thresholds (g78-3 path still reaches)

Spot-check in repo (not exhaustive): `PupilG78JobMatchExplanation` (&lt; 55 / &lt; 50), `PupilDreamJobNeed.Threshold = 60`, mini-meter 70 % band — unchanged from acceptatie; scorer now emits 0–100 but comparisons were **not** retuned in this PR.