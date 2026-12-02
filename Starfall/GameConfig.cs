using Microsoft.Xna.Framework;

namespace Starfall;

// Shared constants so every class uses the same numbers
public static class GameConfig
{
    public const int ScreenWidth = 1280;
    public const int ScreenHeight = 720;

    // Safe margin from the screen edge for HUD and UI (PRD: 24-32 px)
    public const int Margin = 28;

    public static readonly Rectangle PlayArea = new Rectangle(0, 0, ScreenWidth, ScreenHeight);
}
