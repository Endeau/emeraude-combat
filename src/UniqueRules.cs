// Règles pures des valeurs maximales des uniques Epic Loot (sans Unity, testées par tests/).
using System;

namespace EmeraudeCombat
{
    public static class UniqueRules
    {
        // Plus haute valeur que LootRoller.RollEffect peut tirer : MinValue + pas × Increment.
        // Sans pas (Increment ≤ 0), le jeu garde MinValue, on fait de même.
        public static float MaxRoll(float min, float max, float increment)
        {
            if (!(increment > 0f))
                return min;
            int steps = (int)Math.Floor((max - min) / increment + 0.001f);
            return min + Math.Max(0, steps) * increment;
        }
    }
}
