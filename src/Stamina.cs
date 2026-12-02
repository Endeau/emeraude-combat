// Stamina sans pénalité de vitesse : l'équipement lourd ralentit toujours, mais ne rend plus la course, le saut et la
// roulade plus chers. Calculs dans StaminaRules.cs.
//
// Postfixes des modificateurs de Player (et non des méthodes qui dépensent la stamina) : ils servent aussi au grappin
// et au double saut d'Epic Loot. Priorité basse : on passe après les enchantements d'Epic Loot (priorité normale),
// qui ajoutent leur part au modificateur, et avant son plancher de coût (priorité 0), qui reste respecté.
using HarmonyLib;

namespace EmeraudeCombat
{
    [HarmonyPatch(typeof(Player), nameof(Player.GetEquipmentJumpStaminaModifier))]
    static class JumpStaminaPatch
    {
        [HarmonyPriority(Priority.Low)]
        static void Postfix(Player __instance, ref float __result)
        {
            if (Plugin.IgnoreMovementPenalty.Value)
                __result = StaminaRules.AdditiveModifier(__result, __instance.GetEquipmentMovementModifier());
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.GetEquipmentDodgeStaminaModifier))]
    static class DodgeStaminaPatch
    {
        [HarmonyPriority(Priority.Low)]
        static void Postfix(Player __instance, ref float __result)
        {
            if (Plugin.IgnoreMovementPenalty.Value)
                __result = StaminaRules.AdditiveModifier(__result, __instance.GetEquipmentMovementModifier());
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.GetEquipmentRunStaminaModifier))]
    static class RunStaminaPatch
    {
        [HarmonyPriority(Priority.Low)]
        static void Postfix(Player __instance, ref float __result)
        {
            if (Plugin.IgnoreMovementPenalty.Value)
                __result = StaminaRules.RunModifier(__result, __instance.GetEquipmentMovementModifier());
        }
    }
}
