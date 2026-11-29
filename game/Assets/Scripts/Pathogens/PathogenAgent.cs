using UnityEngine;
using ImmunologyTD.Grid;
using ImmunologyTD.Rendering;
using ImmunologyTD.Units;

namespace ImmunologyTD.Pathogens
{
    /// <summary>
    /// Where a pathogen is in GAME_DESIGN.md section 1b's invasion loop.
    ///
    /// **Sprint 4 replaced the old `{ Transiting, Adhered, Cleared }`
    /// entirely.** The old `Transiting` was a rightward march across the
    /// whole board and the old `Adhered` meant "sitting in a tissue slot,
    /// attackable" -- the behaviour the Director rejected on 2026-08-21
    /// ("pathogens fly across the board skipping places"). The names below
    /// are deliberately different rather than reused, so no Sprint 1-3 call
    /// site can quietly keep compiling with the wrong meaning.
    /// </summary>
    public enum PathogenState
    {
        /// <summary>Riding the lumen flow. Safe, free, and irrelevant to the
        /// player -- cannot be attacked and does not touch tissue.</summary>
        Lumen,

        /// <summary>Colonising the gut interface at one boundary position
        /// (GutWall). Off the flow, but NOT yet in the tissue and not
        /// yet attackable -- "accumulating," per section 1b step 1.</summary>
        AtInterface,

        /// <summary>Inside the tissue band, occupying a TissueGrid coarse
        /// slot, advancing toward the base, and attackable. This is the
        /// state Sprint 1-3 called `Adhered`.</summary>
        InTissue,

        /// <summary>Gone -- killed, excreted out the bottom of the lumen, or
        /// despawned on reaching the base. Awaiting pool return.</summary>
        Cleared,
    }

    /// <summary>
    /// Pathogen classes, per GAME_DESIGN.md section 4a (Director,
    /// 2026-08-19). Parasites (multi-coarse-slot footprint) remain out of
    /// scope. **All three move identically in Sprint 4** -- the
    /// class-specific advance behaviours of section 1b step 4 need Sprint
    /// 5's host-cell states and are explicitly deferred (SPRINT_PLAN.md item
    /// 10).
    /// </summary>
    public enum PathogenClass { IntracellularVirus, IntracellularBacterium, LargeBacterium }

    /// <summary>
    /// One pathogen, running GAME_DESIGN.md section 1b's four-step invasion
    /// loop:
    ///
    ///  1. **Enter the lumen at the upstream end and be carried downstream**
    ///     (<see cref="StepLumen"/>). Free, safe, unattackable. Carried off
    ///     the downstream end = excreted, no penalty -- the deliberate break
    ///     from Bloons TD 6 that handoff-map01-intestine.md section 1 keeps.
    ///  2. **Roll proximity-gated adhesion on every lumen step**
    ///     (InvasionTuning.AdhesionChanceAtWall / AdhesionFalloffCells). The
    ///     chance falls off exponentially with distance from the gut wall,
    ///     so the lane a pathogen rides genuinely decides its odds of ever
    ///     becoming the player's problem. On success it MOVES TO THE
    ///     BOUNDARY and joins the pile at that position.
    ///  3. **Wait on the wall until its position breaches** -- not its own
    ///     decision; GutWall charges a plaque and releases everyone
    ///     there at once (<see cref="EnterTissueAt"/>).
    ///  4. **Advance toward the base by a strongly biased random walk**
    ///     (<see cref="StepTissue"/>). Reaching the base despawns it and
    ///     increments InvasionTally.ReachedBase.
    ///
    /// ## The base-direction rule
    ///
    /// <see cref="StepTissue"/> is the one piece of movement code the
    /// Director called out personally (GAME_DESIGN.md section 1b step 3):
    /// advance is specified as **toward the base**, never as "leftward."
    /// Every step in this file is expressed through
    /// BoardConfig.OffsetInAxisFrame, where a delta of -1 on the axis always
    /// means "one cell toward the base," whatever direction that is in world
    /// space. **There is no `-1`, no `Column - 1`, and no negative-X
    /// assumption anywhere in this class**, and
    /// Assets/Editor/MapVerification.cs proves it by running the same code
    /// with the base configured on the opposite side.
    ///
    /// ## Explicit time
    ///
    /// <see cref="SimulationTick"/> and <see cref="TickCombat"/> take time
    /// as parameters and read no UnityEngine.Time, per this project's
    /// standing convention (TissueGrid, CytokineField, Chemotaxis,
    /// BoneMarrowManager.Tick, SearchUnit.SimulationTick). Update() only
    /// drives the visual tween and forwards the real clock.
    /// </summary>
    public class PathogenAgent : MonoBehaviour
    {
        private BoardConfig board;
        private TissueGrid tissueGrid;
        private GutWall gutWall;
        private InvasionTally tally;
        private System.Action<PathogenAgent> onExit;
        private System.Func<CoarseCoord, PathogenSpecies, bool, float, bool> onSpawnNear;

        public PathogenState State { get; private set; }

        /// <summary>Fine-lattice position. Pathogens do not walk the fine
        /// lattice -- this is the centre of whatever coarse cell they occupy,
        /// kept because SearchUnit.CheckContact measures Chebyshev fine-tile
        /// distance against it.</summary>
        public FineCoord Current { get; private set; }

        /// <summary>The coarse cell this pathogen occupies (lumen cell while
        /// flowing, tissue slot while invading). Undefined while
        /// AtInterface -- the wall keeps it on the near-wall lane cell.</summary>
        public CoarseCoord CurrentCoarse { get; private set; }

        /// <summary>Position ALONG the wall, in coarse cells from the flow's
        /// entry end, while AtInterface. Continuous, not a lane index: this
        /// is what lets a pathogen sit anywhere on the seam and lets a
        /// dangerous spot straddle two lanes (INVASION_REWORK_SPEC.md 1.2).
        ///
        /// This is the SIMULATED base position. The milling swirl is added
        /// at draw time only and never feeds the crowd field -- if it did, a
        /// pathogen orbiting a bucket boundary would make marginal plaques
        /// flicker in and out.</summary>
        public float WallS { get; private set; }

        /// <summary>Depth OUT from the seam, in coarse cells, while
        /// AtInterface. 0 is against the wall; InvasionTuning's
        /// MucusBandDepthCells is the outer edge of the drawn mucus.</summary>
        public float WallD { get; private set; }

        /// <summary>True when this pathogen is close enough to the wall to
        /// matter: it counts toward crowding, can be a plaque member, and can
        /// damage a barrier segment. Beyond the grip depth it is visible but
        /// counts for nothing.</summary>
        public bool IsGrippingWall =>
            State == PathogenState.AtInterface && WallD <= InvasionTuning.GripDepthCells;

        /// <summary>True when secretory IgA has bound this organism. A coated
        /// organism still grips, still crowds and still divides at full rate
        /// -- coating alone is not exclusion. What it changes is that the
        /// organism is slower, pacified, more fragile in tissue, and
        /// **eligible to be cross-linked**.</summary>
        public bool IsCoated { get; private set; }

        /// <summary>Which IgA clump this organism belongs to, or -1.
        /// Cross-linking requires a partner of the SAME class, because
        /// knowledge is per-species and IgA ties an organism to another
        /// MATCHING organism.</summary>
        public int ClumpId { get; private set; } = -1;

        /// <summary>True when secretory IgA has cross-linked this organism
        /// into a clump. **This is the exclusion**, and the resolution of the
        /// trap the design brief warned about: a cross-linked organism
        /// contributes NOTHING to crowding, can never be a plaque member, is
        /// held off the wall (further out the bigger its clump), and is swept
        /// downstream at three times the creep.
        ///
        /// So crowding of FREE organisms charges a plaque, while crowding of
        /// COATED ones cross-links and leaves. Above 70% knowledge a dense
        /// patch of that species stops being a threat forming and becomes a
        /// clearance event forming.</summary>
        public bool IsCrossLinked => ClumpId >= 0;

        /// <summary>When this bacterium next divides, on the round clock.
        /// Viruses never divide in the lumen -- no host, no replication.
        /// </summary>
        public float DivideAt { get; private set; } = float.PositiveInfinity;

        public bool CanReplicateInLumen =>
            Class == PathogenClass.LargeBacterium || Class == PathogenClass.IntracellularBacterium;

        /// <summary>Which plaque owns this pathogen, or -1. Membership is
        /// exclusive and assigned by GutWall each tick.</summary>
        public int PlaqueIndex { get; private set; } = -1;

        /// <summary>The lane this pathogen's wall position falls in, for the
        /// things that still think in lanes -- M-cell sampling reads
        /// CurrentCoarse, which SetWallPosition keeps in sync.</summary>
        public int InterfacePosition { get; private set; } = -1;

        // The mill's per-agent constants, drawn once on joining so there is
        // no per-tick RNG and no per-agent allocation. The depth term runs at
        // twice the along-wall frequency, which makes the path a lazy
        // figure-eight rather than a circle -- and nothing here is random per
        // frame, so it reads as drifting in slime, not as jitter.
        /// <summary>Round-clock time before which this organism cannot
        /// adhere -- set when a slough wave sheds it.</summary>
        private float adhesionRefractoryUntil = float.NegativeInfinity;

        private float millPeriod = 3f;
        private float millAlong;
        private float millDepth;
        private float millPhase;

        /// <summary>Sprint 24: the named organism this is. Knowledge is
        /// keyed by this, not by <see cref="Class"/>.</summary>
        public PathogenSpecies Species { get; private set; }

        /// <summary>Sprint 34, for Sprint34Verification: does this infection
        /// spread by budding (§4b) rather than by contact chain? Read-only --
        /// the roster and <see cref="AssignVirusTraits"/> own it.</summary>
        public bool VirusBuds => virusBuds;

        /// <summary>Sprint 34, for Sprint34Verification: has this infection
        /// rolled a spontaneous burn-out (§4b)? Read-only.</summary>
        public bool WillBurnOut => willBurnOut;

        /// <summary>The behavioural archetype. **Derived from
        /// <see cref="Species"/>**, never set independently -- so every
        /// pre-existing branch that asks "is this a virus?" keeps working
        /// untouched while two species can share an archetype and still be
        /// learned about separately.</summary>
        public PathogenClass Class => SpeciesRoster.ClassOf(Species);

        /// <summary>This organism's species traits (tropism, toxin,
        /// inflammation-feeding). Cached per access; the table is static.</summary>
        public SpeciesProfile Profile => SpeciesRoster.Get(Species);
        public float Health { get; private set; }
        public float MaxHealth { get; private set; }

        /// <summary>
        /// True when this pathogen is INSIDE a host cell -- on TissueGrid's
        /// host layer (the cell is `Infected` and holds a reference to this
        /// agent), not on its occupant layer, and not rendered as itself
        /// (GAME_DESIGN.md section 4a).
        ///
        /// This is the state that makes the two layers worth having: an
        /// intracellular bacterium flips between here and the occupant layer
        /// repeatedly over its life, and while it is in here the position it
        /// sits at is simultaneously "an infected host cell" and "a free
        /// occupant slot something else can walk through."
        /// </summary>
        public bool IsIntracellular { get; private set; }

        private Vector3 moveStartWorld;
        private Vector3 moveEndWorld;
        private float moveElapsed;
        private float moveDuration = 1f;

        private float stepTimer;

        private SpriteRenderer sr;
        private float contactFlashTimer;
        private Color restColor;
        private static Color FlashColor => Palette.PathogenHit;

        /// <summary>Sprint 15: fired with the world position at which a
        /// pathogen crosses into the base band, so the base compartment
        /// renderer can play an acute breach flash -- otherwise "reaching
        /// the base" is a silent despawn (GAME_DESIGN.md §6c warns the life
        /// pool reads as a cushion, not a threat). Cosmetic, process-global,
        /// null in harnesses -- same pattern as EconomyHooks.PayForKill.</summary>
        public static System.Action<Vector3> OnReachedBase;

        /// <summary>Reused every advance step so StepTissue allocates
        /// nothing (GAME_DESIGN.md section 8) -- same pattern as
        /// SearchUnit's candidateBuffer/weightBuffer.</summary>
        private readonly CoarseCoord[] advanceCandidates = new CoarseCoord[4];
        private readonly float[] advanceWeights = new float[4];
        private readonly bool[] advanceReachesBase = new bool[4];

        // -- Class assignment weights (judgment call, see docs/TEAM_RETRO.md) --
        // Weighted toward virus, unchanged from Sprint 2: viral spread is
        // still the mechanic most worth surfacing in a short playtest.
        // **Sprint 4 moved the assignment from adhesion time to SPAWN time**
        // -- a pathogen is a virus or a bacterium when it enters the lumen,
        // not when it happens to touch tissue.
        public const float VirusChance = 0.45f;
        public const float BacteriumChance = 0.25f; // remaining 0.30 is LargeBacterium

        // -- Combat numbers (judgment call, see docs/TEAM_RETRO.md) --
        // Unchanged from Sprint 2; SPRINT_PLAN.md item 10 forbids balance
        // tuning this sprint.
        public const float IntracellularMaxHealth = 12f;
        public const float LargeBacteriumMaxHealth = 18f;
        public const float ContactDamagePerHit = 1f;

        // -- Viral spread timing (judgment call, see docs/TEAM_RETRO.md) --
        public const float IncubationSeconds = 15f;
        public const float SpreadRetryIntervalSeconds = 1f;


        /// <summary>When THIS infection began -- carried by the pathogen, not
        /// stored only in the slot, because a pathogen now moves between
        /// slots roughly once a second and the cytokine secretion ramp must
        /// not restart on every step. See TissueGrid.TryAdhere's comment.</summary>
        private float infectionStartTime;
        private float lastSpreadAttemptTime = float.NegativeInfinity;

        /// <summary>When this virus last became a FREE particle (occupant
        /// layer, no host). InvasionTuning.VirusFreeSurvivalSeconds after
        /// this, it dies. Half of the firebreak.</summary>
        private float freeSinceTime;

        /// <summary>When an intracellular bacterium last replicated inside
        /// its host cell (GAME_DESIGN.md §4b). Every
        /// InvasionTuning.IntracellularReplicationIntervalSeconds it drains
        /// the host cell and grows the brood; there is no voluntary exit.</summary>
        private float lastReplicationTime;

        /// <summary>How many times an intracellular bacterium has replicated
        /// in its current host cell -- the size of the brood that bursts out
        /// when the cell finally dies from the drain. Reset on each fresh
        /// cell entry.</summary>
        private int broodCount;

        // -- Virus species traits (GAME_DESIGN.md §4b), assigned once when
        //    Class becomes IntracellularVirus. --

        /// <summary>True for a BUDDING virus species: an established
        /// infection emits a free virion every
        /// InvasionTuning.VirusBuddingIntervalSeconds and never stops (a
        /// growing disk). False for a contact-chain species (one hop, then
        /// done -- a snake).</summary>
        private bool virusBuds;
        private float lastBudTime;

        /// <summary>Rolled once when an infection establishes: a fraction
        /// (InvasionTuning.VirusBurnoutChance) of viral infections
        /// spontaneously exhaust and die loud, spilling the virus back out
        /// as a free virion. <see cref="burnoutTime"/> is when.</summary>
        private bool burnoutRolled;
        private bool willBurnOut;
        private float burnoutTime;

        /// <summary>A free virion's last step direction, in the axis frame.
        /// Its walk is biased toward this so a cloud of budded virions
        /// expands roughly radially instead of diffusing formlessly
        /// (GAME_DESIGN.md §4b).</summary>
        private int lastHeadingAxis;
        private int lastHeadingCross;

        /// <summary>Von Neumann offsets in the AXIS FRAME. Index 0 is "stay
        /// here"; 1..4 are the four cardinals, symmetric and (base-)unbiased,
        /// per §1b step 4's "in all directions with no base bias." Used by
        /// the free virion's momentum walk and the burst-brood direction
        /// pick.</summary>
        private static readonly (int axis, int cross)[] SpreadOffsets =
        {
            (0, 0), (-1, 0), (1, 0), (0, -1), (0, 1),
        };

        // ------------------------------------------------------------------
        // Initialization
        // ------------------------------------------------------------------

        /// <summary>
        /// Spawns a pathogen into the lumen at the upstream end, at a
        /// uniformly random position across the width of the channel. That
        /// uniform choice is what makes proximity-gated adhesion interesting
        /// -- most spawns are far from the wall and simply flow past, and
        /// which lane a pathogen happens to draw genuinely decides whether
        /// it ever becomes the player's problem.
        ///
        /// <paramref name="gutInterface"/> and <paramref name="tally"/> may
        /// be null for harness fixtures that only exercise combat; adhesion
        /// and the base counter then simply do nothing.
        /// </summary>
        public void Initialize(
            BoardConfig board, TissueGrid tissueGrid, GutWall gutWall, InvasionTally tally,
            System.Action<PathogenAgent> onExit, System.Func<CoarseCoord, PathogenSpecies, bool, float, bool> onSpawnNear,
            CoarseCoord? lumenCellOverride = null, PathogenClass? classOverride = null,
            PathogenSpecies? speciesOverride = null)
        {
            BindContext(board, tissueGrid, gutWall, tally, onExit, onSpawnNear);
            // Sprint 39: hold this invariant at ACQUIRE, not only at release.
            // Neither Initialize path cleared it, so a recycled instance that
            // somehow kept it would render nothing at all --
            // ApplySpeciesVisual does `sr.enabled = !IsIntracellular` -- and
            // behave normally: an invisible pathogen walking the lumen. Safe
            // today only because one release site always calls ResetForPool.
            IsIntracellular = false;
            EnsureSprite();

            // A named species wins; a bare class resolves to its generic;
            // otherwise roll.
            Species = speciesOverride
                      ?? (classOverride.HasValue
                            ? SpeciesRoster.GenericFor(classOverride.Value)
                            : PickRandomSpecies());
            SetHealthForClass();
            AssignVirusTraits();

            // Sprint 9: a contaminated food item drops its cargo at a chosen
            // lumen cell (near the wall, near the food's current position) so
            // most of a batch actually adheres instead of washing straight
            // through. With no override it's the Sprint 4 random-depth spawn
            // at the upstream end.
            CurrentCoarse = lumenCellOverride ?? board.CoarseFromAxis(
                NextSpawnAxis(board), NextSpawnCross(board));
            Current = board.CoarseCenterFine(CurrentCoarse);

            State = PathogenState.Lumen;
            InterfacePosition = -1;
            spreadsUsed = 0;
            disseminatingSince = -1f;
            contactFlashTimer = 0f;
            lastSpreadAttemptTime = float.NegativeInfinity;

            // Visible as itself in the channel. Sprint 35: as ITSELF,
            // per species -- this used to pick from the class, which is why
            // rotavirus had rendered as a generic ball since Sprint 24.
            Form = PathogenForm.Primary;
            ApplySpeciesVisual();
            SpeciesSightings.Record(Species);

            SnapTo(board.CoarseToWorldCenter(CurrentCoarse));
            // Desync step clocks so a batch of spawns doesn't move in
            // lockstep down the channel.
            stepTimer = Random.Range(0f, InvasionTuning.LumenStepIntervalSeconds);
        }

        /// <summary>
        /// Places a pathogen directly into tissue at a known coarse slot,
        /// bypassing the lumen and the wall entirely. Two production
        /// callers: PathogenSpawner.RequestSpread (a viral spread event
        /// creates a new infection instantly) and GutWall.Rupture via
        /// <see cref="EnterTissueAt"/>'s sibling path for a fresh agent.
        /// Renamed from Sprint 2's `InitializeAdheredDirect` because
        /// "adhered" now means the gut wall, not tissue.
        /// </summary>
        public void InitializeInTissueDirect(
            BoardConfig board, TissueGrid tissueGrid, GutWall gutWall, InvasionTally tally,
            System.Action<PathogenAgent> onExit, System.Func<CoarseCoord, PathogenSpecies, bool, float, bool> onSpawnNear,
            CoarseCoord slot, PathogenClass pClass, float currentTime,
            PathogenSpecies? speciesOverride = null)
        {
            BindContext(board, tissueGrid, gutWall, tally, onExit, onSpawnNear);
            // Sprint 39: hold this invariant at ACQUIRE, not only at release.
            // Neither Initialize path cleared it, so a recycled instance that
            // somehow kept it would render nothing at all --
            // ApplySpeciesVisual does `sr.enabled = !IsIntracellular` -- and
            // behave normally: an invisible pathogen walking the lumen. Safe
            // today only because one release site always calls ResetForPool.
            IsIntracellular = false;
            EnsureSprite();

            Species = speciesOverride ?? SpeciesRoster.GenericFor(pClass);
            Form = PathogenForm.Primary;
            SpeciesSightings.Record(Species);
            SetHealthForClass();
            AssignVirusTraits();
            InterfacePosition = -1;
            spreadsUsed = 0;
            disseminatingSince = -1f;
            contactFlashTimer = 0f;
            lastSpreadAttemptTime = float.NegativeInfinity;

            infectionStartTime = currentTime;
            CurrentCoarse = slot;
            Current = board.CoarseCenterFine(slot);
            State = PathogenState.InTissue;
            SettleIntoTissue(slot, currentTime);
            SnapTo(board.CoarseToWorldCenter(slot));
            stepTimer = Random.Range(0f, InvasionTuning.TissueStepIntervalSeconds);
        }

        /// <summary>
        /// Decides which of the two layers this pathogen lands on when it
        /// arrives in tissue -- the first place Sprint 5's class split shows
        /// up (GAME_DESIGN.md section 1b step 4).
        ///
        ///  - A **virus** takes the host cell if it is `Healthy`, becoming
        ///    intracellular immediately. If there is no healthy cell here it
        ///    lands as a free particle on the occupant layer and starts
        ///    dying.
        ///  - **Both bacteria** land on the occupant layer, visible and
        ///    walking. An intracellular bacterium may go inside a cell later,
        ///    on one of its own steps.
        /// </summary>
        /// <summary>Only a virus can enter a host cell on arrival, and only
        /// if there is a healthy one here. Used by
        /// <see cref="EnterTissueAt"/> to decide whether a pathogen whose
        /// target position already has an extracellular occupant can still
        /// come off the wall.</summary>
        private bool CanTakeHostAt(CoarseCoord slot) =>
            Class == PathogenClass.IntracellularVirus
            && tissueGrid.IsHealthyHost(slot)
            && WithinTropismAt(slot);

        /// <summary>
        /// Sprint 24: positional tropism (<see cref="SpeciesProfile.
        /// VillusTipTropismCells"/>). A species with a tropism window can
        /// only infect host cells within that many coarse cells of the
        /// lumen -- the mature enterocytes near the villus tip.
        ///
        /// **Rotavirus is why this exists**, and the consequence is the
        /// mechanic: it does not infect the crypt stem cell, so the crypt
        /// end of the tissue keeps producing replacements underneath an
        /// infection that cannot reach it. On this board that reads as a
        /// plague which eats the wall but can never touch the engine that
        /// rebuilds it -- the tissue repaves from the base outward even
        /// while the infection is still spreading at the tip.
        ///
        /// A species with 0 here has no restriction, which is every other
        /// species, so no call site needs a species check.
        /// </summary>
        public bool WithinTropismAt(CoarseCoord slot)
        {
            int window = Profile.VillusTipTropismCells;
            if (window <= 0) return true;
            // Distance from the lumen edge of the tissue band, measured in
            // the axis frame so it stays correct on a mirrored board.
            int depthFromLumen = board.TissueLumenEdgeAxisIndex - board.AxisIndex(slot);
            return depthFromLumen >= 0 && depthFromLumen < window;
        }

        private void SettleIntoTissue(CoarseCoord slot, float currentTime)
        {
            // Sprint 40: the endosome trap applies to a contact-chain spawn
            // too. This path had no roll at all -- a budded virion placed on
            // a neighbouring healthy cell established with certainty -- so
            // without a gate here the upgrade would have bitten only on
            // arrival and done nothing about spread, which is where the
            // player actually feels an infection. Same vesicle, same escape
            // problem; the multiplier is 1 when the row is unbought, so this
            // is a no-op until it is.
            //
            // **Be aware this compounds, and that is deliberate.** A failed
            // roll does NOT destroy the daughter: the else-branch below
            // claims the occupant layer instead, so it becomes a free virion
            // on that tile which must then pass `StepVirus`'s roll -- also
            // multiplied -- on a later tick, against its
            // `VirusFreeSurvivalSeconds` clock. So at high levels chain
            // spread is slowed more than the single multiplier suggests, and
            // some daughters strand and die. That is the intended shape (a
            // trapped virion is a stalled virion, not a deleted one), but it
            // means this row's real strength is super-linear in its level --
            // the reason it is floored and capped, and the reason the
            // Director is warned that rotavirus rounds will not play as
            // they did.
            if (Class == PathogenClass.IntracellularVirus
                && WithinTropismAt(slot)
                && Random.value < HostDefence.VirusEscapeMultiplier
                && tissueGrid.TryInfect(slot, this, currentTime))
            {
                EstablishInfection(currentTime); // sets IsIntracellular, resets bud/burnout state, applies colour
            }
            else
            {
                IsIntracellular = false;
                freeSinceTime = currentTime;
                tissueGrid.TryClaimOccupant(slot, this, infectionStartTime);
                ApplyRestColorForCurrentClass();
            }
        }

        private void BindContext(
            BoardConfig board, TissueGrid tissueGrid, GutWall gutWall, InvasionTally tally,
            System.Action<PathogenAgent> onExit, System.Func<CoarseCoord, PathogenSpecies, bool, float, bool> onSpawnNear)
        {
            this.board = board;
            this.tissueGrid = tissueGrid;
            this.gutWall = gutWall;
            this.tally = tally;
            this.onExit = onExit;
            this.onSpawnNear = onSpawnNear;
        }

        /// <summary>Sprint 20 (Director D5): pathogens draw at a minimum on-screen size -- ~0.6 of a coarse cell for a
        /// virion, ~0.55 for a bacterium -- instead of true biological scale
        /// (a virion was ~5 px at the 100x40 board). Purely visual: the
        /// fine-tile position, contact radius and footprint are unchanged.
        /// (Was a 3.5-fine-tile quad through Sprint 19.)</summary>
        private void ApplyVisualScale()
        {
            float fine = BoardConfig.FineTileWorldSize;
            float worldSize = fine * (Class == PathogenClass.IntracellularVirus ? 5.0f : 4.7f);
            transform.localScale = new Vector3(worldSize, worldSize, 1f);
        }

        private void EnsureSprite()
        {
            sr = GetComponent<SpriteRenderer>();
            if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = RuntimeSprites.SquareSprite;
            sr.sortingOrder = 20;
            float worldSize = BoardConfig.FineTileWorldSize * 3.5f;
            transform.localScale = new Vector3(worldSize, worldSize, 1f);
        }

        // ------------------------------------------------------------------
        // Simulation
        // ------------------------------------------------------------------

        private void Update()
        {
            if (board == null) return;
            if (ImmunologyTD.Rounds.RoundClock.Frozen) return; // Sprint 9: the buy phase freezes time

            SimulationTick(Time.deltaTime, ImmunologyTD.Rounds.RoundClock.Time);

            if (State == PathogenState.AtInterface && gutWall != null)
            {
                // The swirl is a visual tween and nothing else, per the
                // handbook's "Update() only forwards the clock and drives the
                // visual tween." GutWall never reads this position.
                transform.position = MillWorldPosition(ImmunologyTD.Rounds.RoundClock.Time);
            }
            else if (moveDuration > 0f && moveElapsed < moveDuration)
            {
                moveElapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(moveStartWorld, moveEndWorld, Mathf.Clamp01(moveElapsed / moveDuration));
            }
        }

        /// <summary>
        /// One slice of simulated time for this pathogen: lumen flow +
        /// adhesion rolls, or a tissue advance step, plus the viral-spread
        /// check. Reads no UnityEngine.Time -- Update() forwards the real
        /// clock, and Assets/Editor/MapVerification.cs forwards a fake one.
        ///
        /// A `while` rather than an `if` on the step clock so a harness can
        /// legitimately advance in coarse slices (e.g. one call per
        /// simulated second) without silently dropping steps.
        /// </summary>
        public void SimulationTick(float deltaTime, float currentTime)
        {
            if (board == null || State == PathogenState.Cleared) return;

            if (State == PathogenState.Lumen)
            {
                float interval = Mathf.Max(0.0001f, InvasionTuning.LumenStepIntervalSeconds);
                stepTimer += deltaTime;
                while (stepTimer >= interval && State == PathogenState.Lumen)
                {
                    stepTimer -= interval;
                    StepLumen(currentTime);
                }
                return;
            }

            if (State == PathogenState.InTissue)
            {
                // A coated organism is visibly labouring: ~2.9s per cell
                // instead of 1s. A front of them can be held by far fewer
                // cells, which is ruling 2 paying off behind the wall.
                float interval = Mathf.Max(0.0001f,
                    InvasionTuning.TissueStepIntervalSeconds / Mathf.Max(0.01f, MotilityScale));
                stepTimer += deltaTime;
                while (stepTimer >= interval && State == PathogenState.InTissue)
                {
                    stepTimer -= interval;
                    StepInTissue(currentTime);
                }
                TickCombat(currentTime, deltaTime);
            }

            // AtInterface: nothing to do here. GutWall.Tick moves the mill,
            // builds the crowd field and charges the plaques -- ingress is
            // something a CROWD does, never a decision this agent makes.
        }

        /// <summary>
        /// One step down the channel, then one proximity-gated adhesion
        /// roll (GAME_DESIGN.md section 1b step 1). Carried off the
        /// downstream end = excreted, no penalty.
        ///
        /// Order matters: the pathogen moves first and then rolls, so the
        /// entry cell gets exactly one roll like every other cell rather
        /// than two.
        /// </summary>
        /// <summary>
        /// Sprint 25 -- **stratified spawn depth.**
        ///
        /// A rotating cursor across the channel's depth instead of
        /// `Random.Range`. Uniform random is even *in expectation*, but a
        /// wave is only a handful of organisms, and at that sample size
        /// random clumps badly -- which is what the Director saw as some
        /// rows packed and others empty from the moment a wave entered.
        ///
        /// The cursor walks every depth in turn, so a wave of N spreads
        /// across the channel by construction.
        ///
        /// **Deliberately no random jitter on top.** The first version added
        /// a 35% one-cell wobble to stop waves stencilling an identical
        /// ladder, and the harness caught it immediately: the wobble
        /// collided with the cursor and a wave of ten covered only six
        /// distinct depths -- it undid the spread it was there to vary.
        /// Variety between waves comes free anyway, because the cursor runs
        /// continuously and a wave's size rarely divides the channel depth
        /// evenly, so each wave starts at a different phase.
        ///
        /// Process-static on purpose: it is a property of the channel, not
        /// of any one organism, and it costs nothing to reset.
        /// </summary>
        private static int spawnAxisCursor;

        public static void ResetSpawnPattern() => spawnAxisCursor = 0;

        private static int NextSpawnAxis(BoardConfig board)
        {
            int lo = board.LumenNearWallAxisIndex;
            int span = board.AxisLength - lo;
            if (span <= 1) return lo;

            int pick = lo + (spawnAxisCursor % span);
            spawnAxisCursor++;
            return pick;
        }

        /// <summary>
        /// Sprint 41 -- **which lane along the flow a pathogen enters at.**
        ///
        /// The Director's playtest: "the bottom lanes are getting all the
        /// action and we rarely have anything going on in the top right
        /// section of the board."
        ///
        /// That was geometry, not tuning. Every pathogen entered at
        /// `board.LumenEntryCrossIndex` -- one lane, the upstream end -- and
        /// then rolled adhesion once per step as it flowed down the channel
        /// (<see cref="StepLumen"/>). Adhesion is therefore a survival
        /// process: the population thins as it travels, so the entry lanes
        /// see the most adhesions and the far end sees whatever is left.
        /// With a near-wall per-step chance as high as
        /// `InvasionTuning.AdhesionChanceAtWall`, most of what was ever
        /// going to stick has stuck within a few lanes of the inlet, and the
        /// downstream end of the channel is scenery.
        ///
        /// Spreading entry along the flow is the honest fix, because the
        /// board is a **window onto a tube**, not the whole tube. Luminal
        /// content does not materialise at the left edge of the view; it is
        /// already distributed along the segment when you start watching,
        /// which is what a steady peristaltic stream looks like. The old
        /// behaviour modelled a batch injected at an inlet at t=0.
        ///
        /// **This changes difficulty and that is deliberate, not hidden.**
        /// A pathogen entering midway has fewer steps left, so fewer
        /// adhesion rolls: expected rolls fall from the channel length to
        /// about half of it, and total adhesions fall with them. The
        /// compensating change belongs to the Director because the 40-round
        /// curriculum is tuned against the old number -- `Sprint41Diagnostic`
        /// prints the before/after counts, and BACKLOG carries the retune.
        /// Set <see cref="InvasionTuning.LumenEntrySpreadFraction"/> to 0 to
        /// restore the single-lane inlet exactly.
        /// </summary>
        private static int NextSpawnCross(BoardConfig board)
        {
            float spread = Mathf.Clamp01(InvasionTuning.LumenEntrySpreadFraction);
            int entry = board.LumenEntryCrossIndex;
            if (spread <= 0f) return entry;

            // How many lanes of the channel entry is spread over, measured
            // from the inlet and walking in the direction of flow.
            int usable = Mathf.Max(1, Mathf.RoundToInt((board.CrossLength - 1) * spread));
            int offset = Random.Range(0, usable + 1);
            int cross = entry + board.FlowCrossStep * offset;
            return Mathf.Clamp(cross, 0, board.CrossLength - 1);
        }

        /// <summary>
        /// Sprint 25 -- **lane changing in the lumen.**
        ///
        /// Returns the axis (depth) index this organism should occupy after
        /// this step. Most steps return the current one; sometimes the
        /// organism crosses one cell toward or away from the gut wall.
        ///
        /// Before this, depth was fixed from spawn to exit, so adhesion odds
        /// -- which fall off exponentially with distance from the wall --
        /// were decided entirely by one spawn roll the organism could never
        /// escape. Near lanes were lethal, far lanes were scenery, and the
        /// channel visibly stratified into packed rows and empty ones.
        ///
        /// Motile organisms (bacteria) mix more and bias toward the wall,
        /// because they are flagellated and swim toward the mucus. Virions
        /// are passive and go where the fluid puts them, so they only reach
        /// the wall by luck -- a real distinction between the two, free.
        /// </summary>
        private int NextLumenAxis()
        {
            int axis = board.AxisIndex(CurrentCoarse);

            bool motile = Class != PathogenClass.IntracellularVirus;
            float chance = InvasionTuning.LumenLaneChangeChance
                           * (motile ? InvasionTuning.MotileLaneChangeMultiplier : 1f);
            if (Random.value >= chance) return axis;

            // Wallward is DECREASING axis index: LumenNearWallAxisIndex is
            // the channel cell closest to the epithelium.
            //
            // **Sprint 35 correction (V. cholerae).** A swimmer that does
            // not steer still mixes, it just does not aim: non-chemotactic
            // mutants OUT-COMPETE wild type across the small intestine, so
            // "run straight and get everywhere" is both truer and cheaper
            // than "steer at the wall". The organism keeps its motile
            // lane-change rate and loses only the bias.
            bool steers = motile && !SpeciesRoster.Get(Species).SwimsStraight;
            float wallward = steers ? 0.5f + 0.5f * InvasionTuning.MotileWallwardBias : 0.5f;
            int delta = Random.value < wallward ? -1 : +1;

            int candidate = axis + delta;
            // Stay inside the lumen channel. A bounce rather than a clamp,
            // so an organism pinned at an edge still mixes instead of
            // sticking there for the rest of its journey.
            if (candidate < board.LumenNearWallAxisIndex || candidate >= board.AxisLength)
            {
                candidate = axis - delta;
            }
            if (candidate < board.LumenNearWallAxisIndex || candidate >= board.AxisLength)
            {
                return axis; // channel is one cell deep; nowhere to go
            }
            return candidate;
        }

        private void StepLumen(float currentTime)
        {
            int nextCross = board.CrossIndex(CurrentCoarse) + board.FlowCrossStep;
            if (board.IsExcretedCrossIndex(nextCross))
            {
                if (tally != null) tally.Excreted++;
                Exit();
                return;
            }

            // Sprint 25: the organism may also shift ACROSS the channel on
            // this step -- see TryChangeLane. Resolved before the move so a
            // single MoveTo carries both components and the sprite glides
            // diagonally rather than stepping twice.
            int nextAxis = NextLumenAxis();

            CurrentCoarse = board.CoarseFromAxis(nextAxis, nextCross);
            Current = board.CoarseCenterFine(CurrentCoarse);
            MoveTo(board.CoarseToWorldCenter(CurrentCoarse), InvasionTuning.LumenStepIntervalSeconds);

            if (gutWall == null) return;
            if (currentTime < adhesionRefractoryUntil) return; // just sloughed, still drifting clear
            int depth = board.LumenDepthFromInterface(CurrentCoarse);
            if (depth < 0) return; // not actually in the channel; nothing to adhere to
            if (Random.value >= AdhesionChanceAt(depth)) return;

            AdhereToWall(gutWall.SOfLane(board.CrossIndex(CurrentCoarse)));
        }

        /// <summary>Per-step adhesion probability as a function of distance
        /// from the gut wall, in coarse cells. Exponential falloff -- see
        /// InvasionTuning for the shape and why it was chosen.</summary>
        public static float AdhesionChanceAt(int lumenDepthFromInterface)
        {
            if (lumenDepthFromInterface < 0) return 0f;
            float falloff = Mathf.Max(0.0001f, InvasionTuning.AdhesionFalloffCells);
            return Mathf.Clamp01(InvasionTuning.AdhesionChanceAtWall) *
                   Mathf.Exp(-lumenDepthFromInterface / falloff);
        }

        /// <summary>
        /// Leaves the flow and colonises the gut interface at
        /// <paramref name="position"/>. Per section 1b step 1 the pathogen
        /// **moves to the boundary** -- it does not adhere where it was
        /// floating -- so its rendered position snaps to the wall
        /// immediately. Public so a harness can put a pathogen on the wall
        /// deterministically without waiting on a roll.
        /// </summary>
        public bool AdhereToWall(float s)
        {
            if (gutWall == null || State == PathogenState.Cleared) return false;

            if (!gutWall.Adhere(this, s)) return false;

            State = PathogenState.AtInterface;
            PlaqueIndex = -1;

            // Draw the mill constants once, here. Ranges are
            // INVASION_REWORK_SPEC.md section 2.2: a 2.5-4.5s period is
            // low-frequency enough to read as drift, and the desynced phases
            // are what stop a clump pulsing in unison.
            millPeriod = Random.Range(2.5f, 4.5f);
            millAlong = Random.Range(0.10f, 0.22f);
            millDepth = Random.Range(0.05f, 0.12f);
            millPhase = Random.Range(0f, Mathf.PI * 2f);

            // Sprint 35: per species, and the pedestal goes up here --
            // RefreshForm reads the state this method just set.
            RefreshForm();
            ApplySpeciesVisual();
            SnapTo(gutWall.WallToWorld(WallS, WallD));
            return true;
        }

        /// <summary>Back-compat entry point for anything that still thinks in
        /// lanes (and for harnesses that want a pathogen on the wall at a
        /// known lane without waiting on a roll). Puts it at the lane's
        /// centre.</summary>
        public bool AdhereToInterface(int lane)
        {
            if (gutWall == null || board == null) return false;
            if (!board.InCrossBounds(lane)) return false;
            return AdhereToWall(gutWall.SOfLane(lane));
        }

        /// <summary>Called by GutWall when it moves this pathogen in the
        /// mill. Keeps CurrentCoarse and the lane in sync, because M-cell
        /// sampling (PathogenSpawner) and the fine-tile contact test both
        /// read them while a pathogen is AtInterface.</summary>
        public void SetWallPosition(float s, float d)
        {
            WallS = s;
            WallD = Mathf.Clamp(d, 0f, InvasionTuning.MucusBandDepthCells);
            if (board == null || gutWall == null) return;
            InterfacePosition = gutWall.LaneOf(s);
            CurrentCoarse = board.CoarseFromAxis(board.LumenNearWallAxisIndex, InterfacePosition);
            Current = board.CoarseCenterFine(CurrentCoarse);
        }

        public void SetPlaqueIndex(int index) => PlaqueIndex = index;

        public void SetCoated(bool coated)
        {
            if (IsCoated == coated) return;
            IsCoated = coated;

            // A coated organism reads pearly even on its own, before it has
            // found a partner to be bridged to. The clump gets a raft sprite;
            // a single gets this, so "the wall turns pearly" happens the
            // moment the rung is earned rather than only once agglutination
            // catches up.
            if (sr == null) return;
            restColor = coated
                ? Color.Lerp(BoardRenderer.PathogenColor, Rendering.Palette.IgaCoat, 0.55f)
                : BoardRenderer.PathogenColor;
            sr.color = restColor;
        }

        public void SetClump(int clumpId) => ClumpId = clumpId;

        public void SetDivideAt(float time) => DivideAt = time;

        /// <summary>Multiplier on everything this organism does TO the host.
        /// A coated organism is pacified -- reduced, never zero: it is still
        /// a pathogen and still has to be cleared.</summary>
        public float VirulenceScale => IsCoated ? IgaTuning.VirulenceMultiplier : 1f;

        /// <summary>Multiplier on this organism's movement. Coated organisms
        /// are tangled rather than braked, but the net read is "much
        /// slower".</summary>
        public float MotilityScale => IsCoated ? IgaTuning.MotilityMultiplier : 1f;

        /// <summary>
        /// Shed back into the lumen by a slough wave. The organism is NOT
        /// killed -- it rejoins the flow and will be excreted unless it
        /// re-adheres downstream. The gut's answer out here is flush, not
        /// eat, and sloughing is that rule at its most literal.
        ///
        /// The refractory window stops it re-sticking to the very wall it was
        /// just shed from while it is still drifting clear of it.
        /// </summary>
        public void ReturnToFlow(int lane, float refractoryUntil)
        {
            if (board == null || State == PathogenState.Cleared) return;

            State = PathogenState.Lumen;
            PlaqueIndex = -1;
            ClumpId = -1;
            WallD = 0f;
            adhesionRefractoryUntil = refractoryUntil;

            CurrentCoarse = board.CoarseFromAxis(board.LumenNearWallAxisIndex, lane);
            Current = board.CoarseCenterFine(CurrentCoarse);
            stepTimer = 0f;
            // An A/E pedestal is assembled in the host membrane, so being
            // sloughed costs the organism its anchor -- the silhouette says
            // so, and the flush resistance it bought was spent.
            RefreshForm();
            SnapTo(board.CoarseToWorldCenter(CurrentCoarse));
        }

        /// <summary>The mucus carried this pathogen off the downstream end of
        /// the wall. It is excreted, with no penalty -- the same deliberate
        /// break from Bloons TD 6 that a never-adhering pathogen gets
        /// (GAME_DESIGN.md section 1b step 1).</summary>
        public void SweptOffWall()
        {
            if (tally != null) tally.Excreted++;
            Exit();
        }

        /// <summary>Where this pathogen is DRAWN while milling: its simulated
        /// base position plus a closed-form figure-eight. Pure function of
        /// time, so it costs nothing to skip headlessly and the harness never
        /// has to reproduce it.</summary>
        private Vector3 MillWorldPosition(float time)
        {
            float omega = Mathf.PI * 2f / Mathf.Max(0.01f, millPeriod);
            float s = WallS + millAlong * Mathf.Sin(omega * time + millPhase);
            float d = WallD + millDepth * Mathf.Sin(2f * omega * time + millPhase);
            return gutWall.WallToWorld(Mathf.Max(0f, s), Mathf.Max(0f, d));
        }

        /// <summary>
        /// Enters the tissue at <paramref name="slot"/>. Called by
        /// GutWall.Rupture for every member of a rupturing plaque,
        /// in one pass, so a burst genuinely lands in a single tick.
        ///
        /// Deliberately does NOT remove itself from the interface pile --
        /// GutWall owns mill membership and removes the
        /// pathogens that did move, which is what keeps "released
        /// everything at once" a single, auditable operation.
        /// </summary>
        public bool EnterTissueAt(CoarseCoord slot, float currentTime)
        {
            if (board == null || State == PathogenState.Cleared) return false;
            if (board.BandOf(slot) != BoardBand.Tissue) return false;

            // A virus can take the host cell here even when the occupant
            // layer is busy, so the free-slot test is no longer the whole
            // admission check -- SettleIntoTissue decides which layer this
            // pathogen lands on, and only a pathogen that gets NEITHER stays
            // on the wall.
            if (!tissueGrid.IsOccupantFree(slot) && !CanTakeHostAt(slot)) return false;

            infectionStartTime = currentTime;
            State = PathogenState.InTissue;
            InterfacePosition = -1;
            CurrentCoarse = slot;
            Current = board.CoarseCenterFine(slot);
            spreadsUsed = 0;
            disseminatingSince = -1f;
            lastSpreadAttemptTime = float.NegativeInfinity;
            SettleIntoTissue(slot, currentTime);
            MoveTo(board.CoarseToWorldCenter(slot), InvasionTuning.TissueStepIntervalSeconds * 0.5f);
            stepTimer = Random.Range(0f, InvasionTuning.TissueStepIntervalSeconds);
            return true;
        }

        /// <summary>
        /// One step of the strongly biased random walk toward the base
        /// (GAME_DESIGN.md section 1b step 3).
        ///
        /// The four candidates are built in the axis frame: one step toward
        /// the base, one step away, and the two sideways steps along the
        /// lanes. Weights come from InvasionTuning. A candidate is dropped
        /// if it leaves the board, leaves the tissue band on the lumen side
        /// (a pathogen inside the body does not climb back into the
        /// channel), or is already occupied -- so a blocked front slides
        /// sideways instead of jamming. If nothing is legal the pathogen
        /// holds its ground, which is exactly what a contested line should
        /// look like.
        ///
        /// The one special case: a base-ward step whose destination is in
        /// the BASE band is not a move at all, it is the endzone
        /// (<see cref="ReachBase"/>).
        /// </summary>
        // ------------------------------------------------------------------
        // Class-specific advance (GAME_DESIGN.md section 1b step 4)
        //
        // Deferred out of Sprint 4 because it needs host states; Sprint 5's
        // two-layer TissueGrid is what made it buildable. All three classes
        // moved identically before this.
        // ------------------------------------------------------------------

        /// <summary>
        /// One tissue step, dispatched by class. The three genuinely
        /// different means of reaching the base are what should make a front
        /// look different depending on what is attacking it.
        /// </summary>
        private void StepInTissue(float currentTime)
        {
            switch (Class)
            {
                case PathogenClass.IntracellularVirus:
                    StepVirus(currentTime);
                    break;
                case PathogenClass.IntracellularBacterium:
                    StepIntracellularBacterium(currentTime);
                    break;
                default:
                    StepMotile(currentTime);
                    break;
            }
        }

        /// <summary>
        /// One tick of a FREE virion (occupant layer, between hosts).
        /// GAME_DESIGN.md §4b:
        ///
        ///  1. If it is on a `Healthy` cell, roll
        ///     InvasionTuning.VirusEntryChancePerTick to get inside it.
        ///  2. Otherwise wander one step -- a **momentum-biased** walk that
        ///     may only ever step onto a `Healthy`, occupant-free tissue
        ///     cell. That restriction IS the firebreak: a virion physically
        ///     cannot traverse dead or infected ground, so a viral front
        ///     cannot cross a band it has already killed. No firebreak check
        ///     anywhere.
        ///  3. If it can neither enter nor move, it is stranded and dies on
        ///     the InvasionTuning.VirusFreeSurvivalSeconds clock -- no kill,
        ///     no debris (no host cell died with it).
        ///
        /// An intracellular virus does not come through here at all -- its
        /// spread is <see cref="TickCombat"/>'s job (bud or chain).
        /// </summary>
        private void StepVirus(float currentTime)
        {
            if (IsIntracellular) return;

            // Sprint 39: `WithinTropismAt` was missing here. Its own doc says
            // "a species with 0 here has no restriction, which is every other
            // species, so no call site needs a species check" -- i.e. every
            // call site is meant to carry the guard, and this one did not.
            // CanTakeHostAt and SettleIntoTissue both have it, so rotavirus
            // respected the villus tip on ARRIVAL and then ignored it for
            // every budded virion afterwards, spreading to any depth and
            // disseminating from the basal row. That made the crypt answer
            // in its own profile -- "the virus cannot reach the stem cells
            // in the pits below" -- false in the shipped build, and broke
            // the one thing rotavirus is in this game to teach.
            // Rotavirus is the only species with a non-zero window, so this
            // changes nothing for anything else.
            // Sprint 40: `HostDefence.VirusEscapeMultiplier` is read HERE,
            // which is the first time any virus path has read the shop row
            // that is sold as an antiviral. It scales the roll rather than
            // gating the step, because the biology is not a bounce off the
            // membrane: IFITM3 delays rotavirus's escape from the late
            // endosome and 25HC sequesters virions inside it. The virion is
            // taken in either way; this is whether it gets out. See
            // `HostDefence.EndosomeTrapCutPerLevel` for the two papers.
            if (tissueGrid.IsHealthyHost(CurrentCoarse)
                && WithinTropismAt(CurrentCoarse)
                && Random.value < InvasionTuning.VirusEntryChancePerTick
                    * HostDefence.VirusEscapeMultiplier
                && tissueGrid.TryInfect(CurrentCoarse, this, currentTime))
            {
                tissueGrid.ReleaseOccupant(CurrentCoarse, this);
                EstablishInfection(currentTime);
                return;
            }

            if (TryStepFreeVirion(currentTime)) return;

            if (currentTime - freeSinceTime >= InvasionTuning.VirusFreeSurvivalSeconds)
            {
                State = PathogenState.Cleared;
                tissueGrid.ReleaseOccupant(CurrentCoarse, this);
                onExit?.Invoke(this);
            }
        }

        /// <summary>Shared "I am now an intracellular infection" setup, used
        /// by a free virion establishing (<see cref="StepVirus"/>) and by a
        /// contact-chain spawn (<see cref="SettleIntoTissue"/>).</summary>
        private void EstablishInfection(float currentTime)
        {
            IsIntracellular = true;
            infectionStartTime = currentTime;
            spreadsUsed = 0;
            disseminatingSince = -1f;
            burnoutRolled = false;
            willBurnOut = false;
            lastSpreadAttemptTime = float.NegativeInfinity;
            lastBudTime = float.NegativeInfinity;
            ApplyRestColorForCurrentClass();
        }

        /// <summary>
        /// One step of a free virion's momentum-biased walk. Eligible
        /// destinations are the von Neumann tissue neighbours that are
        /// `Healthy` AND occupant-free -- nothing else, which is the
        /// firebreak. Among those, the one continuing this virion's last
        /// heading is weighted heavier so a cloud of budded virions expands
        /// roughly radially rather than diffusing in place.
        /// </summary>
        private bool TryStepFreeVirion(float currentTime)
        {
            int count = 0;
            float total = 0f;
            int baseAxis = board.AxisIndex(CurrentCoarse);
            int baseCross = board.CrossIndex(CurrentCoarse);

            for (int k = 1; k <= 4; k++) // SpreadOffsets 1..4 are the four cardinals
            {
                var (dAxis, dCross) = SpreadOffsets[k];
                int ai = baseAxis + dAxis;
                int ci = baseCross + dCross;
                if (!board.InAxisBounds(ai) || !board.InCrossBounds(ci)) continue;
                if (board.BandAtAxisIndex(ai) != BoardBand.Tissue) continue;
                var cand = board.CoarseFromAxis(ai, ci);
                if (!tissueGrid.IsHealthyHost(cand) || !tissueGrid.IsOccupantFree(cand)) continue;

                advanceCandidates[count] = cand;
                advanceWeights[count] = (dAxis == lastHeadingAxis && dCross == lastHeadingCross) ? 3f : 1f;
                total += advanceWeights[count];
                count++;
            }

            if (count == 0) return false;

            float pick = Random.value * total;
            int chosen = count - 1;
            float running = 0f;
            for (int i = 0; i < count; i++)
            {
                running += advanceWeights[i];
                if (pick <= running) { chosen = i; break; }
            }

            var dest = advanceCandidates[chosen];
            if (!tissueGrid.TryClaimOccupant(dest, this, currentTime)) return false;
            tissueGrid.ReleaseOccupant(CurrentCoarse, this);

            lastHeadingAxis = board.AxisIndex(dest) - baseAxis;
            lastHeadingCross = board.CrossIndex(dest) - baseCross;
            CurrentCoarse = dest;
            Current = board.CoarseCenterFine(dest);
            MoveTo(board.CoarseToWorldCenter(dest), InvasionTuning.TissueStepIntervalSeconds);
            return true;
        }

        /// <summary>
        /// **Intracellular bacteria: vulnerable when out, protected when in**
        /// (GAME_DESIGN.md §4b).
        ///
        /// *Extracellular* -- an ordinary base-biased walker, visible as
        /// itself, fully exposed to innate contact damage, with **no death
        /// clock** (unlike a virus). Each step, standing on a `Healthy` cell,
        /// it has a low chance (InvasionTuning.IntracellularEntryChance, 0.12
        /// -- deliberately low so it roams) of going inside.
        ///
        /// *Intracellular* -- hidden, stationary, immune to ordinary damage.
        /// Every InvasionTuning.IntracellularReplicationIntervalSeconds it
        /// **drains the host cell and grows its brood by one**. There is no
        /// voluntary exit. When the drain finally kills the cell the brood
        /// **bursts out** as up to InvasionTuning.IntracellularMaxBrood
        /// extracellular bacteria (this one plus fresh spawns). If the cell
        /// is killed some other way first (a stress-sense roll, neutrophil
        /// collateral), <see cref="OnHostCellDestroyed"/> takes this
        /// bacterium with it and **nothing bursts** -- that is the payoff for
        /// catching an infection early.
        /// </summary>
        private void StepIntracellularBacterium(float currentTime)
        {
            if (IsIntracellular)
            {
                if (currentTime - lastReplicationTime < InvasionTuning.IntracellularReplicationIntervalSeconds) return;
                lastReplicationTime = currentTime;
                broodCount++;

                float remaining = tissueGrid.GetHostHealth(CurrentCoarse) - InvasionTuning.IntracellularDrainPerReplication;
                if (remaining > 0f)
                {
                    tissueGrid.DamageHostCell(CurrentCoarse, InvasionTuning.IntracellularDrainPerReplication, Species);
                    return;
                }

                BurstBrood(currentTime);
                return;
            }

            // Sprint 40: `* HostDefence.ViralEntryMultiplier` USED TO BE
            // HERE, and this was its only read in the project. An
            // intracellular bacterium is not a virion and does not enter
            // through an endosome it has to escape -- Salmonella-like
            // organisms force their own uptake and then live in the vacuole
            // on purpose. The shop row that drove this says "virion" on the
            // tile, so the term was buffing the wrong organism. It is gone,
            // and no host knob replaces it: the shop's bacterial row drives
            // `GlycocalyxLevel`, which is grazing damage from LARGE
            // bacteria, a different mechanic for a different enemy.
            if (tissueGrid.IsHealthyHost(CurrentCoarse) &&
                Random.value < InvasionTuning.IntracellularEntryChance * VirulenceScale &&
                tissueGrid.TryInfect(CurrentCoarse, this, currentTime))
            {
                tissueGrid.ReleaseOccupant(CurrentCoarse, this);
                IsIntracellular = true;
                infectionStartTime = currentTime;
                lastReplicationTime = currentTime;
                broodCount = 0;
                ApplyRestColorForCurrentClass();
                return;
            }

            StepMotile(currentTime);
        }

        /// <summary>
        /// The drained host cell dies and the brood spills out. This
        /// bacterium survives as the first member; the rest are fresh spawns
        /// through <see cref="onSpawnNear"/>, capped at
        /// InvasionTuning.IntracellularMaxBrood total.
        ///
        /// Detach-before-kill, same reason as everywhere else: `KillHostCell`
        /// notifies its resident, and the resident is this bacterium.
        /// `ReleaseIntracellular` drops the link first so the kill has no one
        /// to notify, then this method finishes putting the bacterium back on
        /// the occupant layer itself.
        /// </summary>
        private void BurstBrood(float currentTime)
        {
            var at = CurrentCoarse;

            tissueGrid.ReleaseIntracellular(at);   // Infected -> Healthy, drop the resident link
            tissueGrid.KillHostCell(at, Species);  // Healthy -> Dead + debris (this species' antigen), no one to notify
            IsIntracellular = false;

            // I am back on the occupant layer of the now-dead cell. A fresh
            // Dead cell's occupant slot is free; if something raced in, fall
            // back to StepMotile next tick rather than being owned by neither
            // layer.
            tissueGrid.TryClaimOccupant(at, this, currentTime);
            ApplyRestColorForCurrentClass();

            int total = Mathf.Clamp(broodCount, 1, Mathf.Max(1, InvasionTuning.IntracellularMaxBrood));
            for (int i = 0; i < total - 1; i++)
            {
                if (onSpawnNear == null || !onSpawnNear(at, Species, false, currentTime)) break;
            }
            broodCount = 0;
        }

        private void StepMotile(float currentTime)
        {
            // A large bacterium grazes the ground it stands on
            // (GAME_DESIGN.md section 4a: it "kills and directly occupies").
            // Reconciled with section 1c's two-layer model as damage over
            // time rather than instant replacement -- see
            // InvasionTuning.LargeBacteriumHostDamagePerStep.
            if (Class == PathogenClass.LargeBacterium)
            {
                // Sprint 29: the MUC17 glycocalyx shop row blunts grazing,
                // and blunts it MORE where the wall is already inflamed.
                tissueGrid.DamageHostCell(CurrentCoarse,
                    InvasionTuning.LargeBacteriumHostDamagePerStep * VirulenceScale
                        * HostDefence.GrazeDamageMultiplier(board, CurrentCoarse), Species);
            }

            StepTissue();
        }

        private void StepTissue()
        {
            int count = 0;
            float total = 0f;

            void Consider(int deltaAxis, int deltaCross, float weight)
            {
                if (weight <= 0f) return;
                int axisIndex = board.AxisIndex(CurrentCoarse) + deltaAxis;
                int crossIndex = board.CrossIndex(CurrentCoarse) + deltaCross;
                if (!board.InAxisBounds(axisIndex) || !board.InCrossBounds(crossIndex)) return;

                var band = board.BandAtAxisIndex(axisIndex);
                bool reachesBase = band == BoardBand.Base;
                if (band == BoardBand.Lumen) return;

                var candidate = board.CoarseFromAxis(axisIndex, crossIndex);
                if (!reachesBase && !tissueGrid.IsOccupantFree(candidate)) return;

                advanceCandidates[count] = candidate;
                advanceWeights[count] = weight;
                advanceReachesBase[count] = reachesBase;
                total += weight;
                count++;
            }

            // -1 on the AXIS is "toward the base," always. Never a column
            // decrement -- see the class comment.
            Consider(-1, 0, InvasionTuning.AdvanceBaseWeight);
            Consider(0, -1, InvasionTuning.AdvanceLateralWeight);
            Consider(0, +1, InvasionTuning.AdvanceLateralWeight);
            Consider(+1, 0, InvasionTuning.AdvanceAwayWeight);

            if (count == 0 || total <= 0f) return; // held -- no legal step

            float pick = Random.value * total;
            int chosen = count - 1;
            float running = 0f;
            for (int i = 0; i < count; i++)
            {
                running += advanceWeights[i];
                if (pick <= running) { chosen = i; break; }
            }

            if (advanceReachesBase[chosen])
            {
                ReachBase();
                return;
            }

            tissueGrid.ReleaseOccupant(CurrentCoarse, this);
            if (!tissueGrid.TryClaimOccupant(advanceCandidates[chosen], this, infectionStartTime))
            {
                // Should be unreachable (freshness was checked above and this
                // is single-threaded), but never leave a live pathogen
                // unowned: take the old slot back.
                tissueGrid.TryClaimOccupant(CurrentCoarse, this, infectionStartTime);
                return;
            }

            CurrentCoarse = advanceCandidates[chosen];
            Current = board.CoarseCenterFine(CurrentCoarse);
            MoveTo(board.CoarseToWorldCenter(CurrentCoarse), InvasionTuning.TissueStepIntervalSeconds);
        }

        /// <summary>
        /// SPRINT_PLAN.md item 9: a pathogen that reaches the base band
        /// despawns and increments a counter, and that is deliberately ALL
        /// it does. The 100-life pool and the real lose condition are Sprint
        /// 5 (GAME_DESIGN.md section 6c).
        /// </summary>
        private void ReachBase()
        {
            if (tally != null) tally.ReachedBase++;
            OnReachedBase?.Invoke(board.CoarseToWorldCenter(CurrentCoarse)); // Sprint 15: acute breach flash
            tissueGrid.ReleaseOccupant(CurrentCoarse, this);
            State = PathogenState.Cleared;
            onExit?.Invoke(this);
        }

        private static PathogenSpecies PickRandomSpecies()
        {
            float r = Random.value;
            if (r < VirusChance) return PathogenSpecies.GenericVirus;
            if (r < VirusChance + BacteriumChance) return PathogenSpecies.GenericIntracellularBacterium;
            return PathogenSpecies.GenericLargeBacterium;
        }

        private void SetHealthForClass()
        {
            MaxHealth = Class == PathogenClass.LargeBacterium ? LargeBacteriumMaxHealth : IntracellularMaxHealth;
            Health = MaxHealth;
        }

        /// <summary>Rolls this agent's virus species traits (GAME_DESIGN.md
        /// §4b) once, when Class is set. A non-virus clears them.
        ///
        /// **Sprint 34: the ROSTER chooses the spread mode.** §4b always said
        /// budding vs contact-chain was "per-species"; this was a per-spawn
        /// coin flip, and the comment here admitted "there is no species
        /// roster yet". There has been one since Sprint 24. A species that
        /// leaves <see cref="SpeciesProfile.Exit"/> unspecified still rolls,
        /// so the generics are unchanged.</summary>
        private void AssignVirusTraits()
        {
            var exit = SpeciesRoster.Get(Species).Exit;
            virusBuds = Class == PathogenClass.IntracellularVirus
                        && (exit == ViralExit.Budding
                            || (exit == ViralExit.Unspecified
                                && Random.value < InvasionTuning.VirusBuddingSpeciesChance));
            lastBudTime = float.NegativeInfinity;
            burnoutRolled = false;
            willBurnOut = false;
            burnoutTime = 0f;
            var h = SpreadOffsets[1 + Random.Range(0, 4)]; // a random cardinal to seed the momentum walk
            lastHeadingAxis = h.axis;
            lastHeadingCross = h.cross;
        }

        /// <summary>GAME_DESIGN.md section 4a: intracellular pathogens are
        /// "visible as the host cell, not itself"; large bacteria are
        /// "visible as itself, no disguise." Applies only once a pathogen is
        /// IN TISSUE -- in the lumen and on the wall there is no host cell to
        /// hide inside, so every class is drawn as itself there. See
        /// docs/ENGINE_STATUS.md for why intracellular classes disable the
        /// sprite outright rather than tinting it to HostColor.
        ///
        /// **Sprint 5 made this a question about the LAYER, not the class.**
        /// Sprint 2-4 hid both intracellular classes permanently, because
        /// there was no such thing as being outside a cell. There is now: an
        /// intracellular bacterium walking between hosts and a free virus
        /// particle are both extracellular, both on the occupant layer, and
        /// both visible as themselves -- which is exactly what section 1b
        /// step 4's "biased when out, hidden when in" asks for. Hiding is
        /// now driven by <see cref="IsIntracellular"/>.</summary>
        private void ApplyRestColorForCurrentClass()
        {
            ApplySpeciesVisual();
        }

        /// <summary>
        /// **Sprint 35: the one place that decides what this organism looks
        /// like.** Three call sites used to answer it independently from
        /// <see cref="PathogenClass"/> -- spawn, wall adhesion, and the
        /// hide-in-tissue rule -- which is how a species could have a sprite
        /// nothing ever selected.
        ///
        /// Keeps every existing rule intact: an intracellular pathogen is
        /// drawn as the host cell rather than itself (§4a), so its own
        /// renderer is disabled; everything extracellular is visible as
        /// itself on the occupant layer (§1b step 4).
        /// </summary>
        private void ApplySpeciesVisual()
        {
            restColor = IsIntracellular
                ? BoardRenderer.InfectedHostColor
                : ImmunologyTD.Rendering.Palette.ForSpecies(Species);
            if (sr == null) return;
            sr.color = restColor;
            sr.enabled = !IsIntracellular;
            sr.sprite = ImmunologyTD.Rendering.SpriteShapes.ForSpecies(Species, Form);
            ApplyVisualScale();
        }

        /// <summary>
        /// Which of its forms this organism is currently drawn in
        /// (`ROSTER_EXPANSION_SPEC.md` §5.4). Public and settable only from
        /// here: a form is a consequence of the organism's state, never a
        /// cosmetic choice a caller makes.
        /// </summary>
        public PathogenForm Form { get; private set; }

        /// <summary>Re-evaluates the form from the organism's state and
        /// redraws if it changed. A/E E. coli raises its actin pedestal on
        /// intimate attachment and loses it when it is flushed back into
        /// the flow, which is the only shipped two-form organism and the
        /// reason this path exists at all rather than waiting for the
        /// four specified ones.</summary>
        private void RefreshForm()
        {
            var want = SpeciesRoster.Get(Species).AnchorsWhenAdhered && State == PathogenState.AtInterface
                ? PathogenForm.Alternate
                : PathogenForm.Primary;
            if (want == Form) return;
            Form = want;
            ApplySpeciesVisual();
        }

        /// <summary>
        /// What an ESTABLISHED viral infection does each tick (GAME_DESIGN.md
        /// §4a / §4b): maybe spontaneously burn out, otherwise spread -- by
        /// budding a free virion every interval (a growing disk) or, for a
        /// contact-chain species, infecting one neighbour once (a snake). A
        /// FREE virion's behaviour is <see cref="StepVirus"/>'s job, not
        /// this. Called from SimulationTick and directly by a harness.
        /// </summary>
        /// <summary>
        /// Sprint 41: the single-argument form every harness uses. It stands
        /// for exactly ONE reference frame, which is what a bare
        /// `TickCombat(t)` has always meant, so every existing harness keeps
        /// its previous behaviour to the bit.
        /// </summary>
        public void TickCombat(float currentTime) =>
            TickCombat(currentTime, HostDefence.ReferenceFrameSeconds);

        public void TickCombat(float currentTime, float deltaTime)
        {
            if (State != PathogenState.InTissue) return;
            if (Class != PathogenClass.IntracellularVirus) return;
            if (!IsIntracellular) return;

            // Spontaneous burn-out (§4b): a fraction of infections exhaust
            // and die loud on their own. Rolled once, on the first tick past
            // establishment.
            if (!burnoutRolled)
            {
                burnoutRolled = true;
                // Sprint 34: a non-lytic releaser does not burst. Rotavirus
                // sheds ~all of its progeny without lysing the cell, so its
                // focus is NOT self-limiting by burn-out -- it is self-
                // limiting by the crypt repaving under its villus-tip
                // tropism. See SpeciesProfile.NonLyticReleaseFraction.
                float lytic = 1f - Mathf.Clamp01(
                    SpeciesRoster.Get(Species).NonLyticReleaseFraction);
                if (Random.value < InvasionTuning.VirusBurnoutChance * lytic)
                {
                    willBurnOut = true;
                    burnoutTime = currentTime + Random.Range(
                        InvasionTuning.VirusBurnoutMinSeconds, InvasionTuning.VirusBurnoutMaxSeconds);
                }
            }
            if (willBurnOut && currentTime >= burnoutTime)
            {
                BurnOut(currentTime);
                return;
            }

            TickEnterotoxin(currentTime);

            // Sprint 29 -- the dsRNA sensor shop row. The infected cell
            // recognises replicating RNA and kills itself before the virus
            // finishes. APOPTOTIC, so the tissue recovers: the executioner
            // here is OAS/RNase L via caspase-3, not a necrotic burst.
            // Sprint 41: scaled by the frame length, not once per rendered
            // frame. See HostDefence.DsRnaSelfDestructChanceFor -- this row's
            // strength used to rise with the player's refresh rate.
            float selfDestruct = HostDefence.DsRnaSelfDestructChanceFor(deltaTime);
            if (selfDestruct > 0f && Random.value < selfDestruct)
            {
                var at = CurrentCoarse;
                tissueGrid.KillHostCell(at, Species, apoptotic: true);
                return;
            }

            if (currentTime - infectionStartTime < IncubationSeconds) return;

            // Sprint 30: dissemination comes AFTER incubation. Placing it
            // before the gate let a virus on the basal row break through in
            // the dissemination delay alone, skipping incubation entirely
            // and making viruses far faster than the design intends --
            // caught by Sprint30Verification on its first run.
            if (TickDissemination(currentTime)) return;

            if (virusBuds)
            {
                if (currentTime - lastBudTime < InvasionTuning.VirusBuddingIntervalSeconds) return;
                lastBudTime = currentTime;
                // asFreeParticle: true -- the virion is dropped ON this
                // infected cell and floats off (StepVirus), it does not
                // instantly infect a neighbour.
                onSpawnNear?.Invoke(CurrentCoarse, Species, true, currentTime); // Sprint 24: buds ITS OWN species
                return;
            }

            // Sprint 30: a spread BUDGET, not a one-hop flag. One hop ever
            // meant a focus reached two cells and stopped, which is why a
            // virus that breached the wall just sat there.
            if (spreadsUsed >= InvasionTuning.VirusSpreadBudget) return;
            if (currentTime - lastSpreadAttemptTime < SpreadRetryIntervalSeconds) return;
            lastSpreadAttemptTime = currentTime;
            if (onSpawnNear != null && onSpawnNear(CurrentCoarse, Species, false, currentTime))
            {
                spreadsUsed++;
            }
        }

        /// <summary>
        /// Sprint 30 -- **dissemination**, the only way a virus reaches the
        /// base.
        ///
        /// An intracellular virus cannot walk: it has no movement code at
        /// all, by design (§4b -- its spread is TickCombat's job). Before
        /// this, that meant it also had no path to the base, so a virus
        /// could never cost the player a life however long it was left
        /// alone. A diagnostic found zero of 150 viruses reaching the base
        /// from tissue, against 150 of 150 bacteria.
        ///
        /// The honest mechanism is not to make virions walk, but to model
        /// what actually threatens a host: a focus that reaches the BASAL
        /// side of the epithelium crosses out of it and into the body. So
        /// an infected cell sitting in the basal ZONE of the tissue band
        /// disseminates after a visible delay.
        ///
        /// Sprint 41 widened that zone from one row to
        /// <see cref="InvasionTuning.VirusDisseminationDepthCells"/>. The
        /// one-row version was correct biology placed at an unreachable
        /// distance: measured 51/60 dissemination when seeded on the row,
        /// and ~90 seconds of wholly unanswered marching to get there.
        ///
        /// The delay is the point. It gives a cytotoxic cell arriving late
        /// something to save, which is exactly the tension the knowledge
        /// ladder is supposed to create.
        /// </summary>
        private bool TickDissemination(float currentTime)
        {
            if (!IsIntracellular) return false;

            // Sprint 41: the dissemination ZONE, not the single base-most
            // row. Sprint 30's one-row gate was 12 rows from where a focus
            // starts, so nothing ever reached it in a live round -- see
            // `InvasionTuning.VirusDisseminationDepthCells` for the measured
            // numbers and why the zone is the honest fix.
            int zoneDepth = Mathf.Max(1, InvasionTuning.VirusDisseminationDepthCells);
            if (board.AxisIndex(CurrentCoarse)
                > board.TissueBaseEdgeAxisIndex + zoneDepth - 1) return false;

            if (disseminatingSince < 0f)
            {
                disseminatingSince = currentTime;
                return false;
            }
            if (currentTime - disseminatingSince < InvasionTuning.VirusDisseminationSeconds) return false;

            // Through. The host cell is left dead behind it.
            var at = CurrentCoarse;
            tissueGrid.ReleaseIntracellular(at);
            tissueGrid.KillHostCell(at, Species);
            IsIntracellular = false;
            if (tally != null) tally.ReachedBase++;
            // Sprint 39: this path charged a life and drew nothing. There are
            // two ReachedBase++ sites and only ReachBase fired the Sprint 15
            // breach flash, so an intracellular focus crossing the basal row
            // dropped the lives counter with no event anywhere on screen --
            // which reads as the counter being broken rather than as damage.
            OnReachedBase?.Invoke(board.CoarseToWorldCenter(at));
            State = PathogenState.Cleared;
            onExit?.Invoke(this);
            return true;
        }

        /// <summary>When this infection first sat in the base-most tissue
        /// row. -1 until then.</summary>
        private float disseminatingSince = -1f;

        /// <summary>Daughter infections seeded so far.</summary>
        private int spreadsUsed;

        /// <summary>
        /// Sprint 24 -- **rotavirus NSP4**, a genuine viral enterotoxin.
        ///
        /// An infected cell damages its HEALTHY neighbours without infecting
        /// them. That is the mechanic worth having: rotavirus damage outruns
        /// rotavirus infection, so the visible harm is wider than the
        /// visible infection, and a player who clears only the cells that
        /// look infected is always a step behind.
        ///
        /// It also composes with the tropism above in a way neither trait
        /// has alone: the toxin reaches cells the virus itself is forbidden
        /// to enter, so damage creeps toward the crypt that the infection
        /// can never occupy.
        ///
        /// Species with no enterotoxin fall out on the first line.
        /// </summary>
        private void TickEnterotoxin(float currentTime)
        {
            float dose = Profile.EnterotoxinNeighbourDamage;
            if (dose <= 0f) return;
            if (currentTime - lastEnterotoxinTime < EnterotoxinIntervalSeconds) return;
            lastEnterotoxinTime = currentTime;

            for (int i = 0; i < FineCoord.VonNeumannOffsets.Length; i++)
            {
                var off = FineCoord.VonNeumannOffsets[i];
                var n = new CoarseCoord(CurrentCoarse.Column + off.Column, CurrentCoarse.Row + off.Row);
                if (!tissueGrid.IsHostGround(n)) continue;
                // Only living, uninfected cells -- the toxin acts on
                // bystanders. An already-infected neighbour has its own
                // problems and an already-dead one cannot be poisoned.
                if (tissueGrid.GetHostState(n) != HostState.Healthy) continue;
                tissueGrid.DamageHostCell(n, dose * VirulenceScale, Species);
            }
        }

        /// <summary>Seconds between enterotoxin pulses.</summary>
        private const float EnterotoxinIntervalSeconds = 0.5f;
        private float lastEnterotoxinTime = float.NegativeInfinity;

        /// <summary>
        /// A viral infection that has run its course kills its own host cell
        /// loudly (§4b: "the cell exhausts, dies loud, and spills its
        /// virions + debris") and this virus spills back out as a free
        /// virion. Detach-before-kill, same as everywhere.
        /// </summary>
        private void BurnOut(float currentTime)
        {
            var at = CurrentCoarse;
            tissueGrid.ReleaseIntracellular(at);
            tissueGrid.KillHostCell(at, Species); // this species' antigen in the debris
            IsIntracellular = false;
            freeSinceTime = currentTime;
            spreadsUsed = 0;
            disseminatingSince = -1f;
            tissueGrid.TryClaimOccupant(at, this, currentTime);
            ApplyRestColorForCurrentClass();
            // Spill one more free virion alongside this one.
            onSpawnNear?.Invoke(at, Species, true, currentTime);
        }

        /// <summary>
        /// Flat per-contact damage, called by SearchUnit.CheckContact.
        ///
        /// **Sprint 4 narrowed the guard from `Adhered` to
        /// <see cref="PathogenState.InTissue"/>.** A pathogen in the lumen
        /// or colonising the wall cannot be attacked -- GAME_DESIGN.md
        /// section 1a states that outright for the lumen, and the wall is
        /// the epithelial barrier, outside the tissue the immune cells walk.
        /// See docs/TEAM_RETRO.md: making the wall attackable would need
        /// multi-occupancy contact detection, which is Sprint 5's TissueGrid
        /// rewrite, and the mechanic this sprint is proving is the burst,
        /// not the siege.
        ///
        /// **Sprint 6 (GAME_DESIGN.md §4b): ordinary damage cannot touch an
        /// intracellular pathogen.** While `IsIntracellular` this is a
        /// no-op -- a macrophage grinding on the cell does nothing, a
        /// neutrophil's degranulation burst does nothing *to the pathogen*
        /// directly (it still hits the host cell via `DamageHostCell`, and
        /// if that kills the cell this pathogen dies through
        /// `OnHostCellDestroyed`). The only thing that reaches an
        /// intracellular infection on purpose is the stress-sense roll
        /// (`SearchUnit.CheckStressSense` -> `KillHostCell`) or it running
        /// its course.
        ///
        /// Kill attribution is unchanged from Sprint 3: exactly one unit is
        /// ever credited, whoever's hit crosses zero, credited before
        /// clearing (which can pool this instance). A null source stays
        /// legal and always will.
        /// </summary>
        public void ReceiveDamage(float amount, SearchUnit source)
        {
            if (State != PathogenState.InTissue) return;
            if (IsIntracellular) return; // hidden inside a host cell -- §4b
            contactFlashTimer = 0.25f;
            // "Easier for immune cells to deal with" -- applied HERE, in
            // tissue, and nowhere in the lumen. Secretory IgA is the
            // non-inflammatory isotype: it does not fix complement and the
            // lumen has no patrolling phagocytes to hand anything to. The
            // gut's own answer out there is flush, not eat.
            // See docs/IGA_REFERENCE.md claim 2.
            if (IsCoated) amount *= IgaTuning.TissueDamageTakenMultiplier;
            Health -= amount;
            if (Health > 0f) return;

            if (source != null) source.RegisterKill();
            // Sprint 41: its antigen is now free to drain to the node even
            // with no dendritic cell involved. See KnowledgeHooks.
            ImmunologyTD.Adaptive.KnowledgeHooks.ReportAntigenRelease(Species);
            ClearFromCombat();
        }

        /// <summary>
        /// An **extracellular** pathogen (occupant layer) cleared by ordinary
        /// combat damage. State goes first so a re-entrant path stops at the
        /// guard. The intracellular case does not come through here any more
        /// (§4b) -- an intracellular pathogen leaves via
        /// <see cref="OnHostCellDestroyed"/> when its host cell is killed
        /// (stress-sense roll, drain-death, or collateral), never through
        /// `ReceiveDamage`.
        /// </summary>
        private void ClearFromCombat()
        {
            State = PathogenState.Cleared;
            tissueGrid.ReleaseOccupant(CurrentCoarse, this);
            onExit?.Invoke(this);
        }

        /// <summary>
        /// The host cell this pathogen was living inside has just been
        /// destroyed, so this pathogen dies with it -- an intracellular
        /// infection cannot outlive its host (GAME_DESIGN.md section 4a:
        /// clearing an intracellular infection is destructive by nature,
        /// because the only way to reach it is through the cell).
        ///
        /// Called by TissueGrid.KillHostCell, which has ALREADY detached
        /// this agent from the host layer before calling -- deliberately, so
        /// that nothing here calls back into the grid and finds a
        /// half-updated cell. That is why this does not release anything: it
        /// only tears down its own state and returns to the pool.
        /// </summary>
        public void OnHostCellDestroyed()
        {
            if (State == PathogenState.Cleared) return;
            State = PathogenState.Cleared;
            IsIntracellular = false;
            // Sprint 41: killing an infected cell is the OTHER drain route
            // the Director named. It belongs here rather than on
            // `TissueGrid.KillHostCell`'s antigen argument, because
            // `SearchUnit`'s stress-sense kill deliberately passes that
            // argument null (an apoptotic kill leaves little debris behind)
            // and this trickle should not quietly change the debris/DC
            // pipeline that argument drives.
            ImmunologyTD.Adaptive.KnowledgeHooks.ReportAntigenRelease(Species);
            onExit?.Invoke(this);
        }

        private void Exit()
        {
            State = PathogenState.Cleared;
            onExit?.Invoke(this);
        }

        // ------------------------------------------------------------------
        // Visual helpers
        // ------------------------------------------------------------------

        private void SnapTo(Vector3 world)
        {
            moveStartWorld = moveEndWorld = world;
            moveElapsed = moveDuration = 0f;
            transform.position = world;
        }

        private void MoveTo(Vector3 world, float durationSeconds)
        {
            moveStartWorld = transform.position;
            moveEndWorld = world;
            moveElapsed = 0f;
            moveDuration = Mathf.Max(0.0001f, durationSeconds);
        }

        private void LateUpdate()
        {
            if (sr == null) return;
            if (contactFlashTimer > 0f)
            {
                contactFlashTimer -= Time.deltaTime;
                sr.color = Color.Lerp(restColor, FlashColor, contactFlashTimer / 0.25f);
            }
            else if (sr.color != restColor)
            {
                sr.color = restColor;
            }
        }

        /// <summary>Called by PathogenSpawner just before returning this
        /// instance to the pool. Every exit path funnels through onExit, so
        /// this is the single place stale state is cleared.</summary>
        public void ResetForPool()
        {
            State = PathogenState.Cleared;
            board = null;
            tissueGrid = null;
            gutWall = null;
            tally = null;
            onSpawnNear = null;
            onExit = null;
            InterfacePosition = -1;
            WallS = 0f;
            WallD = 0f;
            IsCoated = false;
            ClumpId = -1;
            DivideAt = float.PositiveInfinity;
            PlaqueIndex = -1;
            adhesionRefractoryUntil = float.NegativeInfinity;
            contactFlashTimer = 0f;
            spreadsUsed = 0;
            disseminatingSince = -1f;
            lastSpreadAttemptTime = float.NegativeInfinity;
            lastReplicationTime = 0f;
            broodCount = 0;
            virusBuds = false;
            lastBudTime = float.NegativeInfinity;
            burnoutRolled = false;
            willBurnOut = false;
            burnoutTime = 0f;
            IsIntracellular = false;
            stepTimer = 0f;
            moveElapsed = moveDuration = 0f;
            Health = 0f;
            MaxHealth = 0f;
        }
    }
}
