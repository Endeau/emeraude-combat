// Règles pures du recul en parade (sans Unity, testées par tests/).
namespace EmeraudeCombat
{
    public static class ParryRules
    {
        // Part de la poussée gardée, en pourcentage de celle du jeu. Garde brisée : poussée entière.
        public static float PushbackFactor(bool held, bool perfect, float parryPercent, float perfectPercent)
        {
            if (!held)
                return 1f;
            float percent = perfect ? perfectPercent : parryPercent;
            return percent < 0f ? 0f : percent / 100f;
        }
    }
}
