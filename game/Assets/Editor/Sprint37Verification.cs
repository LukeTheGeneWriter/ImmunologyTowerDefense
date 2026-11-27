using System.Collections.Generic;
using ImmunologyTD.Pathogens;
using ImmunologyTD.UI;
using ImmunologyTD.Units;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 37 — **a retired claim must not come back.**
///
/// Sprint 36 wrote ~40 sentences of teaching copy and shipped them
/// unverified, because the literature pass it dispatched was stopped by a
/// safety filter. Sprint 37 ran that pass: five parallel sweeps over
/// PubMed and Consensus, 41 claims, **9 of them wrong**. The verdicts and
/// citations are in docs/LITERATURE_PASS.md.
///
/// ## What this harness is for, and what it cannot do
///
/// **It cannot check that a sentence is true.** Nothing in this project
/// can; that is what the literature pass was for, and it is a thing
/// people do, not a thing a harness does. Sprint 36's own notes say so.
///
/// What a harness *can* do is make a correction durable. Every one of the
/// nine errors below was a sentence somebody wrote in good faith, and the
/// cheapest way for one to return is for a later sprint to rephrase a row
/// and reach for the same wrong fact — "the cell's own bleach" is a
/// lovely phrase and it will suggest itself again. So this file is a
/// **blocklist of retired claims**: a phrase that was checked and found
/// false, asserted absent from every teaching surface at once.
///
/// This is the first harness in the project that asserts on the *content*
/// of a claim rather than the existence of a value. It is still not a
/// truth check — it only remembers nine specific falsehoods — but it is
/// the shape such a check has to take, and it closes the gap that let the
/// Sprint 36 audit find seven false claims behind thirty green harnesses.
///
/// **If you are retiring a claim of your own:** add the phrase here with
/// the reason, and put the evidence in LITERATURE_PASS.md. If you are
/// deliberately bringing one back because the literature moved, delete
/// its entry here and say why in the doc — do not soften the match so it
/// passes, which is the standing project rule about harness checks that
/// own a decision.
/// </summary>
public static class Sprint37Verification
{
    private static int passed, failed;

    private static void Check(string label, bool ok)
    {
        if (ok) { passed++; Debug.Log($"[Sprint37Verification] PASS -- {label}"); }
        else { failed++; Debug.LogError($"[Sprint37Verification] FAIL -- {label}"); }
    }

    /// <summary>A claim the literature pass retired, and why.</summary>
    private readonly struct Retired
    {
        public readonly string Phrase, Why;
        public Retired(string phrase, string why) { Phrase = phrase; Why = why; }
    }

    private static readonly Retired[] RetiredClaims =
    {
        // 1. The worst one: mouse physiology written as human.
        new Retired("iNOS",
            "Human macrophages do not run the high-output iNOS/NO pathway "
            + "(<0.1 umol NO/10^6 cells/24h after IFN-g, LPS, GM-CSF, TNF or "
            + "bacteria; no tetrahydrobiopterin synthesis). NOS2 induction is "
            + "not conserved mouse-to-human. Name nitric oxide only with the "
            + "species contrast attached."),

        // 2. Failed replication, conceded by the originating lab.
        new Retired("Eosinophil-supported",
            "The 2014 eosinophil/IgA-plasma-cell result failed to replicate "
            + "under littermate controls, and the originating lab's follow-up "
            + "attributed the phenotype to microbiota drift in knockout "
            + "colonies. A region-specific eosinophil->APRIL role survives in "
            + "human ileum; the flat claim does not."),

        // 3. Not the correlate of protection.
        new Retired("blunts its toxin",
            "Anti-toxin responses are explicitly NOT a correlate of "
            + "protection for cholera. Protection tracks antibody against the "
            + "O-polysaccharide-coated outer membrane."),

        // 4a. Rotavirus-infected enterocytes do die by themselves.
        new Retired("never burns out by itself",
            "Rotavirus-infected enterocytes die by apoptosis plus accelerated "
            + "turnover and shedding. Say what is true of the BUILD -- it will "
            + "not stop shedding in time -- not that the cell is immortal."),

        // 4b. CD8 T cells are not the clearance mechanism.
        new Retired("Something has to end it",
            "b2m-knockout and anti-CD8-depleted mice cleared primary "
            + "rotavirus; CD4 alone resolved it in SCID mice; B cells/IgA were "
            + "required against reinfection. CD8 is not THE mechanism."),

        // 5a. The absolute is false.
        new Retired("does not occur in a healthy cell",
            "Healthy cells carry long endogenous dsRNA: mitochondrial dsRNA "
            + "from bidirectional mtDNA transcription, and Alu inverted "
            + "repeats that ADAR1 editing exists to mask from MDA5."),

        // 5b. The sensors were the wrong way round.
        new Retired("no healthy cell contains",
            "Same absolute, in the rotavirus profile's wording."),

        // 6. MerTK binds the bridge, not the signal.
        new Retired("MerTK grip it",
            "MerTK binds the vitamin-K-dependent bridging ligands Gas6 and "
            + "Protein S, whose Gla domain binds phosphatidylserine. The "
            + "direct PS receptors are TIM-4, BAI1 and Stabilin-2."),

        // 7. Wrong cell entirely.
        new Retired("own bleach",
            "Bleach is hypochlorous acid, made by MYELOPEROXIDASE, which is a "
            + "neutrophil enzyme that mature macrophages largely lose on "
            + "differentiation. Superoxide is not bleach."),

        // 8. A CD8 fact on a helper-T row.
        new Retired("IL-7 and IL-15",
            "Memory-phenotype CD4 homeostasis is independent of IL-7, IL-15 "
            + "and IL-4. The IL-7+IL-15 pair is the CD8 memory story."),

        // 9. The wrong fate for ubiquitinated pMHC-II.
        new Retired("tags MHC II for recycling",
            "MARCH1 ubiquitination targets internalised pMHC-II for LYSOSOMAL "
            + "DEGRADATION; it does not change endocytosis kinetics, it "
            + "changes survival. ~10h immature -> >100h after maturation."),

        // Absolutes the pass softened. Each was defensible-sounding and
        // each overstated what the literature supports.
        new Retired("and nowhere else",
            "Synaptic confinement is strong but not absolute: sustained "
            + "engagement restores secretion at distal non-polarised sites, "
            + "and T cells kill bystanders paracrinely via TNF and IFN-g."),

        new Retired("cannot reach the membrane beneath",
            "The glycocalyx is probabilistic: Muc17-knockout mice translocate "
            + "bacteria, and reduced MUC17 in non-inflamed Crohn's ileum "
            + "permits recurrent bacterial contact with enterocytes."),

        new Retired("Only that dimer fits",
            "pIgR also transports tetrameric and pentameric IgA and "
            + "pentameric IgM. The requirement is J-chain-linked POLYMERIC "
            + "Ig, not the dimer specifically."),

        new Retired("M cells have no brush border",
            "M cells have a reduced glycocalyx, an irregular brush border and "
            + "blunted microvilli -- not an absent one."),

        new Retired("sticks to any surface that lacks",
            "Backwards as well as absolute. C3 deposits on nearby surfaces "
            + "INCLUDING host cells; host regulators (factor H, CD46, CD55, "
            + "CR1, factor I) shut down the amplification afterwards. Many "
            + "pathogens evade marking by hijacking those same regulators."),
    };

    /// <summary>
    /// Every player-facing teaching sentence in the game, in one list, so
    /// a retired phrase is asserted absent from all of them at once rather
    /// than from whichever surface the author happened to remember.
    /// </summary>
    private static List<(string where, string text)> AllTeachingText()
    {
        var all = new List<(string, string)>();

        foreach (UnitKind kind in System.Enum.GetValues(typeof(UnitKind)))
        {
            var rows = UpgradeAudit.RowsFor(kind);
            if (rows == null) continue;
            foreach (var r in rows)
            {
                all.Add(($"{kind} row \"{r.Name}\" (name)", r.Name));
                all.Add(($"{kind} row \"{r.Name}\" (effect)", r.Effect));
                all.Add(($"{kind} row \"{r.Name}\" (mechanism)", r.Mechanism));
            }
        }

        foreach (var r in UpgradeAudit.ShopRows())
        {
            all.Add(($"shop row \"{r.Name}\" (name)", r.Name));
            all.Add(($"shop row \"{r.Name}\" (effect)", r.Effect));
            all.Add(($"shop row \"{r.Name}\" (mechanism)", r.Mechanism));
        }

        for (int s = 0; s < SpeciesRoster.Count; s++)
        {
            var species = (PathogenSpecies)s;
            var p = SpeciesRoster.Get(species);
            all.Add(($"{species} strategy", p.Strategy));
            all.Add(($"{species} warning", p.Warning));
            all.Add(($"{species} kind", p.Kind));
            if (p.Counters != null)
                for (int i = 0; i < p.Counters.Length; i++)
                {
                    all.Add(($"{species} counter {i} title", p.Counters[i].Title));
                    all.Add(($"{species} counter {i} why", p.Counters[i].Why));
                }
        }

        return all;
    }

    [MenuItem("ImmunologyTD/Verify/Sprint 37 — retired claims stay retired")]
    public static void RunAll()
    {
        passed = failed = 0;

        // ---- Part 1. Not one retired claim is anywhere in the game. ----
        var all = AllTeachingText();
        Check($"there is teaching text to check ({all.Count} strings)", all.Count > 100);

        foreach (var retired in RetiredClaims)
        {
            var hits = new List<string>();
            foreach (var (where, text) in all)
            {
                if (string.IsNullOrEmpty(text)) continue;
                if (text.Contains(retired.Phrase)) hits.Add(where);
            }

            bool clean = hits.Count == 0;
            if (!clean)
                Debug.LogError($"[Sprint37Verification] retired claim \"{retired.Phrase}\" "
                               + $"is back in: {string.Join("; ", hits)}\n  WHY IT WAS RETIRED: {retired.Why}");
            Check($"retired claim is absent: \"{retired.Phrase}\"", clean);
        }

        // ---- Part 2. The three renamed things carry their new names. ----
        // Not a style check: in each case the OLD NAME was the false part,
        // so the name is the correction and a revert would be a regression.
        var nk = UpgradeAudit.RowsFor(UnitKind.NaturalKiller);
        Check("the NK interferon-rate row is named for IL-12 and IL-18, which drive IFN-g",
              nk.Length > 0 && System.Array.Exists(nk, r => r.Name.Contains("IL-12") && r.Name.Contains("IL-18")));
        Check("no NK row still sells IL-15 as the source of interferon",
              !System.Array.Exists(nk, r => r.Name.Contains("IL-15")));

        var plasma = UpgradeAudit.RowsFor(UnitKind.PlasmaCell);
        // Sprint 38 narrowed this. It used to also assert the replacement
        // name contained "Stromal". That half owned no decision -- it
        // pinned one wording -- and the Sprint 38 pass found "Stromal"
        // itself was wrong (the gut source is epithelial). The decision
        // this check owns is that no cell type the evidence cannot carry
        // appears in the name; Sprint38Verification owns the new name.
        Check("the plasma-cell niche row names no cell type the evidence cannot carry",
              plasma.Length > 0
              && !System.Array.Exists(plasma, r => r.Name.Contains("Eosinophil")));

        // ---- Part 3. Where a number replaced a vague word, it is there. ----
        // The pMHC-II row's own code comment carried "10h -> >100h" while
        // the player-facing copy said "days". The numbers are the teaching.
        var dc = UpgradeAudit.RowsFor(UnitKind.DendriticCell);
        var pmhc = System.Array.Find(dc, r => r.Name.Contains("pMHC-II"));
        Check("the pMHC-II row states the measured display lifetime, not \"days\"",
              pmhc.Mechanism != null && pmhc.Mechanism.Contains("hundred") && !pmhc.Mechanism.Contains("for days"));

        var helper = UpgradeAudit.RowsFor(UnitKind.HelperT);
        var memory = System.Array.Find(helper, r => r.Name.Contains("Memory"));
        Check("the memory row states the measured attrition",
              memory.Mechanism != null && memory.Mechanism.Contains("95%"));

        // ---- Part 4. Rotavirus teaches the virus's counter-move. ----
        // The dsRNA answer was a defence NSP1 is built to silence. Saying
        // so is better teaching than dropping the gate -- but only if the
        // sentence actually says it.
        var rota = SpeciesRoster.Get(PathogenSpecies.Rotavirus);
        bool saysAntagonism = false;
        if (rota.Counters != null)
            foreach (var c in rota.Counters)
                if (c.Why != null && c.Why.Contains("silence")) saysAntagonism = true;
        Check("rotavirus's dsRNA answer admits the virus fights back against it", saysAntagonism);

        // ---- Part 5. The corrections did not break the shape rules. ----
        // Sprint 36 set 190 chars for a mechanism line, and every rewrite
        // this sprint is longer than what it replaced.
        int tooLong = 0, unrenderable = 0;
        foreach (var (where, text) in all)
        {
            if (string.IsNullOrEmpty(text)) continue;
            if (!UiTextAudit.IsRenderable(text))
            {
                unrenderable++;
                Debug.LogError($"[Sprint37Verification] unrenderable glyph in {where}: {text}");
            }
        }
        foreach (UnitKind kind in System.Enum.GetValues(typeof(UnitKind)))
        {
            var rows = UpgradeAudit.RowsFor(kind);
            if (rows == null) continue;
            foreach (var r in rows)
                if (r.Mechanism != null && r.Mechanism.Length > 190)
                {
                    tooLong++;
                    Debug.LogError($"[Sprint37Verification] {kind} / {r.Name}: mechanism is {r.Mechanism.Length} chars");
                }
        }
        Check("every corrected mechanism still fits 190 characters", tooLong == 0);
        Check("every corrected sentence renders in the game's font", unrenderable == 0);

        if (failed == 0)
            Debug.Log($"[Sprint37Verification] PASSED -- all {passed} checks passed.");
        else
            Debug.LogError($"[Sprint37Verification] FAILED -- {failed} of {passed + failed} checks failed.");
    }
}
