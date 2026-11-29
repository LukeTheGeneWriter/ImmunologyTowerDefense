# Board redesign spec — upgrades on the board, a bigger map, and synergy

Written 2026-11-29, after the Director's round-20 playtest. **Nothing here is
built.** This is the document he red-pens before Sprint 42 writes code.

Three changes he asked for in one sitting, and they interlock, which is why
they share a doc:

1. **Kill the shop.** "We may be able to eliminate the shop and have all of
   those upgrades be buyable by clicking the specific places they apply to
   like host cells or the lumenal boundary."
2. **Make the map bigger** with the space the shop gives back.
3. **A new progenitor buy panel** that fixes cell types to positions so there
   can be synergy edges between neighbours — "an upgraded helper T cell and a
   B cell" — with extra slots still costing money, and the panel showing
   "how synergy is needed for proper immune responses".

The order matters: (1) frees the screen space that (2) spends, and (2) decides
how much room (3) has. So (1) is the keystone and this doc leads with it.

---

## 1. Killing the shop

### 1.1 Why it is the right instinct

The shop is a **list of sentences about the board, sitting next to the board.**
Every row names an anatomical place — a host cell, the mucus layer, the
Peyer's patch — and then asks the player to find that place themselves. The
player reads "A virion still gets taken into a host cell, but far more often
it stays stuck in the bubble", looks at 325 cells, and learns nothing about
*where* that happens.

Clicking the host cell to buy the host-cell upgrade collapses that gap. The
upgrade's location becomes part of the teaching, for free. This is the same
move that made the pathogen inspector work in Sprint 36.

### 1.2 The eight rows, and where each would live

Current roster (`ShopItem`, `ShopView.cs`), with the click target each implies:

| Row | What it changes | Natural click target |
|---|---|---|
| **Host dsRNA sensor** | infected cell can self-destruct | **a host cell** |
| **Endosome trap** | virion trapped in the endosome | **a host cell** |
| **Glycocalyx (MUC17)** | host takes less grazing damage | **a host cell**, apical face |
| **Mucus turnover** | crypts flush a wider stretch, recharge sooner | **the mucus layer** at the lumenal boundary |
| **M-cell sampling** | Peyer's patch hands antigen to DCs | **the Peyer's patch** |
| **Complement** | baseline C3 in tissue fluid | **the tissue band** itself |
| **Crypt** | places a stem-cell niche | *(not an upgrade — see 1.4)* |
| **Cytokine sensing** | sharpens *every* unit's pull toward infection | *(no single place — see 1.4)* |

**Six of the eight map cleanly.** Three of those six land on the same object
(a host cell), which is a feature, not a collision: clicking a host cell opens
a small panel of *that cell's* three defences, grouped by anatomy, which is
how a textbook would group them anyway.

### 1.3 The interaction model

Clicking a host cell today opens the pathogen/cell inspector (Sprint 36). That
inspector is the right home — it already exists, already explains what you
clicked, and the upgrades belong in it as a purchasable section beneath the
explanation. **Proposal: no new panel. Extend the inspector.**

- Click any **healthy host cell** → inspector shows the cell, then three
  buyable rows (dsRNA sensor, endosome trap, glycocalyx) with level, price,
  and the mechanism line already written for each.
- Click the **mucus layer** → mucus turnover.
- Click a **Peyer's patch** → M-cell sampling.
- Click **bare tissue** → complement.
- Buying is **global**, not per-cell. This must be unmistakable in the copy:
  you are buying a *body-wide* trait by clicking an *example* of it. A player
  who thinks they upgraded one cell and must now click 324 more will quit.
  Suggested framing on every row: *"every host cell, everywhere"*.

> ⚠️ **The single biggest risk in this whole document.** "Click a thing to
> upgrade all things" is a genuine ambiguity, and it is the kind that does not
> show up in a harness — nothing headless in this project can judge whether a
> label reads as local or global. It needs a human to look at it. Build it
> behind the Director's eyes early in the sprint, not at the end.

### 1.4 The two rows that do not fit

Being honest about this now is cheaper than discovering it mid-sprint.

**Crypt is not an upgrade.** It *places a structure*. It is in the shop
because the shop was the only place to buy anything. In a board-click world it
belongs with placement — the same gesture as putting down a progenitor:
select "Crypt", click a wall slot. It should leave the upgrade system
entirely and join the tower picker.

**Cytokine sensing has no anatomical home.** It sharpens every unit's
chemotaxis — it is a property of the *signalling environment*, not of any
object you can click. Three options, in the Director's order of decision:

- **(a) Move it to the knowledge ladder.** Chemotactic sensitivity as a
  learned, run-wide capability. Fits its global nature; costs the ATP sink.
- **(b) Give it a home in the lymph node.** The node is already a clickable
  structure and already the place run-wide adaptive things live.
- **(c) Keep one tiny shop** for genuinely global traits. Defeats the point if
  it has one row; reasonable if the Director expects more global traits later.

**Recommendation: (b).** It keeps every upgrade on the board, and the node is
already the "systemic" object in the player's mental model.

### 1.5 What this costs in code

- `ShopView.cs` — deleted or reduced to nothing. ~250 lines.
- `ShopItem` / `ShopLedger` / `ShopTuning` — **keep all three.** The ledger is
  indexed by `ShopItem` ordinal and holds level state, prices, and the Sprint
  40 per-row cap. None of that is about *where the buy button is*. Renaming
  `ShopLedger` → `UpgradeLedger` is cosmetic and can wait.
- `UpgradeAudit` — the read-only view the Editor harnesses use. Must keep
  working, because `Sprint39Verification.RunRetiredClaimsAreGone` scans it to
  make sure retired copy stays dead. **Do not break this to save a file.**
- The inspector gains a purchasable section; the tower picker gains Crypt.

---

## 2. A bigger map

### 2.1 Current geometry, measured

`BoardConfig.cs`: 25 columns × 10 rows, threat axis horizontal.
Base band 6 + lumen band 6 → **tissue is 13 cells deep**, 10 lanes across.

### 2.2 The dead corner is not a size problem

The Director: "the bottom lanes are getting all the action and we rarely have
anything going on in the top right section of the board."

He also chose to fix this as spawn/routing now and revisit after the map
grows — which is right, because **making the board bigger will make this
worse, not better.** A bigger board with the same spawn distribution has
proportionally more dead ground. Fix the distribution first, then grow, then
re-measure. Sprint 41 does the first; this doc covers the third.

### 2.3 What to spend the space on

Growing the board is not automatically good: every added cell is a cell the
player must watch, and the 40-round curriculum is tuned against the current
depth. Two honest options:

- **(a) Deeper tissue** (more axis cells). Makes the base genuinely far,
  gives dissemination room, makes "defence in depth" real. **But it directly
  changes how long a pathogen takes to reach the base, which is the balance
  of every one of the 40 rounds.** A re-tune, not a free win.
- **(b) More lanes** (more cross cells). Widens the front without changing
  time-to-base, so the curriculum survives. Costs attention: more lanes to
  cover with the same number of cells.

**Recommendation: (b), modestly** — widen the cross axis, leave tissue depth
alone, and keep the retune small. Depth should only grow if the Director wants
the time-to-base curve re-tuned deliberately.

**Open question for the Director:** is the goal more *board*, or more *board
you can see*? A bigger grid at the same zoom and a same-sized grid drawn
larger are different wishes, and the shop's space serves the second one
better.

---

## 3. The synergy progenitor panel

### 3.1 What he asked for

A buy panel where cell types occupy **fixed positions**, so adjacency is
meaningful and "synergy edges" can be drawn between compatible neighbours —
his example, an upgraded helper T next to a B cell. Extra slots still cost
money. The panel should teach that synergy is needed for a proper response.

On whether synergy should gate or merely buff, his ruling:

> "We can run requirements where appropriate and bonuses where the biology
> allows. We'll stick to the literature. Some cells need to be licensed to
> kill, while other interactions provide support or survival cues."

### 3.2 The literature's answer

Pass complete — full brief with 36 resolved citations in
`docs/research/cell_synergy.md`. It adjudicated eleven edges and produced one
rule that settles the design question:

> **Licensing happens before the cell is a weapon. Support happens after.**

Of eleven edges, **four are honest gates, one gates an upgrade tier, and six
would be lies if implemented as gates.**

| Edge | Verdict |
|---|---|
| Dendritic cell → cytotoxic T | **REQUIREMENT** — at spawn only |
| Dendritic cell → helper T | **REQUIREMENT** |
| Dendritic cell → B cell | **REQUIREMENT** — positional |
| γδ T (IEL) ← epithelium | **REQUIREMENT** — partner is the *wall* |
| Helper T → cytotoxic T | **REQUIREMENT** at priming, **SUPPORT** after |
| Helper T → B cell | **SUPPORT** for baseline gut IgA; **REQUIREMENT** for the upgraded tier |
| Helper T → macrophage | SUPPORT (~20× activation) |
| NK/ILC1 ↔ dendritic cell | SUPPORT, bidirectional |
| NK/ILC1 → macrophage | SUPPORT |
| B cell ← epithelium | SUPPORT — partner is the *wall* |
| Macrophage → neutrophil | SUPPORT — and the sign can *invert* in the gut |

**Three findings that change the design, not just decorate it:**

1. **The gate must sit at spawn, never at the kill.** The CD4-help
   literature is about *priming*, not killing — Bennett 1998 states outright
   that CTL effectors can act alone when killing targets. So "a CTL may not
   kill unless a helper T is adjacent" would be a **fabrication**. "A CTL may
   not be *fielded* without its licence" is the real biology. This is the
   single most important line in the brief: it is the difference between a
   mechanic that teaches and one that invents.

2. **The Director's own example is the weaker of the two edges — in the gut.**
   Helper T → B cell is **support**, not a requirement, because T-independent
   IgA is real in the intestine. The genuine gut requirement is **dendritic
   cell → B cell**, and it is *positional*: Reboldi 2016 (Science) showed B
   cells that cannot reach subepithelial-dome dendritic cells have impaired
   IgA against oral antigen and commensals. That is a closer match to the
   proposed adjacency mechanic than the pair he suggested. **Worth his
   attention: it argues the panel's flagship edge should be DC→B.**

3. **Two cells' licensing partner is not a cell at all.** The γδ IEL is
   selected by epithelial BTNL molecules (Di Marco Barros 2016, and
   microbiota-independent), and the plasma-cell niche is fed by epithelial
   APRIL. Both want **adjacency to the wall**, not an edge to another
   progenitor. So the panel needs a wall/epithelium position, or those two
   cells have no honest partner in it.

**Where the literature does not settle it:** whether gut IgA class switching
happens in the lamina propria (Fagarasan 2001) or the Peyer's patch (Reboldi
2016). That decides whether the DC→B edge must be *literally adjacent* or
merely *upstream* — a real mechanical fork, and currently a genuine open
question rather than a gap in our reading.

Nothing contradicts the repo's existing positions; Sprint 38's plasma-cell
niche row is confirmed on all five of its points, and the standing "γδ needs
no priming" claim holds against leukocytes (its licence comes from the
epithelium instead).

The brief's own citations were audited with `tools/audit_citations.py`: 36
unique identifiers, all corroborated, exit 0. The pass caught one wrong
recall in flight — PMID 15331446 is Münz 2005, not the first author it had
been attributed to from memory. The audit tool is already paying for itself.

The pairs adjudicated:

- helper T → B cell (T-dependent vs T-independent antibody; and the gut is a
  special case, since T-independent IgA is real)
- dendritic cell → cytotoxic T (**does the licensing gate sit at priming or at
  every kill?** This single question decides whether the mechanic is a spawn
  gate or a per-kill gate, and they feel completely different to play)
- helper T → macrophage (IFN-γ classical activation)
- NK/ILC1 ↔ dendritic cell
- plasma-cell survival (BAFF/APRIL niche — already cited in this repo, must
  not be contradicted silently)
- γδ T / IEL — the repo's standing position is that it needs no priming
- macrophage → neutrophil recruitment

Fill this section from that brief. **Do not design the mechanic before the
brief lands**; the whole point of his ruling is that the biology picks which
pairs gate.

### 3.3 Design constraint learned the hard way this playtest

His round-20 loss came from buying every progenitor and no upgrades, which
left knowledge near zero, which left **CTLs and B cells dark all game** — a
hidden gate he read as "cytotoxic T cells are still under construction."

A synergy system is a gate system. It can reproduce that failure at larger
scale: a player who arranges their panel badly could find their adaptive
response simply does not work, with no explanation. So:

- **Every requirement must announce itself** — on the panel, before purchase,
  and on the board when it is unmet. A dark cell must say *why* it is dark.
- **Prefer a visible unmet edge to an invisible disabled cell.** If a B cell
  has no helper T, draw the missing edge in a warning colour. The absence
  should be the loudest thing on the panel.
- He kept the loss as fair ("losing due to a lack of adaptive learning is
  exactly what should happen") — the lesson is not "no gates", it is **no
  silent gates.**

---

## 4. What the Director decides before Sprint 42

1. **Cytokine sensing's home** — knowledge ladder, lymph node, or a one-row
   shop (§1.4). Recommendation: lymph node.
2. **Crypt moves to the tower picker** — confirm (§1.4).
3. **Bigger board: more lanes, or deeper tissue?** (§2.3) Recommendation:
   more lanes, because depth re-tunes all 40 rounds. And: more board, or the
   same board drawn bigger?
4. **Global-buy framing** — does "click one host cell, upgrade every host
   cell" read correctly to him on screen (§1.3)? This one needs his eyes,
   early.
5. **Synergy pairs** — which gate and which buff, once
   `docs/research/cell_synergy.md` lands (§3.2).

---

## 5. Explicitly out of scope here

- Round-start message copy. He liked them and is giving per-message feedback
  next sprint; the voice is his to set.
- The four Sprint 41 fixes (virus→base, game-over screen, lane distribution,
  knowledge trickle) — those are being built now, not specced here.
- Bolus riders and upgrade-path graphics — design agents, separate specs.
