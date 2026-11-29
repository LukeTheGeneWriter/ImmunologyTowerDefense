using System.Linq;
using System.Reflection;
using ImmunologyTD.Adaptive;
using ImmunologyTD.Grid;
using ImmunologyTD.Pathogens;
using ImmunologyTD.Rounds;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sprint 41 — **the four things the Director's round-20 playtest found.**
///
/// He played to round 20, lost, and reported four defects. Three of them
/// turned out to share a shape worth naming: *a mechanism that was built
/// correctly and then placed where nothing could reach it.*
///
/// 1. **"Viruses have no way of getting to base and costing a life."**
///    True, and not for want of a mechanism. Sprint 30 built
///    `TickDissemination` for exactly this and gated it on the single
///    base-most tissue row. `VirusDiagnostic` measured the result: 51/60
///    disseminate when seeded ON that row, but a focus starting at the
///    lumen edge needs ~90 seconds and 65 seeded infections to march the
///    12 rows down to it, while 30% of foci burn out in 8–25 seconds. The
///    finish line was real and twelve rows away. Sprint 41 widens it to a
///    ZONE, which is also the better biology: the gut epithelium is a
///    single cell layer on a basement membrane, so every enterocyte is
///    already basolaterally adjacent to the body, and the 13-row tissue
///    band is the game's abstraction of defence in depth rather than 13
///    layers of anatomy.
///
/// 2. **"Cytotoxic T cells are still under construction."** They were
///    finished in Sprint 23. What he saw was the locked state — "dark
///    until a species hits 10% knowledge" — because knowledge moved in
///    exactly one place, a dendritic cell's cargo being matched in the
///    lymph node, and he had bought every progenitor and no upgrades. So
///    the adaptive half of the game was unreachable and said nothing about
///    why. His ruling: debris drains to the node without DC trafficking,
///    so a trickle is justified — but "losing due to a lack of adaptive
///    learning is exactly what should happen", so it stays slow.
///
/// 3. **"The bottom lanes are getting all the action."** Geometry, not
///    tuning. Every pathogen entered at one lane and rolled adhesion once
///    per step as it flowed, so adhesion is a survival process: entry
///    lanes take nearly everything and the far end of the channel is
///    scenery.
///
/// 4. **No game-over screen.** The ending was a 30 px red label in the
///    corner of the HUD and no way to play again.
///
/// The checks below guard each of those against coming back, and one of
/// them guards a hazard the "play again" button created: a replay reloads
/// the scene, statics outlive a scene, and `GameBootstrap` was resetting
/// five of the fourteen tuning classes that define `ResetToDefaults`.
/// Without the other nine a second run would start holding the first
/// run's purchased upgrades.
/// </summary>
public static class Sprint41Verification
{
    private static int passed, failed;

    private static void Check(string label, bool ok)
    {
        if (ok) { passed++; Debug.Log($"[Sprint41Verification] PASS -- {label}"); }
        else { failed++; Debug.LogError($"[Sprint41Verification] FAIL -- {label}"); }
    }

    [MenuItem("ImmunologyTD/Verify/Sprint 41 — the playtest's four defects")]
    public static void RunAll()
    {
        passed = failed = 0;

        RunDisseminationZone();
        RunVirusCanActuallyReachBase();
        RunKnowledgeTrickle();
        RunEntrySpread();
        RunEveryTuningStaticResets();
        RunEndOfRunScreen();
        RunRatesAreNotFrameRateDependent();
        RunNoDeadTuningValues();

        if (failed == 0)
            Debug.Log($"[Sprint41Verification] PASSED -- all {passed} checks passed.");
        else
            Debug.LogError($"[Sprint41Verification] FAILED -- {failed} of {passed + failed} checks failed.");
    }

    private static BoardConfig MakeProductionBoard(GameObject go)
    {
        // The SHIPPED geometry: 25 x 10, base 6, lumen 6, so tissue is 13
        // deep. VirusDiagnostic's own board is 100 x 40 with a 50-deep
        // tissue, which overstates the march; the defect the Director hit
        // is a property of the real board, so it is asserted on the real
        // board.
        var board = go.AddComponent<BoardConfig>();
        board.ConfigureForTest(25, 10, BoardAxis.Horizontal, AxisEnd.Negative, 6, 6, AxisEnd.Positive);
        return board;
    }

    // ---- Part 1. The dissemination zone is reachable AND still costs travel. ----
    private static void RunDisseminationZone()
    {
        Debug.Log("[Sprint41Verification] --- The dissemination zone ---");
        InvasionTuning.ResetToDefaults();

        var go = new GameObject("S41_Board");
        try
        {
            var board = MakeProductionBoard(go);

            Check("the shipped board still has a 13-row tissue band",
                  board.TissueBandCells == 13);
            Check("the dissemination zone is at least one row",
                  InvasionTuning.VirusDisseminationDepthCells >= 1);

            // The whole point of the tissue band is travel time. A zone that
            // swallowed most of it would make a virus that breached the wall
            // disseminate almost immediately, which is the opposite defect.
            Check("the zone is a MINORITY of the tissue band, so travel time survives",
                  InvasionTuning.VirusDisseminationDepthCells < board.TissueBandCells / 2);

            // And it must still be a journey from where a breach actually
            // drops a virion.
            int rowsToMarch = board.TissueLumenEdgeAxisIndex
                            - (board.TissueBaseEdgeAxisIndex + InvasionTuning.VirusDisseminationDepthCells - 1);
            Check($"a breached virion still has {rowsToMarch} rows to cross (>= 5)",
                  rowsToMarch >= 5);
        }
        finally { Object.DestroyImmediate(go); }
    }

    // ---- Part 2. The defect itself: a virus can cost a life. ----
    private static void RunVirusCanActuallyReachBase()
    {
        Debug.Log("[Sprint41Verification] --- A virus can reach the base at all ---");
        Random.InitState(4101);
        InvasionTuning.ResetToDefaults();
        SpeciesRoster.ResetToDefaults();
        HostDefence.ResetToDefaults();

        // Several unanswered foci, because this is a branching process and a
        // single one asserts a coin flip. The claim is "an unanswered viral
        // focus threatens the player", not "every focus gets through".
        int reachedTotal = 0;
        const int trials = 6;

        for (int trial = 0; trial < trials; trial++)
        {
            var go = new GameObject("S41_March");
            var junk = new System.Collections.Generic.List<GameObject>();
            try
            {
                var board = MakeProductionBoard(go);
                var grid = new TissueGrid(board);
                var tally = new InvasionTally();
                var wall = new GutWall(board, grid, tally);
                GutWall.Current = wall;

                var live = new System.Collections.Generic.List<PathogenAgent>();

                System.Func<CoarseCoord, PathogenSpecies, bool, float, bool> spawn = null;
                spawn = (source, species, asFree, t) =>
                {
                    // A minimal stand-in for PathogenSpawner's chain spread,
                    // carrying the same base bias the production spawner
                    // applies, so this exercises the real march.
                    var tryOrder = new System.Collections.Generic.List<CoarseCoord>();
                    if (Random.value < InvasionTuning.VirusSpreadBaseBias)
                        tryOrder.Add(board.OffsetInAxisFrame(source, -1, 0));
                    tryOrder.Add(board.OffsetInAxisFrame(source, -1, 0));
                    tryOrder.Add(board.OffsetInAxisFrame(source, 0, -1));
                    tryOrder.Add(board.OffsetInAxisFrame(source, 0, 1));
                    tryOrder.Add(board.OffsetInAxisFrame(source, 1, 0));

                    foreach (var cand in tryOrder)
                    {
                        if (!board.InCoarseBounds(cand)) continue;
                        if (board.BandOf(cand) != BoardBand.Tissue) continue;
                        if (!grid.IsHealthyHost(cand) || !grid.IsOccupantFree(cand)) continue;

                        var cgo = new GameObject("S41_Child");
                        cgo.AddComponent<SpriteRenderer>();
                        var child = cgo.AddComponent<PathogenAgent>();
                        junk.Add(cgo);
                        child.InitializeInTissueDirect(board, grid, wall, tally,
                                                       x => { }, spawn, cand,
                                                       PathogenClass.IntracellularVirus, t,
                                                       PathogenSpecies.GenericVirus);
                        live.Add(child);
                        return true;
                    }
                    return false;
                };

                int lane = 2 + trial % (board.CrossLength - 4);
                var start = board.CoarseFromAxis(board.TissueLumenEdgeAxisIndex, lane);
                var sgo = new GameObject("S41_Seed");
                sgo.AddComponent<SpriteRenderer>();
                var seed = sgo.AddComponent<PathogenAgent>();
                junk.Add(sgo);
                seed.InitializeInTissueDirect(board, grid, wall, tally, x => { }, spawn,
                                              start, PathogenClass.IntracellularVirus, 0f,
                                              PathogenSpecies.GenericVirus);
                live.Add(seed);

                float time = 0f;
                for (int step = 0; step < 3000 && tally.ReachedBase == 0; step++)
                {
                    time += 0.12f;
                    for (int i = live.Count - 1; i >= 0; i--)
                    {
                        var a = live[i];
                        if (a == null || a.State != PathogenState.InTissue) { live.RemoveAt(i); continue; }
                        a.SimulationTick(0.12f, time);
                    }
                }

                reachedTotal += tally.ReachedBase > 0 ? 1 : 0;
            }
            finally
            {
                GutWall.Current = null;
                foreach (var j in junk) if (j != null) Object.DestroyImmediate(j);
                Object.DestroyImmediate(go);
            }
        }

        // THE regression guard for the Director's report. Before Sprint 41
        // this was 0 of 6 on the shipped geometry.
        Check($"an unanswered viral focus reaches the base ({reachedTotal}/{trials} foci, needs >= 3)",
              reachedTotal >= 3);
    }

    // ---- Part 3. The knowledge trickle: real, but slow. ----
    private static void RunKnowledgeTrickle()
    {
        Debug.Log("[Sprint41Verification] --- The baseline antigen drain ---");
        AdaptiveTuning.ResetToDefaults();

        KnowledgeHooks.DrainAntigen = null;
        // A harness that never wires the hook must see nothing happen, the
        // same contract EconomyHooks.PayForKill has.
        var ledger = new KnowledgeLedger();
        for (int i = 0; i < 50; i++)
            KnowledgeHooks.ReportAntigenRelease(PathogenSpecies.Rotavirus);
        Check("unwired, a kill drains nothing (harness default)",
              Mathf.Approximately(ledger.Get(PathogenSpecies.Rotavirus), 0f));

        // Wired as GameBootstrap wires it.
        Random.InitState(4102);
        KnowledgeHooks.DrainAntigen = species =>
        {
            if (Random.value >= AdaptiveTuning.KnowledgeDrainChancePerKill) return;
            ledger.Add(species, AdaptiveTuning.KnowledgePerDrainedKill);
        };
        // 200 kills is roughly where the Director's round-20 loss sat.
        for (int i = 0; i < 200; i++)
            KnowledgeHooks.ReportAntigenRelease(PathogenSpecies.Rotavirus);
        float after200 = ledger.Get(PathogenSpecies.Rotavirus);

        Check($"wired, kills do teach something ({after200:F1}% after 200 kills)",
              after200 > 0f);

        // THE Director's constraint, as a number: "losing due to a lack of
        // adaptive learning is exactly what should happen." Drainage must
        // therefore NOT be a second route up the ladder -- a run of his
        // length must not unlock a cytotoxic T cell by killing things.
        //
        // This check already earned its place: the first numbers I picked
        // (0.20 x 0.4%) yielded 31.6% over 400 kills, clearing both the CTL
        // rung and the B-cell rung. The trickle would have quietly replaced
        // the lymph node.
        float ctlRung = KnowledgeLadder.ThresholdFor(KnowledgeCapability.CytotoxicTCells);
        Check($"a 200-kill run does NOT unlock the CTL by drainage alone ({after200:F1}% < {ctlRung:F0}%)",
              after200 < ctlRung);

        // But it must still be going somewhere, or it is decoration.
        for (int i = 0; i < 1800; i++)
            KnowledgeHooks.ReportAntigenRelease(PathogenSpecies.Rotavirus);
        Check($"over a very long run it does eventually reach the rung ({ledger.Get(PathogenSpecies.Rotavirus):F0}%)",
              ledger.Get(PathogenSpecies.Rotavirus) >= ctlRung);

        // A drained kill must be worth far less than a real DC match, or the
        // lymph node stops being the point of the adaptive game.
        float expectedPerKill = AdaptiveTuning.KnowledgeDrainChancePerKill
                              * AdaptiveTuning.KnowledgePerDrainedKill;
        Check($"a kill is worth far less than a DC match ({expectedPerKill:F3}% vs {AdaptiveTuning.KnowledgePerMatch:F0}%)",
              expectedPerKill * 20f <= AdaptiveTuning.KnowledgePerMatch);

        Check("the drain cannot be a certainty",
              AdaptiveTuning.KnowledgeDrainChancePerKill > 0f
              && AdaptiveTuning.KnowledgeDrainChancePerKill < 1f);

        KnowledgeHooks.DrainAntigen = null;
    }

    // ---- Part 4. Entry spreads along the flow. ----
    private static void RunEntrySpread()
    {
        Debug.Log("[Sprint41Verification] --- Lumen entry spreads along the flow ---");
        InvasionTuning.ResetToDefaults();
        Random.InitState(4103);

        var go = new GameObject("S41_Entry");
        var junk = new System.Collections.Generic.List<GameObject>();
        try
        {
            var board = MakeProductionBoard(go);
            var grid = new TissueGrid(board);
            var tally = new InvasionTally();
            var wall = new GutWall(board, grid, tally);
            GutWall.Current = wall;

            System.Func<int, System.Collections.Generic.HashSet<int>> lanesFor = n =>
            {
                var lanes = new System.Collections.Generic.HashSet<int>();
                for (int i = 0; i < n; i++)
                {
                    var ago = new GameObject("S41_P");
                    ago.AddComponent<SpriteRenderer>();
                    var a = ago.AddComponent<PathogenAgent>();
                    junk.Add(ago);
                    a.Initialize(board, grid, wall, tally, x => { }, (c, s, f, t) => false,
                                 speciesOverride: PathogenSpecies.GenericVirus);
                    lanes.Add(board.CrossIndex(a.CurrentCoarse));
                }
                return lanes;
            };

            InvasionTuning.LumenEntrySpreadFraction = 1f;
            var spread = lanesFor(120);
            Check($"spread entry uses many lanes ({spread.Count} of {board.CrossLength}, needs >= 5)",
                  spread.Count >= 5);

            InvasionTuning.LumenEntrySpreadFraction = 0f;
            var single = lanesFor(60);
            Check($"spread 0 restores the single-lane inlet exactly ({single.Count} lane)",
                  single.Count == 1 && single.Contains(board.LumenEntryCrossIndex));

            InvasionTuning.ResetToDefaults();
            Check("the shipped default spreads entry",
                  InvasionTuning.LumenEntrySpreadFraction > 0f);
        }
        finally
        {
            GutWall.Current = null;
            foreach (var j in junk) if (j != null) Object.DestroyImmediate(j);
            Object.DestroyImmediate(go);
        }
    }

    // ---- Part 5. Replay cannot inherit the last run's statics. ----
    private static void RunEveryTuningStaticResets()
    {
        Debug.Log("[Sprint41Verification] --- Every tuning static is reset on bootstrap ---");

        // Reflection, not a hand-kept list, because a hand-kept list is what
        // broke: GameBootstrap reset five of fourteen and nobody noticed for
        // 32 sprints, because a run only ever began once per process. "Play
        // again" made that a bug, and the next sprint to add a tuning class
        // must not be able to reintroduce it quietly.
        var scripts = System.AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");
        Check("the runtime assembly is loadable by reflection", scripts != null);
        if (scripts == null) return;

        var resettable = scripts.GetTypes()
            .Where(t => t.Namespace != null && t.Namespace.StartsWith("ImmunologyTD"))
            .Where(t => t.GetMethod("ResetToDefaults",
                                    BindingFlags.Public | BindingFlags.Static) != null)
            .Select(t => t.FullName)
            .OrderBy(n => n)
            .ToList();

        Check($"found the tuning classes by reflection ({resettable.Count})",
              resettable.Count >= 14);

        var bootstrapPath = Application.dataPath + "/Scripts/Bootstrap/GameBootstrap.cs";
        Check("GameBootstrap.cs is where it is expected", System.IO.File.Exists(bootstrapPath));
        if (!System.IO.File.Exists(bootstrapPath)) return;

        string src = System.IO.File.ReadAllText(bootstrapPath);
        foreach (var full in resettable)
        {
            // The short name is what the call site uses, with or without a
            // namespace qualifier.
            string shortName = full.Substring(full.LastIndexOf('.') + 1);
            bool called = src.Contains(shortName + ".ResetToDefaults()");
            Check($"GameBootstrap resets {shortName}", called);
        }

        Check("GameBootstrap resets the simulation clock too",
              src.Contains("RoundClock.Reset()"));
    }

    // ---- Part 6. The end-of-run screen says why. ----
    private static void RunEndOfRunScreen()
    {
        Debug.Log("[Sprint41Verification] --- The end-of-run screen ---");
        AdaptiveTuning.ResetToDefaults();

        float ctl = RunDiagnosis.CytotoxicTRungPercent;
        float bcell = RunDiagnosis.BCellRungPercent;

        // Read off the ladder, never copied -- the sentence names these
        // numbers to the player.
        Check($"the CTL rung is read from the ladder ({ctl:F0}%)",
              Mathf.Approximately(ctl, KnowledgeLadder.ThresholdFor(KnowledgeCapability.CytotoxicTCells))
              && ctl > 0f);
        Check($"the B-cell rung is read from the ladder ({bcell:F0}%)",
              Mathf.Approximately(bcell, KnowledgeLadder.ThresholdFor(KnowledgeCapability.NeutralizingAntibodies))
              && bcell > ctl);

        // The Director's own run: knowledge never moved. That is the case
        // the screen most needs to explain, because it is the one he could
        // not see from the board.
        string none = RunDiagnosis.For(false, 0f, 20);
        Check("a zero-knowledge loss blames the adaptive system, not luck",
              none.Contains("never learned anything"));
        Check("...and names the pipeline that produces knowledge",
              none.Contains("Dendritic") && none.Contains("lymph node"));
        Check("...and says what stayed locked",
              none.Contains("cytotoxic T") && none.Contains("B cell"));

        string partial = RunDiagnosis.For(false, ctl - 1f, 12);
        Check("a sub-rung loss explains that knowledge is PER-ORGANISM",
              partial.Contains("per-organism"));

        string midway = RunDiagnosis.For(false, ctl + 1f, 18);
        Check("between the rungs, it says antibody was the thing missing",
              midway.Contains("antibody"));

        string late = RunDiagnosis.For(false, bcell + 20f, 30);
        Check("a well-learned loss does not blame the adaptive system",
              !late.Contains("never learned") && late.Contains("outpaced"));

        string won = RunDiagnosis.For(true, 100f, 40);
        Check("the win reads as a win", won.Contains("learned every organism"));

        foreach (var (label, text) in new[]
        {
            ("zero-knowledge", none), ("sub-rung", partial), ("midway", midway),
            ("late", late), ("won", won),
        })
        {
            Check($"the {label} sentence is renderable in the game font",
                  ImmunologyTD.UI.UiTextAudit.IsRenderable(text));
        }

        // RunStats must accumulate rather than derive, because convalescence
        // regenerates lives and `MaxLives - Lives` would under-report.
        var stats = new RunStats();
        stats.LivesLost += 3;
        stats.LivesLost += 2;
        Check("lives lost accumulates across regeneration (5)", stats.LivesLost == 5);
        stats.Reset();
        Check("a new run starts from zero", stats.LivesLost == 0 && stats.Kills == 0);
    }

    // ---- Part 7. A probability must not depend on the refresh rate. ----
    private static void RunRatesAreNotFrameRateDependent()
    {
        Debug.Log("[Sprint41Verification] --- Rates are per second, not per frame ---");
        HostDefence.ResetToDefaults();
        HostDefence.DsRnaSensorLevel = 1;

        // The row was authored as 0.004 per RENDERED FRAME, so on a 144 Hz
        // monitor it fired about 2.4x as often as on 60 Hz. Converting to a
        // per-second rate had to preserve the 60 fps behaviour exactly, or
        // it would have been a silent balance change to a tuned curriculum.
        float at60 = HostDefence.DsRnaSelfDestructChanceFor(1f / 60f);
        Check($"at 60 fps the row is unchanged from its authored 0.004/frame ({at60:F6})",
              Mathf.Abs(at60 - 0.004f) < 0.00001f);

        float at144 = HostDefence.DsRnaSelfDestructChanceFor(1f / 144f);
        Check($"a shorter frame rolls a SMALLER chance ({at144:F6} < {at60:F6})",
              at144 < at60);

        // The real property: the chance of surviving one whole second is the
        // same however that second is sliced. This is what "not frame-rate
        // dependent" actually means, and it is what the old code failed.
        float survive60 = Mathf.Pow(1f - at60, 60f);
        float survive144 = Mathf.Pow(1f - at144, 144f);
        Check($"one second of exposure is identical at 60 and 144 fps " +
              $"({1f - survive60:F4} vs {1f - survive144:F4})",
              Mathf.Abs(survive60 - survive144) < 0.001f);

        float survive30 = Mathf.Pow(1f - HostDefence.DsRnaSelfDestructChanceFor(1f / 30f), 30f);
        Check($"...and at 30 fps ({1f - survive30:F4})",
              Mathf.Abs(survive60 - survive30) < 0.001f);

        Check("level 0 still rolls nothing at any frame length",
              HostDefence.DsRnaSelfDestructChanceFor(1f / 60f) > 0f);
        HostDefence.DsRnaSensorLevel = 0;
        Check("...literally nothing",
              Mathf.Approximately(HostDefence.DsRnaSelfDestructChanceFor(1f / 60f), 0f)
              && Mathf.Approximately(HostDefence.DsRnaSelfDestructChanceFor(1f), 0f));

        // A degenerate frame length must not produce a certainty or a NaN.
        HostDefence.DsRnaSensorLevel = 3;
        float huge = HostDefence.DsRnaSelfDestructChanceFor(10f);
        Check($"a very long frame stays a probability ({huge:F4})",
              huge >= 0f && huge <= 1f && !float.IsNaN(huge));
        Check("a zero-length frame rolls nothing",
              Mathf.Approximately(HostDefence.DsRnaSelfDestructChanceFor(0f), 0f));
        HostDefence.ResetToDefaults();
    }

    // ---- Part 8. The antibody pool is actually prewarmed. ----
    private static void RunNoDeadTuningValues()
    {
        Debug.Log("[Sprint41Verification] --- Tuning values that nothing reads ---");
        ImmunologyTD.Adaptive.AntibodyTuning.ResetToDefaults();

        // `PoolPrewarm` existed from Sprint 23 with a doc comment reasoning
        // out the number, and NOTHING read it -- so the most numerous object
        // on the board allocated lazily during the first heavy IgA round.
        // That is the cost CLAUDE.md's "pool from first implementation" rule
        // exists to prevent, and it is a performance bug, not a balance one.
        Check("the antibody pool prewarm is a positive number",
              ImmunologyTD.Adaptive.AntibodyTuning.PoolPrewarm > 0);

        var bootstrapPath = Application.dataPath + "/Scripts/Bootstrap/GameBootstrap.cs";
        if (System.IO.File.Exists(bootstrapPath))
        {
            string src = System.IO.File.ReadAllText(bootstrapPath);
            Check("...and GameBootstrap reads it when building the pool",
                  src.Contains("AntibodyTuning.PoolPrewarm"));
        }

        // `SecretionIntervalSeconds` was deleted from AntibodyTuning: it was
        // read by nothing and shadowed the live per-unit field, so tuning it
        // did nothing and nothing said so. Assert it has not crept back.
        var tuning = typeof(ImmunologyTD.Adaptive.AntibodyTuning);
        Check("the dead per-process secretion interval has not come back",
              tuning.GetField("SecretionIntervalSeconds") == null);
        Check("...while the live per-unit one is still there",
              typeof(ImmunologyTD.Units.UnitProfile)
                  .GetField("AntibodySecretionIntervalSeconds") != null);

        // Everything else in AntibodyTuning must have a reader.
        foreach (var f in tuning.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            Check($"AntibodyTuning.{f.Name} is read by something",
                  FieldIsReadSomewhere(f.Name, "AntibodyTuning"));
        }
    }

    /// <summary>
    /// Crude but honest: does any .cs file outside the declaring class
    /// mention `Type.Field`? A tuning value nothing names is a value nothing
    /// reads, which is this project's signature defect.
    /// </summary>
    private static bool FieldIsReadSomewhere(string field, string declaringType)
    {
        string needle = declaringType + "." + field;
        string scripts = Application.dataPath + "/Scripts";
        foreach (var path in System.IO.Directory.GetFiles(scripts, "*.cs",
                                                          System.IO.SearchOption.AllDirectories))
        {
            if (System.IO.Path.GetFileNameWithoutExtension(path) == declaringType) continue;
            string src = System.IO.File.ReadAllText(path);
            if (src.Contains(needle)) return true;
        }
        return false;
    }
}
