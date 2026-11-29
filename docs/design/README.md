# Design specs and mockups

Specs the Director red-pens before anything gets built, with PIL-rendered
mockups beside them. This is the "spec + mocks → Director decisions → inline
build" loop that has worked better than building first.

**Mockups here are PIL renders, not screenshots of the game.** They use the
real palette values read out of `game/Assets/Scripts/Rendering/Palette.cs`,
but they are a proposal, not a capture. Nothing headless in this project can
judge legibility, so anything in here that claims to read well at a given
size is a claim awaiting the Director's eyes.

Each mock directory keeps the Python that generated it, so a render can be
regenerated or adjusted rather than redrawn by hand. Run them isolated:
`python3 -I make_panel.py`.

## Open specs

| Spec | Asked for | Status |
|---|---|---|
| `bolus_riders/` | "the bolus kinda just spawns pathogens in but maybe we can have them visibly riding it before puffing off" | **3 options mocked, awaiting a pick** (BACKLOG row 27) |
| `upgrade_path_graphics/` | "I'd also like to add graphics to the cell upgrade paths" | **Mocked at true panel pixel size (44×44), awaiting a pick** (BACKLOG row 28) |

Each spec ends with open questions for the Director. The upgrade-path spec
has five (44 vs 56 px, rail vs pips, the gold MAX edge, the trade-off line,
the neutrophil nucleus); the bolus spec has a three-way option pick.

## One claim from these passes that did NOT survive checking

The upgrade-path pass reported that `Palette.Macrophage` and
`Palette.Neutrophil` "are read by nothing", which would have made them an
instance of this project's signature bug. **They are read** —
`GameBootstrap.cs:336-337` assigns them into `macrophageProfile.Color` and
`neutrophilProfile.Color`, and `BoneMarrowManager.GetKindColor` returns
`UnitProfile.Color`, so the chain Palette → profile → renderer is intact.
Recorded here because the finding was specific and plausible and still
wrong, which is the normal failure mode of a fresh agent reading an
unfamiliar codebase: it traced two of the three links.

## One thing worth reading even if you skip the specs

The bolus pass found a **rendering bug underneath the aesthetic
complaint**. The bolus sprite is 1.4 cells wide and was drawn at
`sortingOrder = 22`, above pathogens at 20, while `SpawnFromFood` lands its
cargo in the bolus's own lane within one cell of the wall — so a large share
of every burst materialised *underneath the delivery vehicle*. The pathogens
were not appearing from nowhere; they were appearing behind something.

Fixed in Sprint 41 (the bolus now draws at 19, behind its cargo)
independently of whichever riding animation is chosen. Worth noting as a
pattern: "it looks wrong" was a bug report, and asking for an animation
would have layered an animation over a sorting error.
