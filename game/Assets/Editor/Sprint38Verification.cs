using ImmunologyTD.UI;
using ImmunologyTD.Units;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 38 — **the plasma cell survival niche, checked on its own.**
///
/// Sprint 37's bulk pass renamed this row once, from
/// `Eosinophil-supported niche` to `Stromal survival niche`, because the
/// eosinophil requirement had failed to replicate. The Director asked for
/// the niche to get a pass of its own, and said plainly that an upgrade
/// may be **removed** if the evidence will not carry it.
///
/// The evidence carries it — the gut plasma cell survival niche is real
/// and better evidenced than when the row was written — but the second
/// pass found two more errors and a third name, so the row changed again.
/// Full evidence in docs/LITERATURE_PASS.md; citations also sit beside
/// the row in ProgenitorUpgradeCatalog.cs.
///
/// Three retirements this file makes durable:
///
/// 1. **`Stromal`** named the wrong tissue. The best-evidenced source of
///    plasma cell survival signals in the gut is the **epithelium** —
///    epithelial-specific EGFR deletion abolishes April induction and the
///    lamina propria IgA plasma cell gain (Wang 2016,
///    doi:10.1038/mi.2016.57). That is the game's own wall, not stroma.
///
/// 2. **`survival signals such as APRIL`** was too narrow. For IgA
///    specifically both ligands are load-bearing: "to efficiently target
///    plasma cells, in particular IgA-producing ones, dual inhibition of
///    BAFF and APRIL is required" (Eslami 2024,
///    doi:10.1073/pnas.2404309121).
///
/// 3. **`a new cell has to displace an old one`** is a live controversy
///    that the direct measurement settles the other way: time-stamping
///    found turnover unaffected by altered plasma cell production,
///    "arguing against competition for niches", with dynamics "governed
///    by niche vacancy rather than displacement" (Robinson 2023,
///    doi:10.1016/j.immuni.2023.04.015). Vacancy is also what
///    `MaxActiveChildren` models, so the mechanic was always right and
///    only the sentence was wrong.
///
/// Same rule as Sprint37Verification: if the literature moves and you
/// want one of these back, delete its entry here and say why in
/// LITERATURE_PASS.md. Do not soften a match so it passes.
/// </summary>
public static class Sprint38Verification
{
    private static int passed, failed;

    private static void Check(string label, bool ok)
    {
        if (ok) { passed++; Debug.Log($"[Sprint38Verification] PASS -- {label}"); }
        else { failed++; Debug.LogError($"[Sprint38Verification] FAIL -- {label}"); }
    }

    [MenuItem("ImmunologyTD/Verify/Sprint 38 — the plasma cell niche")]
    public static void RunAll()
    {
        passed = failed = 0;

        var plasma = UpgradeAudit.RowsFor(UnitKind.PlasmaCell);
        Check("the plasma cell has upgrade rows at all", plasma != null && plasma.Length > 0);
        if (plasma == null || plasma.Length == 0) { Report(); return; }

        // ---- The row survived the pass. It was allowed not to. ----
        // The Director's standing permission was to delete an upgrade the
        // evidence could not support. This check records that the niche
        // was KEPT on evidence, so a later reader does not assume it was
        // kept by inertia.
        var niche = System.Array.Find(plasma, r => r.Name != null && r.Name.Contains("niche"));
        Check("the survival-niche row is still here, kept on evidence rather than deleted",
              niche.Name != null);
        if (niche.Name == null) { Report(); return; }

        Check("the niche row names the tissue, not a cell type or the wrong tissue",
              niche.Name.Contains("Tissue survival niche"));

        // ---- Three retired phrases, asserted absent from the whole row. ----
        string row = $"{niche.Name} | {niche.Effect} | {niche.Mechanism}";

        Check("retired: \"Stromal\" — the gut source is epithelial, not stromal",
              !row.Contains("Stromal") && !row.Contains("stromal"));
        Check("retired: \"Eosinophil\" — failed to replicate under littermate controls",
              !row.Contains("Eosinophil") && !row.Contains("eosinophil"));
        Check("retired: \"displace\" — the measurement says niche vacancy, not displacement",
              !row.Contains("displace"));

        // ---- What replaced them has to actually be there. ----
        Check("the mechanism names BOTH survival ligands, since IgA needs both",
              niche.Mechanism != null
              && niche.Mechanism.Contains("BAFF") && niche.Mechanism.Contains("APRIL"));

        // The 22 years is human carbon-14 birth-dating of genomic DNA
        // (Landsverk 2017, doi:10.1084/jem.20161590). Mouse reports clonal
        // rather than cellular longevity (Simons 2025,
        // doi:10.1016/j.immuni.2025.11.005), so the species is not
        // decoration — it is the thing that makes the number honest.
        Check("the measured human lifespan is stated as a number",
              niche.Mechanism != null && niche.Mechanism.Contains("22 years"));
        Check("the 22-year figure is marked as human, because mouse disagrees",
              niche.Mechanism != null
              && (niche.Mechanism.Contains("In people") || niche.Mechanism.Contains("in people")));

        // ---- The effect line still matches the mechanic it describes. ----
        // MaxActiveChildren is a ceiling on the standing population. That
        // is the vacancy model, and the copy has to keep describing a
        // standing number rather than a lifespan: the plasma cell has no
        // lifespan field for an upgrade to touch.
        Check("the effect line still describes a standing population, not a lifespan",
              niche.Effect != null && niche.Effect.Contains("at once"));

        Check("the rewritten mechanism still fits 190 characters",
              niche.Mechanism != null && niche.Mechanism.Length <= 190);
        Check("the rewritten mechanism renders in the game's font",
              niche.Mechanism != null && UiTextAudit.IsRenderable(niche.Mechanism));

        Report();
    }

    private static void Report()
    {
        if (failed == 0)
            Debug.Log($"[Sprint38Verification] PASSED -- all {passed} checks passed.");
        else
            Debug.LogError($"[Sprint38Verification] FAILED -- {failed} of {passed + failed} checks failed.");
    }
}
