using System.Collections.Generic;
using ImmunologyTD.Adaptive;
using ImmunologyTD.Bootstrap;
using ImmunologyTD.Grid;
using ImmunologyTD.Pathogens;
using ImmunologyTD.Rounds;
using ImmunologyTD.UI;
using ImmunologyTD.Units;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 36 — **the game explains itself, and what it says is true.**
///
/// The Director played Sprint 35 and asked for four things: a pathogen
/// PROFILE where the repeated knowledge ladder was, a profile that closes
/// when you click somewhere else, board labels that stop drawing over the
/// menus, and the MECHANISM behind an upgrade written under it — with a
/// dendritic-cell upgrade (fascin-bundled dendrites) as the worked example.
///
/// ## What this harness can and cannot say
///
/// Same limit as Sprint 35, stated again because it is the one that
/// matters: **batchmode runs no layout pass.** Everything below is about
/// the tree and the model — what an element says, whether anything hides
/// it, what order the layers are in, how many T cells a dendritic cell
/// holds. Whether the profile is legible, whether the mechanism line reads
/// as a different kind of sentence from the effect above it, whether a tag
/// really is underneath a panel on screen: an eye on a build.
///
/// And one limit that is new. **Nothing here can check that a profile is
/// TRUE.** The checks prove every species has a strategy, that its answers
/// stay hidden until earned and that none of it is unrenderable; they
/// cannot prove "γδ T cells hold back the crowd" describes the code. That
/// was established by reading the code (the audit recorded in
/// docs/TEACHING_CONTENT.md) and it will rot the moment a mechanic changes
/// underneath a sentence. The audit found seven places where text already
/// in the game said something the code did not do.
/// </summary>
public static class Sprint36Verification
{
    private static int checks;
    private static int failures;

    [MenuItem("ImmunologyTD/Verify/Sprint 36 -- the game explains itself")]
    public static void RunAll()
    {
        checks = 0; failures = 0;
        Random.InitState(3601);

        Debug.Log("[Sprint36Verification] === The game explains itself ===");

        RunEveryPathogenHasAProfile();
        RunTheProfileUnlocksAsYouLearn();
        RunTheProfileClosesWhenYouClickAway();
        RunLabelsSitUnderTheMenus();
        RunEveryUpgradeSaysWhy();
        RunTheMechanismReachesTheScreen();
        RunADendriticCellHoldsSeveralTCells();
        RunFascinIsTheThirdDcRow();
        RunDaughtersKeepTheirSpecies();
        RunTheLadderIsHonestAboutWhoItWorksOn();

        if (failures > 0)
            Debug.LogError($"[Sprint36Verification] FAILED -- {failures} of {checks} checks failed.");
        else
            Debug.Log($"[Sprint36Verification] OK -- {checks} checks passed.");
    }

    private static void Check(string label, bool ok)
    {
        checks++;
        if (ok) Debug.Log($"[Sprint36Verification] PASS -- {label}");
        else { failures++; Debug.LogError($"[Sprint36Verification] FAIL -- {label}"); }
    }

    // ================================================================
    // 1. The content exists, for every species, in a shape the profile
    //    can show.
    // ================================================================
    private static void RunEveryPathogenHasAProfile()
    {
        Debug.Log("[Sprint36Verification] --- Every pathogen has a profile ---");
        SpeciesRoster.ResetToDefaults();

        foreach (PathogenSpecies sp in System.Enum.GetValues(typeof(PathogenSpecies)))
        {
            var p = SpeciesRoster.Get(sp);
            string n = p.DisplayName;
            Check($"{n}: says what kind of thing it is", !string.IsNullOrEmpty(p.Kind));
            Check($"{n}: has a strategy long enough to be one ({p.Strategy?.Length ?? 0} chars)",
                  p.Strategy != null && p.Strategy.Length >= 80);
            Check($"{n}: and short enough to read mid-round (<= 300)",
                  p.Strategy != null && p.Strategy.Length <= 300);
            int c = p.Counters?.Length ?? 0;
            Check($"{n}: has 1..{SpeciesRoster.MaxCounters} answers ({c})",
                  c >= 1 && c <= SpeciesRoster.MaxCounters);
            Check($"{n}: still has the thing that will not work", !string.IsNullOrEmpty(p.Warning));

            bool ascending = true, distinct = true, sayable = true;
            var titles = new HashSet<string>();
            for (int i = 0; i < c; i++)
            {
                if (i > 0 && p.Counters[i].RevealPercent <= p.Counters[i - 1].RevealPercent) ascending = false;
                if (!titles.Add(p.Counters[i].Title)) distinct = false;
                if (string.IsNullOrEmpty(p.Counters[i].Title) || string.IsNullOrEmpty(p.Counters[i].Why)
                    || p.Counters[i].Title == p.Counters[i].Why) sayable = false;
            }
            Check($"{n}: its answers are revealed one after another, not together", ascending);
            Check($"{n}: no answer is listed twice", distinct);
            Check($"{n}: every answer has a name and a reason", sayable);

            // The answers are EARNED. If the strategy or the warning named
            // one, the first sighting would hand over what knowledge is
            // supposed to buy.
            bool leaked = false;
            for (int i = 0; i < c; i++)
                if (p.Strategy.Contains(p.Counters[i].Title) || p.Warning.Contains(p.Counters[i].Title)) leaked = true;
            Check($"{n}: neither the strategy nor the warning gives an answer away", !leaked);

            Check($"{n}: nothing known, nothing revealed", SpeciesRoster.CountersRevealedAt(sp, 0f) == 0);
            Check($"{n}: one teaching meeting reveals the first answer",
                  SpeciesRoster.CountersRevealedAt(sp, AdaptiveTuning.KnowledgePerMatch) == 1);
            Check($"{n}: everything is revealed well before the ladder is finished",
                  SpeciesRoster.CountersRevealedAt(sp, 50f) == c);
        }

        var bad = UiTextAudit.FindUnrenderable();
        foreach (var o in bad) Debug.LogError($"[Sprint36Verification] unrenderable -- {o}");
        Check($"the shipped font can draw every character of all of it ({bad.Count} offenders)", bad.Count == 0);
    }

    // ================================================================
    // 2. The profile, on the live tree.
    // ================================================================
    private static void RunTheProfileUnlocksAsYouLearn()
    {
        Debug.Log("[Sprint36Verification] --- The profile unlocks as you learn ---");
        SpeciesRoster.ResetToDefaults();
        AdaptiveTuning.ResetToDefaults();

        using (var b = new Booted())
        {
            var sp = PathogenSpecies.VibrioCholerae;
            var info = SpeciesRoster.Get(sp);
            var ledger = KnowledgeLicence.Ledger;
            Check("the booted game exposes its knowledge ledger", ledger != null);
            if (ledger == null) return;

            Check("no profile is open at boot", !b.Ui.KnowledgeProfileOpen);
            Check("and the profile panel is not displayed", !UiProbe.IsDisplayed(UiNames.Profile));

            // -- never met --
            SpeciesSightings.ResetForNewRun();
            b.Ui.KnowledgeOpenProfile(sp);
            b.Ui.RefreshViews();
            Check("opening a card shows the profile", UiProbe.IsDisplayed(UiNames.Profile));
            Check($"titled with the organism (\"{UiProbe.TextOf(UiNames.ProfileTitle)}\")",
                  UiProbe.TextOf(UiNames.ProfileTitle) == info.DisplayName);
            Check("a pathogen never met says so", UiProbe.IsDisplayed(UiNames.ProfileUnmet));
            Check("and shows no strategy", !UiProbe.IsDisplayed(UiNames.ProfileStrategy));
            Check("and no answers", !UiProbe.IsDisplayed(UiNames.ProfileCounter(0)));

            // -- met, nothing learned --
            SpeciesSightings.Record(sp);
            b.Ui.RefreshViews();
            Check("once it has arrived, the 'not met' line goes", !UiProbe.IsDisplayed(UiNames.ProfileUnmet));
            Check("the strategy is displayed", UiProbe.IsDisplayed(UiNames.ProfileStrategy));
            Check("and is the roster's strategy, word for word",
                  UiProbe.TextOf(UiNames.ProfileStrategy) == info.Strategy);
            Check("the warning is displayed, word for word",
                  UiProbe.IsDisplayed(UiNames.ProfileWarning)
                  && UiProbe.TextOf(UiNames.ProfileWarning) == info.Warning);
            Check($"the subtitle says what it is (\"{UiProbe.TextOf(UiNames.ProfileKind)}\")",
                  UiProbe.TextOf(UiNames.ProfileKind).StartsWith(info.Kind));

            string tree = Subtree(UiNames.Profile);
            bool anyShown = false;
            // By its REASON: a title can legitimately also be on screen as
            // a rung chip ("Secretory IgA" is both an answer and a rung).
            foreach (var c in info.Counters) if (tree.Contains(c.Why)) anyShown = true;
            Check("with nothing learned, NO answer is anywhere in the profile", !anyShown);
            Check("but the rows are there, saying an answer exists",
                  UiProbe.IsDisplayed(UiNames.ProfileCounter(0)) && tree.Contains("Not learned yet"));

            // -- one teaching meeting --
            ledger.Add(sp, AdaptiveTuning.KnowledgePerMatch);
            b.Ui.RefreshViews();
            tree = Subtree(UiNames.Profile);
            Check($"one match ({AdaptiveTuning.KnowledgePerMatch}%) reveals the first answer (\"{info.Counters[0].Title}\")",
                  tree.Contains(info.Counters[0].Title) && tree.Contains(info.Counters[0].Why));
            Check("and not the second", !tree.Contains(info.Counters[1].Why));
            Check("the subtitle follows the number",
                  UiProbe.TextOf(UiNames.ProfileKind).Contains(Mathf.FloorToInt(ledger.Get(sp)) + "%"));

            // -- everything --
            ledger.Add(sp, 45f);
            b.Ui.RefreshViews();
            tree = Subtree(UiNames.Profile);
            bool all = true;
            foreach (var c in info.Counters) if (!tree.Contains(c.Why)) all = false;
            Check($"at {ledger.Get(sp)}% every answer is shown", all);
            Check("and nothing still says 'Not learned yet'", !tree.Contains("Not learned yet"));

            // -- knowledge falls: what was read stays read --
            ledger.Add(sp, -ledger.Get(sp));
            b.Ui.RefreshViews();
            tree = Subtree(UiNames.Profile);
            all = true;
            foreach (var c in info.Counters) if (!tree.Contains(c.Why)) all = false;
            Check("losing knowledge does not un-teach the player what they have already read", all);

            // -- another species is another profile --
            var other = PathogenSpecies.Rotavirus;
            SpeciesSightings.Record(other);
            b.Ui.KnowledgeOpenProfile(other);
            b.Ui.RefreshViews();
            Check("opening another card switches the profile, it does not stack one",
                  UiProbe.Count(UiNames.Profile) == 1
                  && UiProbe.TextOf(UiNames.ProfileTitle) == SpeciesRoster.NameOf(other));
            Check("and it shows that organism's strategy, not the last one's",
                  UiProbe.TextOf(UiNames.ProfileStrategy) == SpeciesRoster.Get(other).Strategy);
            Check("with its own answers still to earn",
                  Subtree(UiNames.Profile).Contains("Not learned yet"));

            // The complaint this sprint answers: every card opened the same
            // table. Six cards must now say six different things.
            var seen = new HashSet<string>();
            foreach (PathogenSpecies s in System.Enum.GetValues(typeof(PathogenSpecies)))
            {
                SpeciesSightings.Record(s);
                b.Ui.KnowledgeOpenProfile(s);
                b.Ui.RefreshViews();
                seen.Add(UiProbe.TextOf(UiNames.ProfileStrategy));
            }
            Check($"six cards open six different profiles ({seen.Count})", seen.Count == SpeciesRoster.Count);
        }
        SpeciesSightings.ResetForNewRun();
    }

    private static void RunTheProfileClosesWhenYouClickAway()
    {
        Debug.Log("[Sprint36Verification] --- It goes away when you click somewhere else ---");

        // The decision, as a truth table. The pointer and the layout that
        // feed it are not reachable headlessly; the rule is.
        Check("a press on the board closes an open profile",
              UiController.ProfileClosesOnPress(true, overRibbon: false, overProfile: false));
        Check("a press inside the profile does not",
              !UiController.ProfileClosesOnPress(true, overRibbon: false, overProfile: true));
        Check("a press on the ribbon does not (it may be a click on ANOTHER card, or a drag)",
              !UiController.ProfileClosesOnPress(true, overRibbon: true, overProfile: false));
        Check("and with nothing open there is nothing to close",
              !UiController.ProfileClosesOnPress(false, overRibbon: false, overProfile: false));

        using (var b = new Booted())
        {
            b.Ui.KnowledgeOpenProfile(PathogenSpecies.GenericVirus);
            b.Ui.RefreshViews();
            Check("a profile is open", b.Ui.KnowledgeProfileOpen && UiProbe.IsDisplayed(UiNames.Profile));
            b.Ui.KnowledgeCloseProfile();
            b.Ui.RefreshViews();
            Check("closing it takes it off the screen",
                  !b.Ui.KnowledgeProfileOpen && !UiProbe.IsDisplayed(UiNames.Profile));
            Check($"and the reason is the panel itself (\"{UiProbe.HiddenBecause(UiNames.Profile)}\")",
                  UiProbe.HiddenBecause(UiNames.Profile) != null);
        }
    }

    // ================================================================
    // 3. Board tags sit under everything the player can open.
    // ================================================================
    private static void RunLabelsSitUnderTheMenus()
    {
        Debug.Log("[Sprint36Verification] --- Labels sit under the menus ---");

        using (var b = new Booted())
        {
            var root = UiProbe.Root;
            var labels = UiProbe.Find(UiNames.LabelLayer);
            var floats = UiProbe.Find(UiNames.FloatLayer);
            Check("there is a layer for board-anchored tags", labels != null);
            Check("and a layer for floating panels", floats != null);
            if (labels == null || floats == null || root == null) return;

            // UI Toolkit paints children in order, so "underneath" is
            // "earlier". Being the FIRST dock is the whole claim: nothing
            // the player opens can be behind it.
            Check($"the tag layer is the first thing painted (index {root.IndexOf(labels)})",
                  root.IndexOf(labels) == 0);
            Check("so it is under the floating panels", root.IndexOf(labels) < root.IndexOf(floats));

            var knowledge = UiProbe.Find(UiNames.KnowledgeCard);
            var hud = UiProbe.Find(UiNames.HudCard);
            Check("and under the knowledge ribbon and its profile",
                  knowledge != null && root.IndexOf(labels) < root.IndexOf(TopLevelAncestor(root, knowledge)));
            Check("and under the HUD",
                  hud != null && root.IndexOf(labels) < root.IndexOf(TopLevelAncestor(root, hud)));

            Check($"the organ tags and the marrow price chip are in it ({labels.childCount} elements)",
                  labels.childCount >= 2);

            // The fault was that these were added to the float layer. The
            // float layer must now hold only things that are meant to be
            // on top: no bare tag text among its direct children.
            bool tagInFloat = false;
            for (int i = 0; i < floats.childCount; i++)
            {
                var child = floats[i];
                if (ContainsLabelText(child, "LYMPH NODE") || ContainsLabelText(child, "BONE MARROW"))
                    tagInFloat = true;
            }
            Check("no organ tag is left in the floating layer", !tagInFloat);
            Check("and the tags are where they belong",
                  ContainsLabelText(labels, "LYMPH NODE") || ContainsLabelText(labels, "BONE MARROW")
                  || labels.childCount >= 2);
        }
    }

    // ================================================================
    // 4. Every upgrade says why it works.
    // ================================================================
    private static void RunEveryUpgradeSaysWhy()
    {
        Debug.Log("[Sprint36Verification] --- Every upgrade says why ---");

        int rows = 0;
        var seen = new HashSet<string>();
        bool unique = true;
        foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
        {
            foreach (var r in UpgradeAudit.RowsFor(k))
            {
                rows++;
                bool has = !string.IsNullOrEmpty(r.Mechanism);
                if (!has) Check($"{k} / {r.Name}: has a mechanism", false);
                else
                {
                    if (r.Mechanism == r.Effect) Check($"{k} / {r.Name}: the mechanism is not the effect repeated", false);
                    if (r.Mechanism.Length > 190) Check($"{k} / {r.Name}: the mechanism fits ({r.Mechanism.Length} chars)", false);
                    if (!seen.Add(r.Mechanism)) unique = false;
                }
            }
        }
        Check($"all {rows} tower upgrades carry a mechanism", rows >= 24 && seen.Count == rows);
        Check("and no two upgrades share one", unique);

        var shop = UpgradeAudit.ShopRows();
        int shopWith = 0;
        foreach (var r in shop) if (!string.IsNullOrEmpty(r.Mechanism) && r.Mechanism != r.Effect) shopWith++;
        Check($"all {shop.Length} body-shop rows carry one too ({shopWith})", shop.Length > 0 && shopWith == shop.Length);
    }

    private static void RunTheMechanismReachesTheScreen()
    {
        Debug.Log("[Sprint36Verification] --- The mechanism reaches the screen ---");
        AdaptiveTuning.ResetToDefaults();

        // Sprint 33's lesson: a string that is returned is not a string
        // that is displayed. Place a tower, select it, read the panel.
        using (var b = new Booted())
        {
            var marrow = Object.FindFirstObjectByType<BoneMarrowManager>();
            Check("the booted game has a bone marrow", marrow != null);
            if (marrow == null) return;

            Check("with nothing selected there is no mechanism line on screen",
                  !UiProbe.IsDisplayed(UiNames.UpgradeMechanism));

            marrow.PlaceTower(0, UnitKind.DendriticCell);
            marrow.SelectSlot(0);
            b.Ui.RefreshViews();
            b.Ui.RefreshPanels();

            var rows = UpgradeAudit.RowsFor(UnitKind.DendriticCell);
            Check($"selecting a dendritic-cell niche shows one mechanism per upgrade ({UiProbe.Count(UiNames.UpgradeMechanism)} of {rows.Length})",
                  UiProbe.Count(UiNames.UpgradeMechanism) == rows.Length);
            Check("and they are displayed, not merely built", UiProbe.IsDisplayed(UiNames.UpgradeMechanism));

            string tree = Subtree(UiNames.FloatLayer);
            bool allThere = true;
            foreach (var r in rows) if (!tree.Contains(r.Mechanism)) allThere = false;
            Check("every one of them is the catalog's sentence, word for word", allThere);
            Check("including the Director's fascin line",
                  tree.Contains("Fascin bundles actin filaments"));

            marrow.ClearSelection();
            b.Ui.RefreshPanels();
            Check("deselecting takes them off the screen again", !UiProbe.IsDisplayed(UiNames.UpgradeMechanism));
        }
    }

    // ================================================================
    // 5. Fascin: a dendritic cell docks with several T cells at once.
    // ================================================================

    private sealed class FakeVisitor : INodeVisitor
    {
        public FineCoord NodePos { get; set; }
        public int Cargo { get; set; }
        public PathogenSpecies CargoClass { get; set; }
        public bool HasCargo => Left > 0;
        public bool Frozen { get; set; }
        public int Capacity = 1, Left = 4, Resolved, Taught, PeakHeld;
        public void OnPairingResolved(bool taught) { Left--; Resolved++; if (taught) Taught++; }
        public int MaxConcurrentPairings => Mathf.Min(Capacity, Mathf.Max(1, Left));
    }

    private sealed class NodeRig : System.IDisposable
    {
        public readonly KnowledgeLedger Ledger = new KnowledgeLedger();
        public readonly LymphNode Node;
        public readonly FakeVisitor Visitor = new FakeVisitor();
        private readonly List<GameObject> junk = new List<GameObject>();

        public NodeRig(PathogenSpecies species, int residents, int capacity, int presentations)
        {
            Node = new LymphNode(Ledger, new Rect(-3f, -3f, 6f, 6f));
            var centre = new FineCoord(Node.NodeBoard.FineColumns / 2, Node.NodeBoard.FineRows / 2);
            Visitor.NodePos = centre;
            Visitor.Cargo = Antigen.ForSpecies(species);
            Visitor.CargoClass = species;
            Visitor.Capacity = capacity;
            Visitor.Left = presentations;
            Node.Admit(Visitor);
            for (int i = 0; i < residents; i++)
            {
                var go = new GameObject("S36_Lymphocyte");
                go.AddComponent<SpriteRenderer>();
                var l = go.AddComponent<Lymphocyte>();
                // Every resident carries the matching tag and starts in
                // reach, so the only thing that limits a docking is the
                // visitor's own capacity -- the variable under test.
                l.Initialize(Node, Antigen.ForSpecies(species), centre, 0f, null);
                Node.RegisterResident(l);
                junk.Add(go);
            }
        }

        /// <summary>Steps the node until the visitor has spent its cargo.
        /// Returns the simulated seconds that took.</summary>
        public float RunUntilSpent(float dt = 0.25f, float limit = 120f)
        {
            float t = 0f;
            while (Visitor.HasCargo && t < limit)
            {
                Node.Step(t);
                Visitor.PeakHeld = Mathf.Max(Visitor.PeakHeld, Node.ActivePairsOf(Visitor));
                t += dt;
            }
            return t;
        }

        public void Dispose()
        {
            foreach (var go in junk) if (go != null) Object.DestroyImmediate(go);
        }
    }

    private static void RunADendriticCellHoldsSeveralTCells()
    {
        Debug.Log("[Sprint36Verification] --- A dendritic cell holds several T cells ---");
        AdaptiveTuning.ResetToDefaults();
        AdaptiveTuning.LymphocyteLifespanSeconds = 100000f;   // nobody ages out mid-test
        var sp = PathogenSpecies.GenericVirus;

        // -- the old rule is the capacity-1 case, unchanged --
        using (var rig = new NodeRig(sp, residents: 6, capacity: 1, presentations: 4))
        {
            rig.Node.Step(0f);
            Check($"without the upgrade a DC docks with exactly one T cell, however many are in reach ({rig.Node.ActivePairsOf(rig.Visitor)})",
                  rig.Node.ActivePairsOf(rig.Visitor) == 1);
            Check("and is held still while it does", rig.Visitor.Frozen);
        }

        // -- three docks --
        using (var rig = new NodeRig(sp, residents: 6, capacity: 3, presentations: 4))
        {
            rig.Node.Step(0f);
            Check($"with two levels of fascin it docks with three at once ({rig.Node.ActivePairsOf(rig.Visitor)})",
                  rig.Node.ActivePairsOf(rig.Visitor) == 3);
            int frozenResidents = 0;
            foreach (var r in rig.Node.Residents) if (r.Frozen) frozenResidents++;
            Check($"and exactly three T cells are held with it ({frozenResidents})", frozenResidents == 3);

            // Step past one pairing window: all three resolve together.
            rig.Node.Step(AdaptiveTuning.PairingSeconds + 0.01f);
            Check($"all three resolve in ONE pairing window ({rig.Visitor.Resolved})", rig.Visitor.Resolved == 3);
            Check($"each spent a presentation (4 -> {rig.Visitor.Left})", rig.Visitor.Left == 1);
            Check($"each matching tag taught ({rig.Visitor.Taught})", rig.Visitor.Taught == 3);
            Check("with one presentation left it re-docks with ONE, not three",
                  rig.Node.ActivePairsOf(rig.Visitor) == 1);
        }

        // -- never more dockings than presentations --
        using (var rig = new NodeRig(sp, residents: 6, capacity: 3, presentations: 2))
        {
            rig.Node.Step(0f);
            Check($"a cell with two presentations left docks with two, not three ({rig.Node.ActivePairsOf(rig.Visitor)})",
                  rig.Node.ActivePairsOf(rig.Visitor) == 2);
            rig.Node.Step(AdaptiveTuning.PairingSeconds + 0.01f);
            Check($"so its cargo cannot go below zero ({rig.Visitor.Left})", rig.Visitor.Left == 0);
            Check("and a spent cell is released, not left frozen", !rig.Visitor.Frozen);
        }

        // -- not enough T cells: the dendrites are not the limit --
        using (var rig = new NodeRig(sp, residents: 2, capacity: 3, presentations: 4))
        {
            rig.Node.Step(0f);
            Check($"three docks and two T cells in reach makes two dockings ({rig.Node.ActivePairsOf(rig.Visitor)})",
                  rig.Node.ActivePairsOf(rig.Visitor) == 2);
        }

        // -- one of several partners leaves: the cell stays held by the rest --
        using (var rig = new NodeRig(sp, residents: 6, capacity: 3, presentations: 4))
        {
            rig.Node.Step(0f);
            Lymphocyte docked = null;
            foreach (var r in rig.Node.Residents) if (r.Frozen) { docked = r; break; }
            rig.Node.UnregisterResident(docked);
            Check($"losing one of three partners leaves it docked with two ({rig.Node.ActivePairsOf(rig.Visitor)})",
                  rig.Node.ActivePairsOf(rig.Visitor) == 2);
            Check("and still held", rig.Visitor.Frozen);
        }

        // -- the point of it: the same teaching, sooner --
        float slow, fast, knownSlow, knownFast;
        int peakSlow, peakFast;
        using (var rig = new NodeRig(sp, residents: 8, capacity: 1, presentations: 4))
        {
            slow = rig.RunUntilSpent(); knownSlow = rig.Ledger.Get(sp); peakSlow = rig.Visitor.PeakHeld;
        }
        using (var rig = new NodeRig(sp, residents: 8, capacity: 3, presentations: 4))
        {
            fast = rig.RunUntilSpent(); knownFast = rig.Ledger.Get(sp); peakFast = rig.Visitor.PeakHeld;
        }
        Check($"one dock spends a cargo of four in four pairing windows ({slow:F2}s >= {4 * AdaptiveTuning.PairingSeconds:F1}s)",
              slow >= 4 * AdaptiveTuning.PairingSeconds - 0.01f);
        Check($"three docks spend the same cargo in under half the time ({fast:F2}s vs {slow:F2}s)",
              fast < slow * 0.6f);
        Check($"it never held more than its capacity (peak {peakSlow} and {peakFast})",
              peakSlow == 1 && peakFast == 3);
        Check($"and taught exactly as much -- the upgrade buys time, not knowledge ({knownFast:F1} vs {knownSlow:F1})",
              Mathf.Approximately(knownFast, knownSlow) && knownFast > 0f);

        AdaptiveTuning.ResetToDefaults();
    }

    private static void RunFascinIsTheThirdDcRow()
    {
        Debug.Log("[Sprint36Verification] --- Fascin is the row, and the row is wired ---");
        AdaptiveTuning.ResetToDefaults();

        var rows = UpgradeAudit.RowsFor(UnitKind.DendriticCell);
        Check($"the dendritic cell still has three upgrades ({rows.Length})", rows.Length == 3);
        Check($"the third is fascin (\"{rows[2].Name}\")", rows[2].Name.Contains("Fascin"));
        bool oldGone = true;
        foreach (var r in rows) if (r.Name.Contains("proteolysis")) oldGone = false;
        Check("and the row it replaced is gone, not hidden", oldGone);

        Check("a tower with no upgrades docks with one T cell", AdaptiveUnitTuning.DcConcurrentDocks(null) == 1
              && AdaptiveUnitTuning.DcConcurrentDocks(new AdaptiveUnitTuning()) == 1);

        // Through the real purchase path, not by writing the field.
        using (var b = new Booted())
        {
            var marrow = Object.FindFirstObjectByType<BoneMarrowManager>();
            if (marrow == null) { Check("the booted game has a bone marrow", false); return; }
            marrow.PlaceTower(0, UnitKind.DendriticCell);
            marrow.PlaceTower(1, UnitKind.DendriticCell);
            var t0 = marrow.GetAdaptiveTuning(0);
            var t1 = marrow.GetAdaptiveTuning(1);
            Check("a placed DC niche has an upgrade layer", t0 != null && t1 != null);
            if (t0 == null || t1 == null) return;

            int bought = 0;
            for (int i = 0; i < 5; i++)
                if (marrow.UpgradeTower(0, 2, 0, rows[2].Cap)) bought++;
            Check($"the row can be bought up to its cap and no further ({bought} of cap {rows[2].Cap})",
                  bought == rows[2].Cap);
            Check($"buying it raises THAT niche's docks to {1 + rows[2].Cap} ({AdaptiveUnitTuning.DcConcurrentDocks(t0)})",
                  AdaptiveUnitTuning.DcConcurrentDocks(t0) == 1 + rows[2].Cap);
            Check($"and not the niche beside it ({AdaptiveUnitTuning.DcConcurrentDocks(t1)})",
                  AdaptiveUnitTuning.DcConcurrentDocks(t1) == 1);
            Check("the row it replaced no longer writes anything", Mathf.Approximately(t0.DcDebrisBiteReduction, 0f));
        }
    }

    // ================================================================
    // 6. The bug the profile audit found: a named organism's daughters
    //    were born generic.
    // ================================================================
    private static void RunDaughtersKeepTheirSpecies()
    {
        Debug.Log("[Sprint36Verification] --- Daughters keep their species ---");
        SpeciesRoster.ResetToDefaults();

        // The fix is one argument at one call site, and the call site is a
        // private method of a spawner that needs a whole live board to
        // run. This pins WHY passing only the class was a bug, and that
        // the call site no longer does -- a source check, which is weak,
        // and is said to be weak in the sprint notes. The real test is a
        // cholera round on a build.
        Check("a bare class resolves to the generic species",
              SpeciesRoster.GenericFor(PathogenClass.LargeBacterium) == PathogenSpecies.GenericLargeBacterium
              && SpeciesRoster.ClassOf(PathogenSpecies.VibrioCholerae) == PathogenClass.LargeBacterium);

        string src = System.IO.File.ReadAllText("Assets/Scripts/Pathogens/PathogenSpawner.cs");
        Check("and the wall-division call site passes the parent's species",
              src.Contains("classOverride: parent.Class, speciesOverride: parent.Species"));
    }

    private static void RunTheLadderIsHonestAboutWhoItWorksOn()
    {
        Debug.Log("[Sprint36Verification] --- The ladder is honest about who it works on ---");
        SpeciesRoster.ResetToDefaults();

        using (var b = new Booted())
        {
            // No large bacterium ever infects a cell, so the two rungs
            // that act on an infected cell are inert against all three --
            // not only the one that carried the NeverEntersCells flag.
            foreach (var sp in new[] { PathogenSpecies.GenericLargeBacterium,
                                       PathogenSpecies.VibrioCholerae,
                                       PathogenSpecies.AttachingEffacingEcoli })
            {
                SpeciesSightings.Record(sp);
                b.Ui.KnowledgeOpenProfile(sp);
                b.Ui.RefreshViews();
                int inert = CountOccurrences(Subtree(UiNames.Profile), "NO EFFECT HERE")
                          + CountOccurrences(Subtree(UiNames.Profile), "no effect here");
                Check($"{SpeciesRoster.NameOf(sp)}: both infected-cell rungs are marked as having no effect ({inert})",
                      inert == 2);
            }
            foreach (var sp in new[] { PathogenSpecies.GenericVirus, PathogenSpecies.Rotavirus,
                                       PathogenSpecies.GenericIntracellularBacterium })
            {
                SpeciesSightings.Record(sp);
                b.Ui.KnowledgeOpenProfile(sp);
                b.Ui.RefreshViews();
                string tree = Subtree(UiNames.Profile);
                int inert = CountOccurrences(tree, "NO EFFECT HERE") + CountOccurrences(tree, "no effect here");
                Check($"{SpeciesRoster.NameOf(sp)}: every rung applies ({inert} marked inert)", inert == 0);
            }

            string all = UiProbe.Dump(24);
            Check("the neutralising-antibody rung no longer claims an adhesion effect the code does not have",
                  !all.Contains("sticks to the gut wall less"));
        }
        SpeciesSightings.ResetForNewRun();
    }

    // ================================================================
    // Helpers
    // ================================================================

    private static int CountOccurrences(string haystack, string needle)
    {
        int n = 0, i = 0;
        while ((i = haystack.IndexOf(needle, i, System.StringComparison.Ordinal)) >= 0) { n++; i += needle.Length; }
        return n;
    }

    /// <summary>All the text under a named element that the player would
    /// actually be shown: hidden branches are skipped, because "the answer
    /// is in the tree but not displayed" is exactly the state a locked
    /// profile line must be in.</summary>
    private static string Subtree(string name)
    {
        var sb = new System.Text.StringBuilder();
        var e = UiProbe.Find(name);
        if (e != null) Collect(e, sb);
        return sb.ToString();
    }

    private static void Collect(UnityEngine.UIElements.VisualElement e, System.Text.StringBuilder sb)
    {
        if (e.style.display == UnityEngine.UIElements.DisplayStyle.None) return;
        if (e is UnityEngine.UIElements.TextElement t && !string.IsNullOrEmpty(t.text)) sb.Append(t.text).Append('\n');
        for (int i = 0; i < e.childCount; i++) Collect(e[i], sb);
    }

    private static bool ContainsLabelText(UnityEngine.UIElements.VisualElement e, string text)
    {
        if (e is UnityEngine.UIElements.TextElement t && t.text != null
            && t.text.ToUpperInvariant().Contains(text)) return true;
        for (int i = 0; i < e.childCount; i++) if (ContainsLabelText(e[i], text)) return true;
        return false;
    }

    private static UnityEngine.UIElements.VisualElement TopLevelAncestor(
        UnityEngine.UIElements.VisualElement root, UnityEngine.UIElements.VisualElement e)
    {
        while (e != null && e.parent != root) e = e.parent;
        return e;
    }

    /// <summary>Boots the real game and takes ALL of it down again -- see
    /// Sprint35Verification.Booted for why "all" matters.</summary>
    private sealed class Booted : System.IDisposable
    {
        public readonly UiController Ui;
        private readonly HashSet<GameObject> before = new HashSet<GameObject>();

        public Booted()
        {
            UiProbe.Clear();
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
                if (go.transform.parent == null) before.Add(go);

            var host = new GameObject("S36Bootstrap");
            host.AddComponent<BoardConfig>();
            var boot = host.AddComponent<GameBootstrap>();
            typeof(GameBootstrap)
                .GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.Invoke(boot, null);
            Ui = Object.FindFirstObjectByType<UiController>();
            if (Ui != null && UiProbe.Root == null)
                Debug.LogError("[Sprint36Verification] FAIL -- the UiController found is not the one just booted.");
            Ui?.RefreshViews();
        }

        public void Dispose()
        {
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
                if (go != null && go.transform.parent == null && !before.Contains(go))
                    Object.DestroyImmediate(go);
            UiProbe.Clear();
        }
    }
}
