// Recul réduit quand on pare. Calcul dans ParryRules.cs.
//
// Character.RPC_Damage appelle BlockAttack (dégâts parés, stamina, chancellement) puis ApplyPushback(hit) avec la
// poussée entière de l'attaque : le jeu ne réduit jamais le recul d'une parade. On réduit hit.m_pushForce à la sortie
// de BlockAttack, juste avant ApplyPushback. RPC_Damage tourne chez le propriétaire du joueur touché : le mod n'agit
// que pour celui qui l'a, sans rien demander au serveur ni aux autres.
//
// Parade parfaite : même test que Humanoid.BlockAttack (bonus de parade > 1, bouclier levé depuis moins de 0,25 s),
// lu avant que la méthode ne s'exécute. Garde brisée (plus de stamina ou chancellement) : recul entier, comme avant.
using HarmonyLib;

namespace EmeraudeCombat
{
    [HarmonyPatch(typeof(Humanoid), "BlockAttack")]
    static class ParryPushbackPatch
    {
        static readonly AccessTools.FieldRef<Humanoid, float> BlockTimer = AccessTools.FieldRefAccess<Humanoid, float>("m_blockTimer");
        static readonly System.Func<Humanoid, ItemDrop.ItemData> CurrentBlocker =
            AccessTools.MethodDelegate<System.Func<Humanoid, ItemDrop.ItemData>>(AccessTools.Method(typeof(Humanoid), "GetCurrentBlocker"));

        static void Prefix(Humanoid __instance, out bool __state)
        {
            __state = false;
            var blocker = CurrentBlocker(__instance);
            if (blocker == null)
                return;
            float timer = BlockTimer(__instance);
            __state = blocker.m_shared.m_timedBlockBonus > 1f && timer != -1f && timer < 0.25f;
        }

        static void Postfix(Humanoid __instance, HitData hit, bool __result, bool __state)
        {
            if (!__result || hit == null || !(__instance is Player))
                return;
            bool held = __instance.HaveStamina() && !__instance.IsStaggering();
            hit.m_pushForce *= ParryRules.PushbackFactor(held, __state, Plugin.ParryPushback.Value, Plugin.PerfectParryPushback.Value);
        }
    }
}
