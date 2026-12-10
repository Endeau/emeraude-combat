# Changelog

## 1.3.0 — 2026-12-09
- Epic Loot: unique items (named legendaries and set pieces) get every effect at the top of its range, whether dropped, enchanted or identified. Augmenting an effect of a unique offers choices at their maximum too. Setting `Epic Loot.UniqueMaxValues` (on by default); does nothing without Epic Loot. Each player needs the mod, since items are rolled on the player's side.

## 1.2.0 — 2026-12-07
- Parry: blocking an attack now pushes you back only a little (30 % of the game's push, `Parry.Pushback`) and a perfect parry does not push you at all (`Parry.PerfectPushback`, 0 %). A broken guard (no stamina, staggered) still pushes like before.

## 1.1.0 — 2026-12-02
- Stamina: the movement speed penalty of heavy armor, weapons and shields no longer raises the stamina cost of running, jumping and dodging. You are still slowed down. Speed bonuses (Fenris armor, enchantments) still lower these costs. Setting `Stamina.IgnoreMovementPenalty`.

## 1.0.0 — 2026-12-01
- One damage number per damage type on creatures, each with its own color. Types that deal no damage (immunity, an axe's chop damage) are not shown. Setting `Display.SplitDamageNumbers`.
