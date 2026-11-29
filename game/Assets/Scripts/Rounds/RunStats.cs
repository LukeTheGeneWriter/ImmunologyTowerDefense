namespace ImmunologyTD.Rounds
{
    /// <summary>
    /// Sprint 41 -- the numbers the end-of-run screen reports.
    ///
    /// Most of what the Director wants to see at the end already exists
    /// somewhere: rounds cleared on <see cref="RoundController"/>, breaches
    /// and base-reaches on <c>InvasionTally</c>, the ladder on the knowledge
    /// ledger. This class holds only the things nothing else was counting,
    /// so the screen does not have to invent them.
    ///
    /// `Current` follows the project's existing single-instance idiom
    /// (<c>GutWall.Current</c>, <c>GutWallFeatures.Current</c>,
    /// <c>KnowledgeLicence.Ledger</c>) rather than being threaded through
    /// <c>UiController.Bind</c>, which has eleven parameters already.
    /// Null-safe everywhere: a harness that never sets it reads zeros.
    /// </summary>
    public class RunStats
    {
        public static RunStats Current;

        /// <summary>Pathogens killed by a unit. Counted off the same
        /// chokepoint that pays ATP (<c>EconomyHooks.PayForKill</c>), so it
        /// means exactly what the ATP income means -- brood bursts,
        /// burn-outs and drain-deaths are correctly not kills.</summary>
        public int Kills;

        /// <summary>Lives the run has lost, accumulated rather than derived,
        /// because convalescence regenerates lives
        /// (<c>EconomyTuning.LifeRegenAmount</c>) and so
        /// `MaxLives - Lives` understates the damage taken.</summary>
        public int LivesLost;

        /// <summary>Wall-clock seconds the run lasted, excluding frozen buy
        /// phases -- accumulated from the same clock the simulation uses, so
        /// it matches what the player watched.</summary>
        public float ActiveSeconds;

        public void Reset()
        {
            Kills = 0;
            LivesLost = 0;
            ActiveSeconds = 0f;
        }
    }
}
