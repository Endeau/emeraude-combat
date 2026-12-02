# Emeraude Combat — sources

Mod BepInEx (Harmony seul) pour Valheim : un chiffre de dégâts par type sur les créatures. Préfixe de
`HitData.ApplyResistance` (note les montants de base et les modificateurs du coup), préfixe de `Character.ApplyDamage`
(prépare les parts d'après les montants finaux du même `HitData`, créatures seulement), préfixe de
`DamageText.ShowText(DamageModifier, …)` (un texte coloré par part, étagés de 0,4 m). Si la somme des parts ne
concorde pas avec le total du jeu (autre mod), affichage d'origine. Explication dans l'en-tête de `src/Plugin.cs`.
Stamina sans pénalité de vitesse : postfixes des modificateurs de saut, de roulade et de course de `Player`
(`src/Stamina.cs`, calculs dans `src/StaminaRules.cs`). Règles pures dans `src/Rules.cs` et `src/StaminaRules.cs`, testées par `tests/` (xunit, lancé par build.sh).
Description publique : [thunderstore/README.md](thunderstore/README.md). Build : `./build.sh` ; publication :
`./publish.sh` (jeton Thunderstore dans `.env`).
