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

        private readonly Array<Strategy> _common, _rare, _epic, _legendary;
        private readonly float _commonWeight, _rareWeight, _epicWeight, _legendaryWeight;
        private readonly Array<EvolutionRecipe> _recipes;

        public bool IncludeEvolutions { get; set; } = true;
        public bool AllowDuplicates { get; set; } = false;
        public Func<Strategy, bool> IsEligible { get; set; }

        public UpgradeRoller(
            Array<Strategy> common, Array<Strategy> rare, Array<Strategy> epic, Array<Strategy> legendary,
            float commonWeight, float rareWeight, float epicWeight, float legendaryWeight,
            Array<EvolutionRecipe> recipes
        )
        {
            _common = common;
            _rare = rare;
            _epic = epic;
            _legendary = legendary;

            _commonWeight = commonWeight;
            _rareWeight = rareWeight;
            _epicWeight = epicWeight;
            _legendaryWeight = legendaryWeight;

            _recipes = recipes;
        }

        public List<UpgradeChoice> Roll(int slots, InventoryManager inventory)
        {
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

            return choices;
        }

        public void RemoveFromTable(UpgradeChoice choice)
        {
            TableFor(choice.Rarity).Remove(choice.Strategy);
        }

        private UpgradeChoice RollRegular(HashSet<Strategy> picked)
        {
            float totalWeight = _commonWeight + _rareWeight + _epicWeight + _legendaryWeight;

            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                Rarity rarity = RollRarity((float)GD.RandRange(0f, totalWeight));
                Strategy candidate = PickFrom(TableFor(rarity), picked);
                if (candidate != null)
                {
                    picked.Add(candidate);
                    return new UpgradeChoice(candidate, rarity);
                }
            }

            foreach (Rarity rarity in FallbackOrder)
            {
                Strategy candidate = PickFrom(TableFor(rarity), picked);
                if (candidate != null)
                {
                    picked.Add(candidate);
                    return new UpgradeChoice(candidate, rarity);
                }
            }

            foreach (Rarity rarity in FallbackOrder)
            {
                Strategy candidate = PickFrom(TableFor(rarity), null);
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
            return IsEligible == null || IsEligible(strategy);
        }

        private Rarity RollRarity(float roll)
        {
            if (roll <= _legendaryWeight) return Rarity.Legendary;
            if (roll <= _legendaryWeight + _epicWeight) return Rarity.Epic;
            if (roll <= _legendaryWeight + _epicWeight + _rareWeight) return Rarity.Rare;
            return Rarity.Common;
        }

        private Array<Strategy> TableFor(Rarity rarity) => rarity switch
        {
            Rarity.Rare => _rare,
            Rarity.Epic => _epic,
            Rarity.Legendary => _legendary,
            _ => _common
        };
    }
}