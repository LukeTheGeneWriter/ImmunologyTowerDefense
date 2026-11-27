# UI & Visual Style Guide

Status: **updated after Sprint 17** (the cartoon pass on the lumen and the
vessel), on top of Sprint 16 (the UI pass), Sprint 15 (the compartment
visual pass) and Sprint 13 (the entity sprite / visual-identity pass).
This is "what is on screen now";
`docs/SPRITE_DESIGN.md` (entities), `docs/COMPARTMENT_DESIGN.md`
(compartments) and `docs/UI_DESIGN.md` (the HUD and buy screens) are the
specs it implements and the rationale for every choice. Rewritten (not
appended) as visual decisions land.

## Direction

**"A histology plate at a glance; a readable icon up close."** The tissue
board reads as a stained section — packed eosin-pink host cells, a violet
bruise where a virus spreads, grey-brown necrotic debris, near-black
where the sheet is gone — desaturated and clinical, no hazard iconography.
The mobile agents are the only crisp, saturated, hard-edged shapes on
top: one silhouette family each, with a thin dark "membrane" rim for
figure-ground separation. Identity survives downscaling to ~14–22 px via
four channels: **silhouette family**, **hue**, **footprint size**, and
**movement behaviour** (the sim already does the last one). Interior
detail (nuclei, stipple, inclusion bodies) only resolves up close and is
never load-bearing.

## How sprites work

- **`ImmunologyTD.Rendering.SpriteShapes`** — ~20 procedurally-drawn
  64×64 `Texture2D` shapes, generated once at first access, cached in
  lazy statics (the `RuntimeSprites` pattern). Drawn **white with the
  silhouette in the alpha channel**, so the per-instance
  `SpriteRenderer.color` multiply produces the class hue and every state
  tint (cargo, paired, infected, cytokine heat, contact flash) keeps
  working with no code change. `RuntimeSprites.SquareSprite` remains as a
  fallback.
- A swap is `sr.sprite = SpriteShapes.Foo` and nothing else — no
  `sortingOrder`, no `localScale` magnitude, no `color` hook changes.
- **Per-instance variation** (subtle): a one-time random spin + ±8%
  non-uniform scale jitter on `SearchUnit` / food, and a deterministic
  ±3% per-cell colour jitter (`BoardRenderer.CellJitter`) on the host
  grid. Set once, zero per-frame cost.

## The look — "daylight cartoon" (Sprint 20; Classic retired Sprint 21)

**Every world colour lives in `Rendering/Palette.cs`, the source of
truth.** Where an RGB in the tables below disagrees with it, the palette
wins. The full value list and its reasoning are in
`docs/ART_DIRECTION.md` §3.2 (the "Proposed" column). The Director
compared the old dark look ("Classic") side by side with this one and
chose this on 2026-10-14. Classic is in git history only.

Rules:
- Light, low-saturation grounds.
- Saturated units with a dark outline in their own hue: an `OuterStroke`
  baked into the sprite, 5–6 px at 64 px, at value 0.18.
- Pathogens are the loudest things on the board, drawn at a size floor.
- **No faces** (Director, 2026-10-14).
- Winning stays bright; losing darkens the field.

New colours go in `Palette.cs`, never inline. The five FX colours must
stay pairwise distinct (`DegranulationFlash.ShapeFor` matches by colour;
`Sprint20Verification` asserts it).

## Sorting order (z-layering, back to front)

| Order | What |
|---|---|
| −1 | Lumen **chyme field** (*Sprint 19: moved down from 0 to make room for the back row of villi*) |
| 0 | **Tissue** host-cell grid (`BoardRenderer`, one `SpriteRenderer` per *tissue-band* cell only); base **plasma field**; lumen **back-row villi** *(new, Sprint 19)* |
| 1 | Base **vessel-wall cells** (*Sprint 17: a tiled row, was one stretched bar*); **organ halos** (behind the backdrops); lumen **front-row villi** *(Sprint 17)*; **Peyer's dome** *(Sprint 19)* |
| 2 | Compartment backdrops (bone marrow, lymph node); lumen **mucus sheen** (*Sprint 17: moved up from 1, so it glazes the villi*); **erythrocyte streamers**; **Peyer's follicle** haze + resting lymphocytes, **crypt pockets** *(Sprint 19 — tissue side, translucent / outline only so host-cell states read through)* |
| 3 | Gut-wall bar (`GutInterfaceRenderer`); node **co-localisation haze**; base **breach flash**; **M cells**, **Paneth granules** *(Sprint 19)* |
| 4 | Marrow **birth-puff motes**; lumen **flow motes** (*Sprint 17: moved up from 2, so a mote at the seam isn't half-swallowed by the wall bar*) |
| 5 | Bone-marrow slots |
| 10 | Immune cells (`SearchUnit`) |
| 12 | Lymphocytes (in the node) |
| 13 | Dendritic cells |
| 20 | Pathogens |
| 22 | The contaminated food item |
| 30 | Effect flashes (`DegranulationFlash`) |

The **base and lumen bands are no longer part of the per-cell grid** — Sprint
15 draws them with dedicated field/mote renderers (`BaseCompartmentRenderer`,
`LumenChannelRenderer`), which removed ~110 always-resident `SpriteRenderer`s
at 25×10 and stopped `BoardRenderer.Refresh` recolouring them every 0.15 s.

## Entity sprites & palette (as shipped)

| Entity | `SpriteShapes` | Colour (0–1 RGB) | Silhouette |
|---|---|---|---|
| Host cell — Healthy | `HostCell` | `0.80,0.62,0.66` eosin pink | rounded opaque tile, dark 1px rim, faint nucleus |
| Host cell — Infected (viral) | `HostCellInfectedViral` | `0.54,0.36,0.60` bruised violet | tile + a crisp opaque **inclusion-body disc** + inset border |
| Host cell — Infected (bacterial) | `HostCellInfectedBacterial` | `0.62,0.60,0.26` sickly yellow-green | tile + **purulent stipple** interior + inset border |
| Host cell — Dead | `Debris` | `0.38,0.34,0.28` grey-brown | cluster of small fragments, not a whole cell |
| Host cell — Empty | `EmptyPit` | `0.13,0.11,0.12` near-black | mostly transparent, faint pit |
| Macrophage | `Macrophage` | `0.30,0.40,0.80` blue | large ruffled amoeboid blob, footprint 5 |
| Neutrophil | `Neutrophil` | **`0.93,0.74,0.30` gold** *(nudged from amber, Sprint 13)* | compact disc, multi-lobed nucleus hint, footprint 3 |
| Dendritic cell | `DendriteStar` / `DendriteStarLoaded` | `0.72,0.30,0.68` magenta → `0.98,0.62,0.98` carrying antigen | spiky ~9-point star; loaded variant adds a bright core |
| Helper-T lymphocyte | `Lymphocyte` | `0.32,0.72,0.70` teal → `0.82,0.94,0.92` paired | nucleus-heavy circle, thin cytoplasm rim (node only) |
| Large bacterium | `LargeBacterium` | `0.42,0.12,0.16` dark maroon | maroon rod / capsule, random rotation, footprint 3.5 |
| Free virus particle | `Virion` | **`0.40,0.16,0.34` cold purple** *(split from `PathogenColor`, Sprint 13)* | small crisp dot |
| Intracellular pathogen | *no sprite* (`sr.enabled=false`) | — | conveyed **only** by the host-cell background (§4a) |
| Contaminated food item | `FoodBolus` | `0.55,0.47,0.28` ochre | lumpy stippled bolus, 1.4× a coarse cell |
| Bone-marrow backdrop | `MarrowRegion` | **`0.34,0.22,0.18` red marrow** *(Sprint 15)* | trabecular sponge, bolder struts + sinusoid channels |
| Bone-marrow slot | `SlotNiche` | `0.62,0.56,0.42` tan → unit colour when placed | recessed rounded socket |
| Lymph-node backdrop | `LymphNodeBean` | `0.34,0.40,0.28` lymphoid green | bean + **3** follicle zones + a medullary notch *(Sprint 15)* |
| Gut-wall bar | `EpithelialBar` | **`0.50,0.46,0.37` quiet** *(nudged toward mucus, Sprint 15)* → `0.95,0.30,0.20` alarm | row-of-cells strip + goblet flecks; thicken+heat animation unchanged |

### Compartment fields & motes (Sprint 15, **re-painted Sprint 17** — `docs/COMPARTMENT_DESIGN.md`)

The Sprint 17 pass is a legibility fix, not decoration: the contaminated
food bolus is ochre and lumpy on purpose, and Sprint 15 painted the
channel it travels down in the same browns. **The bolus is now the only
brown thing in the lumen.**

| Element | `SpriteShapes` | Colour (0–1 RGB) | Notes |
|---|---|---|---|
| Lumen chyme field | `ChymeField` | **`0.36,0.22,0.24` mucosal plum** *(was brown-olive)* | one quad over the lumen band, alpha fades down-flow; ±6% peristaltic squeeze |
| Lumen **villus** | **`Villus` / `VillusAlt`** *(Sprint 19 redraw)* | **`0.80,0.50,0.47` coral ±7%** | fringe along the gut wall, sways ±5° on its own phase. Sprint 19: lit epithelial rim (0.9) around a darker lamina-propria core (~0.76), lacteal stripe, two goblet-cell flecks (1.0), soft brush-border fuzz; two variants so the row doesn't repeat. Gap at the Peyer's patch. Villi just behind the bolus stretch +28% and lean 14° downstream at peak contraction |
| Lumen **back-row villus** *(Sprint 19)* | `Villus` / `VillusAlt` | **`0.62,0.40,0.42` @ 0.70α** | half-spacing offset, ~80% height, slower sway — the "velvet pile" depth cue; must stay darker than the front row |
| **Food bolus** *(Sprint 19 redraw)* | `FoodBolus` | `0.55,0.47,0.28` ochre (unchanged) | **opaque** now (the old alpha stipple made it see-through) and rounded (shallow lobes + three lumps, not six deep spikes); grubby flecks in value. Glides between lanes in peristaltic surges |
| **Peyer's dome** *(Sprint 19)* | `PeyerDome` | `0.86,0.58,0.55` | low hump of epithelium over a 4-lane villus-free stretch, ~0.55 cells high |
| **M cell** *(Sprint 19)* | `MCell` | `0.78,0.74,0.82` lavender-grey | 3 on the dome, dark basal pocket; **×0.55 dim until the M-cell upgrade is bought**, pulsing while antigen waits for a DC |
| **Follicle** *(Sprint 19)* | `NodeColocGlow` + `Lymphocyte` | `0.32,0.72,0.70` teal @ 0.30α / 0.55α | tissue under the dome, FollicleDepthCells deep — where DCs collect M-cell antigen |
| **Crypt** *(Sprint 19)* | `Crypt` + `GranuleCluster` | pocket `0.86,0.68,0.70`; Paneth granules `0.95,0.60,0.66` rose | **drawn only once bought**; U-pocket opening at the wall into tissue, ~0.35×0.6 cells |
| Lumen mucus sheen | `MucusBand` | **`0.88,0.84,0.76` pearly @ 0.20α** *(was grey-green @ 0.5)* | glazes the villi — that glaze is the "velvety" read |
| Flow mote | `FlowMote` | **`0.60,0.52,0.40` pale cream ±8%** | **~28** pooled *(was ~40)*, drift down-flow, recycle at the excretion edge |
| Base plasma field | `PlasmaField` | `0.33,0.11,0.15` oxblood | one quad over the base band, alpha lifts toward the wall |
| **Vessel wall cell** | **`EndothelialCell`** *(new)* | **`0.78,0.50,0.52` warm pink ±6%** | a tiled row at the base/tissue seam, ~0.92 cells apart — replaces the single stretched `VesselWallBar` quad (the sprite stays, unused) |
| Organ halo | `OrganHalo` | `0.20,0.06,0.09` deep plasma | dark ring + bright rim behind the marrow / lymph backdrops |
| Erythrocyte | `Erythrocyte` | **`0.72,0.20,0.22` arterial red** @ 0.9α | ~24 pooled, drift outer-edge → wall; deeper central dip so it reads as a biconcave dish |
| Birth puff | `BirthPuff` | `0.70,0.62,0.50` pale marrow | one per real emission (`BoneMarrowManager.OnCellEmitted`), fades over 1.5 s |
| Base breach flash | `EffeBloom` | `0.86,0.10,0.12` red | expanding fade at the arrival lane on `PathogenAgent.OnReachedBase`, ~0.55 s |
| Node co-loc haze | `NodeColocGlow` | `0.55,0.85,0.85` cyan-white, ≤35%α | tracks the value-weighted centroid of `LymphNode.Coloc` |

All compartment field/mote elements -- villi included -- freeze with
`RoundClock.Frozen` (except an in-flight breach flash, which finishes --
it is sub-second).

Cytokine heat tint (`1.00,0.55,0.05`, up to 65% blend) is applied by
`BoardRenderer` **after** sprite/colour selection, unchanged.

## Effect flashes — five distinct silhouettes (`DegranulationFlash`)

Each event now has its own shape **and** timing, not just colour — so
they stay unmistakable overlapping, on a screenshot, and for colour-blind
players. Selected in `ShapeFor(color)` keyed off the burst colour.

| Event | Colour | Shape / timing |
|---|---|---|
| Neutrophil degranulation | `1.00,0.97,0.72` yellow-white | scattered granule stipple, ~0.40s |
| Gut-wall breach | `1.00,0.35,0.22` hot red | jagged spiky starburst, ~0.35s, largest |
| Efferocytosis (pile cleared) | `0.45,0.80,0.68` blue-green | soft filled bloom, ~0.55s, smallest |
| Stress-sense loud kill (§4b) | `0.95,0.40,0.80` magenta | shockwave ring + core, ~0.45s, 1.5× |
| Knowledge match (§5c) | `0.40,0.92,0.45` green | clean thin ring + dot, ~0.50s |

`DegranulationFlash.MaxConcurrent` (24) caps simultaneous flashes
(`GAME_DESIGN.md` §8) — requests past it are dropped.

**F9** in a build fires all five at once for a look.

## Sprint 21 — light cards, gutters, organs (`docs/COSMETIC_PASS_SPEC.md`)

The spec is the detailed reference. In short:

- **UI is light cream cards on the dark desk.** Tokens are in `UiTheme`:
  `CardFill`, `TileFill`, `Ink`/`Edge`, `InkDim`, `Accent` + `AccentLip`,
  `Gold`, `ChipDim`, `Bad`, `Heart`, `Hatch`. Every surface has a 3 px ink
  edge and a thicker bottom edge as its lift. The font is **Nunito**
  Regular / Bold / Black (`Assets/Resources/Fonts/`, OFL licence beside
  it). **Symbols are sprites** (`SpriteShapes.Icon*`), never font glyphs.
- **Docks.**
  - Top-right: the HUD (ATP, lives, round, START ROUND or wave progress).
  - Bottom-right: the shop tray, always open, one tile per item.
  - Bottom-left: the knowledge strip.
  - Top-left: the debug readout.
  - Over the board, on demand only: the picker, the upgrade panel, the
    expanded knowledge card, tooltips.
  - `FitCamera` reserves ≥15% of the screen height above and below the board.
- **"Hatched = designed, not built."** One rule across the UI: placeholder
  shop items and reached-but-unbuilt knowledge rungs carry the diagonal
  hatch (`UiTheme.ApplyHatch`, `PlannedPill`).
- **Board frame**: a 9-sliced `PlateFrame` at order 40 with an ink edge
  and drop shadow; corners in the desk colour. Three band tabs sit on its
  top edge (BLOODSTREAM / TISSUE / GUT LUMEN ↓).
- **Organs** are `OrganShapes` canvases, not 64 px sprites.

| Order | Organ layer |
|---|---|
| 1 | organ drop shadows (`OrganShadow` @0.40), node lymphatics (`Lymph`) |
| 2 | marrow space (`MarrowSpace`), node body (`NodeBody`) |
| 3 | bone (`Bone`), node follicles (`NodeFollicle`) |
| 4 | node co-localisation haze (was 3) |
| 5 | build pads (`BuildPad`, `PadSteel`) |
| 6 | select ring (`SelectRing`, white) |
| 7 | pad glyph: "+" when empty, the unit's sprite when placed |
| 40 | plate frame |

## HUD / panels — UI Toolkit, built from code (Sprint 16)

**There is no `OnGUI` left in the project.** Every screen-space surface is
UI Toolkit assembled in C# against `ImmunologyTD.UI.UiTheme` — no `.uxml`,
no `.uss`, no UI Builder. **One** asset:
`Assets/Resources/ITD_PanelSettings.asset` (`ScaleWithScreenSize`,
1920×1080 reference, `sortingOrder` 100, `clearColor` false), created by
script via `UiAssetSetup.CreatePanelSettings` and loaded in
`GameBootstrap.BuildUiRoot`. It is not optional: a `PanelSettings` made at
runtime carries no text settings, and a *player build* then throws in the
text shaper on every label — silently fine in the Editor. No package was
added: `com.unity.modules.uielements`
was already in the manifest — `com.unity.ugui` is still absent and still
not wanted. Full spec and rationale: `docs/UI_DESIGN.md`.

**Direction: the chart clipped to the specimen, not a cockpit.** The board
is a stained section and the agents are the only saturated things on it,
so the UI is quieter than both: flat translucent glass, hairline rules,
one type family, 3 px corners, no glow / bevel / gradient. Colour is spent
only where meaning must survive a glance.

| Token | Value | Used for |
|---|---|---|
| `PanelBg` | `0.059,0.055,0.067` @ 0.86 α | every panel (0.94 for the debug readout — it's an instrument) |
| `Ink` | `0.914,0.898,0.855` | primary text |
| `InkDim` | `0.545,0.522,0.478` | labels, effect text, compartment headings |
| `Rule` | `Ink` @ 0.14 α | 1 px borders and dividers |
| `Atp` | `0.796,0.722,0.471` | the ATP numeral — deliberately duller than neutrophil gold |
| `LivesOk` / `LivesLow` | `0.510,0.663,0.627` / `0.753,0.361,0.263` | lives; oxblood under 25% of max |
| `Accent` | `0.431,0.561,0.690` | "this is interactive" — buy bars, level dots, the board's selection rim |
| `Defeat` | `0.604,0.231,0.173` | GAME OVER |

Type scale: 26 px bold (stat numerals), 13 px (row names, buttons), 11 px
(effect text, cost, headings), 10 px uppercase + 0.10em tracking (panel
titles), 12 px monospace (debug readout only). Spacing is a 4 px unit.
Fonts come from `Font.CreateDynamicFontFromOSFont` and are assigned
explicitly at the root; the panel's default theme is a floor, not the
look — every element sets its own colour, border, radius and padding.

Where things are:

- **HUD** — top-right, always on. ATP / round / lives, the phase block and
  Start Round. A readout only earns a permanent spot if the player decides
  something from it every few seconds.
- **Shop** — right, under the HUD. Open **during rounds too**; collapses
  to a header strip while a round runs, one click to reopen.
- **Upgrade panel / tower picker** — float at the clicked marrow slot,
  mutually exclusive, with a breathing `Accent` rim on the slot itself
  (sorting order 6).
- **Debug readout** — bottom-left, monospace, **backtick to toggle,
  default off**. Everything the old top-left dump showed.
- **Compartment headings** — world-anchored UITK labels ("Bone marrow",
  "Lymph node"), 11 px `InkDim` over a hairline rule, projected each frame
  with `RuntimePanelUtils.CameraTransformWorldToPanel`.

The UITK panel is its own layer above the whole sprite sorting table
above; it does not participate in `sortingOrder`. The root and the dock
containers are `PickingMode.Ignore`, so a click that isn't on a panel
falls through to the physics raycaster — **check that first if marrow slot
clicks ever stop registering.**

## Fonts and Greek (Sprint 26)

**The shipped UI face is `ImmunoSans`**, not Nunito. It is Nunito with the
Greek block and a set of scientific symbols merged in, built by
`tools/merge_greek_font.py`. Nunito ships alongside it, unmodified, as the
fallback and the original; licensing for all three sources is in
`game/Assets/Resources/Fonts/ImmunoSans-OFL.txt`.

**Why it exists.** Immunology is written in Greek — IFN-γ, γδ T cells,
TNF-α, IL-1β — and Nunito contains no Greek at all. The game ships to
WebGL, where there are no system fonts to fall back on, so the glyphs have
to be in the file we ship. Donor glyphs are scaled to match Nunito's
x-height (Noto's is ~11% larger) so a γ sits on the same optical line as
the Latin beside it.

**The failure mode this guards against is silent.** UI Toolkit does not
warn, does not error and does not draw a missing-glyph box for an absent
character — the text is simply not there. The γδ tower name and the NK
card's "IFN-γ" blurb shipped that way, survived a build, a magnified
sprite dump and a playtest, and were caught by eye.

So: **never hand-maintain a list of "safe" characters.**
`UI/UiFontCoverage.cs` is generated from the font files themselves by the
merge script, and `Sprint25Verification` walks every player-facing string
against it. If you change the shipped fonts, re-run the script; if you add
a glyph the font lacks, the harness fails rather than the text vanishing.

Present: the whole Greek block, µ, °, ±, ×, ÷, ≤, ≥, ≈, ≠, −, arrows,
super/subscript digits, the middot and the dashes.
Absent: Coptic, and unassigned Greek codepoints.

## Cell silhouettes — keep immune cells off pathogen shapes

Two rules learned the hard way, both from the γδ T cell:

1. **No immune cell may share a pathogen's silhouette.** The first γδ
   sprite was an elongated capsule with a long nucleus — which is a
   drawing of a rod-shaped bacillus. On a board whose enemies are
   bacteria, that is not a near-miss, it is the wrong cell. Capsules are
   bacteria; immune cells are round, lobed, starred or squircular.
2. **Check the colour against the pathogens too, not just the other
   towers.** The same sprite was teal-green next to a green bacterium.
   The fix was to separate by *saturation* rather than compete for a hue:
   γδ is the only desaturated unit on the board.

The quick test is `tools/unity.sh SpriteShapeDump.DumpAll` followed by a
composite of every unit AND every pathogen, tinted, at both magnified and
board scale. A sprite that only ever gets looked at alone will pass.

**Known, unresolved:** the NK/ILC1 tower and the virion sit at nearly the
same hue (both purple). They differ in saturation and silhouette and read
acceptably today, but it is the next most likely confusion on the board.

## Sprint 35 — per-species pathogens, and the surfaces that name them

### Three channels, because colour is already full

`ROSTER_EXPANSION_SPEC.md` §2.2, now shipped. Identity is **silhouette
family (kingdom) × one tell (the mechanic) × size**, and **hue varies
only within a family** — violet for viruses, green for bacteria. Every
other hue on this board is already a meaning, so colour cannot be the
species channel; it is a tie-break, and the Sprint 35 raster dumps
confirmed it is the weakest of the three.

| Organism | Silhouette | Tell | Means |
|---|---|---|---|
| Rotavirus | knobbed ball, dense knobs | dark **wheel rim** + bright hub | the wheel is its name; the hub is NSP4, a toxin that acts on its own |
| *V. cholerae* | **comma** (three capsules, no tail) | bright 6-point **star** | acts without infecting anything |
| A/E *E. coli* (free) | long flat rod | none | in the lumen it is just an *E. coli* |
| A/E *E. coli* (anchored) | the same rod on a dark plinth | **solid dark anchor** | fixed in place, resists removal |

### Two rules learned by dumping the raster and looking at it

1. **Inside a filled shape, the only contrast is darkness.** A `FillRing`
   painted white into an already-opaque body is *invisible* — the Sprint
   23 lesson, re-learned here when rotavirus's wheel simply was not
   there. Use `InnerShadeRing` / `InnerShadeCapsule`.
2. **A tell must be large and bright, or it is noise at 20 px.** The
   first *V. cholerae* star was a 7 px additive mark; at board scale it
   read as a stray pixel. It is now 13 px and sits on a brightened patch.

**No flagella** (ART_DIRECTION §3.3) — they vanish under 20 px, and long
thin arms belong to the dendritic cell alone.

### The round banner (`RoundBannerView`)

Floats over the board, centred, 620 px, top 132 px — on-demand surfaces
float, permanent ones live in the gutters (COSMETIC_PASS_SPEC §2.3).

- Line 1: round number + phase rule, 11 px dim, uppercase.
- Line 2: **the vehicle, 22 px black.** This is the line the Sprint 33
  caption was trying to be.
- On a debut round only: an 86 px portrait, a `NEW` tag, the organism at
  19 px, and the warning at 14 px.
- Dwell 7 s plain / 16 s debut, fading 0.35 s, dismissed by a click, Esc,
  or the round starting. **`dt` is clamped to 0.1 s** so one slow frame
  cannot eat the card.

The first-sighting banner is the same geometry at half scale, 2.6 s, with
sprite and name only.

### The knowledge ribbon

A **five-card viewport** (960 px = 5 × 192) clipping a sliding strip that
holds the whole roster, ordered most-recently-seen first. Both edges carry
a 34 px fade — one eased alpha ramp (`SpriteShapes.FadeToRight`), tinted
`UiTheme.CardFill`, mirrored with a negative scale for the left — shown
only when there is content past that edge. A permanent fade is decoration
and, worse, a claim that there is more when there is not.

Dimming an organism's card (0.55) means **never met this run**, not
"knowledge is zero".

## Sprint 36 — profiles, mechanism lines, and what sits under what

### Layer order (back to front)

UI Toolkit paints siblings in order, so a dock's position under the root
*is* its depth. Since Sprint 36:

1. **`world-label-layer`** — organ tags ("LYMPH NODE", "BONE MARROW") and
   the marrow price chip. Anything pinned to a point on the board.
2. **The band tabs** — BLOODSTREAM / TISSUE / GUT LUMEN.
3. The four corner docks — HUD, shop, knowledge ribbon (and the profile
   that opens from it), debug readout.
4. **`float-layer`** — round banner, then the upgrade panel and the tower
   picker, then the knowledge "+8%" tokens.

**Rule: a thing that annotates the board goes in layer 1 or 2, never in
the float layer.** Before Sprint 36 the tags were added to the float
layer *after* the panels and so drew over them.

### The pathogen profile (`KnowledgeView`, element `pathogen-profile`)

A 540 px card above the ribbon. Top to bottom: a 68 px portrait disc (the
same per-species icon as the card), the name at 20 px Black, a subtitle
("Bacterium · stays outside your cells · 34% known"), then four sections
under 10 px upper-case dim headings — **Its strategy**, **What works
against it**, **What will not** (in `UiTheme.Bad`, bold), **What you have
learned to do to it** (the five rung chips).

- A "what works" row is a 14 px pip, a 13 px Black title and a 12 px dim
  reason. **Revealed:** pip filled in the species colour. **Locked:** pip
  empty, row at 0.6 opacity, title "Not learned yet", and the reason says
  what knowledge reveals it. A locked row never names the answer.
- A rung chip is 98 px: the rung's name at 10 px and a 9 px state line —
  `learned` (filled in the species colour, white text), `learned ·
  planned` (hatched), `at 30%` (the next one is outlined in the species
  colour, later ones at 0.7), or `no effect here` (grey, 0.55).

### The mechanism line (`BuyRow`, element `upgrade-mechanism`)

Under an upgrade's effect: 11 px in `UiTheme.AccentLip`, with a 3 px
`UiTheme.Accent` rule down its left edge and 6 px of padding. **The effect
is what you are buying; the mechanism is the biology behind it** — the
colour and the rule exist so the two read as different kinds of sentence.
The shop's hover card uses the same treatment (`shop-mechanism`). The
upgrade panel widened from 360 to 400 px to give the line its measure.

**Copy rules for a mechanism line:** one or two sentences, at most 190
characters; name the molecule; say what it physically does; no hedging.
