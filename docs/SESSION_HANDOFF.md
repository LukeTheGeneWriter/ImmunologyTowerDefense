# Session Handoff — 2026-11-27 (after Sprint 36)

A checkpoint written by the head session. **This is a living file:
overwrite it at the next checkpoint rather than accumulating dated
copies.** It is not one of `WORKFLOW.md` §3's canonical docs; if it
contradicts `SPRINT_PLAN.md`, `ENGINE_STATUS.md` or `INTERFACE.md`, those
win.

## START HERE — two things, in this order

### 1. The biology has not been fact-checked. Do it first.

Sprint 36 wrote **~40 new sentences of teaching copy** — 25 upgrade
mechanisms, 8 shop mechanisms, 6 pathogen strategies and 15 "what works"
lines — and **only one of them has been checked against the literature**
(the fascin line: Zeyn et al., *Cancers* 2022,
[doi:10.3390/cancers14112738](https://doi.org/10.3390/cancers14112738)).

A literature pass was dispatched and **was stopped by a safety filter
before it reported** (`[bio]`, request `req_011ChTVv5byRU8FwBJRU77rq`).
The same filter covers this session, so a fresh session or a different
model has to do it. **Tell the Director this before he reads the copy** —
he is a gene writer and has corrected the project's biology repeatedly
(`verify-biology-against-literature`); handing him unverified prose as if
it were checked is the one thing that would waste his time.

Everything to check is collected in **`docs/TEACHING_CONTENT.md`**, which
is generated from the three source files and exists for exactly this. The
lines flagged there as least certain: the neutrophil Mcl-1 lifespan
figure, MARCH1 and pMHC-II stability, eosinophil support of plasma cells
(possibly refuted in 2018), γδ IELs and occludin, KGF-1 in the intestine,
IL-15 and coeliac disease, and "a cholera vaccine's protection is IgA".

### 2. Then serve the build and let the Director play

```
tools/serve_webgl.py        # → http://localhost:8000
```

The Sprint 36 build is made. **Nothing built this sprint has been seen
running by a human**, and the harness explicitly cannot help: batchmode
runs no layout pass, so nothing in 1,146 checks can tell legible from
illegible.

**What to ask him:**

- **The profile** — is it the right size, is it legible, does it say
  enough? It is 540 px with four sections.
- **The reveal pace.** Answers appear at 5 / 20 / 40% knowledge, i.e.
  one, about three, and about five teaching meetings. Guesses. Does
  earning them feel like learning, or like being made to wait?
- **The mechanism line** — does it read as a *different kind* of sentence
  from the effect above it? That is what the blue and the left rule are
  for.
- **Cholera and A/E rounds are harder now** and were deliberately not
  re-tuned: daughters born on the wall used to lose their species, so
  every *Vibrio* daughter was a plain gut bacterium with no toxin. Are
  those rounds still winnable?
- **Fascin** — buy it on a dendritic-cell niche and watch the node. Can
  you see one DC holding two or three T cells at once?
- The four questions from Sprint 35 are still formally open (curriculum
  as teaching, round 40, IgA perceptible, A/E distinguishable). His
  Sprint 35 report was "a great play session" and "I love the message
  setup", which is evidence but not an answer to any of the four.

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
   claim, row by row. Row 1 first: the "Harden vs viral entry" shop row
   sells something it does not do, and there is no honest rewording that
   keeps its name.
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
