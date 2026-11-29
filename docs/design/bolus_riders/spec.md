# Cosmetic Pass Spec: the bolus carries its cargo, and sheds it

Status: **proposal, 2026-11-29.** Design only — no C# was written into the
project. Format follows `docs/COSMETIC_PASS_SPEC.md`. Daylight palette only
(`docs/ART_DIRECTION.md` §3.2). Every colour named here already exists in
`Rendering/Palette.cs` except the one new FX colour in §6.

**Director's brief, verbatim from today's playtest:** *"the bolus kinda just
spawns pathogens in but maybe we can have them visibly riding it before
puffing off."*

**Scope.** Cosmetic and legibility only. **Spawn timing, spawn rate, burst
schedule, species mix and batch accounting are untouched.** `SpawnFromFood`
is called on exactly the same frame it is called today; everything below is
drawing and transforms around that instant.

**Mocks** (this directory, each regenerates with `python3 -I mock.py`):

| File | Shows |
|---|---|
| `option_A_riding_on_top.png` | Option A, four frames, at 72 px/cell and at true scale |
| `option_B_embedded.png` | Option B, same four frames |
| `option_C_tumbling.png` | Option C, same four frames |
| `compare_true_scale.png` | all three at 30 px/cell — **the frame that decides it** |
| `worst_case.png` | 8 clumps aboard, 2 sheds in flight, 34 live organisms |

---

## 0. Why it currently reads as "from nowhere" — two causes, not one

Before proposing anything, the diagnosis, because one of the two is a bug
the Director has been looking at for twenty sprints.

**Cause 1 — there is nothing to see.** `PathogenSpawner.SpawnFromFood`
calls `pool.Get()`, `Initialize(...)` and the agent is immediately at full
scale and full opacity. There is no arrival at all: one frame empty, the
next frame an organism.

**Cause 2 — the bolus is drawn on top of where they land.** This one is
geometry, and it is the stronger of the two:

- the bolus sits at `foodAxisIndex = LumenNearWallAxisIndex +
  FoodItemWallHugDepth` = **1 cell off the wall**, drawn 1.4 cells wide, so
  it spans **0.8 → 2.2 cells** from the tissue seam;
- `SpawnFromFood` picks `axis = LumenNearWallAxisIndex + Random.Range(0,
  WallHugDepth + 1)` — i.e. **0.5 or 1.5 cells** from the seam;
- the bolus renders at `sortingOrder = 22`, pathogens at `20`.

So **roughly half of every burst materialises underneath the bolus sprite**
and is invisible until the bolus has crawled a lane further down. The
organisms genuinely do appear out of nowhere, because the thing that
delivered them is parked over the delivery point. Any fix that does not
address the sorting will only half-work. §4 P4 addresses it.

**The biology is sound and needs no invention.** Enteric pathogens arrive
with a contaminated food or water bolus, are carried in and on the particle
through the lumen, and detach into the overlying mucus where they meet the
epithelium. `LUMEN_REFERENCE.md` §2 already has the convention we draw it
with: organisms sit **in** the mucus and **above** the cells, in small
loose clusters rather than evenly spaced singles, and the bolus brushes the
villus fringe. Nothing below claims a mechanism that is not already in the
reference.

---

## 1. The three options

Each is mocked at the same four moments and at true scale. The timeline,
phase names and durations in §4 are shared — only **what the cargo looks
like while it rides** differs.

### Option A — riding on top (`option_A_riding_on_top.png`)

Cargo is drawn as **clumps seated on the bolus**: small three-dot clusters
in the round's own species colour, parented to the bolus transform, sitting
inside its silhouette at 0.30–0.52 of its half-extent. The bolus gains a
slow roll (§4 P1), so the clumps orbit with it and a different face is
presented to the wall each wave. **One clump per undelivered burst**, not
one per organism: a round of 24 in 4 bursts shows 4 clumps, each a visible
clot of germs, and each burst sheds exactly one. On a burst the wall-most
clump detaches, swells, scatters and fades while the organisms fade in
under it.

*Reads as:* "there are four more loads of that stuck to it." Countable,
literal, and it answers the Director's sentence directly.

### Option B — embedded in the mass (`option_B_embedded.png`)

No separate riders. The bolus gets **one extra child renderer** carrying a
field of species-coloured flecks, clipped to the bolus silhouette, with the
fleck count scaled to the fraction of cargo still aboard. The bolus reads
as *contaminated food* rather than as a bus with passengers. A shed thins
the flecks, flashes the wall-facing rim white, and puffs.

*Reads as:* "that food is riddled with it, and it is losing it as it goes."
Cheapest (+1 renderer, ever), the most robust at small scale, and the only
option with no object that could be mistaken for an enemy — see §7.

### Option C — tumbling alongside (`option_C_tumbling.png`)

Clumps orbit in the mucus **just off** the mass at ~0.9 cells, carried
along rather than stuck on, each with its own tumble. One peels out of the
orbit per burst and dives at the wall.

*Reads as:* motion-rich and the shed direction is the clearest of the
three — but see the true-scale frame. Free-floating saturated dots beside
the bolus read as **small pathogens**, which is exactly the readability
failure `LUMEN_REFERENCE.md` P7 warns about for commensals. The mock
confirms it at 30 px/cell.

### Recommendation: **A**, seated inside the silhouette, with B as the fallback

1. **It is what he asked for.** "Visibly riding it" is passengers, not a
   texture. B is a good idea the Director did not ask for.
2. **A is countable and teaches.** The clump is tinted
   `Palette.ForSpecies(species)`, so during the buy phase you can see
   *what* is aboard and *how many loads are left* — the same teaching win
   as the DC's antigen dot (`ART_DIRECTION.md` §4 #8). B carries the first
   of those and not the second.
3. **A and B are not exclusive.** B's speckle is one renderer and can be
   added under A's clumps later with no rework if the Director wants the
   mass itself to look dirtier.
4. **C is ruled out on the mock, not on taste.** `compare_true_scale.png`:
   C's orbiting clumps are indistinguishable from organisms.
5. **A's one real weakness is the crowded board** (§7.2), and the
   mitigation — seat the clumps *inside* the silhouette rather than on the
   rim — is what the mock already draws, and buys most of B's immunity.

---

## 2. What is new, and what each change belongs to

| # | Change | Class | New renderers | Cost |
|---|---|---|---|---|
| 1 | `CargoClump` sprite | `Rendering/SpriteShapes.cs` (new 64 px shape) | — | one-time, ~16 KB |
| 2 | `FxBolusShed` colour | `Rendering/Palette.cs` | — | — |
| 3 | one `ShapeFor` branch for the puff | `Rendering/DegranulationFlash.cs` | — | — |
| 4 | the whole ride + shed animation | **new `Rendering/BolusCargoView.cs`** | ≤ 8 pooled | ~8 transform writes/frame |
| 5 | bolus roll; load/shed calls; burst centroid | `Pathogens/PathogenSpawner.cs` | — | 1 float, 1 quaternion/frame |
| 6 | the arrival fade-in | `Pathogens/PathogenAgent.cs` | — | 2 writes/frame per fading agent |
| 7 | pure maths for the harness | **new `Rendering/BolusCargoMath.cs`** | — | — |

**Nothing is added to the simulation.** `BolusCargoView` is a cosmetic
`MonoBehaviour` whose `Update()` early-returns on `RoundClock.Frozen`, like
`LumenChannelRenderer`. `PathogenSpawner` gains exactly **two outbound
calls** (`Load`, `Shed`) and never reads the view back, so a headless
harness with no view attached behaves identically — the same null-safe
pattern as `Peristalsis`'s cosmetic hook and `EconomyHooks.PayForKill`.

---

## 3. Sorting

| Order | What | Change |
|---|---|---|
| 20 | pathogens | unchanged — **except a fading arrival, which draws at 23 for the 0.30 s of its fade only** |
| 22 | the bolus (`ContaminatedFoodItem`) | unchanged |
| **23** | **riding clumps; a shed clump in flight** | new |
| 30 | the white puff (`DegranulationFlash`) | unchanged |

The temporary lift of a fading arrival from 20 to 23 is what fixes cause 2
in §0. It is a two-line change in `PathogenAgent` (set 23 on
`BeginArrival`, restore 20 when the fade ends and in `ResetForPool`) and it
is the single highest-payoff line in this spec.

---

## 4. The animation, phase by phase

Durations are seconds. "Cells" are coarse cells (`CoarseCellWorldSize`,
1.12 world). The default round is a 30 s transit with 4 bursts, so bursts
land roughly 6 s apart — the whole shed is 0.60 s and has ten times the
headroom it needs.

### P0 · Load — instant, at `BeginRound`

- `PathogenSpawner.BeginRound` calls
  `cargoView.Load(foodBurstCount, Palette.ForSpecies(def.DominantSpecies))`
  right after `foodBurstCount` is resolved (it is already resolved once
  there, for exactly this kind of "a mid-round tuning change must not alter
  a schedule already part-delivered" reason).
  **`RoundDefinition.DominantSpecies` does not exist yet** — add it beside
  `RollSpecies()`: the heaviest-weighted entry of `Cast`, falling back to
  `SpeciesRoster.GenericFor(Class)` when `!HasCast`. Pure, two lines, and
  it is the one place the cargo's colour can honestly come from. If a
  round's `Cast` is genuinely mixed, colour the clumps per their *own*
  rolled species instead — see the open question at the end of §9.
- The view takes `min(foodBurstCount, 8)` clumps from its pool, parents
  each to the bolus transform, and places them at local polar
  `(r, θ)` with `r ∈ [0.30, 0.52]` of the sprite's half-extent and `θ`
  evenly spaced with ±12° jitter. **No wall-ward bias**: the roll decides
  which face is presented, and the shed always picks whichever clump is
  nearest the landing point, so the shed naturally comes off the wall side.
- Clump world size **0.40 cells** — deliberately 0.6× the organism's
  drawn 0.67 cells, so it can never be read as an agent (§7.2).
- Drawn: bolus unchanged; `n` clumps at order 23, full alpha.

### P1 · Ride — the whole transit (30 s default)

Three things, all cheap, all frozen with the round clock:

1. **The bolus rolls.** `PositionFoodVisual` currently sets a random
   rotation once at creation and never touches it again. It gains:

   ```
   roll = -rollSign * TurnsPerTransit * 360° * Peristalsis.Travel01(foodElapsed)
   ```

   `TurnsPerTransit = 2.5`. A closed-form function of elapsed time, like
   everything else on the bolus — frame-rate independent, headlessly
   testable, lane-count independent. Because `Travel01` is the surge
   integral, **the roll lurches with every peristaltic push and almost
   stops between them.** This alone is the strongest "it is being shoved
   along by the gut" cue in the spec, and it is four lines.
   `rollSign` is derived from `sign(cross(flowDir, intoChannel))`, never
   hardcoded — same discipline as `LumenChannelRenderer.leanSign`.
2. **The clumps breathe.** Each clump scales 1.00 ↔ 1.08 on its own phase
   at 0.7–1.3 Hz. Personality from motion, no faces (`ART_DIRECTION.md`
   §3.3).
3. **Nothing else.** No trail, no sparkle. The channel already has motes,
   sway and a squeeze; `LUMEN_REFERENCE.md` §4 explicitly warns against
   adding more motion.

### P2 · Wind-up — 0.40 before a burst

A tell, so the shed is anticipated rather than merely noticed.

`Peristalsis.Travel01` is a **pure function**, so the look-ahead is exact
and costs two floats. In `AdvanceFood`, beside the existing burst test:

```
float ahead = Peristalsis.Travel01(foodElapsed + WindUpSeconds) * lanes;
bool shedSoon = burstsDone < burstCount
                && ahead / lanes >= (burstsDone + 1) / (float)(burstCount + 1);
cargoView.SetWindUp(shedSoon);
```

Drawn, on the clump currently nearest the wall: slides **0.20 cells**
outward along the wall-ward normal, scales to **×1.30**, and a faint
`MucusSlough` halo at 0.40 α appears under it. Eased `smoothstep`.

**This phase is optional** and is flagged for the Director. Without it the
shed is a pure reaction and still reads; with it the player learns to watch
the bolus. Cut it first if it looks fussy.

### P3 · Detach — 0.18

Fires on the burst frame, inside the existing `while (burstsDone <
burstCount …)` loop — **after** the `for` loop that calls `SpawnFromFood`,
so spawn order and count are bit-identical to today.

- the spawner collects the burst's spawned agents into a reusable
  `List<PathogenAgent>` field (allocated once, cleared per burst — no
  per-frame allocation) and computes the **centroid** of their world
  positions;
- `cargoView.Shed(centroid)`;
- the view picks the clump whose world position is nearest the centroid,
  **unparents it to the view root keeping world position** (so it stops
  inheriting the roll — it has left the bolus), and starts its tween;
- drawn: the clump scales 1.0 → 1.35 and travels 30% of the way to the
  centroid; the bolus's wall-facing rim flashes `MucusSlough` at 0.55 α
  over a 120° arc, decaying to 0 by the end of P4;
- `DegranulationFlash.Play(centroid, CoarseCellWorldSize * 0.9f,
  Palette.FxBolusShed)` is fired once here — **one puff per burst**, never
  one per organism;
- every agent in the burst gets `BeginArrival(0.30f)`.

### P4 · Puff — 0.30 (concurrent with the arrival fade)

- the clump completes its travel to the centroid, scales 1.35 → 2.1 and
  fades α 1 → 0, then releases to the pool;
- the white puff expands 0.35 → 1.1 cells and fades (this is
  `DegranulationFlash`'s own tween, unchanged);
- **each arriving organism**: `sr.color.a` 0 → 1 and `localScale`
  0.55 → 1.0 × `ApplyVisualScale`'s size, both `smoothstep`, and
  `sortingOrder` held at 23.

### P5 · Settle — 0.12

- scale overshoots to ×1.08 and settles to ×1.00 — the cartoon pop;
- `sortingOrder` returns to **20**; `arrivalTimer` cleared.

Total visible shed: **0.60 s**.

### P6 · Tip-out / exit — 0.40

Two endings, and both must be handled or clumps are stranded on a
deactivated parent:

- **the end-of-transit drain** (`AdvanceFood`'s "off the downstream end"
  branch, which can force-emit the whole remainder at once): call
  `cargoView.ShedAll(lastLandingCentroid)` **before**
  `foodVisual.SetActive(false)`. Every remaining clump tips out together
  over 0.40 s, staggered 0.05 s apart. "It emptied itself on the way out."
- **`EndBatch()`** (round over, defeat): `cargoView.Unload()` — every clump
  fades over 0.25 s and releases. Idempotent, safe to call twice.

In both cases the clumps are unparented from `foodVisual` first, so
`SetActive(false)` on the bolus cannot make them disappear mid-tween.

---

## 5. What pools what — explicitly

Pooling is non-negotiable in this project (`CLAUDE.md`,
`GAME_DESIGN.md` §8). Three moving things are proposed and **none of them
Instantiates at runtime**:

| Thing | Pool | Prefab | Sizing |
|---|---|---|---|
| **cargo clumps** (riding and in flight — the same instance does both) | a **new `PrefabPool`** owned by `BolusCargoView`, built in `Bind()` the way `LumenChannelRenderer` builds `motePool` | a disabled template `GameObject` with one `SpriteRenderer`, `sprite = SpriteShapes.CargoClump`, `sortingOrder = 23` | `defaultCapacity 12`, `maxSize 32`. Live ceiling = `min(foodBurstCount, 8)` riders + sheds in flight. Pre-warmed at `Bind` (Get ×12 then Release ×12) so the first round never allocates |
| **the white shed puff** | the **existing `DegranulationFlash` pool** — no new pool at all | existing | capped by the existing `MaxConcurrent = 24`; one puff per *burst*, so ≤ 2 are ever live |
| **the arriving organism's fade** | **nothing new** — it is an alpha/scale ramp on the pooled `PathogenAgent` that already exists | — | — |

`BolusCargoView.Unload()` must release every clump it holds. A clump is
released exactly once, at the end of its tween or at `Unload`, never both —
`PrefabPool` now runs with `collectionCheck: true` (Sprint 39), so a double
release is a stack trace rather than silent corruption, which is the
behaviour we want here.

---

## 6. New art and colour

### `SpriteShapes.CargoClump` (64 px, `SpriteShapes.cs`)

```
FillDisc(b, C - 8f, C + 5f, 12f);
FillDisc(b, C + 8f, C + 7f, 10f);
FillDisc(b, C + 1f, C - 9f, 11f);
InnerShade(b, C - 8f, C + 5f, 7f, 1.18f);   // one soft highlight, not a face
cargoClump = Finish(b, 3);                  // stroke 3, THINNER than a pathogen's 6
```

Three overlapping discs — a loose cluster, which is how every reference in
`LUMEN_REFERENCE.md` §2 draws microbiota. The thin stroke is deliberate: in
this game's language a thick outline means *an agent*, and this is not one.

### `Palette.FxBolusShed`

```
public static Color FxBolusShed => C(0.98f, 0.96f, 1.00f);
```

Near-white with a cool cast, which is the Sprint 22 mucus family — a shed
is a smear of mucus coming off the particle, not a kill. **It must stay
pairwise distinct from the other FX colours**: `DegranulationFlash.ShapeFor`
dispatches on exact RGB and `Sprint20Verification` asserts distinctness.
This value clears all eleven, the nearest being `FxOpsonisation`
`0.80,0.90,1.00`.

### `DegranulationFlash.ShapeFor`, one new branch

```
if (Same(c, BolusShedColor)) { durationSeconds = 0.30f; startScale = 0.35f;
                               endScale = 1.10f; return SpriteShapes.BirthPuff; }
```

Reuses `BirthPuff` — the existing soft "something arrived" bloom. No new
sprite.

> Honest note for the implementer: dispatching a flash's *shape and timing*
> off its *colour* is a smell, and this spec makes the switch one branch
> longer rather than fixing it. Reusing the pool is still the right call
> here; the refactor is a separate job.

---

## 7. What could go wrong

### 7.1 Readability at small scale

At the 100×40 board one coarse cell is ~28 px. The clump is 0.40 cells ≈
**11 px**, with a 3/64 stroke ≈ 0.7 px — **under** the 1.5 px floor
`ART_DIRECTION.md` §3.1 sets for agents. That is on purpose (it must read
as subordinate), but it means the clump is carried by its **fill against
the brown bolus**, not by its outline. The species colours were checked
against `Palette.FoodBolus 0.64,0.44,0.20`:

| Clump fill | vs. the bolus | Verdict |
|---|---|---|
| `Bacterium 0.36,0.76,0.12` | strong hue + value separation | fine |
| `Vibrio 0.22,0.78,0.38` | as above | fine |
| `AttachingEffacingEcoli 0.52,0.72,0.08` | **yellow-green on ochre — the weakest pair on the board** | **risk** |
| `Virion 0.58,0.20,0.92` | strong | fine |
| `Rotavirus 0.72,0.26,0.90` | strong | fine |

**Mitigation:** for a species whose colour is within a threshold of the
bolus ochre, raise the clump's stroke from 3 to 5. One `if`, at the sprite
accessor, with a second cached sprite. Flagged rather than solved, because
only the Director's eye settles it — check A/E *E. coli* specifically in
the build.

### 7.2 Many pathogens at once (`worst_case.png`)

The mock is 8 clumps aboard, 2 sheds in flight and 34 live organisms, most
of them piled at the wall. The honest finding: **with a dense green crowd
at the wall, green clumps on the bolus stop being special.** The eye reads
one green field.

- Mitigations already in the spec: clumps are 0.6× an organism's size,
  thinly stroked, seated *inside* the brown silhouette rather than on its
  rim, and they move with the bolus rather than independently. Together
  these are most of what distinguishes them.
- Mitigation **not** taken: capping clumps at 8. Above 8 the ring is a
  crust and stops being countable. 8 is already generous —
  `RoundDefinition.EffectiveBursts` is 4 by default.
- **If the crowd test fails in the build, fall back to Option B.** B is
  immune to this failure by construction, because its cargo is *inside* the
  mass and has no silhouette of its own. B is a two-hour change from A's
  landing state, not a rewrite.

### 7.3 Frame cost

Negligible, and worth stating precisely so nobody worries:

- **Renderers:** ≤ 8 clumps + 1 bolus + ≤ 2 puffs. For comparison,
  `LumenChannelRenderer` already carries 28 motes and ~51 villi at 100×40.
- **Per frame:** ~8 transform writes (position is inherited from the
  parent, so riding clumps cost one `localScale` write each) plus one
  quaternion on the bolus. Zero allocation: the burst list is a field,
  cleared not reallocated.
- **Boot:** one 64 px texture (~16 KB) and a 12-instance pre-warm.
- **Everything freezes** with `RoundClock.Frozen`, so the buy phase costs
  nothing.

### 7.4 Simulation risks — the ones that would be real bugs

- **The fade must not stomp the scale.** `ApplyVisualScale` is called from
  more than one site (including `PathogenAgent` line ~1438). The arrival
  fade must **multiply** the base scale, not assign a scale, or a coated or
  rescaled organism will snap.
- **A recycled instance must not stay invisible.** `ResetForPool` must
  clear `arrivalTimer`, restore `sr.color.a = 1` and restore
  `sortingOrder = 20`. This is exactly the Sprint 39 `IsIntracellular`
  failure mode — an invariant held only at release, so a pooled instance
  that skipped the clear renders nothing and behaves normally. Hold it at
  **both** acquire and release.
- **A fading organism is fully live.** It can be targeted, it can adhere,
  it can be killed during its 0.30 s fade. That is correct — the spec
  changes no mechanics — but it means a player can see a half-transparent
  organism take a hit. Acceptable; noted so it is not later filed as a bug.
- **Two bursts inside 0.60 s.** Not possible at the default 4 bursts over
  30 s (~6 s apart), but a future high-burst round could do it. Each clump
  tweens independently and the puffs are capped by `MaxConcurrent`, so it
  degrades by dropping puffs, not by breaking.
- **Clumps stranded on a deactivated bolus.** Covered in P6; it is the one
  thing in this spec that would look broken rather than merely imperfect.

### 7.5 What the mocks do NOT prove

- PIL Lanczos stands in for Unity's bilinear filtering.
- Option B's fleck placement in the mock is a golden-angle spiral, which
  reads faintly like a logo. The real one is hash-noise, like
  `ValueStipple`.
- The mock's villus fringe is drawn from `LumenChannelRenderer`'s constants
  but its sway phases are random, so the fringe density is indicative only.
- Nothing here has been seen in motion, and the whole proposal is about
  motion. The roll (P1) in particular can only be judged in a build.

---

## 8. Headless verification

Most of this is a build-screenshot question, as cosmetics always are. Three
pieces are pure and should go in `Rendering/BolusCargoMath.cs`. There is no
`CosmeticVerification` harness in `Assets/Editor/` — the convention here is
a per-sprint file, so these go in the sprint's own
`SprintNNVerification.RunAll` alongside the Sprint 20 FX-colour
distinctness assertion:

1. `ClumpCount(int effectiveBursts) => Mathf.Clamp(effectiveBursts, 0, 8)`;
2. `RollDegrees(float elapsed)` — monotonic, and its *rate* peaks inside
   the push window and troughs in the drift (assert against
   `Peristalsis.SpeedFactor`);
3. `ShouldWindUp(elapsed, lanes, burstsDone, burstCount, windUpSeconds)` —
   assert it goes true before, and only before, the frame the existing
   burst predicate goes true.

And the invariant that matters most:

4. **A regression test that the cosmetic changed nothing.** Run a food
   round headlessly with and without a `BolusCargoView` attached and assert
   identical `batchEmitted`, identical per-species tallies (the
   `Sprint32Verification` shape) and identical burst timings. If this test
   ever fails, the cosmetic pass has grown teeth and must be reverted.

---

## 9. Director decisions (recommendation first)

1. **Which option?** **A — riding on top**, clumps seated inside the
   silhouette. Fallback B if the crowded board defeats it (§7.2); C is
   ruled out by `compare_true_scale.png`.
2. **One clump per *burst*, or one per organism?** **Per burst.** Twelve
   dots on a 39 px mass is gravel; four clots are countable and read as
   "four more loads". Each clot is three dots, which is how the references
   draw clustered microbiota anyway.
3. **Does the bolus roll?** **Yes** — and it is the cheapest, strongest
   cue in the whole spec, because the roll lurches with the peristaltic
   surge. If only one thing from this document ships, ship the roll.
4. **Keep the 0.40 s wind-up?** **Yes, but it is the first thing to cut.**
   It turns the shed from a surprise into something you watch for.
5. **Lift a fading arrival to sorting order 23?** **Yes.** This is the fix
   for §0 cause 2, and without it half of every burst still appears from
   under the bolus.
6. **Should a spent bolus look spent?** Recommendation: **no extra art.** A
   bolus with no clumps left already reads as emptied. Flagged only because
   a "scoured pale" variant is cheap if he wants it.
7. **A mixed-cast round: one colour, or one per clump?** Recommendation:
   **one colour, the dominant species** — the clumps are a quantity
   readout, and a four-colour crust is noise at 11 px. The alternative
   (roll each clump's species at `Load` and colour it accordingly) is
   honest about the mix and costs nothing extra, so it is a real choice,
   not a straw man. Worth deciding only once mixed-cast rounds are common.

## 10. Suggested implementation order

1. **The sorting fix alone** (§3 + `BeginArrival`'s fade), and look at it.
   It is ~20 lines and may be half the complaint on its own.
2. **The roll** (§4 P1 item 1). Four lines in `PositionFoodVisual`.
3. `CargoClump` sprite + `FxBolusShed` + the `ShapeFor` branch; check the
   silhouette with `Assets/Editor/SpriteShapeDump.cs` at 1× and at 11 px
   before wiring anything.
4. `BolusCargoView`: pool, `Load`, ride, `Unload`.
5. `Shed` / `ShedAll` and the burst centroid in `AdvanceFood`.
6. The wind-up (§4 P2), last, so it can be cut without unpicking anything.
7. `BolusCargoMath` + the four assertions in §8, then
   `tools/unity.sh verify`, then a WebGL build for the Director's eye.

**On landing, update:** `UI_STYLE_GUIDE.md` (the sorting table gains order
23 and the arrival's temporary lift; the entity table gains `CargoClump`
and `FxBolusShed`), and `docs/CHANGELOG.md`.
