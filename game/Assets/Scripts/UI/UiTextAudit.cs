using System.Collections.Generic;
using ImmunologyTD.Pathogens;
using ImmunologyTD.Units;
using ImmunologyTD.Adaptive;
using ImmunologyTD.Rounds;

namespace ImmunologyTD.UI
{
    /// <summary>
    /// Sprint 25. Walks every player-facing string and reports any that the
    /// shipped UI font cannot actually draw.
    ///
    /// **This exists because of a bug that shipped.** The gamma-delta T
    /// cell's shop card was named "γδ T cell (IEL)" and the NK card's blurb
    /// read "IFN-γ" — and Nunito contains no Greek block at all. UI Toolkit
    /// does not warn, does not error, and does not draw a missing-glyph
    /// box: the characters are simply absent. The cards rendered, slightly
    /// wrong, through a build, a sprite dump and a playtest, and were
    /// finally caught by the Director's eye.
    ///
    /// A public audit surface rather than making <see cref="UiTheme"/>
    /// public: the verification harness lives in the Editor assembly and
    /// only needs the answer, not the whole theme.
    /// </summary>
    public static class UiTextAudit
    {
        public readonly struct Offender
        {
            public readonly string Where;
            public readonly string Text;
            public readonly char Character;

            public Offender(string where, string text, char character)
            {
                Where = where; Text = text; Character = character;
            }

            public override string ToString() =>
                $"{Where}: '{Text}' contains U+{(int)Character:X4}";
        }

        /// <summary>Every unrenderable player-facing string. Empty = clean.</summary>
        public static List<Offender> FindUnrenderable()
        {
            var bad = new List<Offender>();

            void Probe(string where, string text)
            {
                if (UiTheme.IsRenderable(text)) return;
                bad.Add(new Offender(where, text, UiTheme.FirstUnrenderable(text)));
            }

            foreach (UnitKind k in System.Enum.GetValues(typeof(UnitKind)))
            {
                Probe($"DisplayName({k})", ProgenitorUpgradeCatalog.DisplayName(k));
                Probe($"PickerBlurb({k})", ProgenitorUpgradeCatalog.PickerBlurb(k));
                Probe($"LockedBlurb({k})", ProgenitorUpgradeCatalog.LockedBlurb(k));
                foreach (var row in ProgenitorUpgradeCatalog.RowsFor(k))
                {
                    Probe($"upgrade name({k})", row.Name);
                    Probe($"upgrade effect({k})", row.Effect);
                    Probe($"upgrade mechanism({k})", row.Mechanism);
                    // Sprint 39: the debug readout draws this one
                    // (DebugReadoutView), so it is on screen and was unprobed.
                    Probe($"upgrade field label({k})", row.FieldLabel);
                }
            }

            foreach (PathogenSpecies sp in System.Enum.GetValues(typeof(PathogenSpecies)))
            {
                Probe($"species name({sp})", SpeciesRoster.NameOf(sp));
                Probe($"species short({sp})", SpeciesRoster.ShortNameOf(sp));
                // Sprint 36: the profile.
                var profile = SpeciesRoster.Get(sp);
                Probe($"species kind({sp})", profile.Kind);
                Probe($"species strategy({sp})", profile.Strategy);
                Probe($"species warning({sp})", profile.Warning);
                if (profile.Counters != null)
                    foreach (var c in profile.Counters)
                    {
                        Probe($"species counter title({sp})", c.Title);
                        Probe($"species counter why({sp})", c.Why);
                    }
            }

            foreach (var (name, effect, why) in ShopView.TeachingText())
            {
                // **Sprint 39: the NAME was never probed.** This audit exists
                // because "γδ T cell (IEL)" shipped as a CARD NAME into a
                // font with no Greek block -- and the one string class it did
                // not check was card names. The name was yielded and thrown
                // away right here. Tile labels too: those carry hand-placed
                // hyphens and newlines ("Glyco-\ncalyx") that a copy edit
                // will eventually disturb.
                Probe($"shop name({name})", name);
                Probe($"shop effect({name})", effect);
                Probe($"shop mechanism({name})", why);
            }
            foreach (var (name, shortLabel) in ShopView.TileLabels())
                Probe($"shop tile label({name})", shortLabel);

            // Sprint 39: the 40 round taglines are drawn in the HUD round bar
            // and in the round banner, and were unprobed.
            for (int n = 1; n <= RoundScript.ScriptedRounds; n++)
                Probe($"round tagline({n})", RoundScript.ForRound(n).Tagline);

            foreach (var rung in KnowledgeLadder.Rungs) Probe("ladder rung", rung.ShortName);

            return bad;
        }

        /// <summary>Exposed so the harness can prove the guard itself works.
        /// A test that only ever passes is not a test.</summary>
        public static bool IsRenderable(string text) => UiTheme.IsRenderable(text);
    }
}
