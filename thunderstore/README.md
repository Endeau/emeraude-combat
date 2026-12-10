# Emeraude Combat

When a hit deals several damage types, the game adds them up and shows **one number**, colored after the largest type *before* resistances. A Porcupine (blunt + pierce) on a skeleton (weak to blunt, resistant to pierce) shows a grey number, even though the blunt part deals 1.5 times its damage.

With this mod, creatures show **one number per damage type**, each in its own color:

- **yellow**: the creature is weak to this type;
- **white**: normal damage;
- **grey**: the creature resists this type.

Types that deal no damage (immunity, the chop damage of an axe) are not shown.

Upgraded Porcupine on a skeleton: **75** in yellow (blunt 50 × 1.5) and **31.5** in grey (pierce 63 × 0.5), instead of a single grey 106.5.

Hits with a single damage type look exactly as in the base game. Fire, poison and spirit damage over time keep their own numbers, as in the base game. Damage dealt to players is unchanged.

## Stamina without the speed penalty

In the base game, the movement speed penalty of your gear (−5% per bronze or iron chest and legs, −10% for a tower shield, −15% for a battleaxe or sledge…) also makes running, jumping and dodging cost more stamina: an iron scale mail and greaves with an iron sledge add 25% to these costs.

With this mod, heavy gear still slows you down, but these actions cost the same stamina as without it. Speed bonuses (Fenris armor, enchantments) still lower the cost, as in the base game. Stamina regeneration is not changed (gear never slowed it down).

## Epic Loot unique items at their maximum

With [Epic Loot](https://thunderstore.io/c/valheim/p/RandyKnapp/EpicLoot/), a unique item (a named legendary or a set piece) gets every effect at the top of its range instead of a random value: when it drops, is enchanted or identified, and in the choices offered when you augment one of its effects. Effects already on an item are not changed. Without Epic Loot, this part does nothing.

## Configuration

`BepInEx/config/emeraude.combat.cfg`:

- `Display.SplitDamageNumbers` (`true` by default);
- `Stamina.IgnoreMovementPenalty` (`true` by default);
- `Epic Loot.UniqueMaxValues` (`true` by default).

## Installation

Install it on **every player's game**. The numbers are prepared by the player whose game handles the creature, then sent to everyone nearby, and each player's stamina is computed by their own game. The server doesn't need it.
