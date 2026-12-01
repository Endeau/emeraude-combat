# Emeraude Combat

When a hit deals several damage types, the game adds them up and shows **one number**, colored after the largest type *before* resistances. A Porcupine (blunt + pierce) on a skeleton (weak to blunt, resistant to pierce) shows a grey number, even though the blunt part deals 1.5 times its damage.

With this mod, creatures show **one number per damage type**, each in its own color:

- **yellow**: the creature is weak to this type;
- **white**: normal damage;
- **grey**: the creature resists this type.

Types that deal no damage (immunity, the chop damage of an axe) are not shown.

Upgraded Porcupine on a skeleton: **75** in yellow (blunt 50 × 1.5) and **31.5** in grey (pierce 63 × 0.5), instead of a single grey 106.5.

Hits with a single damage type look exactly as in the base game. Fire, poison and spirit damage over time keep their own numbers, as in the base game. Damage dealt to players is unchanged.

## Configuration

`BepInEx/config/emeraude.combat.cfg`: `Display.SplitDamageNumbers` (`true` by default).

## Installation

Install it on **every player's game**. The numbers are prepared by the player whose game handles the creature, then sent to everyone nearby. The server doesn't need it.
