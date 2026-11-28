# Viral cell entry — the real pass

**Sprint 40, 2026-11-29.** Commissioned by the Director:

> Do a real pass on viral cell entry. Some things like a CCR5 mutation
> would make HIV unable to enter, but that's not exactly a structural
> upgrade, more of a quirk. See if you can find bonafide defenses brought
> about by the evolutionary arms race.

Every DOI below was resolved against PubMed before it was written down.
Four of the first seven PMIDs typed from memory came back as a quantum
physics paper, a demography letter and a mosquito study — this is the
third sprint running in which that check caught something, and it stays
non-negotiable.

---

## 1. The Director's bar killed our own previous recommendation

The standing spec for this row (`upgrades_shop.md` §2.2.2) called
**secretor status the "much bigger lever"** and recommended building the
upgrade around it. The numbers are genuinely spectacular: in US
paediatric surveillance **all 155 GII.4 norovirus cases and all 21
asymptomatic GII.4 infections were secretors** (Currier 2015, *Clin
Infect Dis* 60:1631–8 — [DOI](https://doi.org/10.1093/cid/civ165)).

But a non-secretor is a **broken `FUT2` gene**. The defence is the
*absence* of the glycan the virus grabs — structurally the same kind of
thing as CCR5Δ32, which is the example the Director explicitly ruled
out. He was right to, and the reason is sharper than taste:

> **A shop can only sell an inducible response.** A germline null allele
> is not purchasable mid-run. Whatever the row models has to be something
> the body switches *on* when it meets the virus.

That single constraint selected the mechanism, and it should be the first
filter on every future host-defence row.

(Secretor status is not useless to the project — it is a superb *round
modifier* or a per-run starting trait, where "you happen to be built this
way" is exactly the right framing. Logged to BACKLOG rather than
discarded.)

---

## 2. What survived the bar

Only **rotavirus** is on the named roster, which narrows the question
enormously: we do not need a general theory of viral entry, we need the
evidenced interferon-induced defences against *this* virus.

Two, and they converge on the same compartment.

### 2.1 IFITM3 — delays rotavirus escape from the late endosome

IFITM3-overexpressing cells were less susceptible to rotavirus,
knockouts significantly more so, and **the whole type-I interferon
antiviral effect was substantially attenuated without it**. IFITM3
delayed rotavirus escape from the endosome into the cytoplasm. First
evidence of this for rotavirus; *in vitro* only. Pang 2022, *Viruses*
14:2407 — [DOI](https://doi.org/10.3390/v14112407).

**Arms-race credentials, both directions:**

- **Host side.** 174 IFITM orthologues and 112 pseudogenes across 27
  vertebrate genomes; the immunity-related subfamily shows "a large
  number of lineage- and species-specific gene duplications" with
  **positive selection detected in primates and rodents**, which the
  authors tie directly to a long history of viral infection. Zhang 2012,
  *PLoS ONE* 7:e49265 —
  [DOI](https://doi.org/10.1371/journal.pone.0049265).
- **Virus side.** HCoV-OC43 **uses** IFN-induced IFITM2/IFITM3 as an
  *entry factor* — all three interferon types efficiently *promote* that
  infection, and the structural motifs responsible are distinct from
  those that restrict other viruses. Zhao 2014, *PNAS* 111:6756–61 —
  [DOI](https://doi.org/10.1073/pnas.1320856111).

That second one is the honest caveat and a good future fork: a
restriction factor that one organism has turned into a doorknob.

**Honest effect sizes (unchanged from the earlier pass):** human odds
ratios of 1.69–2.70 for *severe* influenza, with no significant
association with mild infection — it moves severity more than
susceptibility. **No clean transferable "IFITM3 reduces entry N-fold"
coefficient exists; still UNVERIFIED as a tuning constant.**

### 2.2 CH25H → 25-hydroxycholesterol — the better half for a game

`CH25H` is an interferon-stimulated gene that converts cholesterol to the
soluble oxysterol **25HC**, which broadly blocks viral entry by
preventing membrane fusion. Liu 2013, *Immunity* 38:92–105 —
[DOI](https://doi.org/10.1016/j.immuni.2012.11.005).

Rotavirus is **non-enveloped**, so "blocks fusion" cannot be the story —
and the mechanism was worked out specifically for it. 25HC and 27HC block
rotavirus at the **final step of penetration** by preventing the
OSBP–VAP-A association that recycles cholesterol between ER and late
endosome. Cholesterol accumulates in the late endosome and **virions are
sequestered inside the vesicle**, never reaching the cytoplasm. Low
micromolar IC50, no cell toxicity, several strains. Civra 2018, *Redox
Biol* 19:318–30 —
[DOI](https://doi.org/10.1016/j.redox.2018.09.003).

Three reasons it is the better half for *this* game:

1. **It is the only oxysterol macrophages synthesise and secrete**, it is
   coupled to interferon through STAT1 directly on the `Ch25h` promoter,
   and it works as a **paracrine** inhibitor — one cell makes it, the
   neighbours are protected. Blanc 2013, *Immunity* 38:106–18 —
   [DOI](https://doi.org/10.1016/j.immuni.2012.11.004). That is the shape
   of a **body** upgrade, which is the shape this shop row already had.
   The game also already has the cell that makes it.
2. It is a **soluble small molecule**, not a genotype — the purest
   possible answer to "inducible, not a quirk".
3. It explains the compartment without any hand-waving about "the door".

### 2.3 Both halves land in the same place

IFITM3 holds the virion **on** the late endosome; 25HC floods that same
vesicle with cholesterol and seals it in. **Neither is a wall at the
membrane.** The virion gets in. It does not get out.

That is why the row was renamed. "Harden vs viral entry" / "a virion is
less likely to get inside a host cell" described a mechanism nobody
found, and it was also the sentence a student would carry away.

---

## 3. The loop closes: rotavirus fights back, and the host pre-arms

This is the part that makes it an arms race in the game and not just a
multiplier.

**The virus's counter-move.** Rotavirus **NSP1** targets IRF3, IRF5, IRF7
and β-TrCP for proteasomal degradation — the last of these by destroying
the F-box subunit of an E3 ligase, which stabilises phospho-IκBα and
shuts down NF-κB (Graff 2009, *PLoS Pathog* 5:e1000280 —
[DOI](https://doi.org/10.1371/journal.ppat.1000280)). Better still for
us: NSP1 from several human and animal strains **also blocks type III
interferon induction**, and is a *potent* inhibitor of **IRF-1** — more
potent than against IRF3 or IRF7. Type III is the interferon that
actually matters in the intestinal epithelium. Iaconis 2021, *Viruses*
13:589 — [DOI](https://doi.org/10.3390/v13040589).

So rotavirus's answer to the endosome trap is to switch off the
interferon that induces it.

**The host's answer to that.** The bacterial microbiota keep a
**standing, homeostatic ISG signature** in the epithelium at rest — no
virus required — localised to *pockets* of mature enterocytes, dependent
on epithelium-intrinsic `Ifnlr1`, and only a minority of mature IECs
carry it in both mouse and human single-cell data. Epithelium lacking
`Ifnlr1` is **hyper-susceptible to the initiation of rotavirus
infection**. Van Winkle 2022, *eLife* 11:e74072 —
[DOI](https://doi.org/10.7554/eLife.74072).

**This is the design-relevant fact of the whole pass.** The host wins
this particular exchange by being armed *before* the virus arrives,
because NSP1 can only degrade a signal that has yet to fire. A defence
bought in the buy phase and already standing when the round starts is
therefore not a game convenience — it is the actual biology, and it is
why patchy, pocketed protection is more faithful than a uniform shield.
(The pockets are a future mechanic, logged.)

### 3.1 The wider frame, worth one line of teaching copy

Adaptation against viruses is not confined to specialist antiviral
genes: across ~1,300 virus-interacting proteins conserved in all
sequenced mammalian genomes, **viruses have driven close to 30% of all
adaptive amino acid changes in the conserved human proteome**. Enard
2016, *eLife* 5:e12469 — [DOI](https://doi.org/10.7554/eLife.12469).
Context: Duggal & Emerman 2012, *Nat Rev Immunol* — restriction factors
and their viral antagonists in continuous rounds of selection, with the
consequence that our innate immunity is tuned to *ancient* viruses.

---

## 4. What was built

**Row renamed "Endosome trap".** Multiplier renamed
`HostDefence.ViralEntryMultiplier` → `VirusEscapeMultiplier`, level
`ViralEntryLevel` → `EndosomeTrapLevel`, and `0.18`/level → `0.15`/level
with a **hard floor of 0.25** and a **till cap at level 5**.

- Now read at **both** virus paths (`StepVirus`'s entry roll and
  `SettleIntoTissue`'s contact-chain spawn, which previously had no roll
  at all), scaling the roll rather than gating the step — because the
  uptake still happens.
- **Removed** from the intracellular-bacterium entry roll, which was its
  only read in the shipped build. An intracellular bacterium forces its
  own uptake and then lives in the vacuole deliberately; it is not a
  virion escaping an endosome.
- The floor is biology, not balance: both papers report **delay and
  reduction, not abolition**. A trap at 0 would be a cure.

**Costs — deliberately not built, and this is the one real gap.** 25HC
inhibits SREBP-2 processing and so suppresses cholesterol synthesis, and
**cholesterol is a mitogen for intestinal stem cells**: raising it
stimulates crypt organoid growth and ISC proliferation *in vivo*, and
blocking synthesis normalises crypt hyperproliferation. Wang 2018, *Cell
Stem Cell* 22:206–220 —
[DOI](https://doi.org/10.1016/j.stem.2017.12.017). That is a cited,
mechanically beautiful drawback — **buying the trap should slow the
crypt repaving** — and it lands precisely on rotavirus's own existing
mechanic, since the game already has the tissue repaving from the crypt
end underneath an infection that cannot reach it.

It is **not built** because it would change the 40-round curve in a way
that is the Director's call, not ours. Logged as a BACKLOG row with the
citation attached.

### 4.1 Ruled out, with reasons

- **SERINC5** — textbook arms race (incorporated into virions, blocks
  fusion-pore formation, independently antagonised by HIV-1 Nef, MLV
  glycoGag and EIAV S2). Retroviral; nothing on the roster.
- **Secretor status / FUT2** — §1. Wrong category for a shop row; right
  category for a run trait.
- **TRIM5α, APOBEC3G, MxA, tetherin** — the canonical positively-selected
  restriction factors, but all post-entry or egress, and all with their
  best evidence in retroviruses.
- **Human milk oligosaccharides as decoy receptors** — 2′FL and 3FL
  structurally mimic HBGAs and occupy the equivalent pockets on the
  norovirus capsid (Weichert 2016, *J Virol* 90:4843–8 —
  [DOI](https://doi.org/10.1128/JVI.03223-15)). Real, secreted, and genuinely
  gut — but it is a decoy in the lumen, not a cell-entry defence, and the
  game has no milk. A better fit for the mucus row later.
