# Grimoire Weapon Mod

A Stardew Valley 1.6 Android-first weapon mod for SMAPI Android.

## Current design

- One grimoire is the player's weapon-selection hub.
- The grimoire summons exactly one of three swords at a time.
- Summoning another sword returns/replaces the previously summoned sword; the system must prevent duplicate copies.
- Art direction: Stardew Valley pixel art, with a dark grimoire and clover motif.
- Magical abilities are intentionally out of scope for the first playable version.

## Target environment

- Stardew Valley 1.6
- SMAPI for Android (the user's installed Android fork)
- Android touch-first interaction; no keyboard-only requirement.

## Development priorities

1. Confirm the exact game and SMAPI runtime assemblies used by the target installation.
2. Implement and test the grimoire-to-sword selection loop.
3. Add three distinct sword definitions and balanced stats.
4. Add pixel-art assets matching the game's scale.
5. Test save safety, item duplication prevention, and Android touch usability.

## Repository layout

- `docs/DESIGN.md` — gameplay and technical design.
- `src/` — SMAPI C# source (to be added after API/runtime validation).
- `assets/` — original pixel-art assets.
- `release/` — packaged builds (not committed until tested).

## Safety

Test on a copied save first. Never replace the user's entire `Mods` folder; install this mod in its own folder.
