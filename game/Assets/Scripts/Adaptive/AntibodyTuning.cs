namespace ImmunologyTD.Adaptive
{
    /// <summary>
    /// Sprint 23. Numbers for plasma-cell antibody secretion, in the usual
    /// mutable-statics-with-a-reset shape.
    ///
    /// **All playtest numbers.** The literature gives a real secretion rate
    /// -- a plasma cell exports on the order of a thousand antibody molecules
    /// per second -- and that figure is useless here for the obvious reason:
    /// one visible Y per molecule would be millions of sprites, and the
    /// board is 250 coarse cells. What survives the compression is the SHAPE
    /// of the fact, which is that a plasma cell is a factory running
    /// continuously rather than a fighter landing blows. Hence: a short
    /// interval, a cheap object, and no kill of its own.
    /// </summary>
    public static class AntibodyTuning
    {
        // Sprint 41: `SecretionIntervalSeconds` was DELETED from here.
        //
        // It was read by nothing, and it was the dangerous kind of dead
        // value: a **shadow of a live one**. Its name and its doc comment
        // ("seconds between one plasma cell's secretions") described exactly
        // what the real, per-unit field does --
        // `UnitProfile.AntibodySecretionIntervalSeconds` → `UnitLifecycleTuning`
        // → `SearchUnit.cs:602`, which is also what the plasma cell's IgA
        // upgrade row writes (`ProgenitorUpgrades`, row 0). So anyone
        // tuning secretion rate would have reached for the global, changed
        // it, seen nothing happen, and had no way to tell the knob was
        // decorative.
        //
        // Deleted rather than wired because the per-unit field is correct:
        // secretion rate is per plasma cell and is upgradeable per tower, so
        // a single process-global would be the wrong shape even if something
        // read it.

        /// <summary>How long a secreted antibody drifts before it is spent.
        /// Short on purpose: it makes plasma-cell POSITION matter, which is
        /// the only decision the player gets to make about them.</summary>
        public static float LifespanSeconds = 4.5f;

        /// <summary>Drift speed in world units per second.</summary>
        public static float DriftWorldUnitsPerSecond = 0.55f;

        /// <summary>Rendered size, in fine tiles. GAME_DESIGN.md §7 puts an
        /// antibody at 1x1 -- the smallest thing on the board.</summary>
        public static float SizeFineTiles = 1.6f;

        /// <summary>Pool prewarm. Several plasma cells at ~1/s each with a
        /// 4.5s life means a few dozen in flight at the worst moment.</summary>
        public static int PoolPrewarm = 48;

        public static void ResetToDefaults()
        {
            LifespanSeconds = 4.5f;
            DriftWorldUnitsPerSecond = 0.55f;
            SizeFineTiles = 1.6f;
            PoolPrewarm = 48;
        }
    }
}
