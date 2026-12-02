using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// Full-screen menus and story screens. Each method only draws; Game1 owns the logic.
public static class Screens
{
    private const int CenterX = GameConfig.ScreenWidth / 2;

    // "PRESS ENTER ..." hint that blinks slowly
    private static bool BlinkOn(float time)
    {
        return ((int)(time * 2f)) % 2 == 0;
    }

    public static void DrawMainMenu(SpriteBatch sb, Texture2D pixel, Menu menu, float time, int highScore)
    {
        // Logo: purple offset copy behind the cyan title
        PixelFont.Draw(sb, pixel, "STARFALL", CenterX - PixelFont.Measure("STARFALL", 12) / 2 + 6, 106, 12, UiStyle.Purple);
        PixelFont.Draw(sb, pixel, "STARFALL", CenterX - PixelFont.Measure("STARFALL", 12) / 2, 100, 12, UiStyle.Cyan);
        PixelFont.DrawCentered(sb, pixel, "THE LAST SIGNAL", CenterX, 218, 4, UiStyle.Text);

        menu.Draw(sb, pixel);

        PixelFont.DrawCentered(sb, pixel, "HIGH SCORE " + highScore.ToString("D6"), CenterX, 590, 3, UiStyle.Gold);
        PixelFont.DrawCentered(sb, pixel, "W/S OR ARROWS: MOVE    ENTER: SELECT", CenterX, 664, 2, UiStyle.TextDim);
    }

    // Ships beside the menu (pixel-art batch)
    public static void DrawMenuDecor(SpriteBatch sb, Texture2D pixel, float time)
    {
        // Dim Guardian looming on the left
        sb.Draw(Sprites.Guardian, new Rectangle(70, 360 + (int)(8f * MathF.Sin(time * 0.9f)), 300, 220), Color.White * 0.32f);

        // Player ship hovering on the right, with its engine flame
        int shipY = 350 + (int)(10f * MathF.Sin(time * 1.6f));
        Rectangle ship = new Rectangle(1030, shipY, 16 * 7, 18 * 7);
        int flame = 18 + (int)(6f * MathF.Sin(time * 40f));
        sb.Draw(pixel, new Rectangle(ship.X + ship.Width / 2 - 8, ship.Bottom - 10, 16, flame), new Color(0, 170, 255));
        sb.Draw(pixel, new Rectangle(ship.X + ship.Width / 2 - 4, ship.Bottom - 10, 8, flame - 4), new Color(235, 250, 255));
        sb.Draw(Sprites.Player, ship, Color.White);
    }

    // Soft lights behind the title and the ship (glow batch)
    public static void DrawMenuGlow(SpriteBatch sb, float time)
    {
        float pulse = 0.85f + 0.15f * MathF.Sin(time * 1.4f);
        sb.Draw(Sprites.Glow, new Rectangle(CenterX - 420, 40, 840, 260), new Color(0, 110, 200) * (0.55f * pulse));
        sb.Draw(Sprites.Glow, new Rectangle(CenterX - 300, 70, 600, 180), new Color(140, 80, 255) * (0.35f * pulse));

        int shipY = 350 + (int)(10f * MathF.Sin(time * 1.6f));
        sb.Draw(Sprites.Glow, new Rectangle(1030 - 40, shipY + 126 - 40, 192, 140), new Color(0, 170, 255) * 0.7f);
        sb.Draw(Sprites.Glow, new Rectangle(110, 380, 220, 200), new Color(255, 60, 60) * 0.25f);
    }

    public static void DrawControls(SpriteBatch sb, Texture2D pixel, float time)
    {
        Rectangle panel = new Rectangle(CenterX - 400, 120, 800, 480);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Cyan, 0.96f);

        PixelFont.DrawCentered(sb, pixel, "CONTROLS", CenterX, panel.Y + 30, 6, UiStyle.Cyan);

        string[,] rows =
        {
            { "W A S D / ARROWS", "MOVE" },
            { "SPACE", "FIRE (HOLD)" },
            { "ESC", "PAUSE / RESUME" },
            { "ENTER", "CONFIRM" },
            { "R", "RESTART AFTER GAME OVER" }
        };

        for (int i = 0; i < rows.GetLength(0); i++)
        {
            int y = panel.Y + 120 + i * 58;
            PixelFont.Draw(sb, pixel, rows[i, 0], panel.X + 50, y, 3, UiStyle.Gold);
            PixelFont.Draw(sb, pixel, rows[i, 1], panel.X + 360, y, 3, UiStyle.Text);
        }

        if (BlinkOn(time))
            PixelFont.DrawCentered(sb, pixel, "PRESS ENTER OR ESC TO GO BACK", CenterX, panel.Bottom - 46, 2, UiStyle.TextDim);
    }

    public static void DrawBriefing(SpriteBatch sb, Texture2D pixel, float time)
    {
        Rectangle panel = new Rectangle(CenterX - 480, 50, 960, 620);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Cyan, 0.96f);

        PixelFont.DrawCentered(sb, pixel, "MISSION BRIEFING", CenterX, panel.Y + 28, 5, UiStyle.Cyan);
        PixelFont.DrawCentered(sb, pixel, "YEAR 2189 - HELIOS REACH", CenterX, panel.Y + 84, 3, UiStyle.Gold);

        string transmission = "\"ORION-7, this is Frontier Control. Asterion-9 has missed two beacon windows. " +
            "We are receiving a repeating signal from the sector, but its source is unknown. " +
            "Your orders are to reach the relay, retrieve the final data packet and return. " +
            "Do not engage unless you have to. Good luck, Venn.\"";

        int y = panel.Y + 130;
        foreach (string line in PixelFont.Wrap(transmission, panel.Width - 100, 3))
        {
            PixelFont.Draw(sb, pixel, line, panel.X + 50, y, 3, UiStyle.Text);
            y += 32;
        }

        // Objective box
        Rectangle objective = new Rectangle(panel.X + 50, panel.Y + 390, panel.Width - 100, 80);
        UiStyle.DrawPanel(sb, pixel, objective, UiStyle.Purple);
        PixelFont.Draw(sb, pixel, "OBJECTIVE", objective.X + 20, objective.Y + 12, 2, UiStyle.Purple);
        PixelFont.Draw(sb, pixel, "REACH THE RELAY AND SURVIVE 3 WAVES.", objective.X + 20, objective.Y + 42, 3, UiStyle.Text);

        // Controls reminder
        PixelFont.Draw(sb, pixel, "CONTROLS:", panel.X + 50, panel.Y + 490, 2, UiStyle.TextDim);
        PixelFont.Draw(sb, pixel, "WASD / ARROWS - MOVE     SPACE - FIRE     ESC - PAUSE", panel.X + 50, panel.Y + 516, 2, UiStyle.Text);

        if (BlinkOn(time))
            PixelFont.DrawCentered(sb, pixel, "PRESS ENTER TO LAUNCH", CenterX, panel.Bottom - 56, 3, UiStyle.Cyan);
    }

    public static void DrawPause(SpriteBatch sb, Texture2D pixel, Menu menu)
    {
        UiStyle.DrawOverlay(sb, pixel, 0.6f);

        Rectangle panel = new Rectangle(CenterX - 260, 150, 520, 420);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Cyan, 0.97f);
        PixelFont.DrawCentered(sb, pixel, "PAUSED", CenterX, panel.Y + 36, 7, UiStyle.Cyan);

        menu.Draw(sb, pixel);

        PixelFont.DrawCentered(sb, pixel, "ESC: RESUME", CenterX, panel.Bottom - 34, 2, UiStyle.TextDim);
    }

    public static void DrawGameOver(SpriteBatch sb, Texture2D pixel, int score, int highScore, bool newHighScore, Menu menu)
    {
        UiStyle.DrawOverlay(sb, pixel, 0.65f);

        Rectangle panel = new Rectangle(CenterX - 300, 110, 600, 500);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Red, 0.97f);

        PixelFont.DrawCentered(sb, pixel, "SHIP LOST", CenterX, panel.Y + 36, 7, UiStyle.Red);
        PixelFont.DrawCentered(sb, pixel, "FINAL SCORE", CenterX, panel.Y + 130, 3, UiStyle.TextDim);
        PixelFont.DrawCentered(sb, pixel, score.ToString("D6"), CenterX, panel.Y + 168, 6, UiStyle.Gold);
        DrawHighScoreLine(sb, pixel, highScore, newHighScore, panel.Y + 232);

        menu.Draw(sb, pixel);

        PixelFont.DrawCentered(sb, pixel, "R: RESTART", CenterX, panel.Bottom - 34, 2, UiStyle.TextDim);
    }

    private static void DrawHighScoreLine(SpriteBatch sb, Texture2D pixel, int highScore, bool newHighScore, int y)
    {
        if (newHighScore)
            PixelFont.DrawCentered(sb, pixel, "NEW HIGH SCORE!", CenterX, y, 3, UiStyle.Cyan);
        else
            PixelFont.DrawCentered(sb, pixel, "HIGH SCORE " + highScore.ToString("D6"), CenterX, y, 2, UiStyle.TextDim);
    }

    public static void DrawVictory(SpriteBatch sb, Texture2D pixel, int score, int highScore, bool newHighScore, Menu menu)
    {
        UiStyle.DrawOverlay(sb, pixel, 0.7f);

        Rectangle panel = new Rectangle(CenterX - 380, 40, 760, 640);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Cyan, 0.97f);

        PixelFont.DrawCentered(sb, pixel, "MISSION COMPLETE", CenterX, panel.Y + 28, 6, UiStyle.Cyan);

        // Recovered-data story text (the final unresolved hook)
        PixelFont.DrawCentered(sb, pixel, "RECOVERED DATA", CenterX, panel.Y + 96, 2, UiStyle.Purple);

        string story = "\"Data fragment recovered. Origin: unknown. The signal contains a star map and a timestamp " +
            "dated three days in the future. ORION-7, the transmission is not a warning about what happened here. " +
            "It is a warning about what is coming.\"";

        int y = panel.Y + 126;
        foreach (string line in PixelFont.Wrap(story, panel.Width - 100, 2))
        {
            PixelFont.Draw(sb, pixel, line, panel.X + 50, y, 2, UiStyle.Text);
            y += 24;
        }

        PixelFont.DrawCentered(sb, pixel, "FINAL SCORE", CenterX, panel.Y + 300, 3, UiStyle.TextDim);
        PixelFont.DrawCentered(sb, pixel, score.ToString("D6"), CenterX, panel.Y + 336, 6, UiStyle.Gold);
        DrawHighScoreLine(sb, pixel, highScore, newHighScore, panel.Y + 398);

        menu.Draw(sb, pixel);
    }
}
