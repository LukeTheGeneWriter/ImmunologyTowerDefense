namespace ImmunologyTD.Economy
{
    /// <summary>
    /// The purchasable items in the buy-phase shop (Sprint 11).
    ///
    /// **Sprint 39: these are no longer placeholders.** This comment spent
    /// five sprints saying that buying one "does nothing else", which was
    /// false for seven of the eight rows and sent an audit looking in the
    /// wrong place. <c>UiController.Update</c> re-pushes every level into
    /// <c>HostDefence</c> / <c>GutWall</c> / <c>GutWallFeatures</c> /
    /// <c>Chemotaxis</c> each frame -- that one bridge is where every shop
    /// effect in the game comes from.
    ///
    /// **Sprint 40 closed the one exception.** The note here used to warn
    /// that "Harden vs viral entry" was read by the intracellular-BACTERIUM
    /// entry roll and by neither virus path. That row is now the endosome
    /// trap, it is read by both virus paths, and it is the first row in the
    /// shop with a real level cap -- see <see cref="MaxLevelFor"/>.
    /// </summary>
    public enum ShopItem
    {
        /// <summary>§6b mucus-turnover upgrade — raise the barrier shed rate,
        /// flush adherent pathogens back to the lumen.</summary>
        BarrierMucusTurnover,

        /// <summary>Host cells sense a pathogen signature (e.g. dsRNA) and
        /// gain a chance to self-destruct when infected, releasing a strong
        /// DC-specific "eat this debris" cytokine (immunogenic apoptosis).</summary>
        HostDsRnaSensor,

        /// <summary>Sprint 40: **the endosome trap.** Interferon-primed
        /// cells take a virion in and then fail to let it out — IFITM3 holds
        /// it on the late endosome and 25-hydroxycholesterol floods that
        /// vesicle with cholesterol. Lowers the chance an uptake becomes a
        /// live infection; never to zero. The ordinal and the member name
        /// are kept (a ledger is indexed by them), and the name is still
        /// true: it does now reduce viral entry.</summary>
        HostReducedViralEntry,

        /// <summary>Host cells take less damage per step from a grazing
        /// large bacterium.</summary>
        HostBacterialResistance,

        /// <summary>A stem-cell niche — tissue near a crypt regrows faster
        /// (§6's crypt-based recovery). Repeatable count.</summary>
        Crypt,

        /// <summary>Sprint 12: sharpens cytokine sensing for every unit
        /// (rung 2 of the search ladder). **This one is a real effect** —
        /// it raises <c>Chemotaxis.SensingUpgradeLevel</c>. Repeatable.</summary>
        CytokineSensingUpgrade,

        /// <summary>Sprint 19: M cells over the Peyer's patch sample
        /// pathogens in the lumen and hand the antigen to DCs patrolling the
        /// follicle. **Real effect** (GutWallFeatures.MCellLevel). Level
        /// scales the sampling rate. Appended last so earlier ordinals hold.</summary>
        MCellSampling,

        /// <summary>Sprint 25: **complement**, moved off the knowledge
        /// ladder because it is structural rather than learned (Director,
        /// 2026-10-25). Raises the baseline level of locally-made C3 in the
        /// gut, which coats arrivals and marks them for a phagocyte --
        /// opsonisation and recruitment, NOT direct lysis, because the gut
        /// lacks membrane-attack-complex components. Repeatable: Wu 2024
        /// found basal C3 level correlates directly with protection, so
        /// "more baseline complement" is exactly the right shape for a
        /// stacking body upgrade.</summary>
        ComplementBaseline,
    }

    /// <summary>
    /// Every number the shop runs on, in one place — mutable statics with
    /// <see cref="ResetToDefaults"/>, the same pattern as
    /// <c>EconomyTuning</c> / <c>InvasionTuning</c>. Sprint 39: the
    /// "**All placeholder**" note that used to sit here was stale by five
    /// sprints -- these numbers drive live mechanics.
    /// </summary>
    public static class ShopTuning
    {
        /// <summary>Base ATP price of the first level of each item.</summary>
        public static int BarrierMucusTurnoverBasePrice = 30;
        public static int HostDsRnaSensorBasePrice = 45;
        public static int HostReducedViralEntryBasePrice = 40;
        public static int HostBacterialResistanceBasePrice = 40;
        public static int CryptBasePrice = 25;
        public static int CytokineSensingUpgradeBasePrice = 35;
        public static int MCellSamplingBasePrice = 40;
        public static int ComplementBaselineBasePrice = 50;

        /// <summary>
        /// Sprint 40. Levels of the endosome trap past this are refused at
        /// the till. It is 5 because that is where
        /// <c>HostDefence.EndosomeTrapCutPerLevel</c> (0.15) drives the
        /// multiplier onto <c>HostDefence.EndosomeTrapFloor</c> (0.25) —
        /// **if either of those changes, change this**. The number lives
        /// here rather than in <c>HostDefence</c> because this file is pure
        /// economy data with no dependency on the grid, and
        /// <c>Sprint40Verification</c> asserts the three stay consistent so
        /// the split cannot silently drift.
        /// </summary>
        public static int HostReducedViralEntryMaxLevel = 5;

        /// <summary>Each subsequent level of the same item costs
        /// <c>basePrice * (1 + PriceGrowthPerLevel * currentLevel)</c>.</summary>
        public static float PriceGrowthPerLevel = 0.6f;

        /// <summary>Price of a per-tower progenitor upgrade at
        /// <paramref name="currentLevel"/> (0-based).</summary>
        public static int ProgenitorUpgradeBasePrice = 35;

        public static int BasePriceFor(ShopItem item)
        {
            switch (item)
            {
                case ShopItem.BarrierMucusTurnover: return BarrierMucusTurnoverBasePrice;
                case ShopItem.HostDsRnaSensor: return HostDsRnaSensorBasePrice;
                case ShopItem.HostReducedViralEntry: return HostReducedViralEntryBasePrice;
                case ShopItem.HostBacterialResistance: return HostBacterialResistanceBasePrice;
                case ShopItem.CytokineSensingUpgrade: return CytokineSensingUpgradeBasePrice;
                case ShopItem.MCellSampling: return MCellSamplingBasePrice;
                case ShopItem.ComplementBaseline: return ComplementBaselineBasePrice;
                default: return CryptBasePrice;
            }
        }

        /// <summary>
        /// Sprint 40: the highest level of <paramref name="item"/> that may
        /// be bought, or <b>0 for no cap</b> — which is every row but one,
        /// so this changes nothing the Director has already tuned.
        ///
        /// The endosome trap is capped because its multiplier bottoms out at
        /// <c>HostDefence.EndosomeTrapFloor</c>. Without a cap, level 6
        /// cost 184 ATP and bought literally nothing, and the tile still
        /// read "Click to buy" — the shop taking money for no effect. The
        /// cap lives here rather than in <c>HostDefence</c> so the till can
        /// see it without the economy depending on the grid.
        /// </summary>
        public static int MaxLevelFor(ShopItem item)
        {
            switch (item)
            {
                case ShopItem.HostReducedViralEntry:
                    return HostReducedViralEntryMaxLevel;
                default:
                    return 0;
            }
        }

        /// <summary>ATP price of the next level of <paramref name="item"/>,
        /// given how many are already owned.</summary>
        public static int PriceFor(ShopItem item, int currentLevel)
        {
            int b = BasePriceFor(item);
            int lvl = currentLevel < 0 ? 0 : currentLevel;
            return Mathf_RoundToInt(b * (1f + PriceGrowthPerLevel * lvl));
        }

        public static int ProgenitorUpgradePrice(int currentLevel) =>
            ProgenitorUpgradePrice(ProgenitorUpgradeBasePrice, currentLevel);

        /// <summary>Sprint 16: the same curve, but with the base price
        /// supplied per row. Sprint 11 had one unnamed upgrade per tower at
        /// one flat base price; the roster
        /// (<c>UI.ProgenitorUpgradeCatalog</c>) gives each row its own base,
        /// because "pseudopod reach" and "extended lifespan" should not cost
        /// the same just because they hang off the same niche.</summary>
        public static int ProgenitorUpgradePrice(int basePrice, int currentLevel)
        {
            int lvl = currentLevel < 0 ? 0 : currentLevel;
            return Mathf_RoundToInt(basePrice * (1f + PriceGrowthPerLevel * lvl));
        }

        // Tiny local rounder so this file has no UnityEngine dependency —
        // it's pure economy data, like EconomyTuning.
        private static int Mathf_RoundToInt(float v) => (int)System.Math.Round(v, System.MidpointRounding.AwayFromZero);

        public static void ResetToDefaults()
        {
            BarrierMucusTurnoverBasePrice = 30;
            HostDsRnaSensorBasePrice = 45;
            HostReducedViralEntryBasePrice = 40;
            HostBacterialResistanceBasePrice = 40;
            CryptBasePrice = 25;
            CytokineSensingUpgradeBasePrice = 35;
            MCellSamplingBasePrice = 40;
            ComplementBaselineBasePrice = 50;
            HostReducedViralEntryMaxLevel = 5;
            PriceGrowthPerLevel = 0.6f;
            ProgenitorUpgradeBasePrice = 35;
        }
    }
}
