// Emeraude Combat — un chiffre de dégâts par type sur les créatures, une stamina sans pénalité de vitesse
// (voir Stamina.cs), un recul réduit en parade (voir Parry.cs) et les uniques Epic Loot au maximum (voir EpicLootUniques.cs).
//
// Le jeu additionne tous les types d'un coup et affiche un seul chiffre, coloré d'après la part la plus grosse
// AVANT résistances (HitData.ApplyResistance, significantModifier). Une Porcupine améliorée (50 contondant,
// 63 perforant) sur un squelette (faible au contondant, résistant au perforant) affiche donc un chiffre gris
// alors que le contondant compte bien ×1,5.
//
// Chemin d'un coup dans Character.RPC_Damage : ApplyResistance(modificateurs) → armure éventuelle → feu, poison et
// esprit mis à 0 (dégâts sur la durée, affichés à part) → ApplyDamage → DamageText.ShowText(total).
// On note les modificateurs dans ApplyResistance, on prépare les parts dans ApplyDamage (le coup y a ses montants
// finaux), et ShowText envoie un texte par part. Le texte part en RPC vers tous les joueurs : seul celui qui gère
// la créature a besoin du mod pour que tout le monde voie les chiffres séparés.
using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace EmeraudeCombat
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(EpicLootUniques.EpicLootGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "emeraude.combat";
        public const string Name = "Emeraude Combat";
        public const string Version = "1.3.0";

        internal static ConfigEntry<bool> SplitDamageNumbers;
        internal static ConfigEntry<bool> IgnoreMovementPenalty;
        internal static ConfigEntry<float> ParryPushback;
        internal static ConfigEntry<float> PerfectParryPushback;
        internal static ConfigEntry<bool> UniqueMaxValues;
        internal static ManualLogSource Log;

        void Awake()
        {
            Log = Logger;
            SplitDamageNumbers = Config.Bind("Display", "SplitDamageNumbers", true,
                "Show one damage number per damage type on creatures, each with its own color " +
                "(yellow: weak, white: normal, grey: resistant or immune), instead of one combined number.");
            IgnoreMovementPenalty = Config.Bind("Stamina", "IgnoreMovementPenalty", true,
                "The movement speed penalty of heavy armor, weapons and shields still slows you down, but no longer " +
                "makes running, jumping and dodging cost more stamina. Speed bonuses still lower these costs.");
            ParryPushback = Config.Bind("Parry", "Pushback", 30f,
                new ConfigDescription("Percentage of the attack's push you still take when you block it (100 = like the game, 0 = none). " +
                    "A broken guard (no stamina, staggered) always pushes like the game.", new AcceptableValueRange<float>(0f, 100f)));
            PerfectParryPushback = Config.Bind("Parry", "PerfectPushback", 0f,
                new ConfigDescription("Percentage of the attack's push you still take after a perfect parry (100 = like the game, 0 = none).",
                    new AcceptableValueRange<float>(0f, 100f)));
            UniqueMaxValues = Config.Bind("Epic Loot", "UniqueMaxValues", true,
                "Epic Loot unique items (named legendaries and set pieces) get every effect at the top of its range, " +
                "when dropped, enchanted, identified or offered as an augment choice. Each player needs the mod: items are rolled on the player's side.");
            var harmony = new Harmony(Guid);
            harmony.PatchAll(typeof(Plugin).Assembly);
            bool epicLoot = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(EpicLootUniques.EpicLootGuid);
            if (epicLoot)
                EpicLootUniques.Patch(harmony);
            Logger.LogInfo($"{Name} {Version} loaded (split damage numbers: {SplitDamageNumbers.Value}, stamina without movement penalty: {IgnoreMovementPenalty.Value}, parry push: {ParryPushback.Value} %, perfect parry push: {PerfectParryPushback.Value} %, Epic Loot uniques at max: {(epicLoot ? UniqueMaxValues.Value.ToString() : "Epic Loot absent")})");
        }
    }

    static class DamageSplit
    {
        // Dernier coup passé par ApplyResistance, avec ses modificateurs.
        internal static HitData LastHit;
        internal static HitData.DamageTypes LastBase;
        internal static HitData.DamageModifiers LastModifiers;

        // Parts prêtes pour le prochain ShowText, le temps d'un ApplyDamage.
        internal static List<DamagePart> Pending;

        static bool warned;

        internal static Category CategoryOf(HitData.DamageModifier modifier)
        {
            switch (modifier)
            {
                case HitData.DamageModifier.Weak:
                case HitData.DamageModifier.VeryWeak:
                case HitData.DamageModifier.SlightlyWeak:
                    return Category.Weak;
                case HitData.DamageModifier.Normal:
                    return Category.Normal;
                default:
                    return Category.Resistant;
            }
        }

        internal static DamageText.TextType TextTypeOf(Category category)
        {
            switch (category)
            {
                case Category.Weak: return DamageText.TextType.Weak;
                case Category.Resistant: return DamageText.TextType.Resistant;
                default: return DamageText.TextType.Normal;
            }
        }

        // Feu, poison et esprit sont absents : RPC_Damage les met à 0 avant ApplyDamage et les inflige sur la durée.
        internal static IEnumerable<DamagePart> Parts(HitData.DamageTypes before, HitData.DamageTypes after, HitData.DamageModifiers mods)
        {
            yield return new DamagePart(Category.Normal, before.m_damage, after.m_damage);
            yield return Part(mods.m_blunt, before.m_blunt, after.m_blunt);
            yield return Part(mods.m_slash, before.m_slash, after.m_slash);
            yield return Part(mods.m_pierce, before.m_pierce, after.m_pierce);
            yield return Part(mods.m_chop, before.m_chop, after.m_chop);
            yield return Part(mods.m_pickaxe, before.m_pickaxe, after.m_pickaxe);
            yield return Part(mods.m_frost, before.m_frost, after.m_frost);
            yield return Part(mods.m_lightning, before.m_lightning, after.m_lightning);
            yield return Part(mods.m_nonPlayer, before.m_nonPlayer, after.m_nonPlayer);
        }

        // « Ignore » (la coupe d'une hache ou la pioche sur une créature) : le jeu ne compte ce type nulle part,
        // même pas comme immunité. On le traite comme absent du coup, sinon il s'afficherait en 0.
        static DamagePart Part(HitData.DamageModifier modifier, float before, float after)
            => modifier == HitData.DamageModifier.Ignore
                ? new DamagePart(Category.Normal, 0f, 0f)
                : new DamagePart(CategoryOf(modifier), before, after);

        // Une erreur ici ne doit jamais casser un coup : on revient à l'affichage du jeu.
        internal static void Fail(Exception e)
        {
            Pending = null;
            LastHit = null;
            if (warned)
                return;
            warned = true;
            Plugin.Log.LogWarning($"Split damage numbers disabled for this hit: {e}");
        }
    }

    [HarmonyPatch(typeof(HitData), nameof(HitData.ApplyResistance))]
    static class ApplyResistancePatch
    {
        static void Prefix(HitData __instance, HitData.DamageModifiers modifiers)
        {
            DamageSplit.LastHit = __instance;
            DamageSplit.LastBase = __instance.m_damage;
            DamageSplit.LastModifiers = modifiers;
        }
    }

    [HarmonyPatch(typeof(Character), nameof(Character.ApplyDamage))]
    static class ApplyDamagePatch
    {
        static void Prefix(Character __instance, HitData hit, bool showDamageText)
        {
            DamageSplit.Pending = null;
            try
            {
                if (!Plugin.SplitDamageNumbers.Value || !showDamageText || hit == null || hit != DamageSplit.LastHit || __instance.IsPlayer())
                    return;
                var parts = DamageSplit.Parts(DamageSplit.LastBase, hit.m_damage, DamageSplit.LastModifiers);
                DamageSplit.Pending = Rules.Split(parts, hit.GetTotalDamage());
            }
            catch (Exception e)
            {
                DamageSplit.Fail(e);
            }
        }

        static void Postfix()
        {
            DamageSplit.Pending = null;
            DamageSplit.LastHit = null;
        }
    }

    [HarmonyPatch(typeof(DamageText), nameof(DamageText.ShowText),
        new[] { typeof(HitData.DamageModifier), typeof(Vector3), typeof(float), typeof(bool) })]
    static class ShowTextPatch
    {
        static bool Prefix(DamageText __instance, Vector3 pos, bool player)
        {
            var parts = DamageSplit.Pending;
            if (parts == null)
                return true;
            DamageSplit.Pending = null;
            try
            {
                // Le jeu décale déjà chaque texte au hasard (0,5 m) ; on les étage en plus pour qu'ils se lisent.
                for (int i = 0; i < parts.Count; i++)
                    __instance.ShowText(DamageSplit.TextTypeOf(parts[i].Category), pos + Vector3.up * (0.4f * i), parts[i].Amount, player);
                return false;
            }
            catch (Exception e)
            {
                DamageSplit.Fail(e);
                return true;
            }
        }
    }
}
