// Uniques Epic Loot au maximum : un objet unique (légendaire nommé, pièce de set comprise) reçoit chaque effet
// à la plus haute valeur de sa fourchette, au lieu d'un tirage au hasard.
//
// Le nombre d'effets et les valeurs des effets propres à chaque unique se règlent par les patchs JSON du serveur
// (EpicLoot/patches/reve-emeraude-uniques-*.json). Les autres effets d'un unique sont tirés dans magiceffects.json,
// commun à tous les objets magiques : seul du code peut les mettre au maximum pour les uniques seulement.
//
// Deux endroits tirent des valeurs pour un objet existant ou neuf :
//  - LootRoller.RollMagicItem(ItemRarity, …) : butin des monstres, table d'enchantement, identification ;
//  - LootRoller.RollAugmentEffects : les choix proposés quand on augmente un effet à la table.
// Le tirage se fait chez le joueur qui crée l'objet : chaque joueur a besoin du mod.
//
// Epic Loot n'est pas référencé à la compilation : tout passe par réflexion, et rien n'est patché s'il manque.
using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;

namespace EmeraudeCombat
{
    static class EpicLootUniques
    {
        internal const string EpicLootGuid = "randyknapp.mods.epicloot";

        static FieldInfo itemRarity, itemLegendaryId, itemEffects, effectValue, valueMin, valueMax, valueIncrement;
        static PropertyInfo effectType;
        static MethodInfo legendaryEffectValues, effectDefTryGet, valuesForRarity;
        static bool warned;

        internal static void Patch(Harmony harmony)
        {
            Type lootRoller = AccessTools.TypeByName("EpicLoot.LootRoller");
            Type magicItem = AccessTools.TypeByName("EpicLoot.MagicItem");
            Type magicItemEffect = AccessTools.TypeByName("EpicLoot.MagicItemEffect");
            Type rarity = AccessTools.TypeByName("EpicLoot.ItemRarity");
            Type definitions = AccessTools.TypeByName("EpicLoot.MagicItemEffectDefinitions");
            Type definition = AccessTools.TypeByName("EpicLoot.MagicItemEffectDefinition");
            Type valueDef = AccessTools.TypeByName("EpicLoot.MagicItemEffectDefinition+ValueDef");
            Type helper = AccessTools.TypeByName("EpicLoot.LegendarySystem.UniqueLegendaryHelper");

            MethodInfo roll = lootRoller == null || rarity == null ? null : AccessTools.Method(lootRoller, "RollMagicItem",
                new[] { rarity, typeof(ItemDrop.ItemData), typeof(float), typeof(float) });
            MethodInfo augment = lootRoller == null || magicItem == null ? null : AccessTools.Method(lootRoller, "RollAugmentEffects",
                new[] { typeof(ItemDrop.ItemData), magicItem, typeof(int) });

            itemRarity = magicItem == null ? null : AccessTools.Field(magicItem, "Rarity");
            itemLegendaryId = magicItem == null ? null : AccessTools.Field(magicItem, "LegendaryID");
            itemEffects = magicItem == null ? null : AccessTools.Field(magicItem, "Effects");
            effectType = magicItemEffect == null ? null : AccessTools.Property(magicItemEffect, "EffectType");
            effectValue = magicItemEffect == null ? null : AccessTools.Field(magicItemEffect, "EffectValue");
            valueMin = valueDef == null ? null : AccessTools.Field(valueDef, "MinValue");
            valueMax = valueDef == null ? null : AccessTools.Field(valueDef, "MaxValue");
            valueIncrement = valueDef == null ? null : AccessTools.Field(valueDef, "Increment");
            legendaryEffectValues = helper == null ? null : AccessTools.Method(helper, "GetLegendaryEffectValues");
            effectDefTryGet = definitions == null ? null : AccessTools.Method(definitions, "TryGet");
            valuesForRarity = definition == null ? null : AccessTools.Method(definition, "GetValuesForRarity");

            if (roll == null || augment == null || itemRarity == null || itemLegendaryId == null || itemEffects == null
                || effectType == null || effectValue == null || valueMin == null || valueMax == null || valueIncrement == null
                || legendaryEffectValues == null || effectDefTryGet == null || valuesForRarity == null)
            {
                Plugin.Log.LogWarning("Epic Loot found but its code changed: unique items keep their random values.");
                return;
            }

            harmony.Patch(roll, postfix: new HarmonyMethod(typeof(EpicLootUniques), nameof(AfterRollMagicItem)));
            harmony.Patch(augment, postfix: new HarmonyMethod(typeof(EpicLootUniques), nameof(AfterRollAugmentEffects)));
        }

        static void AfterRollMagicItem(object __result, float powerlevelMod)
        {
            if (!Plugin.UniqueMaxValues.Value || !IsUnique(__result))
                return;
            float scale = float.IsNaN(powerlevelMod) || powerlevelMod <= 0f ? 1f : powerlevelMod;
            foreach (object effect in (IList)itemEffects.GetValue(__result))
                Maximize(__result, effect, scale);
        }

        // Les choix proposés à l'augmentation, sauf le dernier : c'est l'effet actuel de l'objet, laissé tel quel.
        static void AfterRollAugmentEffects(IList __result, object magicItem, int effectIndex)
        {
            if (!Plugin.UniqueMaxValues.Value || __result == null || !IsUnique(magicItem))
                return;
            object current = ((IList)itemEffects.GetValue(magicItem))[effectIndex];
            foreach (object effect in __result)
            {
                if (!ReferenceEquals(effect, current))
                    Maximize(magicItem, effect, 1f);
            }
        }

        static bool IsUnique(object magicItem) =>
            magicItem != null && !string.IsNullOrEmpty((string)itemLegendaryId.GetValue(magicItem));

        static void Maximize(object magicItem, object effect, float scale)
        {
            try
            {
                string type = (string)effectType.GetValue(effect);
                object rarity = itemRarity.GetValue(magicItem);
                object values = legendaryEffectValues.Invoke(null, new[] { itemLegendaryId.GetValue(magicItem), type, rarity });
                if (values == null)
                {
                    object[] args = { type, null };
                    if ((bool)effectDefTryGet.Invoke(null, args) && args[1] != null)
                        values = valuesForRarity.Invoke(args[1], new[] { rarity });
                }
                // Sans fourchette (effet sans valeur) ou sans pas, Epic Loot ne tire rien : on ne touche pas.
                if (values == null || (float)valueIncrement.GetValue(values) == 0f)
                    return;
                float max = UniqueRules.MaxRoll((float)valueMin.GetValue(values), (float)valueMax.GetValue(values),
                    (float)valueIncrement.GetValue(values));
                effectValue.SetValue(effect, max * scale);
            }
            catch (Exception e)
            {
                if (warned)
                    return;
                warned = true;
                Plugin.Log.LogWarning($"Could not raise a unique item's effect to its maximum: {e.Message}");
            }
        }
    }
}
