using ImmunologyTD.Adaptive;
using ImmunologyTD.Pathogens;
using ImmunologyTD.Rounds;
using UnityEngine;
using UnityEngine.UIElements;

namespace ImmunologyTD.UI
{
    /// <summary>
    /// Sprint 41 -- the end-of-run screen, for both endings.
    ///
    /// **What it replaces.** A single red `GAME OVER` label in the top-right
    /// HUD strip plus an 11 px caption reading "20 round(s) cleared.", and no
    /// way to start again: the Director's playtest ended at round 20 and the
    /// only way to play a second time was to restart the application.
    /// `BoneMarrowManager.ClearFieldedUnits` had been sitting unused since
    /// Sprint 9 with a comment saying it was "kept on the class for a future
    /// run-restart" -- this is that future.
    ///
    /// **What it reports, and why these numbers.** The Director asked for
    /// "stats". The useful ones are the ones that explain the loss, because
    /// his round-20 loss had a cause he could not see (he bought every
    /// progenitor, no upgrades, so knowledge never moved and the two
    /// knowledge-gated cells stayed dark all game). So the summary leads with
    /// how far the adaptive response actually got, and says plainly when it
    /// never started. A screen that only says "20 rounds" teaches nothing.
    ///
    /// Centred over the board on the float layer: this is the one moment
    /// where covering the board is correct.
    /// </summary>
    internal sealed class GameOverView
    {
        private readonly VisualElement card;
        private readonly Label title;
        private readonly Label subtitle;
        private readonly VisualElement statsBox;
        private readonly Label diagnosis;
        private readonly Button again;

        private int lastRevision = int.MinValue;
        private bool wasShowing;

        internal GameOverView(VisualElement parent, System.Action onPlayAgain)
        {
            card = UiTheme.Card(18);
            card.name = UiNames.GameOverCard;
            card.style.alignItems = Align.Center;
            card.style.minWidth = 300;
            card.pickingMode = PickingMode.Position;

            title = UiTheme.Text("GAME OVER", 30, UiTheme.Bad, Weight.Black, upper: true);
            title.name = UiNames.HudGameOver;
            UiTheme.Outline(title, 2f);
            card.Add(title);

            subtitle = UiTheme.Text("", 13, UiTheme.InkDim, Weight.Bold);
            subtitle.style.marginBottom = 8;
            card.Add(subtitle);

            card.Add(UiTheme.Divider());

            statsBox = new VisualElement();
            statsBox.style.marginTop = 8;
            statsBox.style.marginBottom = 8;
            statsBox.style.minWidth = 250;
            card.Add(statsBox);

            card.Add(UiTheme.Divider());

            // The line that does the teaching. Normal white-space so a full
            // sentence wraps instead of running off the card.
            diagnosis = UiTheme.Text("", 12, UiTheme.Ink);
            diagnosis.style.whiteSpace = WhiteSpace.Normal;
            diagnosis.style.maxWidth = 290;
            diagnosis.style.marginTop = 8;
            diagnosis.style.marginBottom = 10;
            card.Add(diagnosis);

            again = UiTheme.ChunkyButton("Play again", onPlayAgain, px: 15);
            again.name = UiNames.GameOverPlayAgain;
            card.Add(again);

            UiTheme.Show(card, false);
            parent.Add(card);
        }

        /// <summary>One row of the summary: label on the left, value right.</summary>
        private static VisualElement Stat(string label, string value, Color valueColor)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween;
            row.style.marginTop = 2;
            row.style.marginBottom = 2;
            row.Add(UiTheme.Text(label, 12, UiTheme.InkDim));
            row.Add(UiTheme.Text(value, 12, valueColor, Weight.Bold));
            return row;
        }

        internal void Refresh(RoundController rounds, InvasionTally tally, KnowledgeLedger knowledge)
        {
            if (rounds == null) { UiTheme.Show(card, false); return; }

            bool lost = rounds.Phase == RoundPhase.Defeat;
            bool won = rounds.Phase == RoundPhase.Victory;
            bool show = lost || won;
            UiTheme.Show(card, show);
            if (!show) { wasShowing = false; return; }

            // Rebuild only on the transition into the ending, or when the
            // ledger moves. Rebuilding every frame would reallocate the
            // whole card sixty times a second for a screen that never
            // changes once it is up.
            int rev = knowledge != null ? knowledge.Revision : 0;
            if (wasShowing && rev == lastRevision) return;
            wasShowing = true;
            lastRevision = rev;

            title.text = won ? "CURRICULUM COMPLETE" : "GAME OVER";
            title.style.color = won ? UiTheme.Gold : UiTheme.Bad;

            var stats = RunStats.Current;
            float best = 0f;
            var bestSpecies = PathogenSpecies.GenericVirus;
            if (knowledge != null) bestSpecies = knowledge.BestKnown(out best);

            subtitle.text = won
                ? $"All {RoundScript.ScriptedRounds} rounds cleared."
                : $"You held for {rounds.RoundsCleared} round"
                  + (rounds.RoundsCleared == 1 ? "" : "s") + ".";

            statsBox.Clear();
            statsBox.Add(Stat("Rounds cleared", rounds.RoundsCleared.ToString(), UiTheme.Ink));
            statsBox.Add(Stat("Best knowledge",
                best > 0f ? $"{best:F0}% · {SpeciesRoster.NameOf(bestSpecies)}" : "none",
                best > 0f ? UiTheme.Accent : UiTheme.Bad));
            if (stats != null)
            {
                statsBox.Add(Stat("Pathogens killed", stats.Kills.ToString(), UiTheme.Ink));
                statsBox.Add(Stat("Lives lost", stats.LivesLost.ToString(), UiTheme.Ink));
                int mins = (int)(stats.ActiveSeconds / 60f);
                int secs = (int)(stats.ActiveSeconds % 60f);
                statsBox.Add(Stat("Time under attack", $"{mins}m {secs:00}s", UiTheme.Ink));
            }
            if (tally != null)
            {
                statsBox.Add(Stat("Wall breaches", tally.Breaches.ToString(), UiTheme.Ink));
                statsBox.Add(Stat("Reached your body", tally.ReachedBase.ToString(), UiTheme.Ink));
                statsBox.Add(Stat("Flushed away", tally.Excreted.ToString(), UiTheme.Ink));
            }

            diagnosis.text = RunDiagnosis.For(won, best, rounds.RoundsCleared);
            diagnosis.style.color = won ? UiTheme.Ink : UiTheme.Bad;
        }

    }
}
