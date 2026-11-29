namespace ImmunologyTD.Rounds
{
    /// <summary>
    /// Sprint 41 -- the one sentence the end-of-run screen uses to tell the
    /// player WHY the run ended, chosen from the run's own numbers.
    ///
    /// It lives here rather than inside <c>GameOverView</c> for two reasons.
    /// It is the only part of that screen with any logic in it, and a view in
    /// `Assets/Scripts/UI` is `internal`, so an Editor harness cannot read it
    /// without yet another audit shim (`UpgradeAudit`, `UiTextAudit`) -- this
    /// project already carries two of those purely because teaching copy got
    /// locked inside a view. Teaching copy that nothing can assert on is
    /// teaching copy that silently goes stale, which is the exact failure
    /// Sprint 39's retired-claims blocklist exists to catch.
    ///
    /// **Why the thresholds are named here and not inlined.** They must agree
    /// with <c>KnowledgeLadder.Rungs</c> -- cytotoxic T at 10%, B cell at
    /// 20%. Two lists kept in agreement by hand is the shape behind three of
    /// Sprint 35's bugs, so Sprint41Verification pins these against the
    /// ladder itself rather than against a copy of the numbers.
    ///
    /// Every line is FIRST-DRAFT teaching copy awaiting the Director's red
    /// pen, like everything in docs/TEACHING_CONTENT.md.
    /// </summary>
    public static class RunDiagnosis
    {
        /// <summary>
        /// <paramref name="bestKnowledge"/> is the highest per-species
        /// knowledge percentage the run reached -- per-species on purpose,
        /// because the ladder unlocks per species and a player who spread
        /// knowledge evenly across six organisms unlocks nothing.
        /// </summary>
        public static string For(bool won, float bestKnowledge, int roundsCleared)
        {
            if (won)
                return "Your adaptive response learned every organism on the "
                     + "curriculum. That is what a vaccine does in advance.";

            if (bestKnowledge <= 0f)
                return "Your adaptive immune system never learned anything. "
                     + "Dendritic cells carry antigen to the lymph node and "
                     + "helper-T cells match it there — without that, "
                     + "cytotoxic T cells and B cells stay locked, and innate "
                     + "defence alone does not hold.";

            if (bestKnowledge < CytotoxicTRungPercent)
                return "You started learning, but no single organism reached "
                     + $"{CytotoxicTRungPercent:F0}% — the threshold where "
                     + "cytotoxic T cells unlock. Knowledge is per-organism, "
                     + "so spreading it thin unlocks nothing.";

            if (bestKnowledge < BCellRungPercent)
                return "Cytotoxic T cells were online, but no organism reached "
                     + $"{BCellRungPercent:F0}%, so you never fielded a B cell "
                     + "and never got antibody. Infected cells were "
                     + "answerable; pathogens out in the lumen were not.";

            return "Your adaptive response was running — the invasion simply "
                 + "outpaced it. More defence earlier, or upgrades on the "
                 + "cells you already had.";
        }

        /// <summary>The cytotoxic-T rung, read from the ladder rather than
        /// copied, so the sentence cannot drift from the mechanic.</summary>
        public static float CytotoxicTRungPercent =>
            ImmunologyTD.Adaptive.KnowledgeLadder.ThresholdFor(
                ImmunologyTD.Adaptive.KnowledgeCapability.CytotoxicTCells);

        /// <summary>The B-cell (plasma-cell) rung, likewise.</summary>
        public static float BCellRungPercent =>
            ImmunologyTD.Adaptive.KnowledgeLadder.ThresholdFor(
                ImmunologyTD.Adaptive.KnowledgeCapability.NeutralizingAntibodies);
    }
}
