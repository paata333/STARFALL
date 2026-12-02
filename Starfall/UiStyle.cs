using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// Colour palette and small drawing helpers shared by all screens.
// Palette follows the PRD: navy background, cyan/purple accents, red enemies.
public static class UiStyle
{
    public static readonly Color Background = new Color(6, 9, 24);
    public static readonly Color Panel = new Color(10, 16, 42);
    public static readonly Color Cyan = new Color(0, 230, 255);
    public static readonly Color CyanDim = new Color(0, 130, 165);
    public static readonly Color Purple = new Color(150, 90, 255);
    public static readonly Color Red = new Color(255, 80, 80);
    public static readonly Color Gold = new Color(255, 210, 90);
    public static readonly Color Text = new Color(225, 240, 255);
    public static readonly Color TextDim = new Color(120, 145, 185);

    public static void FillRect(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color)
    {
        sb.Draw(pixel, rect, color);
    }

    public static void DrawBorder(SpriteBatch sb, Texture2D pixel, Rectangle r, int thickness, Color color)
    {
        sb.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, thickness), color);
        sb.Draw(pixel, new Rectangle(r.X, r.Bottom - thickness, r.Width, thickness), color);
        sb.Draw(pixel, new Rectangle(r.X, r.Y, thickness, r.Height), color);
        sb.Draw(pixel, new Rectangle(r.Right - thickness, r.Y, thickness, r.Height), color);
    }

    // Dark translucent panel with a thin border (keeps text readable on any background)
    public static void DrawPanel(SpriteBatch sb, Texture2D pixel, Rectangle r, Color border, float fillOpacity = 0.82f)
    {
        sb.Draw(pixel, r, Panel * fillOpacity);
        DrawBorder(sb, pixel, r, 2, border);

        // Brighter corner accents give panels a sci-fi look
        if (r.Width >= 120 && r.Height >= 40)
        {
            Color accent = Color.Lerp(border, Color.White, 0.55f);
            const int len = 12;
            const int t = 3;
            sb.Draw(pixel, new Rectangle(r.X, r.Y, len, t), accent);
            sb.Draw(pixel, new Rectangle(r.X, r.Y, t, len), accent);
            sb.Draw(pixel, new Rectangle(r.Right - len, r.Y, len, t), accent);
            sb.Draw(pixel, new Rectangle(r.Right - t, r.Y, t, len), accent);
            sb.Draw(pixel, new Rectangle(r.X, r.Bottom - t, len, t), accent);
            sb.Draw(pixel, new Rectangle(r.X, r.Bottom - len, t, len), accent);
            sb.Draw(pixel, new Rectangle(r.Right - len, r.Bottom - t, len, t), accent);
            sb.Draw(pixel, new Rectangle(r.Right - t, r.Bottom - len, t, len), accent);
        }
    }

    // Darkens the whole screen (used behind pause / game over panels)
    public static void DrawOverlay(SpriteBatch sb, Texture2D pixel, float amount)
    {
        sb.Draw(pixel, GameConfig.PlayArea, Color.Black * amount);
    }
}
