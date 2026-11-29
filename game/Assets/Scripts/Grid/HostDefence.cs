using UnityEngine;

namespace ImmunologyTD.Grid
{
    /// <summary>
    /// Sprint 29. The body shop's host-side upgrades, in one place.
    ///
    /// **Four of the shop's eight rows were taking the player's ATP and
    /// doing nothing** — hatched "planned" in the UI, which was honest, but
    /// it meant half the body shop was scenery. This is where they become
    /// real. Levels are pushed in from `UiController` exactly as the
    /// working rows already are; nothing here reaches into the ledger.
    ///
    /// Process-global mutable statics with a reset, the same shape as
    /// `Chemotaxis.SensingUpgradeLevel` and the tuning classes — a harness
    /// sets a level, drives the real code path, and resets after.
    /// </summary>
    public static class HostDefence
    {
        // -- Levels, pushed from the shop ------------------------------

        public static int EndosomeTrapLevel;    // IFITM3 + CH25H/25HC
        public static int GlycocalyxLevel;      // MUC17
        public static int DsRnaSensorLevel;     // OAS/RNase L
        public static int ComplementLevel;      // local C3 opsonisation

        // -- Tuning ----------------------------------------------------

        /// <summary>
        /// Fractional cut per level in a virion's chance of **establishing**
        /// an infection from the cell it is standing on.
        ///
        /// **Sprint 40 — this row was reworked from the ground up, and the
        /// mechanism it models is not the one its name used to claim.**
        ///
        /// The old story was "harden the membrane so the virion bounces
        /// off." No evidence was found for that, and the two best-evidenced
        /// interferon-induced defences against *this game's virus* both do
        /// something else and both do the same something else:
        ///
        ///  - **IFITM3** sits on the late endosome and **delays rotavirus's
        ///    escape** from it. Over-expressing cells were less susceptible,
        ///    knockouts significantly more so, and without IFITM3 the whole
        ///    type-I interferon antiviral effect was attenuated. Pang 2022,
        ///    *Viruses* 14:2407 — 10.3390/v14112407. In vitro, and the first
        ///    evidence of its kind for rotavirus.
        ///  - **CH25H**, an interferon-stimulated gene, converts cholesterol
        ///    to the soluble oxysterol **25-hydroxycholesterol (25HC)**.
        ///    Against rotavirus specifically, 25HC and 27HC block the *final
        ///    step of penetration* by breaking the OSBP–VAP-A association
        ///    that recycles cholesterol to the late endosome; cholesterol
        ///    piles up there and **the virions are sequestered inside the
        ///    vesicle** and never reach the cytoplasm. Low-micromolar IC50,
        ///    no cell toxicity. Civra 2018, *Redox Biol* 19:318–30 —
        ///    10.1016/j.redox.2018.09.003.
        ///
        /// So the virion **is** taken into the cell and then fails to get
        /// out of the vesicle. The game models exactly that: the uptake roll
        /// still happens, and this multiplies the chance that it converts
        /// into a live infection. The player's copy must say "trapped in the
        /// bubble", never "kept out" — the difference is the whole teaching
        /// point, and the sprite still shows the virion touching the cell.
        ///
        /// Why 25HC is the better half of the pair for a *game*: it is the
        /// only oxysterol macrophages synthesise and secrete, it is driven
        /// by STAT1 straight off the interferon response, and it works as a
        /// **paracrine** inhibitor — one cell makes it, the neighbours are
        /// protected. Blanc 2013, *Immunity* 38:106–18 —
        /// 10.1016/j.immuni.2012.11.004; Liu 2013, *Immunity* 38:92–105 —
        /// 10.1016/j.immuni.2012.11.005. That is a body upgrade, not a
        /// per-cell one, which is the shape this shop row already had.
        ///
        /// Deliberately modest, and it NEVER reaches zero (see
        /// <see cref="EndosomeTrapFloor"/>). Both papers report delay and
        /// reduction, not abolition, and the honest human numbers for the
        /// IFITM3 half are odds ratios in the 1.7–2.7 range. A row that made
        /// rotavirus bounce off the epithelium would be a far bigger claim
        /// than anything in the literature.
        /// </summary>
        public static float EndosomeTrapCutPerLevel = 0.15f;

        /// <summary>
        /// The multiplier never goes below this, however many levels are
        /// bought. **This is the biology, not a balance guard.** IFITM3
        /// *delays* rotavirus escape and 25HC blocks penetration with a
        /// low-micromolar IC50 — neither is a wall. A trap that reached 0
        /// would be a cure.
        /// </summary>
        public static float EndosomeTrapFloor = 0.25f;

        // The level CAP that stops the player paying for levels past the
        // floor lives in `ShopTuning.HostReducedViralEntryMaxLevel`, not
        // here -- the till enforces it, and this file must not be a
        // dependency of the economy. `Sprint40Verification` asserts the cap
        // and the floor agree, so they cannot drift apart silently.

        /// <summary>
        /// Fractional cut in grazing damage per level, in HEALTHY tissue.
        ///
        /// The honest mechanism is the MUC17 glycocalyx, not "a tougher
        /// enterocyte" — no support was found for the latter. MUC17 is
        /// cell-intrinsic, small-intestine-specific, and knockout mice are
        /// specifically prone to small-bowel infection and translocation.
        /// </summary>
        public static float GlycocalyxCutPerLevel = 0.14f;

        /// <summary>
        /// Extra cut applied in proportion to how INFLAMED the local wall
        /// is. MUC17 is upregulated by TNFα, which makes this the first
        /// host defence in the game that gets *stronger* in damaged tissue
        /// — and therefore the natural counter to the attaching-effacing
        /// E. coli, which feeds on inflammation. The two mechanics were
        /// found by different research passes and happen to answer each
        /// other.
        /// </summary>
        public static float GlycocalyxInflammationBonus = 0.30f;

        /// <summary>
        /// Per-tick chance an infected host cell destroys itself, per level.
        ///
        /// **The death is APOPTOTIC (clean).** The sensor is RIG-I/MDA5 —
        /// explicitly NOT PKR for rotavirus — and the executioner that
        /// matters here is OAS/RNase L, which kills through caspase-3;
        /// RNase L-null cells are profoundly impaired at dying. So this
        /// reuses the cytotoxic path rather than the necrotic one, which
        /// means the tissue recovers rather than scarring.
        ///
        /// There IS a messy branch in the biology (ZBP1 → MLKL necroptosis,
        /// a potent neutrophil activator) and it is a good future upgrade
        /// fork — buy the fast death, pay in debris. Not built; the clean
        /// branch is the one the design already has machinery for.
        /// </summary>
        /// Sprint 41: **was `DsRnaSelfDestructPerLevelPerTick = 0.004f`**, a
        /// per-RENDERED-FRAME probability, which is why this row's strength
        /// scaled with the player's refresh rate. Restated per second, the
        /// unit every other rate in this project uses
        /// (`IgaTuning.CoatChancePerSecond`, `LinkBreakChancePerSecond`).
        ///
        /// 0.213751 is the exact equivalent of the old 0.004/frame at 60 fps:
        /// `1 - (1 - 0.004)^60`. So behaviour at 60 fps is unchanged to six
        /// decimal places, and the number now means something a human can
        /// reason about -- roughly a 21% chance per second per level that an
        /// infected cell notices and kills itself.
        public static float DsRnaSelfDestructPerLevelPerSecond = 0.213751f;

        /// <summary>
        /// Bonus multiplier on an innate cell's contact damage per level —
        /// opsonisation making a phagocyte's job easier.
        ///
        /// **Not lysis.** The gut lacks membrane-attack-complex components,
        /// which is precisely how commensals survive C3 deposition, and gut
        /// C3 deposits through the alternative pathway rather than being
        /// antibody-triggered. So complement here marks targets for a cell
        /// to finish; it never kills on its own. It deliberately does NOT
        /// set the IgA coating flag either — that flag drives daughter
        /// cross-linking, and complement has no business enchaining
        /// anything.
        /// </summary>
        public static float OpsonisationDamageBonusPerLevel = 0.22f;

        // -- Queries ---------------------------------------------------

        /// <summary>
        /// Multiplier on a virion's chance of escaping the vesicle it was
        /// taken into and establishing a live infection. 1 when unbought,
        /// never below <see cref="EndosomeTrapFloor"/>.
        ///
        /// **Read by the two virus paths and by nothing else.** Before
        /// Sprint 40 this was called `ViralEntryMultiplier` and its single
        /// read in the whole project was the *intracellular-bacterium* entry
        /// roll, so the row buffed the wrong organism while the shop sold it
        /// as an antiviral. That is the project's nastiest bug shape -- a
        /// value aimed at the wrong consumer -- and the rename is half the
        /// fix, because the old name made the wrong call site look right.
        /// </summary>
        public static float VirusEscapeMultiplier =>
            Mathf.Clamp(
                1f - EndosomeTrapCutPerLevel * Mathf.Max(0, EndosomeTrapLevel),
                Mathf.Clamp01(EndosomeTrapFloor), 1f);

        /// <summary>Multiplier on an innate cell's contact damage.</summary>
        public static float OpsonisationDamageMultiplier =>
            1f + OpsonisationDamageBonusPerLevel * Mathf.Max(0, ComplementLevel);

        /// <summary>Per-SECOND self-destruct rate for an infected cell.
        /// <see cref="DsRnaSelfDestructChanceFor"/> turns it into the chance
        /// for an actual frame, and is what the simulation calls.</summary>
        public static float DsRnaSelfDestructChancePerSecond =>
            DsRnaSelfDestructPerLevelPerSecond * Mathf.Max(0, DsRnaSensorLevel);

        /// <summary>
        /// One frame at 60 fps. Not used by the simulation, which passes its
        /// real `deltaTime` -- this exists so `TickCombat(currentTime)`, the
        /// single-argument form every Editor harness calls, can stand for
        /// "one reference frame" and keep those harnesses behaving exactly as
        /// they did before rates became time-scaled.
        /// </summary>
        public const float ReferenceFrameSeconds = 1f / 60f;

        /// <summary>
        /// Sprint 41 -- **the dsRNA roll was frame-rate dependent.**
        ///
        /// `PathogenAgent.TickCombat` rolled `Random.value <
        /// DsRnaSelfDestructChance` once per *rendered frame*
        /// (`SimulationTick(Time.deltaTime, ...)` is called from `Update`),
        /// with no `deltaTime` anywhere in it. So the shop row's strength
        /// was proportional to the player's refresh rate: on a 144 Hz
        /// monitor the sensor fired about **2.4x as often** as on 60 Hz, and
        /// a tuned number whose effect depends on the monitor is not a tuned
        /// number. Noted in BACKLOG row 5's "Also:" since Sprint 36.
        ///
        /// Converting a per-frame probability to a per-interval one is the
        /// complement of the miss probability compounded over however many
        /// reference frames the interval contains:
        ///
        ///     p(dt) = 1 - (1 - p_per_second) ^ dt
        ///
        /// **At 60 fps this returns exactly the old value** (0.004 per
        /// frame per level), so the curriculum is unchanged at the rate the
        /// number was authored for;
        /// above 60 fps the row goes back to its intended strength rather
        /// than a hardware-granted bonus. If the Director prefers how it
        /// felt at a higher refresh rate, the fix is to raise
        /// <see cref="DsRnaSelfDestructPerLevelPerSecond"/> -- a number he
        /// can see -- not to restore the frame dependence.
        /// </summary>
        public static float DsRnaSelfDestructChanceFor(float deltaSeconds)
        {
            // Identical formula to `GutWall.Probability`, which is this
            // project's existing and correct idiom for exactly this.
            float perSecond = Mathf.Clamp01(DsRnaSelfDestructChancePerSecond);
            return 1f - Mathf.Pow(1f - perSecond, Mathf.Max(0f, deltaSeconds));
        }

        /// <summary>
        /// Multiplier on grazing damage at <paramref name="coarse"/>.
        /// Stronger where the wall in front of it is inflamed.
        /// </summary>
        public static float GrazeDamageMultiplier(BoardConfig board, CoarseCoord coarse)
        {
            int level = Mathf.Max(0, GlycocalyxLevel);
            if (level <= 0 || board == null) return 1f;

            float cut = GlycocalyxCutPerLevel * level;

            var wall = GutWall.Current;
            if (wall != null)
            {
                float inflamed = wall.LocalInflammation(wall.SOfLane(board.CrossIndex(coarse)));
                cut += GlycocalyxInflammationBonus * cut * inflamed;
            }

            return Mathf.Clamp(1f - cut, 0.25f, 1f);
        }

        public static void ResetToDefaults()
        {
            EndosomeTrapLevel = 0;
            GlycocalyxLevel = 0;
            DsRnaSensorLevel = 0;
            ComplementLevel = 0;
            EndosomeTrapCutPerLevel = 0.15f;
            EndosomeTrapFloor = 0.25f;
            GlycocalyxCutPerLevel = 0.14f;
            GlycocalyxInflammationBonus = 0.30f;
            DsRnaSelfDestructPerLevelPerSecond = 0.213751f;
            OpsonisationDamageBonusPerLevel = 0.22f;
        }
    }
}
