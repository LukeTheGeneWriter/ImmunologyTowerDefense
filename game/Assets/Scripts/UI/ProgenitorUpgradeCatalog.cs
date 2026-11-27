using ImmunologyTD.Units;

namespace ImmunologyTD.UI
{
    /// <summary>
    /// The per-kind progenitor upgrade roster (docs/UI_DESIGN.md §5).
    ///
    /// **Sprint 18: every row is live.** The effect itself lives in the
    /// model layer (<see cref="ProgenitorUpgrades"/>, row indices matching
    /// this table); this class keeps the player-facing text, the price and
    /// the cap. <see cref="Row.FieldLabel"/> names the field each row writes
    /// -- never shown to the player, only in the debug readout while the
    /// panel is open (§3). Keep it in step with ProgenitorUpgrades' numbers.
    ///
    /// Three rows per kind (four for the helper-T), the Director's call from the §10 questions.
    /// The spec offered an optional fourth per kind; the macrophage's
    /// (inflammasome priming) is deliberately **omitted** -- §5's own note
    /// argues a cheap upgrade that buys away the weak innate stress-sense
    /// roll undercuts the innate-to-adaptive bridge the whole knowledge
    /// ladder exists to make you want.
    ///
    /// Prices use the same curve as everything else in the economy:
    /// base * (1 + ShopTuning.PriceGrowthPerLevel * level).
    /// </summary>
    internal static class ProgenitorUpgradeCatalog
    {
        internal readonly struct Row
        {
            /// <summary>Immunology display name, shown to the player.</summary>
            public readonly string Name;
            /// <summary>What it does in the player's terms -- not the field.</summary>
            public readonly string Effect;
            /// <summary>
            /// Sprint 36 (Director, 2026-11-27): **the mechanism** -- the
            /// one fact of cell biology that explains why the upgrade does
            /// what <see cref="Effect"/> says. "We may want to highlight
            /// the mechanisms behind certain upgrades... so a student can
            /// see why we have certain features of our immune systems."
            ///
            /// A required constructor argument, sitting next to the effect
            /// it explains, on purpose: a parallel name -> mechanism table
            /// would be two lists kept in agreement by hand, which is the
            /// shape behind three of Sprint 35's bugs.
            ///
            /// Every line here is FIRST-DRAFT teaching copy awaiting the
            /// Director's red pen; the reviewable copy of all of it is
            /// docs/TEACHING_CONTENT.md, generated from this table.
            /// </summary>
            public readonly string Mechanism;
            /// <summary>The field an effect would write. Debug readout only.</summary>
            public readonly string FieldLabel;
            public readonly int BasePrice;
            public readonly int Cap;

            public Row(string name, string effect, string mechanism, string fieldLabel, int basePrice, int cap)
            {
                Name = name; Effect = effect; Mechanism = mechanism; FieldLabel = fieldLabel;
                BasePrice = basePrice; Cap = cap;
            }
        }

        private static readonly Row[] Macrophage =
        {
            new Row("Efferocytic capacity",
                    "Clears debris markedly faster — frees dead ground to regrow.",
                    "A dying cell flips phosphatidylserine to its outer face as an eat-me signal. Bridging proteins coat it, MerTK grips those, and the meal actively calms the tissue.",
                    "UnitLifecycleTuning.EfferocytosisDebrisPerTick 0.05 → +0.03/lvl", 30, 3),
            // Sprint 29: was "Tissue residency (M2)". M1/M2 as discrete
            // states is something the field published a consensus paper to
            // discourage, and the row's actual effect is a kill count, which
            // has nothing to do with ontogeny. What polarisation really
            // trades is arginine — NOS2 (killing) against ARG1 (repair).
            // Sprint 32: the row is honest for the first time. The base
            // limit was 20 against a measured median of 2 kills a round, so
            // the cell retired of old age that never came and the +8 was
            // unobservable. Base 5, +2 a level.
            new Row("Sustained respiratory burst",
                    "+2 kills before the cell is spent — a macrophage line that works for longer before the marrow has to replace it.",
                    "NADPH oxidase pushes electrons onto oxygen to make superoxide inside the phagosome — a corrosive burst that costs the cell its whole sugar supply to run.",
                    "UnitLifecycleTuning.KillLimit 5 → +2/lvl", 40, 3),
            new Row("Pseudopod reach",
                    "The cell touches — and clears — pathogens one tile further out.",
                    "Arp2/3 grows a branching mesh of actin that pushes the membrane outward and wraps it around the target.",
                    "UnitLifecycleTuning.ContactRadiusFineTiles 2 → 3", 45, 1),
        };

        private static readonly Row[] Neutrophil =
        {
            new Row("Controlled degranulation",
                    "The terminal burst does less collateral damage — less scarring from your own defence.",
                    "Granules are released in a set order. The most destructive, the azurophil granules carrying elastase, are the hardest to trigger.",
                    "UnitLifecycleTuning.DegranulationBurstMultiplier 3 → −0.5/lvl, floor 1", 40, 4),
            // Sprint 32: base 5 -> 3, step +2 -> +1. Neutrophils now really
            // do burn out inside a round or two, so this row buys time
            // between degranulations rather than a ceiling nobody met.
            new Row("Extended lifespan (GM-CSF priming)",
                    "+1 kill before the cell degranulates — fewer terminal bursts, and less of your own collateral damage.",
                    "A neutrophil lives about a day, kept alive by the short-lived protein Mcl-1. GM-CSF keeps Mcl-1 topped up and postpones apoptosis.",
                    "UnitLifecycleTuning.KillLimit 3 → +1/lvl", 30, 4),
            new Row("Rapid chemokinesis",
                    "The cell covers ground faster on its way to a signal.",
                    "Chemoattractants polarise the cell: actin pushes at the front while myosin II squeezes from the rear.",
                    "UnitLifecycleTuning.FineTilesPerTick 3 → +1/lvl", 45, 2),
        };

        private static readonly Row[] DendriticCell =
        {
            // Sprint 29: was "Macropinocytosis rate", which is uptake — and
            // uptake is switched OFF when a DC matures and leaves for the
            // node, so it cannot be what makes a trip worth more. It also
            // contradicted this tower's third row, which sells REDUCED
            // uptake as a benefit. What actually extends a trip is how long
            // peptide-MHC-II survives on the surface (10h → >100h on
            // maturation).
            new Row("pMHC-II stabilisation",
                    "Each trip to the node is worth more presentations before the cell goes back for antigen.",
                    "A maturing dendritic cell switches off MARCH1, the enzyme that tags MHC II for destruction, so a peptide display that lasted ten hours now lasts over a hundred.",
                    "AdaptiveUnitTuning.DcPresentationsBonus: DcPresentationsPerCargo 4 → +2/lvl", 35, 3),
            new Row("CCR7 expression",
                    "The cell migrates faster — antigen reaches the node sooner.",
                    "CCR7 reads the chemokines CCL19 and CCL21, laid down by lymphatic vessels and the node itself — a trail straight to the T-cell zone.",
                    "AdaptiveUnitTuning.DcFineTilesBonus: DcFineTilesPerTick 3 → +1/lvl", 40, 3),
            // Sprint 36 (Director, 2026-11-27): replaces "Limited lysosomal
            // proteolysis", the weakest of the three -- its whole benefit
            // went to a DIFFERENT tower (more debris left for macrophages),
            // so buying it changed nothing the player could see this cell
            // do. The Director's row: a DC that docks with several T cells
            // at once.
            //
            // The biology checks out (PubMed: Zeyn et al., Cancers 2022,
            // doi:10.3390/cancers14112738): fascin-1 is the actin-bundling
            // protein switched on when a DC matures; inhibiting it cuts the
            // formation of dendritic processes AND the DC's interactions
            // with antigen-specific T cells AND the T-cell proliferation
            // that follows. One wording correction to the Director's line:
            // fascin bundles ACTIN FILAMENTS, not the cytoskeleton at large.
            //
            // Cap 2: one dock becomes three. A DC carries 4 presentations
            // (10 fully upgraded), so past three docks the limit is how
            // many T cells are within reach, not the dendrites.
            new Row("Fascin-bundled dendrites",
                    "Docks with one more helper-T cell at the same time — a cargo of antigen is shown to the node far sooner.",
                    "Fascin bundles actin filaments into the stiff cores of dendrites, spreading the cell's surface so that more T cells can touch it at once.",
                    "AdaptiveUnitTuning.DcDockBonus: concurrent pairings 1 → +1/lvl", 40, 2),
        };

        private static readonly Row[] HelperT =
        {
            new Row("Clonal expansion",
                    "Proliferates faster and holds more helper-T cells in the node — a busier node teaches faster.",
                    "A matched T cell makes IL-2 and its own high-affinity IL-2 receptor, then divides every few hours. One cell becomes thousands.",
                    "per-tower MaxActiveChildren 4 → +2/lvl, emission rate ×(1 + 0.5·lvl)", 35, 3),
            // Sprint 29: was "TCR affinity maturation", which is wrong —
            // T cells cannot somatically hypermutate; affinity maturation
            // is a B-cell germinal-centre process. The real phenomenon is
            // functional AVIDITY maturation, which rose >50x in vivo with
            // no change in TCR affinity at all.
            //
            // Cap dropped 2 → 1. At 10 bits this takes the match radius
            // from 2 to 3: the rate goes 5.47% → 17.19% AND cross-reactive
            // teaching appears (25.4% of tags then teach two species). A
            // second level would take r to 4, where 100% of tags teach
            // more than one species and specificity collapses entirely.
            new Row("Functional avidity maturation",
                    "A near-miss barcode still teaches — and one meeting can inform two species at once.",
                    "The receptor itself never changes. The cell gathers its receptors and tunes its signalling so that less antigen is enough to trigger it.",
                    "AdaptiveUnitTuning.MatchDistanceBonus: MatchMaxHammingDistance 2 → 3", 45, 1),
            // Sprint 29: was "Rapid recirculation", advertised as a pure
            // win. Nodes refresh because cells LEAVE ALIVE (transit 10–20h),
            // naive T cells are the long-lived compartment, and faster
            // egress measurably REDUCES priming. The copy now states the
            // trade instead of hiding it.
            new Row("Lymph-node egress (S1P)",
                    "Cells cycle out sooner, refreshing the repertoire — but each one has less time to find its match.",
                    "S1P is plentiful in lymph and scarce inside the node. A T cell that puts its receptor S1PR1 back on its surface follows the gradient out.",
                    "AdaptiveUnitTuning.LymphocyteLifespanReduction: LymphocyteLifespanSeconds 20 → −4/lvl, floor 6", 30, 3),
            // Sprint 29, the Director's memory row.
            new Row("Memory T cells",
                    "The better you already know a pathogen, the more readily a meeting recognises it again.",
                    "When the fight ends about 95% of the clone dies. The few percent left stay as memory cells, kept alive by IL-7: far more numerous than before, and already primed.",
                    "AdaptiveUnitTuning.MemoryRecallLevel → +1/lvl (scales with that species' knowledge)", 50, 3),
        };

        // =============================================================
        // Sprint 29: the four towers that shipped with an empty upgrade
        // panel. Every row writes one field that already exists.
        // =============================================================

        private static readonly Row[] CytotoxicT =
        {
            // Granzyme B loading is the real lever on how fast a synapse
            // kills. Deliberately NOT a kill-count row: an in vivo CTL
            // already kills 2–16 targets a day, and the tower is at that
            // ceiling, so raising a kill limit would buy nothing.
            new Row("Granzyme B loading",
                    "Recognises and kills an infected cell faster once it is in contact.",
                    "Perforin punches pores and granzyme B gets through into the target, switching on the cell's own suicide enzymes. It dies from the inside, with its contents kept in.",
                    "UnitLifecycleTuning.StressSenseChancePerTick 0.03 → +0.012/lvl", 45, 3),
            new Row("Interstitial patrol",
                    "Covers ground faster between targets.",
                    "T cells crawl like amoebae along collagen fibres, squeezing through gaps in the tissue instead of digesting a path.",
                    "UnitLifecycleTuning.FineTilesPerTick 3 → +1/lvl", 40, 2),
            new Row("Immunological synapse reach",
                    "Engages infected cells one tile further out.",
                    "LFA-1 on the T cell grips ICAM-1 on the target and seals a ring. The granules fire into the gap inside it, so almost all the damage lands on the cell being held.",
                    "UnitLifecycleTuning.ContactRadiusFineTiles 2 → 3", 45, 1),
        };

        private static readonly Row[] NaturalKiller =
        {
            // Three orthogonal rows: aura RATE, aura RADIUS, own killing.
            // No population row — NK proliferation is unchanged during
            // acute infection, so a clonal-expansion shape would be a lie.
            // Sprint 37 (literature pass): was "IL-15 priming". IL-15
            // trans-presentation is real and IS what a DC does to a resting
            // NK cell -- but its documented payload is CYTOTOXIC ARMING
            // (granzyme/perforin), not interferon. IL-15 alone is a weak
            // IFN-γ inducer; the pair that actually drives it is IL-12 with
            // IL-18 (IL-15+IL-12 gave 24 ng/ml against 225 for IL-18+IL-12,
            // Fehniger 1999). This row's field is the IFN-γ aura RATE, so
            // the name moved to the cytokines that produce interferon
            // rather than the mechanic moving to match a wrong name.
            new Row("IL-12 and IL-18 priming",
                    "Pulses its interferon signal more often.",
                    "A dendritic cell feeds an NK cell IL-12 and IL-18 together. Either one alone does little; the pair is what makes it pour out interferon.",
                    "UnitLifecycleTuning.IfnGammaAuraChancePerTick 0.02 → +0.008/lvl", 40, 2),
            new Row("IFN-γ diffusion",
                    "The interferon field reaches further — more macrophages caught per pulse.",
                    "Interferon-γ flips a macrophage into its killing state, flooding whatever it has swallowed with reactive oxygen and acid. Mouse cells add nitric oxide; human ones barely do.",
                    "UnitLifecycleTuning.IfnGammaAuraCoarseRadius 3 → +1/lvl", 45, 2),
            // Cap 1 on purpose: NKG2D up also means killing stressed-but-
            // UNINFECTED enterocytes, and more than one level would start
            // eroding the ~10% knowledge rung's reason to exist.
            new Row("NKG2D expression",
                    "Senses stressed cells more readily — including some that are merely stressed.",
                    "Stressed cells raise surface flags (MICA, MICB, ULBPs) that the NKG2D receptor reads. Stress alone raises them; infection is not required.",
                    "UnitLifecycleTuning.StressSenseChancePerTick 0.01 → 0.018", 45, 1),
        };

        private static readonly Row[] GammaDeltaT =
        {
            new Row("Occludin-dependent intercalation",
                    "Patrols a wider stretch of wall.",
                    "The γδ cell makes its own occludin, the tight-junction protein, and uses it to slide between epithelial cells without breaking the seal.",
                    "UnitLifecycleTuning.BarrierPatrolRadiusCells 2.0 → +0.6/lvl", 35, 3),
            new Row("KGF-1 (FGF7) delivery",
                    "Mends dead barrier segments faster.",
                    "Keratinocyte growth factor from the γδ cell tells the surrounding epithelial cells to divide and close the gap.",
                    "UnitLifecycleTuning.BarrierRepairIntervalSeconds 3.5 → −0.55/lvl", 40, 3),
            // The drawback row. Level 1 is physiology; level 2 crosses a
            // cited threshold — villous atrophy needs IL-15 raised in BOTH
            // epithelium and lamina propria, so the second level is exactly
            // where the game should start charging for it.
            new Row("IL-15 trans-presentation",
                    "Holds more γδ cells in the epithelium. Past the first level the wall itself starts to suffer.",
                    "Enterocytes hold IL-15 on their surface to keep these cells alive. Too much of it, as in coeliac disease, licenses them to kill the wall.",
                    "UnitLifecycleTuning.MaxActiveChildren 3 → +1/lvl (level 2 damages the barrier)", 45, 2),
        };

        private static readonly Row[] PlasmaCell =
        {
            // Three rows, three DIFFERENT fields. An earlier draft had two
            // of them cutting the secretion interval, which would have made
            // whichever was bought second silently erase the first --
            // exactly the dead-upgrade failure this sprint exists to fix.
            //
            // Dimeric IgA is the measured ~15x improvement and is the gut's
            // isotype. Affinity maturation against a whole organism, by
            // contrast, shows no further gain after about day 6, so it is
            // deliberately NOT a row here.
            new Row("Polymeric IgA assembly",
                    "Antibody is assembled and exported faster.",
                    "The J chain joins IgA molecules tail to tail. Only J-chain-linked IgA fits the transporter that carries antibody across the gut wall; a lone IgA cannot.",
                    "UnitLifecycleTuning.AntibodySecretionIntervalSeconds 1.1 → −0.25/lvl, floor 0.35", 45, 2),
            // Secretory component is the piece of pIgR that stays bound to
            // IgA after transport and protects it from proteolysis in the
            // gut -- the defining feature of the antibody out there.
            new Row("Secretory component",
                    "Each antibody survives longer before it is spent.",
                    "The transporter, pIgR, is cut as it delivers the antibody. A piece stays wrapped around the IgA and shields it from the gut's proteases.",
                    "UnitLifecycleTuning.AntibodyLifespanBonusSeconds → +1.5s/lvl", 40, 2),
            // NOT a lifespan row for the CELL: plasma cells have no
            // lifespan field, so one would have been inert on arrival.
            // Sprint 37 (literature pass): was "Eosinophil-supported
            // niche". Chu 2014 (Immunity, doi:10.1016/j.immuni.2014.02.014)
            // reported eosinophils are required for intestinal IgA plasma
            // cells. It FAILED TO REPLICATE under littermate controls:
            // "no differences in IgA production or IgA-expressing plasma
            // cells between naive littermates in the small or large
            // intestine" (Singh 2019, doi:10.1111/imm.13110). The
            // originating group's own follow-up -- first-authored by
            // Chu 2014's second author, same institute (DRFZ Berlin) --
            // concluded "not eosinophils, but specific bacteria determine
            // mucosal IgA production": the effect tracked an Anaeroplasma-
            // enriched microbiota acting through Tfh TGF-beta
            // (Beller 2020, doi:10.1002/eji.201948474). IL-6 is also out:
            // it supports
            // splenic plasma cells and circulating IgG, not IgA
            // (Eslami 2024, doi:10.1073/pnas.2404309121).
            //
            // Sprint 38 (second pass, on this row alone): two more fixes.
            // (1) "neighbours ... such as APRIL" was too narrow and too
            // vague. For IgA specifically BOTH ligands are needed -- "to
            // efficiently target plasma cells, in particular IgA-producing
            // ones, dual inhibition of BAFF and APRIL is required"
            // (Eslami 2024) -- and the best-evidenced gut source is the
            // EPITHELIUM, not stroma: epithelial-specific EGFR deletion
            // abolishes April induction and the lamina propria IgA plasma
            // cell gain (Wang 2016, doi:10.1038/mi.2016.57; reviewed in
            // Pracht 2023, doi:10.3389/fimmu.2023.1114348). So the name
            // loses "Stromal" too -- it named the wrong tissue.
            // (2) "a new cell has to displace an old one" is the contested
            // claim, and the direct measurement goes the other way:
            // time-stamping showed turnover is unaffected by altered
            // plasma cell production, "arguing against competition for
            // niches", with dynamics "governed by niche vacancy rather
            // than displacement" (Robinson 2023, Immunity,
            // doi:10.1016/j.immuni.2023.04.015). Park 2025 (Cell Reports,
            // doi:10.1016/j.celrep.2025.116123) does argue for competition
            // -- but in bone marrow clusters, not gut. Vacancy is also
            // what MaxActiveChildren actually models, so the mechanic was
            // right and only the sentence was wrong.
            // The 22-year figure is human carbon-14 birth-dating of
            // genomic DNA: CD45- gut plasma cells showed no replacement at
            // a median age of 22 years, and rotavirus-specific clones sat
            // entirely within those long-lived subsets (Landsverk 2017,
            // doi:10.1084/jem.20161590). Mouse says clonal rather than
            // cellular longevity -- recurrent clones continuously reseed
            // the population (Simons 2025, Immunity,
            // doi:10.1016/j.immuni.2025.11.005) -- so the number is
            // flagged as human on purpose.
            new Row("Tissue survival niche",
                    "Holds more plasma cells in the tissue at once.",
                    "A plasma cell lives only where the gut wall feeds it BAFF and APRIL. In people the longest-lived sit in that wall for a median of 22 years.",
                    "UnitLifecycleTuning.MaxActiveChildren 2 → +1/lvl", 40, 2),
        };

        private static readonly Row[] None = new Row[0];

        public static Row[] RowsFor(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return Macrophage;
                case UnitKind.Neutrophil: return Neutrophil;
                case UnitKind.DendriticCell: return DendriticCell;
                case UnitKind.HelperT: return HelperT;
                case UnitKind.CytotoxicT: return CytotoxicT;
                case UnitKind.NaturalKiller: return NaturalKiller;
                case UnitKind.GammaDeltaT: return GammaDeltaT;
                case UnitKind.PlasmaCell: return PlasmaCell;
                default: return None;
            }
        }

        public static int RowCountFor(UnitKind kind) => RowsFor(kind).Length;

        /// <summary>One-line descriptor under each kind in the tower picker
        /// (UI_DESIGN.md §6). Short enough to read while a round runs.</summary>
        public static string PickerBlurb(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return "ruffled scavenger · clears debris";
                case UnitKind.Neutrophil: return "fast · high collateral";
                case UnitKind.DendriticCell: return "antigen shuttle to the node";
                case UnitKind.CytotoxicT: return "precise kill · the cell survives";
                case UnitKind.NaturalKiller: return "IFN-γ · upgrades your macrophages";
                case UnitKind.GammaDeltaT: return "patrols the wall · repairs it";
                case UnitKind.PlasmaCell: return "antibody factory · coats pathogens";
                default: return "node resident · barcode match";
            }
        }

        /// <summary>The unit's own board sprite -- portraits stay in sync with the units.</summary>
        public static UnityEngine.Sprite SpriteFor(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return ImmunologyTD.Rendering.SpriteShapes.Macrophage;
                case UnitKind.Neutrophil: return ImmunologyTD.Rendering.SpriteShapes.Neutrophil;
                case UnitKind.DendriticCell: return ImmunologyTD.Rendering.SpriteShapes.DendriteStar;
                case UnitKind.CytotoxicT: return ImmunologyTD.Rendering.SpriteShapes.CytotoxicT;
                case UnitKind.NaturalKiller: return ImmunologyTD.Rendering.SpriteShapes.NaturalKiller;
                case UnitKind.GammaDeltaT: return ImmunologyTD.Rendering.SpriteShapes.GammaDeltaT;
                case UnitKind.PlasmaCell: return ImmunologyTD.Rendering.SpriteShapes.PlasmaCell;
                default: return ImmunologyTD.Rendering.SpriteShapes.Lymphocyte;
            }
        }

        /// <summary>Sprint 23: what a knowledge-gated tower's card says
        /// while its rung is still out of reach. The card stays BUYABLE --
        /// the Director's model is "spend now, it switches on later" -- so
        /// this text is the only thing telling the player the tower will sit
        /// dark, and it names the threshold so the spend can be planned.</summary>
        public static string LockedBlurb(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.CytotoxicT: return "dark until a species hits 10% knowledge";
                case UnitKind.PlasmaCell: return "dark until a species hits 20% knowledge";
                default: return PickerBlurb(kind);
            }
        }

        public static string DisplayName(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return "Macrophage";
                case UnitKind.Neutrophil: return "Neutrophil";
                case UnitKind.DendriticCell: return "Dendritic cell";
                case UnitKind.CytotoxicT: return "Cytotoxic T cell";
                // Both names on purpose (Director, 2026-10-25): players know
                // "NK cell", but the cell that actually dominates the human
                // small-intestinal epithelium is an ILC1.
                case UnitKind.NaturalKiller: return "NK cell (ILC1)";
                case UnitKind.GammaDeltaT: return "γδ T cell (IEL)";
                case UnitKind.PlasmaCell: return "B cell";
                default: return "Helper-T cell";
            }
        }
    }
}
