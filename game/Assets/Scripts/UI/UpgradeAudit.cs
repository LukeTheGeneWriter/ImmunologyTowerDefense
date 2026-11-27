using ImmunologyTD.Units;

namespace ImmunologyTD.UI
{
    /// <summary>
    /// Sprint 29. A public, read-only view of the progenitor upgrade
    /// catalog, for the verification harness.
    ///
    /// Same reasoning as <see cref="UiTextAudit"/>: the catalog is internal
    /// to the UI assembly and should stay that way, while the harness lives
    /// in the Editor assembly and only needs the answers. Widening the
    /// catalog itself cascades — its nested Row type would have to go
    /// public too, and then so would everything Row touches.
    ///
    /// What the harness checks through this: that no tower ships with an
    /// empty upgrade panel, and that every row actually writes a field.
    /// Both have been shipped wrong at least once.
    /// </summary>
    public static class UpgradeAudit
    {
        public readonly struct RowInfo
        {
            public readonly string Name;
            public readonly int Cap;
            public readonly int Price;
            /// <summary>Sprint 36: the player-facing effect and the
            /// mechanism line behind it, so a harness can check every row
            /// teaches something and that the two are not the same sentence.</summary>
            public readonly string Effect, Mechanism;
            /// <summary>**Sprint 39: the row's claim about the code.**
            /// `Row.FieldLabel` -- "UnitLifecycleTuning.KillLimit 5 → +2/lvl"
            /// -- states a field, a base value and a per-level step. It was
            /// deliberately withheld from the harness, so no check had ever
            /// compared one of those claims to the tuning default it names,
            /// and the neutrophil row went on saying its base was 3 for the
            /// sixteen sprints since the shipped profile became 5. A claim
            /// about the code is exactly the thing a harness should own.</summary>
            public readonly string FieldLabel;

            public RowInfo(string name, int cap, int price, string effect = null,
                string mechanism = null, string fieldLabel = null)
            {
                Name = name; Cap = cap; Price = price; Effect = effect; Mechanism = mechanism;
                FieldLabel = fieldLabel;
            }
        }

        /// <summary>Sprint 36: the body-shop rows, same shape, so the
        /// teaching text on both surfaces is audited by one harness.</summary>
        public static RowInfo[] ShopRows()
        {
            var list = new System.Collections.Generic.List<RowInfo>();
            foreach (var (name, effect, why) in ShopView.TeachingText())
                list.Add(new RowInfo(name, 0, 0, effect, why));
            return list.ToArray();
        }

        /// <summary>**Sprint 39: the tower-picker blurbs.** These were not
        /// exposed, so no harness could read the card a player sees before
        /// buying a tower -- and the cytotoxic T cell's blurb went on saying
        /// "precise kill · the cell survives" for over a month after the
        /// team corrected exactly that claim and set `ApoptoticKill = true`.
        /// It was the last live instance of a retired teaching claim in the
        /// repo, sitting at the point of purchase, invisible to the
        /// harness.</summary>
        public static string PickerBlurb(UnitKind kind) =>
            ProgenitorUpgradeCatalog.PickerBlurb(kind);

        public static string LockedBlurb(UnitKind kind) =>
            ProgenitorUpgradeCatalog.LockedBlurb(kind);

        /// <summary>Sprint 39: the two-line label actually drawn on each shop
        /// tile, which carries hand-placed hyphens and newlines.</summary>
        public static (string name, string shortLabel)[] ShopTileLabels()
        {
            var list = new System.Collections.Generic.List<(string, string)>();
            foreach (var (name, shortLabel) in ShopView.TileLabels())
                list.Add((name, shortLabel));
            return list.ToArray();
        }

        public static int RowCountFor(UnitKind kind) =>
            ProgenitorUpgradeCatalog.RowCountFor(kind);

        public static RowInfo[] RowsFor(UnitKind kind)
        {
            var rows = ProgenitorUpgradeCatalog.RowsFor(kind);
            var outRows = new RowInfo[rows.Length];
            for (int i = 0; i < rows.Length; i++)
                outRows[i] = new RowInfo(rows[i].Name, rows[i].Cap, rows[i].BasePrice,
                    rows[i].Effect, rows[i].Mechanism, rows[i].FieldLabel);
            return outRows;
        }
    }
}
