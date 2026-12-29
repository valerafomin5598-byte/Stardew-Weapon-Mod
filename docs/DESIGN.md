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

## Known environment from the supplied mod archives

- SMAPI for Android: 4.5.2.6
- Content Patcher: 2.9.1
- Weapon Renderer: 1.2.0
- Other reference packs found in the archive: All The Weapons 2.1.1 and Nightmare's Additional Weaponry 1.0.0.

These are archive-observed versions, not a fresh scan of the phone. Confirm the installed versions in the SMAPI log before packaging a release.

## Dependency strategy

### Use
- SMAPI Android: required runtime.
- Weapon Renderer 1.2.0: render the three original sword attack sprites at their native pixel dimensions and define custom weapon data through its content-pack format.
- Content Patcher 2.9.1: use only if needed to add or edit grimoire/item data and localized text.

### Do not add by default
- SpaceCore, Advanced Melee Framework, Archery, Json Assets, Generic Mod Config Menu, or other frameworks.
- All The Weapons and Nightmare's Additional Weaponry as runtime dependencies. They are reference packs only; do not copy their assets or bundle their files.
- Any paid art-generation step or paid plugin feature.

The summon controller is a separate small C# SMAPI mod. Weapon Renderer handles weapon data/rendering; it does not implement the grimoire summon/replace state by itself.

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
The first pass uses three distinct weapon entries with Stardew-compatible pixel art. The design references the three Asta swords from Black Clover, but the art must be redrawn as original Stardew Valley-style pixel art:
- Demon-Slayer-inspired heavy blade.
- Demon-Dweller-inspired balanced blade.
- Demon-Destroyer-inspired broad blade.

No magic abilities in this milestone. Focus on silhouettes, icons, attack sprites, basic stats, and reliable switching.

## Technical approach

- Use a small C# SMAPI mod for summon state, item ownership, touch-friendly selection, and safe replacement.
- Use Weapon Renderer content-pack data for the three weapons and their native-size attack sprites.
- Use Content Patcher only where its data edits materially simplify the grimoire item or localization.
- Keep content and code separated so weapon data and sprites can be changed without rewriting the summon controller.
- Validate the Weapon Renderer content-pack schema from its included README/example pack before writing weapon.json files.
- Validate every C# API call against the exact game/SMAPI assemblies used by the Android installation before compiling.

## Android acceptance tests

- Mod loads without errors through the user's SMAPI Android launcher.
- Grimoire can be selected and used with touch.
- All three swords can be summoned in sequence.
- Switching repeatedly never duplicates or loses weapons.
- Inventory-full behavior is safe.
- Save, quit, reload, and repeat summon/switch behavior.
- Weapon Renderer attack sprites render at their intended size.
- No changes to the user's existing Mods folder or save files.

## Open implementation checks

- Confirm installed game and SMAPI versions from the current SMAPI log.
- Confirm Weapon Renderer 1.2.0 loads on the Android runtime; desktop SMAPI compatibility alone is insufficient.
- Read the exact Weapon Renderer 1.2.0 README/example schema from the archive before creating the weapon content pack.
- Confirm the C# target framework and reference assemblies available for the Android runtime.
- Confirm the best supported way to create and use the grimoire item without introducing another framework.
