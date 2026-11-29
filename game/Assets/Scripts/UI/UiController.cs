using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using ImmunologyTD.Grid;
using ImmunologyTD.Economy;
using ImmunologyTD.Rounds;
using ImmunologyTD.Units;
using ImmunologyTD.Pathogens;
using ImmunologyTD.Adaptive;
using ImmunologyTD.Rendering;

namespace ImmunologyTD.UI
{
    /// <summary>
    /// The whole front end, on one GameObject (docs/UI_DESIGN.md §7).
    /// Sprint 16 replaces every IMGUI surface in the project -- HudOverlay's
    /// round bar, its stat dump and its shop, and BoneMarrowManager's picker
    /// and upgrade panels -- with UI Toolkit built from code: no .uxml, no
    /// .uss, no UI Builder, no asset of any kind. PanelSettings is created
    /// with ScriptableObject.CreateInstance at boot.
    ///
    /// **Why UITK and not uGUI:** uGUI needs com.unity.ugui, a package add;
    /// UI Toolkit's runtime module (com.unity.modules.uielements) is already
    /// in the manifest. **Why from code and not assets:** every other visual
    /// in this project is procedural (SpriteShapes rasters its own sprites,
    /// SceneSetup builds the scene from a script) and a .uxml would be the
    /// first hand-authored asset a text diff can't review.
    ///
    /// **The one asset.** UI_DESIGN.md §7 planned for a null
    /// `themeStyleSheet` and accepted the boot warning. That turned out to
    /// be wrong for the wrong reason: a `PanelSettings` created at runtime
    /// also has no *text settings*, and in a **player build** the text
    /// shaper then throws a NullReferenceException on every label, every
    /// frame -- while the Editor and batchmode stay perfectly quiet. So the
    /// project ships exactly one UI asset,
    /// `Assets/Resources/ITD_PanelSettings.asset`, created by script
    /// (Assets/Editor/UiAssetSetup.cs) and loaded here. Everything else is
    /// still code. Every element is styled explicitly regardless, so the
    /// default theme it carries is a floor, not the look.
    ///
    /// **Picking:** the root and the dock containers are PickingMode.Ignore,
    /// so a click that is not on a panel falls straight through to the
    /// physics raycaster and BoneMarrowSlot.OnMouseDown still works. This is
    /// the thing to check first if slot clicks ever stop registering.
    ///
    /// It polls. There are no events on AtpWallet / RoundController /
    /// ShopLedger / BoneMarrowManager and adding them was out of scope, so
    /// Update() reads a handful of int getters each frame and every view
    /// early-outs unless something it draws actually moved.
    /// </summary>
    public sealed class UiController : MonoBehaviour
    {
        private BoardConfig board;
        private AtpWallet wallet;
        private RoundController rounds;
        private PathogenSpawner spawner;
        private BoneMarrowManager marrow;
        private KnowledgeLedger knowledge;
        private AdaptiveDirector adaptive;
        private ShopLedger shop;
        private GutWall gutWall;
        private InvasionTally tally;
        private int macrophageSpeed, neutrophilSpeed;

        private UIDocument doc;
        private VisualElement root;
        private VisualElement floatLayer;
        private VisualElement labelLayer;

        private HudView hud;
        private RoundBannerView banner;
        private ShopView shopView;
        private UpgradePanelView upgrade;
        private TowerPickerView picker;
        private DebugReadoutView debug;
        private GameOverView gameOverView;
        private KnowledgeView knowledgeView;
        private BandTabsView bandTabs;
        private readonly System.Collections.Generic.List<WorldLabelView> worldLabels =
            new System.Collections.Generic.List<WorldLabelView>();

        /// <summary>Sprint 27: the price chip on the next fatty marrow pad.</summary>
        private MarrowReconvertTag marrowTag;
        private readonly System.Collections.Generic.List<(Vector3 pos, string text)> pendingLabels =
            new System.Collections.Generic.List<(Vector3, string)>();

        private bool built;
        private bool debugVisible;
        /// <summary>Which slot the floating panel is currently built for,
        /// and whether it was placed at the time -- the two facts that decide
        /// whether a re-target is needed. -1 = no panel up.</summary>
        private int shownSlot = -1;
        private bool shownPlaced;
        private RoundPhase lastPhase = (RoundPhase)(-1);

        public void Bind(
            BoardConfig board, AtpWallet wallet, RoundController rounds, PathogenSpawner spawner,
            BoneMarrowManager marrow, KnowledgeLedger knowledge, AdaptiveDirector adaptive,
            ShopLedger shop, GutWall gutWall, InvasionTally tally,
            int macrophageSpeed, int neutrophilSpeed)
        {
            this.board = board;
            this.wallet = wallet;
            this.rounds = rounds;
            this.spawner = spawner;
            this.marrow = marrow;
            this.knowledge = knowledge;
            this.adaptive = adaptive;
            this.shop = shop;
            this.gutWall = gutWall;
            this.tally = tally;
            this.macrophageSpeed = macrophageSpeed;
            this.neutrophilSpeed = neutrophilSpeed;
        }

        private void OnEnable() => Build();

        /// <summary>Builds the tree. Public and idempotent because
        /// GameBootstrap calls it straight after Bind -- OnEnable fires
        /// before the refs exist when the component is added, and in Editor
        /// batchmode it does not fire at all.
        ///
        /// In batchmode there is no live panel, so rootVisualElement is
        /// null; the views are then built into a detached element instead.
        /// That is on purpose: constructing every view is exactly the part
        /// of this file a headless bootstrap smoke run can prove doesn't
        /// throw (§9), and it costs nothing to keep that path alive.</summary>
        public void Build()
        {
            if (built || board == null) return;

            doc = GetComponent<UIDocument>();
            root = doc != null ? doc.rootVisualElement : null;
            if (root == null) root = new VisualElement();   // headless / batchmode

            root.style.flexGrow = 1;
            root.pickingMode = PickingMode.Ignore;
            UiTheme.ApplyFont(root);

            // Sprint 35: the harness can ask what the screen says
            // (UiProbe). Registered before the views are built so a view
            // constructor that throws still leaves a partial tree to read.
            UiProbe.Register(root);

            // Sprint 21 (COSMETIC_PASS_SPEC.md §2.3): every permanent
            // surface lives in the gutters above and below the board, so
            // nothing permanent covers it -- HUD top-right, knowledge
            // bottom-left (under the lymph node), the shop tray
            // Sprint 28: the body shop moved to the TOP LEFT (Director) and
            // the debug readout took the vacated bottom-right. The shop is
            // read far more often than the readout, and the top-left corner
            // is the one the eye lands on first; the readout is a toggled
            // developer surface and is hidden by default, so it loses
            // nothing by moving.
            // Only on-demand
            // surfaces float over the board (picker, upgrade panel,
            // expanded knowledge card, tooltips).
            // Sprint 36: world-anchored tags ("LYMPH NODE", the marrow price
            // chip) get a layer of their own UNDER every dock. They used to
            // be added to floatLayer after the picker and the upgrade
            // panel, so they were drawn over them -- and over the expanded
            // knowledge card, which lives in an earlier dock still. The
            // Director's playtest: "floating labels like the lymph node and
            // bone marrow slot buy that layer on top of menus". A tag
            // annotates the board; it belongs with the board, beneath
            // anything the player has opened.
            labelLayer = Dock(root, Align.FlexStart, Justify.FlexStart);
            labelLayer.name = UiNames.LabelLayer;
            // The band tabs are the same kind of thing -- board-anchored,
            // never pickable -- and had the same fault, one dock lower: they
            // drew over the shop tray and over the expanded knowledge card.
            var tabLayer = Dock(root, Align.FlexStart, Justify.FlexStart);

            var topRight = Dock(root, Align.FlexEnd, Justify.FlexStart);
            var topLeft = Dock(root, Align.FlexStart, Justify.FlexStart);
            var bottomLeft = Dock(root, Align.FlexStart, Justify.FlexEnd);
            var bottomRight = Dock(root, Align.FlexEnd, Justify.FlexEnd);
            floatLayer = Dock(root, Align.FlexStart, Justify.FlexStart);
            floatLayer.name = UiNames.FloatLayer;

            hud = new HudView(topRight, StartRound);
            shopView = new ShopView(topLeft);
            shopView.Bind(shop, wallet);
            knowledgeView = new KnowledgeView(bottomLeft, floatLayer);
            if (pendingNode.HasValue) knowledgeView.Bind(knowledge, pendingNode.Value.world, pendingNode.Value.flash);
            else knowledgeView.Bind(knowledge, Vector3.zero, 1f);
            bandTabs = new BandTabsView(tabLayer, board);

            // Sprint 35: the round message, at a size that reads. Added
            // before the picker/upgrade panels so those float OVER it --
            // a banner is temporary and must never block a purchase.
            banner = new RoundBannerView(floatLayer);

            upgrade = new UpgradePanelView(floatLayer, ClearSelection);
            picker = new TowerPickerView(floatLayer, ClearSelection);

            // Sprint 41: built LAST on the float layer so the ending
            // draws over the picker, the upgrade panel and the banner.
            // Nothing should be clickable in front of "play again".
            gameOverView = new GameOverView(floatLayer, Replay);

            debug = new DebugReadoutView(bottomRight);
            debug.Bind(board, macrophageSpeed, neutrophilSpeed, marrow, gutWall, tally,
                       spawner, knowledge, adaptive);

            foreach (var (pos, text) in pendingLabels)
                worldLabels.Add(new WorldLabelView(labelLayer, pos, text));

            // Sprint 27: the price of the next marrow niche, pinned to the
            // fatty pad it would convert.
            if (marrow != null) marrowTag = new MarrowReconvertTag(labelLayer, marrow);
            pendingLabels.Clear();

            built = true;
        }

        private (Vector3 world, float flash)? pendingNode;

        // ------------------------------------------------------------------
        // Sprint 35: the audit surface for the knowledge ribbon.
        //
        // Same reasoning as UiTextAudit's: the harness lives in the Editor
        // assembly and only needs the ANSWER, so four forwarding members on
        // a class that is already public beat making the whole view public.
        // Without them the Director's ribbon design -- five most recently
        // seen in the visible slots, scrollable, clamped -- would be
        // unassertable, which is the exact gap this sprint exists to close.
        // ------------------------------------------------------------------

        /// <summary>How far the ribbon has scrolled, in pixels.</summary>
        public float KnowledgeScrollOffset => knowledgeView != null ? knowledgeView.ScrollOffset : 0f;

        /// <summary>How far it can scroll. 0 means everything fits.</summary>
        public float KnowledgeScrollRange => knowledgeView != null ? knowledgeView.ScrollRange : 0f;

        /// <summary>Walks the ribbon by whole cards, as a wheel notch does.
        /// UITK events cannot be synthesised headlessly, and a scroll
        /// nothing can exercise is a scroll nobody has tested.</summary>
        public void KnowledgeScrollBySlots(int slots) => knowledgeView?.KnowledgeScrollBySlots(slots);

        /// <summary>Which species are in the ribbon's visible slots, in
        /// order.</summary>
        public ImmunologyTD.Pathogens.PathogenSpecies[] KnowledgeVisibleSpecies() =>
            knowledgeView != null
                ? knowledgeView.VisibleSpecies()
                : System.Array.Empty<ImmunologyTD.Pathogens.PathogenSpecies>();

        // -- Sprint 36: the same audit surface, for the pathogen profile. --

        /// <summary>Opens a species' profile as a click on its card would.</summary>
        public void KnowledgeOpenProfile(ImmunologyTD.Pathogens.PathogenSpecies species) =>
            knowledgeView?.OpenProfile((int)species);

        /// <summary>What a click anywhere else, Esc, or the close button does.</summary>
        public void KnowledgeCloseProfile() => knowledgeView?.CloseExpanded();

        public bool KnowledgeProfileOpen => knowledgeView != null && knowledgeView.IsExpanded;

        /// <summary>
        /// The click-away rule as a pure decision, so a harness can assert
        /// it without a pointer or a layout pass: given whether a press
        /// landed on the ribbon or on the open profile, should the profile
        /// close? Everything else on screen -- the board, the shop, the
        /// HUD, another panel -- counts as "somewhere else".
        /// </summary>
        public static bool ProfileClosesOnPress(bool profileOpen, bool overRibbon, bool overProfile) =>
            profileOpen && !overRibbon && !overProfile;

        /// <summary>Sprint 21: where the lymph node is, for the knowledge
        /// HUD's "+3%" tokens (they fly from it) and its unlock ring.</summary>
        public void SetLymphNode(Vector3 world, float flashSize)
        {
            pendingNode = (world, flashSize);
            if (built && knowledgeView != null) knowledgeView.Bind(knowledge, world, flashSize);
        }

        /// <summary>Adds a compartment heading pinned to a board position.
        /// Queued if the tree isn't built yet, since GameBootstrap lays the
        /// organs out before it builds the UI.</summary>
        public void AddWorldLabel(Vector3 worldPosition, string text)
        {
            if (built) worldLabels.Add(new WorldLabelView(labelLayer, worldPosition, text));
            else pendingLabels.Add((worldPosition, text));
        }

        private static VisualElement Dock(VisualElement parent, Align h, Justify v)
        {
            var d = new VisualElement();
            d.style.position = Position.Absolute;
            d.style.left = 0; d.style.right = 0; d.style.top = 0; d.style.bottom = 0;
            d.style.alignItems = h;
            d.style.justifyContent = v;
            d.pickingMode = PickingMode.Ignore;
            parent.Add(d);
            return d;
        }

        private void StartRound()
        {
            if (rounds == null || rounds.Phase != RoundPhase.Building) return;
            banner?.Dismiss();
            rounds.StartRound();
        }

        /// <summary>
        /// Sprint 41 -- "play again". Reloads the active scene, which re-runs
        /// `GameBootstrap.Awake` and rebuilds every system from scratch.
        ///
        /// **Why a scene reload rather than resetting in place.** A run owns
        /// state in roughly fifteen places: the wallet, the shop ledger, the
        /// knowledge ledger, the tissue grid, the gut wall, the marrow's
        /// fielded units, the spawner's live pathogens, the cytokine field,
        /// and fourteen classes of mutable tuning statics. Hand-resetting
        /// them is a list that silently rots every time a sprint adds state
        /// -- precisely the bug shape this project keeps finding, a value
        /// nobody remembered to wire. A reload cannot forget a field.
        ///
        /// What it CANNOT reset by itself is a static, because statics
        /// outlive a scene. That is why `GameBootstrap` now resets all
        /// fourteen tuning classes and `RoundClock` on the way in, rather
        /// than the five it reset when a process only ever played one run.
        /// Without that, a second run would start holding the first run's
        /// purchased endosome trap.
        /// </summary>
        private void Replay()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
            else SceneManager.LoadScene(scene.name);
        }

        private void ClearSelection() => marrow?.ClearSelection();

        private void Update()
        {
            if (!built) Build();
            if (!built) return;

            ReadKeys();
            HandleClickAway();

            // Sprint 12's one real shop effect, bridged here now that
            // HudOverlay is gone. ShopLedger stays a pure spend-and-level
            // ledger; this is the only line that turns a purchase into
            // behaviour anywhere in the project.
            if (shop != null)
            {
                Chemotaxis.SensingUpgradeLevel = shop.LevelOf(ShopItem.CytokineSensingUpgrade);
                // Sprint 19: crypts and M cells are real too.
                var wall = ImmunologyTD.Grid.GutWallFeatures.Current;
                if (wall != null)
                {
                    wall.SetCryptCount(shop.LevelOf(ShopItem.Crypt));
                    wall.MCellLevel = shop.LevelOf(ShopItem.MCellSampling);
                    // Section 6b's mucus-turnover row, read spatially. Level 0
                    // is fine: the sentinel goblet-cell response is innate and
                    // works from round 1, so this row buys amplification --
                    // wider patches, shorter refill -- not the mechanic.
                    if (gutWall != null)
                        gutWall.MucusTurnoverLevel = shop.LevelOf(ShopItem.BarrierMucusTurnover);
                }

                // Sprint 29: the four host rows that used to take ATP and do
                // nothing. They are no longer hatched "planned" in the shop.
                ImmunologyTD.Grid.HostDefence.EndosomeTrapLevel = shop.LevelOf(ShopItem.HostReducedViralEntry);
                ImmunologyTD.Grid.HostDefence.GlycocalyxLevel = shop.LevelOf(ShopItem.HostBacterialResistance);
                ImmunologyTD.Grid.HostDefence.DsRnaSensorLevel = shop.LevelOf(ShopItem.HostDsRnaSensor);
                ImmunologyTD.Grid.HostDefence.ComplementLevel = shop.LevelOf(ShopItem.ComplementBaseline);
                {
                }
            }

            RefreshViews();

            if (rounds != null && rounds.Phase != lastPhase)
            {
                // The selection is cleared on a phase change: a panel left
                // floating over a slot from the previous phase is stale. The
                // shop tray never collapses (Sprint 21); an expanded
                // knowledge card closes when a round starts.
                marrow?.ClearSelection();
                if (rounds.Phase == RoundPhase.Active) knowledgeView.CloseExpanded();
                lastPhase = rounds.Phase;
            }

            RefreshSelection();

            for (int i = 0; i < worldLabels.Count; i++) worldLabels[i].Refresh(root.panel);
            marrowTag?.Refresh(root.panel);

            debug.TickFrameCost();
            if (debugVisible) debug.Refresh(marrow != null && marrow.SelectedSlotIndex.HasValue
                ? marrow.SelectedSlotIndex.Value : -1);
        }

        /// <summary>One pass of every polled view.
        ///
        /// **Public on purpose (Sprint 35).** Update() does not run in
        /// Editor batchmode, so before this existed the only headless
        /// signal about the UI was "constructing it did not throw"
        /// (BootstrapSmoke). A harness can now drive a real
        /// RoundController through its phases, call this, and read what the
        /// screen says through <see cref="UiProbe"/> -- which is what it
        /// takes to catch a caption that is written and never shown.</summary>
        public void RefreshViews()
        {
            if (!built) return;
            hud.Refresh(wallet, rounds, spawner);
            banner.Refresh(rounds);
            gameOverView.Refresh(rounds, tally, knowledge);
            shopView.Refresh();
            knowledgeView.Refresh(root.panel, rounds != null ? (int)rounds.Phase : -1);
            bandTabs.Refresh(root.panel);
        }

        /// <summary>Sprint 36: the selection-driven panels (tower picker,
        /// upgrade panel) are refreshed from Update, which batchmode never
        /// runs. Public for the same reason RefreshViews is: so a harness
        /// can select a slot and read what the upgrade panel says.</summary>
        public void RefreshPanels()
        {
            if (built) RefreshSelection();
        }

        private void ReadKeys()
        {
            if (Input.GetKeyDown(KeyCode.BackQuote))
            {
                debugVisible = !debugVisible;
                UiTheme.Show(debug.Root, debugVisible);
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ClearSelection();
                knowledgeView?.CloseExpanded();
                banner?.Dismiss();
            }

            // Sprint 13's flash preview, moved off HudOverlay unchanged: one
            // frame that fires all five effect flashes across the tissue
            // band for a visual QA of the shapes.
            if (board != null && Input.GetKeyDown(KeyCode.F9)) PlayFlashPreview();
        }

        /// <summary>A click that hits neither a panel nor a slot clears the
        /// selection (§4). OnMouseDown runs *before* Update in the same
        /// frame, so a click that just selected a slot is recognised by its
        /// frame stamp rather than by re-raycasting.</summary>
        private void HandleClickAway()
        {
            // Sprint 36: the profile goes away on a click anywhere else
            // (Director: "you have to click the same pathogen to close the
            // menu, it should just go away if you click somewhere else").
            // A press on the ribbon is NOT a click away -- it may be a
            // click on another card, which should switch profiles rather
            // than close and reopen, or the start of a drag-scroll.
            if (Input.GetMouseButtonDown(0) && knowledgeView != null && knowledgeView.IsExpanded)
            {
                var p = ScreenToPanel(Input.mousePosition);
                if (ProfileClosesOnPress(true, Over(knowledgeView.Root, p), Over(knowledgeView.Expanded, p)))
                    knowledgeView.CloseExpanded();
            }

            if (marrow == null || !Input.GetMouseButtonDown(0)) return;
            if (marrow.LastSelectionFrame == Time.frameCount) return;
            if (!marrow.SelectedSlotIndex.HasValue) return;
            if (PointerOverUi(Input.mousePosition)) return;
            marrow.ClearSelection();
        }

        /// <summary>Whether a screen point is over one of the visible
        /// panels. Panel space is the screen scaled uniformly by
        /// PanelSettings, so one ratio converts between them; the Y axis
        /// flips (UITK's origin is top-left, Input's is bottom-left).</summary>
        private bool PointerOverUi(Vector3 screenPos)
        {
            var p = ScreenToPanel(screenPos);
            return Over(hud.Root, p) || Over(shopView.Root, p)
                || Over(knowledgeView.Root, p) || Over(knowledgeView.Expanded, p)
                || Over(upgrade.Root, p) || Over(picker.Root, p) || Over(banner.Root, p)
                || (debugVisible && Over(debug.Root, p));
        }

        private static bool Over(VisualElement e, Vector2 panelPoint) =>
            e != null && e.resolvedStyle.display != DisplayStyle.None && e.worldBound.Contains(panelPoint);

        private Vector2 ScreenToPanel(Vector3 screenPos)
        {
            float width = root.resolvedStyle.width;
            float scale = Screen.width > 0 && width > 0f ? width / Screen.width : 1f;
            return new Vector2(screenPos.x * scale, (Screen.height - screenPos.y) * scale);
        }

        /// <summary>Shows the picker for an empty selected slot, the upgrade
        /// panel for a placed one, neither for no selection -- and keeps
        /// whichever is up pinned to its slot as the panel resizes.</summary>
        private void RefreshSelection()
        {
            if (marrow == null) return;

            int? sel = marrow.SelectedSlotIndex;

            if (!sel.HasValue)
            {
                if (shownSlot >= 0)
                {
                    UiTheme.Show(upgrade.Root, false);
                    UiTheme.Show(picker.Root, false);
                    shownSlot = -1;
                }
                return;
            }

            bool placed = marrow.GetSlotState(sel.Value) == BoneMarrowSlotState.Placed;

            // Re-target on a new slot, and on the slot the picker is open on
            // becoming placed -- buying a tower should swap straight to its
            // roster rather than making the player click the slot again.
            if (sel.Value != shownSlot || placed != shownPlaced)
            {
                if (placed) upgrade.SetTarget(marrow, sel.Value);
                else picker.SetTarget(marrow, sel.Value);
                shownSlot = sel.Value;
                shownPlaced = placed;
            }

            UiTheme.Show(upgrade.Root, placed);
            UiTheme.Show(picker.Root, !placed);

            var panel = placed ? upgrade.Root : picker.Root;
            if (placed) upgrade.Refresh(); else picker.Refresh();
            AnchorToSlot(panel, marrow.GetSlotWorldPosition(sel.Value));
        }

        /// <summary>Floats a panel beside its slot (SPRINT_PLAN.md decision
        /// 2), clamped inside the screen. Anchored to the slot's *right*
        /// because the marrow column hugs the left edge of the base band and
        /// the tissue band -- the half of the screen with room in it -- is
        /// to its right.</summary>
        private void AnchorToSlot(VisualElement panel, Vector3 worldPos)
        {
            if (root.panel == null || Camera.main == null) return;

            Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, worldPos, Camera.main);

            float w = panel.resolvedStyle.width;
            float h = panel.resolvedStyle.height;
            if (float.IsNaN(w) || w <= 0f) return;   // first frame, before layout

            float pad = 4 * UiTheme.S;
            float x = p.x + pad + 24f;
            float y = p.y - h * 0.5f;

            float maxX = root.resolvedStyle.width - w - pad;
            float maxY = root.resolvedStyle.height - h - pad;
            panel.style.left = Mathf.Clamp(x, pad, Mathf.Max(pad, maxX));
            panel.style.top = Mathf.Clamp(y, pad, Mathf.Max(pad, maxY));
        }

        private void PlayFlashPreview()
        {
            float sz = BoardConfig.FineTileWorldSize * BoardConfig.FineSubdivision;
            int mid = board.Rows / 2;
            int c0 = board.Columns / 2 - 6;
            DegranulationFlash.Play(board.CoarseToWorldCenter(new CoarseCoord(c0 + 0, mid)), sz, DegranulationFlash.GranuleBurstColor);
            DegranulationFlash.Play(board.CoarseToWorldCenter(new CoarseCoord(c0 + 3, mid)), sz, DegranulationFlash.BreachBurstColor);
            DegranulationFlash.Play(board.CoarseToWorldCenter(new CoarseCoord(c0 + 6, mid)), sz, DegranulationFlash.EfferocytosisColor);
            DegranulationFlash.Play(board.CoarseToWorldCenter(new CoarseCoord(c0 + 9, mid)), sz * 1.5f, DegranulationFlash.StressKillColor);
            DegranulationFlash.Play(board.CoarseToWorldCenter(new CoarseCoord(c0 + 12, mid)), sz, DegranulationFlash.KnowledgeMatchColor);
        }
    }
}
