# Cell–cell synergy in the gut: what is licensed, what is merely supported

Research compiled **2026-11-29** via PubMed. Every DOI and PMID below was resolved against
PubMed *before* it was written down — none was recalled from memory — and
`tools/audit_citations.py` was run on the finished file: **35 CORROBORATED, 1 YEAR_OFF, 0
SUSPECT, 0 DEAD.** The single YEAR_OFF is deliberate — `10.1038/mi.2016.57` is epub 2016 /
print 2017, and this file calls it "Wang 2016" to match the name the repo already uses in
`Sprint38Verification.cs` and `LITERATURE_PASS.md`. Claims I could not source are marked
**UNVERIFIED** rather than filled in.

Per the PubMed tool's terms: material retrieved from PubMed is identified as such, and a DOI
link is given for every PubMed-sourced article referenced.

**The question this answers.** The Director wants a progenitor buy panel that fixes cell kinds
to board positions so adjacent cells can form "synergy edges", and ruled that we "run
requirements where appropriate and bonuses where the biology allows… Some cells need to be
licensed to kill, while other interactions provide support or survival cues." So each candidate
pair is adjudicated into one of two buckets:

- **(A) REQUIREMENT / LICENSING** — cell X genuinely cannot perform the function without a
  signal from cell Y. A hard gate is biologically honest.
- **(B) SUPPORT / SURVIVAL CUE** — cell X works alone but survives longer, proliferates more,
  or performs better next to Y. A bonus is honest; **a gate would be a lie.**

The cells on the board are `Macrophage`, `Neutrophil`, `DendriticCell`, `HelperT`,
`CytotoxicT`, `NaturalKiller` (ILC1), `GammaDeltaT` (IEL), `PlasmaCell` (shown to the player as
"B cell") — `game/Assets/Scripts/Units/UnitProfile.cs`.

---

## 0. The three findings that should change the design

**1. The single most important distinction in this whole brief is *when* the gate fires.**
The CD4→CD8 "help" literature is about **priming**, not killing. A primed CTL kills perfectly
well with no helper in sight — Bennett and colleagues state it outright in the first lines of
their abstract: *"Although CTL effectors can act alone when killing target cells, their
differentiation from naive CD8-positive T cells is often dependent on 'help'"*
([Bennett et al. 1998, Nature](https://doi.org/10.1038/30996)). So a requirement checked **at
spawn** is honest and a requirement checked **at every kill** is a fabrication. Those are the
same word "requirement" attached to two different game mechanics, and only one of them is true.

**2. Two of the eight cells have their real licensing partner *outside* the buy panel.**
The γδ IEL is selected and functionally tuned by the **epithelium** (BTNL/Btnl molecules), not
by any leukocyte; and the plasma cell's survival niche in the gut is fed by the **epithelium**
too (EGFR-dependent APRIL). Both are genuine, strong, gate-grade interactions — and neither is
a cell the player can place next door. Building them as cell-to-cell adjacency would teach the
wrong partner. They want **wall adjacency**, which the game already has a concept of.

**3. "NK licensing" is a false friend.** It is a specific technical term for self-MHC-I
*education during development* ([Kim et al. 2005, Nature](https://doi.org/10.1038/nature03847)),
not a neighbour-cell interaction at all. It must not become a board edge. The repo already has
this right — `docs/research/research_nk_unconventional.md` calls education "a **rheostat on
effector strength**, not a switch" — and nothing found in this pass disturbs that.

---

## 1. Verdict table

| # | Pair | Verdict | Strongest citation | What exactly is gated or buffed |
|---|---|---|---|---|
| 1 | **DendriticCell → CytotoxicT** | **REQUIREMENT (at priming only)** | [Jung et al. 2002, Immunity](https://doi.org/10.1016/s1074-7613(02)00365-5) | No DC → **no CTL is ever primed**. Gate sits at spawn. Killing, once primed, is unlicensed. |
| 2 | **HelperT → CytotoxicT** | **REQUIREMENT (at priming) + SUPPORT (persistence, arrival)** | [Ridge, Di Rosa & Matzinger 1998, Nature](https://doi.org/10.1038/30989) | Help licenses the **DC**, not the CTL. Gates the *helped-quality* CTL: recall expansion and memory. Buffs entry into infected tissue. |
| 3 | **DendriticCell → PlasmaCell** (gut IgA) | **REQUIREMENT** | [Reboldi et al. 2016, Science](https://doi.org/10.1126/science.aaf4822) | B cells that cannot reach subepithelial-dome DCs have **impaired IgA against oral antigen and commensals**. Gates the IgA response, via DC αvβ8-activated TGF-β. |
| 4 | **HelperT → PlasmaCell** | **SPLIT: SUPPORT for baseline gut IgA, REQUIREMENT for the high-affinity/specific tier** | [Macpherson et al. 2000, Science](https://doi.org/10.1126/science.288.5474.2222) | Much anti-commensal IgA is **T-independent**. But class switching to anything past IgM needs CD40L. Gate the *upgraded* antibody, never the baseline. |
| 5 | **HelperT → Macrophage** | **SUPPORT (very large multiplier)** | [Nathan et al. 1983, J Exp Med](https://doi.org/10.1084/jem.158.3.670) | IFN-γ raises macrophage killing from **2.6% → 54%** of targets. The macrophage works alone, just badly. Multiplier, not gate. |
| 6 | **NaturalKiller (ILC1) ↔ DendriticCell** | **SUPPORT, bidirectional** (near-gate for the *primed* state) | [Lucas et al. 2007, Immunity](https://doi.org/10.1016/j.immuni.2007.03.006) | DC-trans-presented IL-15 was *"necessary and sufficient"* for NK priming in vivo; NK in turn matures the DC. Buffs both. |
| 7 | **PlasmaCell ← tissue/epithelium** (**not** another cell) | **SUPPORT — and the partner is the wall** | [Wang et al. 2016, Mucosal Immunol](https://doi.org/10.1038/mi.2016.57) | Epithelial APRIL + BAFF set how many plasma cells the tissue can hold. **No immune-cell partner survives the evidence.** |
| 8 | **GammaDeltaT ← epithelium** (**not** another cell) | **REQUIREMENT — and the partner is the wall** | [Di Marco Barros et al. 2016, Cell](https://doi.org/10.1016/j.cell.2016.08.030) | Epithelial BTNL/Btnl molecules select and license the local γδ compartment. **No leukocyte licenses it.** Repo's "needs no priming" survives, with this correction. |
| 9 | **Macrophage → Neutrophil** | **SUPPORT** (and in the gut the sign can **invert**) | [De Filippo et al. 2013, Blood](https://doi.org/10.1182/blood-2013-02-486217) | Without macrophages neutrophils **still extravasate** but cannot penetrate to the target. Buffs reach/depth, not arrival. |
| 10 | **NaturalKiller → Macrophage** | **SUPPORT** (repo's existing position, unchanged) | [Fuchs et al. 2013, Immunity](https://doi.org/10.1016/j.immuni.2013.02.010) | Intraepithelial ILC1 are IL-12/IL-15-driven IFN-γ producers; the output is a macrophage upgrade. |
| 11 | **DendriticCell → HelperT** | **REQUIREMENT** (partly UNVERIFIED for CD4 specifically) | [Jung et al. 2002, Immunity](https://doi.org/10.1016/s1074-7613(02)00365-5) | DC ablation abrogates priming. The CD8 arm is directly measured here; **I did not resolve a primary CD4-specific ablation paper in this pass — UNVERIFIED.** |

Compact form, for the panel spec:

```
DendriticCell -> CytotoxicT      REQUIREMENT (spawn-time)
HelperT       -> CytotoxicT      REQUIREMENT (spawn-time) + SUPPORT (recall, arrival)
DendriticCell -> PlasmaCell      REQUIREMENT
HelperT       -> PlasmaCell      SUPPORT baseline / REQUIREMENT for upgraded tier
HelperT       -> Macrophage      SUPPORT
NaturalKiller <-> DendriticCell  SUPPORT (both directions)
PlasmaCell    <- epithelium      SUPPORT   (wall, not a cell)
GammaDeltaT   <- epithelium      REQUIREMENT (wall, not a cell)
Macrophage    -> Neutrophil      SUPPORT
NaturalKiller -> Macrophage      SUPPORT
DendriticCell -> HelperT         REQUIREMENT
```

---

## 2. Per-pair detail

### 2.1 DendriticCell → CytotoxicT — the gate is real, and it is at spawn

According to PubMed, Jung and colleagues built an inducible diphtheria-toxin system to ablate
CD11c⁺ DCs in vivo and found that *"in vivo DC are required to cross-prime CTL precursors"* —
DC-depleted mice *"fail to mount CTL responses to infection with the intracellular bacterium
Listeria monocytogenes and the rodent malaria parasite Plasmodium yoelii"*
([Jung et al. 2002, Immunity](https://doi.org/10.1016/s1074-7613(02)00365-5)). This is a clean
ablation result on the exact function the game models: an infected cell's antigen reaching a
CD8 T cell.

**Effect size:** binary in that experiment — failure to mount a response, not a reduction.

**Counter-evidence / scope:** the requirement is for *cross-presentation* of cell-associated
antigen. Cells that are themselves directly infected can present endogenous antigen on MHC-I,
which is why the paper frames the DC pathway as the mechanism for *exogenous* antigen. For a
tower-defense board where the player's CTL must learn about an infected enterocyte it did not
itself infect, cross-priming is the right model and the gate holds.

### 2.2 HelperT → CytotoxicT — "licensing" belongs to the DC, not the killer

Three papers published back to back in the same 1998 issue of *Nature* established the
mechanism, and all three say the help is delivered **to the antigen-presenting cell**:

- Ridge, Di Rosa and Matzinger showed the three-cell problem does not need a simultaneous
  meeting: *"the helper cell can first engage and 'condition' the dendritic cell, which then
  becomes empowered to stimulate a killer cell"*, and that this step *"can be bypassed by
  modulation of the surface molecule CD40, or by viral infection of dendritic cells"*
  ([Ridge et al. 1998, Nature](https://doi.org/10.1038/30989)).
- Bennett and colleagues: *"signalling through CD40 on the antigen-presenting cells can replace
  the requirement for T<sub>H</sub> cells"*
  ([Bennett et al. 1998, Nature](https://doi.org/10.1038/30996)).
- Schoenberger and colleagues: *"CD40-CD40L interactions are therefore vital in the delivery of
  T-cell help for CTL priming"*
  ([Schoenberger et al. 1998, Nature](https://doi.org/10.1038/31002)).

Note the last clause of each: **priming**. The 2003 trio pinned down what is actually lost
without help, and it is not the first kill:

- Janssen and colleagues: *"CD4+ T cells are dispensable for primary expansion of CD8+ T cells
  and their differentiation into cytotoxic effectors. However, secondary CTL expansion… is
  wholly dependent on the presence of T<sub>H</sub> cells during, but not after, priming"*
  ([Janssen et al. 2003, Nature](https://doi.org/10.1038/nature01441)).
- Shedlock and Shen: depletion *during the recall response* had minimal effect; depletion
  *during priming* produced memory cells that responded poorly to reinfection
  ([Shedlock & Shen 2003, Science](https://doi.org/10.1126/science.1082305)).
- Sun and Bevan: CD4-deficient mice mounted a primary response to *Listeria* **equal to wild
  type** and cleared the infection, but *"protective memory to a challenge is gradually lost"*
  ([Sun & Bevan 2003, Science](https://doi.org/10.1126/science.1083317)).

**One genuine effector-stage dependency does exist, and it is about movement, not killing.**
Nakanishi and colleagues found that *"fully helped effector CTLs are themselves not
self-sufficient for entry into the infected tissue"* — CD4 cells control CTL migration
indirectly through IFN-γ and induced local chemokine secretion
([Nakanishi et al. 2009, Nature](https://doi.org/10.1038/nature08511)). This is a mucosal model
(vaginal HSV-2), so it is the closest thing in this list to a barrier-surface effector-stage
requirement.

**Controversy, stated plainly:** help-dependence is **pathogen-dependent, not universal**.
Ridge's abstract says the CD40 bypass *"may explain the long-standing paradoxical observation
that responses to some viruses are helper-independent"*. A strongly inflammatory infection
licenses the DC by itself. So a universal hard gate on CTL spawn overstates the literature; a
gate that an inflammatory/innate signal can also satisfy is the accurate version.

### 2.3 DendriticCell → PlasmaCell — the gut's most under-appreciated gate

This is the pair the brief was most surprised by, and it argues for a REQUIREMENT edge the
Director's example did not include.

Reboldi and colleagues showed that activated B cells use CCR6 to reach the **subepithelial dome
(SED)** of Peyer's patches, where they undergo prolonged interactions with SED dendritic cells.
Those DCs augment IgA by **integrin αvβ8-mediated activation of TGF-β**, and *"in mice where B
cells cannot access the SED, IgA responses against oral antigen and gut commensals are
impaired"* ([Reboldi et al. 2016, Science](https://doi.org/10.1126/science.aaf4822)).

Two features make this especially good game material:

1. It is **positional**. The requirement is literally that the B cell be in the right place next
   to the right cell — which is exactly the mechanic the Director is proposing.
2. It is a **three-cell chain**: the same paper reports that PP IgA class switching *"requires
   innate lymphoid cells, which promote lymphotoxin-βR-dependent maintenance of DCs"*. The DC
   that licenses the B cell is itself kept alive by an ILC. The game has no ILC3 tower, so this
   third link is currently unmodelled — flagged for `BACKLOG.md`, not for this panel.

Independently, Mora and colleagues showed GALT dendritic cells *"induce T cell-independent
expression of IgA and gut-homing receptors on B cells"*, with retinoic acid conferring gut
tropism and synergising with DC-derived IL-6 or IL-5 to induce IgA secretion; vitamin-A-deficient
mice *"lacked IgA-secreting cells in the small intestine"*
([Mora et al. 2006, Science](https://doi.org/10.1126/science.1132742)).

That second paper is the crucial one for the panel's logic: **the DC can drive gut IgA without
any T cell present.** The DC edge and the HelperT edge are not redundant, and the DC edge is the
stronger of the two in the gut.

### 2.4 HelperT → PlasmaCell — the textbook answer is wrong at the mucosa

**The systemic requirement is genuine and it is a human genetic result.** Allen and colleagues
found point mutations in CD40L in X-linked hyper-IgM syndrome; the disease is *"characterized by
elevated concentrations of serum IgM and decreased amounts of all other isotypes"*, and the
conclusion is that *"these CD40L defects lead to a T cell abnormality that results in the
failure of patient B cells to undergo immunoglobulin class switching"*
([Allen et al. 1993, Science](https://doi.org/10.1126/science.7679801)). Patient B cells
responded normally to wild-type CD40L — the defect is purely in the help being offered. That is
about as clean a licensing result as immunology has.

**And in the gut it does not generalise.** Macpherson and colleagues analysed IgA against
intestinal commensal antigens and found it *"was not simply 'natural antibody' but was
specifically induced and responded to antigenic changes within an established gut flora"* — yet
*"a significant proportion of this specific anti-commensal IgA induction was through a pathway
that was independent of T cell help and of follicular lymphoid tissue organization, which may
reflect an evolutionarily primitive form of specific immune defense"*
([Macpherson et al. 2000, Science](https://doi.org/10.1126/science.288.5474.2222)).

Bunker and colleagues then resolved *which* organisms need help, using IgA-Seq in
immunodeficient mice: *"residence in the small intestine, rather than bacterial identity,
dictated induction of specific IgA. Most commensals elicited strong T-independent (TI) responses
that originated from the orphan B1b lineage and from B2 cells… Atypical commensals including
segmented filamentous bacteria and Mucispirillum evaded TI responses but elicited T-dependent
IgA"* ([Bunker et al. 2015, Immunity](https://doi.org/10.1016/j.immuni.2015.08.007)).

**That is the design answer, handed over ready-made.** The organisms that evade the
T-independent response are the **mucosa-adherent, epithelium-intimate** ones. T help is the
upgrade you buy when the pathogen gets close to the wall — not the price of having antibody at
all.

**Live controversy worth knowing about:** *where* IgA class switching happens is still not
settled, and it bears directly on this panel. Fagarasan and colleagues reported it happening
**in situ in the lamina propria**, with lamina propria B220⁺IgA⁺ cells still expressing AID and
circular switch DNA, concluding *"IgA+ cells in the gut lamina propria are generated in situ
from B220+IgM+ lymphocytes"*
([Fagarasan et al. 2001, Nature](https://doi.org/10.1038/35098100)). Reboldi's work locates the
decisive DC–B interaction in the **Peyer's patch**. If switching is in the patch, the game's
B-cell tile wants a DC neighbour *somewhere upstream*; if it is in the lamina propria, the DC
wants to be literally adjacent on the tissue board. **The literature does not settle this**, and
either adjacency rule is defensible. Pick the one that plays better and say so in the copy.

### 2.5 HelperT → Macrophage — the biggest honest bonus on the board

Nathan and colleagues identified IFN-γ as the macrophage-activating factor, and the numbers are
unusually quotable for a 1983 paper. Recombinant IFN-γ stimulated macrophage peroxide-releasing
capacity *"an average of 19.8-fold at peak response"* and enhanced the ability to kill
toxoplasmas *"from 2.6 ± 1.3% for untreated cells to 54 ± 0.4% for treated cells"*. Half-maximal
activation needed ~6 picomolar. Activation peaked 2–4 days after exposure, stayed elevated for
at least 6 days of continuous exposure, and *"the effect of IFN-γ was reversed within about 3 d
of its removal"* ([Nathan et al. 1983, J Exp Med](https://doi.org/10.1084/jem.158.3.670)).

Read that as game design and it is almost a spec: a ~20× multiplier, a ramp of a couple of days,
and **decay when the helper leaves**. That last property is what makes it a support cue rather
than a permanent unlock.

**Where it edges toward a requirement:** humans who cannot receive the signal at all die of
organisms a healthy macrophage shrugs off. Jouanguy and colleagues described IFN-γ-receptor
deficiency in an infant with **fatal BCG infection**
([Jouanguy et al. 1996, N Engl J Med](https://doi.org/10.1056/NEJM199612263352604)), and Holland
and colleagues characterised the immunology in two further IFN-γR1-deficient patients with
disseminated nontuberculous mycobacterial infection, whose TNF-α production *"was not augmented
by the addition of IFN-gamma"*
([Holland et al. 1998, J Infect Dis](https://doi.org/10.1086/515670)).

So the honest shape is: **a multiplier in general, and a per-pathogen applicability gate for a
narrow class of intracellular organisms.** The repo already has the machinery for exactly this —
`docs/LITERATURE_PASS.md` reached the same conclusion for a different upgrade and called it an
"applicability flag, not a multiplier."

**Mouse/human caveat, already in the repo:** the nitric-oxide arm of classical activation is a
genuine mouse-vs-human divergence (`docs/LITERATURE_PASS.md`, finding 1). The oxidative-burst
arm measured by Nathan is human primary cells, so it is the safe number to quote.

### 2.6 NaturalKiller (ILC1) ↔ DendriticCell — support, in both directions

This is the one pair where both arrows are evidenced.

**DC → NK.** Lucas and colleagues used inducible DC ablation and found that *"the in vivo priming
of NK cell responses to viral and bacterial pathogens required the presence of CD11c^high DCs"*.
Mechanism: type-I-IFN sensing by the DC, then *"production and trans-presentation of IL-15 by
DCs to resting NK cells"*, and *"CD11c^high DC-derived IL-15 was necessary and sufficient for the
priming of NK cells"* ([Lucas et al. 2007, Immunity](https://doi.org/10.1016/j.immuni.2007.03.006)).
The authors explicitly draw the analogy to T-cell priming.

**NK → DC.** Gerosa and colleagues showed the reverse arrow in human cells: NK cells cultured
with immature DCs plus a maturation stimulus *"strongly enhanced DC maturation and interleukin
(IL)-12 production"*, and IL-2-activated NK cells *"directly induce[d] maturation of DC and
enhanced their ability to stimulate allogeneic naive CD4+ T cells."* The effect was largely
contact-dependent, with IFN-γ and TNF contributing. Within peripheral blood lymphocytes the
interaction was **restricted to NK cells** — other subsets neither activated nor matured DCs
([Gerosa et al. 2002, J Exp Med](https://doi.org/10.1084/jem.20010938)).

**A survival cue, separately.** Münz and colleagues compared DC types and found Langerhans cells
*"require exogenous IL-2 or IL-12 to activate NK cells, but they can maintain resting NK-cell
viability and sustain NK-cell proliferation induced by moDCs"*
([Münz et al. 2005, Blood](https://doi.org/10.1182/blood-2004-06-2492)). That is a textbook
survival-cue bonus: not activation, just staying alive longer near the right neighbour.

**Why SUPPORT and not REQUIREMENT, despite "necessary and sufficient".** Lucas's requirement is
for the **primed** state, measured as emergence of effector NK cells in the periphery. Resting NK
cells are not inert — they have baseline cytotoxicity, which is the whole reason the word
"natural" is in the name. A gate that stops an NK cell from doing anything without a DC next
door would teach that NK cells are a kind of slow T cell, which is precisely the error
`UnitProfile.cs` already warns against ("a straight 'cheap CTL' would be wrong").

A defensible sharper version: gate the **IFN-γ amplifier output** on an IL-12/IL-15 source while
leaving the weak quiet kill ungated. The gut-resident subset supports this, since
`NaturalKiller` in this game is labelled ILC1: Fuchs and colleagues characterised human
intraepithelial ILC1 as producing *"interferon-γ in response to IL-12 and IL-15"* with a
*"memory-activated phenotype"*, and found that in mice they *"required Nfil3- and Tbx21-encoded
transcription factors for development, but not IL-15 receptor-α, indicating that intraepithelial
ILC1 are distinct from conventional NK cells"*
([Fuchs et al. 2013, Immunity](https://doi.org/10.1016/j.immuni.2013.02.010)).

Note that last clause carefully: IL-15 drives their **cytokine output** but was **not** required
for their **development**. Development and function come apart here. A spawn-time gate on IL-15
would be wrong; a function-time buff is right.

### 2.7 "NK licensing" — the term trap

Kim and colleagues coined the term for something entirely different: *"NK cells acquire
functional competence through 'licensing' by self-MHC molecules. Licensing involves a positive
role for MHC-specific inhibitory receptors and requires the cytoplasmic inhibitory motif…
This process results in two types of self-tolerant NK cells — licensed or unlicensed"*
([Kim et al. 2005, Nature](https://doi.org/10.1038/nature03847)).

Three things follow for the design:

1. The partner is **the host's own MHC-I during development**, not a neighbouring cell. There is
   no adjacency to draw.
2. Unlicensed NK cells are **self-tolerant, not dead**. Both outcomes are viable cells.
3. The repo's own pass already reads education as quantitative — a rheostat on frequency, number
   of effector functions per cell, and amount of IFN-γ, not an on/off switch
   (`docs/research/research_nk_unconventional.md` §"Education is quantitative, not binary").

**Do not put the word "licensed" on an NK board edge.** If the game ever wants to teach NK
education it belongs in the *progenitor upgrade* copy (a property the cell is born with), not in
a neighbour relationship.

### 2.8 PlasmaCell survival — the niche is the wall, and no cell survives as the partner

This section is deliberately conservative because the repo has already audited it twice
(`game/Assets/Editor/Sprint38Verification.cs`, `docs/LITERATURE_PASS.md`). **Nothing found in
this pass contradicts the repo's position.** It adds one mechanism citation and one explicit
negative.

**The evidenced partner is the epithelium.** Wang and colleagues showed that a
*Lactobacillus rhamnosus* GG-derived protein transactivates epithelial EGFR and *"upregulate[s]
EGFR-dependent APRIL production in intestinal epithelial cells"*; enteroids and mice with
EGFR deleted specifically in intestinal epithelium (Egfr^fl/fl^-Vil-Cre) failed to show the
April induction, the fecal IgA rise, or the gain in lamina propria IgA⁺ plasma cells
([Wang et al. 2016, Mucosal Immunol](https://doi.org/10.1038/mi.2016.57)). **Caveat the repo
should note:** this is a probiotic-protein-driven induction, so it demonstrates an
epithelium-sourced, EGFR-dependent APRIL pathway rather than a constitutive baseline — the
direction is right and the inducibility is real, but "the wall always feeds them" is slightly
stronger than this one paper shows.

**Both ligands matter, specifically for IgA.** Eslami and colleagues mapped the ligand–receptor
pairs and concluded *"survival factors for plasma cells can vary with body location and with the
antibody isotype… To efficiently target plasma cells, in particular IgA-producing ones, dual
inhibition of BAFF and APRIL is required."* They also found IL-6 *"contributed to circulating
IgG but not IgA levels"* ([Eslami et al. 2024, PNAS](https://doi.org/10.1073/pnas.2404309121)).

**A receptor-level requirement does exist.** O'Connor and colleagues found that in BCMA-deficient
mice *"the survival of long-lived bone marrow PCs was impaired compared with wild-type
controls"*, with BCMA expression heightened in plasma cells relative to resting B cells
([O'Connor et al. 2004, J Exp Med](https://doi.org/10.1084/jem.20031330)). Impaired, note — not
abolished — and bone marrow, not gut.

**The ceiling is vacancy, not competition.** Robinson and colleagues time-stamped
antibody-secreting cells and found lifespans *"heterogeneous and falling on a continuum, with
only a small fraction surviving for >60 days"*, and critically that *"turnover was unaffected by
altered ASC production, arguing against competition for niches as a major driver of turnover.
Thus… steady-state population dynamics [are] governed by niche vacancy rather than
displacement"* ([Robinson et al. 2023, Immunity](https://doi.org/10.1016/j.immuni.2023.04.015)).
This is the paper behind Sprint 38's retirement of the word "displace", and it holds.

**The human lifespan number.** Landsverk and colleagues carbon-14 birth-dated genomic DNA in
human small intestine and found CD45⁻ plasma cells with *"a median age of 11 and 22 yr"* for the
two CD19⁻ subsets, concluding they support *"selection and maintenance of protective PCs for life
in human intestine"* ([Landsverk et al. 2017, J Exp Med](https://doi.org/10.1084/jem.20161590)).
Human. The species marker is load-bearing and the repo's harness already asserts it.

**The explicit negative: do not make another immune cell the niche.** The eosinophil version of
this claim is the cautionary tale. Chu and colleagues reported that *"the long-term maintenance
of plasma cells in the bone marrow requires eosinophils"*
([Chu et al. 2011, Nat Immunol](https://doi.org/10.1038/ni.1981)) and then extended it to the
gut, finding reduced IgA⁺ plasma cells in eosinophil-deficient mice
([Chu et al. 2014, Immunity](https://doi.org/10.1016/j.immuni.2014.02.014)). Singh and
colleagues repeated it with **littermate controls** and found *"no differences in IgA production
or IgA-expressing plasma cells between naive littermates in the small or large intestine"*
([Singh et al. 2019, Immunology](https://doi.org/10.1111/imm.13110)). The originating group's own
follow-up attributed the effect to microbiota rather than eosinophils — see
`docs/LITERATURE_PASS.md` §"The eosinophil retirement, re-checked from primaries", which carries
the already-audited identifiers for Beller 2020 and the Eberl & Vieira commentary; I have not
re-cited those here to avoid duplicating identifiers the repo has already resolved.

**Design consequence:** a "place your B cell next to a friendly cell for survival" edge has
**no surviving evidence base**. The honest version of this mechanic is wall adjacency, and
`docs/LITERATURE_PASS.md` already logged the matching mechanic — wall damage should lower the
plasma cell ceiling (`BACKLOG.md` row 10).

### 2.9 GammaDeltaT (IEL) — the repo's position survives, with a sharpening

**The repo's claim**, that the γδ IEL is the one T cell needing no priming, is **verified as
regards other leukocytes** and **refuted as regards the epithelium**. There is a real,
selection-grade licensing interaction; its partner is the gut wall.

Di Marco Barros and colleagues showed that murine enterocyte Btnl1 *"shape[s] the local
TCR-Vγ7⁺ γδ compartment"*, that *"Btnl1 and Btnl6 jointly induce TCR-dependent responses
specifically in intestinal Vγ7⁺ cells"*, and that the human equivalent holds — gut epithelial
cells express BTNL3 and BTNL8 which *"jointly induce selective TCR-dependent responses of human
colonic Vγ4⁺ cells"*. Critically for a gut-set game, this activity is *"uninfluenced by microbial
or food antigens"*
([Di Marco Barros et al. 2016, Cell](https://doi.org/10.1016/j.cell.2016.08.030)).

Lebrero-Fernández and Bas-Forsberg added the timing: Btnl1/Btnl6 **protein** was undetectable in
mouse intestinal epithelium until 2–3 weeks of age despite RNA at day 0, and its appearance
coincided with expansion of Vγ7Vδ4 IELs — *"not dependent on gut microbial colonization as mice
housed in germ-free conditions had normal Btnl protein levels"*
([Lebrero-Fernández & Bas-Forsberg 2016, Sci Rep](https://doi.org/10.1038/srep31524)).

Mayassi and colleagues supplied the pathology, which is the most game-legible version: in celiac
disease, gluten-induced inflammation *"triggered a profound depletion of naturally occurring
Vγ4⁺/Vδ1⁺ intraepithelial lymphocytes with innate cytolytic properties"* specific for
BTNL3/BTNL8; excluding gluten restored BTNL8 expression *"but was insufficient to reconstitute
the physiological Vγ4⁺/Vδ1⁺ subset"*
([Mayassi et al. 2019, Cell](https://doi.org/10.1016/j.cell.2018.12.039)). Note the phrase
*"innate cytolytic properties"* — this is the direct literature support for the repo's "no
priming" position.

And the response to infection is also epithelium-triggered, not leukocyte-triggered. Hoytema van
Konijnenburg and colleagues imaged γδ IELs during enteric infection and found increased
inter-epithelial-cell scanning, antimicrobial gene expression and glycolysis — but *"both dynamic
and metabolic changes to γδ IEL depend on pathogen sensing by ECs"*, i.e. by the epithelial
cells, not by the IEL
([Hoytema van Konijnenburg et al. 2017, Cell](https://doi.org/10.1016/j.cell.2017.08.046)).

**Design consequence:** the γδ tile should have **no synergy edge to any buyable cell**, and
should instead carry a wall-adjacency requirement. That is both the truer biology and a nicer
mechanic — it is the one cell whose partner is the thing it is defending.

### 2.10 Macrophage → Neutrophil — a bonus, and in the gut possibly a malus

De Filippo and colleagues separated the two contributions precisely. In mast-cell-deficient mice
neutrophil recruitment in the first hours was reduced; in clodronate-macrophage-ablated mice
*"neutrophils extravasate, but have limited ability to reach the peritoneal fluid."* Tissue
macrophages synthesise CXCL1/CXCL2 in response to LPS; mast cells hold a proportion preformed in
granules. The model: *"mast cells, optimally positioned in close proximity to the vasculature,
initiate an early phase of neutrophil recruitment… Having arrived within the stimulated tissue,
neutrophils penetrate further in a macrophage-dependent manner"*
([De Filippo et al. 2013, Blood](https://doi.org/10.1182/blood-2013-02-486217)).

So the macrophage buffs **penetration**, not **arrival**. That is a genuinely interesting game
distinction and it argues against a gate: the neutrophil still turns up.

**Two caveats, both important here:**

1. **This is peritoneum, not small intestine.** Whether an identical macrophage-dependent
   penetration step operates in small-bowel lamina propria is **UNVERIFIED** in this pass — I did
   not resolve a gut-specific equivalent.
2. **In the gut the sign can invert.** Grainger and colleagues found that during acute mucosal
   infection, inflammatory monocytes acquire a regulatory, PGE₂-producing phenotype and *"can
   directly inhibit neutrophil activation in a PGE2-dependent manner"*; without them, mice
   *"develop severe neutrophil-mediated pathology"*
   ([Grainger et al. 2013, Nat Med](https://doi.org/10.1038/nm.3189)). This is the mononuclear
   cell acting as a **brake** on the neutrophil, in the gut, in vivo.

A macrophage/neutrophil adjacency that is purely positive therefore teaches an incomplete
picture. The most honest version is a **bonus to neutrophil effectiveness with a reduction in
collateral wall damage** — which is both arrows at once, and happens to be a mechanic the game
already has a vocabulary for.

---

## 3. Gut-specific caveats — where the systemic answer would mislead

Flagged because the small intestine is the game's setting and the textbook rule differs.

**3.1 T-independent IgA is the gut's default, not an exception.** The single biggest trap in
this brief. Systemic immunology teaches "no T help, no class switch" from CD40L deficiency
(Allen 1993) — and in the gut a large, *specific*, antigen-responsive fraction of anti-commensal
IgA is made without T cells or organised follicles (Macpherson 2000), with T-dependence reserved
for mucosa-intimate organisms like SFB (Bunker 2015). A hard HelperT gate on the player's B-cell
tile would teach the systemic rule as if it were universal. **This is the one place where a gate
would be most tempting and most wrong.**

**3.2 The gut's licensing cell for antibody is the DC, not the T cell.** Both Reboldi 2016 and
Mora 2006 put the DC upstream of gut IgA, and Mora's is explicitly T-cell-independent. If the
panel ships exactly one REQUIREMENT edge into the B-cell tile, it should be the DC edge.

**3.3 The plasma cell niche is epithelial, not haematopoietic.** Bone-marrow intuitions
(eosinophils, IL-6, stroma) do not transfer. IL-6 supports splenic plasmablasts and circulating
IgG, **not IgA** (Eslami 2024). See §2.8.

**3.4 The γδ IEL's partner is the epithelium, and it is antigen-independent.** Not the
microbiota, not food, not a leukocyte (Di Marco Barros 2016; germ-free mice normal,
Lebrero-Fernández 2016). A "feed your γδ cell a microbial signal" mechanic would be wrong.

**3.5 Intestinal ILC1 ≠ blood NK.** Fuchs 2013: IL-12/IL-15-responsive, IFN-γ-dominant,
TGF-β-imprinted, memory-activated, and developmentally *independent of IL-15Rα*. The repo
already holds this (`research_nk_unconventional.md`, `UnitProfile.cs`), and it means any
DC→NK mechanic should buff **cytokine output**, not survival-at-spawn.

**3.6 Mononuclear cells restrain neutrophils in the gut.** Grainger 2013. The sign of the
macrophage→neutrophil edge is not unambiguously positive at the mucosa. See §2.10.

**3.7 The gut CTL is often the wrong answer anyway.** The repo's own roster passes found CD8
largely dispensable for *Salmonella* and actively **harmful** for *Giardia*
(`docs/research/README.md`, §"The immune system"). Adding a hard DC/HelperT gate to the CTL makes
an already-situational tower harder to field. That is a *balance* consequence of a *true* gate —
worth naming so nobody later softens the biology to fix the balance.

**3.8 Two already-logged mouse/human splits.** Macrophage NOS2 (mouse-only) and plasma-cell
longevity (human cellular vs mouse clonal) — both in `docs/LITERATURE_PASS.md`. Quote the human
numbers in player-facing copy.

---

## 4. Honest game mechanics

For each pair: the mechanic that teaches the real biology, and whether a hard gate would be a
lie.

| Pair | Honest mechanic | Hard gate = lie? |
|---|---|---|
| DendriticCell → CytotoxicT | **Spawn gate.** No DC in range → the CytotoxicT tower produces nothing. Once a CTL exists, it kills freely forever. | **Gate at spawn: true.** Gate at every kill: **LIE** — "CTL effectors can act alone when killing" (Bennett 1998). |
| HelperT → CytotoxicT | **Tiered.** Without HelperT: CTLs spawn, kill normally, but have a short life and **no recall** — they do not come back cheaper/faster on a repeat wave. With HelperT: recall and faster arrival at the breach. | A **total** spawn gate is a **LIE** — CD4-deficient mice mount an equal primary response and clear *Listeria* (Sun & Bevan 2003). The honest gate is on *memory*, which the game models as repeat-wave discount. |
| DendriticCell → PlasmaCell | **Gate.** No DC adjacency → no antibody at all from that tile. | **True.** Reboldi 2016 is a positional requirement and the closest match in the literature to the Director's proposed mechanic. |
| HelperT → PlasmaCell | **Gate on the upgrade only.** Baseline IgA flows without HelperT. The *high-affinity / anti-adherent-organism* tier requires it. | A gate on **baseline** gut IgA is a **LIE** (Macpherson 2000, Bunker 2015). A gate on the upgraded tier is true. |
| HelperT → Macrophage | **~Large multiplier with decay.** Macrophage kill rate scales up next to HelperT and **decays when the HelperT leaves** (Nathan 1983: reversed within ~3 days of removal). Plus a per-pathogen applicability flag for intracellular organisms. | **Gate = LIE.** The macrophage kills 2.6% of targets unaided — low, not zero. |
| NaturalKiller ↔ DendriticCell | **Mutual bonus.** DC adjacency raises the NK's IFN-γ amplifier output and its survival; NK adjacency speeds the DC's maturation / antigen delivery. | **Gate = LIE** for the NK's own weak kill. A gate on the *IFN-γ amplifier* output specifically is arguable (Lucas 2007 "necessary and sufficient" for priming) but overstated as a blanket rule. |
| NaturalKiller → Macrophage | **Bonus.** Already the repo's model. | **Gate = LIE.** |
| PlasmaCell ← wall | **Wall adjacency sets the ceiling**, and wall damage lowers it. `MaxActiveChildren` already models vacancy, which is the correct model (Robinson 2023). | A **cell-to-cell** survival edge here is a **LIE in either form** — gate or bonus. The eosinophil version is the repo's own cautionary tale (Singh 2019). |
| GammaDeltaT ← wall | **Wall adjacency requirement**: the γδ tile only functions placed against intact epithelium, and loses function as the wall is damaged (the celiac result, Mayassi 2019). No leukocyte edge. | **Gate against the wall: true.** Gate against any *cell*: **LIE.** |
| Macrophage → Neutrophil | **Bonus to reach/depth, not arrival** — neutrophils still spawn and still extravasate, they just penetrate less far. Optionally: macrophage adjacency also **reduces neutrophil collateral wall damage** (Grainger 2013). | **Gate = LIE** (De Filippo 2013: "neutrophils extravasate, but have limited ability to reach"). |
| DendriticCell → HelperT | **Spawn gate.** | True for the measured CD8 arm; the CD4-specific primary ablation result is **UNVERIFIED** in this pass. Safe to ship as a gate on the whole adaptive branch, which is what the repo's `AdaptiveDirector` already does. |

**Count:** of eleven edges, **four** are honest hard gates (two of them against the wall rather
than a cell), **one** is an honest gate on an *upgrade tier* only, and **six** would be lies as
gates.

**The pattern worth noticing.** Every honest gate in this list is about **getting a cell made or
getting it selected** — priming, class switching, repertoire selection. Every lie is about
**stopping a mature cell from doing its job**. That is a clean rule the designer can carry
without re-reading the papers:

> **Licensing happens before the cell is a weapon. Support happens after.**

---

## 5. What a player should learn from the synergy system

In plain language, in the order the game would teach it.

**1. The immune system is a relay, not a roster.** Almost nothing in here works by itself. The
dendritic cell has to see the pathogen before the killer T cell exists; the B cell has to sit
next to a dendritic cell before it makes antibody. A player who buys only killers gets a board
full of cells that never switch on. That is the lesson the buy panel is for.

**2. Some cells need permission. Others just need company.** The game should make the player feel
two different textures: the hard "nothing happens" of a missing licence, and the soft "this is
working, but at a third of the speed" of a missing support cue. Those are genuinely different in
the body, and conflating them is the commonest way popular science gets immunology wrong.

**3. Permission is granted once, at the start — not re-checked every second.** The helper T cell
is not standing over the killer T cell telling it who to shoot. It signed the paperwork days
earlier, by talking to a dendritic cell, and then left. This is the single most counter-intuitive
true thing in the brief and the one most worth teaching.

**4. The gut plays by different rules than the textbook.** The intestine makes antibody against
most of its own bacteria **without asking a T cell at all**. T help is what you need for the
organisms that get right up against the wall. A player who learns "antibody always needs T help"
has learned the blood's version of the rules, not the gut's.

**5. Two of your cells are in partnership with the wall itself.** The γδ T cell patrolling
between the enterocytes is *selected* by those enterocytes, and the antibody factory is *fed* by
them. So damage to the barrier is not only a loss of defence — it is a loss of the cells that
depend on the barrier being there. That couples the game's two halves honestly.

**6. More of one thing is usually worse than a little of several.** This is the actual shape of
immunity and it is also, conveniently, a good tower-defense lesson.

---

## 6. Where the literature genuinely does not settle it

Stated separately so nobody mistakes a judgement call for a sourced fact.

1. **Where gut IgA class switching happens.** Lamina propria in situ
   ([Fagarasan et al. 2001](https://doi.org/10.1038/35098100)) versus the Peyer's patch
   subepithelial dome ([Reboldi et al. 2016](https://doi.org/10.1126/science.aaf4822)). This
   decides whether the DC→B edge must be *literally adjacent on the tissue board* or merely
   *present somewhere upstream*. Both mechanics are defensible; the papers do not pick one.

2. **Whether CTL priming needs help at all, for a given pathogen.** Help-dependence is
   pathogen-specific and an inflammatory DC can self-license
   ([Ridge et al. 1998](https://doi.org/10.1038/30989)). A universal HelperT→CytotoxicT spawn
   gate is stronger than the evidence; a gate satisfiable by *either* HelperT *or* a strong
   innate signal is accurate but more machinery.

3. **Whether the macrophage→neutrophil penetration step exists in small intestine.**
   **UNVERIFIED** — the measurement is peritoneal
   ([De Filippo et al. 2013](https://doi.org/10.1182/blood-2013-02-486217)), and the one
   gut-specific result in this pass points the other way
   ([Grainger et al. 2013](https://doi.org/10.1038/nm.3189)).

4. **A primary CD4-specific DC-ablation requirement.** Not resolved in this pass.
   **UNVERIFIED.** The CD8 cross-priming ablation is solid
   ([Jung et al. 2002](https://doi.org/10.1016/s1074-7613(02)00365-5)).

---

## 7. Nothing here contradicts the repo — one addition and one sharpening

Checked against `game/Assets/Editor/Sprint38Verification.cs`,
`docs/LITERATURE_PASS.md`, `docs/research/research_nk_unconventional.md` and
`game/Assets/Scripts/Units/UnitProfile.cs`.

- **Sprint 38's plasma-cell niche row is confirmed on every point.** Epithelial not stromal
  (Wang 2016), both ligands not just APRIL (Eslami 2024), vacancy not displacement (Robinson
  2023), 22 years marked human (Landsverk 2017), eosinophil retired (Singh 2019). **One
  addition:** Wang 2016's APRIL induction is probiotic-protein-driven, so it evidences an
  inducible epithelial pathway rather than a constitutive one. The row's wording ("the gut wall
  feeds it") is not wrong, but it is one notch stronger than that single paper shows. Not worth
  a change on its own; worth knowing if the row is ever edited again.
- **`UnitProfile.cs`'s NK framing is confirmed.** Fuchs 2013 supports the IFN-γ-amplifier-first
  reading and the explicit warning against a "cheap CTL".
- **The γδ "needs no priming" position is confirmed against leukocytes and sharpened against the
  epithelium.** Add BTNL/Btnl selection (Di Marco Barros 2016) as the partner. This is an
  addition to the repo's position, not a correction of it: `research_nk_unconventional.md`
  already records "Selection: by the **epithelium** (BTNL3/BTNL8)". The new content is the
  *design* consequence — it means the γδ tile wants a wall edge and no cell edge.
