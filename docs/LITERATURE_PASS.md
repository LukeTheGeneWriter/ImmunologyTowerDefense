# Literature pass — every teaching sentence, checked

**Run 2026-11-27 (Sprint 37), five parallel passes over PubMed and
Consensus.** This is the pass that Sprint 36 owed and could not finish:
the first attempt was stopped by a safety filter before it reported, and
only the fascin line had ever been verified.

**Result: 41 claims checked. 25 correct as written, 9 rewritten, 3 names
or framings changed, 2 findings are mechanic-level and were logged rather
than changed, 2 numbers turned out to be more current than the textbook.**

The corrected sentences are live in the build and mirrored in
`TEACHING_CONTENT.md`. This file is the evidence behind them — keep it
when a teacher or a student asks "says who?".

> **A second pass follows this one.** [Sprint 38](#sprint-38--the-niche-on-its-own)
> took a single row — the IgA plasma cell survival niche — and checked it
> on its own. It found **two more errors in a sentence Sprint 37 had just
> corrected**, which is the main thing to know about the bulk pass: five
> agents over 41 claims will catch the cell type and move on. Depth and
> breadth are different jobs.

---

## The nine lines that were wrong

Ordered by how badly a student would have been misled.

### 1. IFN-γ → iNOS → nitric oxide was a mouse fact written as human physiology

**Was:** *"Interferon-γ tells a macrophage to switch on iNOS and make
nitric oxide — the classically activated state that kills what it has
eaten."*

**Now:** *"Interferon-γ flips a macrophage into its killing state,
flooding whatever it has swallowed with reactive oxygen and acid. Mouse
cells add nitric oxide; human ones barely do."*

Human mononuclear phagocytes do not run the high-output iNOS/NO pathway.
Under controlled conditions with mouse positive controls, human
macrophages secreted **<0.1 µmol NO/10⁶ cells/24 h** after IFN-γ, LPS,
GM-CSF, TNF *or* bacteria, and they lack tetrahydrobiopterin synthesis
(Schneemann, *J Infect Dis* 1993). Cross-species RNA-seq confirms NOS2
induction is not conserved (Young, *ImmunoHorizons* 2018); reviewed as a
genuine mouse↔human divergence by Thomas & Mattila, *Front Immunol* 2014,
[10.3389/fimmu.2014.00479](https://doi.org/10.3389/fimmu.2014.00479). A
2025 preprint shows human macrophages fail to induce NOS2 even when the
cofactors are supplied.

**This was the worst line in the file.** A student would have carried it
out as human biology, and the species contrast is more interesting anyway.

### 2. The eosinophil plasma-cell niche does not replicate

**Was:** upgrade named *"Eosinophil-supported niche"*, mechanism *"A
plasma cell survives only where its neighbours supply APRIL and IL-6."*

**Now:** *"Tissue survival niche"* — *"A plasma cell lives only where the
gut wall feeds it BAFF and APRIL. In people the longest-lived sit in that
wall for a median of 22 years."*

> ⚠️ The Sprint 37 replacement was *"Stromal survival niche"* — *"A plasma
> cell lives only where neighbours hand it survival signals such as
> APRIL. Those niches are few, and a new cell has to displace an old one
> to take one."* **Sprint 38's dedicated pass on this one row retired that
> too**, for two further errors. See [Sprint 38](#sprint-38--the-niche-on-its-own) below.

The 2014 result (eosinophil-deficient mice have fewer IgA⁺ plasma cells,
Chu/Berek, *Immunity*, [10.1016/j.immuni.2014.02.014](https://doi.org/10.1016/j.immuni.2014.02.014))
**failed to replicate once littermate controls were used** (Singh,
*Immunology* 2019, [10.1111/imm.13110](https://doi.org/10.1111/imm.13110)),
and the originating lab's own follow-up — with the 2014 paper's second
author — concluded *"not eosinophils, but specific bacteria determine
mucosal IgA production"*: co-housing or microbiota transfer restored
normal IgA in eosinophil-deficient mice, with *Anaeroplasma* sufficient
(Beller, *Eur J Immunol* 2020, [10.1002/eji.201948474](https://doi.org/10.1002/eji.201948474)).
The accompanying commentary frames it explicitly as a replication failure
caused by missing littermate controls (Eberl & Vieira, *Eur J Immunol*
2020). A **region-specific** eosinophil→APRIL contribution does survive —
eosinophils are the only APRIL source in human ileum and right colon
(Sturm, *J Leukoc Biol* 2023) — but the flat claim does not.

IL-6 is also out: it supports mainly splenic plasma cells and circulating
IgG, **not IgA** (Eslami, *PNAS* 2024).

**This is the one change to a player-facing upgrade *name*.** The name was
the false part, not just its explanation.

### 3. "A cholera vaccine's protection is IgA" is not what the evidence says

**Was:** *"Antibody at the wall clumps it and blunts its toxin. This is
the protection a cholera vaccine gives."*

**Now:** *"Antibody against this one's own coat sticks it together and
keeps it off the wall. That — not protection from its toxin — is what a
cholera vaccine gives."*

The definitive review is blunt: *"cholera toxin is a dominant target of
the human antibody response… antitoxin responses are not associated with
long-term immunity, and are not effective correlates of protection for
cholera."* Protection is mediated by functional antibody against the
**O-polysaccharide-coated outer membrane**; the accepted correlate is the
serum vibriocidal titre, itself explicitly a surrogate (Iyer & Harris,
*J Infect Dis* 2021, [10.1093/infdis/jiab497](https://doi.org/10.1093/infdis/jiab497)).
LPS-specific IgA memory B-cell responses after live OCV do correlate with
lower post-challenge stool volume, so mucosal anti-LPS IgA is the best
guess at the real effector — a guess, not the measured correlate.

Footnote worth keeping: Dukoral does contain recombinant CT-B and gives
short-lived anti-toxin cross-protection against LT-producing ETEC, so
"blunts its toxin" was not pure fiction — just not why OCV protects
against cholera.

### 4. Rotavirus: an infected cell is not immortal, and CD8 T cells are not the clearance mechanism

**Was:** *"A cell infected by this one never burns out by itself.
Something has to end it, and a T cell ends it cleanly."*

**Now:** *"An infected cell will not stop shedding in time on its own. A
killer T cell ends it cleanly — and against this virus, antibody in the
gut matters just as much."*

Infected enterocytes do die by themselves, through apoptosis plus
accelerated turnover and shedding (Amimo, *Front Immunol* 2021,
[10.3389/fimmu.2021.793841](https://doi.org/10.3389/fimmu.2021.793841)).
And CD8 T cells are **not** required: β2-microglobulin-knockout and
anti-CD8-depleted mice cleared primary infection (Franco & Greenberg,
*J Virol* 1995), CD4 T cells alone resolved it in SCID mice, and
B cells/IgA were absolutely required for protection against reinfection
(Kushnir, *J Virol* 2001).

The new line keeps what is true of the game — a focus will not clear
itself in time — without the false absolute.

### 5. The dsRNA sensor claim was wrong twice

**Was:** *"Long double-stranded RNA does not occur in a healthy cell. The
sensors RIG-I and MDA5 detect it and raise the alarm."*

**Now:** *"A healthy cell makes some double-stranded RNA of its own, and
edits it so the sensors ignore it. MDA5 reads long foreign pieces, RIG-I
short ones, and raises the alarm."*

- **The absolute fails.** Healthy cells carry long endogenous dsRNA:
  native mitochondrial dsRNA from bidirectional mtDNA transcription,
  held in check by the degradosome and driving an MDA5-dependent
  interferon response when it escapes (Dhir, *Nature* 2018,
  [10.1038/s41586-018-0363-0](https://doi.org/10.1038/s41586-018-0363-0));
  and Alu inverted repeats, which ADAR1 A-to-I editing exists to mask
  from MDA5 — AGS-variant MDA5 does fire on them (Ahmad, *Cell* 2018,
  [10.1016/j.cell.2017.12.016](https://doi.org/10.1016/j.cell.2017.12.016)).
- **The sensors were swapped.** MDA5 is the **long**-dsRNA sensor, forming
  ATP-dependent filaments along the duplex and discriminating by length;
  RIG-I prefers **short** dsRNA with 5′-triphosphate blunt ends (Kato,
  *J Exp Med* 2008, [10.1084/jem.20080091](https://doi.org/10.1084/jem.20080091)).

The replacement teaches self/non-self discrimination as an active editing
job, which is a better lesson than the absolute ever was.

### 6. MerTK does not bind phosphatidylserine

**Was:** *"Receptors such as MerTK grip it and the corpse is swallowed
without alarm."*

**Now:** *"Bridging proteins coat it, MerTK grips those, and the meal
actively calms the tissue."*

MerTK binds the vitamin-K-dependent bridging ligands **Gas6 and Protein
S**, whose Gla domain binds PS; Gas6 lacking its Gla domain is a crippled
MerTK agonist (Lew, *eLife* 2014,
[10.7554/eLife.03385](https://doi.org/10.7554/eLife.03385)). The direct PS
receptors are TIM-4, BAI1 and Stabilin-2.

Second half upgraded, not corrected: efferocytosis is not passively
silent but **actively anti-inflammatory** — it suppresses IL-1β, IL-8,
TNF-α and GM-CSF while raising TGF-β1 and PGE₂, and that output is what
does the suppressing (Fadok, *J Clin Invest* 1998,
[10.1172/JCI1112](https://doi.org/10.1172/JCI1112); Doran/Tabas,
*Nat Rev Immunol* 2020, [10.1038/s41577-019-0240-6](https://doi.org/10.1038/s41577-019-0240-6)).

### 7. "The cell's own bleach" was on the wrong cell

**Was:** *"NADPH oxidase loads electrons onto oxygen to make superoxide
inside the phagosome — the cell's own bleach, and costly to keep
making."* (on a **macrophage** upgrade)

**Now:** *"NADPH oxidase pushes electrons onto oxygen to make superoxide
inside the phagosome — a corrosive burst that costs the cell its whole
sugar supply to run."*

Superoxide is not bleach. Bleach is hypochlorous acid, made by
**myeloperoxidase** from H₂O₂ and chloride, and MPO is a *neutrophil*
enzyme that mature macrophages largely lose on differentiation
(Winterbourn, *Annu Rev Biochem* 2016,
[10.1146/annurev-biochem-060815-014442](https://doi.org/10.1146/annurev-biochem-060815-014442)).
On a macrophage the old line taught the two cells' division of labour
backwards. The metabolic cost is real and dramatic: activated cells
divert all glucose-6-phosphate into the oxidative pentose phosphate
pathway and run upper glycolysis backwards to maximise NADPH (Britt,
*Nat Metab* 2022, [10.1038/s42255-022-00550-8](https://doi.org/10.1038/s42255-022-00550-8)).

### 8. Memory T cells: IL-15 is the CD8 story, not the helper story

**Was:** *"…maintained by IL-7 and IL-15: more numerous than before."*

**Now:** *"When the fight ends about 95% of the clone dies. The few
percent left stay as memory cells, kept alive by IL-7: far more numerous
than before, and already primed."*

Memory CD8 can use either IL-7 or IL-15 and fails without both, but
memory-phenotype **CD4** homeostatic proliferation is independent of
IL-7, IL-15 and IL-4 (Tan, *J Exp Med* 2002 — the finding is in the
title); for antigen-specific memory CD4, IL-7 matters and IL-15's role
remains unclear. On a **helper**-T upgrade the old pairing actively
misled. The numbers came free: ~5% of effectors survive contraction and
the memory pool is >1000-fold the naive precursor pool (Blattman,
*J Exp Med* 2002).

### 9. pMHC-II is tagged for destruction, not recycling

**Was:** *"…MARCH1, the enzyme that tags MHC II for recycling, so each
peptide stays on show for days."*

**Now:** *"…MARCH1, the enzyme that tags MHC II for destruction, so a
peptide display that lasted ten hours now lasts over a hundred."*

MARCH1 ubiquitination targets internalised pMHC-II for **lysosomal
degradation**; it does not change endocytosis kinetics at all, it changes
survival (Walseng, *PNAS* 2010,
[10.1073/pnas.1010990107](https://doi.org/10.1073/pnas.1010990107)).
Maturation-dependent MARCH1 downregulation is solid in human and mouse
DCs (De Gassart, *PNAS* 2008,
[10.1073/pnas.0708874105](https://doi.org/10.1073/pnas.0708874105)).
Measured half-life ~10 h in immature DCs → **>100 h** after inflammatory
maturation (Cella, *Nature* 1997) — numbers the code comment already
carried and the copy had blurred into "days".

---

## Four absolutes softened

Every one of these was flagged by asking the agents to hunt for words
like "cannot", "any", "only" and "never".

| Line | The problem | Now |
|---|---|---|
| **"and nowhere else"** (synapse) | Confinement is strong and is what makes killing specific, but sustained engagement restores secretion at distal non-polarised sites, and T cells kill bystanders paracrinely via diffusible TNF and IFN-γ. | "…so almost all the damage lands on the cell being held." |
| **"A bacterium cannot reach the membrane"** (MUC17) | Probabilistic, not a wall: Muc17-knockout mice translocate bacteria, and reduced MUC17 in non-inflamed Crohn's ileum permits recurrent bacterial contact (Layunta, *JCI Insight* 2024). | "…has to get through it before it can touch the membrane beneath." |
| **"Only that dimer fits the transporter"** | pIgR also carries tetrameric and pentameric IgA, and pentameric IgM. The requirement is J-chain-linked **polymeric** Ig (Kumar, *Science* 2020). | "Only J-chain-linked IgA fits… a lone IgA cannot." |
| **"M cells have no brush border"** | Reduced glycocalyx, irregular brush border, blunted microvilli — not absence (Mabbott, *Mucosal Immunol* 2013). | "almost no brush border" |

Plus **"C3 sticks to any surface that lacks the host's own protective
proteins"**, which was not merely absolute but backwards. C3 deposits on
nearby surfaces **including host cells**; what host regulators (factor H,
CD46, CD55, CR1, factor I) do is shut down the amplification afterwards,
and many pathogens evade marking precisely by hijacking those same host
regulators (Merle, *Front Immunol* 2015,
[10.3389/fimmu.2015.00262](https://doi.org/10.3389/fimmu.2015.00262)).
The discrimination is in the shutdown, not the landing — a better
sentence than the one it replaced.

---

## Two findings that are mechanics, not copy

Logged in `BACKLOG.md` → "Said but not done", **not changed**, under the
Sprint 36 rule: a mechanic change in a curriculum tuned with the gap in
place is a Director decision.

### The macrophage kill-budget is biologically inverted

"Sustained respiratory burst" gives **+2 kills before the cell is spent**.
But a macrophage is not consumed by eating — digesting a corpse
metabolically **primes it for the next round** (corpse-derived arginine →
putrescine → Rac1; Yurdagul, *Cell Metab* 2020). Being used up after N
kills is **neutrophil** behaviour, where it is exactly right: the cell
dies after its terminal burst and progressively loses granule content
even in transit.

Suggested shape if it is ever revisited: give the macrophage a **cooldown**
rather than a kill count, and keep the kill count on the neutrophil.

### "IL-15 priming" sold the wrong cytokine for its own effect

The row's field is the **IFN-γ aura rate**, but IL-15's documented payload
is **cytotoxic arming** (granzyme/perforin), not interferon. IL-15 alone
is a weak IFN-γ inducer in resting NK cells; the pair that drives it is
IL-12 with IL-18 — IL-15+IL-12 gave 24 ng/ml IFN-γ against **225** for
IL-18+IL-12 (Fehniger, *J Immunol* 1999).

**Resolved by renaming the row rather than changing the mechanic**, so the
name now matches the field: *"IL-12 and IL-18 priming"*. The IL-15
trans-presentation story is true and worth using — it belongs on a
cytotoxicity row, if the NK tower ever gets one.

---

## What came back better than it was written

The nicer half of a fact-check.

- **"Controlled degranulation does less collateral damage" is the
  best-supported claim in the file.** Neutrophils direct most primary and
  secondary granule release *into the phagosome* specifically to minimise
  host tissue damage, and they run a cell-intrinsic circadian
  "disarming" programme that depletes granule content to reduce
  inflammatory injury — lungs are protected when granule content is low,
  and it correlates with severity in pneumonia patients (Adrover,
  *Nat Immunol* 2020, [10.1038/s41590-019-0571-2](https://doi.org/10.1038/s41590-019-0571-2)).
  α1-antitrypsin deficiency is the human experiment.
- **"A neutrophil lives about a day" is more current than the textbook.**
  The modern estimate is a circulating **half-life of 0.77–0.79 days
  (~19 h)** from deuterated-glucose and heavy-water labelling fitted to a
  mechanistic model (Lahoz-Beneytez, *Blood* 2016,
  [10.1182/blood-2016-03-700336](https://doi.org/10.1182/blood-2016-03-700336)).
  The 6–8 h textbook figure was an ex-vivo labelling artefact; the 5.4-day
  headline (Pillay 2010) was refuted by showing its model assumed a
  physiologically untenable blood:precursor ratio. The game's line sits
  correctly between two discredited extremes.
- **Fascin's dendrite story has a number attached.** One antigen-bearing
  DC engages **more than ten T cells simultaneously** in an intact node,
  and those contacts happen on the dendrites, "at arm's length from the
  DC soma", letting one DC scan ~500–5000 T cells/hour (Bousso & Robey,
  *Nat Immunol* 2003; Miller, *PNAS* 2004). Fascin-null DCs are flatter
  with severely reduced membrane protrusive activity. **Honest caveat:**
  nobody has knocked down fascin and counted simultaneous engagements, so
  the causal chain is assembled from two literatures. It is a fair
  inference, and the weakest chain of the 41.
- **Rotavirus really does arrive in packets.** Rotavirus and norovirus are
  shed inside extracellular vesicles containing **virus clusters** that
  survive faecal-oral transit, deliver a high multiplicity of infection,
  are disproportionately more infectious than free virions, and increase
  disease severity (Santiana, *Cell Host Microbe* 2018,
  [10.1016/j.chom.2018.07.006](https://doi.org/10.1016/j.chom.2018.07.006)).
- **Cholera's "swims straight" is load-bearing.** Non-chemotactic,
  counterclockwise-biased (smooth, straight-running) *V. cholerae*
  out-compete wild type, are genuinely *more* infectious, and distribute
  aberrantly throughout the whole small intestine instead of their normal
  niche — and a clockwise-biased non-chemotactic mutant is **attenuated**,
  so the straightness specifically matters (Butler & Camilli, *PNAS*
  2004). Bacteria freshly shed from human stool are naturally in a
  low-chemotaxis, hyperinfectious state (Merrell, *Nature* 2002).
- **Enchained growth was remembered correctly.** High-avidity IgA
  cross-links **daughter cells**, preventing separation after division, so
  clumping is growth-dependent and works at realistic low densities —
  classical agglutination needs ≥10⁸ non-motile bacteria/g (Moor,
  *Nature* 2017, [10.1038/nature22058](https://doi.org/10.1038/nature22058)).
  Both IgA lines now say "sticks together **as they divide**" rather than
  implying collision-agglutination. Shown for *S.* Typhimurium, not yet
  for A/E *E. coli*.
- **The three γδ lines I trusted least are the cleanest in the file.**
  Occludin is expressed by γδ T cells and occludin-KO γδ cells are
  defective in interepithelial migration — it is essentially the title of
  the paper (Edelblum, *PNAS* 2012,
  [10.1073/pnas.1112519109](https://doi.org/10.1073/pnas.1112519109)).
  KGF has knockout **plus rescue** in colon (Chen, *PNAS* 2002; Meehan,
  *Mucosal Immunol* 2014). Enterocyte IL-15 trans-presentation and the
  coeliac mechanism are both documented, including that villous atrophy
  needs IL-15 raised in epithelium *and* lamina propria — which is
  exactly where the game charges for level 2 (Abadie, *Nature* 2020).
  Caveat for a teacher: G1 and G2 are mouse data.
- **A/E *E. coli* feeding on inflammation is real and not Salmonella-only
  — but the mechanism is better than the one I wrote.** *Citrobacter
  rodentium* uses its T3SS to trigger crypt hyperplasia → a mass of
  undifferentiated Ki67⁺ cells → raised mucosal-surface oxygenation → an
  aerobic-respiration fitness advantage, and blocking the hyperplasia
  removes the advantage (Lopez, *Science* 2016,
  [10.1126/science.aag3042](https://doi.org/10.1126/science.aag3042)).
  Inflammation-derived nitrate boosts *E. coli* growth (Winter, *Science*
  2013). So the fuel is **host-derived respiratory electron acceptors**,
  not corpses — and "it can breathe what its rivals cannot" is a sharper
  game idea than "corpses are food".
- **Lgr5 numbers hold.** Crypt-base columnar cells cycle in **21.5 h**
  (Schepers, *EMBO J* 2011), and enterocyte turnover is 2.81 d in mouse
  and 3.48 d in human by an 85-study, 1602-subject meta-analysis
  (Darwich, *Drug Metab Dispos* 2014). A 2026 Clevers review says 1–2
  weeks for small intestine, so the copy was hedged from "under a week"
  to "about a week".

---

## One live controversy the copy now dodges on purpose

**Granzyme B delivery.** The textbook picture — perforin holes the plasma
membrane, granzyme walks through — was seriously challenged by the
Lieberman lab's endosomal/"gigantosome" model (Thiery & Lieberman,
*Nat Immunol* 2011, [10.1038/ni.2050](https://doi.org/10.1038/ni.2050)),
and recent live-imaging reporters swing back toward plasma-membrane
entry. **Unsettled, not overturned.** The line was reworded so it never
names a membrane, and will stay true however the controversy resolves.

---

## Where the agents were wrong

One correction to the correctors, recorded because it is the failure mode
of a fact-check run on excerpts: the pathogen pass flagged *"They eat the
dead as well as the living"* as unsupported, reading "they" as the
bacterium. **"They" is the macrophages** — it is the A/E *E. coli*
answer, and macrophages eating dead cells is efferocytosis, verified by a
different agent in the same run. **No change made.**

The lesson for the next pass: give the agent the surrounding context, not
just the sentence, or it will misread the referent and confidently
correct something true.

---

# Sprint 38 — the niche on its own

**Run 2026-11-27, same day, one row.** The Director read the Sprint 37
report and said the IgA niche needed a pass of its own, adding: *"it is
fine to add or remove upgrades if we can't find evidence to support
them."*

**Verdict: the upgrade is KEPT, on evidence — and changed again.** The
gut plasma cell survival niche is real, and better evidenced than when
the row was written. But a dedicated pass found **two more errors and a
third name**, both of them in the sentence Sprint 37 had just written.
The bulk pass had corrected the cell type and stopped there.

## What was right, and is now better evidenced

A plasma cell really does depend on signals handed to it by the tissue it
sits in, and really does die quickly once removed from that tissue. That
is the whole premise of the upgrade and it holds.

## Error 1 — "Stromal" named the wrong tissue

The best-evidenced source of plasma cell survival signals *in the gut* is
the **epithelium**, not the stroma. The hard genetics: deleting EGFR
specifically in intestinal epithelial cells abolishes both the induction
of *April* and the gain in lamina propria IgA⁺ plasma cells, while
treating B cells directly does nothing (Wang, *Mucosal Immunol* 2016,
[10.1038/mi.2016.57](https://doi.org/10.1038/mi.2016.57)). Epithelial
APRIL and BAFF production is the organising fact of the current review
literature (Pracht, *Front Immunol* 2023,
[10.3389/fimmu.2023.1114348](https://doi.org/10.3389/fimmu.2023.1114348)).

Fibroblasts and macrophages do contribute — a Col1a1⁺ PDPN⁺ fibroblast
network is a major BAFF and CXCL12 source and holds plasma cells by
CD44-dependent *contact*, synergising with macrophages — but the best
source for that is an unpublished thesis (Renevey 2019, 0 citations), so
it cannot carry a player-facing name on its own.

**So "stromal" was a jargon word that was also wrong.** The replacement
says "the gut wall", which is true, is what the student can see, and is
the thing the game already draws.

## Error 2 — APRIL alone was too narrow

For IgA specifically, **both** ligands are load-bearing: *"to efficiently
target plasma cells, in particular IgA-producing ones, dual inhibition of
BAFF and APRIL is required"* (Eslami, *PNAS* 2024,
[10.1073/pnas.2404309121](https://doi.org/10.1073/pnas.2404309121)).
The same paper is the source for keeping IL-6 out: it supports mainly
splenic plasmablasts and circulating IgG, **not IgA**.

## Error 3 — "has to displace an old one" is the contested claim, and the measurement goes the other way

This was the weakest sentence in the row, and it is a live controversy
where the direct measurement disagrees with it.

- **Against displacement:** time-stamping antibody-secreting cells with a
  genetic reporter found turnover **unaffected by altered plasma cell
  production**, *"arguing against competition for niches as a major
  driver of turnover"*, with steady-state dynamics *"governed by niche
  vacancy rather than displacement"* (Robinson, *Immunity* 2023,
  [10.1016/j.immuni.2023.04.015](https://doi.org/10.1016/j.immuni.2023.04.015)).
  Worth noting: the senior author is Tarlinton, who had reviewed the
  displacement model sympathetically in 2020 — his own lab's measurement
  went against it.
- **For competition:** blocking APRIL and BAFF disrupts bone marrow
  plasma cell clusters, and CD138 levels set competition between nascent
  and mature plasma cells (Park, *Cell Reports* 2025,
  [10.1016/j.celrep.2025.116123](https://doi.org/10.1016/j.celrep.2025.116123)).
  **But that is bone marrow clusters, not gut.**

Nothing supports displacement in the intestine.

**The mechanic was right all along.** `MaxActiveChildren` is a ceiling on
the standing population — a slot opens and the next cell fills it. That
*is* the vacancy model. Sprint 37 wrote a sentence that described a
fight the code never implemented.

## The replacement's number, and why it names a species

> *"A plasma cell lives only where the gut wall feeds it BAFF and APRIL.
> In people the longest-lived sit in that wall for a median of 22 years."*

The 22 years is **human carbon-14 birth-dating of genomic DNA**, which is
about as direct as a lifespan measurement gets. Three plasma cell subsets
were resolved in human small intestine; the CD45⁻ subset showed **no
replacement** at a **median age of 22 years**, the CD45⁺ subset a median
of 11, and **rotavirus-specific clones sat entirely within the long-lived
CD19⁻ subsets** (Landsverk, *J Exp Med* 2017,
[10.1084/jem.20161590](https://doi.org/10.1084/jem.20161590)). Gut
plasma cells had been assumed short-lived before this.

That last detail is a gift: this game has a rotavirus. The antibody that
protects an adult against it is being made by cells that have been
sitting in the gut wall since childhood.

**"In people" is not decoration.** Mouse says the opposite about the
*cell*: recurrent clones continuously reseed the gut plasma cell
population, so it is **clonal rather than cellular longevity** that
shapes homeostatic IgA (Simons, *Immunity*, December 2025,
[10.1016/j.immuni.2025.11.005](https://doi.org/10.1016/j.immuni.2025.11.005)).
The harness asserts the species marker is present for exactly this
reason — this is the ninth time in two sprints that a mouse-versus-human
split has been the thing that made a sentence false.

## The eosinophil retirement, re-checked from primaries

Sprint 37 took this from agent reports. Checked directly this time, it
holds, and the detail is sharper than I had it:

- **Original:** Chu, *Immunity* 2014,
  [10.1016/j.immuni.2014.02.014](https://doi.org/10.1016/j.immuni.2014.02.014)
  — ΔdblGATA-1 and PHIL mice, fewer IgA⁺ plasma cells.
- **Replication failure:** Singh, *Immunology* 2019,
  [10.1111/imm.13110](https://doi.org/10.1111/imm.13110) — littermate
  controls, *"no differences in IgA production or IgA-expressing plasma
  cells between naive littermates in the small or large intestine."*
- **The originating group's own retraction of the mechanism:** Beller,
  *Eur J Immunol* 2020,
  [10.1002/eji.201948474](https://doi.org/10.1002/eji.201948474) — *"not
  eosinophils, but specific bacteria determine mucosal IgA production."*
  **Beller is Chu 2014's second author**, same institute (DRFZ Berlin).
  *Anaeroplasma*-enriched microbiota, acting through Tfh TGF-β, was
  sufficient when transferred.
- **Commentary:** Eberl & Vieira, *Eur J Immunol* 2020,
  [10.1002/eji.202048615](https://doi.org/10.1002/eji.202048615) —
  *"eosinophils are not required to maintain IgA-producing plasma cells
  in the intestine, contrary to earlier reports."*

## One mechanic-level finding, logged not built

The epithelium feeding the plasma cells means **damage to the wall should
lower the plasma cell ceiling.** The game already models wall damage and
already has a ceiling; nothing connects them. That is a Director
decision about a tuned curve, so it is `BACKLOG.md` row 10, not a change.

## A note on my own citations

Four of the five DOIs I typed into the code comment from memory before
checking were **wrong** — Chu, Wang, Robinson and Park. All four were
caught by resolving every one against PubMed before committing, which is
the standing rule in this project for exactly this reason. The numbers
above are resolved. If you are extending this file, resolve yours too;
a plausible DOI is not a DOI.
