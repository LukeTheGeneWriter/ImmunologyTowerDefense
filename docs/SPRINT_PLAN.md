# Sprint Plan — Sprint 36 (opened and closed 2026-11-27)

Director, after playing the Sprint 35 build:

> *"I had a great play session. Here are some notes: the pathogen
> knowledge setup in the bottom left is great, but each time we click a
> pathogen, it gives us the same scale for knowledge rewards. Lets have a
> pathogen profile there instead. Also, you have to click the same
> pathogen to close the menu, it should just go away if you click
> somewhere else. We also have some floating labels like the lymph node
> and bone marrow slot buy that layer on top of menus. I love the message
> setup but we'll work together on the actual content so we can make it
> feel like teaching. We'll explain pathogen strategies and what upgrades
> work well against them so we can highlight the beauty of human
> immunology and a student can see why we have certain features of our
> immune systems. I also think we may want to highlight the mechanisms
> behind certain upgrades. Like a dendritic cell upgrade that expands the
> number of T cells it can dock with would be explained by 'Fascin
> bundles the cytoskeleton to create dendrites and expand surface area
> for immune crosstalk'"*

Sprint 35's plan and outcome are in git (`590119e`) and `CHANGELOG.md`.

---

## Scope

**Teaching, and the three interaction faults in front of it.** The
playtest validated Sprint 35's messaging surfaces ("I love the message
setup"), so nothing in them was touched; what it rejected was what a
knowledge card *opens*, and two ways the UI got in its own way.

| Strand | What |
|---|---|
| A | The pathogen profile, unlocking as you learn |
| B | Click-away, and labels under the menus |
| C | The mechanism behind every upgrade |
| D | Fascin-bundled dendrites — the Director's worked example, built |
| E | What the audit behind A found: two bugs fixed, seven claims corrected |

## The forks, and his answers (`AskUserQuestion`, 2026-11-27)

1. **How much profile, and when?** → *Unlocks as you learn.* Strategy and
   the warning from the first sighting; the answers revealed as that
   species' knowledge rises.
2. **Where does the mechanism line go?** → *Always visible*, over
   hover-to-reveal and over shown-after-purchase.
3. **Fascin — build it?** → *Replace an existing DC row*, keeping the
   dendritic cell at three upgrades. (He was offered a fourth row; he
   chose the swap.)
4. **How do we write the content?** → *The head drafts all of it, he
   red-pens.* Hence `docs/TEACHING_CONTENT.md`.

## A. The profile

The defect was exactly as he described: six cards opened six copies of one
table, differing only in which rows were ticked. What a card can say that
nothing else can is what **this** organism does and what answers it.

- **Strategy** from the first sighting, two or three sentences.
- **What works against it** — up to three answers, revealed at 5 / 20 /
  40% knowledge, i.e. one, about three, and about five teaching meetings.
  A locked line says an answer exists and what will earn it, never what it
  is: §4.3's "a positive hint deletes the puzzle" survives, and the
  positive half becomes something the immune system *learns*.
- **What will not** — the debut card's negative, kept where it can be
  re-read.
- **The ladder, compressed** to five chips. What a rung *does* moved to
  the unlock ribbon, said once when it is earned rather than on every
  click. The ribbon's dwell went 3.6 s → 5.4 s because there is now a
  sentence to read.

Two decisions taken without asking:

- **A revealed line stays revealed if knowledge later falls.** The view
  keeps the best figure it has seen. Un-teaching a fact the player has
  already read would be a lie about what they know. Reverse by reading
  the ledger directly in `RefreshExpanded`.
- **The profile reads the ledger, not the card's animated number.** The
  card's figure waits for its "+8%" token to land; knowledge changed when
  the match happened.

## B. The two interaction faults

- **Click-away.** A press on the board, Esc, or the close button shuts the
  profile. A press on the ribbon does **not** — it may be a click on
  another card (which switches profile) or the start of a drag-scroll.
  The rule is a pure static function, `ProfileClosesOnPress`, because the
  pointer that feeds it is not reachable headlessly and the rule is.
- **Labels over menus.** The organ tags and the marrow price chip were
  added to the float layer *after* the panels, so they drew over them; the
  band tabs had the same fault one dock lower. There is now a
  `world-label-layer` as the first dock under the root. **A thing that
  annotates the board is never in the float layer.**

## C and D. Mechanisms, and fascin

`Row.Mechanism` is a **required constructor argument** next to the effect
it explains — a parallel name→mechanism table would be two lists kept in
agreement by hand, the shape behind three of Sprint 35's bugs. All 25
tower rows and all 8 shop rows have one; 11 px in `AccentLip` with a 3 px
accent rule, so it reads as a different kind of sentence from the effect.

**Fascin replaced "Limited lysosomal proteolysis"** — the weakest of the
three DC rows, because its entire benefit went to a *different* tower
(more debris left for macrophages), so buying it changed nothing the
player could see that cell do.

It needed a real mechanic, not a label. `INodeVisitor` gained
`MaxConcurrentPairings`, and `LymphNode.FormPairs` now asks whether a
visitor has a **free dock** rather than whether it is busy; a visitor is
released only when its last docking resolves. At capacity 1 this is
exactly the old rule, which is how the change was kept safe.

Measured, not asserted: a cargo of four presentations takes four pairing
windows at one dock and **under half the time** at three, and teaches
**exactly the same amount**. The upgrade buys time, not knowledge.

One correction to the Director's wording: fascin bundles **actin
filaments**, not the cytoskeleton at large. The rest of his line is
confirmed (PubMed: Zeyn et al., *Cancers* 2022).

## E. What writing true copy turned up

The profile's rule — name only what has a real effect on *this* species —
meant tracing eight towers, eight shop rows and five rungs to the lines
that apply them. A dispatched read-only audit did the tracing; six of its
claims were re-derived by grep before anything was built on them.

**Two plain bugs, fixed:**

1. **Wall-born daughters lost their species.** `SpawnDaughterOnWall`
   passed only `classOverride`, and a bare class resolves to the generic —
   so every daughter of *V. cholerae* or A/E *E. coli* was a plain gut
   bacterium: no toxin, no appetite for inflammation, the wrong sprite,
   and the wrong antigen on its debris. Knowledge is per species, so a
   cholera round mostly taught the player about something else. **Both
   rounds are now harder and are deliberately not re-tuned** — the
   Director plays them first.
2. **Mucus turnover was hatched "planned"** and told the player buying it
   did nothing. Wired since Sprint 19. It does need a Crypt, which the
   row now says.

**Seven claims that did not match the code** are in `BACKLOG.md` → "Said
but not done". Wording was corrected wherever a true sentence existed
(both warnings, the NeutAb and IgA rungs, the Complement and dsRNA shop
rows, and the inert-rung rule, which marked only *Vibrio* when no large
bacterium ever enters a cell). **No mechanic was changed to match its
description:** each is a balance change to a curriculum tuned with the gap
in place, and that is the Director's call.

## Stopping points — deliberately not done

- **The biology is not independently fact-checked.** A literature pass was
  dispatched and stopped by a safety filter before reporting. Only the
  fascin line is verified. First item next sprint.
- **Round messages untouched**, per the Director's "we'll work together".
- **None of the ten organisms.** Each now needs a profile as part of its
  definition of done.
- **No layout assertions**, same honest limit as Sprint 35.

## Verification

`Sprint36Verification`, **160 checks** in ten parts, including the profile
read off the live tree at four knowledge levels and the multi-docking
measured through the real `LymphNode`.

**Two harnesses caught this sprint's changes, which is the system
working:**

- `Sprint35Verification` rejected the rewritten A/E warning for no longer
  being phrased as a negative. The check was right; the warning was
  rewritten again.
- `Sprint18Verification` asserted that DC row 2 is the debris-bite row — a
  **decision**, not a behaviour. **Replaced, not edited to pass**, which
  is the sixth instance of a harness owning a number it is not testing.
  Its replacement buys through the catalog's cap, because "and no
  further" is a claim about the cap.
