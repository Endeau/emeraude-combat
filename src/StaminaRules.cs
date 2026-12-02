// Règles pures de la stamina sans pénalité de vitesse (sans Unity, testées par tests/).
//
// Le jeu se sert de la vitesse de l'équipement (somme des m_movementModifier, −5 % par plastron en métal, −10 % par
// bouclier tour…) pour rendre plus chers :
//   saut     : base × (1 − vitesse + modificateurSaut)       (Player.OnJump, grappin, double saut d'Epic Loot)
//   roulade  : base × (1 − vitesse + modificateurRoulade)    (Player.GetDodgeStaminaUse)
//   course   : base × (1 − vitesse) × (1 + modificateurCourse) (Player.CheckRun)
// On ne touche pas à ces calculs : on corrige les modificateurs de saut, de roulade et de course pour que le résultat
// soit celui d'une vitesse sans pénalité. Les bonus de vitesse (Fenring, enchantements) gardent leur effet.
namespace EmeraudeCombat
{
    public static class StaminaRules
    {
        // Part de la vitesse à retirer des coûts : la pénalité seule (négative ou nulle).
        public static float Penalty(float movementModifier) => movementModifier < 0f ? movementModifier : 0f;

        // Saut et roulade : coût = 1 − vitesse + modificateur. Ajouter la pénalité au modificateur l'annule.
        public static float AdditiveModifier(float modifier, float movementModifier)
            => modifier + Penalty(movementModifier);

        // Course : coût = (1 − vitesse) × (1 + modificateur). On cherche le modificateur qui donne
        // (1 − vitesse sans pénalité) × (1 + modificateur d'origine).
        public static float RunModifier(float runModifier, float movementModifier)
        {
            float penalty = Penalty(movementModifier);
            if (penalty == 0f)
                return runModifier;
            float withPenalty = 1f - movementModifier;
            float without = withPenalty + penalty;
            return (1f + runModifier) * without / withPenalty - 1f;
        }
    }
}
