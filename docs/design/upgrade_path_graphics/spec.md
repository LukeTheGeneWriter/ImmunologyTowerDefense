# Graphics for the cell upgrade paths — spec + mockups

Status: **proposal, 2026-11-29. Nothing here is implemented, and no C# has
been written into the project.** This is for the Director's red pen.

Brief, in his words from today's playtest: *"I'd also like to add graphics to
the cell upgrade paths."* Today every progenitor upgrade row in
`UpgradePanelView` is text only — name, effect, mechanism, pips, price, BUY.

Everything proposed here is drawn with `UiTheme.Layer(...)` over existing
`SpriteShapes`, which is the same idiom `ShopView.Icon` already uses. No image
assets, no `.uxml`, no `.uss`.

---

## 0. The number that governs everything: 44 px

`UpgradePanelView.cs` sets `Root.style.width = 400` (Sprint 36: 360 → 400,
"the mechanism line needs the measure"). `UiTheme.Card(10)` puts a 3 px ink
border and 12 px of horizontal padding inside that, so the row's **content
width is 370 px** at the 1920×1080 UITK reference.

The panel already defines three icon sizes and no fourth:

| Thing | Size | Where |
|---|---|---|
| `UiTheme.Pips` level dot | **12 px** | `BuyRow`, one per cap level |
| price chip | 22 px tall | `UiTheme.Chip` |
| kind portrait | **48 px** disc, art at 39 px | `UpgradePanelView` header |
| (shop tile icon, for scale) | 56 px | `ShopView.IconSize` |

**There is no upgrade-row icon size today — this spec proposes 44 px.** The
icon is a 44 × 44 rounded tile (`TileFill`, 2 px `Edge`, radius 8,
`overflow: Hidden`) with the composition laid out in a 44 px box, which is
exactly what `UiTheme.Layer`'s `boxSize` argument means. It sits in a 54 px
left gutter (44 + 10), leaving **316 px of text measure** for the name and
effect and **307 px** for the mechanism line inside its 3 px rule and 6 px
pad. Every PNG in this folder is rendered at those true pixels, with the
shipped `ImmunoSans` face, not blown up.

Why 44 and not something else — see `icon_size_study.png`, which is the same
five compositions at 28 / 32 / 40 / 44 / 56 true px:

- **28 and 32 px** lose the third layer entirely. A 0.26-scale granule
  cluster is 8 px; at 32 px box it is 4 px of mush. Two-layer icons survive;
  the sixteen three-layer ones do not.
- **40 px** is the floor at which all three layers still separate.
- **44 px** is the first size where the *operator* (the small mark in the
  corner) is a readable 15–18 px while the subject stays ≥ 24 px. It is also
  the size at which a 44 px gutter costs the mechanism line nothing it
  cannot afford (see §6).
- **56 px** (the shop size) reads better still, but takes the mechanism
  measure to 295 px and pushes the longest mechanism lines from 3 to 4
  wrapped lines, growing every panel. 56 is the fallback if the Director
  wants the art louder and will pay ~30 px of panel height for it.

---

## 1. The visual system: one subject, one operator

A 44 px tile holds **two ideas and no more**: who, and what changes.

- **The subject** (the large layer, 0.5–1.0 of the box) is *what the upgrade
  acts on*. Usually the cell itself; sometimes the thing it acts on (a dying
  cell, an infected cell, the gut wall, an antibody) when that is what the
  mechanism is about.
- **The operator** (0.3–0.45 of the box, or the subject repeated) is *what
  changes*. It is drawn from a closed vocabulary of eleven marks, and each
  mark means one thing everywhere in the panel.

The mechanism string is the brief. `Row.Mechanism` already states, for every
row, the one fact of cell biology behind the upgrade; the graphic's job is to
make that fact the thing you see first, and the "tell" column in §5 names
which fact each icon spends its contrast on.

### 1.1 The operator vocabulary

See `operator_vocabulary.png` (and `..._zoom2x.png`). One mark, one meaning:

| Mark | Drawn as | Means | Rows using it |
|---|---|---|---|
| **reach** | `KnowledgeRing` at full box, `Accent` α0.6, with the target on its rim | one tile further out | 2 |
| **speed** | `IconChevrons` ★ behind the cell, `Accent` | covers ground faster | 3 |
| **more** | the subject drawn 2–3 times | more of them at once | 5 |
| **longer** | `IconHourglass` ★, bottom-right, `Ink` | lasts longer | 3 |
| **less** | `IconArrowDown`, bottom-right, `Ink` — or `Bad` when the reduction is the *cost* | less of it | 2 |
| **flags** | `FlagRing` ★ round whatever displays them | molecules put on a surface | 3 |
| **field** | `IconWaves`, its source disc **under** the emitting cell | a signal spreading | 3 |
| **granules** | `GranuleCluster` in `Palette.FxDegranulation` | granule contents delivered | 1 |
| **burst** | `BreachStar` / `GranuleBurst`, the brightest layer | something fires | 2 |
| **repair** | `PlusGlyph` in `Palette.FxRepair` | the wall is mended | 1 |
| **enclosed** | `KnowledgeRing` tight round the subject | something wraps it | 1 |

★ = a proposed new primitive (§4).

### 1.2 Six drawing rules these icons obey

1. **Two layers, three at most; four only when two of them are the same
   shape.** Of the 25 compositions: 5 are two layers, 16 are three, 4 are
   four — and all four of those are a duplicated subject, which the eye reads
   as one group, not four things.
2. **Inside a filled shape, the only contrast is darkness.** This is the
   Sprint 23 / Sprint 35 lesson, re-learned here: the phagosome ring inside
   the macrophage is a *dark* `KnowledgeRing` (value ≈ 0.10 of the tint),
   because a white ring inside an already-opaque white body is invisible.
3. **A board sprite with no `OuterStroke` cannot be used pale on a UI tile.**
   `HostCell`, `EpithelialBar`, `Debris` and the flash shapes are finished
   with `ToSprite`, not `Finish` — they have no baked outline, because on the
   board the ground does the separating. On a white tile,
   `Palette.HostHealthy` (0.99, 0.86, 0.82) simply disappears. **Rule:
   epithelium in a UI icon is tinted `Palette.GutWallQuiet`, not
   `HostHealthy`.** (`ShopView` has this bug today: the Endosome-trap and
   Glycocalyx tiles draw `HostCell` in `HostHealthy` on a white tile.)
4. **The colour of an operator says which signal, never which upgrade.**
   Chemokine = `CytokineHot`. Interferon = `FxIfnGamma`. Granule contents =
   `FxDegranulation`. Collateral damage = `FxBreach`. Repair = `FxRepair`.
   Teaching/antigen display = `FxKnowledge`. Antibody = `Palette.Antibody`.
   No new colours — `Palette.cs` stays the source of truth.
5. **No faces.** The compositions are asymmetric on purpose, and nothing is a
   symmetric pair of dots on a round body. One live risk is noted in §7.
6. **The icon never carries a number.** Level lives in the path rail (§3);
   price lives in the chip. The picture says *what*, never *how much*.

---

## 2. Where it goes in the row

`BuyRow`'s current construction order is: name (13 Bold) → effect (11 InkDim)
→ mechanism (11 AccentLip, 3 px Accent rule, 6 px pad) → a control line with
pips left and chip + BUY right.

The proposal re-shapes the row into two columns and **moves the pips**:

```
+----------------------------------------- 370 px content -----------------+
| [ 44 px icon tile ]  Efferocytic capacity                     <- 13 Bold  |
| [   composition   ]  Clears debris markedly faster — frees                |
| [                 ]  dead ground to regrow.                   <- 11 InkDim|
| [_________________]  | A dying cell flips phosphatidylserine              |
|  ===|==|==  (rail)   | to its outer face as an eat-me signal... <- 11 Lip |
|                                              [⚡ 40] [ BUY ]              |
+---------------------------------------------------------------------------+
   54 px gutter        316 px text measure
```

- The 12 px pip row becomes a **44 px path rail** directly under the icon, so
  the picture and its progress are one object (§3).
- The chip and BUY move to the right edge of the full 370 px, where they
  already are.
- Everything else — fonts, colours, the mechanism rule — is untouched.

---

## 3. How a path reads as a path

These are levelled upgrades (level 1 → cap, caps of 1 to 4), so "path" has to
be visible. Three things carry it, in order of how much they carry:

**(a) The path rail — the level channel.** A 44 × 8 rounded track in
`TileDim` with a 2 px `Edge`, divided into `cap` segments: bought segments
filled `Accent`, the **next** segment outlined `Accent`, the rest empty. This
replaces `UiTheme.Pips` in this panel only. Why a segmented rail and not the
existing dots: at cap 4 the dots are 60 px of a 370 px row and read as a
score; a rail under the icon reads as *this picture's progress*, shows the
next step (the same idiom `KnowledgeView`'s rung chips already use — "the
next one is outlined in the species colour"), and fits the 44 px gutter
exactly. `UiTheme.Pips`/`SetPips` stay for everything else that uses them.

**(b) Level 0 dims the whole composition to 0.55 opacity.** One write —
`iconBox.style.opacity` — and buying a level visibly switches the picture on.
This is the Director's "visible feedback" at its cheapest, and it is already
how `ShopView` signals an unbuyable tile.

**(c) MAX turns the tile edge `UiTheme.Gold`.** The existing MAX state only
swaps the BUY button for the word "MAX"; the gold edge makes a finished path
visible from across the panel without reading a word.

See `path_levels.png` (true size, four rows at caps 4 / 3 / 2 / 1, every
level) and `path_levels_zoom5x.png`.

**What is deliberately *not* done: the artwork itself does not change with
level.** It was tempting — grow the reach ring, add a chevron per level, add a
cell per level — and it fails three ways: a 3 px growth in a 44 px ring is
invisible; the icons stop being comparable between rows; and `BuildRows` only
runs when the *kind* changes, so a per-level composition needs a rebuild path
that does not exist today. The rail is the honest channel for a number.

---

## 4. New `SpriteShapes` primitives — three, plus one `UiTheme` overload

All three are drawn with primitives that already exist, in the existing
y-down `SpriteShapes.Ui.cs` style, and all three are reused by at least three
rows. See `new_primitives.png` (64 / 44 / 24 px, and 3× for inspection).

| Name | Drawing | Means | Used by |
|---|---|---|---|
| **`FlagRing`** | eight `FillDisc` knobs on r = 23, no core, `Finish(b, 4)` — the `Virion` corona minus its body | molecules displayed on a cell surface | macrophage PS "eat-me" flags, DC pMHC-II display, NK MICA/MICB stress flags |
| **`IconHourglass`** | two `FillPolygon` triangles meeting at a waist plus two `FillCapsule` caps, `Finish(b, 4)` | duration | neutrophil Mcl-1 lifespan, DC pMHC-II stabilisation, plasma-cell secretory component |
| **`IconChevrons`** | three nested `FillCapsule` chevrons, thinning backwards, `Finish(b, 3)` | speed / movement | neutrophil chemokinesis, CTL interstitial patrol, helper-T egress |

**Why a clock is not the hourglass.** A clock's hands are 2 px at 44 px and
vanish; an hourglass's *silhouette* is the glyph, which is the project's own
rule ("silhouette first"). `IconChevrons` could be faked by stacking
`IconPlay` three times with no new art at all — that is the zero-cost
fallback if the Director would rather not add a primitive, but three solid
triangles behind a cell read as clutter where the thinning chevrons read as
motion.

**One `UiTheme` addition, not a sprite:** `Layer` only takes a uniform
`scale`, and four rows need a **wall strip** (a full-width, 0.3-height band
of `EpithelialBar`, whose dark seams are what say "a row of cells"). Proposed:

```csharp
// Independent width/height, for a band rather than a square.
public static VisualElement LayerRect(VisualElement box, Sprite sprite, Color tint,
                                      float boxSize, float wFrac, float hFrac,
                                      float dx = 0f, float dy = 0f)
```

Six lines, same body as `Layer` with two sizes instead of one.

**Nothing else is new.** The 25 compositions use **24 existing sprites**:
`Macrophage`, `Neutrophil`, `DendriteStar`, `DendriteStarLoaded`,
`Lymphocyte`, `CytotoxicT`, `NaturalKiller`, `GammaDeltaT`, `PlasmaCell`,
`LargeBacterium`, `HostCell`, `HostCellInfectedViral`, `HostCellRecognised`,
`Debris`, `EpithelialBar`, `GranuleBurst`, `GranuleCluster`, `BreachStar`,
`KnowledgeRing`, `IgaY`, `PlaqueBlister`, `PlusGlyph`, `IconWaves`,
`IconArrowDown`.

---

## 5. Every row in `ProgenitorUpgradeCatalog.cs`

All 25 rows. Scale/offsets are `UiTheme.Layer` arguments against a 44 px box:
`scale` is a fraction of the box, `@(dx, dy)` are fractions of the box with
`dy` positive **downward**, matching `Layer`. † = the proposed `LayerRect`
(width × height). ▾ = a trade-off row (see §5.1). Render of every one of
these, at true size: `contact_sheet.png`; at 3×: `contact_sheet_zoom3x.png`.

#### Macrophage — `kindColor` = `(77, 102, 204)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Efferocytic capacity (3) | flags | `Debris` 0.46 @(+0.18,+0.14) `Palette.Debris`<br>`FlagRing`★ 0.72 @(+0.18,+0.14) `Palette.FxEfferocytosis`<br>`Macrophage` 0.62 @(-0.21,-0.14) `kindColor` |
| 1 | Sustained respiratory burst (3) | burst | `Macrophage` 0.96 `kindColor`<br>`KnowledgeRing` 0.52 @(+0.12,+0.09) `UiTheme.Ink`<br>`BreachStar` 0.42 @(+0.12,+0.09) `Palette.FxDegranulation` |
| 2 | Pseudopod reach (1) | reach | `KnowledgeRing` 1.00 α0.60 `UiTheme.Accent`<br>`Macrophage` 0.58 @(-0.09,-0.04) `kindColor`<br>`LargeBacterium` 0.30 @(+0.29,+0.22) `Palette.Bacterium` |

#### Neutrophil — `kindColor` = `(237, 189, 77)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Controlled degranulation (4) | less | `GranuleBurst` 0.98 `Palette.FxBreach`<br>`Neutrophil` 0.50 `kindColor`<br>`IconArrowDown` 0.36 @(+0.30,+0.30) `UiTheme.Ink` |
| 1 | Extended lifespan (GM-CSF priming) (4) | longer | `Neutrophil` 0.82 @(-0.05,-0.05) `kindColor`<br>`IconHourglass`★ 0.40 @(+0.30,+0.28) `UiTheme.Ink` |
| 2 | Rapid chemokinesis (2) | speed | `IconChevrons`★ 0.72 @(+0.19,+0.00) `UiTheme.Accent`<br>`Neutrophil` 0.58 @(-0.23,+0.00) `kindColor` |

#### Dendritic cell — `kindColor` = `(235, 56, 184)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | pMHC-II stabilisation (3) | longer | `DendriteStarLoaded` 0.88 @(-0.03,-0.03) `kindColor`<br>`FlagRing`★ 0.60 @(-0.03,-0.03) `Palette.FxKnowledge`<br>`IconHourglass`★ 0.36 @(+0.31,+0.30) `UiTheme.Ink` |
| 1 | CCR7 expression (3) | gradient | `IconWaves` 0.94 @(+0.12,+0.00) flipX `Palette.CytokineHot`<br>`DendriteStar` 0.54 @(-0.26,+0.00) `kindColor` |
| 2 | Fascin-bundled dendrites (2) | more | `DendriteStar` 0.80 `kindColor`<br>`Lymphocyte` 0.28 @(-0.31,-0.25) kindColor(HelperT)<br>`Lymphocyte` 0.28 @(+0.31,+0.21) kindColor(HelperT) |

#### Helper-T cell — `kindColor` = `(26, 189, 173)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Clonal expansion (3) | more | `Lymphocyte` 0.44 @(+0.21,-0.19) α0.70 `kindColor`<br>`Lymphocyte` 0.44 @(+0.23,+0.21) α0.85 `kindColor`<br>`Lymphocyte` 0.58 @(-0.17,+0.01) `kindColor` |
| 1 | Functional avidity maturation (1) | cluster | `Lymphocyte` 0.80 @(-0.04,+0.02) `kindColor`<br>`GranuleCluster` 0.36 @(+0.24,-0.21) `UiTheme.Accent`<br>`PlaqueBlister` 0.19 @(+0.35,-0.32) `Palette.Virion` |
| 2 | Lymph-node egress (S1P) (3) ▾ | out | `IconChevrons`★ 0.70 @(+0.19,-0.06) `UiTheme.Accent`<br>`Lymphocyte` 0.50 @(-0.23,-0.06) `kindColor`<br>`IconArrowDown` 0.30 @(+0.00,+0.31) `UiTheme.Bad` |
| 3 | Memory T cells (3) | survivor | `Lymphocyte` 0.40 @(-0.26,+0.18) α0.28 `kindColor`<br>`Lymphocyte` 0.38 @(+0.08,+0.28) α0.28 `kindColor`<br>`Lymphocyte` 0.40 @(+0.27,-0.17) α0.28 `kindColor`<br>`Lymphocyte` 0.56 @(-0.10,-0.13) `Palette.FxMemoryRecall` |

#### Cytotoxic T cell — `kindColor` = `(199, 66, 82)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Granzyme B loading (3) | granules | `HostCellRecognised` 0.52 @(+0.23,+0.17) `Palette.HostInfectedViral`<br>`CytotoxicT` 0.58 @(-0.21,-0.15) `kindColor`<br>`GranuleCluster` 0.26 @(+0.03,+0.05) `Palette.FxDegranulation` |
| 1 | Interstitial patrol (2) | speed | `IconChevrons`★ 0.72 @(+0.19,+0.00) `UiTheme.Accent`<br>`CytotoxicT` 0.56 @(-0.23,+0.00) `kindColor` |
| 2 | Immunological synapse reach (1) | reach | `KnowledgeRing` 1.00 α0.60 `UiTheme.Accent`<br>`CytotoxicT` 0.54 @(-0.10,-0.04) `kindColor`<br>`HostCellInfectedViral` 0.27 @(+0.29,+0.22) `Palette.HostInfectedViral` |

#### NK cell (ILC1) — `kindColor` = `(117, 77, 158)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | IL-12 and IL-18 priming (2) | the pair | `IconWaves` 0.90 @(+0.02,-0.06) `Palette.FxIfnGamma`<br>`NaturalKiller` 0.48 @(-0.19,-0.06) `kindColor`<br>`PlaqueBlister` 0.19 @(-0.08,+0.29) kindColor(DendriticCell)<br>`PlaqueBlister` 0.19 @(+0.12,+0.33) `Palette.CytokineHot` |
| 1 | IFN-γ diffusion (2) | field | `IconWaves` 1.00 @(+0.00,-0.02) `Palette.FxIfnGamma`<br>`NaturalKiller` 0.38 @(-0.23,-0.02) `kindColor`<br>`Macrophage` 0.32 @(+0.30,+0.24) kindColor(Macrophage) |
| 2 | NKG2D expression (1) ▾ | flags | `HostCell` 0.56 @(+0.16,+0.12) `Palette.GutWallQuiet`<br>`FlagRing`★ 0.80 @(+0.16,+0.12) `Palette.FxStressKill`<br>`NaturalKiller` 0.40 @(-0.27,-0.20) `kindColor` |

#### γδ T cell (IEL) — `kindColor` = `(107, 133, 158)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Occludin-dependent intercalation (3) | wedged | `EpithelialBar` 1.00×0.56† @(+0.00,+0.04) `Palette.GutWallQuiet`<br>`GammaDeltaT` 0.54 @(+0.00,+0.03) `kindColor` |
| 1 | KGF-1 (FGF7) delivery (3) | repair | `EpithelialBar` 1.00×0.34† @(+0.00,+0.31) `Palette.GutWallQuiet`<br>`PlusGlyph` 0.46 @(+0.00,-0.13) `Palette.FxRepair`<br>`GammaDeltaT` 0.36 @(-0.29,-0.25) `kindColor` |
| 2 | IL-15 trans-presentation (2) ▾ | more | `EpithelialBar` 1.00×0.30† @(+0.00,+0.33) `Palette.GutWallQuiet`<br>`PlaqueBlister` 0.15 @(-0.04,+0.14) `Palette.CytokineHot`<br>`GammaDeltaT` 0.36 @(-0.23,-0.12) `kindColor`<br>`GammaDeltaT` 0.36 @(+0.19,-0.18) `kindColor` |

#### B cell — `kindColor` = `(235, 140, 51)`

| # | Row (cap) | tell | Composition, back → front |
|---|---|---|---|
| 0 | Polymeric IgA assembly (2) | dimer | `IgaY` 0.60 @(-0.09,-0.17) rot -16° `Palette.Antibody`<br>`IgaY` 0.60 @(+0.09,+0.17) rot 164° `Palette.Antibody`<br>`PlaqueBlister` 0.18 `UiTheme.Accent` |
| 1 | Secretory component (2) | longer | `KnowledgeRing` 0.96 @(-0.03,-0.03) `UiTheme.Accent`<br>`IgaY` 0.58 @(-0.03,-0.03) `Palette.Antibody`<br>`IconHourglass`★ 0.34 @(+0.32,+0.31) `UiTheme.Ink` |
| 2 | Tissue survival niche (2) | more | `EpithelialBar` 1.00×0.30† @(+0.00,+0.33) `Palette.GutWallQuiet`<br>`PlaqueBlister` 0.13 @(+0.00,+0.15) `Palette.CytokineHot`<br>`PlasmaCell` 0.40 @(-0.21,-0.07) `kindColor`<br>`PlasmaCell` 0.40 @(+0.21,-0.11) `kindColor` |

### 5.1 Trade-off rows get a tell of their own

Three rows in the catalog sell a drawback with the benefit — helper-T
**Lymph-node egress (S1P)** ("each one has less time to find its match"), NK
**NKG2D expression** ("including some that are merely stressed") and γδ
**IL-15 trans-presentation** ("too much of it, as in coeliac disease,
licenses them to kill the wall"). Each gets:

- a **3 px `UiTheme.Bad` line along the bottom edge of the tile** — a mark,
  not a glyph, so it cannot be mistaken for part of the biology; and
- where the cost has a direction, the `IconArrowDown` operator drawn in `Bad`
  rather than `Ink`.

NKG2D earns a second, quieter one: the cell it is reading flags off is tinted
with the **healthy** wall colour, not the infected lilac — the whole point of
that row is that stress alone raises the flags.

### 5.2 Two rows the graphic cannot fully carry

Worth saying out loud rather than pretending:

- **γδ "Occludin-dependent intercalation"** — the icon shows the cell wedged
  into a sealed epithelial strip, which is the *mechanism*; the *effect*
  ("patrols a wider stretch") is a distance along the wall, and a 44 px tile
  cannot show a distance and a wedge at once. The rail carries the width.
- **Macrophage "Sustained respiratory burst"** — the icon shows the burst
  inside the phagosome, which is the mechanism; the effect is "+2 kills",
  a count, and counts belong to text.

Both are the right call under rule 6: the picture says *what*, the sentence
says *how much*.

---

## 6. What it costs the panel

Measured on the real geometry, with the shipped font, from the mock
(`panel_macrophage.png` is today's panel and the proposal side by side at
true size; `panel_helpert.png` is the four-row worst case):

| Cell | Rows | Today | Approach A | Δ | Approach C |
|---|---|---|---|---|---|
| Macrophage | 3 | 507 | **507** | 0 | 651 |
| Neutrophil | 3 | 493 | **521** | +28 | 637 |
| Dendritic cell | 3 | 507 | **535** | +28 | 651 |
| Helper-T cell | 4 | 653 | **695** | +42 | 845 |
| Cytotoxic T cell | 3 | 493 | **493** | 0 | 637 |
| NK cell (ILC1) | 3 | 507 | **535** | +28 | 651 |
| γδ T cell (IEL) | 3 | 465 | **493** | +28 | 609 |
| B cell | 3 | 465 | **507** | +42 | 609 |

Approach A costs **0–42 px** (0–8%), and for two cells costs nothing at all:
the 44 px icon plus the 8 px rail fits inside the vertical space the
mechanism line already occupies. The tallest panel stays at 695 px, well
inside the 1080 reference even with `FitCamera`'s reserved bands.

Per-frame cost is zero: `BuyRow` builds its structure once and `Refresh`
early-outs. The icons add ~70 `VisualElement`s across the whole catalog, but
only one cell's rows exist at a time (`BuildRows` clears on kind change), so
at most 4 rows × 4 layers = 16 extra elements are ever alive. Three new
64×64 textures is ~48 KB, generated once, lazily.

---

## 7. The legibility risks, honestly

1. **Nothing headless in this project can judge this.** These PNGs are PIL
   at true size with the shipped font; `ImmunoSans` metrics and Unity's
   bilinear downscale are approximated (LANCZOS stands in, as in
   `ART_DIRECTION.md` §5). The real check is `tools/unity.sh` +
   `SpriteShapeDump`, then the Director's eye.
2. **The neutrophil reads as a face when it is enlarged.** Its three dark
   nucleus lobes sit as two eyes and a mouth. `ART_DIRECTION.md` §3.3 already
   warns about this at 12 px; at 36 px (the "Extended lifespan" icon) it is
   plain. Note that the **existing 48 px portrait in this very panel already
   does it**, so this is a pre-existing problem the icons will make three
   times as visible. Cheapest fix: keep the neutrophil ≤ 24 px in any icon,
   or add a `NeutrophilIcon` variant with one lobe instead of three.
3. **Pale fills on a white tile.** Covered by rule 3 above, but it bites
   again for `Palette.FxIfnGamma` (1.00, 0.88, 0.55), which only reads on the
   tile because `IconWaves` carries a 3 px `OuterStroke`. If the Director
   wants the interferon rows louder, the honest lever is the tile fill
   (`UiTheme.PortraitBg` instead of `TileFill`), not a new colour.
4. **`IconWaves` brings its own source disc.** Flipped, that disc sits
   opposite the emitting cell and the icon says the signal is *arriving*.
   Both NK rows had this backwards in the first pass and were corrected by
   putting the NK on the source (dx = −0.234 at scale 1.0). Any future wave
   icon must decide which end is the source before it is placed.
5. **Four-layer icons are at the limit.** The four of them (helper-T memory,
   NK priming, γδ IL-15, B-cell niche) only work because two layers are the
   same shape. A fifth layer in any tile should be refused.
6. **One finding outside this task.** `BoneMarrowManager.GetKindColor`
   returns `UnitProfile.Color` from `GameBootstrap`, not `Palette`. For the
   macrophage that is `(0.30, 0.40, 0.80)` and for the neutrophil
   `(0.93, 0.74, 0.30)` — the pre-Sprint-20 "Classic" values.
   `Palette.Macrophage` `(0.22, 0.48, 0.96)` and `Palette.Neutrophil`
   `(1.00, 0.80, 0.12)` are never read by anything: `SearchUnit` takes
   `profile.Color` too. So two of the eight cells on the board are still
   wearing their pre-daylight-pass colours, and `ART_DIRECTION.md` §4 item 0
   ("centralise the palette") is only half done. The mocks use the profile
   colours, because those are what the player sees.

---

## 8. Three approaches

### A — the row icon (44 px in a left gutter) · **recommended**

Every row gets one 44 px composed tile at its left, with the path rail under
it. One picture, one mechanism, one glance.
*Mock: `panel_macrophage.png`, `panel_helpert.png`, `contact_sheet.png`.*

**For:** it fits the panel almost for free (0–42 px); it reuses
`UiTheme.Layer` exactly as `ShopView` does, so it is the smallest possible new
surface; the 44 px size is the first one where three layers survive; the
icons are directly comparable row to row because they are the same size and
built from the same vocabulary; and the same tile drops straight into a
future hover card at 2× with no re-authoring.
**Against:** 44 px is genuinely small, so each icon gets two ideas and no
more, and two rows (§5.2) can only show the mechanism, not the effect.

### B — before → after diptych (2 × 32 px + an arrow)

Each row shows the state now and the state after the next level.
*Mock: `approach_b.png`.*

**For:** it names the delta, which is what the player is actually buying.
**Against:** it is the weakest of the three and the mock shows why. At 32 px
each half loses its third layer, so sixteen of the 25 rows degrade. Worse:
unless the artwork itself changes with level — which §3 argues against — the
"after" is identical to the "before" except for opacity, so the diptych
promises a difference it cannot deliver. It also widens the gutter to 76 px,
taking the text measure to 288 and wrapping more effect lines. Not
recommended.

### C — the full-width mechanism band (370 × 44 above each row)

Each row gets a banner laying the mechanism out left to right as a sequence —
actor → molecule → target — with small arrows between.
*Mock: `approach_a_vs_c.png` (A and C on the same cell, side by side).*

**For:** width is the one thing this panel has plenty of, and a sequence
teaches causation in a way a stacked composition cannot. For the rows whose
mechanism really is a chain (NK priming: DC → IL-12 + IL-18 → NK → IFN-γ →
macrophage) it is clearly the better teacher, and each element gets a full
40 px.
**Against:** +144 px per 3-row panel and +192 for the helper-T (+28%), so the
tallest panel goes to 845 px. And it needs a **second authored order per
row** — the causal sequence, which is not the same as the layer order — i.e.
a parallel list kept in agreement by hand, which is precisely the failure
shape `ProgenitorUpgradeCatalog`'s own comments were written to avoid ("two
lists kept in agreement by hand, which is the shape behind three of Sprint
35's bugs"). In the mock you can see it: the IFN-γ band reads waves → NK →
macrophage, which is backwards.

### Recommendation

**Ship A.** It is the cheapest in panel height, in new art and in new
concepts, and it is the only one of the three that costs nothing to keep
correct. If the Director wants C's teaching power, the right home for it is a
**hover card over the row** — the shop already has exactly that surface
(`ShopView`'s tooltip), the card has unlimited height, and A's 44 px tile is
the thing you hover. That is a later sprint, and A is the groundwork for it
either way.

### Open questions for the Director

1. **44 px or 56 px?** 56 is louder and matches the shop, and costs ~30 px of
   panel height per cell.
2. **Keep `UiTheme.Pips` or move to the path rail?** The rail is proposed
   here; the dots are what every other surface uses.
3. **Is the gold MAX edge enough**, or should a finished path also stop
   dimming / get a tag?
4. **The trade-off bottom line in `Bad`** — right mark, or too subtle for
   "this upgrade can hurt you"?
5. **The neutrophil's face** (§7.2) — fix now with a one-lobe icon variant,
   or leave it, given the portrait already has it?

---

## Files in this folder

| File | What |
|---|---|
| `spec.md` | this document |
| `contact_sheet.png` | all 25 upgrade graphics, **true 44 px**, with tells and caps |
| `contact_sheet_zoom3x.png` | the same at 3× for inspection |
| `panel_macrophage.png` | the whole panel, **true size**: today (text only) vs approach A |
| `panel_helpert.png` | approach A on the four-row helper-T, the tallest panel |
| `approach_a_vs_c.png` | A and C on the NK panel, true size |
| `approach_b.png` | the before → after diptych |
| `operator_vocabulary.png` / `_zoom2x.png` | the eleven operators, one mark one meaning |
| `path_levels.png` / `path_levels_zoom5x.png` | level 0 → cap at caps 4 / 3 / 2 / 1 |
| `icon_size_study.png` | the same five icons at 28 / 32 / 40 / 44 / 56 true px |
| `new_primitives.png` | `FlagRing`, `IconHourglass`, `IconChevrons` at 64 / 44 / 24 and 3× |
| `itd_shapes.py` | a faithful PIL port of `SpriteShapes` (same primitives, same 2×2 coverage, same `Finish`/`OuterStroke`) — this is what makes the mocks trustworthy |
| `recipes.py` | the 25 compositions as data, in `UiTheme.Layer` argument form |
| `uikit.py`, `make_*.py` | the PIL stand-in for `UiTheme` and the mock renderers |

The mocks are reproducible: `python3 make_contact.py && python3 make_panel.py
&& python3 make_extras.py && python3 make_vocab.py` in this folder.
