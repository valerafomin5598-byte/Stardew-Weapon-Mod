"""Validate the Grimoire Weapon Mod content-pack metadata and pixel-art dimensions."""
from __future__ import annotations

import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read_json(path: Path):
    with path.open(encoding="utf-8") as stream:
        return json.load(stream)


def png_size(path: Path) -> tuple[int, int]:
    data = path.read_bytes()
    if data[:8] != b"\x89PNG\r\n\x1a\n" or data[12:16] != b"IHDR":
        raise ValueError(f"Not a valid PNG: {path}")
    return struct.unpack(">II", data[16:24])


def require(condition: bool, message: str) -> None:
    if not condition:
        raise ValueError(message)


def main() -> None:
    code_manifest = read_json(ROOT / "src/GrimoireWeaponMod/manifest.json")
    require(code_manifest["UniqueID"] == "Valera.GrimoireWeaponMod", "Unexpected code mod UniqueID")
    require(code_manifest["EntryDll"] == "GrimoireWeaponMod.dll", "Unexpected EntryDll")

    cp_manifest = read_json(ROOT / "content/GrimoireItems/manifest.json")
    require(cp_manifest["ContentPackFor"]["UniqueID"] == "Pathoschild.ContentPatcher", "Grimoire pack must target Content Patcher")
    cp_data = read_json(ROOT / "content/GrimoireItems/content.json")
    require(cp_data["Format"] == "2.9.0", "Unexpected Content Patcher format")
    grimoire_png = ROOT / "content/GrimoireItems/assets/grimoire.png"
    require(png_size(grimoire_png) == (16, 16), "Grimoire sprite must be 16x16")

    wr_manifest = read_json(ROOT / "content/GrimoireWeapons/manifest.json")
    require(wr_manifest["ContentPackFor"]["UniqueID"] == "MGLXI.WeaponRenderer", "Weapon pack must target Weapon Renderer")

    weapon_root = ROOT / "content/GrimoireWeapons/Weapons"
    weapon_folders = sorted(path for path in weapon_root.iterdir() if path.is_dir())
    require(len(weapon_folders) == 3, f"Expected three weapon folders, found {len(weapon_folders)}")

    for folder in weapon_folders:
        data = read_json(folder / "weapon.json")
        require(data["Name"] == folder.name, f"Weapon Name must match folder: {folder.name}")
        require(data["Type"] in {"sword", "dagger", "club"}, f"Invalid weapon type in {folder.name}")
        require(data["CanPurchase"] is False and data["CanSell"] is False, f"Summoned weapon must not be sold or bought: {folder.name}")
        require(0 <= data["AttackOriginX"] < 32 and 0 <= data["AttackOriginY"] < 32, f"Attack pivot outside 32x32 sprite: {folder.name}")
        require(png_size(folder / "weapon_icon.png") == (16, 16), f"Weapon icon must be 16x16: {folder.name}")
        require(png_size(folder / "weapon_attack.png") == (32, 32), f"Weapon attack sprite must be 32x32: {folder.name}")

    print("Validated: grimoire item, three Weapon Renderer weapons, manifests, JSON, and sprite dimensions.")


if __name__ == "__main__":
    main()
