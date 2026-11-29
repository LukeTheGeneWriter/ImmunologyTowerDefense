using ImmunologyTD.Pathogens;

namespace ImmunologyTD.Adaptive
{
    /// <summary>
    /// Sprint 41 -- the **baseline antigen drain**, a one-line static bridge
    /// from a kill deep in the combat code to the knowledge ledger. Same
    /// pattern, and for the same reason, as
    /// <c>ImmunologyTD.Economy.EconomyHooks</c>: a <see cref="KnowledgeLedger"/>
    /// reference would otherwise have to be threaded through
    /// <c>BoneMarrowManager</c> → <c>SearchUnit</c> → every emitted unit just
    /// so a kill can add a fraction of a percent.
    ///
    /// **Why it exists.** Before this, knowledge moved in exactly one place
    /// -- <c>LymphNode</c>, when a dendritic cell's cargo was matched by a
    /// lymphocyte. The Director played to round 20 having bought every
    /// progenitor and no upgrades, so that one pipeline never got going,
    /// knowledge stayed near zero, and the two knowledge-gated cells
    /// (cytotoxic T at 10%, B cell at 20%) sat dark the entire run. He read
    /// the dark CTL card as "cytotoxic T cells are still under construction"
    /// -- the gate was invisible, and it was total.
    ///
    /// **Why it is honest biology, not a mercy.** His own ruling, 2026-11-29:
    /// "Technically, debris can drain into the lymph node without DC
    /// trafficking so we can actually justify a trickle." That is right --
    /// soluble antigen and cell debris reach the draining lymph node through
    /// the lymphatics without a dendritic cell carrying it, where
    /// node-resident cells take it up. DC trafficking is the fast, efficient,
    /// licensed route; passive lymphatic drainage is the slow background one.
    /// So the game now has both, with the same relative weight: a match is
    /// <see cref="AdaptiveTuning.KnowledgePerMatch"/> (8%), a drained kill is
    /// a small chance of a fraction of that.
    ///
    /// **What it deliberately does NOT do.** It does not make an un-upgraded
    /// run safe. The Director was explicit: "losing due to a lack of adaptive
    /// learning is exactly what should happen." The trickle is slow enough
    /// that it cannot carry a run on its own -- it exists so the adaptive
    /// half of the game is *reachable*, not so it is free. The lesson stays;
    /// the invisible wall goes.
    ///
    /// <c>GameBootstrap</c> sets <see cref="DrainAntigen"/> in Awake. A
    /// headless harness leaves it null, in which case kills drain nothing --
    /// which is what the lifecycle and combat harnesses want, exactly as they
    /// want kills to pay no ATP.
    /// </summary>
    public static class KnowledgeHooks
    {
        /// <summary>
        /// Invoked once per pathogen killed, and once per infected cell
        /// killed (the intracellular pathogen dying with its host). Null =
        /// no adaptive system wired, the harness default.
        /// </summary>
        public static System.Action<PathogenSpecies> DrainAntigen;

        /// <summary>
        /// Report that a pathogen of this species died and its antigen is
        /// now free to drain. Null-safe: silently does nothing in a harness.
        /// </summary>
        public static void ReportAntigenRelease(PathogenSpecies species) =>
            DrainAntigen?.Invoke(species);
    }
}
