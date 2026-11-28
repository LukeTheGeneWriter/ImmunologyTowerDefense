using System;

namespace ImmunologyTD.Economy
{
    /// <summary>
    /// What the player has bought in the buy-phase shop, per run (Sprint 11).
    ///
    /// <see cref="TryBuy"/> spends ATP and raises the item's level; that is
    /// the entire effect **of this class** -- but Sprint 39 corrected the
    /// note that used to follow, which claimed nothing read
    /// <see cref="LevelOf"/> to change the simulation. Seven of the eight
    /// rows drive real mechanics; <c>UiController.Update</c> is the bridge.
    /// Worth knowing when reading this file: there are no events and no side
    /// effects here, so every shop effect is a per-frame re-push elsewhere.
    /// Plain reference type, constructed by
    /// <c>GameBootstrap</c> and passed by reference, same shape as
    /// <c>AtpWallet</c> / <c>KnowledgeLedger</c>.
    /// </summary>
    public class ShopLedger
    {
        // Indexed by (int)ShopItem.
        private readonly int[] levels = new int[Enum.GetValues(typeof(ShopItem)).Length];

        /// <summary>Bumped on every purchase, so a poller (the HUD) can tell
        /// cheaply whether anything changed.</summary>
        public int Revision { get; private set; }

        /// <summary>How many levels of <paramref name="item"/> are owned (0 =
        /// not bought).</summary>
        public int LevelOf(ShopItem item) => levels[(int)item];

        public bool Owns(ShopItem item) => levels[(int)item] > 0;

        /// <summary>
        /// Sprint 40: true when <paramref name="item"/> has hit its cap and
        /// may not be bought again. <c>ShopTuning.MaxLevelFor</c> returns 0
        /// for every row but the endosome trap, so this is false everywhere
        /// else and no tuned row changes behaviour.
        /// </summary>
        public bool IsMaxed(ShopItem item)
        {
            int max = ShopTuning.MaxLevelFor(item);
            return max > 0 && levels[(int)item] >= max;
        }

        /// <summary>Price of the next level of <paramref name="item"/>.</summary>
        public int NextPrice(ShopItem item) => ShopTuning.PriceFor(item, levels[(int)item]);

        public bool CanBuy(ShopItem item, AtpWallet wallet) =>
            wallet != null && !IsMaxed(item) && wallet.CanAfford(NextPrice(item));

        /// <summary>Spends the next level's price from <paramref name="wallet"/>
        /// and increments the level. False (and no change) if unaffordable or
        /// the wallet is null. **No side effect beyond the ledger + wallet.**
        /// Sprint 40: also false, and nothing spent, once the item is maxed
        /// — the refusal happens BEFORE <c>TrySpend</c>, so a maxed row
        /// cannot take the player's ATP.</summary>
        public bool TryBuy(ShopItem item, AtpWallet wallet)
        {
            if (wallet == null) return false;
            if (IsMaxed(item)) return false;
            if (!wallet.TrySpend(NextPrice(item))) return false;
            levels[(int)item]++;
            Revision++;
            return true;
        }

        public void Reset()
        {
            for (int i = 0; i < levels.Length; i++) levels[i] = 0;
            Revision++;
        }
    }
}
