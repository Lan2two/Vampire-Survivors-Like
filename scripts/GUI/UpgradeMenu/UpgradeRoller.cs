namespace SurvivorsGame
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using Godot;
    using Godot.Collections;

    public sealed class UpgradeRoller
    {
        private const int MaxAttempts = 10;
        private static readonly Rarity[] FallbackOrder = { Rarity.Common, Rarity.Rare, Rarity.Epic, Rarity.Legendary };

        private readonly UpgradeTable _table;
        private readonly Array<EvolutionRecipe> _recipes;
        private InventoryManager _inventory;

        public bool IncludeEvolutions { get; set; } = true;
        public bool AllowDuplicates { get; set; } = false;
        public Func<Strategy, bool> IsEligible { get; set; }

        public UpgradeRoller(UpgradeTable table, Array<EvolutionRecipe> recipes)
        {
            _table = table;
            _recipes = recipes;
        }

        public List<UpgradeChoice> Roll(int slots, InventoryManager inventory)
        {
            _inventory = inventory;

            List<UpgradeChoice> choices = new(slots);
            HashSet<Strategy> picked = new();

            List<EvolutionRecipe> ready = new();
            if (IncludeEvolutions && _recipes != null)
            {
                foreach (EvolutionRecipe recipe in _recipes)
                {
                    if (recipe != null && recipe.IsAvailable(inventory)) ready.Add(recipe);
                }
            }

            int nextEvolution = 0;
            for (int i = 0; i < slots; i++)
            {
                if (nextEvolution < ready.Count && (slots == 1 || i < slots - 1))
                {
                    choices.Add(new UpgradeChoice(ready[nextEvolution++].Result, Rarity.Legendary, true));
                    continue;
                }

                choices.Add(RollRegular(picked));
            }

            _inventory = null;
            return choices;
        }

        private UpgradeChoice RollRegular(HashSet<Strategy> picked)
        {
            if (_table == null) return null;

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                Rarity rarity = _table.RarityForRoll((float)GD.RandRange(0f, _table.TotalWeight));
                Strategy candidate = PickFrom(_table.ForRarity(rarity), picked);
                if (candidate != null)
                {
                    picked.Add(candidate);
                    return new UpgradeChoice(candidate, rarity);
                }
            }

            foreach (Rarity rarity in FallbackOrder)
            {
                Strategy candidate = PickFrom(_table.ForRarity(rarity), picked);
                if (candidate != null)
                {
                    picked.Add(candidate);
                    return new UpgradeChoice(candidate, rarity);
                }
            }

            foreach (Rarity rarity in FallbackOrder)
            {
                Strategy candidate = PickFrom(_table.ForRarity(rarity), null);
                if (candidate != null)
                {
                    return new UpgradeChoice(candidate, rarity);
                }
            }

            return null;
        }

        private Strategy PickFrom(Array<Strategy> table, HashSet<Strategy> picked)
        {
            if (table == null) return null;

            int candidates = 0;
            foreach (Strategy strategy in table)
            {
                if (IsCandidate(strategy, picked)) candidates++;
            }
            if (candidates == 0) return null;

            int pick = GD.RandRange(0, candidates - 1);
            foreach (Strategy strategy in table)
            {
                if (IsCandidate(strategy, picked) && pick-- == 0) return strategy;
            }

            return null;
        }

        private bool IsCandidate(Strategy strategy, HashSet<Strategy> picked)
        {
            if (strategy == null) return false;
            if (!AllowDuplicates && picked != null && picked.Contains(strategy)) return false;
            if (_inventory != null && _inventory.CountOwned(strategy) >= strategy.MaxStackSize) return false;
            return IsEligible == null || IsEligible(strategy);
        }
    }
}