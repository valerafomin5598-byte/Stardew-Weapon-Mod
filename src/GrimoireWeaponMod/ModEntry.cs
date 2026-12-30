using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GrimoireWeaponMod;

/// <summary>Handles grimoire activation and keeps exactly one summoned blade in the player's inventory.</summary>
public sealed class ModEntry : Mod
{
    private const string GrimoireId = "(O)Valera.GrimoireItems_Grimoire";
    private const string ActiveWeaponKey = "Valera.GrimoireWeaponMod/ActiveWeapon";
    private const string SummonedMarkerKey = "Valera.GrimoireWeaponMod/Summoned";

    private static readonly (string Id, string Label)[] Weapons =
    {
        ("(W)Valera.GrimoireWeapons_LimitBlade", "Limit Blade / Клинок Предела"),
        ("(W)Valera.GrimoireWeapons_LinkBlade", "Link Blade / Клинок Связи"),
        ("(W)Valera.GrimoireWeapons_NullBlade", "Null Blade / Клинок Разрыва")
    };

    public override void Entry(IModHelper helper)
    {
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        this.Monitor.Log("Grimoire Weapon Mod controller loaded. Android touch testing is still required.", LogLevel.Info);
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || Game1.activeClickableMenu is not null || !e.IsActionButton)
            return;

        Item? held = Game1.player.CurrentItem;
        if (held?.QualifiedItemId != GrimoireId)
            return;

        e.SuppressButton();
        Game1.activeClickableMenu = new GrimoireMenu(this.SummonWeapon);
    }

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        int markedCount = 0;
        string? foundId = null;

        foreach (Item? item in Game1.player.Items)
        {
            if (item is null || !item.modData.ContainsKey(SummonedMarkerKey))
                continue;

            markedCount++;
            foundId = item.QualifiedItemId;
        }

        if (markedCount == 1 && foundId is not null)
            Game1.player.modData[ActiveWeaponKey] = foundId;
        else if (markedCount > 1)
            this.Monitor.Log("More than one grimoire-bound sword was found in the inventory. Summoning is paused to avoid deleting or duplicating items.", LogLevel.Warn);
    }

    private void SummonWeapon(string weaponId)
    {
        if (!Weapons.Any(p => p.Id == weaponId))
            return;

        Farmer player = Game1.player;
        int boundIndex = -1;
        int boundCount = 0;

        for (int i = 0; i < player.Items.Count; i++)
        {
            Item? item = player.Items[i];
            if (item is null || !item.modData.ContainsKey(SummonedMarkerKey))
                continue;

            boundCount++;
            boundIndex = i;
        }

        if (boundCount > 1)
        {
            this.Monitor.Log("Multiple bound swords detected. No inventory changes were made.", LogLevel.Warn);
            return;
        }

        string? savedActiveId = player.modData.TryGetValue(ActiveWeaponKey, out string? value) ? value : null;
        if (boundCount == 0 && !string.IsNullOrWhiteSpace(savedActiveId))
        {
            // The bound sword may be in a chest or another inventory. Never create a second copy.
            this.Monitor.Log("The bound sword isn't in the player's inventory. Retrieve it before switching swords.", LogLevel.Warn);
            return;
        }

        if (boundIndex >= 0 && player.Items[boundIndex]?.QualifiedItemId == weaponId)
        {
            Game1.playSound("smallSelect");
            return;
        }

        Item newWeapon;
        try
        {
            newWeapon = ItemRegistry.Create(weaponId);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Couldn't create weapon '{weaponId}'. Check that the Weapon Renderer content pack loaded. {ex.Message}", LogLevel.Error);
            return;
        }

        if (newWeapon.QualifiedItemId != weaponId)
        {
            this.Monitor.Log($"Weapon ID '{weaponId}' isn't registered. Check the Weapon Renderer content pack and its load errors.", LogLevel.Error);
            return;
        }

        newWeapon.modData[SummonedMarkerKey] = "true";

        if (boundIndex >= 0)
        {
            // Replace in the same slot, so a full inventory is safe and the old sword cannot be duplicated.
            player.Items[boundIndex] = newWeapon;
        }
        else if (!player.addItemToInventoryBool(newWeapon))
        {
            this.Monitor.Log("Inventory is full. No sword was summoned and no item was removed.", LogLevel.Warn);
            return;
        }

        player.modData[ActiveWeaponKey] = weaponId;
        Game1.playSound("coin");
        this.Monitor.Log($"Summoned {weaponId}.", LogLevel.Info);
    }
}
