using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace GrimoireWeaponMod;

/// <summary>A simple touch-friendly three-choice menu.</summary>
internal sealed class GrimoireMenu : IClickableMenu
{
    private readonly Action<string> OnSelect;
    private readonly (string Id, string Label, Rectangle Bounds)[] Options;
    private readonly Rectangle Panel;
    private readonly Rectangle CloseBounds;

    public GrimoireMenu(Action<string> onSelect)
        : base(0, 0, Math.Min(560, Game1.uiViewport.Width - 32), Math.Min(300, Game1.uiViewport.Height - 32))
    {
        this.OnSelect = onSelect;
        int x = (Game1.uiViewport.Width - this.width) / 2;
        int y = (Game1.uiViewport.Height - this.height) / 2;
        this.xPositionOnScreen = x;
        this.yPositionOnScreen = y;
        this.Panel = new Rectangle(x, y, this.width, this.height);
        this.CloseBounds = new Rectangle(x + this.width - 48, y + 12, 32, 32);

        int buttonX = x + 20;
        int buttonWidth = this.width - 40;
        this.Options = new[]
        {
            ("(W)Valera.GrimoireWeapons_LimitBlade", "Limit Blade • Предел", new Rectangle(buttonX, y + 76, buttonWidth, 46)),
            ("(W)Valera.GrimoireWeapons_LinkBlade", "Link Blade • Связь", new Rectangle(buttonX, y + 132, buttonWidth, 46)),
            ("(W)Valera.GrimoireWeapons_NullBlade", "Null Blade • Разрыв", new Rectangle(buttonX, y + 188, buttonWidth, 46))
        };
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (this.CloseBounds.Contains(x, y) || !this.Panel.Contains(x, y))
        {
            this.exitThisMenu();
            return;
        }

        foreach (var option in this.Options)
        {
            if (!option.Bounds.Contains(x, y))
                continue;

            this.OnSelect(option.Id);
            this.exitThisMenu();
            return;
        }
    }

    public override void receiveRightClick(int x, int y, bool playSound = true)
    {
        this.exitThisMenu();
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.staminaRect, this.Panel, new Color(26, 22, 30, 245));
        b.DrawString(Game1.dialogueFont, "Grimoire", new Vector2(this.Panel.X + 28, this.Panel.Y + 22), Color.White);
        b.DrawString(Game1.smallFont, "Choose one blade", new Vector2(this.Panel.X + 28, this.Panel.Y + 48), new Color(205, 195, 180));
        b.Draw(Game1.staminaRect, this.CloseBounds, new Color(112, 48, 55));
        b.DrawString(Game1.smallFont, "X", new Vector2(this.CloseBounds.X + 11, this.CloseBounds.Y + 5), Color.White);

        foreach (var option in this.Options)
        {
            b.Draw(Game1.staminaRect, option.Bounds, new Color(72, 56, 67));
            Vector2 labelSize = Game1.smallFont.MeasureString(option.Label);
            float labelX = option.Bounds.X + (option.Bounds.Width - labelSize.X) / 2f;
            float labelY = option.Bounds.Y + (option.Bounds.Height - labelSize.Y) / 2f;
            b.DrawString(Game1.smallFont, option.Label, new Vector2(labelX, labelY), Color.White);
        }

        drawMouse(b);
    }
}
