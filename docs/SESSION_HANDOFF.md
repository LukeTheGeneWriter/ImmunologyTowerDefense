# Session Handoff — 2026-11-29 (after Sprint 41)

A checkpoint written by the head session. **This is a living file:
overwrite it at the next checkpoint rather than accumulating dated
copies.** It is not one of `WORKFLOW.md` §3's canonical docs; if it
contradicts `SPRINT_PLAN.md`, `ENGINE_STATUS.md` or `INTERFACE.md`, those
win.

## SPRINT 41 — he played, and four things came back

**He has now played.** That retires the standing "nothing has been seen by
a human" warning for everything up to Sprint 40. His report produced four
fixes, two design specs, one literature pass and a board-redesign spec
awaiting his decisions.

**Three of his four defects shared one shape: a mechanism built correctly,
then placed where nothing could reach it.** Worth carrying forward as a
thing to look for.

- **Viruses could not cost a life** — mechanism present since Sprint 30,
  trigger twelve tissue rows from where infection starts. Measured 0/6
  foci reaching base, now 6/6. See `InvasionTuning.VirusDisseminationDepthCells`.
- **"Cytotoxic T cells are still under construction"** — they shipped in
  Sprint 23. He saw the locked state, because knowledge moved in exactly
  one place and he had bought no upgrades.
- **The dead corner** — every pathogen entered at one lane and rolled
  adhesion per step, so adhesion was a survival process.
- **No game-over screen** — now `GameOverView` + `RunDiagnosis`, with a
  Play again button.

### Two things to check FIRST on the next build

1. **Click Play again.** It reloads the scene. The reset path is asserted
   by reflection (all fourteen tuning statics + `RoundClock`), but no
   harness exercises a real scene reload. If a second run starts holding
   the first run's upgrades, that is where to look.
2. **Read the game-over screen.** Built from C# with no layout pass in
   batchmode — its size, wrapping and whether the diagnosis sentence
   reads are completely unverified.

### What is waiting on him (BACKLOG rows 24-28)

- **Row 24, the one that affects balance:** spreading lumen entry lowers
  *total* adhesion, because adhesion is rolled per step and a pathogen
  entering midway has fewer rolls left. Distribution fixed, volume
  softer. `LumenEntrySpreadFraction = 0` reverts exactly.
- **Row 25:** `docs/BOARD_REDESIGN_SPEC.md` — shop removal, bigger map,
  synergy panel. Five decisions listed at §4. Two shop rows do not map
  onto a click target and need a ruling.
- **Row 26:** `docs/research/cell_synergy.md` — eleven edges adjudicated,
  36 citations resolved. **His own example is the weaker edge:** helper
  T → B cell is *support* in the gut, not a requirement; the real gut
  requirement is dendritic cell → B cell. And two cells are licensed by
  the epithelium, not by another progenitor.
- **Rows 27-28:** pick an option from the two design specs in
  `docs/design/`.

## START HERE — the Director plays, and reads two files

### 1. Serve the build and let him play

```
tools/serve_webgl.py        # -> http://localhost:8000 (8001 if his uvicorn holds 8000)
```

**The Director has now played** (Sprint 41 is his feedback, applied). What
remains unseen is Sprint 41's own work -- the game-over screen, the Play
again button, and whether spreading lumen entry fixes the dead corner to
the eye. The harness explicitly cannot help: batchmode runs no layout pass, so
nothing in 1,357 checks can tell legible from illegible. Sprint 39 did a
seven-agent correctness pass specifically to clear the way for that
session: two defects that would have ended a 40-round run are fixed, and
one dead upgrade is live for the first time (see `ENGINE_STATUS.md`).

**Sprint 40 then reworked one shop row on the Director's instruction, and
it moves the curve.** "Harden vs viral entry" is now the **Endosome
trap**: it finally affects viruses at all (its multiplier's only read had
been the intracellular-*bacterium* entry roll), and that multiplier was
removed from the bacterium roll. So **rotavirus rounds and
intracellular-bacterium rounds will not play as they did** -- the first
harder for the pathogen, the second easier. The trap also compounds on
chain spread, so its strength is super-linear in its level; it is floored
and capped for that reason. One constant reverts it:
`HostDefence.EndosomeTrapCutPerLevel = 0f`. Full reasoning and citations:
`docs/research/viral_entry.md`.

**What to ask him:**

- **The profile** - right size, legible, says enough? 540 px, four
  sections.
- **The reveal pace.** Answers appear at 5 / 20 / 40% knowledge, i.e.
  one, about three, and about five teaching meetings. Guesses. Does
  earning them feel like learning, or like being made to wait?
- **The mechanism line** - does it read as a *different kind* of sentence
  from the effect above it? That is what the blue and the left rule are
  for. Several got longer in Sprint 37 when a vague word was replaced by
  a measured number.
- **Cholera and A/E rounds are harder** since the Sprint 36 daughter-
  species fix and were deliberately not re-tuned. Still winnable?
- **The Endosome trap** (new, Sprint 40) - buy a level or two before a
  rotavirus round. Does the slowdown read on screen? And does the *copy*
  land: can he tell that the virion is being swallowed and held rather
  than kept out? That distinction is the whole teaching point and it is
  the thing a harness cannot check.
- **Does the trap want a drawback?** `BACKLOG` row 21 has a cited one
  (25HC depletes cholesterol; cholesterol is a mitogen for intestinal
  stem cells, so the trap should slow the crypt repaving). It was left
  unbuilt because it is his balance call.
- **Fascin** - buy it on a dendritic-cell niche and watch the node. Can
  you see one DC holding two or three T cells at once? (The literature
  says a real DC engages **more than ten** simultaneously, on its
  dendrites.)
- The four questions from Sprint 35 are still formally open (curriculum
  as teaching, round 40, IgA perceptible, A/E distinguishable).

### 2. The two files that need his pen

**`docs/TEACHING_CONTENT.md`** - every teaching sentence in one place,
now literature-checked. He asked to set the voice together and he has
not yet. Round messages are still untouched, waiting for it.

**`docs/LITERATURE_PASS.md`** - what the fact-check found, with
citations. Three items in it are his call, not copy edits:

1. **Two upgrade names changed**, because the old name was the false
   part: `Eosinophil-supported niche` -> `Tissue survival niche` (via
   `Stromal survival niche`, which Sprint 38's dedicated pass also
   retired - "stromal" named the wrong tissue, the gut source is the
   epithelium), and `IL-15 priming` -> `IL-12 and IL-18 priming`. A
   rename is player-facing; he may prefer a different word.
2. **`BACKLOG.md` row 8: the macrophage kill-budget is biologically
   inverted.** A macrophage is not used up by eating - digesting a corpse
   primes it. Suggested shape is a cooldown instead of a kill count. It
   is a balance change to a tuned 40-round curve.
3. ~~**Row 1 of "said but not done" is still unresolved**~~ **CLOSED in
   Sprint 40.** It is now the endosome trap, wired to both virus paths.
   The premise that defeated it for ten sprints - that no honest wording
   existed - was wrong because everyone, including us, kept looking for a
   defence at the membrane. The evidence was one compartment further in.

## What Sprint 36 was

The Director's playtest notes, in full, are in `PLAYTEST_LOG.md`. He
asked for a pathogen **profile** where the repeated knowledge ladder was,
click-away to close it, board labels to stop drawing over menus, and the
**mechanism** behind each upgrade — with fascin-bundled dendrites as the
worked example. All four shipped. `SPRINT_PLAN.md` has the detail.

### The thing to carry forward above all else

**Writing true teaching copy is an audit, and it found more than any
harness has.** The profile's rule was "name only what has a real effect
on *this* species", which meant tracing all eight towers, eight shop rows
and five knowledge rungs to the code that applies them. That turned up
**seven places where the game already told the player something it does
not do**, plus two plain bugs — with thirty-odd harnesses green
throughout.

Why they were all green: **every harness asserts that a value exists or
is returned. None asserts that the sentence describing it is true.** A
description is a claim, and nothing in this project was checking claims.
That is the ninth instance of the standing pattern and the first where
the unconsumed value was *a promise to the player*.

The seven are listed in `BACKLOG.md` → "Said but not done". Wording was
corrected wherever a true sentence existed; **no mechanic was changed to
match its description**, because each is a balance change to a 40-round
curriculum tuned with the gap in place. That is a Director decision, and
it is item 1 in the queue below.

### Two bugs fixed, one of which changes difficulty

1. **Wall-born daughters lost their species.** `SpawnDaughterOnWall`
   passed only the parent's *class*, and a bare class resolves to the
   generic — so daughters of *V. cholerae* and A/E *E. coli* were plain
   gut bacteria: no toxin field, no appetite for inflammation, the wrong
   sprite, and the wrong antigen on the debris they left. **Knowledge is
   per species, so a cholera round mostly taught the player about
   something else.** Fixed; not re-tuned.
2. **Mucus turnover was hatched "planned"** and told the player buying it
   did nothing. Wired since Sprint 19. It does need a Crypt — goblet
   sloughing only fires at crypt lanes — which the row now says.

## Which machine are you on?

| | Windows | Linux (CachyOS) |
|---|---|---|
| Clone | `C:\Users\lukef\ImmunologyTowerDefense` | `~/Projects/Biotech/ImmunologyTowerDefense` |
| Shell | PowerShell | fish (scripts are bash, run directly) |
| Unity | `C:\Program Files\Unity\Hub\Editor\6000.6.4f1\Editor\Unity.exe` | `~/Unity/Hub/Editor/6000.6.4f1/Editor/Unity` |
| Run harnesses | `Unity.exe -batchmode -quit -projectPath game -executeMethod <X>`, then grep the log | `tools/unity.sh verify` (27 methods) |
| Build / serve WebGL | `BuildScript.BuildWebGL`; `powershell -ExecutionPolicy Bypass -File tools\serve_webgl.ps1` | `tools/unity.sh webgl`; `tools/serve_webgl.py` → http://localhost:8000 |
| Look at sprites | — | `tools/unity.sh SpriteShapeDump.DumpAll` → `_spritedump/` |
| Look at the UI tree | — | `tools/unity.sh UiTreeDump.DumpAll` → `game/Logs/ui_tree.txt` |

**`git pull` before doing anything.** GitHub is the only sync point.
**The Windows machine still needs Unity `6000.6.4f1`** (via the Hub, with
"Web Build Support") before it opens the project.

**New environment trap, hit this sprint:** the Unity Personal licence
lapses if the Hub has not been opened for a few weeks, and batchmode then
reports CRASH for *every* method, which looks like a broken project.
`CLAUDE.md` → Linux machine has the tell and the one-minute fix.

## Open, in priority order

Full detail in `BACKLOG.md` → "Open after Sprint 36".

1. **Fact-check `TEACHING_CONTENT.md`** (above), then the Director's red
   pen on it. Round messages are untouched and waiting for the voice
   those lines set.
2. **The "said but not done" table** — build the mechanic or retire the
   claim, row by row. ~~Row 1 first.~~ **Row 1 closed in Sprint 40** (it
   became the endosome trap); start at row 2, A/E *E. coli*'s
   `FlushResistance` pedestal, which has zero readers.
3. **The ten organisms** (`ROSTER_EXPANSION_SPEC.md`) or the colonic
   shortlist (*Entamoeba* first). Each now needs a profile — strategy,
   up to three answers, a warning — as part of its definition of done.
4. **Nothing asserts on UI layout.** Unchanged since Sprint 35, and this
   sprint added three more surfaces that only an eye can judge.
5. Re-tune cholera and A/E rounds **after** he has played them, not
   before.
6. `AdaptiveUnitTuning.DcDebrisBiteReduction` is now written by nothing.
   Kept at zero for harnesses; delete it with the next pass.

## Traps worth carrying forward

- **A claim the harness cannot reach is a claim nobody is checking.** Every
  one of Sprint 39's worst findings sat behind a missing accessor: the
  catalog row count had no assert (and a comment falsely claiming one), the
  `FieldLabel` strings were withheld from `UpgradeAudit`, and the tower
  picker blurbs were not exposed at all -- which is how "the cell survives"
  stayed live at the point of purchase for a month after being retired.
  **When you add a player-facing string or a claim about the code, expose it
  to the harness in the same commit.**
- **The bug class has evolved.** "A value produced and never consumed" is now
  mostly harmless residue. The dangerous variant is **a value aimed at the
  wrong consumer** -- it exists, it is read, and it is wrong only about
  *whom* reads it. `ViralEntryMultiplier` buffs bacteria instead of viruses;
  `LymphocyteFineTilesPerTick` drove the dendritic cell. No existing harness
  shape catches this.
- **Two comments stated their own behaviour backwards**, and both would have
  misled the next reader into a real mistake. If you change an emission path
  or a shop wiring, change the header in the same edit -- a confidently
  wrong comment is worse than none.

- **A bulk fact-check does not check its own corrections.** Sprint 38
  took one row that Sprint 37 had just fixed and found **two more errors
  in the replacement sentence**, plus a third wrong name. Five agents
  across 41 claims caught the wrong cell type and moved on; nobody looked
  at whether the new wording named the right tissue or picked the right
  side of a live controversy. **After a swarm, the rows the swarm changed
  are the ones no one has checked.** Breadth and depth are separate jobs.
- **Resolve every DOI against PubMed, including one you typed a minute
  ago.** Four of five DOIs written from memory into a code comment this
  sprint were wrong. The project rule caught all four. It is not
  ceremony.
- **"Remove it if the evidence isn't there" is real permission, and the
  answer is still usually keep-and-fix.** He said that about the IgA
  niche; the niche turned out to be better evidenced than the sentence
  describing it. Say which way it went, explicitly, either way.
- **A green harness is not a true sentence - and now there is one that
  checks a sentence.** `Sprint37Verification` holds a blocklist of 17
  retired claims and asserts each is absent from every teaching surface.
  It cannot check truth; it makes a correction durable. If you retire a
  claim, add the phrase and the reason there and the evidence in
  `LITERATURE_PASS.md`. If the literature moves and you want a claim
  back, delete its entry and say why - **do not soften the match so it
  passes.**
- **Five agents reading papers found nine errors that 1,146 checks could
  not.** The fact-check is not optional polish on teaching copy; it is
  the only thing that can catch this class of defect. Budget it into any
  sprint that writes player-facing biology.
- **Give a fact-checking agent the surrounding context, not a bare
  sentence.** One agent "corrected" *"They eat the dead as well as the
  living"* as unsupported, having read "they" as the bacterium when it
  means the macrophages - efferocytosis, which another agent in the same
  run verified. No change was made. A confident correction of something
  true is the failure mode of checking excerpts.
- **A safety filter is a property of the model, not the task.** Sprint 36
  had this pass stopped mid-flight on one model and reported that
  honestly rather than guessing at the biology. It ran clean on Opus with
  the same briefs. If a legitimate pass is refused, say so and hand it on
  - do not substitute training knowledge for a literature check and call
  it checked.
- **A green harness is not a true sentence.** The newest one: a
  description of a mechanic is a claim nobody was checking. If you add
  player-facing text this sprint, trace the value it describes to the
  line that reads it — `grep` for the field name and look at how many
  call sites come back. `FlushResistance` returns exactly one: its own
  declaration, after six species set it and a warning promised it.
- **Measure before you believe a handoff — including this one.**
- **Replace a harness check that owns a decision; do not edit it.**
  `Sprint18Verification` asserted that DC upgrade row 2 is the
  debris-bite row. The Director replaced that row, so the check was
  rewritten rather than renumbered. **Sixth instance.** Its replacement
  buys through the catalog's own cap, because "and no further" is a claim
  about the cap and the harness's own `Buy()` helper passes cap 0.
- **A harness that rejects your change may be right.**
  `Sprint35Verification` failed the rewritten A/E *E. coli* warning for
  no longer being phrased as a negative — §4.3's rule, asserted as a
  property of the text rather than a spot check. The warning was
  rewritten again, and the rule held.
- **In batchmode `Time.unscaledDeltaTime` is zero**, so anything that
  waits for an animation never arrives. The profile first read the
  knowledge card's eased number and saw 0% forever. The fix was not a
  harness workaround: a profile should state what is *known*, which is
  the ledger, not what the card has finished animating to.
- **Assert on text that is unique to the thing you are asserting
  about.** "The answer is not on screen yet" was first checked by the
  answer's title, and "Secretory IgA" is both an answer and a rung chip.
- **`GameBootstrap` creates many ROOT GameObjects.** A harness that
  destroys only its own bootstrap object leaves an entire parallel game
  in the scene. `Sprint36Verification.Booted` records the scene's roots
  and takes down everything that appeared, same as Sprint 35's.
- **UI Toolkit paints siblings in order, so a dock's index under the root
  *is* its depth.** The organ tags drew over every menu because they were
  added to the float layer after the panels. There is now a
  `world-label-layer` as the first dock, and the rule is in
  `UI_STYLE_GUIDE.md`: a thing that annotates the board is never in the
  float layer.
