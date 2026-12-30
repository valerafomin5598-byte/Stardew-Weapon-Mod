# Grimoire Weapon Mod — Design

## Locked decisions

| Area | Decision |
|---|---|
| Core mechanic | One grimoire summons one selected sword |
| Active weapon count | Exactly one summoned sword at a time |
| Art direction | Original Stardew Valley pixel art |
| Magical abilities | Deferred until after the first playable version |
| Platform | Android, Stardew Valley 1.6, SMAPI Android |
| Input | Touch-first; keyboard shortcuts are optional only |

## Known environment from the supplied mod archives

- SMAPI for Android: 4.5.2.6
- Content Patcher: 2.9.1
- Weapon Renderer: 1.2.0
- Reference packs: All The Weapons 2.1.1 and Nightmare's Additional Weaponry 1.0.0.

These are archive-observed versions, not a fresh scan of the phone. Confirm the installed versions in the SMAPI log before packaging a release.

## Dependency strategy

### Use
- SMAPI Android: required runtime.
- Weapon Renderer 1.2.0: render the three original attack sprites at native pixel size and load custom weapon data.
- Content Patcher 2.9.1: add the grimoire as a custom object through `Data/Objects`.
- One small C# SMAPI mod: handle grimoire activation, the selection interface, summon state, and safe replacement.

### Do not add by default
- SpaceCore, Advanced Melee Framework, Archery, Json Assets, Shop Tile Framework, or Generic Mod Config Menu.
- All The Weapons and Nightmare's Additional Weaponry as runtime dependencies. They are reference packs only.
- Paid art-generation steps or paid plugin features.

## First playable version

### Grimoire
- A persistent custom object with its own 16x16 icon.
- Opens a compact three-choice selection interface.
- Selection must work with Android touch input.
- The grimoire is never consumed by normal use.

### Summoning rules
1. The player selects one of the three swords.
2. The selected sword becomes the only active summoned sword.
3. Selecting another sword safely replaces the previous summoned sword.
4. Repeated taps must not create duplicate weapons.
5. If the bound sword is outside the player's inventory, the mod must not silently create another copy; the player must retrieve the bound sword first.
6. If inventory is full and there is no bound sword slot to replace, no item is removed or discarded.
7. Save/load must preserve the binding state.

### Sword identities

The three roles are inspired by the broad concepts of Asta's three swords, but the project uses original names, silhouettes, and pixel art:

- **Limit Blade / Клинок Предела:** heavy, wide blade; slow attack; highest base damage.
- **Link Blade / Клинок Связи:** balanced sword; middle damage and speed.
- **Null Blade / Клинок Разрыва:** broad reinforced blade; moderate speed and stronger defensive profile.

The exact damage values and pivots are provisional until tested in-game. No magic abilities in this milestone.

## Current asset/data prototype

- `content/GrimoireItems`: Content Patcher custom object `Valera.GrimoireItems_Grimoire`.
- `content/GrimoireWeapons`: Weapon Renderer pack `Valera.GrimoireWeapons`.
- Expected weapon IDs: `(W)Valera.GrimoireWeapons_LimitBlade`, `(W)Valera.GrimoireWeapons_LinkBlade`, `(W)Valera.GrimoireWeapons_NullBlade`.
- Inventory icons: 16x16.
- Attack sprites: 32x32.
- `src/GrimoireWeaponMod`: first controller scaffold is present; build and device validation are pending.

## Technical approach

- Use a small C# SMAPI mod for summon state, item ownership, touch-friendly selection, and safe replacement.
- Use Weapon Renderer content-pack data for the three weapons and their native-size attack sprites.
- Use Content Patcher only for the grimoire object and its texture.
- Keep code and content separate so sprites and weapon stats can change without rewriting the summon controller.
- Verify the exact Weapon Renderer 1.2.0 schema from its bundled README and example pack before release.
- Validate every C# API call against the exact game/SMAPI assemblies used by the Android installation before compiling.

## Android acceptance tests

- Mod and both content packs load without errors through the user's SMAPI Android launcher.
- Grimoire appears as an inventory item with the correct 16x16 icon.
- Grimoire can be activated and the menu works with touch.
- All three swords can be summoned in sequence.
- Switching repeatedly never duplicates or loses weapons.
- Bound sword stored outside inventory is handled safely.
- Inventory-full behavior is safe.
- Save, quit, reload, and repeat summon/switch behavior.
- Weapon Renderer attack sprites render at their intended size.
- No changes to the user's existing Mods folder or save files.

## Open implementation checks

- Confirm installed game and SMAPI versions from the current SMAPI log.
- Confirm Weapon Renderer 1.2.0 loads on the Android runtime; desktop SMAPI compatibility alone is insufficient.
- Confirm C# target framework and game reference assemblies for the Android runtime.
- Test action-button/touch mapping on the actual phone.
- Test weapon ID resolution and item persistence in a copied save.
