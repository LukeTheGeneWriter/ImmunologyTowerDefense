# Teaching content — the Director's red-pen copy

**Status: second draft, 2026-11-27 — literature-checked, not yet
Director-approved.**

Every sentence below is in the build. This file exists so the Director can
mark it up in one place instead of hunting through six surfaces, per his
Sprint 36 instruction: *"we'll work together on the actual content so we
can make it feel like teaching... a student can see why we have certain
features of our immune systems."*

## How to use it

Strike through, rewrite in the margin, or write "flat" / "too much" beside
anything. The next pass applies the marks and the harness re-checks the
font coverage and lengths. **The source of truth is the code, not this
file** — it is generated from:

- `game/Assets/Scripts/UI/ProgenitorUpgradeCatalog.cs` — tower upgrades
- `game/Assets/Scripts/UI/ShopView.cs` — body shop
- `game/Assets/Scripts/Pathogens/PathogenSpecies.cs` — pathogen profiles

## Two things to know before reading

1. **Every "what works" line was written against the code, not the design
   docs.** A code audit behind Sprint 36 found seven places where the game
   already said something it does not do (`BACKLOG.md` → "Said but not
   done"), so no line here names a defence that is inert against that
   organism — even where a design doc says otherwise.
2. **The biology HAS now been fact-checked** (Sprint 37, 2026-11-27). Five
   parallel literature passes checked all ~40 sentences against PubMed and
   Consensus. **9 lines were wrong or misleading and have been rewritten;
   3 upgrade names or claims were changed; 2 findings were mechanic-level
   and are logged in `BACKLOG.md` rather than changed.** What survived is
   marked ✅ below. The full verdict table, with citations, is in
   `docs/LITERATURE_PASS.md`.

## Round messages — deliberately untouched

The taglines, debut cards and warnings from Sprints 33–35 are unchanged.
The Director asked to set the voice together; these three surfaces are
where the curriculum is actually taught, so they wait for the voice the
profiles and mechanisms establish.

---

## Tower upgrades — the mechanism line

Shown always, in blue with a rule down its left edge, under the effect.
At most 190 characters.


### Macrophage

**Efferocytic capacity** — *Clears debris markedly faster — frees dead ground to regrow.*

> A dying cell flips phosphatidylserine to its outer face as an eat-me signal. Bridging proteins coat it, MerTK grips those, and the meal actively calms the tissue.

**Sustained respiratory burst** — *+2 kills before the cell is spent — a macrophage line that works for longer before the marrow has to replace it.*

> NADPH oxidase pushes electrons onto oxygen to make superoxide inside the phagosome — a corrosive burst that costs the cell its whole sugar supply to run.

**Pseudopod reach** — *The cell touches — and clears — pathogens one tile further out.*

> Arp2/3 grows a branching mesh of actin that pushes the membrane outward and wraps it around the target.


### Neutrophil

**Controlled degranulation** — *The terminal burst does less collateral damage — less scarring from your own defence.*

> Granules are released in a set order. The most destructive, the azurophil granules carrying elastase, are the hardest to trigger.

**Extended lifespan (GM-CSF priming)** — *+1 kill before the cell degranulates — fewer terminal bursts, and less of your own collateral damage.*

> A neutrophil lives about a day, kept alive by the short-lived protein Mcl-1. GM-CSF keeps Mcl-1 topped up and postpones apoptosis.

**Rapid chemokinesis** — *The cell covers ground faster on its way to a signal.*

> Chemoattractants polarise the cell: actin pushes at the front while myosin II squeezes from the rear.


### Dendritic cell

**pMHC-II stabilisation** — *Each trip to the node is worth more presentations before the cell goes back for antigen.*

> A maturing dendritic cell switches off MARCH1, the enzyme that tags MHC II for destruction, so a peptide display that lasted ten hours now lasts over a hundred.

**CCR7 expression** — *The cell migrates faster — antigen reaches the node sooner.*

> CCR7 reads the chemokines CCL19 and CCL21, laid down by lymphatic vessels and the node itself — a trail straight to the T-cell zone.

**Fascin-bundled dendrites** — *Docks with one more helper-T cell at the same time — a cargo of antigen is shown to the node far sooner.*

> Fascin bundles actin filaments into the stiff cores of dendrites, spreading the cell's surface so that more T cells can touch it at once.


### Helper-T cell

**Clonal expansion** — *Proliferates faster and holds more helper-T cells in the node — a busier node teaches faster.*

> A matched T cell makes IL-2 and its own high-affinity IL-2 receptor, then divides every few hours. One cell becomes thousands.

**Functional avidity maturation** — *A near-miss barcode still teaches — and one meeting can inform two species at once.*

> The receptor itself never changes. The cell gathers its receptors and tunes its signalling so that less antigen is enough to trigger it.

**Lymph-node egress (S1P)** — *Cells cycle out sooner, refreshing the repertoire — but each one has less time to find its match.*

> S1P is plentiful in lymph and scarce inside the node. A T cell that puts its receptor S1PR1 back on its surface follows the gradient out.

**Memory T cells** — *The better you already know a pathogen, the more readily a meeting recognises it again.*

> When the fight ends about 95% of the clone dies. The few percent left stay as memory cells, kept alive by IL-7: far more numerous than before, and already primed.


### Cytotoxic T cell

**Granzyme B loading** — *Recognises and kills an infected cell faster once it is in contact.*

> Perforin punches pores and granzyme B gets through into the target, switching on the cell's own suicide enzymes. It dies from the inside, with its contents kept in.

**Interstitial patrol** — *Covers ground faster between targets.*

> T cells crawl like amoebae along collagen fibres, squeezing through gaps in the tissue instead of digesting a path.

**Immunological synapse reach** — *Engages infected cells one tile further out.*

> LFA-1 on the T cell grips ICAM-1 on the target and seals a ring. The granules fire into the gap inside it, so almost all the damage lands on the cell being held.


### NK cell (ILC1)

**IL-12 and IL-18 priming** — *Pulses its interferon signal more often.*  ⚠️ *renamed: see below*

> A dendritic cell feeds an NK cell IL-12 and IL-18 together. Either one alone does little; the pair is what makes it pour out interferon.

**IFN-γ diffusion** — *The interferon field reaches further — more macrophages caught per pulse.*

> Interferon-γ flips a macrophage into its killing state, flooding whatever it has swallowed with reactive oxygen and acid. Mouse cells add nitric oxide; human ones barely do.

**NKG2D expression** — *Senses stressed cells more readily — including some that are merely stressed.*

> Stressed cells raise surface flags (MICA, MICB, ULBPs) that the NKG2D receptor reads. Stress alone raises them; infection is not required.


### γδ T cell (IEL)

**Occludin-dependent intercalation** — *Patrols a wider stretch of wall.*

> The γδ cell makes its own occludin, the tight-junction protein, and uses it to slide between epithelial cells without breaking the seal.

**KGF-1 (FGF7) delivery** — *Mends dead barrier segments faster.*

> Keratinocyte growth factor from the γδ cell tells the surrounding epithelial cells to divide and close the gap.

**IL-15 trans-presentation** — *Holds more γδ cells in the epithelium. Past the first level the wall itself starts to suffer.*

> Enterocytes hold IL-15 on their surface to keep these cells alive. Too much of it, as in coeliac disease, licenses them to kill the wall.


### B cell

**Polymeric IgA assembly** — *Antibody is assembled and exported faster.*

> The J chain joins IgA molecules tail to tail. Only J-chain-linked IgA fits the transporter that carries antibody across the gut wall; a lone IgA cannot.

**Secretory component** — *Each antibody survives longer before it is spent.*

> The transporter, pIgR, is cut as it delivers the antibody. A piece stays wrapped around the IgA and shields it from the gut's proteases.

**Tissue survival niche** — *Holds more plasma cells in the tissue at once.*  ⚠️ *renamed twice: see below*

> A plasma cell lives only where the gut wall feeds it BAFF and APRIL. In people the longest-lived sit in that wall for a median of 22 years.


---

## Body shop — the hover card

Shown on hover, same blue treatment.

**Cytokine sensing** — *Sharpens every unit's pull toward infection.*

> Cells follow chemokine gradients through G-protein-coupled receptors. A more sensitive cell can follow a fainter trail.

**Mucus turnover** — *Your crypts flush a wider stretch of wall, and recharge sooner. Needs at least one Crypt.*

> Goblet cells release MUC2 mucin, which unfolds and swells into a gel the moment it hits the gut fluid. A burst of it carries away whatever is stuck to the wall.

**Host dsRNA sensor** — *A virus-infected cell can notice the virus and self-destruct cleanly, leaving a little antigen behind.*

> A healthy cell makes some double-stranded RNA of its own, and edits it so the sensors ignore it. MDA5 reads long foreign pieces, RIG-I short ones, and raises the alarm.

**Endosome trap** — *A virion still gets taken into a host cell, but far more often it stays stuck in the bubble and never infects.*

> Interferon primes a cell to swallow a virus and hold on to it. IFITM3 stalls it on the vesicle; 25-hydroxycholesterol packs that vesicle with cholesterol, and the virus never gets out.

> 🔬 **Sprint 40 reworked this row from the ground up**, and the warning
> that used to sit here is gone because the defect is fixed. The old row
> promised "a virion is less likely to get inside", which (a) described a
> mechanism no evidence supports and (b) was read by the
> *intracellular-bacterium* entry roll and by neither virus path, so it
> did nothing to viruses at all. The two best-evidenced
> interferon-induced defences against rotavirus — IFITM3 and
> CH25H/25-hydroxycholesterol — both let the virion in and then hold it
> in the late endosome. **The compartment is the teaching point: it gets
> in, and it does not get out.** Full pass with citations:
> `docs/research/viral_entry.md`.

**Glycocalyx (MUC17)** — *Host cells take less damage from a grazing bacterium.*

> MUC17 mucins stand on the microvilli like a dense brush. A bacterium has to get through it before it can touch the membrane beneath.

**Complement** — *Raises baseline C3 in the tissue: your cells kill free pathogens faster on contact.*

> C3 lands on surfaces at random, and only host surfaces carry proteins that switch it off again. Phagocytes have receptors for the tag that stays, and eat what it marks.

**Crypt** — *A stem-cell niche at the gut wall. Nearby tissue regrows faster.*

> Lgr5 stem cells at the base of each crypt divide about once a day. Their daughters climb the villus and renew the whole lining in about a week.

**M-cell sampling** — *The Peyer's patch samples pathogens in the gut and hands antigen to dendritic cells.*

> M cells have almost no brush border. They carry particles across the wall whole, into a pocket where dendritic cells are waiting.


---

## Pathogen profiles

One per organism. `Kind` is the subtitle, `Strategy` shows from the first
sighting, the numbered answers are revealed at 5% / 20% / 40% knowledge
(one / about three / about five teaching meetings), and the warning is the
debut card's negative, kept where it can be re-read.


### Virus

*Virus · hides inside your cells*

**Strategy.** It drifts in with the gut contents and cannot hurt you from the outside. Once the wall is breached it slips into one of your cells, turns that cell into a factory, and the copies move on to the neighbours.

**What will not work.** Your phagocytes cannot touch it once it is inside one of your own cells.

1. **Cytotoxic T cells** *(at 5%)* — They find the infected cell and make it die quietly, with almost nothing left behind. They can only see a virus you know to 10%.

2. **NK cell (ILC1)** *(at 20%)* — It needs no introduction to kill an infected cell, and its interferon makes the macrophages around it hit two and a half times as hard.

3. **Host dsRNA sensor** *(at 40%)* — The infected cell notices the virus for itself and self-destructs before the copies are finished.


### Intracellular bacterium

*Bacterium · hides inside your cells*

**Strategy.** It swims for the gut wall and multiplies there. Past the wall it walks through the tissue until it finds a healthy cell, climbs inside where nothing can touch it, and feeds until the cell bursts.

**What will not work.** Waiting will not help. Left alone, the cell it hides in bursts and releases the whole brood.

1. **Macrophages and neutrophils, early** *(at 5%)* — Outside a cell it is only a bacterium, and antibody can reach it there. Every one destroyed in the open is one that never reaches a cell of its own.

2. **Cytotoxic T cells** *(at 20%)* — Killing the cell it hides in before that cell bursts takes the whole brood down with it. They need 10% knowledge of it first.

3. **B cells** *(at 40%)* — A bacterium coated in antibody gets into a cell only a quarter as often, and dies faster on the way.


### Gut bacterium

*Bacterium · stays outside your cells*

**Strategy.** It swims for the gut wall, sticks, and divides. When enough of them crowd one spot the wall gives way, and they pour into the tissue and wear your cells down from the outside.

**What will not work.** No tricks, and no mercy either. If this one gets through, it is because nothing was there.

1. **Macrophages and neutrophils** *(at 5%)* — It never hides, so anything that eats can eat it. This is the job phagocytes evolved for.

2. **γδ T cell (IEL)** *(at 20%)* — It lives inside the wall itself, breaks up a crowd before the crowd can force a breach, and mends the damage.

3. **Secretory IgA** *(at 40%)* — Antibody at the wall sticks the bacteria together as they divide. A clump cannot crowd the wall, and the gut sweeps it away.


### Rotavirus

*Virus · hides inside your cells*

**Strategy.** It arrives in packets, so a crowd builds at the wall faster than its numbers suggest. It starts in the mature cells at the tip of the wall, never stops shedding new virus, and its toxin makes healthy neighbours it never entered flood the gut with salt and water.

**What will not work.** Ignoring a focus will not make it burn out — and the damage will outrun the infection.

1. **Cytotoxic T cells** *(at 5%)* — An infected cell will not stop shedding in time on its own. A killer T cell ends it cleanly — and against this virus, antibody in the gut matters just as much.

2. **Crypt** *(at 20%)* — The virus cannot reach the stem cells in the pits below, so they keep rebuilding what it destroys. A crypt triples regrowth around it.

3. **Host dsRNA sensor** *(at 40%)* — Its genome is long double-stranded RNA, the shape the cell's own sensors hunt for. A cell that senses it raises the alarm — and this virus carries a protein built to silence that alarm.


### Vibrio cholerae

*Bacterium · stays outside your cells*

**Strategy.** It does not steer for the wall. It swims straight and ends up everywhere. Where it sticks it kills nothing: its main toxin only makes cells pour out water, while its other proteins chew at the seams between them, so any crowd gathered there breaks through sooner.

**What will not work.** Hunting for dying cells will not find it. The wall it has taken looks perfectly healthy.

1. **γδ T cell (IEL)** *(at 5%)* — It sits in the wall and holds back the crowds that the toxin is helping through.

2. **Crypt, then Mucus turnover** *(at 20%)* — A crypt's goblet cells answer a crowd with a flood of mucus that carries it back out into the gut.

3. **Secretory IgA** *(at 40%)* — Antibody against this one's own coat sticks it together and keeps it off the wall. That — not protection from its toxin — is what a cholera vaccine gives.


### A/E E. coli

*Bacterium · stays outside your cells*

**Strategy.** On the wall it divides faster wherever the tissue behind it is dead or inflamed. Inflammation leaks oxygen and nitrate that it can breathe and its rivals cannot: it grows on the damage your own defence leaves behind.

**What will not work.** Clearing it messily will not work: the dead cells you leave behind the wall are what make it divide faster.

1. **Macrophages** *(at 5%)* — They eat the dead as well as the living. Debris a macrophage has cleared is inflammation this one can no longer feed on.

2. **Quiet kills: cytotoxic T, NK and γδ T** *(at 20%)* — A cell they kill dies by apoptosis and leaves a third of the mess a burst cell does.

3. **Secretory IgA** *(at 40%)* — Clumped at the wall it cannot crowd, and its daughters are born chained to the clump.


---

## The rungs of the knowledge ladder

Shown on the unlock ribbon when earned, and as chips in the profile. Two
of these were corrected this sprint for saying something the code does not
do; three of the five rungs are built.

| Rung | What it says | Built? |
|---|---|---|
| Cytotoxic T cells (10%) | Kill an infected cell cleanly: no collateral. | yes |
| Neutralising antibodies (20%) | Your B cells' antibody now coats it in the tissue: slower, weaker, easier to kill. | yes |
| Memory T cells (30%) | A burst of killer T cells when it returns. | **no** |
| Fc receptor (45%) | Antibodies tag it for your innate cells. | **no** |
| Secretory IgA (70%) | Antibody at the gut wall: coated pathogens clump together and are swept away. | yes |
| Specific sensing (90%, capstone) | Coated pathogens become beacons: search is solved. | **no** |

A rung that acts on an infected cell now reads **"no effect here"** for
every large bacterium, not only *Vibrio cholerae* — no large bacterium
ever enters a cell.

---

## End-of-run diagnosis — NEW in Sprint 41, first draft

Source: `game/Assets/Scripts/Rounds/RunDiagnosis.cs`.

One sentence on the game-over card, chosen from the run's own numbers. The
point is to answer *why*, because the Director's round-20 loss had a cause
he could not see from the board: he bought every progenitor and no
upgrades, so knowledge never moved and both knowledge-gated cells stayed
dark. The screen used to say `20 round(s) cleared.` and nothing else.

The 10% and 20% are read off `KnowledgeLadder` at runtime, not typed here,
so the sentence cannot drift from the mechanic.

| When | Sentence |
|---|---|
| **Won** | Your adaptive response learned every organism on the curriculum. That is what a vaccine does in advance. |
| **Knowledge never moved** (the Director's own loss) | Your adaptive immune system never learned anything. Dendritic cells carry antigen to the lymph node and helper-T cells match it there — without that, cytotoxic T cells and B cells stay locked, and innate defence alone does not hold. |
| **Below the CTL rung** | You started learning, but no single organism reached 10% — the threshold where cytotoxic T cells unlock. Knowledge is per-organism, so spreading it thin unlocks nothing. |
| **Between the rungs** | Cytotoxic T cells were online, but no organism reached 20%, so you never fielded a B cell and never got antibody. Infected cells were answerable; pathogens out in the lumen were not. |
| **Well-learned loss** | Your adaptive response was running — the invasion simply outpaced it. More defence earlier, or upgrades on the cells you already had. |

**Known weakness in this draft, flagged rather than hidden:** the
zero-knowledge sentence is doing three jobs at once — naming the failure,
explaining the DC→node→helper-T pipeline, and listing what stayed locked.
It is the longest sentence on the card and it appears at the worst moment
to read a long sentence. If the Director wants one job per sentence, that
is the one to split.

Also worth his ruling: the losing sentences currently render in the
warning colour (`UiTheme.Bad`), which makes the whole card read as a
telling-off. Neutral ink may teach better.
