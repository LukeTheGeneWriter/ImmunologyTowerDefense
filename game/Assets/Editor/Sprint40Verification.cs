using ImmunologyTD.Economy;
using ImmunologyTD.Grid;
using ImmunologyTD.UI;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 40 — **viral cell entry, done properly.**
///
/// The Director asked for a real pass on viral entry, and set the bar
/// himself: a CCR5Δ32-style mutation "is not exactly a structural
/// upgrade, more of a quirk" — he wanted defences the arms race actually
/// built. That bar did two useful things.
///
/// **It killed the previous research pass's own recommendation.** The
/// standing spec (`docs/research/upgrades_shop.md` §2.2.2) called
/// secretor status the "much bigger lever", on genuinely spectacular
/// human numbers — all 155 GII.4 norovirus cases in a US surveillance
/// cohort were secretors. But a non-secretor is a *broken FUT2 gene*:
/// the defence is the absence of a structure, which is the same category
/// the Director had just ruled out, and a germline null allele is not
/// something a player can buy mid-run. **A tower-defence shop can only
/// sell an inducible response.** That one design constraint is what
/// selected the mechanism, and it is worth keeping.
///
/// What survived the bar, for *this game's only virus*:
///
///  - **IFITM3** — interferon-induced, sits on the late endosome, delays
///    rotavirus escape from it; the IFITM family grew by lineage-specific
///    duplication under positive selection in primates, and at least one
///    coronavirus has counter-evolved to use IFITM2/3 as an entry factor.
///    Arms race in both directions, documented.
///  - **CH25H → 25-hydroxycholesterol** — interferon-induced, soluble,
///    paracrine, blocks rotavirus's final penetration step by jamming
///    cholesterol recycling so virions stay sequestered in the vesicle.
///
/// Both land in the same compartment, and neither is a wall at the
/// membrane. So the row stopped being "harden the cell so the virion
/// bounces off" — which nothing supported — and became the **endosome
/// trap**: it gets in, and it does not get out.
///
/// Three things this asserts, each guarding a defect that was live:
///
/// 1. **The multiplier is read by the virus paths.** Its single read in
///    the shipped build was the intracellular-BACTERIUM entry roll, so
///    the row buffed the wrong organism while the shop sold it as an
///    antiviral (BACKLOG rows 1 and 11, open for ten sprints).
/// 2. **It never reaches zero.** Both papers report delay and reduction.
///    A trap at 0 would be a cure, and the old 0.18/level hit 0 at level
///    6 — so levels 6 and up cost 184 ATP and bought nothing, with the
///    tile still reading "Click to buy".
/// 3. **The floor and the till's cap agree.** They live in different
///    files on purpose (`ShopTuning` must not depend on the grid), which
///    is exactly the shape that drifts silently.
/// </summary>
public static class Sprint40Verification
{
    private static int passed, failed;

    private static void Check(string label, bool ok)
    {
        if (ok) { passed++; Debug.Log($"[Sprint40Verification] PASS -- {label}"); }
        else { failed++; Debug.LogError($"[Sprint40Verification] FAIL -- {label}"); }
    }

    [MenuItem("ImmunologyTD/Verify/Sprint 40 — viral entry is the endosome trap")]
    public static void RunAll()
    {
        passed = failed = 0;

        RunTrapCurve();
        RunCapAndFloorAgree();
        RunTillRefusesAMaxedRow();
        RunCopyMatchesTheMechanism();

        if (failed == 0)
            Debug.Log($"[Sprint40Verification] PASSED -- all {passed} checks passed.");
        else
            Debug.LogError($"[Sprint40Verification] FAILED -- {failed} of {passed + failed} checks failed.");
    }

    // ---- Part 1. The curve. ----
    private static void RunTrapCurve()
    {
        Debug.Log("[Sprint40Verification] --- The endosome trap's curve ---");
        HostDefence.ResetToDefaults();

        Check("unbought, the trap changes nothing",
              Mathf.Approximately(HostDefence.VirusEscapeMultiplier, 1f));

        HostDefence.EndosomeTrapLevel = 1;
        float one = HostDefence.VirusEscapeMultiplier;
        HostDefence.EndosomeTrapLevel = 3;
        float three = HostDefence.VirusEscapeMultiplier;
        Check("each level traps more", one < 1f && three < one);

        // The biology: IFITM3 DELAYS rotavirus escape (Pang 2022,
        // 10.3390/v14112407) and 25HC inhibits penetration at a
        // low-micromolar IC50 (Civra 2018, 10.1016/j.redox.2018.09.003).
        // Neither abolishes infection, so neither may the row -- at any
        // level a player could reach or any level a future tuning pass
        // might type in.
        HostDefence.EndosomeTrapLevel = 50;
        float absurd = HostDefence.VirusEscapeMultiplier;
        Check("the trap never becomes a cure, however many levels",
              absurd >= HostDefence.EndosomeTrapFloor - 1e-5f && absurd > 0f);

        HostDefence.EndosomeTrapLevel = -3;
        Check("a negative level cannot buff the virus",
              Mathf.Approximately(HostDefence.VirusEscapeMultiplier, 1f));

        HostDefence.ResetToDefaults();
    }

    // ---- Part 2. Two files, one number. ----
    private static void RunCapAndFloorAgree()
    {
        Debug.Log("[Sprint40Verification] --- The cap sits exactly where the floor bites ---");
        HostDefence.ResetToDefaults();
        ShopTuning.ResetToDefaults();

        int cap = ShopTuning.MaxLevelFor(ShopItem.HostReducedViralEntry);
        Check("the endosome trap is the one capped shop row", cap > 0);

        // At the cap, the player has bought everything the mechanic can
        // give: one more level would not move the multiplier.
        HostDefence.EndosomeTrapLevel = cap - 1;
        float belowCap = HostDefence.VirusEscapeMultiplier;
        HostDefence.EndosomeTrapLevel = cap;
        float atCap = HostDefence.VirusEscapeMultiplier;
        HostDefence.EndosomeTrapLevel = cap + 1;
        float pastCap = HostDefence.VirusEscapeMultiplier;
        Check("the cap is not short -- the last level still buys something",
              atCap < belowCap && atCap < 1f);
        Check("the cap is not long -- a level past it would buy nothing",
              Mathf.Approximately(atCap, pastCap));

        // And no other row gained a cap, so nothing the Director has tuned
        // changed behaviour.
        int capped = 0;
        foreach (ShopItem it in System.Enum.GetValues(typeof(ShopItem)))
            if (ShopTuning.MaxLevelFor(it) > 0) capped++;
        Check("exactly one shop row is capped", capped == 1);

        HostDefence.ResetToDefaults();
    }

    // ---- Part 3. The till. ----
    private static void RunTillRefusesAMaxedRow()
    {
        Debug.Log("[Sprint40Verification] --- A maxed row cannot take ATP ---");
        ShopTuning.ResetToDefaults();

        var shop = new ShopLedger();
        var wallet = new AtpWallet(100000);

        int cap = ShopTuning.MaxLevelFor(ShopItem.HostReducedViralEntry);
        for (int i = 0; i < cap; i++)
            Check($"level {i + 1} of the trap is for sale",
                  shop.TryBuy(ShopItem.HostReducedViralEntry, wallet));

        Check("the trap reports itself maxed at the cap",
              shop.IsMaxed(ShopItem.HostReducedViralEntry)
              && shop.LevelOf(ShopItem.HostReducedViralEntry) == cap);

        // The defect this guards: the shipped build quoted 184 ATP for a
        // level that could not change the multiplier, and took it.
        int before = wallet.Balance;
        Check("buying past the cap is refused",
              !shop.TryBuy(ShopItem.HostReducedViralEntry, wallet));
        Check("...and spends nothing", wallet.Balance == before);
        Check("...and does not raise the level",
              shop.LevelOf(ShopItem.HostReducedViralEntry) == cap);
        Check("CanBuy agrees with TryBuy",
              !shop.CanBuy(ShopItem.HostReducedViralEntry, wallet));

        // An uncapped row is untouched by any of this.
        Check("an uncapped row is never maxed", !shop.IsMaxed(ShopItem.Crypt));
        Check("...and is still buyable", shop.TryBuy(ShopItem.Crypt, wallet));
    }

    // ---- Part 4. The words. ----
    private static void RunCopyMatchesTheMechanism()
    {
        Debug.Log("[Sprint40Verification] --- The row says what the code does ---");

        var rows = UpgradeAudit.ShopRows();
        var trap = System.Array.Find(rows, r => r.Name != null && r.Name.Contains("Endosome"));

        Check("the reworked row is present and findable by name",
              !string.IsNullOrEmpty(trap.Name));
        if (string.IsNullOrEmpty(trap.Name)) return;

        string effect = trap.Effect ?? "";
        string why = trap.Mechanism ?? "";

        // The teaching point is the compartment. A student who reads this
        // row should come away knowing the virion got IN and then could not
        // get out -- which is also the only reading the code supports,
        // since the uptake roll still happens and this scales the escape.
        Check("the effect says the virion still gets taken in",
              effect.Contains("taken into"));
        Check("the effect says it stays stuck rather than being kept out",
              effect.Contains("stuck"));
        Check("the effect does not promise immunity",
              !effect.Contains("never gets in") && !effect.Contains("cannot get in"));

        // Both halves of the evidence are named, because each alone is
        // weaker than the pair: IFITM3's human effect sizes are odds ratios
        // of 1.7-2.7 and it is virus-specific, while 25HC is the half with
        // direct rotavirus mechanism and a measured IC50.
        Check("the mechanism names IFITM3", why.Contains("IFITM3"));
        Check("the mechanism names 25-hydroxycholesterol",
              why.Contains("25-hydroxycholesterol"));
        Check("the mechanism names the vesicle, not the membrane",
              why.Contains("vesicle"));

        // Sprint 39's lesson: a string nobody can render is a string nobody
        // read. Both new strings go through the glyph audit.
        Check("the row's effect is renderable", UiTextAudit.IsRenderable(effect));
        Check("the row's mechanism is renderable", UiTextAudit.IsRenderable(why));
        Check("the row's tile label is renderable",
              UiTextAudit.IsRenderable(trap.Name));

        // The old sprite stacked a red block sign over the virion -- the
        // picture of a defence that keeps it out. Sprint 40 drops it. This
        // cannot be asserted from a string, so it is only recorded here:
        // the icon is HostCell + ring + virion INSIDE the ring.
    }
}
