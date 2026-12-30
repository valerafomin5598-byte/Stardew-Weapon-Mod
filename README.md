# Grimoire Weapon Mod

A Stardew Valley 1.6 Android-first mod project: one grimoire summons one of three original swords, with only one summoned blade active at a time.

## Current milestone

**0.1.0-alpha — content and sprite prototype**

- Original 16x16 grimoire icon.
- Three original 16x16 weapon icons.
- Three original 32x32 Weapon Renderer attack sprites.
- Content Patcher item pack for the grimoire.
- Weapon Renderer content pack for the three swords.
- First C# summon-controller scaffold with a three-choice menu and guarded item replacement; not yet compiled or Android-tested.

## Locked design

- One grimoire is the weapon hub.
- It opens a touch-friendly choice of three swords.
- Selecting a new sword replaces the previously summoned sword.
- Stardew Valley pixel-art style.
- Magical abilities are deferred until the core summon loop works.
- Target: Stardew Valley 1.6 on SMAPI Android.

## Target dependencies

- SMAPI for Android 4.5.2.6 (version observed in the supplied archive; verify the phone's current SMAPI log before release).
- Content Patcher 2.9.1 for the grimoire item.
- Weapon Renderer 1.2.0 for the three custom weapons and larger attack sprites.

No SpaceCore, Json Assets, Shop Tile Framework, Advanced Melee Framework, Archery, or Generic Mod Config Menu dependency is planned for the first playable version.

## Repository layout

- `docs/DESIGN.md` — locked gameplay and implementation design.
- `docs/REFERENCE_AUDIT.md` — audit of the supplied reference mods and their sprite formats.
- `docs/sprite-preview.png` — original prototype sprites.
- `content/GrimoireItems/` — Content Patcher grimoire item pack.
- `content/GrimoireWeapons/` — Weapon Renderer sword content pack.
- `src/GrimoireWeaponMod/` — first C# summon-controller scaffold (not yet compiled or Android-tested).
- `tools/validate_assets.py` — free local/CI validation of JSON and sprite dimensions.

## Important

The All The Weapons and Nightmare's Additional Weaponry archives were inspected as references only. Their assets have restrictive permissions; no sprites, sounds, code, or other assets from those mods are copied into this project.

The current files are an early development build, not a finished mod. The C# controller scaffold and content packs still need compilation, Android loading checks, weapon ID validation, save-safety tests, and touch-control testing. Do not install this development branch over a working Mods folder or test it on the only copy of a save.
