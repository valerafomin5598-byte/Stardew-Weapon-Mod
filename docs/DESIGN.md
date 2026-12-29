# Grimoire Weapon Mod — Design

## Locked decisions

| Area | Decision |
|---|---|
| Core mechanic | One grimoire summons one selected sword |
| Active weapon count | Exactly one summoned sword at a time |
| Art direction | Stardew Valley pixel-art style |
| Magical abilities | Deferred until after the first playable version |
| Platform | Android, Stardew Valley 1.6, SMAPI Android |
| Input | Touch-first; keyboard shortcuts are optional only |

## First playable version

### Grimoire
- A persistent player-owned item representing the weapon hub.
- Opens a compact selection interface with three sword choices.
- Selection must work with Android touch input.
- The grimoire must not be consumed or duplicated by normal use.

### Summoning rules
1. The player selects one of the three swords.
2. The selected sword becomes the only active summoned sword.
3. Selecting another sword safely replaces the previous summoned sword.
4. Repeated taps must not create duplicate weapons.
5. If inventory is full, the mod must not destroy or silently discard the current weapon.
6. Save/load and day transitions must preserve a consistent state.

### Sword identities
The first pass uses three distinct weapon entries with Stardew-compatible pixel art. Exact names, stats, and final silhouettes remain configurable until the first in-game test.

## Technical approach

- Prefer a small C# SMAPI mod for summon state, validation, and touch-friendly interaction.
- Use the game's supported item/data APIs rather than replacing vanilla game files.
- Keep content and code separated so weapon data and sprites can be changed without rewriting the summon controller.
- Avoid adding Content Patcher or other dependencies unless a concrete implementation need is confirmed.
- Validate every API call against the exact SMAPI/game assemblies used by the Android installation before compiling.

## Android acceptance tests

- Mod loads without errors through the user's SMAPI Android launcher.
- Grimoire can be selected and used with touch.
- All three swords can be summoned in sequence.
- Switching repeatedly never duplicates or loses weapons.
- Inventory-full behavior is safe.
- Save, quit, reload, and repeat summon/switch behavior.
- No changes to the user's existing Mods folder or save files.

## Open implementation checks

- Confirm Android fork/game assembly versions and target framework from the user's installed package.
- Confirm supported custom item registration and menu/input APIs for that runtime.
- Confirm whether the weapon renderer dependency is actually needed; do not add it by default.
