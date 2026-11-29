# Backlog

Ideas and known issues not yet scheduled into a sprint. Owned by the head
session; feedback lands here when it's noted but not urgent.

## Queued by Sprint 22's design + research pass (2026-10-18)

From `docs/IGA_REFERENCE.md` — all real biology, all out of Sprint 22 scope:

- **A player-aimed mucus purge** as the *adaptive* tier. Innate sloughing is
  automatic and local (sentinel goblet cell, Nlrp6, gap-junction spread);
  the aimed version is the type-2 "weep-and-sweep" response (IL-4/5/13,
  mucus + smooth-muscle contractility). It belongs on the knowledge ladder
  as an earned upgrade. Director chose the innate baseline for Sprint 22.
- **IgA blocks horizontal gene transfer.** IgA sorts plasmid donors and
  recipients into separate clumps, impeding conjugative transfer in vivo
  (Moor 2017). Mechanic: stop one enemy type passing a resistance trait to
  another. Novel for a tower defence and genuinely true.
- **IgA1 protease vs. IgA2.** Cleaved IgA1 fragments still inhibit
  IgG-driven complement, so a protease-bearing enemy turns the player's own
  antibody into a shield; IgA2 lacks the vulnerable hinge and dominates the
  distal gut. Clean rock-paper-scissors that is also real.
- **Antigenic escape.** Pneumococci shed pilus-1 under sIgA pressure, and
  children of more-exposed mothers are less often colonised by
  pilus-expressing strains (Binsker 2020). Mechanic: survivors of an IgA
  wave return having shed the antigen, forcing re-targeting.
- **IgA on commensals builds colonisation resistance** — gives
  `LUMEN_REFERENCE.md` P7's "commensal density thins as pathogens adhere"
  an actual mechanism.
- **Secretory IgM** as an earlier, lower-specificity secretory defence.
- **sIgA retro-transports antigen to dendritic cells**, so deployed IgA
  could accelerate the DC loop the game already has — IgA as scout.
- **IgA effectiveness should scale with local mucus quality**, which would
  give the goblet-cell / mucus upgrades a real synergy.
- **Bone marrow second pass** (carried from Sprint 21): technically
  correct, not loved; the lymph node is the bar to match.

## Open design questions (from Director decisions, 2026-08-19)

These block specific parts of `docs/GAME_DESIGN.md` from being buildable,
but none of them block Sprint 1 (see `docs/SPRINT_PLAN.md` — Sprint 1 is
scoped to the search problem only, no economy/compartments beyond tissue).

- **Round 1 economy.** The original handoff justified a 100 ATP budget by
  making the opening forced (Macrophage 40 + Cytotoxic T cell 60 = 100,
  exactly one affordable combination). Swapping in the neutrophil (likely
  ~20 ATP) breaks that: 100 ATP buys one macrophage + three neutrophils,
  or two macrophages + one neutrophil, or five neutrophils — a genuine
  choice. Arguably better (buying neutrophils in numbers is biologically
  right), but it contradicts the original intent that the player learn the
  archetypes before they learn choice. Needs a Director call on price
  points and whether "forced opening" is still a goal.
- **Grid dimensions.** Director has confirmed the board should be
  substantially larger than an early ~6×5 wireframe. Working figure:
  **24–40 coarse columns × 5 rows** (3,000–5,000 fine tiles at 7×7
  subdivision). Needs playtesting to fix, not deriving — Sprint 1 builds
  this as a configurable parameter for exactly that reason.
- **Fibrosis decay rate.** "Very slowly" needs a number. Determines whether
  innate-only play is a trap or merely a plateau.
- **Lymph node arrival delay.** A dendritic cell sampling antigen in
  tissue must travel to the lymph node before anything adaptive comes
  online — the mechanistic reason adaptive immunity lags. Needs a duration
  and a visual representation.
- **Transit cost — additional or not.** Barrier colonisation (see
  `GAME_DESIGN.md` §6b) already supplies a cost for transit: a pathogen
  passing through may colonise the mucus and become next round's problem.
  Open question is whether transit needs any cost *on top of* that.
  Candidates, retained for reference:
  1. Barrier attrition — transiting pathogens thin the mucus/glycocalyx at
     depth 1, raising adhesion rate in later rounds. Complements barrier
     colonisation rather than duplicating it.
  2. Luminal burden — uncleared pathogens that exit contribute to the
     colonising population, raising next round's spawn count.
  3. Knowledge cost — a pathogen that leaves unsampled is one the adaptive
     system never characterised, so transits slow knowledge accrual.
  (1) and (2) stack naturally and point at the same fiction. Director
  decision needed.
- **Bone marrow capacity.** Starting slot count and the ATP cost curve for
  expansion. This is the game's primary economic constraint since it caps
  tower count directly.
- **Emergency granulopoiesis numbers.** Needs: duration in rounds,
  magnitude of the forced neutrophil surge, effectiveness and
  collateral-damage modifiers on immature cells, size of the ATP income
  penalty, and the life regeneration rate. Balance figures to be found by
  playtest.
- **Memory erosion (deferred, not scoped).** For pathogen species not
  encountered in many rounds, applied to T/B cell knowledge. Distinct from
  mutation (a discrete step-change discount) and additive to it if ever
  built.

## Delivered in Sprint 2 (closed 2026-08-19)

Bone marrow/lymph node placement and pathogen-class combat, both
originally scheduled here from the Sprint 1 playtest — see
`docs/CHANGELOG.md` for what shipped.

## Scheduled into Sprint 3 (see `docs/SPRINT_PLAN.md`)

Director's direction from the Sprint 2 playtest: progenitors have no
population cap, so active cell count grows unbounded. Now written up as a
formal sprint plan (`docs/GAME_DESIGN.md` §6d has the full design):

- **Per-progenitor population cap** — deliberately not systemic/global,
  see §6d for why. Two independent caps: max active children per tower,
  and the existing emission-rate timer.
- **Neutrophil kill-count depletion → degranulation** (self-destruct +
  collateral damage burst) and **macrophage kill-count depletion → quiet
  retirement** (higher threshold, no damage) — both free their tower's
  population slot.
- Upgrade hooks (reduced degranulation damage, player-triggered timed
  self-destruct, and — added by the Director 2026-08-21 — raising a
  specific progenitor's kill counts) are named as the eventual payoff but
  explicitly deferred until an upgrade system exists. Not Sprint 3 scope,
  **except** that Sprint 3 must keep every lifecycle number as per-tower
  mutable state rather than a hardcoded const, so an upgrade is later just
  a write to one tower's field.
- Starting numbers (max active children = 10, neutrophil kill limit = 5,
  macrophage kill limit = **20** — raised from a drafted 15 by the
  Director 2026-08-21, degranulation burst = 3x contact damage, contact
  radius = 2 fine tiles) are working defaults, not balance-tested. The
  macrophage limit is now Director-confirmed; the rest are not.
- Two Sprint 2 gaps folded into Sprint 3 (2026-08-21) rather than
  deferred: **kill attribution** (`PathogenAgent.ReceiveDamage` takes no
  source, so nothing knows which unit landed a killing blow — required
  infrastructure for kill-count depletion) and **coarse-slot contact
  detection** (`INTERFACE.md` open question 3 — every unit in a 7×7 slot
  damages the pathogen every tick; becoming a fine-tile proximity test
  with a tunable radius).

## Deferred out of Sprint 2

- **Parasites (multi-coarse-slot pathogen footprint).** Per
  `GAME_DESIGN.md` §4a, the fourth pathogen class — larger, occupies
  multiple coarse slots at once. Needs real structural work to
  `TissueGrid`'s current one-pathogen-per-slot occupancy model (partial
  clearing, footprint claiming, etc.) — more engineering than the other
  three classes combined, so deliberately not folded into Sprint 2.

## Everything else

### Sprite / art pass — a future sprint (Director, 2026-08-29)

Everything on screen is still a flat-coloured `RuntimeSprites.SquareSprite`
quad (see `docs/UI_STYLE_GUIDE.md` for the full current palette and the
sorting-order / footprint contract to preserve). A dedicated sprint to
design and wire real sprites:

- **Scope**: host-cell states, the immune cells (macrophage / neutrophil /
  dendritic cell / helper-T lymphocyte), the pathogen classes, the
  contaminated food item, the effect flashes, and the compartment
  backdrops. Keep the per-instance tint hook so state (cargo, paired,
  infected, cytokine heat) still reads.
- **Constraints from `UI_STYLE_GUIDE.md`**: the sorting-order table, the
  fine-tile footprint sizes, the "intracellular infection shows as the
  host cell, not itself" rule (§4a — no own sprite), and the five
  mutually-unmistakable flash colours (winning vs. losing).
- **Art direction**: `docs/handoff-map01-intestine.md` §8 already has a
  working answer (histology palette, clinical register) for the first
  playable slice — start there.
- ~~**Likely paired with**: a real buy UI~~ — **settled in Sprint 16.**
  The project committed to UI Toolkit, built from code, and every IMGUI
  surface is gone.
- **Probably wants a Design agent** dispatched for the actual asset
  design, with the head wiring them in — this project has never used one.

(Nothing else triaged yet.)

## Triaged from the Sprint 3 playtest (Director, 2026-08-21)

- **Immune cells overwhelmingly win. Deliberately not being fixed yet** —
  the Director's call: focus on mechanics now, tune balance later. Do not
  "helpfully" rebalance damage, kill limits, spawn rates, or the contact
  radius in the meantime; the numbers are all tunable fields precisely so
  this can be a deliberate pass once the mechanics are settled. Note this
  is the *opposite* direction from Sprint 3's measured ~50% contact-rate
  reduction, which was expected to make things harder — worth understanding
  why before tuning anything.
- **Neutrophil degranulation still unwatched.** The Director closed the
  build before seeing one fire. Mechanism is verified headlessly; the
  visual (`DegranulationFlash`) has never been seen by a human. Carried
  forward to the next playtest.
- **Progenitor upgrades apply instantly to living cells** — decided and
  implemented same day, see `GAME_DESIGN.md` §6d. No longer open.
- **Pathogen movement: no more skipping across the board** — scoped as the
  next sprint's main work, see below.

## Next up: pathogen battlefront (Director, 2026-08-21)

Current behavior, which the Director objects to: a pathogen enters at fine
column 0, marches right at 2 fine tiles/tick, and adheres at a **uniformly
random target column** anywhere on the board, passing straight through
everything in between. So infections appear at arbitrary depth with no
relationship to where the immune cells are.

Wanted instead: pathogens **push a battlefront**. They advance until they
meet resistance and largely stop there, so the infection has a *frontier*
that advances when they win ground and recedes when the immune cells clear
it. Slipping past one or two cells should be possible but occasional — the
Director's fiction for it is cracks and vessels — not the default.

Open sub-question the head session flagged, needs a Director call before
this is buildable: **which axis is the front?** Pathogens currently transit
along columns (lateral), but `GAME_DESIGN.md` §1's depth model and
`BoneMarrowManager`'s own row convention treat *rows* as depth, with immune
cells entering at the blood-adjacent deepest row. Those are orthogonal, and
that mismatch is arguably the root of the "flying across the board" feel.
See `docs/INTERFACE.md` open question 1, which has flagged this since
Sprint 1.

## Answered 2026-08-21 (Director)

- **Debris behavior** — blocks host-cell regeneration until cleared;
  macrophages clear it (efferocytosis); it also dissipates slowly on its
  own; dendritic cells can carry it to the lymph node to learn from it.
  Now written up in `GAME_DESIGN.md` §1c.
- **Lymph node arrival delay — partially answered.** The open question
  above asked what a dendritic cell samples and where. **Debris is the
  answer** (`GAME_DESIGN.md` §1c). Still open: the actual travel duration
  and how it is shown on screen.
- **Round-1 economy, grid dimensions** — grid is settled by Map 01's
  layout (`GAME_DESIGN.md` §1a): 100×40 host cells, three lateral bands.
  The "24–40 coarse columns × 5 rows" working figure above is retired.

## New, opened 2026-08-21

- **Debris vs. sampling competition.** A macrophage clearing debris
  removes what a dendritic cell would have sampled, so tissue recovery and
  adaptive learning compete for the same resource. Whether that tension
  stays sharp or gets softened (instant sampling vs. slow clearance) is a
  balance question for whenever adaptive immunity is built. Flagged
  because it is a genuinely interesting design pressure, not a problem:
  a perfectly clean defence learns nothing.
- **Host-cell regeneration rate.** Regeneration now has a blocker (debris)
  but no rate. Needed before §6 tissue recovery is buildable.
- **Debris dissipation rate.** "Slowly" needs a number — slow enough that
  macrophage clearance is clearly the better answer.

## Flagged for later, opened 2026-08-21 (Director)

- **"Don't eat me" signals as the clearance/sampling tuning lever.**
  Apoptotic cells display signals that suppress phagocytic clearance.
  Mechanically this is the natural knob on the macrophage-clearance vs.
  DC-sampling ratio (`GAME_DESIGN.md` §1c): debris that resists being eaten
  persists longer, biasing its eventual fate toward sampling rather than
  silent disposal. Two obvious future uses — a player-side upgrade, and a
  pathogen trait (a pathogen inducing strong "don't eat me" signalling
  would clog tissue with debris nobody can clear). **Explicitly flagged for
  later by the Director; not scoped, not costed.**
- **Macrophage presentation efficiency vs. DC.** Macrophages can sample and
  present debris but inefficiently, so the player manages a *ratio* rather
  than choosing between unit types. The actual efficiency gap is a number
  nobody has picked, and it decides whether a macrophage-only defence
  learns slowly or effectively not at all.
- **Passive lymphatic drainage rate.** Debris drains to the lymph node on
  its own and is silently deleted there by resident macrophages — no
  knowledge gained. The drainage rate therefore sets how much antigen is
  *lost* to inaction, which is the pressure that makes deliberate shuttling
  worth paying for. Needs a number, and needs to be visible enough that a
  player understands why their knowledge is not accruing.

## Opened by Sprint 4 (2026-08-21)

- **Cytokine sensing is much weaker at Map 01 scale.** Measured, not
  suspected: on the 30×5 board sensing drove unit-to-infection distance to
  0.20/0.00/0.00 while OFF sat at ~3; on 100×40 it goes 45.29/40.42/37.38
  while OFF sits flat at ~47. The mechanism works — ON closes steadily,
  OFF does not — but it no longer converges. Cause: `CytokineField` is
  `strength / (1 + distance)` with no cutoff, which is a steep gradient at
  3 cells and nearly flat at 47. Sprint 1 called this mechanic "should feel
  transformative"; at map scale it currently isn't. Candidate fixes (all
  tuning, none applied): steeper falloff (1/r²), a finite radius with a
  stronger local gradient, or a higher `Chemotaxis.GradientSharpness`.
  **Deliberately not tuned** — the Director's standing instruction is
  mechanics first.
- **Frame cost is vsync-capped, so unmeasured.** 4,000 cells report 8.35
  ms/frame, which is exactly the 120 Hz refresh interval. True cost is at
  most that; actual headroom is unknown. Re-measure with vsync disabled
  before trusting it, especially before adding host-cell state rendering in
  Sprint 5.
- **Base-band layout is crowded.** Bone marrow slots, the lymph node
  placeholder, and the HUD all occupy the same corner and overprint each
  other. A dimming panel behind the HUD makes it readable, but the marrow
  strip's own labels still collide with it. Needs a real layout pass —
  plausibly the first genuine job for a dispatched Design agent, which this
  project has never used.
- **Nothing reaches the base yet in a short session.** With no towers
  placed, tissue crossing takes ~70s+ at a 1s step interval and 0.7
  toward-base weight, so a 60s observation showed 0 reached base despite 12
  pathogens in tissue. Expected, not a bug — but it means the endzone
  counter needs a longer sitting to demonstrate, and it is worth checking
  whether the pacing is right once the Director plays it.

## Decided 2026-08-21 (Director), and what they open

- **ATP income: a lump sum on starting a round, plus per-pathogen-kill
  income.** Interim ("for now"), see `GAME_DESIGN.md` §5b. Supersedes the
  round-1 economy question above only in part — unit *prices* are still
  unset.
- **A round loop is now needed, and is the blocker under the above.** The
  game runs as one continuous session with no waves or round boundaries, so
  "starting a round" has nothing to attach to. Director has called it out
  as needed soon. Until it exists, round-start ATP can only be a one-off
  grant at session start. **This is the most likely candidate for Sprint 6
  to absorb alongside the buying tab.**
- **Knowledge is earned by DC:lymphocyte encounters, not a timer**
  (`GAME_DESIGN.md` §5a). This answers the long-open "lymph node arrival
  delay" question above: the delay is not a number to pick, it is however
  long the DC's walk takes. Opens instead: cargo capacity, per-encounter
  probability, increment size, how many T/B cells populate the node and
  where they come from, and whether a spent DC dies or returns empty.
- **The lymph node becomes a second search arena.** DC-finds-lymphocyte is
  the same random-walk-and-collide dynamic as tissue, so node crowding
  becomes a real variable — a sparse node learns slowly however much
  antigen arrives. Worth watching for whether that is interesting or just
  another thing to wait on.

## Opened by the barcode design (2026-08-21)

`GAME_DESIGN.md` §5c fixes barcode length at 8 bits. Still unchosen, all
Sprint 7 or later:

- **Match rule.** Exact 8-bit match is **1 in 256 per pairing**, which
  combined with pairing downtime could make learning glacial. A Hamming
  threshold (≥6 of 8, say) is the dial to reach for before changing barcode
  length. Needs a decision informed by how many T cells are in the node and
  how fast DCs cycle.
- **Pairing duration** ("a few turns") — the cost of a mismatch.
- **Knowledge increment** per successful match, and how it maps onto §5's
  threshold ladder.
- **Helper T cell lifespan**, which sets the barcode turnover rate. This is
  the safety valve that stops a player being permanently unable to match a
  pathogen, so it needs to be short enough to matter.
- **T cell population in the node**, and whether the helper T progenitor
  shares the bone marrow's slot budget or has its own.
- **The second cytokine's range and decay.** It is a different signal from
  the infected-tissue cytokine and needs its own field; note the existing
  field is `strength / (1 + distance)` with no cutoff, which was measured
  as too flat at large scale (see the Sprint 4 entry above).
- **Whether a spent DC dies or returns empty** (carried over from §5a).

## Opened by Sprint 5 (2026-08-28)

- **Viral spread is a one-shot chain, not a front.** `PathogenAgent.hasSpread`
  means each infected cell infects exactly one neighbour, ever, so an
  infection random-walks through tissue as a snake rather than spreading
  outward as a blob. The firebreak still emerges and `CombatVerification`
  already called this "chains across generations," so it may be intended —
  but whoever tunes viral behaviour should consciously decide whether a
  real front is wanted (options: allow multiple simultaneous spreads per
  cell, or drop `hasSpread` and rate-limit differently). Not a bug, not
  scoped.
- **A 1-cell-thick dead gap is hoppable.** The firebreak is emergent: a
  spread event can drop a transient free virus particle *on* a single dead
  cell, and it can then step to the healthy cell on the far side before
  its `VirusFreeSurvivalSeconds` (6s) timer kills it. Two or more dead
  cells, or a full-lane band, is a hard wall. Consistent with
  `GAME_DESIGN.md` §1a's "slipping past one or two cells is allowed and
  occasional," so probably fine — recorded so it isn't mistaken for a bug
  later.
- **Every Sprint 5 number is an unvalidated default.** `TissueTuning`
  (`HostCellMaxHealth` 10, `HostRegenerationSeconds` 20,
  `DebrisSelfDissipationSeconds` 60), the four new `InvasionTuning`
  class-advance knobs (`VirusFreeSurvivalSeconds` 6,
  `IntracellularEntryChance` 0.5, `IntracellularResidenceSeconds` 12,
  `LargeBacteriumHostDamagePerStep` 2.5), and the macrophage's
  `EfferocytosisDebrisPerTick` 0.05. All mutable statics/fields grouped
  for a tuning pass. Mechanics-first per the Director's standing
  instruction — flagged, not touched.
- **The intracellular-bacterium lysis exit is invented.** `GAME_DESIGN.md`
  §1b step 4 says an intracellular bacterium is "hidden when in" but does
  not say *how* it leaves a cell. Sprint 5 gave it a residence timer
  (`IntracellularResidenceSeconds`) after which it lyses out, killing the
  cell. If the Director wants a different exit condition (e.g. only on
  being attacked, or never — it just stays until the cell is cleared),
  this is the knob.
- **Efferocytosis vs. antigen-sampling competition is now half-real.**
  Macrophages clear debris (this sprint). The other half — a dendritic
  cell sampling that same debris for knowledge (`GAME_DESIGN.md` §1c) — is
  Sprint 7. When it lands, the "clearing removes what a DC would have
  sampled" tension (already flagged under "New, opened 2026-08-21") gets
  its real numbers: `EfferocytosisDebrisPerTick` vs. DC sample rate.

## Sprint 6 planning notes (Director, 2026-08-28)

The virus + intracellular-bacterium rework (`GAME_DESIGN.md` §4b) is
**Sprint 6** — it jumped ahead of the ATP economy and the DC shuttle after
the Sprint 5 playtest. Remaining queue, order not finally fixed: ATP
economy + round loop, and the DC shuttle (§5a — the Director's most-wanted).

Deferred out of Sprint 6, needed eventually:

- **Dedicated stress-sensor units — γδ T cell, CTL, NK-like.** §4b's
  contact stress-sense roll is *low* for innate cells (all Sprint 6 ships).
  These units get a *high* roll — reliable recognition of an intracellular
  infection — and are the concrete bridge from innate to adaptive. The γδ T
  cell is already sketched in §4 (tissue-resident, no classical priming).
  Not costed, not scheduled. Sprint 6 leaves the per-unit-kind stress-sense
  field on `UnitProfile` so these slot in without a data-model change.
- **A patrol movement pattern for stress-sensor cells** (Director's note).
  Distinct from the §7/§9 search-ladder chemotaxis — a stress sensor is not
  chasing a gradient, it is walking a beat and checking cells by contact.
  Ships with the units above.
- **Macrophage homing on debris (efferocytosis chemotaxis).** Sprint 5's
  efferocytosis is opportunistic — a macrophage clears debris it happens to
  stand on. The Director wants macrophages to *sense and move toward*
  debris ("find-me" signalling). Good fit for a later combat-feel pass;
  explicitly **not** required by Sprint 6. Note it interacts with the
  loud/quiet death axis: a necrotic (loud) death should pull harder than a
  quiet one.

Partly addressed by Sprint 6:

- **~~Viral spread is a one-shot chain, not a front~~** — §4b adds
  *budding* as a second per-species spread mode (a growing disk), alongside
  the chain. The chain stays for non-budding species. Spontaneous burn-out
  also added.

## Opened / updated by Sprint 6 (2026-08-28) — the §4b rework shipped

- **The innate stress-sense chance is the dial the game turns on.**
  `StressSenseChancePerTick` (macrophage 0.03, neutrophil 0.02) decides
  whether an established intracellular infection is "a problem you chip at"
  or "a wall you can't get past." Too high and a macrophage line
  trivialises intracellular infection before the stress sensors exist; too
  low and it reads as "my units do nothing." First real target for a
  tuning pass, and it wants the Director's playtest specifically.
- **`VirusBuddingSpeciesChance` is a placeholder for a species roster.**
  Budding vs. contact-chain is currently a per-spawn coin flip, so a
  budding infection's established children independently re-roll (some
  snake). When a pathogen-species system lands (needed anyway for a real
  enemy roster, `GAME_DESIGN.md` TBD list) this becomes a fixed per-species
  trait, and so does "buds / burns out / drains at rate X".
- **~~Viral spread is a one-shot chain, not a front~~ — partly addressed.**
  §4b's *budding* species is a growing disk (repeated emission, no
  `hasSpread`); the *chain* species still snakes. Both are now real. The
  open part: whether the chain species should exist at all, or whether all
  viruses should bud, is a species-design question for later.
- **Dedicated stress-sensor units (γδ T / CTL / NK) + their patrol
  pattern** — still deferred (see the Sprint 6 planning notes above). §4b
  ships only the low innate roll; these are the high roll, and the bridge
  to adaptive. The `StressSenseChancePerTick` field is already on
  `UnitProfile` so they slot in without a data-model change.
- **Macrophage homing on debris (efferocytosis chemotaxis)** — still
  flagged, still not scoped. Sprint 6 didn't touch it. Note it now also
  interacts with the loud/quiet death axis: a necrotic (stress-sense or
  burn-out) death should pull harder than a quiet one.
- **"Loud" is only a flash right now.** §4b says a loud necrotic kill
  broadcasts a strong DAMP that recruits more innate cells and feeds
  fibrosis (§6). Neither recruitment nor fibrosis exists, so a stress-sense
  kill and a burn-out are "loud" only in the visual. The hooks are
  commented in `SearchUnit.TryStressSenseAt` / `PathogenAgent.BurnOut`.

## Opened / updated by Sprint 7 (2026-08-28) — the economy + round framework shipped

The framework is in; the balance is not attempted. What a real economy /
difficulty pass needs, none scoped:

- **All of `EconomyTuning`.** Tower prices, the round-start lump, per-kill
  ATP, starting ATP, the life pool size, regen cadence, and the batch-size
  curve (`BatchSizeBase` + linear growth). The Director's playtest of the
  loop is the input.
- **Round batch composition.** Right now round N is just "N pathogens,
  linearly bigger" with the normal class weights. A real curve wants
  per-round class mixes, harder pathogens introduced over time, and
  probably milestone / boss rounds. Depends on a pathogen-species roster
  (also needed for §4b's budding-vs-chain trait — see the Sprint 6 note).
- **`GAME_DESIGN.md` §2a's "round 1 is buy-then-observe" risk.** The buy
  phase is now real, but round 1 still has no in-round player action once
  you press Start. §2a's suggested fix (a manually placed cytokine signal
  or similar) is unbuilt.
- **Emergency granulopoiesis (§6c).** The acute breach punishment — a
  forced surge of immature neutrophils, bone-marrow capacity consumed for
  several rounds, an ATP income penalty. Deferred with its numbers; the
  life pool is wired without it, so a breach is currently just the
  counter.
- **Bone-marrow slot expansion (§2a).** Slots are fixed at 5 and free.
  §2a wants a starting count + an ATP cost curve for buying more — the
  game's primary economic constraint, per that section.
- **Tower upgrades with ATP.** The §6d/§5c upgrade hooks (bump a tower's
  kill count, reduce degranulation damage, the helper-T barcode line) have
  no purchase path — there is no upgrade system, only the framework a
  future one would spend from.
- **A run restart.** `RoundController` has no reset — `Defeat` is
  terminal, and its breach baseline is snapshotted in `Initialize`. A
  "play again" needs a fresh controller (and `InvasionTally.Reset()`).
- **`EconomyHooks.PayForKill` as an instance path** if the game ever runs
  two boards / two wallets at once (currently a process-global static).

## Opened / updated by Sprint 8 (2026-08-29) — the DC shuttle + barcode shipped

The shuttle loop and the 8-bit barcode are built and harness-verified.
What's flagged, none scoped:

- **§5's threshold ladder — the whole point of the knowledge number.**
  Sprint 8 wires the % and shows it; it unlocks nothing. Next: MHC-I
  precise kill (~10%), neutralisation / reduced adhesion (~20%), recall
  speed (~30%), weak opsonisation (~45%), complement (~60%), secretory
  IgA at depth 0 (~70%), specific sensing / the search-problem capstone
  (~90%). This is the natural next sprint.
- **All of `AdaptiveTuning`.** Match threshold (Hamming 2), knowledge per
  match, per-class antigens, cargo capacity, debris-sample bite, pairing
  time, lymphocyte lifespan, node field strengths, DC/helper-T emission
  cadence and caps. The Director's playtest of the shuttle is the input —
  especially whether the match rate (≈14.5% per pairing) plus the walk
  times makes knowledge accrue at a watchable rate or a glacial one.
- **A real pathogen-species roster.** `PathogenClass` (3 values) is the
  species key; each has one fixed antigen. A roster makes knowledge key
  off species id, each species roll its own antigen (and carry its
  budding-vs-chain trait, §4b — same dependency the Sprint 6/7 notes
  flag). Mutation's "discrete step-change discount" to a species'
  knowledge (§5) has nowhere to attach until then.
- **B cells.** §5c is helper-T only; B cells (antibody, neutralisation,
  the §5 ladder's antibody-driven rungs) are unbuilt.
- **Passive lymphatic drainage as a knowledge sink (§1c).** Only the
  DC-shuttle debris fate is built. Unsampled debris still just
  self-dissipates; there's no "drains to the node, deleted by resident
  macrophages, nothing learned" path — which §1c says is what makes
  deliberate shuttling worth paying for.
- **~~DC homing on debris~~ / macrophage homing on debris ("find-me"
  signalling).** **DC patrol got Sprint 10's lane-repulsion instead** —
  DCs spread across the lanes rather than chasing debris, which covers
  the "DCs don't get around" concern without a gradient. **Macrophage**
  debris homing (efferocytosis chemotaxis) is still open — Sprint 5's
  efferocytosis is opportunistic (a macrophage clears debris it happens
  to stand on); the Director wants macrophages to sense and move toward
  it, and a necrotic/loud death should pull harder than a quiet one.
- **The adaptive arena keeps ticking during the buy phase and Defeat.**
  ~~`AdaptiveDirector.Update` doesn't gate on `RoundController.Phase`.~~
  **Fixed in Sprint 9** — it gates on `RoundClock.Frozen` now, along with
  everything else.
  Cosmetic; a real freeze on GAME OVER would gate it.
- **`AdaptiveDirector` runs its own `Clock`,** not aligned to the tissue
  board's `Time.time`. Fine for now (lifespan / pairing only need it
  internally consistent); a feature needing both clocks in lockstep would
  have to thread one through.
- **The "don't eat me" signal / clearance-vs-sampling ratio knob** (§1c,
  already flagged) now has a concrete second consumer: a DC sampling a
  pile also clears a bite of it, so `DcDebrisSamplePerBite` vs.
  `EfferocytosisDebrisPerTick` is the real tension to tune once balance
  starts.

## Opened / updated by Sprint 9 (2026-08-29) — the round model was reworked

Buy-phase freeze, persistent battlefield, and food-item delivery are in.
What's flagged, none scoped:

- **A real difficulty curve.** Sprint 9 just doubled the batch and adhesion
  placeholders and added a per-class mix (`RoundScript`). A real curve
  wants milestone / boss rounds, harder pathogen behaviours introduced
  over time, and pacing tuned against the persistent-army economy. Still
  depends on a pathogen-species roster.
- **The economy vs. a persistent army.** `RoundStartLumpSum` /
  `AtpPerKill` are unchanged; with no per-round rebuild, ATP should
  accumulate faster. The Director wants to judge from a playtest before
  retuning — likely the lump sum drops or per-kill carries more of the
  weight.
- **`GutInterface`'s roll clock jumps on unfreeze.** The spawner passes
  `RoundClock.Time` (frozen-aware) but `GutInterface.Tick` compares
  `now - lastRollTime`, so every occupied wall position rolls once on the
  first unfrozen tick — a breach can fire in round-frame 1. One roll, not
  a flood; revisit if it reads badly. The clean fix is a per-position
  roll clock that also freezes.
- **A destructible food item.** Right now it's a pure vehicle — you can't
  interrupt a delivery. Making it attackable (shoot the bolus before it
  drops its cargo, or reduce the burst it delivers) is a plausible
  mechanic; `FoodItem*` tuning + the single-GameObject visual are where it
  attaches.
- **The buy phase freezes tissue healing and the adaptive shuttle too.**
  Intended, but a long buy phase genuinely pauses debris dissipation,
  regrowth, and DC travel. If that feels wrong, those could be exempted
  from the freeze (heal/learn between rounds) while combat stays frozen.
- **§2a's "round 1 is buy-then-observe" is softer but not solved.** A
  persistent field means the screen is never empty, but round 1 still has
  no in-round player action once you press Start.
- **`RoundClock` as an instance path** if the game ever runs two boards.
- **A run restart.** Still unbuilt — `Defeat` is terminal. Now there's
  `RoundController.DespawnAllFieldedUnits()` as one piece of the reset;
  it still needs a fresh `RoundController` (breach baseline) + `RoundClock.
  Reset()` + `InvasionTally.Reset()` + despawning loose pathogens.

## Opened / updated by Sprint 11 (2026-08-29) — the shop + ladder framework

The shop, per-tower upgrades, and the knowledge ladder are on screen but
drive nothing. Each purchase's real mechanic (design in GAME_DESIGN.md
§1d / §5 / §6b):

- **Barrier: mucus turnover (§6b).** Raise the shed rate — return a
  fraction of gut-wall residents to the lumen each round to be excreted.
  Categorically "flushing not fighting"; sequences before secretory IgA.
- **Host: dsRNA sensor → immunogenic apoptosis.** An infected upgraded
  cell has a ~20% chance to self-destruct (cell + resident, clean), and
  releases a **DC-recruiting "eat this debris" cytokine** — a *third*
  cytokine field, distinct from the recruitment and co-localisation
  signals. This is the piece that most needs a new field. Other sensor
  variants (dsDNA/LPS/flagellin) follow.
- **Host: reduced viral entry / bacterial resistance.** Per-cell (or
  global-while-owned) scalars on `VirusEntryChancePerTick` /
  `LargeBacteriumHostDamagePerStep`.
- **Crypts.** Placeable; faster regrowth in a radius — the spatial
  version of Sprint 11's neighbour-regrowth. Ties to §6's crypt model.
- **Progenitor upgrades (§6d).** The wiring exists (`UnitLifecycleTuning`
  is per-tower mutable, a `SearchUnit` holds a live ref). Sprint 11's
  `UpgradeTower` just needs to actually write a field: bump `KillLimit`,
  cut `DegranulationBurstMultiplier`, raise `StressSenseChancePerTick`,
  etc. — one write per upgrade kind. Probably wants distinct upgrade
  *kinds* per slot rather than one opaque level.

- **The §5 knowledge-ladder capabilities.** All six are unbuilt:
  - **CTL (~10%)** — a new unit; the quiet precise-kill path
    (`TissueGrid.ReleaseIntracellular` is reserved for exactly this).
  - **Neutralizing antibodies (~20%)** — an adhesion multiplier for a
    known species; cheapest to build.
  - **Memory T cells (~30%)** — on re-encounter, spawn a CTL burst; needs
    the CTL unit + a "seen this species before" flag.
  - **Fc receptor (~45%)** — antibody entities that stick to innate
    cells / opsonise pathogens.
  - **Complement (~60%)** — passive damage tick to an antibody-coated
    pathogen, no cell needed.
  - **Secretory IgA (~70%)** — antibody acting in the lumen before
    adhesion; the only lumen-side capability.
  - The **~90% capstone** (antibody-coated pathogens as chemotactic
    beacons) is what Fc receptor grows into.

- **Shop prices vs. the persistent-army economy** (still the open Sprint 9
  question). `ShopTuning` prices are blind placeholders.
- **`ShopLedger` has no round-boundary / restart handling** — it just
  persists for the run (correct for now).

## Opened / updated by Sprint 12 (2026-08-29)

- **Cytokine sensing is on by default; the *upgrade* is buyable** (a real
  shop effect via `Chemotaxis.SensingUpgradeLevel`). Rung-1 (pure random
  walk) is now only reachable via the `C` debug toggle. If the toggle is
  a player footgun, hide it behind a debug flag.
- **The sensing upgrade is player-wide (one global static), not
  per-tower.** If per-tower cytokine sensing is ever wanted it moves onto
  `UnitLifecycleTuning` like the §6d numbers.
- **~~DC patrol wasn't spreading / sweeping~~ — fixed Sprint 12, then
  Sprint 14.** Sprint 12 made the lane-repulsion + sweep fine-grained;
  Sprint 14 made them run the DC's *whole* tissue life (see next bullet).
  `DcLaneRepelStrength` / `DcPatrolSweepBias` / `DcFineTilesPerTick` still
  want a playtest tuning pass now that the pacing is actually visible.
- **~~DCs still spend little time patrolling~~ — fixed Sprint 14.** Was:
  in a dense round a DC sampled within ~2 ticks and spent the rest of its
  life in the travel/node/return states (no pace, no repulsion). Sprint
  14 collapsed the shuttle to two states so pacing *is* the DC's life.
  The "cargo capacity > 1" idea is no longer needed for legibility, but
  is still open as a balance lever if a DC should carry more per trip.

## Opened / updated by Sprint 13 (2026-08-29) — the sprite pass shipped

Procedural shape sprites replaced the flat quad for every entity. What's
left / flagged (from `docs/SPRITE_DESIGN.md` §6 and the implementation):

- **Visual QA is the Director's.** Nothing headless covers rendering.
  Whether the four host states read apart, agents are legible at ~14 px,
  the flash shapes are distinct, and the palette nudges landed -- all a
  screenshot check. `SpriteShapes.cs` came from a dispatched agent,
  "compiles + launches clean" but unseen.
- **`SPRITE_DESIGN.md` §6 open questions the Director hasn't ruled on:**
  exact per-cell mottle amount (shipped ±3%), the flash timing values
  (shipped the agent's suggestions), whether a filled marrow slot should
  draw the *placed unit's* shape (not done -- slot just recolours),
  whether the free-virion facet hint / other interior details are worth
  adding.
- **`SpriteShapes.Prewarm()` is not called** -- generation happens lazily
  (macrophage/neutrophil in `Awake`, the rest on first spawn of each
  kind), so there's a tiny first-of-kind hitch. Call `Prewarm()` in
  bootstrap if that reads badly.
- **`DegranulationFlash.ShapeFor` matches on burst colour** rather than a
  `Shape` enum -- fine while the five colours are far apart, brittle if a
  sixth event lands near one.
- ~~**A real buy UI** (uGUI or UI Toolkit).~~ **DONE — Sprint 16.** UI
  Toolkit, built from code; no uGUI package was needed. One
  `PanelSettings` asset ships (`docs/UI_DESIGN.md`, `ENGINE_STATUS.md`).
- **Authored art / an asset pipeline** -- deferred; the procedural
  approach is the fit until a real artist joins (`SPRITE_DESIGN.md` §4).

## Opened / updated by Sprint 14 (2026-08-30) — the DC-pacing rework shipped

The dendritic-cell shuttle collapsed from four states to two so a DC
paces the tissue band its whole tissue life (both the oscillation and the
lane-repulsion used to be confined to a patrol state it rarely occupied).

- **Playtest the pacing.** Harness numbers are strong (co-lane 16 vs.
  167, spread 15.4 vs. 4.1, swept span 6..18 vs. 10..12) but nobody has
  watched DCs pace a live round. If a full base↔lumen lap is still too
  slow or too fast to read, `DcFineTilesPerTick` (3) and
  `DcPatrolSweepBias` (1.8) are the dials.
- **A loaded DC still paces on its way to the node** rather than
  beelining — it just pins its heading toward the base. If antigen
  delivery now feels too leisurely, a `HasCargo` DC could take a larger
  step or a straighter path without bringing back a whole state.
- **`EnterNode` fires on reaching the `Base` band, not a node mouth.**
  With the travel state gone there is no explicit "walk to the node
  entrance" — the tween still slides across the gap so it reads, but if
  the node should have a spatial approach that is a new mechanic.
- **`DcAxisWalkBiasSharpness` is gone.** If a future stress-sensor unit
  wants an axis-frame biased walk toward a fixed end, it needs its own
  tunable — don't assume this one still exists.

## Opened / updated by Sprint 15 (2026-08-30) — the compartment visual pass shipped

The lumen, base, lymph-node interior and bone-marrow interior got real
looks; the base + lumen bands left the per-cell `SpriteRenderer` grid.
Spec: `docs/COMPARTMENT_DESIGN.md`. What's left / flagged:

- **Visual QA is the Director's.** Nothing headless covers rendering. The
  lumen reading as a flowing channel (not tinted cells), the base reading
  as blood with the marrow + node seated *in* it, the peristalsis not
  strobing when the speed-up control is run up, the co-localisation haze
  actually tracking the T-cell cluster, and every RGB choice in
  `COMPARTMENT_DESIGN.md §2` — all a screenshot / playtest check.
- **~~Nothing shows a base breach~~ — a first pass shipped.** A red
  `EffeBloom` flash expands at the arrival lane on
  `PathogenAgent.OnReachedBase`. `GAME_DESIGN.md §6c` still wants the
  *life-loss itself* to bite (the deferred emergency-granulopoiesis
  mechanic) — the flash makes the moment legible, not consequential.
- **Food-bolus channel wake — deferred.** The Director asked for a subtle
  wake as the contaminated bolus transits the lumen (deflect nearby flow
  motes / drag a short wake). Not built: it needs `LumenChannelRenderer`
  to hold a reference to the food `GameObject` (spawned by
  `PathogenSpawner`) for a barely-visible effect. Revisit if the bolus
  reads as disconnected from the channel.
- **Co-localisation haze is one blob, not a 3×3 grid.** It tracks the
  field centroid and pulses alpha with the peak, which shows *where* and
  *how much* but not the gradient's *shape*. `COMPARTMENT_DESIGN.md §7 Q3`
  offered a 3×3 tint grid as the richer option — swap in if one blob
  doesn't sell "the DC climbs the gradient."
- ~~**Selected-slot highlight**~~ **DONE, Sprint 16** -- a KnowledgeRing
  rim renderer per slot, breathing on the selected one. Was: — still just a
  note (`COMPARTMENT_DESIGN.md §2.4`): a `bool selected` on the marrow
  slot that rims the `SlotNiche`. Build it with the UI.
- **Peristalsis is whole-channel, not a travelling band.** Cheaper and
  reads fine at 25×10; `COMPARTMENT_DESIGN.md §7 Q4` notes a per-lane
  phase offset as the more organic option if wanted.
- **The compartment renderers assume a roughly horizontal threat axis**
  for the wall-side / flip logic (they derive direction from the axis
  frame but the mucus-strip and plasma-gradient flips are left/right).
  A vertical-threat-axis map would need the strip orientation generalised
  — same latent assumption `GutInterfaceRenderer` already carries.
- **`BoardRenderer`'s `baseColors` / `isHostGround` arrays are still
  full-size** and filled for every cell in `Bind`, including the now
  render-less base/lumen cells. Cheap (one-time), left in place so a
  future map that puts host cells in another band still works.

## Opened / updated by Sprint 16 (2026-09-04) — the UI pass shipped

The front end is UI Toolkit, built from code. `docs/UI_DESIGN.md` is the
spec; `docs/UI_STYLE_GUIDE.md` is what shipped.

- **The upgrade rows are still placeholders.** Buying spends ATP and bumps
  a level and the simulation does not change (`GAME_DESIGN.md` §6d). Every
  row names the field it will write (`ProgenitorUpgradeCatalog.FieldLabel`,
  visible in the debug readout) — **the wiring sprint is one line per
  row.** This is now the biggest gap between what the UI promises and what
  the game does, and it should be the next thing done.
- **`FineTilesPerTick` must move onto `UnitLifecycleTuning`** before the
  neutrophil "Rapid chemokinesis" row can be wired — it lives on the
  shared `UnitProfile` today, so writing it would speed up every tower of
  that kind. Additive and mechanical (`FromProfile` / `CopyFrom` /
  `SearchUnit`'s read).
- **Adaptive upgrades are global-per-kind.** The DC and helper-T rows cite
  `AdaptiveTuning` statics, so wiring them affects every tower of that
  kind, not the upgraded niche. Accepted for now (the Director's call);
  the alternative is per-tower fields on the adaptive `Slot.Tuning` read
  by `AdaptiveDirector` per agent.
- **The fourth row per kind is unbuilt.** `UI_DESIGN.md` §5 lists a
  candidate fourth for each; three shipped. Macrophage "Inflammasome
  priming" is deliberately *not* one of them — it would buy away the weak
  innate stress-sense roll the adaptive bridge depends on.
- **Tuning the live-buy economy.** Income is now spendable inside the
  round it is earned in (`GAME_DESIGN.md` §5d). If rounds start feeling
  trivially recoverable, look here before touching `AtpPerKill`.
- **No run restart, still.** `GAME OVER` is a terminal state with no
  button on it. The HUD is the natural place for one now that there is a
  HUD.
- **UI has no automated coverage beyond "it built".** `BootstrapSmoke`
  proves no view class throws while constructing. Nothing checks that the
  floating panel lands on screen, that the click-away doesn't eat a
  purchase, or that the shop is reachable during a round. If UI keeps
  growing, a play-mode test harness becomes worth the setup.
- **The click-away rule leans on frame ordering.** `UiController` clears
  the selection on a click that is neither on a panel nor on a slot,
  telling the two apart with `BoneMarrowManager.LastSelectionFrame`
  (OnMouseDown runs before Update). Correct today; fragile if input
  handling is ever moved to the new Input System or a fixed-step path.
- **World labels are screen-space elements pinned per frame.** Fine at two
  labels; if compartment annotation grows, batch the projection.

## Triaged from the Sprint 16 playtest (Director, 2026-09-04)

The buy panels and the upgrade framework landed well. Two items:

- **DC motion is super jittery.** Diagnosed, not yet fixed — there are two
  separate causes and only one is a bug:
  1. **The tween is desynced from the tick (the bug).**
     `DendriticCell.Update` free-runs `tweenTimer`, seeded to a *random*
     phase at spawn (`Random.Range(0, TickIntervalSeconds)`) and never
     re-aligned. `SimulationTick` sets `tweenStart` to wherever the cell
     currently is and `tweenEnd` to the new tile, but `t` carries on from
     whatever the timer happens to hold — so if the timer is near the end
     of its cycle the cell snaps almost the whole way instantly, then
     crawls, every single tick. Fix is `tweenTimer = 0f` in
     `SimulationTick` (the random seed can stay — it belongs on the *tick*
     phase, not the tween phase, and `AdaptiveDirector` already staggers
     ticks). `Lymphocyte` has the identical code and the identical bug;
     it is just less visible inside the node.
  2. **The patrol walk genuinely zigzags (a design choice, not a bug).**
     `RepelledPatrolStep` takes `DcFineTilesPerTick` (3) independent
     weighted-random von Neumann steps per tick; the cross-axis component
     is close to a coin flip unless the lane-repulsion gradient is strong,
     so the cell wobbles laterally even while net-pacing. If (1) alone
     doesn't settle it, the options are directional persistence (weight
     the previous step's direction), fewer-but-longer steps, or smoothing
     the *rendered* position without touching the walk.
- **Cartoonify the base band and the lumen** — the next visual pass. The
  vessel should read as appealing rather than clinical, and the lumen
  should be **velvety, with villi**, instead of the current brown chyme
  field. The contaminated food boluses stay deliberately poo-ey, so the
  lumen getting *less* so is what buys the contrast that makes an incoming
  round read at a glance. Touches `LumenChannelRenderer`,
  `BaseCompartmentRenderer`, and `SpriteShapes` (`ChymeField`,
  `MucusBand`, `PlasmaField`, `VesselWallBar`, plus new villi shapes);
  `COMPARTMENT_DESIGN.md` is the spec to revise.

## Opened / updated by Sprint 17 (2026-09-04) — the cartoon pass + the first agentic playtest

- ~~**DC jitter**~~ **FIXED** (tween/tick desync). **But the lateral
  wander remains** and is the open design question: `RepelledPatrolStep`
  takes `DcFineTilesPerTick` (3) independent weighted-random von Neumann
  steps per tick, so a DC visibly wobbles sideways while pacing. Options
  if the Director wants it calmer: directional persistence (weight the
  previous step), fewer-but-longer steps, or smoothing only the rendered
  position while leaving the walk alone. Deliberately not chosen yet —
  needs eyes on the un-snapped motion first.
- **`Lymphocyte` had the same tween bug and the same fix**, but nobody has
  looked at the node closely since. Worth a glance during the next
  playtest: node motion should be smoother now too.
- **The vessel-wall cells sit very close to the tissue palette.** They
  read as a distinct wall when magnified, but at board scale a column of
  pink rounded cells abuts a grid of pink rounded cells. If it reads as
  mush on a real screen, push the wall warmer or add a thin dark seam
  between wall and tissue.
- **Erythrocytes are small and dim at board scale.** The biconcave dish is
  right in the sprite dump; on the board they are ~8 px dots. Either scale
  them up slightly or accept that they are texture rather than objects.
- **`SpriteShapes.VesselWallBar` is now unused** — kept deliberately (a
  future map may want a smooth vessel edge), but it is dead weight if that
  never happens.
- **Agentic playtesting: worth repeating, cost unknown.** The first run
  (`docs/AGENT_PLAYTEST_01.md`) spent most of its session on input that
  never landed; the recipe is now in `AGENT_HANDBOOK.md`. Open items for
  the next run: **(a)** measure whether it is efficient with the input
  problem removed; **(b)** run it on a quiet desktop — `runInBackground`
  is off, so a defocused game is a paused game and concurrent windowed
  work breaks the test; **(c)** consider whether the build should expose
  keyboard shortcuts for the actions a playtest most needs (start round,
  place a specific kind, open the shop), gated out of release — the agent
  suggested this and it would make a play-test agent dramatically cheaper
  than coordinate-clicking.
- **Nothing verifies the UI beyond "it built".** Still true after Sprint
  16 and 17: `BootstrapSmoke` proves no view class throws while
  constructing. The interactive buy-chain check done by hand this sprint
  (click slot → picker → BUY → upgrade panel, ATP 100→60) is exactly the
  kind of thing a scripted play-mode test could assert if UI keeps
  growing.

## Opened / updated by Sprint 18 (2026-10-13) — upgrades live

- **~~The upgrade rows are still placeholders~~ — wired, Sprint 18.**
  Adaptive rows went per-tower rather than global-per-kind (cheap via
  `AdaptiveUnitTuning`), which closes the Sprint 16 "adaptive upgrades
  are global-per-kind" note.
- **Bolus motion (Director, 2026-10-13: "we'll fix its motion next").**
  The likely Sprint 19. The look is fine for now; it's the movement. Ask
  the Director what reads wrong about it before guessing.
- **Leukocyte rolling and extravasation, made visible (Director,
  2026-10-13).** New cells would arrive *with the blood*, roll along the
  vessel wall (selectin tethering), arrest, and squeeze through
  (diapedesis) into tissue, instead of appearing at a random lane on the
  tissue base edge (`BoneMarrowManager.Emit`, `AdaptiveDirector.EmitDendriticCell`).
  `GAME_DESIGN.md` §2a already designs *where* they cross: the search
  ladder (random, then near inflammation, then tightly localised), which
  would make the cytokine-sensing upgrade visibly pay off at the vessel
  too. Open: does the rolling cost time (a real delay before a new cell
  fights, so it is balance as well as visuals), and is the emitted cell
  pooled as one object through both phases (it should be, per §8).
- **Lumen redraw from `docs/LUMEN_REFERENCE.md`.** Eight ranked
  proposals. Cheap and high-payoff: P1 (villus rim/core + brush-border
  halo, one texture), P2 (a darker back row of villi, needs a lumen
  sorting slot between chyme 0 and villi 1), P3 (goblet flecks).
  **Needs design calls:** P4 crypt sprite (real crypts sit at the wall,
  but §1d calls crypts "placeable"; the agent suggests snapping them to
  the wall with a regrowth radius into tissue), P6 Peyer's patch + M cells
  (a villus-free antigen-sampling landmark; ties to the DC loop), P7
  commensals in the outer mucus (readability risk against real
  bacteria). Two colour conventions are deliberately broken there (no
  blue venules, since blue is the macrophage; no yellow lacteals, since
  yellow is near the infected tint and the bolus).
- **The upgrade effects are mostly invisible.** Kill limits,
  presentations per cargo and match tolerance change numbers, not
  pixels. If the playtest says "did that do anything?", the fix is
  feedback (a brief tint or pulse on the niche's cells when an upgrade
  lands, or the effect line showing current → next value), not bigger
  numbers.
- **Upgrade numbers live in two places.** `ProgenitorUpgradeCatalog`'s
  `FieldLabel` text and `ProgenitorUpgrades`' consts. The labels are
  debug-only; if they drift it costs a confused debug readout, not a bug.
  Generate the label from the consts if that ever bites.

## Opened / updated by Sprint 19 (2026-10-13) — peristalsis + gut-wall anatomy

- **~~Bolus motion~~ — peristalsis, Sprint 19.** Watch for whether
  bursts now arriving in surge-driven clumps feel different at the wall.
  They can: three pathogens dropped in one push stick close together.
- **Leukocyte rolling and extravasation** — still queued (see the Sprint
  18 section). Now the natural next sprint.
- **Peyer's patch, refine:** DCs don't seek the follicle (an attractant
  would make the upgrade stronger and more legible); M cells as an
  *entry* route for some pathogens; local follicle lymphocytes and the
  IgA link. See GAME_DESIGN §1d.
- **Crypt placement is automatic** (a fixed spread along the wall). If
  the Director wants a choice, add a click-a-wall-lane placement mode.
- **No hover radius on crypts.** LUMEN_REFERENCE P4 suggests a faint ring
  on hover/selection; there's no selection for shop items yet.
- **LUMEN_REFERENCE P5 (capillary loops), P7 (commensals), P8 (mucus
  edge)** — not done. P7 needs a readability check against real
  bacteria first.
- **The shop's "real effect" dot now marks three rows** (sensing, crypt,
  M cells). The other four shop rows (mucus turnover, dsRNA sensor, viral
  entry, bacterial resistance) are still placeholders.

## Opened / updated by Sprint 20 (2026-10-14) — palette + looks

- **~~Pick a look~~ — Daylight chosen (2026-10-14); Classic retired Sprint 21.**
- **ART_DIRECTION #8 — DC antigen dot.** A child renderer tinted the
  colour of the pathogen whose antigen a DC carries. It shows *what* is
  being taught. In Daylight the loaded DC is only slightly lighter (the
  loaded sprite's shape carries the state), so this matters more there.
- **#9 — personality from motion**: an idle "breathing" scale on units,
  a jiggle on pathogens; also lane-tone rows.
- **#10 — UI re-check on the light board.** The dark glass panels are
  the BTD / KR norm and probably fine; the selection rim (`Accent`) on a
  light board needs a look.
- **Daylight bacterium ends look slightly faceted** at 3× magnification.
  Probably invisible at 20 px; check in the build.
- **Neutrophil trefoil nucleus can read as a face** at small sizes (the
  designer flagged it). Fine unless the Director says otherwise (D4 was
  "no faces").

## Opened / updated by Sprint 21 (2026-10-14) — cosmetic pass

- **The two bacterial classes look identical on the board** (the
  knowledge cards made it obvious: they tell them apart, the board can't).
  Give the intracellular bacterium its own silhouette or tint.
- **Medullary cords still fan a little like an arrow** at magnification.
  Check at board scale; if it reads as a direction cue, drop them to two
  or curve them.
- **Spec items not built:** the PvZ lane-tone rows, and a crypt
  regrowth-radius ring on hover. There is no selection for shop items yet.
- **Knowledge HUD can't be verified headlessly beyond its watcher.**
  Token flight, ribbons and the expanded card need the Director's eye (or
  a scripted play-mode test).
- **`docs/UI_DESIGN.md` §1/§2/§6 describe the Sprint 16 dark glass.**
  `COSMETIC_PASS_SPEC.md` and the UI_STYLE_GUIDE Sprint 21 section
  supersede them; fold them in if UI_DESIGN is revised again.

## Opened by the Sprint 21 playtest (Director, 2026-10-14)

- **Invasion rework (next).** Replace the orderly per-position
  colonisation stack with pathogens milling near a breach spot.
  Proximity-based ingress instead of lane-based; IgA trapping; spatial
  mucus sloughing; dead barrier cells that pass bacteria but block
  viruses. `GAME_DESIGN.md` §1b is marked "under revision".
  `SESSION_HANDOFF.md` has the plan: design first.
- **Add pathogens**, with distinct silhouettes (fold in the
  two-bacteria-look-alike fix).
- **Plan rounds**: a real progression in `RoundScript`.
- **Agent playtests for "broken strategies"**: classify each as a true
  biological strategy or a balance problem. **Approach: the headless
  strategy harness.** Full design is in `SESSION_HANDOFF.md` §2a: first
  extract a single `SimulationStep(dt)` shared by the game and the
  harness, then add seeded runs, strategy scripts plus a search player,
  and a CSV report.
- **Bone marrow second pass**: "technically correct" but not loved; match
  the node.

## Sprint 23 — queued from the roster research (2026-10-25)

The six research passes (`docs/research/`) surfaced more than the sprint
built. These are the ones with real evidence behind them, roughly in order
of how much they would add.

### Towers with a mechanic nothing else covers
- **ILC3 — epithelial resilience, and the best innate memory in the gut.**
  Dispensable at low pathogen load, *indispensable* at high load (Araujo
  2024) — a tower whose value scales with wave pressure, which is an
  unusual and good shape. Genuinely trained for months after one encounter
  (Serafini 2022), better evidenced than NK "memory".
- **Treg — two separable mechanics.** Suppression (lower the collateral
  coefficient) and *repair*, which is triggered by IL-18/IL-33 alarmins
  rather than TCR (Arpaia 2015). A tower powered by your own loud kills is
  a natural fibrosis counterweight.
- **Mast cell** — converts host-cell death signals into a tissue-wide
  state change in minutes.
- **Eosinophil** — only if parasites ship; kills larval stages, not
  adults, and carries real collateral.

### Upgrades
- **B cells → tertiary lymphoid organ** (the Director's idea). The player
  *matures a pre-seeded cryptopatch* rather than placing a follicle
  anywhere; saturates at ~4–6 follicles ≈ one Peyer's patch; and the
  drawback is cited, not invented — gut TLOs obstruct lymphatic outflow
  toward the node, so the follicle built to bypass the DC shuttle blocks
  it, and resists regression once mature.
- **Cytokine-induced memory-like NK** — a consumable priming ability with
  clinical-trial backing, species-agnostic and knowledge-free. An innate
  progression axis that does not borrow from the ladder.
- **Fc receptor (~45% rung) should be worth 2–10x, not 100x** — three
  small stacked effects on three axes (uptake rate, intracellular
  survival, oxidative burst), not one big multiplier.

### Corrections to existing design
- **Clonal expansion is on the wrong knob.** Fast and slow T-cell subsets
  differ by only ~1.4x in cycle length — too small to feel — but two extra
  days of dividing is 64-fold. The upgrade should extend *how long a tower
  keeps emitting*, not the rate. The current ×(1+0.5·level) exceeds the
  physiological maximum at level 1.
- **The ~30% memory rung is specified backwards.** Naive cells out-expand
  memory cells *per cell*. Memory wins on starting numbers (~1,000–5,000x),
  onset (<1 day) and gentler contraction — so the CTL burst should be a
  **pre-stocked pool with zero ramp**, not a rate or cap boost.
- **Do not give NK a clonal-expansion upgrade.** Human NK proliferation is
  unchanged during acute infection.
- **Affinity maturation against whole organisms tops out at 10–15x**, not
  1,000x (the big number is a hapten artefact), so antibody rungs should
  stay modest.
- **Knowledge should be able to fall** — up to half of all germinal-centre
  B cells die every 6h. And the mutation discount should be large: one flu
  cluster transition took vaccine effectiveness from 40–60% to 7%.
- **The 8-bit barcode is the binding constraint, not the Hamming
  threshold** — §5c says the opposite. 8 bits ceilings the species roster
  at ~8–10 before tags teach two species at once, which **matters before
  new pathogens ship**. 16 bits at r≤2 is the recommended compromise.
- **Stress-sensor towers should cost fibrosis for killing stressed-but-
  uninfected cells** — ER-stressed epithelium up-regulates NKG2D ligands
  and gets killed, causing spontaneous enteritis (Hosomi 2017). A sourced
  drawback for the whole recognition mechanic.

### Rendering
- **The viral inclusion body is invisible.** `HostCellInfectedViral` draws
  it with `FillDisc` inside an already-opaque white silhouette, so it
  renders as a blank rounded square — the viral/bacterial distinction
  currently rests entirely on colour. (The bacterial stipple does show.)
  Found in the Sprint 23 magnified sprite dump. One-line fix, but it
  changes existing art, so it needs the Director's eye.
- **`InnerShade` with a multiplier above 1 is a no-op** on these white-
  silhouette sprites. `LargeBacterium`'s "soft highlight" at 1.15 does
  nothing. Any future "highlight" has to be carved as a darker surround.

## Open after Sprint 31 (2026-10-25)

### BUG: immune cells walk out of the tissue into the blood
**Director-reported, diagnosed, not fixed.** At the start of a round,
cells drift past the base-side edge of the tissue band and into the blood.

Cause, confirmed by reading the movement path: **nothing constrains an
immune cell to the tissue band.** `Chemotaxis.ChooseNextStep` rejects a
candidate step only on `board.InFineBounds` — the whole board — and
`SearchUnit` applies no band test of its own. Pathogens have this
discipline (`StepTissue` checks `BandAtAxisIndex` and refuses to step into
the lumen); immune cells never got the equivalent.

It shows up *at the beginning* because of where cells enter. §2a's rung-1
entry puts them at the tissue's **base-side edge**, directly against the
blood band, and at round start there is no cytokine gradient yet — so
they random-walk, and half the available directions are out of bounds
conceptually but legal mechanically.

Fix shape: a band check in the candidate loop, almost certainly in
`Chemotaxis.ChooseNextStep` so every mover inherits it. Two things to get
right rather than assume:
- **The lymph node is in the base band.** Dendritic cells and lymphocytes
  legitimately travel there, so the constraint cannot be a blanket "no
  immune cell leaves tissue" — it needs to be per-kind, or applied only to
  the tissue-roaming kinds.
- A cell already outside the band must be able to walk back in, or a
  constraint added mid-round would strand whoever is already out.

### Measured: the kill-limit upgrade rows are inert
`KillLimitDiagnostic` (menu: ImmunologyTD/Diagnose). A macrophage averages
**0.9 kills** in a 45s round against a ceiling of 20 and never reaches it
even over 180s; a neutrophil averages 1.0 against a ceiling of 5. So
"+8 kills before the cell is spent" costs 40 ATP and changes nothing.

This is the third dead upgrade found by the same pattern — a ceiling that
never binds. **Not fixed because it is not a number change:** innate cells
die *only* on reaching KillLimit, so lowering the limits is really a
decision about whether the innate population should turn over at all.
Doing it would also thin the board further, on top of Sprint 31's
dispersal. Needs a Director call.

### Virus march speed is incubation-bound
One unanswered viral focus crosses the tissue band in ~185s (`VirusDiagnostic`).
That is 12 hops × the 15s `IncubationSeconds`, so **incubation is the
lever**, not `VirusSpreadBudget`. Left alone pending the Director's read
now that viruses can actually land.

### Designed, not built
- **Epithelial extrusion** — infected enterocytes expelled into the lumen:
  no debris, no antigen for the DC shuttle, and the organism handed back
  to the lumen alive. Worth ~100× intraepithelial load in vivo, and the
  host's best anti-*Salmonella* defence. Parked to build alongside the
  dsRNA fork, since both turn on how an infected cell dies.
- **The messy death branch** — ZBP1/MLKL necroptosis as a purchasable
  alternative to the clean OAS/RNase L death already shipped. Buy a faster
  kill, pay in debris and fibrosis.
- **MHC-I stealth pathogen** (CMV-shaped) — zeroes cytotoxic T cells
  entirely, answerable only by stress-sensing NK/γδ. Build as a cliff:
  partial MHC-I loss does nothing in reality.
- **§4a correction** — "the brood bursts out" is wrong for *Salmonella*;
  the infected cell is extruded into the lumen. Two independent research
  passes agreed.
- **§4a correction** — adjacent-tile spread is reserved for viruses, which
  is wrong for *Shigella* and *Listeria* (actin-tail motility).

### Diagnostics available (menu: ImmunologyTD/Diagnose)
Not part of `tools/unity.sh verify` — run them by hand when a balance
question comes up, so the answer is measured rather than argued:
- **Why do cells still clump?** — sweeps repulsion shape, reports mean
  spacing and worst-slot occupancy.
- **Is the kill-limit row inert?** — kills achieved per cell per round.
- **Where do viruses die?** — adhesion, tissue fate, dissemination, and
  whether a focus marches.

## Open after Sprint 32 (2026-11-02)

### Closed by Sprint 32
- **BUG: immune cells walk out of the tissue into the blood** — fixed with
  the per-kind band permit. Measured 43% of steps outside the tissue under
  the old rule, 0 now.
- **The named species could not spawn** — found and fixed this sprint;
  rounds now carry a cast of species.
- **The kill-limit decision** — the Director called it (turn over), and the
  limits were set from a measured distribution. Note the correction: the
  **neutrophil** row was never inert, it bound across rounds but not inside
  one. Only the macrophage's ceiling of 20 was unreachable.

### Astrovirus — the next pathogen, deliberately deferred
Scoped and not built. It is the ranked standout in `PATHOGEN_ROSTER.md`
(capsid alone opens tight junctions: breach with **no infection and no
stress signal**, defeating the whole detection stack by not being
detectable), and it is more than a roster entry because nothing in
`PathogenAgent` currently supports a virus that never infects:

- a **non-infecting virus path** — adhere, charge the plaque, cross, and
  never produce an `Infected` host cell, so there is no stress signal for
  NK/gamma-delta/CTL and no debris for the DC shuttle, which means **no
  knowledge accrues from it either**. Check what that does to the
  knowledge HUD before building it: a species the player can never learn
  about may need its own row treatment.
- a **barrier interaction** that opens junctions for *other* organisms —
  the thing that makes it a support unit rather than a sneak.
- a **sprite**, which per the standing rule must be dumped magnified AND
  composited against the *pathogens* before it ships.
- the **barcode search re-run for the whole seven-species set** at 10
  bits, not a tag that looks far enough away.

### The structural gap behind the dead-upgrade pattern
No harness can read the shipped per-kind unit numbers: they live on
`GameBootstrap`'s serialized fields and a harness cannot stand that
component up (its `Awake` builds the game). Every harness mirrors them by
hand, so nothing compares an upgrade row's step against the base it
applies to — which is how three dead rows shipped. Fix shape: a read-only
`UnitProfileAudit` following the `UpgradeAudit` precedent, or move the
per-kind defaults into a `ScriptableObject` the Editor assembly can load.

### Unmeasured kill limits on the other four kinds
Cytotoxic T 16, NK 10, gamma-delta 12, plasma cell 9999. Untouched this
sprint because there is no measurement for them. With innate turnover live,
the board now drifts toward long-lived adaptive cells and short-lived
innate ones — defensible, but nobody has decided it.

### Difficulty past round 8 can no longer come from volume
`EconomyTuning.BatchForRound` clamps a round's batch to 60% of the
spawner's live ceiling (90 of 150), because a target the board cannot hold
is a round that never ends. The consequence: batch size plateaus from
about round 8, so later rounds have to get harder by **composition** —
nastier casts, more wall pressure per organism, species that punish a
settled routine — or the board has to clear faster (a bigger board, or a
higher live ceiling, both performance questions). Director call.

### Watch in playtest (Sprint 32's two known interactions)
- **Degranulation × A/E *E. coli*.** Faster neutrophil turnover means more
  terminal bursts, more debris and dead tissue, and that organism respires
  exactly those products. Both landed in the same sprint, so the compound
  effect is unmeasured. Measuring it properly needs the deferred
  `SimulationDriver` / headless strategy harness.
- **Board density.** Turnover thins the board on top of Sprint 31's
  dispersal. A tower still holds its cap of four, but the Director should
  say whether the board reads as populated.

### `docs/INTERFACE.md` is ten sprints stale
Its last per-sprint section before Sprint 32 is **Sprint 21**. Sprints
22-31 (invasion rework, adaptive roster, named species, marrow expansion,
upgrade pass, virus dissemination, dispersal) are not described there.
`WORKFLOW.md` §5.3 lists it as a stopping-point checkbox, so this is a
process miss, not just a doc gap.

### Still open from Sprint 31
- **Epithelial extrusion** and the **messy-death fork** — designed, not
  built; both turn on how an infected cell dies.
- **MHC-I stealth pathogen** (CMV-shaped), built as a cliff.
- The two **§4a corrections** (the brood does not burst out for
  *Salmonella*; actin-tail spread for *Shigella*/*Listeria*).
- The **~60% complement rung** re-specification (opsonisation + phagocyte
  recruitment) — a Director call.
- **Virus march speed** (~185s, incubation-bound) — left for the
  Director's read.
- `SimulationDriver` refactor + headless strategy harness, queued since
  Sprint 22.

## Open after Sprint 33 (2026-11-02)

### The back half of the 40-round script needs organisms, not re-weighting
This is the headline item now. Rounds 1-19 teach something new most rounds;
**rounds 20-40 differ only by proportion, volume and delivery shape**,
because there are six organisms and three of them are generic. The three
levers are already worked as hard as they go. What would actually change the
back half, in the order the research ranks them
(`PATHOGEN_ROSTER.md`):

- **Astrovirus** — breach with no infection and no stress signal. Already
  scoped below.
- **CMV as a real boss for round 40's slot.** Round 40 is currently made of
  concentration (88 organisms in one burst) because the boss that belongs
  there does not exist. CMV is specified as a boss and never a wave enemy:
  four independent MHC-I mechanisms, a ~96h lytic cycle, which zeroes
  cytotoxic T cells and is answerable only by stress-sensing NK/γδ.
- **Norovirus GII.4** — antigenic replacement on a real 2-4 year cycle,
  i.e. literally §5's mutation discount, which would make a *late* round
  invalidate knowledge the player spent the whole run accumulating. That is
  a back-half mechanic by construction.
- ***Shigella*** (actin-tail spread, enters via neutrophil transmigration)
  and ***Salmonella*** (two speeds in two niches).

### Difficulty past round 40 does not rise
The procedural tail sits at the batch ceiling (90) forever, because the
economy baseline is far past it by round 41. The tail varies its cast and
nothing else. Options: author more rounds, raise the live-pathogen ceiling
(a performance question — 150 is a serialized field on `PathogenSpawner`),
or make the tail escalate by composition. Director call, and not urgent
until someone plays past 40.

### Round length is still a global constant
`InvasionTuning.FoodItemTransitSeconds` (30s) sets how long every round
takes. Bloons varies round length a lot, and a short frantic round is a real
flavour this script cannot express — every one of the 40 takes the same
time. Deliberately not added this sprint: transit time interacts with the
adaptive arm's timers (DC round trips, lymphocyte lifespan, IgA accrual),
so changing it per round needs those checked rather than assumed.

### Still open from Sprint 32
- **Astrovirus**, scoped under "Open after Sprint 32" — unchanged, and now
  also the most valuable thing for the back half of the script.
- **The structural gap behind the dead-upgrade pattern** (no harness can
  read the shipped per-kind unit numbers).
- **Degranulation × A/E *E. coli*** — unmeasured interaction.
- **`docs/INTERFACE.md` was ten sprints stale** — Sprint 32 and 33 have
  sections now, 22-31 still do not.
- Kill limits on the other four kinds are unmeasured.
- The Director has not playtested Sprint 32 or 33. Both sprints' claims are
  harness-measured, not played.

## Open after Sprint 34 (2026-11-02)

The roster-expansion spec (`docs/ROSTER_EXPANSION_SPEC.md`) is the shopping
list; these are the things that gate or follow it.

- **The antigen barcode must widen to 10 -> 12 bits before any new species
  gets a tag.** Measured: 10 bits admits at most 12 species at r=2
  (constructed 12, Hamming ceiling 18); the roster becomes 16. A generated
  16-tag set at minimum distance 6 is in the spec, ready to paste. Getting
  this wrong is how the 8-bit set ended up cross-teaching 21.9% of the
  time.
- **`SpeciesProfile.Antigen`'s comment is wrong** and should be corrected
  in the same pass: it claims 10 bits "leaves headroom for the avidity
  upgrade to raise r to 3". The set sits 6 apart and r=3 needs 7. At 10
  bits r=3 admits exactly **two** species -- a Plotkin bound, not a search
  limit. `AdaptiveTuning`'s own comment has it right.
- **There is no per-species sprite path.** `PathogenAgent` selects from
  `Class` (two sprites), so rotavirus, *V. cholerae* and A/E *E. coli* have
  rendered as generics since Sprint 24. Needs `SpriteShapes.ForSpecies` + a
  per-species palette entry, and the three shipped organisms need sprites
  too, not only new ones.
- **`KnowledgeView.SpeciesIcon` draws rotavirus as a bacterium** --
  `case 0 / case 1 / default`, and rotavirus is species 3. Live bug.
- **The knowledge HUD does not scale**: a fixed 420 px ribbon of 186 px
  cards. Sixteen species is ~3,000 px. Recommendation: show only species
  seen this run, which also teaches better.
- **Four of the ten organisms change silhouette mid-board** (sporulating,
  cyst/trophozoite, oocyst/blister). A pathogen's sprite is set once at
  spawn today.
- **A *Giardia*-only round may softlock the knowledge ladder** -- §1c makes
  debris the input to adaptive immunity and *Giardia* makes none, so the
  rungs that counter it are unreachable from that round. See
  `docs/research/giardia_antigen_route.md`.
- **The anatomy ruling opens a new head of the shortlist** that no pass has
  ranked yet: *Entamoeba histolytica* (answers two standing gaps),
  *Shigella*, *Campylobacter*, *Trichuris*, *C. difficile*, ETBF.
- **Nontyphoidal *Salmonella* should lead its own sprint** -- more common
  than five organisms on the chosen ten, but its mechanic is a change to
  §4a's advance rules (the infected enterocyte is *extruded into the
  lumen*), not a species addition.
- **§4a's parasite class is over-specified.** `BACKLOG` calls its
  multi-slot footprint "more engineering than the other three classes
  combined"; not one enteric protozoan needs it (a microsporidian spore is
  *smaller* than the game's bacterium). Re-spec as single-slot with a size
  multiplier and defer the footprint to helminths.
- **§4a's "parasites don't hide" and "cleared by direct combat damage,
  more of it" are both wrong** -- cytotoxic lymphocytes are inactive
  against helminths; clearance is expulsion.
- **The built *V. cholerae* actively swims**, and non-chemotactic mutants
  *out-compete* wild type across the small intestine, so "run straight and
  get everywhere" beats "steer at the wall" -- truer and cheaper than what
  is there.
- **Adenovirus F41 must not be built as a cliff** (MICB only, retention not
  transcriptional, one cell line, no NK killing assay). `PATHOGEN_ROSTER`
  calls it "the exact inversion of CMV"; the evidence does not carry that.
- **Norovirus's "2-4 year cycle" is historical only** -- Sydney 2012 has
  held 11+ years. Stochastic with a long tail, not a metronome.
- **The only gut IgA protease found belongs to a commensal**
  (*Sutterella wadsworthensis*), so whether §5's ~70% IgA rung works may be
  partly a property of the bacterial lawn.
- **§7's scale note is computed at 5x but the lattice is 7x7.**

### From the Giardia antigen pass (2026-11-02)

- **"Shed antigen" is designed and unbuilt** — see `GAME_DESIGN.md` §1c's
  amendment and `docs/research/giardia_antigen_route.md`. One new lumen-side
  entity (a pathogen-emitted antigen parcel); both carriers already exist.
  Needs a Director decision.
- **§1d's PRR -> immunogenic-apoptosis upgrade is inert against two of the
  ten proposed organisms**, and for different reasons: *Giardia* never
  infects a cell at all, and *Cryptosporidium*'s infected cells are
  survivin-protected against apoptosis. The row needs an **applicability
  flag**, not a multiplier — an upgrade that silently does nothing is the
  exact dead-feature pattern this project keeps finding.
- **`ApoptoticDebrisFraction` is not "the whole reward in one number"**
  without a per-species apoptosis-resistance factor.
- **Every necessity claim for anti-*Giardia* clearance is mouse** — CD4⁺/αβ
  T cells (CD8 depletion is irrelevant), IL-17RA signalling, IgA for
  eradication, mast cells, DC-derived IL-6. Human data are correlative only.
  NO and α-defensins are *redundant*: only double blockade bites. Worth
  keeping straight before any of it becomes a tower.
- ***Giardia* does cause real epithelial apoptosis**, which partly softens
  the "no debris at all" framing: human duodenal biopsies in chronic
  infection show increased epithelial apoptosis and reduced claudin-1. But
  it is **strain-selective** (NF/S2 yes, WB/PB no, with one paper
  disagreeing — recorded as unresolved), abolished by high glucose via
  SGLT-1, and no in vivo rate exists. Not enough to carry the knowledge
  ladder, which is why the EV route is the answer.

## Closed by Sprint 35 (2026-11-05)

The Director asked for "a big sprint with everything", and most of the two
sections above went with it. Closed:

- **The round messages** — measured, and the diagnosis was wrong. The
  caption was correct, displayed and renderable in every phase; it was
  11 px of dim grey in a corner. Fixed with a surface
  (`RoundBannerView`), not a wire.
- **The pathogen showcase** — built, as the same piece of work.
- **All four engineering gates**: barcode → 12 bits (with the ten unbuilt
  tags reserved in code), per-species sprites, the knowledge ribbon, and
  the two-form path (with A/E *E. coli*'s pedestal as a real shipped
  user).
- **`SpeciesProfile.Antigen`'s wrong r=3 comment**, and
  `KnowledgeView.SpeciesIcon`'s rotavirus-as-a-bacterium.
- **The *V. cholerae* swimming correction**, measured on the board.
- **The §1d applicability flag** — shipped as `NeverEntersCells`, with the
  knowledge HUD printing "no effect on this one" against rungs that need
  an infected cell.
- **§4a's parasite class**, re-spec'd single-slot with the clearance
  correction (expulsion, not more damage).
- **`PATHOGEN_ROSTER.md`'s two overstatements** (adenovirus F41, the
  norovirus cycle).
- **The eukaryote hue** — decided (desaturated plum), deliberately not
  added to `Palette` until something reads it.
- **`docs/INTERFACE.md`'s Sprint 22–31 backfill.**

## Open after Sprint 35 (2026-11-05)

- **Nothing asserts on UI LAYOUT, and the defect this sprint fixed lived
  exactly there.** `UiProbe` proves an element exists, says the right
  thing and is not hidden; batchmode runs no layout pass, so it cannot
  prove a line is legible, unclipped or on top. The honest options are a
  play-mode harness or a screenshot diff, and both are a sprint. Until
  then, **an eye on a real build is load-bearing** — say so rather than
  trusting a green suite.
- **The free A/E *E. coli* silhouette is close to the generic bean** at
  20 px. Honest as far as it goes (in the lumen it is just an *E. coli*,
  and its tell belongs to being attached), but watch it in playtest.
- **The ribbon's recency order is snapshotted at phase boundaries**, not
  live. Within a round, meeting an organism again does not move its card.
  That was deliberate — live ranking churns the strip every few hundred
  milliseconds during a six-species round — but it means "most recently
  seen" lags by up to one round.
- **The banner's dwell times are guesses**: 7 s for a plain round, 16 s
  for a debut card, both dismissible. Only a playtest can say whether the
  debut card outstays its welcome or vanishes too soon.
- **Three surfaces now say what is coming** (debut card, first-sighting
  banner, HUD caption). If that reads as noise rather than as a build-up,
  the first-sighting banner is the one to cut — it is the only one that
  fires mid-round.
- **"Shed antigen" is still designed and unbuilt**, and now has a stated
  reason to wait: its only emitter would be *Giardia*. It lands in the
  sprint that builds *Giardia*, not before — a lumen entity nothing emits
  is the dead-feature pattern, pre-committed.
- **The ten organisms are next.** The gates are down. The shortlist the
  colonic ruling unlocked is still unranked: *Entamoeba histolytica*
  first (it answers two of the five standing "no answer in the roster"
  gaps), then *Shigella*, *Campylobacter*, *Trichuris*, *C. difficile*,
  ETBF.
- **Nontyphoidal *Salmonella* still wants its own sprint** — its mechanic
  changes §4a's advance rules.
- Still open from Sprint 33: **difficulty past round 40 does not rise**,
  and **round length is still a global constant**.

## Next sprint — Director's playtest, 2026-11-03 (CLOSED by Sprint 35)

**These two are the head of the queue, ahead of everything above.** Full
report in `PLAYTEST_LOG.md`.

1. **BUG — the round messages never reach the player.** Sprint 33's
   buy-phase caption previews the next round's tagline and names any
   debuting organism; 41 harness checks are green on it and **the Director
   saw neither in play**. Eighth instance of the standing pattern and the
   first on the UI side: the harness asserts the string is *returned*,
   nothing asserts it is *displayed*.
   - **Already ruled out:** `ApplyPhase` not firing on the opening buy
     phase. `builtForPhase` is `(RoundPhase)(-1)`, so the first frame always
     triggers it.
   - **Candidates, to be measured not assumed:** `caption`'s
     visibility/layout in `topRight` (added to `Root`, never passed to
     `UiTheme.Show`); a later `ApplyPhase` overwriting the text in the same
     frame; HUD scale clipping the line in the WebGL build.
   - **The harness gap is the real fix.** A check that reads
     `caption.text` after driving a real `RoundController` through
     Building → Active → Building would have caught this. Nothing in
     `Assets/Editor` asserts on a UI element's rendered state today, so this
     is a new harness capability, not another check.
2. **The pathogen showcase — designed, unbuilt** (`ROSTER_EXPANSION_SPEC.md`
   §4.2–4.4). The Director flagged that he had not asked for it, so it is a
   feature, not a regression. It is also the surface **eight of the ten
   proposed organisms depend on**, because their special powers cannot be
   inferred from a 20 px silhouette. Build it *after* (1) — a showcase on
   top of a caption that does not display would be invisible too.

**Still unanswered after this playtest**, because the session went on the
messaging gap: does the 40-round curriculum read as teaching, is a one-burst
round 40 exciting or a wall of sprites, and is IgA perceptible now.

## Said but not done — opened by Sprint 36 (2026-11-27)

The game's own words and its code disagree in seven places. Found by the
code audit that the pathogen profiles forced (every "what works" line had
to be true of the build, so every defence was traced to the line that
applies it). **Each is the project's standing pattern — a value produced
and never consumed — and none was visible to any harness, because each
harness checks that the value exists.** Spot-checked by grep before being
written down.

| # | What the game says or the design specifies | What the code does |
|---|---|---|
| 1 | ~~**"Harden vs viral entry"** — "a virion is less likely to get inside a host cell"~~ **CLOSED, Sprint 40.** | ~~`HostDefence.ViralEntryMultiplier` is read at exactly one site, the **intracellular-bacterium** entry roll. Neither virus entry roll reads it.~~ Reworked into the **endosome trap** after a dedicated literature pass (`docs/research/viral_entry.md`): read by both virus paths, removed from the bacterium roll, renamed, recopied, floored and capped. The row's claim was wrong twice over — the mechanism it described does not exist *and* it was wired to the wrong organism. |
| 2 | **A/E *E. coli* resists flushing** (`FlushResistance = 2.2`, the pedestal) | `FlushResistance` is read by **nothing**. `AnchorsWhenAdhered` only swaps the sprite. Sloughing and IgA act on it at full strength. |
| 3 | **Neutralising antibodies (20%)** — "a known pathogen sticks to the gut wall less" | The adhesion roll has no knowledge term. The rung only licenses the B-cell tower's coating in tissue. |
| 4 | **Complement** — arrivals are "coated and marked for a phagocyte" | A flat damage multiplier on contact kills in tissue. There is no opsonised state. |
| 5 | **dsRNA sensor** — infected cells "call dendritic cells" | Nothing attracts a DC. The kill leaves a small antigen-tagged debris pile. Also: the roll is made once per rendered frame, so its rate depends on frame rate. |
| 6 | ***Vibrio cholerae*** — subverted cells stop doing the player's work; the damage feeds the organism (`PATHOGEN_ROSTER.md`) | The toxin field does one thing: plaques over it charge up to 80% faster. After a breach it grazes and kills like any gut bacterium. `NeverEntersCells` is read only by the UI. |
| 7 | **Rotavirus** — tropism confined to the villus tip; "a dose of two" | Only the *first* infection after a breach is confined; budded virions infect anywhere. Crowd weight 1.9 speeds plaque seeding but charging still needs three members. |

Also found: neutrophil degranulation does 3 damage to a 10-health cell, so
it only kills a cell that is already hurt (the comment says "kills
outright"); and `ShopTuning` / `ShopLedger` headers still describe every
row as a placeholder.

### Sprint 37 added two more, found by the literature pass; Sprint 38 a third

All three are rows whose *biology* is wrong rather than rows whose code
is wrong, so they belong here rather than in the copy fixes. Rows 8 and 9
came from the Sprint 37 bulk pass; row 10 from the Sprint 38 pass on the
plasma cell niche alone. Evidence and citations: `docs/LITERATURE_PASS.md`.

| # | What the game does | What the literature says |
|---|---|---|
| 8 | **The macrophage has a kill budget.** "Sustained respiratory burst" = `KillLimit 5 → +2/lvl`, and the cell retires when it is spent. | **A macrophage is not consumed by eating.** Digesting a corpse metabolically *primes* it for the next round (corpse-derived arginine → putrescine → Rac1, Yurdagul *Cell Metab* 2020). Being used up after N kills is **neutrophil** behaviour, where the game already models it correctly. Suggested shape: a **cooldown** on the macrophage, keeping the kill count on the neutrophil. Balance change to a tuned curve — Director's call. |
| 9 | **The NK tower has no cytotoxicity row**, so IL-15 trans-presentation — which is real, well documented, and specifically what a DC does to a resting NK cell — has nowhere true to live. | IL-15's documented payload is **cytotoxic arming**, not interferon. Sprint 37 renamed the row to *"IL-12 and IL-18 priming"* to match the field it writes (the IFN-γ aura rate), which resolved the false claim but left the IL-15 story unused. If the NK tower ever gets a fourth row, it is already written. |
| 10 | **The plasma cell ceiling ignores the state of the wall.** `MaxActiveChildren` is a flat 2 (+1/lvl) however damaged the epithelium is. | **The epithelium is what feeds them.** Deleting EGFR specifically in intestinal epithelial cells abolishes both *April* induction and the lamina propria IgA⁺ plasma cell gain (Wang, *Mucosal Immunol* 2016); epithelial APRIL and BAFF production is the organising fact of the current reviews. The game already models wall damage and already has a ceiling — nothing connects them. Suggested shape: the plasma cell cap scales with intact wall, so losing tissue costs you antibody output on a delay. A second-order effect that would make wall damage *feel* systemic rather than local. Balance change to a tuned curve — Director's call. |

### Sprint 39 — what the seven-agent correctness pass left undone

Seven read-only audits ran over the tree before the Director's first full
playthrough. The defects that would ruin or mislead a session were fixed
(see `ENGINE_STATUS.md` "Sprint 39"). These are the ones that are
**Director decisions**, not code fixes, because each is a balance change
to the tuned 40-round curve or a design call.

| # | What the game does | What it should probably do |
|---|---|---|
| 11 | ~~**"Harden vs viral entry" buffs the wrong organism.**~~ **CLOSED, Sprint 40 — and neither of the two options logged here is what got built.** The old finding stands as recorded: `ViralEntryMultiplier` had exactly one runtime read, the *intracellular-bacterium* entry roll; `StepVirus` ignored it, `SettleIntoTissue` had no roll at all; and `Clamp01` pinned it at 0 from level 6, so level 6+ cost 184 ATP and rising for nothing with the tile still reading "Click to buy". | The Director asked for a real pass on viral entry and set the bar himself: a CCR5Δ32-type mutation is "not exactly a structural upgrade, more of a quirk". That bar rejected option (b) *and* killed our own earlier recommendation — secretor status / `FUT2`, which is a broken gene, the same category. What survived: **IFITM3** and **CH25H → 25-hydroxycholesterol**, which both act in the **late endosome**. So the honest mechanic is neither "harden the membrane" nor "rename the organism": the virion gets in and cannot get out. Built as the **endosome trap** — read at both virus paths, removed from the bacterium roll, floored so it can never be a cure, and capped at level 5 by the till. `docs/research/viral_entry.md`. **It moves the curve; see row 21.** |
| 12 | **The plasma cell cannot defend the wall, geometrically.** It spawns at the tissue *base* edge like every other unit and is sessile (`FineTilesPerTick 0`). Its antibody drifts `0.55 u/s` for at most `7.5 s` = 4.1 world units = **3.7 coarse cells**, in one random direction. The wall is **12 coarse cells away**. Never reaches, at any upgrade level. Meanwhile luminal IgA (`GutWall.TickIga`) fires off a knowledge threshold with no plasma cell involved — the game has the cell, the molecule and the wall, and no arrow between them. `AntibodyTuning`'s own comment says the short lifespan exists "to make plasma-cell POSITION matter"; position is `Random.Range` along a fixed edge. | Spawn this kind at `TissueLumenEdgeAxisIndex` instead (a kind check in `BoneMarrowManager.Emit`, or a `SpawnEdge` field on `UnitProfile`). Its antibodies then reach the wall, "position matters" becomes true, `Secretory component` buys real range, and the cell sits in the tissue that Sprint 38 established feeds it BAFF and APRIL. **This is the single defect that most distorts what a student takes away** — the defining outward flux of the organ is currently reversed. |
| 13 | **The γδ T cell patrols the wall from anywhere.** `SearchUnit.CheckBarrierPatrol` computes its wall position as `wall.SOfLane(board.CrossIndex(coarse))` — **the lane only, depth ignored**. A γδ cell at the base edge suppresses plaques and repairs segments exactly as well as one against the epithelium. Its speed of 1 is justified in `GAME_DESIGN.md:1145` as "it is already at the wall, so search speed is beside the point" — it is not: it spawns 84 fine tiles away, ≥10 s of straight walking into a ~45 s round. The premise is also the stationary-IEL paradigm that Edelblum 2012 refuted *in its title*. | One condition at the top of `CheckBarrierPatrol` gating on proximity to the wall. That alone makes "it lives inside the wall itself" true (it is sold in two species' counters and enforced nowhere), and makes the patrol-radius upgrade a spatial purchase. Raising `FineTilesPerTick` then becomes necessary rather than cosmetic, and the `GAME_DESIGN.md` justification needs retiring. |
| 14 | **Clonal selection runs backwards.** A teaching pairing's only effect is `knowledge.Add(...)`; the matched lymphocyte then ages out on schedule exactly like one that matched nothing. Expansion is bought with ATP and applies whether or not anything was ever recognised. So ATP causes proliferation and recognition ticks a counter — the reverse of the central tenet. | In `LymphNode.ResolvePairs`, when `taught`, re-emit **that resident's tag** instead of a fresh random one (or reset its `BornAt`). One write, no new fields, and recognition becomes the cause of its own clone's persistence. |
| 15 | **Missing self is absent, so the NK cell is an unlicensed CTL at ⅓ rate.** Both read the same `StressSenseChancePerTick` through the same `TryStressSenseAt`; the only differences are the number and the licence gate — the "cheap CTL" design the Sprint 23 research explicitly rejected. The NK profile's own comment describes the behaviour that should distinguish them ("blind to an infected cell that keeps its MHC-I up") and no MHC-I state exists anywhere in the codebase. | One per-species "MHC-I down" flag plus one condition in `TryStressSenseAt` that zeroes the CTL's rate on such a species and leaves the NK's alone. That implements missing-self and Halle 2016's measured cliff (CTL per-capita kill rate → **exactly 0.0** under MHC-I downmodulation) in the same edit, and the cliff is already written up in `CELL_KINETICS_REFERENCE.md`. |
| 16 | **The dendritic cell commutes.** After spending its presentations it walks back to the tissue, re-matures and picks up a second cargo; the class comment says "it does not die; the round trip is the cost". Gut cDC traffic is one-way and terminal, with near-complete daily replacement of the migratory compartment in the mesenteric node. The game's own `pMHC-II stabilisation` comment already says uptake is switched *off* when a DC matures and leaves. | `DespawnToPool()` instead of returning to tissue in `LeaveNode()`. The tower's emission rate then refills the cohort, so throughput shape survives — but it needs a retune, hence Director. |
| 17 | **Rotavirus's NSP1 claim is unbacked.** Its dsRNA counter tells the player "this virus carries a protein built to silence that alarm". `HostDefence.DsRnaSelfDestructChance` has **no per-species term** and the call site reads no profile field, so rotavirus self-destructs at exactly the generic rate. This is the only sentence in the game promising that a bought upgrade works *worse* against a species. | Add a per-species multiplier, or retire the clause. Also: that roll is made once per *rendered frame*, so the dsRNA purchase is worth ~2× as much at 60 fps as at 30 — fix with the `1-(1-p)^dt` form already used at `GutWallFeatures.cs:195`. |
| 18 | **Cholera's copy and code disagree about antitoxin.** The IgA counter says "That — *not* protection from its toxin — is what a cholera vaccine gives", which is correct immunology (the correlate is anti-O-antigen). But `GutWall.cs:1195` applies `p.VirulenceScale`, which coating drops to `0.25`, so in the build antibody *does* cut this organism's toxin output fourfold. The sentence denies what the code does. | Either stop scaling toxin output by coating for this species, or soften the clause. The biology favours the first. |
| 19 | **Three dead values with player-visible consequences.** `SpeciesProfile.FlushResistance` (A/E *E. coli* at 2.2) has **zero readers** — so row 2's pedestal does not exist. `SpriteShapes.SloughWave`, a purpose-drawn crescent for the sentinel-slough feedback, has zero references and the renderer draws a generic circle instead — the same shape as Sprint 35's "the message was drawn all along". `KnowledgeView.CapstoneName`/`CapstoneEffect`, two written pieces of teaching copy, are never read; the 90% star shows "Capstone reached". | Wire up or delete, three separate calls. `AntibodyTuning.PoolPrewarm` is a fourth: it is read by nothing and no prewarm API exists, so against the CLAUDE.md pooling mandate the first busy round still instantiates antibodies on the fly. |
| 20 | **`KnowledgeLicence.PerSpeciesRecognition` is unflippable.** Read on a live path, but the only writes are its own initializer and `ResetToDefaults`, both `true`. Its doc says it is "flagged for the Director (he was asked and has not ruled)" and "flips to the lenient reading in one write if he prefers". That write does not exist, so the question cannot actually be tried. | Expose it, or rule and delete the branch. |
| 21 | **The endosome trap has no drawback, and a cited one is sitting right there.** Sprint 40 built the row as pure upside. But 25HC works by *depleting accessible cholesterol*, and **cholesterol is a mitogen for intestinal stem cells**: raising it stimulates ISC proliferation and crypt-organoid growth *in vivo*, and blocking synthesis normalises crypt hyperproliferation (Wang 2018, *Cell Stem Cell* 22:206–220 — `10.1016/j.stem.2017.12.017`). So buying the trap should **slow the crypt repaving** — which lands on rotavirus's own signature mechanic, since the game already has the tissue repaving from the crypt end underneath an infection that cannot reach it. The two mechanics were found by different passes and answer each other, exactly like MUC17-vs-A/E *E. coli*. | One term scaling crypt regrowth by `HostDefence.EndosomeTrapLevel`. **Not built: it is a balance change to a tuned curriculum, and the trap already moves the curve once.** Build this and the row becomes a genuine trade rather than a strictly-correct purchase. |
| 22 | **Secretor status is the right biology in the wrong slot.** `FUT2` non-secretors were a complete block in the human data — all 155 GII.4 norovirus cases and all 21 asymptomatic infections were secretors (Currier 2015, `10.1093/cid/civ165`) — and ~97–98% of rotavirus- and norovirus-infected children in a Brazilian cohort were secretors (Tonini 2020, `10.3390/v12101084`). Sprint 40 ruled it out *as a shop row* because a germline null allele is not a purchasable inducible response. | It is a superb **per-run starting trait** or **round modifier**: "this body happens to be built this way." Binary, per-species, dramatic, and it composes with the knowledge system — you have to know the species to know you are safe from it. Needs a run-trait concept, which does not exist yet. |
| 23 | **The arms race is the best story in the pass and the game never tells it.** Rotavirus **NSP1** degrades IRF3/5/7, β-TrCP *and* blocks **type III** interferon induction, being a notably potent inhibitor of IRF-1 (Iaconis 2021, `10.3390/v13040589`; Graff 2009, `10.1371/journal.ppat.1000280`) — type III being the interferon that actually matters in gut epithelium. The host's answer is to be **already armed**: microbiota maintain a standing ISG signature in *pockets* of mature enterocytes with no virus present, and epithelium lacking `Ifnlr1` is hyper-susceptible to rotavirus *initiation* (Van Winkle 2022, `10.7554/eLife.74072`). | This makes "bought in the buy phase, standing before the round starts" the *actual biology* rather than a game convenience, because NSP1 cannot degrade a signal that already fired. Two possible builds: (a) the trap's protection is **patchy** — a fraction of tissue cells carry it, not all, which is what the imaging shows; (b) rotavirus's NSP1 *suppresses* the trap unless it was bought before the organism debuts. (b) is the better game and the bigger change. Row 17 is the related unbacked NSP1 claim. |
| 24 | **Spreading lumen entry lowers total adhesion, and the curriculum is tuned against the old number.** Sprint 41 fixed the dead end of the channel by entering pathogens along the flow instead of all at one lane (`InvasionTuning.LumenEntrySpreadFraction = 1`). Adhesion is rolled **once per step**, so a pathogen entering midway has fewer rolls left: expected rolls fall from the channel length to about half of it, and total adhesions fall with them. The distribution is now right and the *volume* is softer. Compensating (raising `AdhesionChanceAtWall`, or lengthening the channel when the map grows) is a balance change to the tuned 40-round curriculum, so it is the Director's call after he plays. `LumenEntrySpreadFraction = 0` restores the old inlet exactly. | Director |
| 25 | **The board redesign is specced and waiting on five decisions.** `docs/BOARD_REDESIGN_SPEC.md` covers shop removal (upgrades bought by clicking the anatomy they apply to), a bigger map, and the synergy progenitor panel. Six of the eight shop rows map cleanly onto a click target; **two do not** — `Crypt` is a placement rather than an upgrade and belongs in the tower picker, and `Cytokine sensing` is a property of the signalling environment with no anatomical home (recommendation: the lymph node). Also open: more lanes vs deeper tissue (depth re-tunes all 40 rounds), and whether "click one host cell, upgrade every host cell" reads correctly on screen — which needs his eyes early, because nothing headless can judge it. | Director |
| 26 | **The synergy panel's flagship edge should probably not be the one proposed.** `docs/research/cell_synergy.md` adjudicated eleven edges: four are honest gates, one gates an upgrade tier, and **six would be lies as gates**. The rule: *licensing happens before the cell is a weapon, support happens after* — so a per-kill gate on a CTL is a fabrication (Bennett 1998: CTL effectors can act alone when killing), while a spawn gate is real. Two consequences for the Director: **helper T → B cell is SUPPORT in the gut**, not a requirement, because T-independent IgA is real there, and the genuine gut requirement is **dendritic cell → B cell** (Reboldi 2016, positional); and the γδ IEL and the plasma cell are licensed by the **epithelium**, not by another progenitor, so the panel needs a wall position or those two have no honest partner. | Director |
| 27 | **Bolus riders: pick an option.** Design spec and PIL mocks delivered (three options, true-scale renders). Recommendation is riders seated in the bolus silhouette, one clump per undelivered burst, tinted by species so you can see *what* is aboard, detaching and puffing on each burst. The occlusion bug underneath the complaint is already fixed in Sprint 41. | Director |
| 28 | **Cell upgrade-path graphics: pick an approach.** Design spec and mocks delivered at true panel pixel size. | Director |
| 29 | **Pale board sprites may be invisible on white UI tiles — including an icon Sprint 40 shipped.** `SpriteShapes.HostCell` (and the infected variants, and `Debris`) are finished with `ToSprite`, which bakes **no outline**, unlike the 14 sprites that go through `Finish(buf, strokePx)`. On the board the surrounding ground separates them; on a cream/white tile `Palette.HostHealthy` has almost nothing to separate it from `UiTheme.TileFill`. This affects the **Endosome trap** and **Glycocalyx** shop icons now. The design pass proposes tinting epithelium in an icon `GutWallQuiet` instead. **Not changed blind** — nothing headless in this project can judge contrast, so this needs the Director's eyes on the served build, and then a one-line tint change. | Director |
| 30 | **The neutrophil's trefoil nucleus reads as a face above ~30 px**, which the 48 px portrait in the upgrade panel already does today. The Director's standing art rule is no faces on cells. Flagged by the upgrade-path design pass; needs his eyes to confirm, then either a nucleus redraw or a smaller portrait. | Director |

**Also logged, lower priority:** the batch-size curve knobs (`EconomyTuning.BatchSizeBase`, `BatchSizeGrowthPerRound`, `RoundScript.MaxProceduralWallPressure`) cannot change anything in play — every past-40 round is clamped to the 90 ceiling. The helper T cell's in-node speed is not tunable at all (its walk is one hardcoded step; the field named for it turned out to drive the dendritic cell instead and was renamed `DcNodeFineTilesPerTick`). Eight tuning classes' `ResetToDefaults` are never called by runtime code, so a value a harness or a previous Editor run left in a mutable static can persist — eight one-line additions to `GameBootstrap`. `BoneMarrowManager.RegisteredTissueKinds` exists to stop the tower roster being hardcoded twice, and `TowerPickerView` hardcodes it anyway. And there is still **no restart path**: on defeat everything freezes permanently and the build must be relaunched.

**What Sprint 36 did about it:** made the *words* true wherever a true
sentence existed (the two warnings, the NeutAb and IgA rung lines, the
Complement and dsRNA shop lines), fixed the two that were plain defects
with no design question in them (Mucus turnover hatched "planned" while
wired since Sprint 19; wall-born daughters losing their species), and
wrote every profile line against the build rather than the design.

**What it did not do:** change a mechanic to match its description. Each
of 1, 2, 3, 6 and 7 is a balance change to a 40-round curriculum tuned
with the gap in place, and whether to build the mechanic or retire the
claim is a design decision. Row 1 is the one with no honest wording
available: the shop still says "viral entry".

> **Resolved in Sprint 40.** There was an honest wording — it just was
> not a wording. Once the Director asked for a real pass on viral entry
> and ruled out loss-of-function "quirks", the evidence pointed at a
> different *compartment* (the late endosome) rather than a different
> organism, so the row got a new mechanism, a new name and a working
> wire. Rows 1 and 11 are both closed; rows 21–23 are what it left.

## Open after Sprint 36 (2026-11-27)

1. **The "said but not done" table above** — build the mechanic or retire
   the claim, row by row. Recommended order: row 1 (the shop row sells
   something it does not do), then row 2 (A/E *E. coli* has one live trait
   where the roster promises three), then row 3.
2. **The Director's red pen on `TEACHING_CONTENT.md`.** Every profile and
   mechanism line is a first draft. Round messages are untouched and wait
   for the voice to be set.
3. **Playtest, eyes only:** is the profile legible and the right size; does
   the mechanism line read as a different kind of sentence from the
   effect; do the reveal thresholds (5 / 20 / 40%) arrive at a pace that
   feels like learning; are cholera and A/E rounds still winnable now
   that daughters breed true.
4. **The four Sprint 35 playtest questions were not answered in so many
   words** (curriculum as teaching, round 40, IgA perceptible, A/E
   *E. coli* distinguishable). The Director's report was "a great play
   session" and "I love the message setup".
5. **The ten organisms** and the colonic shortlist — still next in line,
   and now each needs a profile (strategy, three answers, a warning) as
   part of its definition of done.
6. `DcDebrisBiteReduction` is now written by nothing. Kept at zero for
   harnesses; delete it with the next pass over `AdaptiveUnitTuning`.

## Swept 2026-11-29 — the backlog pass the Director asked for

He could not playtest, so he asked for a sweep of "things you can solve".
The filter used: **fix it if the fix is correctness, performance or an
inaccurate comment; leave it if the fix requires a balance judgement, a
visual judgement, or a ruling he has not given.** Everything left is
listed with the reason, so nothing here is silently skipped.

Driven by a new sweep script over every `public static` mutable tuning
field (315 of them), looking for the project's signature defect.

### Fixed

- **A probability that depended on the player's refresh rate.** The dsRNA
  sensor row rolled `Random.value < chance` once per *rendered frame*
  (`SimulationTick(Time.deltaTime, …)` is called from `Update`), with no
  `deltaTime` anywhere. On a 144 Hz monitor the row fired about **2.4x as
  often** as on 60 Hz. Noted in row 5's "Also:" since Sprint 36.
  `DsRnaSelfDestructPerLevelPerTick = 0.004f` is now
  `DsRnaSelfDestructPerLevelPerSecond = 0.213751f`, which is
  `1 - (1-0.004)^60` — **the exact equivalent at 60 fps**, so the
  curriculum is untouched at the rate the number was authored for, and the
  value now means something a human can read ("~21% per second per
  level"). This was the ONLY frame-dependent roll in the codebase; the
  other fourteen `Random.value <` sites are either interval-gated,
  one-shot, or already use `GutWall.Probability(perSecond, deltaTime)`,
  which is the idiom this fix was made to match.
- **The antibody pool was never prewarmed.** `AntibodyTuning.PoolPrewarm
  = 48` has existed since Sprint 23, with a doc comment reasoning out the
  number, and **nothing read it** — while `BuildAntibodyPool`'s own
  comment says antibodies are "the smallest, most numerous objects on the
  board". So a few dozen GameObjects were instantiated lazily during the
  first heavy IgA round: a frame spike at the busiest moment, which is the
  cost CLAUDE.md's non-negotiable "pool from first implementation" rule
  exists to prevent. Now wired, using the same get-then-release idiom as
  `BaseCompartmentRenderer.MakePool`. **No gameplay effect** — it changes
  when memory is allocated, not any number the simulation reads.
- **A dead value that shadowed a live one.** `AntibodyTuning.SecretionIntervalSeconds`
  was read by nothing, and its name and doc comment described exactly what
  the real per-unit field does (`UnitProfile.AntibodySecretionIntervalSeconds`
  → `UnitLifecycleTuning` → `SearchUnit.cs:602`, which is also what the
  plasma cell's IgA upgrade row writes). Anyone tuning secretion rate
  would have changed the global, seen nothing happen, and had no way to
  tell the knob was decorative. **Deleted**, not wired: secretion is
  per-cell and per-tower-upgradeable, so a process-global is the wrong
  shape even if something read it.
- **`Sprint41Verification` grew Parts 7 and 8** to guard both: that one
  second of dsRNA exposure is identical at 30, 60 and 144 fps, and that
  every remaining `AntibodyTuning` field has a reader.

### Examined and deliberately NOT fixed, with the reason

| Item | Why it was left |
|---|---|
| **`SpeciesProfile.FlushResistance`** (rows 2, 19) — A/E *E. coli* at 2.2, **zero readers** | Confirmed dead. Wiring it makes A/E *E. coli* resist sloughing and IgA, which is a difficulty increase on a tuned round; retiring the claim is a copy change. **Both are the Director's.** |
| **`SpriteShapes.SloughWave`** (row 19) — drawn, referenced nowhere | Wiring it puts a new visual effect on screen that nobody has approved and nothing headless can judge; deleting throws away purpose-drawn art. **Needs his eyes.** |
| **`AdaptiveUnitTuning.DcDebrisBiteReduction`** (item 6) — "delete with the next pass" | **Deleting it would delete a regression guard.** `Sprint36Verification.cs:585` asserts "the row it replaced no longer writes anything" — the field being permanently zero *is* the invariant that check pins. It is read on a live path (`AdaptiveUnitTuning.cs:79`) where it is a no-op precisely because nothing writes it. Leave it until that check is replaced on purpose. |
| **`KnowledgeLicence.PerSpeciesRecognition`** (row 20) | Its own doc says the Director "was asked and has not ruled". |
| **Neutrophil degranulation "kills outright"** | Measured: burst is `ContactDamagePerHit (1) × DegranulationBurstMultiplier (3)` = **3**, against `HostCellMaxHealth = 10`. So a full-health infected cell **survives** a degranulation burst, and the design intent stated in `SearchUnit.Degranulate`'s own comment — that hitting the host cell is how the burst reaches an intracellular infection — does not actually work. The comment is corrected to say what the numbers do. **Raising the burst is a balance change and stays his.** |
| Rows 1–7, 11–23 | Already triaged as Director decisions: build-the-mechanic-or-retire-the-claim, or balance changes to the tuned 40-round curve. |
