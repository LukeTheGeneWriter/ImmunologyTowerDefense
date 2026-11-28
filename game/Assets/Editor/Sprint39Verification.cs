using System.Collections.Generic;
using System.Text.RegularExpressions;
using ImmunologyTD.Adaptive;
using ImmunologyTD.Rounds;
using ImmunologyTD.UI;
using ImmunologyTD.Units;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 39 — **the claims a row makes about the code.**
///
/// The Director asked for a long correctness pass before playing all 40
/// rounds. Seven read-only audits ran over the tree. What they found was
/// not mostly biology: it was claims nobody could check, because the
/// harness had never been given the thing that carries them.
///
/// Three structural gaps, each of which had let a specific defect live:
///
/// 1. **`UpgradeRowsPerTower` was a hard-coded 3 with no assert**, while
///    the helper T cell had four catalog rows. Its doc comment claimed
///    "the catalog asserts it matches"; no such assert existed anywhere,
///    and the only harness touching row counts checked `n > 0`. So the
///    panel drew a 50-ATP BUY button that the bounds check in
///    `UpgradeTower` silently rejected, forever, taking the whole
///    memory-recall feature down with it. **Part 1 below is that assert.**
///
/// 2. **`UpgradeAudit` withheld `Row.FieldLabel`**, the string that states
///    a field, a base value and a per-level step. No check had ever
///    compared one to the code it names, which is why the neutrophil row
///    advertised a base of 3 for the sixteen sprints after the shipped
///    profile became 5. **Part 2 reflects on every field a label names.**
///
/// 3. **`UiTextAudit` did not probe card names** — the exact string class
///    whose breakage ("γδ T cell (IEL)" into a font with no Greek block)
///    is the reason that audit exists. **Part 4 asserts the widened
///    coverage really is wider.**
///
/// Plus Part 3, the now-usual blocklist: a claim that was checked and
/// found false, asserted absent. Same rule as Sprint37Verification — if
/// the literature or the code moves and you want one back, delete its
/// entry here and say why in the docs. **Do not soften a match so it
/// passes.**
/// </summary>
public static class Sprint39Verification
{
    private static int passed, failed;

    private static void Check(string label, bool ok)
    {
        if (ok) { passed++; Debug.Log($"[Sprint39Verification] PASS -- {label}"); }
        else { failed++; Debug.LogError($"[Sprint39Verification] FAIL -- {label}"); }
    }

    /// <summary>A claim this sprint retired, and why.</summary>
    private readonly struct Retired
    {
        public readonly string Phrase, Why;
        public Retired(string phrase, string why) { Phrase = phrase; Why = why; }
    }

    private static readonly Retired[] RetiredClaims =
    {
        new Retired("the cell survives",
            "The cytotoxic T cell's tower-picker blurb. The team corrected "
            + "this on 2026-10-25 and set ApoptoticKill=true: the CTL kills "
            + "the enterocyte, and the adaptive payoff is the tissue "
            + "RECOVERING, not the cell being spared (GAME_DESIGN.md:1051 "
            + "says so in as many words). The blurb was the last live "
            + "instance in the repo, and it sat at the point of purchase."),

        new Retired("damages the barrier",
            "The gamma-delta IL-15 row sold a drawback that no code "
            + "implements. ProgenitorUpgrades row 2 writes MaxActiveChildren "
            + "and nothing else; no path keys barrier damage, plaque charge "
            + "or segment health to a gamma-delta tower's level or child "
            + "count. The purchase is pure upside, and the warning was "
            + "steering players off it."),

        new Retired("two species at once",
            "Functional avidity maturation claimed one meeting could inform "
            + "two species. A resolved pairing credits exactly one: "
            + "LymphNode.ResolvePairs does knowledge.Add(p.Visitor.CargoClass, "
            + "...), singular, by construction. What r=3 really buys is that "
            + "one clone's barcode serves two species across DIFFERENT "
            + "meetings."),

        new Retired("block a virus at the door",
            "Sprint 40. The viral-entry shop row's mechanism line. No "
            + "evidence was found for interferon hardening the membrane "
            + "against rotavirus. The two defences that ARE evidenced -- "
            + "IFITM3 (Pang 2022) and CH25H/25HC (Civra 2018) -- both let "
            + "the virion in and then hold it in the late endosome. 'At the "
            + "door' is the wrong compartment, and it was the sentence a "
            + "student would carry away."),

        new Retired("less likely to get inside",
            "Sprint 40. The same row's effect line. Doubly wrong: the "
            + "mechanism is sequestration AFTER uptake, not exclusion, and "
            + "the multiplier's only read in the shipped build was the "
            + "intracellular-BACTERIUM entry roll, so the row did nothing "
            + "to viruses at all."),

        new Retired("floor 0.35",
            "A floor the player can never meet: AntibodySecretionIntervalSeconds "
            + "bottoms out at 1.1 - 0.25*2 = 0.6 at its cap of 2."),

        new Retired("LymphocyteLifespanSeconds 20 → −4/lvl, floor 6",
            "Same shape: 20 - 4*3 = 8 at the cap of 3, so the stated floor "
            + "of 6 is unreachable."),
    };

    [MenuItem("ImmunologyTD/Verify/Sprint 39 — the claims rows make about the code")]
    public static void RunAll()
    {
        passed = failed = 0;

        RunRowCountInvariant();
        RunFieldLabelsNameRealFields();
        RunRetiredClaimsAreGone();
        RunGlyphAuditCoversCardNames();
        RunCurriculumHasAnEnd();

        if (failed == 0)
            Debug.Log($"[Sprint39Verification] PASSED -- all {passed} checks passed.");
        else
            Debug.LogError($"[Sprint39Verification] FAILED -- {failed} of {passed + failed} checks failed.");
    }

    // ---- Part 1. Every catalog row has a counter to be stored in. ----
    private static void RunRowCountInvariant()
    {
        Debug.Log("[Sprint39Verification] --- Every row a tower shows can be bought ---");

        int worst = 0;
        string worstKind = "none";
        foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
        {
            int n = UpgradeAudit.RowCountFor(k);
            if (n > worst) { worst = n; worstKind = k.ToString(); }
            Check($"{k}: its {n} catalog row(s) fit in {BoneMarrowManager.UpgradeRowsPerTower} counters",
                  n <= BoneMarrowManager.UpgradeRowsPerTower);
        }

        // Stated separately so a failure says the actual number to raise it to.
        Check($"UpgradeRowsPerTower ({BoneMarrowManager.UpgradeRowsPerTower}) covers the "
              + $"deepest roster ({worstKind}, {worst} rows)",
              BoneMarrowManager.UpgradeRowsPerTower >= worst);

        // A tower with no rows ships an empty panel; Sprint 29 owns that, but
        // the opposite bound belongs next to it to make the pair legible.
        foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
            Check($"{k} has at least one row", UpgradeAudit.RowCountFor(k) > 0);
    }

    // ---- Part 2. A label that names a field must name a real one. ----
    private static void RunFieldLabelsNameRealFields()
    {
        Debug.Log("[Sprint39Verification] --- Field labels name fields that exist ---");

        // Only the tuning types a label is allowed to name. A label naming
        // anything else is almost certainly a typo or a stale rename.
        var known = new Dictionary<string, System.Type>
        {
            { "UnitLifecycleTuning", typeof(UnitLifecycleTuning) },
            { "AdaptiveUnitTuning", typeof(AdaptiveUnitTuning) },
        };

        // "UnitLifecycleTuning.KillLimit 5 → +2/lvl" -> type, field.
        // Labels with no Type.Field prefix (the helper-T clonal row, which
        // writes two fields across two types, and the plain "per-tower ..."
        // form) are skipped on purpose rather than forced into the pattern.
        var pattern = new Regex(@"^([A-Za-z]+)\.([A-Za-z0-9]+)");

        int checkedLabels = 0, skipped = 0;
        foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
        {
            foreach (var row in UpgradeAudit.RowsFor(k))
            {
                Check($"{k} / \"{row.Name}\" states what it writes",
                      !string.IsNullOrWhiteSpace(row.FieldLabel));
                if (string.IsNullOrWhiteSpace(row.FieldLabel)) continue;

                var m = pattern.Match(row.FieldLabel);
                if (!m.Success || !known.ContainsKey(m.Groups[1].Value)) { skipped++; continue; }

                string typeName = m.Groups[1].Value, fieldName = m.Groups[2].Value;
                var type = known[typeName];
                bool exists = type.GetField(fieldName) != null
                              || type.GetProperty(fieldName) != null;
                checkedLabels++;
                Check($"{k} / \"{row.Name}\": {typeName}.{fieldName} exists", exists);
            }
        }

        Check("the reflection check actually reached most labels",
              checkedLabels >= 15);
        Debug.Log($"[Sprint39Verification] {checkedLabels} labels reflected, {skipped} skipped (no Type.Field form).");
    }

    // ---- Part 3. The retired claims, absent from every surface. ----
    private static void RunRetiredClaimsAreGone()
    {
        Debug.Log("[Sprint39Verification] --- Retired claims stay retired ---");

        var all = new List<(string where, string text)>();
        foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
        {
            all.Add(($"PickerBlurb({k})", UpgradeAudit.PickerBlurb(k)));
            all.Add(($"LockedBlurb({k})", UpgradeAudit.LockedBlurb(k)));
            foreach (var row in UpgradeAudit.RowsFor(k))
            {
                all.Add(($"{k} row name", row.Name));
                all.Add(($"{k} row effect", row.Effect));
                all.Add(($"{k} row mechanism", row.Mechanism));
                all.Add(($"{k} row field label", row.FieldLabel));
            }
        }
        foreach (var row in UpgradeAudit.ShopRows())
        {
            all.Add(("shop name", row.Name));
            all.Add(("shop effect", row.Effect));
            all.Add(("shop mechanism", row.Mechanism));
        }

        foreach (var retired in RetiredClaims)
        {
            var hits = new List<string>();
            foreach (var (where, text) in all)
                if (!string.IsNullOrEmpty(text) && text.Contains(retired.Phrase))
                    hits.Add(where);

            if (hits.Count > 0)
                Debug.LogError($"[Sprint39Verification] \"{retired.Phrase}\" is back in: "
                               + $"{string.Join("; ", hits)}\n  WHY IT WAS RETIRED: {retired.Why}");
            Check($"retired claim is absent: \"{retired.Phrase}\"", hits.Count == 0);
        }

        // The neutrophil's stated base was 3 against a shipped 5. Assert the
        // correction rather than the error, so a revert fails loudly.
        var neutrophil = UpgradeAudit.RowsFor(UnitKind.Neutrophil);
        var speed = System.Array.Find(neutrophil, r => r.Name != null && r.Name.Contains("chemokinesis"));
        Check("the neutrophil speed row states its shipped base of 5, not 3",
              speed.FieldLabel != null && speed.FieldLabel.Contains("FineTilesPerTick 5"));
    }

    // ---- Part 4. The glyph audit now reads card names too. ----
    private static void RunGlyphAuditCoversCardNames()
    {
        Debug.Log("[Sprint39Verification] --- The glyph audit covers card names ---");

        var bad = UiTextAudit.FindUnrenderable();
        if (bad.Count > 0)
            foreach (var o in bad) Debug.LogError($"[Sprint39Verification] {o}");
        Check("every player-facing string renders in the shipped font", bad.Count == 0);

        // Prove the widened probe is really wired, not just declared: a clean
        // result from a probe that never ran is the bug this file is about.
        int shopNames = UpgradeAudit.ShopRows().Length;
        int tiles = 0;
        foreach (var (_, label) in UpgradeAudit.ShopTileLabels())
        {
            tiles++;
            Check("each shop tile label is non-empty", !string.IsNullOrEmpty(label));
        }
        Check("the shop exposes a tile label per row", tiles == shopNames && tiles > 0);

        // And that the guard still fails on something it should: a test that
        // only ever passes is not a test (Sprint 25's rule, kept).
        Check("the renderability guard still rejects an uncovered glyph",
              !UiTextAudit.IsRenderable("CD4 中"));
    }

    // ---- Part 5. The curriculum ends. ----
    private static void RunCurriculumHasAnEnd()
    {
        Debug.Log("[Sprint39Verification] --- The 40-round curriculum has an end ---");

        // Before Sprint 39 there was no win condition anywhere in the
        // project: clearing the last scripted round handed the player a buy
        // phase for round 41, with a tagline from RoundScript's procedural
        // tail. A teaching curriculum that silently becomes endless mode
        // never tells the student they finished it.
        Check("a terminal Victory phase exists",
              System.Enum.IsDefined(typeof(RoundPhase), "Victory"));
        Check("the scripted curriculum is 40 rounds", RoundScript.ScriptedRounds == 40);
        Check("every scripted round has a tagline to draw", AllRoundsHaveTaglines());
    }

    private static bool AllRoundsHaveTaglines()
    {
        for (int n = 1; n <= RoundScript.ScriptedRounds; n++)
            if (string.IsNullOrWhiteSpace(RoundScript.ForRound(n).Tagline)) return false;
        return true;
    }
}
