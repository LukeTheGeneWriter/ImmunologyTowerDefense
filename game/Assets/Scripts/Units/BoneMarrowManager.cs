using System.Collections.Generic;
using UnityEngine;
using ImmunologyTD.Grid;
using ImmunologyTD.Pooling;
using ImmunologyTD.Rendering;
using ImmunologyTD.Adaptive;

namespace ImmunologyTD.Units
{
    /// <summary>
    /// Sprint 27 adds <see cref="Fatty"/>: a niche that exists in the bone
    /// but has not been reconverted to haematopoietic marrow yet.
    ///
    /// It is a real state rather than "slot doesn't exist" so the pads can
    /// be drawn from the first frame. The player sees the unused capacity
    /// sitting in the bone before they can afford it, which is how the
    /// mechanic teaches itself -- and it is what marrow reconversion
    /// actually looks like: G-CSF drives fatty marrow back to cellular in
    /// patchy expansions, one region at a time.
    /// </summary>
    public enum BoneMarrowSlotState { Empty, Placed, Fatty }

    /// <summary>
    /// Sprint 2's real bone-marrow placement, replacing Sprint 1's
    /// random-fine-coord debug spawn (GameBootstrap.SpawnUnits, now gone --
    /// see docs/TEAM_RETRO.md's Sprint 1 note on that being an explicit
    /// stand-in, not a design decision). A small number of slots
    /// (BoneMarrowSlotCount) sit in their own visually distinct compartment
    /// below the tissue board (GAME_DESIGN.md section 1). An empty slot is
    /// clickable (BoneMarrowSlot.OnMouseDown); clicking *selects* it
    /// (Sprint 16: SelectedSlotIndex) and the UI layer floats a picker or an
    /// upgrade panel at it -- this class no longer draws either.
    /// Once placed, a slot is a persistent progenitor tower that
    /// periodically emits a unit of that kind from the blood-side edge
    /// (GAME_DESIGN.md section 2a's rung-1 uniform entry: "cells
    /// extravasate at random points along the vessel") -- no ATP cost this
    /// sprint (SPRINT_PLAN.md: placement is free).
    ///
    /// **Sprint 3: population homeostasis (GAME_DESIGN.md section 6d).**
    /// Sprint 2's tower emitted forever and nothing ever despawned, so the
    /// active unit count grew without bound -- the problem Sprint 3 exists
    /// to fix. A tower is now bounded two ways at once, deliberately, each
    /// doing a different job:
    ///
    ///  - **Emission rate** (EmissionIntervalSeconds, unchanged from
    ///    Sprint 2) -- one new cell per interval at most, which is the
    ///    tower's DPS cap. Kept as an independent second cap specifically so
    ///    a tower whose whole population just died cannot burst back to
    ///    full instantly.
    ///  - **Max active children** (new) -- a hard ceiling on how many of a
    ///    tower's OWN children are alive at once. At the ceiling the tower
    ///    stops emitting even if its timer has elapsed, until a child dies.
    ///    Per-tower, NOT systemic: an explicit break from real
    ///    hematopoiesis (which is G-CSF-regulated body-wide), made because
    ///    it is what gives a future per-tower upgrade something to attach
    ///    to. Do not "fix" this back toward biological accuracy without
    ///    reading GAME_DESIGN.md section 6d first.
    ///
    /// Each tower owns a mutable UnitLifecycleTuning seeded from its kind's
    /// UnitProfile defaults at placement; GetTuning(index) hands it out so a
    /// future upgrade is one field write and nothing more.
    ///
    /// Tick(float deltaTime) -- not an implicit Update() reading
    /// UnityEngine.Time -- is the actual emission-timer logic, matching the
    /// project's established pattern (TissueGrid/CytokineField/Chemotaxis)
    /// of taking explicit time so a headless verification harness can drive
    /// the real production method (see Assets/Editor/LifecycleVerification.cs).
    /// Update() just calls Tick(Time.deltaTime).
    /// </summary>
    public class BoneMarrowManager : MonoBehaviour
    {
        private class Slot
        {
            public BoneMarrowSlotState State;
            public UnitKind Kind;
            public float EmissionTimer;
            public SpriteRenderer Visual;
            public Vector3 WorldPosition;

            /// <summary>This tower's own mutable lifecycle numbers, seeded
            /// from the kind's UnitProfile defaults at PlaceTower time. A
            /// future upgrade writes here and nothing else.</summary>
            public UnitLifecycleTuning Tuning;

            /// <summary>This tower's currently-alive children. A list rather
            /// than a bare counter so the HUD, the verification harness, and
            /// any future "recall your cells" mechanic can actually reach
            /// them. Bounded by Tuning.MaxActiveChildren (10 by default), so
            /// the O(n) Remove on despawn is trivially cheap.</summary>
            public readonly List<SearchUnit> Children = new List<SearchUnit>();

            /// <summary>Sprint 8: for the two ADAPTIVE kinds, children are
            /// DendriticCell / Lymphocyte GameObjects owned by
            /// AdaptiveDirector, not SearchUnits. Tracked here only so the
            /// per-tower MaxActiveChildren cap and the round boundary have a
            /// count / a list. Empty for innate towers.</summary>
            public readonly List<GameObject> AdaptiveChildren = new List<GameObject>();

            /// <summary>Cached despawn callback handed to every child this
            /// tower emits -- built once at placement so emission allocates
            /// no closure per unit (GAME_DESIGN.md section 8).</summary>
            public System.Action<SearchUnit> OnChildDespawned;

            /// <summary>Sprint 16: placeholder per-tower upgrade levels, one
            /// entry per row of this kind's roster
            /// (<c>ImmunologyTD.UI.ProgenitorUpgradeCatalog</c>). Sprint 11
            /// had a single int here because there was a single unnamed
            /// "upgrade"; the roster gives each row its own level and its own
            /// price curve. Still §6d placeholders -- buying spends ATP,
            /// bumps an entry, and touches nothing in the simulation.
            /// Allocated at PlaceTower time, when the kind is known.</summary>
            public int[] UpgradeLevels = System.Array.Empty<int>();

            /// <summary>Sprint 18: the per-tower upgrade layer for an
            /// ADAPTIVE tower (null for innate -- their upgrades write
            /// <see cref="Tuning"/>). Handed by reference to every DC /
            /// helper-T this tower emits, same live-reference rule as the
            /// innate kinds.</summary>
            public AdaptiveUnitTuning AdaptiveTuning;

            /// <summary>Sprint 16: the board-side half of the selection
            /// (UI_DESIGN.md §4). A thin ring drawn over the niche, breathing
            /// slowly, so the floating panel is visibly *about* this slot.
            /// Built for every slot at Initialize and disabled; only ever one
            /// is on at a time.</summary>
            public SpriteRenderer Rim;

            /// <summary>Sprint 21 (COSMETIC_PASS_SPEC.md §1.2): what stands
            /// on the pad -- a "+" while empty, the unit's own sprite in its
            /// own colour once placed. The pad itself stays steel either way
            /// (the Kingdom Rush "tower built here" read), where Sprint 16
            /// painted the whole socket the kind's colour.</summary>
            public SpriteRenderer Glyph;
        }

        /// <summary>The two adaptive kinds emit their own agent types via
        /// <see cref="AdaptiveDirector"/> rather than a SearchUnit.</summary>
        /// <summary>
        /// **Sprint 23 split this predicate, because the cytotoxic T cell is
        /// the first kind that breaks it.** It used to mean two unrelated
        /// things at once: "lives in the lymph node and has no tissue
        /// profile" (at the emission path) and "needs the adaptive subsystem
        /// to exist" (at the placement path). A CTL is adaptive AND a
        /// tissue-roaming searcher, so one bool could not answer both.
        ///
        /// Kept as a wrapper for <see cref="IsNodeResident"/>'s old callers;
        /// **do not reintroduce it as the gate for anything else.**
        /// </summary>
        public static bool IsAdaptive(UnitKind k) => IsNodeResident(k);

        /// <summary>Lives in the lymph node compartment and is emitted
        /// through <c>AdaptiveDirector</c>, not into tissue. These are the
        /// kinds with no <see cref="UnitProfile"/>.</summary>
        public static bool IsNodeResident(UnitKind k) =>
            k == UnitKind.DendriticCell || k == UnitKind.HelperT;

        /// <summary>Cannot emit until this species' knowledge clears its
        /// rung (GAME_DESIGN.md §5). **Orthogonal to residency**: a CTL is
        /// gated and tissue-roaming; a dendritic cell is node-resident and
        /// ungated; a gamma-delta T cell is neither -- it is tissue-resident
        /// and needs no priming, which is exactly why §4 calls it "the one T
        /// cell that can exist on the board before the lymph node is
        /// online"; an NK/ILC1 is innate and ungated by the Director's
        /// 2026-10-25 ruling.</summary>
        public static bool IsKnowledgeGated(UnitKind k) =>
            k == UnitKind.CytotoxicT || k == UnitKind.PlasmaCell;

        /// <summary>Sprint 15: fired with the emitting slot's world position
        /// each time a progenitor emits a child, so the base compartment
        /// renderer can bud a "cell born" mote in the marrow (one puff per
        /// real emission, per the Director). Cosmetic, process-global,
        /// null-safe in harnesses -- same pattern as EconomyHooks.PayForKill.</summary>
        public static System.Action<Vector3> OnCellEmitted;

        /// <summary>Seconds between emissions from a placed tower. A
        /// judgment call, not specified by SPRINT_PLAN.md -- see
        /// docs/TEAM_RETRO.md. Chosen slower than PathogenSpawner's 2.5s
        /// spawn interval since a player can place several towers at once
        /// (each one emitting independently), but fast enough that placing
        /// a tower and watching it work reads within a few seconds.
        ///
        /// Sprint 3 keeps this exactly as it was, per SPRINT_PLAN.md item 2
        /// -- it is the second, independent cap.</summary>
        public const float EmissionIntervalSeconds = 4f;

        /// <summary>How many upgrade rows every tower carries. The *content*
        /// of those rows is the UI layer's
        /// <c>ProgenitorUpgradeCatalog</c> (names, effect text, prices, per-
        /// row caps); the model only needs to know how many counters to
        /// allocate, and keeping the number here is what stops the manager
        /// from having to reach up into the UI to place a tower.
        ///
        /// **Sprint 39: this was 3, and the claim that used to sit here --
        /// "every kind's roster is three rows deep; the catalog asserts it
        /// matches" -- was false in both halves.** The helper T cell has
        /// FOUR rows (its "Memory T cells" row, added Sprint 36), and no
        /// assert existed anywhere: the only harness touching row counts
        /// checked `n > 0` (Sprint29Verification). So every helper-T slot
        /// allocated three counters, <see cref="UpgradeTower"/> rejected
        /// row 3 at the bounds check before charging, and the panel still
        /// drew a 50-ATP BUY button that did nothing, forever -- taking
        /// `MemoryRecallLevel`, `AdaptiveTuning.MemoryRecallBonus` and the
        /// whole recall branch in LymphNode down with it.
        ///
        /// `Sprint39Verification` now asserts what the old comment only
        /// claimed: this constant is >= every kind's catalog row count.
        /// **Raise it when a kind gains a row** -- the harness will tell
        /// you, which is the whole point of it.</summary>
        public const int UpgradeRowsPerTower = 4;

        /// <summary>The selection rim's tint -- UiTheme.Accent. Duplicated
        /// as a literal rather than referenced because this is a *world*
        /// renderer in the model layer and UiTheme is the screen-space
        /// theme; a one-way dependency from UI to model is worth keeping
        /// one-way for a single colour.</summary>
        /// <summary>Sprint 21: white -- the slate rim vanished on the light board.</summary>
        private static Color SelectionRimColor => Color.white;

        private static Color EmptySlotColor => Palette.PadSteel;

        /// <summary>Sprint 27: an un-reconverted niche. Fatty marrow is
        /// literally yellow, so this is the one place on the board where the
        /// honest colour and the useful colour agree -- it reads as
        /// "dormant, not broken", clearly different from a steel build pad
        /// without looking like damage.</summary>
        private static Color FattySlotColor => Palette.MarrowFat;

        private const float EmptyGlyphScale = 0.55f;
        private const float PlacedGlyphScale = 0.70f;

        private static Sprite UnitSprite(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return ImmunologyTD.Rendering.SpriteShapes.Macrophage;
                case UnitKind.Neutrophil: return ImmunologyTD.Rendering.SpriteShapes.Neutrophil;
                case UnitKind.DendriticCell: return ImmunologyTD.Rendering.SpriteShapes.DendriteStar;
                case UnitKind.CytotoxicT: return ImmunologyTD.Rendering.SpriteShapes.CytotoxicT;
                case UnitKind.NaturalKiller: return ImmunologyTD.Rendering.SpriteShapes.NaturalKiller;
                case UnitKind.GammaDeltaT: return ImmunologyTD.Rendering.SpriteShapes.GammaDeltaT;
                case UnitKind.PlasmaCell: return ImmunologyTD.Rendering.SpriteShapes.PlasmaCell;
                default: return ImmunologyTD.Rendering.SpriteShapes.Lymphocyte;
            }
        }

        private BoardConfig board;
        private TissueGrid tissueGrid;
        private CytokineField cytokineField;

        private UnitProfile macrophageProfile;
        private PrefabPool macrophagePool;
        private UnitProfile neutrophilProfile;
        private PrefabPool neutrophilPool;

        /// <summary>Sprint 23. Every TISSUE-roaming kind's profile and pool,
        /// keyed by kind.
        ///
        /// **This replaces a pair of binary ternaries** that read
        /// `kind == Macrophage ? macrophageProfile : neutrophilProfile`.
        /// With four new kinds that was not a compile error -- it was a
        /// silent wrong answer: a cytotoxic T cell would have been handed
        /// NEUTROPHIL stats and a neutrophil sprite and nothing would have
        /// complained. <c>Sprint23Verification.RunEveryTissueKindHasItsOwnProfile</c>
        /// exists to stop that regressing.</summary>
        private readonly System.Collections.Generic.Dictionary<UnitKind, UnitProfile> tissueProfiles
            = new System.Collections.Generic.Dictionary<UnitKind, UnitProfile>();
        private readonly System.Collections.Generic.Dictionary<UnitKind, PrefabPool> tissuePools
            = new System.Collections.Generic.Dictionary<UnitKind, PrefabPool>();

        /// <summary>Sprint 23: a tissue kind registered after construction,
        /// so <see cref="Initialize"/> keeps its existing signature for the
        /// harnesses that call it with two kinds.</summary>
        public struct TissueKindRegistration
        {
            public UnitProfile Profile;
            public PrefabPool Pool;
        }

        /// <summary>The player's ATP -- placement spends from it (Sprint 7,
        /// GAME_DESIGN.md §5b/§2a). **Nullable:** a headless harness passes
        /// null and placement stays free, exactly as it was before the
        /// economy existed.</summary>
        private ImmunologyTD.Economy.AtpWallet wallet;

        /// <summary>Emission target for the two adaptive kinds. Null in a
        /// harness that only exercises the innate towers -- placing an
        /// adaptive kind is then refused.</summary>
        private AdaptiveDirector adaptive;

        private readonly List<Slot> slots = new List<Slot>();

        /// <summary>Sprint 16: the one selection concept, replacing Sprint
        /// 11's two `pending*Index` fields (UI_DESIGN.md §4). The manager
        /// owns *which slot is selected*; the UI layer owns what that looks
        /// like -- picker for an Empty slot, upgrade panel for a Placed one.
        /// The old fields encoded the presentation decision in the model,
        /// which is why the IMGUI panels had to live in here.</summary>
        public int? SelectedSlotIndex { get; private set; }

        /// <summary>The frame a slot click last changed the selection. The
        /// UI reads it to tell "the player clicked past every panel and past
        /// every slot, so clear the selection" from "the player just clicked
        /// a slot" -- OnMouseDown runs before Update in the same frame, so
        /// without the stamp a click on a slot would select and immediately
        /// deselect it.</summary>
        public int LastSelectionFrame { get; private set; } = -1;

        /// <summary>Testable hooks for headless verification (see
        /// Assets/Editor/LifecycleVerification.cs) -- the same reasoning as
        /// Chemotaxis/TissueGrid exposing explicit-time methods rather than
        /// only being observable through rendered output.</summary>
        public int EmittedCount { get; private set; }
        public FineCoord LastEmittedStart { get; private set; }
        public UnitKind LastEmittedKind { get; private set; }
        public SearchUnit LastEmittedUnit { get; private set; }

        /// <summary>Total units alive across every tower. Sprint 3's headline
        /// observable: this is the number that used to grow without bound.
        /// Shown in the HUD (HudOverlay) so the Director can watch it stay
        /// bounded rather than being asked to trust it.</summary>
        public int TotalActiveUnits
        {
            get
            {
                int total = 0;
                for (int i = 0; i < slots.Count; i++) total += slots[i].Children.Count;
                return total;
            }
        }

        public int SlotCount => slots.Count;

        public void Initialize(
            BoardConfig board, TissueGrid tissueGrid, CytokineField cytokineField,
            UnitProfile macrophageProfile, PrefabPool macrophagePool,
            UnitProfile neutrophilProfile, PrefabPool neutrophilPool,
            Vector3[] slotWorldPositions, float slotWorldSize,
            ImmunologyTD.Economy.AtpWallet wallet = null,
            AdaptiveDirector adaptive = null,
            TissueKindRegistration[] extraTissueKinds = null)
        {
            this.board = board;
            this.tissueGrid = tissueGrid;
            this.cytokineField = cytokineField;
            this.macrophageProfile = macrophageProfile;
            this.macrophagePool = macrophagePool;
            this.neutrophilProfile = neutrophilProfile;
            this.neutrophilPool = neutrophilPool;
            this.wallet = wallet;
            this.adaptive = adaptive;

            tissueProfiles.Clear();
            tissuePools.Clear();
            RegisterTissueKind(macrophageProfile, macrophagePool);
            RegisterTissueKind(neutrophilProfile, neutrophilPool);
            if (extraTissueKinds != null)
            {
                for (int k = 0; k < extraTissueKinds.Length; k++)
                {
                    RegisterTissueKind(extraTissueKinds[k].Profile, extraTissueKinds[k].Pool);
                }
            }

            for (int i = 0; i < slotWorldPositions.Length; i++)
            {
                var slotGo = new GameObject($"BoneMarrowSlot_{i}");
                slotGo.transform.SetParent(transform, false);
                slotGo.transform.position = slotWorldPositions[i];
                slotGo.transform.localScale = new Vector3(slotWorldSize, slotWorldSize, 1f);

                var sr = slotGo.AddComponent<SpriteRenderer>();
                sr.sprite = ImmunologyTD.Rendering.SpriteShapes.BuildPad; // Sprint 21 -- a steel build pad
                sr.sortingOrder = 5;
                sr.color = EmptySlotColor;

                var glyphGo = new GameObject("Glyph");
                glyphGo.transform.SetParent(slotGo.transform, false);
                glyphGo.transform.localScale = Vector3.one * EmptyGlyphScale;
                var glyph = glyphGo.AddComponent<SpriteRenderer>();
                glyph.sprite = ImmunologyTD.Rendering.SpriteShapes.PlusGlyph;
                glyph.color = new Color(1f, 1f, 1f, 0.9f);
                glyph.sortingOrder = 7;

                var col = slotGo.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;

                var comp = slotGo.AddComponent<BoneMarrowSlot>();
                comp.Init(this, i);

                // Sprint 16: the selection rim (UI_DESIGN.md §4, the hook
                // COMPARTMENT_DESIGN.md §2.4 left). A child of the slot so it
                // inherits its transform -- sortingOrder 6 puts it above the
                // niches (5) and below the agents (10).
                var rimGo = new GameObject("Rim");
                rimGo.transform.SetParent(slotGo.transform, false);
                rimGo.transform.localScale = Vector3.one * 1.22f;
                var rim = rimGo.AddComponent<SpriteRenderer>();
                rim.sprite = ImmunologyTD.Rendering.SpriteShapes.SelectRing;   // Sprint 21: the slate ring vanished on light
                rim.sortingOrder = 6;
                rim.color = SelectionRimColor;
                rim.enabled = false;

                slots.Add(new Slot
                {
                    State = BoneMarrowSlotState.Empty,
                    Visual = sr,
                    Rim = rim,
                    Glyph = glyph,
                    WorldPosition = slotWorldPositions[i],
                });
            }

            // Sprint 27: the bone is laid out at full size from the start,
            // but only the first few niches are haematopoietic. The rest are
            // fatty marrow the player can see and buy.
            UnlockedSlots = Mathf.Clamp(
                ImmunologyTD.Economy.EconomyTuning.MarrowStartingSlots, 0, slots.Count);
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].State = i < UnlockedSlots
                    ? BoneMarrowSlotState.Empty
                    : BoneMarrowSlotState.Fatty;
                RefreshSlotVisual(i);
            }
        }

        /// <summary>How many niches are reconverted and usable. Slots at or
        /// beyond this index are <see cref="BoneMarrowSlotState.Fatty"/>.</summary>
        public int UnlockedSlots { get; private set; }

        /// <summary>Niches bought beyond the starting allowance -- what the
        /// escalating price is indexed on.</summary>
        public int ReconversionsBought =>
            Mathf.Max(0, UnlockedSlots - ImmunologyTD.Economy.EconomyTuning.MarrowStartingSlots);

        /// <summary>True when there is still fatty marrow left to convert.</summary>
        public bool CanReconvert => UnlockedSlots < slots.Count;

        /// <summary>ATP for the next niche, or 0 when the bone is full.</summary>
        public int NextReconversionPrice =>
            CanReconvert
                ? ImmunologyTD.Economy.EconomyTuning.MarrowReconversionPrice(ReconversionsBought)
                : 0;

        /// <summary>Fired when a niche is reconverted, so the renderer can
        /// restyle that pad and the HUD can react.</summary>
        public event System.Action<int> SlotReconverted;

        /// <summary>
        /// Sprint 27: buy the next niche. Returns true if it happened.
        ///
        /// Deliberately converts the NEXT fatty slot in order rather than
        /// the one clicked -- the bone fills from the top down, so the
        /// player cannot leave gaps and the marrow reads as a single
        /// growing column rather than a scatter.
        /// </summary>
        public bool TryReconvertNextSlot()
        {
            if (!CanReconvert) return false;
            int price = NextReconversionPrice;
            if (wallet != null && !wallet.TrySpend(price)) return false;

            int index = UnlockedSlots;
            UnlockedSlots++;
            slots[index].State = BoneMarrowSlotState.Empty;
            RefreshSlotVisual(index);

            // Spending this much ATP should be unmistakable. Reuses the
            // "cell born" burst the marrow already plays on emission, in
            // the fat colour, so a reconversion reads as the bone coming
            // alive at that spot rather than as a new kind of event.
            ImmunologyTD.Rendering.DegranulationFlash.Play(
                slots[index].WorldPosition,
                slots[index].Visual != null
                    ? slots[index].Visual.transform.lossyScale.x * 1.6f
                    : 1f,
                ImmunologyTD.Rendering.DegranulationFlash.ReconversionColor);

            SlotReconverted?.Invoke(index);
            return true;
        }

        /// <summary>Restyles one pad for its current state. Fatty pads get
        /// the fat colour and a droplet glyph; a reconverted pad goes back
        /// to steel and the plus.</summary>
        private void RefreshSlotVisual(int index)
        {
            var slot = slots[index];
            bool fatty = slot.State == BoneMarrowSlotState.Fatty;

            if (slot.Visual != null)
                slot.Visual.color = fatty ? FattySlotColor : EmptySlotColor;

            if (slot.Glyph != null)
            {
                slot.Glyph.sprite = fatty
                    ? ImmunologyTD.Rendering.SpriteShapes.IconDroplet
                    : ImmunologyTD.Rendering.SpriteShapes.PlusGlyph;
                slot.Glyph.color = fatty
                    ? new Color(1f, 1f, 1f, 0.55f)
                    : new Color(1f, 1f, 1f, 0.9f);
                slot.Glyph.transform.localScale = Vector3.one * EmptyGlyphScale;
            }
        }

        public void OnSlotClicked(int index)
        {
            if (index < 0 || index >= slots.Count) return;

            // Clicking fatty marrow is the purchase. It is the only way to
            // buy a niche (Director, 2026-10-25) -- the thing you are buying
            // is visible on the board, so the click happens where the
            // mechanic is rather than in a shop row.
            if (slots[index].State == BoneMarrowSlotState.Fatty)
            {
                TryReconvertNextSlot();
                return;
            }

            SelectSlot(index);
        }

        /// <summary>Selects a slot. What the UI shows for it is decided from
        /// <see cref="GetSlotState"/>, not here.</summary>
        public void SelectSlot(int index)
        {
            if (index < 0 || index >= slots.Count) return;
            SetRim(SelectedSlotIndex, false);
            SelectedSlotIndex = index;
            SetRim(index, true);
            LastSelectionFrame = Time.frameCount;
        }

        public void ClearSelection()
        {
            SetRim(SelectedSlotIndex, false);
            SelectedSlotIndex = null;
        }

        private void SetRim(int? index, bool on)
        {
            if (!index.HasValue || index.Value < 0 || index.Value >= slots.Count) return;
            var rim = slots[index.Value].Rim;
            if (rim != null) rim.enabled = on;
        }

        /// <summary>Sprint 16: one row of the selected tower's roster
        /// (<c>UI.ProgenitorUpgradeCatalog</c>). The catalog lives in the
        /// UI layer, so the price comes in from the caller rather than this
        /// class reaching up into it.
        ///
        /// Sprint 18: no longer a placeholder -- after the level bumps,
        /// <see cref="ProgenitorUpgrades.Apply"/> writes the row's effect to
        /// this tower's <see cref="UnitLifecycleTuning"/> (innate) or
        /// <see cref="AdaptiveUnitTuning"/> (adaptive). Both are held by
        /// reference by the tower's fielded cells, so the effect is
        /// immediate (GAME_DESIGN.md §6d).</summary>
        public bool UpgradeTower(int index, int row, int basePrice, int cap)
        {
            if (index < 0 || index >= slots.Count) return false;
            var slot = slots[index];
            if (slot.State != BoneMarrowSlotState.Placed) return false;
            if (row < 0 || row >= slot.UpgradeLevels.Length) return false;
            if (cap > 0 && slot.UpgradeLevels[row] >= cap) return false;

            int price = ImmunologyTD.Economy.ShopTuning.ProgenitorUpgradePrice(basePrice, slot.UpgradeLevels[row]);
            if (wallet != null && !wallet.TrySpend(price)) return false;
            slot.UpgradeLevels[row]++;
            ApplyUpgrade(index, row);
            return true;
        }

        /// <summary>Pre-Sprint-16 single-upgrade signature, kept so
        /// Assets/Editor/Sprint11Verification.cs stays green unedited. It
        /// charges the flat legacy price (<see
        /// cref="ImmunologyTD.Economy.ShopTuning.ProgenitorUpgradePrice(int)"/>,
        /// base 35) against the tower's total level and banks the level on
        /// row 0 -- deliberately *not* the roster's row-0 price, so the
        /// harness is still testing the thing it was written to test.</summary>
        public bool UpgradeTower(int index)
        {
            if (index < 0 || index >= slots.Count) return false;
            var slot = slots[index];
            if (slot.State != BoneMarrowSlotState.Placed) return false;
            if (slot.UpgradeLevels.Length == 0) return false;

            int price = ImmunologyTD.Economy.ShopTuning.ProgenitorUpgradePrice(GetUpgradeLevel(index));
            if (wallet != null && !wallet.TrySpend(price)) return false;
            slot.UpgradeLevels[0]++;
            ApplyUpgrade(index, 0);
            return true;
        }

        private void ApplyUpgrade(int index, int row)
        {
            var slot = slots[index];
            ProgenitorUpgrades.Apply(slot.Kind, row, slot.UpgradeLevels[row],
                slot.Tuning, slot.AdaptiveTuning,
                IsAdaptive(slot.Kind) ? null : ProfileFor(slot.Kind),
                IsAdaptive(slot.Kind) ? AdaptiveCapFor(slot.Kind) : 0);
        }

        /// <summary>Total upgrades bought on this tower, across every row --
        /// what the panel header's "niche level" dots count.</summary>
        public int GetUpgradeLevel(int index)
        {
            if (index < 0 || index >= slots.Count) return 0;
            var levels = slots[index].UpgradeLevels;
            int total = 0;
            for (int i = 0; i < levels.Length; i++) total += levels[i];
            return total;
        }

        /// <summary>One row's level on one tower.</summary>
        public int GetUpgradeLevel(int index, int row)
        {
            if (index < 0 || index >= slots.Count) return 0;
            var levels = slots[index].UpgradeLevels;
            return row >= 0 && row < levels.Length ? levels[row] : 0;
        }

        /// <summary>World position of a slot -- the anchor the floating
        /// picker / upgrade panel is projected from (UI_DESIGN.md §4).</summary>
        public Vector3 GetSlotWorldPosition(int index) =>
            index >= 0 && index < slots.Count ? slots[index].WorldPosition : Vector3.zero;

        /// <summary>The kind colour, for the UI's portrait tint. The panel
        /// should not have to re-derive a colour the manager already
        /// decided.</summary>
        public Color GetKindColor(UnitKind kind) => ColorForKind(kind);

        /// <summary>True when the adaptive kinds can be placed at all -- a
        /// harness with no AdaptiveDirector refuses them, and the picker
        /// hides the rows rather than offering a button that cannot work.</summary>
        public bool AdaptiveAvailable => adaptive != null;

        /// <summary>Whether the player can afford a price right now. The
        /// wallet is private and nullable (harnesses place for free), so the
        /// UI asks the manager rather than holding its own opinion.</summary>
        public bool CanAfford(int price) => wallet == null || wallet.CanAfford(price);

        /// <summary>Sprint 21: the balance, for the UI's "how close am I"
        /// price chips. int.MaxValue with no wallet (harness: free).</summary>
        public int Balance => wallet == null ? int.MaxValue : wallet.Balance;

        /// <summary>World position of a slot's pad, for anchoring a
        /// world-space label to it.</summary>
        public Vector3 SlotWorldPosition(int index) =>
            index >= 0 && index < slots.Count ? slots[index].WorldPosition : Vector3.zero;

        /// <summary>Places a tower -- public so both the IMGUI picker
        /// buttons and a headless verification harness call the same real
        /// placement path. No-ops on an already-placed slot (no upgrade/
        /// replace mechanic this sprint).
        ///
        /// Sprint 3: this is also where the tower's own mutable lifecycle
        /// numbers are seeded from the kind's UnitProfile defaults, and
        /// where its per-child despawn callback is built once.</summary>
        public void PlaceTower(int index, UnitKind kind)
        {
            if (index < 0 || index >= slots.Count) return;
            var slot = slots[index];
            if (slot.State != BoneMarrowSlotState.Empty) return;

            // An adaptive kind needs the AdaptiveDirector to emit into.
            if (IsAdaptive(kind) && adaptive == null) return;

            // Sprint 7: placement costs ATP (GAME_DESIGN.md §2a/§5b). A
            // null wallet (harness) keeps placement free. If the player
            // can't afford it, nothing happens -- the picker button is also
            // greyed out, this is belt-and-braces.
            // Sprint 27: fatty marrow is not a build site. Clicking one buys
            // the niche (OnSlotClicked); it can never host a tower directly.
            if (slot.State == BoneMarrowSlotState.Fatty) return;

            if (wallet != null && !wallet.TrySpend(PriceFor(kind))) return;

            slot.State = BoneMarrowSlotState.Placed;
            slot.Kind = kind;
            slot.EmissionTimer = 0f;
            slot.Children.Clear();
            slot.AdaptiveChildren.Clear();
            // Innate towers seed a full lifecycle-tuning copy from their
            // profile; adaptive towers only need the MaxActiveChildren
            // ceiling (their agents have no kill-count depletion).
            slot.Tuning = IsAdaptive(kind)
                ? new UnitLifecycleTuning { MaxActiveChildren = AdaptiveCapFor(kind) }
                : UnitLifecycleTuning.FromProfile(ProfileFor(kind));
            slot.AdaptiveTuning = IsAdaptive(kind) ? new AdaptiveUnitTuning() : null;
            slot.UpgradeLevels = new int[UpgradeRowsPerTower];
            int capturedIndex = index;
            slot.OnChildDespawned = unit => OnChildDespawned(capturedIndex, unit);
            // Sprint 21: the unit now stands on the (still steel) pad.
            if (slot.Glyph != null)
            {
                slot.Glyph.sprite = UnitSprite(kind);
                slot.Glyph.color = ColorForKind(kind);
                slot.Glyph.transform.localScale = Vector3.one * PlacedGlyphScale;
            }
        }

        public BoneMarrowSlotState GetSlotState(int index) => slots[index].State;
        public UnitKind GetSlotKind(int index) => slots[index].Kind;

        /// <summary>How many of this tower's own children are alive right
        /// now. Compared against GetTuning(index).MaxActiveChildren. For an
        /// adaptive tower this counts DendriticCell / Lymphocyte agents.</summary>
        public int GetActiveChildren(int index) =>
            IsAdaptive(slots[index].Kind)
                ? slots[index].AdaptiveChildren.Count
                : slots[index].Children.Count;

        /// <summary>This tower's live, mutable tuning instance -- null until
        /// the slot is placed. Handed out by reference on purpose: a future
        /// progenitor upgrade is meant to be
        /// `manager.GetTuning(i).KillLimit += 5` and nothing else
        /// (GAME_DESIGN.md section 6d, Director 2026-08-21).</summary>
        public UnitLifecycleTuning GetTuning(int index) => slots[index].Tuning;

        /// <summary>Sprint 18: an adaptive tower's live upgrade layer (null
        /// for innate towers and empty slots).</summary>
        public AdaptiveUnitTuning GetAdaptiveTuning(int index) => slots[index].AdaptiveTuning;

        /// <summary>Read-only view of one tower's live children, for the
        /// HUD and for Assets/Editor/LifecycleVerification.cs.</summary>
        public IReadOnlyList<SearchUnit> GetChildren(int index) => slots[index].Children;

        /// <summary>Real emission-timer tick, taking deltaTime explicitly
        /// rather than reading UnityEngine.Time -- see class comment.
        /// Update() calls this with Time.deltaTime every frame; a headless
        /// harness calls it directly with a simulated step.</summary>
        public void Tick(float deltaTime)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.State != BoneMarrowSlotState.Placed) continue;

                // Sprint 23: a knowledge-gated tower is bought whenever the
                // player likes but stays DARK until a species clears its
                // rung (Director, 2026-10-25: "you buy a CTL progenitor at
                // any time, but it emits nothing until ~10%"). The timer is
                // held at zero rather than banked, so switching the licence
                // on does not dump a backlog of cells onto the board.
                if (IsKnowledgeGated(slot.Kind)
                    && !ImmunologyTD.Adaptive.KnowledgeLicence.IsTowerLicensed(slot.Kind))
                {
                    slot.EmissionTimer = 0f;
                    continue;
                }

                float interval = IntervalFor(slot.Kind);
                // Sprint 18: an adaptive tower's own rate upgrade (clonal expansion).
                if (slot.AdaptiveTuning != null && slot.AdaptiveTuning.EmissionRateMultiplier > 0f)
                    interval /= slot.AdaptiveTuning.EmissionRateMultiplier;
                slot.EmissionTimer += deltaTime;
                if (slot.EmissionTimer < interval) continue;

                // At the max-active-children ceiling: hold the timer AT the
                // interval instead of letting it bank up. This is what makes
                // the two caps genuinely independent (SPRINT_PLAN.md item 2 /
                // GAME_DESIGN.md section 6d): a tower whose entire population
                // dies at once has at most one emission ready to go, and then
                // has to wait a full interval for each subsequent cell --
                // it refills at the emission rate, it does not burst back to
                // full. Without the clamp, a tower blocked for 40s would bank
                // ten emissions and dump them all on the tick a child died.
                if (GetActiveChildren(i) >= slot.Tuning.MaxActiveChildren)
                {
                    slot.EmissionTimer = interval;
                    continue;
                }

                slot.EmissionTimer -= interval;
                Emit(i, slot);
            }
        }

        /// <summary>ATP price for a tower of this kind (GAME_DESIGN.md §5b).
        /// Public so the HUD / picker can show it and grey out what the
        /// player can't afford.</summary>
        public static int PriceFor(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return ImmunologyTD.Economy.EconomyTuning.MacrophagePrice;
                case UnitKind.Neutrophil: return ImmunologyTD.Economy.EconomyTuning.NeutrophilPrice;
                case UnitKind.DendriticCell: return ImmunologyTD.Economy.EconomyTuning.DendriticCellPrice;
                case UnitKind.CytotoxicT: return ImmunologyTD.Economy.EconomyTuning.CytotoxicTPrice;
                case UnitKind.NaturalKiller: return ImmunologyTD.Economy.EconomyTuning.NaturalKillerPrice;
                case UnitKind.GammaDeltaT: return ImmunologyTD.Economy.EconomyTuning.GammaDeltaTPrice;
                case UnitKind.PlasmaCell: return ImmunologyTD.Economy.EconomyTuning.BCellPrice;
                default: return ImmunologyTD.Economy.EconomyTuning.HelperTPrice;
            }
        }

        private static float IntervalFor(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.DendriticCell: return AdaptiveTuning.DcEmissionIntervalSeconds;
                case UnitKind.HelperT: return AdaptiveTuning.LymphocyteEmissionIntervalSeconds;
                case UnitKind.CytotoxicT: return AdaptiveTuning.CytotoxicTEmissionIntervalSeconds;
                case UnitKind.PlasmaCell: return AdaptiveTuning.BCellEmissionIntervalSeconds;
                case UnitKind.NaturalKiller: return AdaptiveTuning.NaturalKillerEmissionIntervalSeconds;
                case UnitKind.GammaDeltaT: return AdaptiveTuning.GammaDeltaTEmissionIntervalSeconds;
                default: return EmissionIntervalSeconds;
            }
        }

        private static int AdaptiveCapFor(UnitKind kind) =>
            kind == UnitKind.DendriticCell
                ? AdaptiveTuning.DcMaxActiveChildren
                : AdaptiveTuning.LymphocyteMaxActiveChildren;

        private Color ColorForKind(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.DendriticCell: return Palette.Dendritic;
                case UnitKind.HelperT: return Palette.HelperT;
                default:
                    // Sprint 23: every tissue kind's colour now comes from its
                    // own registered profile rather than a per-kind case.
                    var p = ProfileFor(kind);
                    return p != null ? p.Color : Palette.HelperT;
            }
        }

        private static string KindLabel(UnitKind kind)
        {
            switch (kind)
            {
                case UnitKind.Macrophage: return "Macrophage";
                case UnitKind.Neutrophil: return "Neutrophil";
                case UnitKind.DendriticCell: return "Dendritic";
                case UnitKind.CytotoxicT: return "Cytotoxic T";
                case UnitKind.NaturalKiller: return "NK (ILC1)";
                case UnitKind.GammaDeltaT: return "gd T";
                case UnitKind.PlasmaCell: return "B cell";
                default: return "Helper-T";
            }
        }

        /// <summary>Despawns every fielded immune cell of every tower --
        /// the round boundary (GAME_DESIGN.md §2: "the cells they emit ...
        /// die at the end of the round"). The towers stay placed; their
        /// emission timers reset so each re-emits from scratch next round.
        /// Called by RoundController when a round clears.</summary>
        public void ClearFieldedUnits()
        {
            // One call clears every fielded adaptive agent (DCs + lymphocytes)
            // of every adaptive tower; each agent's despawn callback drops it
            // from its slot's AdaptiveChildren list.
            adaptive?.DespawnAllFielded();

            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.State != BoneMarrowSlotState.Placed) continue;

                // Iterate a copy -- OnChildDespawned mutates slot.Children.
                var children = slot.Children.ToArray();
                for (int c = 0; c < children.Length; c++)
                {
                    OnChildDespawned(i, children[c]);
                }
                slot.AdaptiveChildren.Clear(); // belt-and-braces if a callback was missed
                slot.EmissionTimer = 0f;
            }
        }

        private void RegisterTissueKind(UnitProfile profile, PrefabPool pool)
        {
            if (profile == null) return;
            tissueProfiles[profile.Kind] = profile;
            if (pool != null) tissuePools[profile.Kind] = pool;
        }

        /// <summary>Sprint 23: dictionary lookup, not a ternary. Returns null
        /// for an unregistered kind rather than silently handing back the
        /// neutrophil's numbers -- a null is findable, a wrong profile is
        /// not. Callers already null-check (an adaptive kind has no tissue
        /// profile).</summary>
        private UnitProfile ProfileFor(UnitKind kind) =>
            tissueProfiles.TryGetValue(kind, out var p) ? p : null;

        private PrefabPool PoolFor(UnitKind kind) =>
            tissuePools.TryGetValue(kind, out var p) ? p : null;

        /// <summary>Every tissue kind this manager knows about -- used by the
        /// Sprint 23 harness and by the UI to enumerate buyable towers
        /// without hardcoding the roster twice.</summary>
        public System.Collections.Generic.IEnumerable<UnitKind> RegisteredTissueKinds => tissueProfiles.Keys;

        private void Emit(int slotIndex, Slot slot)
        {
            if (IsAdaptive(slot.Kind))
            {
                EmitAdaptive(slotIndex, slot);
                return;
            }

            var profile = ProfileFor(slot.Kind);
            var pool = PoolFor(slot.Kind);

            // Rung-1 entry per GAME_DESIGN.md section 2a: "cells
            // extravasate at random points along the vessel."
            //
            // **Sprint 4 (SPRINT_PLAN.md item 8) moved this.** Through
            // Sprint 3 units entered at the deepest fine ROW, which was the
            // "blood-adjacent edge" back when the board was tissue-only and
            // depth was vertical. Map 01 makes the base a lateral BAND, so
            // the vessel is the tissue's base-side edge: units now enter at
            // a uniformly random lane along that edge and walk outward into
            // the contested middle, directly opposing the pathogen front.
            //
            // Expressed in BoardConfig's axis frame, so moving the base in
            // config moves the entry line with it -- the same architectural
            // rule PathogenAgent.StepTissue follows.
            var entryCell = board.CoarseFromAxis(
                board.TissueBaseEdgeAxisIndex,
                Random.Range(0, board.CrossLength));
            var start = board.CoarseCenterFine(entryCell);

            var go = pool.Get();
            var unit = go.GetComponent<SearchUnit>();
            // The unit receives this tower's LIVE tuning instance, not a
            // copy (Director, 2026-08-21): upgrading a progenitor applies
            // instantly to every one of its currently-fielded children as
            // well as its future ones, because spending ATP should make an
            // immediate difference. See GAME_DESIGN.md section 6d.
            unit.Initialize(board, tissueGrid, cytokineField, profile, start,
                slot.Tuning, slotIndex, slot.OnChildDespawned);
            slot.Children.Add(unit);
            OnCellEmitted?.Invoke(slot.WorldPosition); // Sprint 15: marrow birth-puff

            EmittedCount++;
            LastEmittedStart = start;
            LastEmittedKind = slot.Kind;
            LastEmittedUnit = unit;
        }

        /// <summary>Sprint 8: emit a dendritic cell (into tissue) or a
        /// helper-T cell (into the lymph node) via AdaptiveDirector, and
        /// track the returned GameObject against this tower's cap.</summary>
        private void EmitAdaptive(int slotIndex, Slot slot)
        {
            GameObject go = slot.Kind == UnitKind.DendriticCell
                ? adaptive.EmitDendriticCell(slotIndex, OnAdaptiveChildDespawned, slot.AdaptiveTuning)
                : adaptive.EmitLymphocyte(slotIndex, OnAdaptiveChildDespawned, slot.AdaptiveTuning);
            if (go == null) return;

            slot.AdaptiveChildren.Add(go);
            OnCellEmitted?.Invoke(slot.WorldPosition); // Sprint 15: marrow birth-puff
            EmittedCount++;
            LastEmittedKind = slot.Kind;
        }

        /// <summary>An adaptive agent (DC / lymphocyte) returned to its pool
        /// -- by lifespan expiry, cargo spend cycling, or the round boundary.
        /// AdaptiveDirector has already released it; this just drops the
        /// marrow's tracking reference so the cap frees up.</summary>
        public void OnAdaptiveChildDespawned(int slotIndex, GameObject go)
        {
            if (slotIndex < 0 || slotIndex >= slots.Count) return;
            slots[slotIndex].AdaptiveChildren.Remove(go);
        }

        /// <summary>
        /// The other half of Sprint 3's lifecycle: a child that depleted
        /// (degranulated or retired) calls back here. Frees its slot in this
        /// tower's max-active-children count and returns the instance to its
        /// PrefabPool -- the despawn path that simply did not exist before
        /// this sprint (nothing ever called PrefabPool.Release for a
        /// SearchUnit). Public so a harness can exercise it directly.
        /// </summary>
        public void OnChildDespawned(int slotIndex, SearchUnit unit)
        {
            if (slotIndex < 0 || slotIndex >= slots.Count || unit == null) return;
            var slot = slots[slotIndex];
            slot.Children.Remove(unit);

            var pool = PoolFor(slot.Kind);
            unit.ResetForPool();
            pool.Release(unit.gameObject);
        }

        private void Update()
        {
            // Sprint 16: the selection rim breathes whether or not the clock
            // is frozen -- it is chrome, not simulation, and with live buying
            // (docs/SPRINT_PLAN.md) a slot can be selected mid-round.
            BreatheSelectionRim();
            BobEmptyGlyphs();

            if (board == null) return;
            if (ImmunologyTD.Rounds.RoundClock.Frozen) return; // Sprint 9: towers don't emit during the frozen buy phase
            Tick(Time.deltaTime);
        }

        /// <summary>Sprint 21: in the buy phase the empty pads' "+" bobs ±3%
        /// at 1 Hz -- "build here". Still once a round runs.</summary>
        private void BobEmptyGlyphs()
        {
            bool frozen = ImmunologyTD.Rounds.RoundClock.Frozen;
            float k = frozen ? 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI) : 1f;
            for (int i = 0; i < slots.Count; i++)
            {
                var g = slots[i].Glyph;
                if (g == null || slots[i].State != BoneMarrowSlotState.Empty) continue;
                g.transform.localScale = Vector3.one * (EmptyGlyphScale * k);
            }
        }

        /// <summary>A slow alpha pulse on the one enabled rim, ~1.4 s round
        /// trip. Cheap: it touches a single SpriteRenderer, and only while
        /// something is selected.</summary>
        private void BreatheSelectionRim()
        {
            if (!SelectedSlotIndex.HasValue) return;
            var rim = slots[SelectedSlotIndex.Value].Rim;
            if (rim == null) return;
            float t = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * (2f * Mathf.PI / 1.4f));
            var c = SelectionRimColor;
            c.a = Mathf.Lerp(0.55f, 1f, t);
            rim.color = c;
        }
    }
}
