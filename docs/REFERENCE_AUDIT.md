# Reference audit: weapon packs and sprite formats

## Local archive inspection

Inspected the user's `Папка 23.7z` archive directly. It contains SMAPI Android 4.5.2.6, Content Patcher 2.9.1, Weapon Renderer 1.2.0, All The Weapons 2.1.1, and Nightmare's Additional Weaponry 1.0.0. The separate `Папка 1.zip` contains Stardew Valley save files; it is not part of the mod build and must never be modified.

### Weapon Renderer 1.2.0

- Framework manifest ID: `MGLXI.WeaponRenderer`.
- The framework is a renderer and data loader; it does not add a weapon by itself.
- A content pack has a `manifest.json` with `ContentPackFor.UniqueID = MGLXI.WeaponRenderer`, then `Weapons/<WeaponFolder>/weapon.json`, `weapon_icon.png` (16x16), and `weapon_attack.png` (any supported size).
- `weapon.json` defines weapon identity, type (`sword`, `dagger`, `club`), combat stats, shop flags, attack pivot and hitbox extension. The README bundled in the 1.2.0 archive still labels itself 1.1.0, so the archive manifest and 1.2.0 changelog are the version authority.
- Version 1.2.0 changelog adds `BackOffsets` and `wr_reload_packs`; neither is required for the first playable milestone.
- Observed content-pack IDs use the pattern `<content-pack UniqueID>_<weapon Name>`, e.g. `MGLX.AllTheSwords_DragonSlayer`. Our planned IDs use `Valera.GrimoireWeapons_<WeaponName>`.

### All The Weapons 2.1.1

- The archive contains separate packs for Weapon Renderer weapons, Content Patcher animations, Advanced Melee Framework special attacks, Archery, and a mechanics DLL.
- The `[WR] All The Weapons` pack itself depends only on Weapon Renderer. The animation pack requires SpaceCore; the special-attacks pack requires Advanced Melee Framework; the archery pack requires Archery.
- Its weapon examples commonly use 16x16 inventory icons and 21–32px attack sprites. The largest sword sprites inspected for this audit were 32x32. The pack demonstrates that weapon data, animation overlays and special mechanics are separate layers.
- The author's permissions explicitly prohibit reuse of its assets without permission and require permission for AI modification. Its sprites and sounds are reference-only; none are copied into this project.

### Nightmare's Additional Weaponry 1.0.0

- This is a Json Assets conversion, not a Weapon Renderer pack. Its manifest targets `spacechase0.JsonAssets`.
- It contains 64 weapons with simple `weapon.json` plus `weapon.png` (16x16) pairs and a Shop Tile Framework shop setup.
- Its stated requirements are Shop Tile Framework and Json Assets. Those frameworks are not included in the supplied archive.
- Its asset permissions also prohibit reuse without permission. Its sprites are reference-only; none are copied into this project.

## Chosen implementation stack

- SMAPI Android 4.5.2.6 as the target runtime (archive-observed; verify the phone's current SMAPI log before release).
- Content Patcher 2.9.1 for the grimoire object. Stardew Valley 1.6 supports custom objects through `EditData` on `Data/Objects` with an internal texture asset key.
- Weapon Renderer 1.2.0 for the three custom melee weapons and larger attack sprites.
- One small C# SMAPI controller for the grimoire selection and safe weapon replacement.
- No dependency on SpaceCore, Json Assets, Shop Tile Framework, Advanced Melee Framework, Archery, or Generic Mod Config Menu in the first playable build.

## Original project sprites

The initial sprite draft is original pixel art created for this repository, not extracted or traced from either reference mod.

- Grimoire inventory sprite: 16x16.
- Three weapon inventory icons: 16x16.
- Three weapon attack sprites: 32x32.
- The silhouettes are original, with broad/heavy, balanced, and broad-channelled sword roles.

The exact combat stats, pivot positions and Android rendering remain provisional until tested in-game.

## Controller scaffold status

A first C# source scaffold now opens a three-choice menu from the grimoire and replaces the bound sword in its existing inventory slot. If the bound sword is outside the player's inventory, the scaffold refuses to create another copy. The source has not yet been compiled because this environment has no .NET SDK or Stardew Valley game reference assemblies; API signatures and Android touch mapping still require build and device validation.

## Compatibility status

SMAPI Android's public repository says the Android fork tracks SMAPI 4.5.2 and supports loading SMAPI mods, with compatibility rewriting; the Android wiki cautions that some desktop mods may not work. Weapon Renderer 1.2.0 is tagged for Stardew Valley 1.6 but has no confirmed Android test in this project yet. Therefore it is a candidate dependency, not yet a certified Android-compatible dependency.
