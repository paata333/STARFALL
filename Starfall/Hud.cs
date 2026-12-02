using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// Draws the in-game interface: health, wave, score, boss bar, power-up status,
// the wave banner and story transmissions.
// The HUD only displays information; it never changes the game rules.
public static class Hud
{
    public static void Draw(SpriteBatch sb, Texture2D pixel, Player player, int score, WaveManager waves, Enemy boss)
    {
        int m = GameConfig.Margin;
        const int top = 16;
        const int panelHeight = 48;

        // ---- Health (left): one ship icon per hit point + number ----
        Rectangle healthPanel = new Rectangle(m, top, 232, panelHeight);
        UiStyle.DrawPanel(sb, pixel, healthPanel, UiStyle.CyanDim);

        for (int i = 0; i < Player.MaxHealth; i++)
            DrawShipIcon(sb, pixel, healthPanel.X + 12 + i * 40, healthPanel.Y + 6, i < player.Health);

        PixelFont.Draw(sb, pixel, player.Health + "/" + Player.MaxHealth, healthPanel.X + 142, healthPanel.Y + 15, 3, UiStyle.Text);

        // ---- Wave (centre) ----
        Rectangle wavePanel = new Rectangle(GameConfig.ScreenWidth / 2 - 130, top, 260, panelHeight);
        UiStyle.DrawPanel(sb, pixel, wavePanel, UiStyle.Purple);
        string waveText = waves.IsBossWave ? "GUARDIAN" : "WAVE " + waves.CurrentWave + "/" + WaveManager.WaveCount;
        PixelFont.DrawCentered(sb, pixel, waveText, wavePanel.X + wavePanel.Width / 2, wavePanel.Y + 14, 3, waves.IsBossWave ? UiStyle.Red : UiStyle.Text);

        // ---- Score (right) ----
        Rectangle scorePanel = new Rectangle(GameConfig.ScreenWidth - m - 290, top, 290, panelHeight);
        UiStyle.DrawPanel(sb, pixel, scorePanel, UiStyle.CyanDim);
        PixelFont.Draw(sb, pixel, "SCORE", scorePanel.X + 14, scorePanel.Y + 15, 3, UiStyle.TextDim);
        PixelFont.DrawRight(sb, pixel, score.ToString("D6"), scorePanel.Right - 14, scorePanel.Y + 15, 3, UiStyle.Gold);

        if (boss != null)
            DrawBossBar(sb, pixel, boss);

        DrawPowerUpStatus(sb, pixel, player);
        DrawWaveBanner(sb, pixel, waves);
    }

    // ---- Boss health bar (only while a Guardian exists) ----
    private static void DrawBossBar(SpriteBatch sb, Texture2D pixel, Enemy boss)
    {
        int cx = GameConfig.ScreenWidth / 2;
        Rectangle panel = new Rectangle(cx - 300, 74, 600, 44);
        UiStyle.DrawPanel(sb, pixel, panel, UiStyle.Red);

        PixelFont.Draw(sb, pixel, "GUARDIAN", panel.X + 14, panel.Y + 6, 2, UiStyle.Red);
        PixelFont.DrawRight(sb, pixel, Math.Max(boss.Health, 0) + "/" + boss.MaxHealth, panel.Right - 14, panel.Y + 6, 2, UiStyle.Text);

        Rectangle bar = new Rectangle(panel.X + 14, panel.Y + 24, panel.Width - 28, 12);
        sb.Draw(pixel, bar, new Color(40, 16, 24));

        float ratio = MathHelper.Clamp(boss.Health / (float)boss.MaxHealth, 0f, 1f);
        sb.Draw(pixel, new Rectangle(bar.X, bar.Y, (int)(bar.Width * ratio), bar.Height), UiStyle.Red);

        // One tick per hit point: easy to count how many hits are left
        for (int i = 1; i < boss.MaxHealth; i++)
            sb.Draw(pixel, new Rectangle(bar.X + bar.Width * i / boss.MaxHealth, bar.Y, 2, bar.Height), new Color(10, 16, 42));
    }

    // ---- Active power-ups (bottom-left) ----
    private static void DrawPowerUpStatus(SpriteBatch sb, Texture2D pixel, Player player)
    {
        int x = GameConfig.Margin;
        int y = GameConfig.ScreenHeight - GameConfig.Margin - 38;

        if (player.HasShield)
        {
            Rectangle r = new Rectangle(x, y, 190, 38);
            UiStyle.DrawPanel(sb, pixel, r, PowerUp.ColorOf(PowerUpType.Shield));
            PixelFont.Draw(sb, pixel, "S", r.X + 12, r.Y + 11, 2, PowerUp.ColorOf(PowerUpType.Shield));
            PixelFont.Draw(sb, pixel, "SHIELD", r.X + 40, r.Y + 11, 2, UiStyle.Text);
            y -= 46;
        }

        if (player.HasRapidFire)
        {
            Rectangle r = new Rectangle(x, y, 190, 38);
            Color c = PowerUp.ColorOf(PowerUpType.RapidFire);
            UiStyle.DrawPanel(sb, pixel, r, c);
            PixelFont.Draw(sb, pixel, "R", r.X + 12, r.Y + 6, 2, c);
            PixelFont.Draw(sb, pixel, "RAPID FIRE", r.X + 40, r.Y + 6, 2, UiStyle.Text);

            // Remaining time as a shrinking bar
            float ratio = MathHelper.Clamp(player.RapidFireTimer / Player.RapidFireDuration, 0f, 1f);
            sb.Draw(pixel, new Rectangle(r.X + 40, r.Y + 26, 138, 5), new Color(60, 40, 20));
            sb.Draw(pixel, new Rectangle(r.X + 40, r.Y + 26, (int)(138 * ratio), 5), c);
        }
    }

    // Big title that fades in and out at the start of every wave
    private static void DrawWaveBanner(SpriteBatch sb, Texture2D pixel, WaveManager waves)
    {
        if (waves.Phase != WavePhase.Intro)
            return;

        float t = waves.PhaseTime;
        float duration = waves.IsBossWave ? 4f : 3f;
        float opacity = MathHelper.Clamp(Math.Min(t / 0.4f, (duration - t) / 0.6f), 0f, 1f);

        int cx = GameConfig.ScreenWidth / 2;

        if (waves.IsBossWave)
        {
            // Blinking red warning for the final encounter
            float blink = ((int)(t * 4f)) % 2 == 0 ? 1f : 0.4f;
            PixelFont.DrawCentered(sb, pixel, "WARNING", cx, 200, 10, UiStyle.Red, opacity * blink);
            PixelFont.DrawCentered(sb, pixel, "GUARDIAN APPROACHING", cx, 295, 4, UiStyle.Text, opacity);
        }
        else
        {
            PixelFont.DrawCentered(sb, pixel, "WAVE " + waves.CurrentWave, cx, 200, 9, UiStyle.Cyan, opacity);
            PixelFont.DrawCentered(sb, pixel, waves.WaveName, cx, 280, 4, UiStyle.Text, opacity);
        }
    }

    // Message in the middle of the screen (e.g. after the boss is destroyed)
    public static void DrawCenterMessage(SpriteBatch sb, Texture2D pixel, string title, string subtitle)
    {
        int cx = GameConfig.ScreenWidth / 2;
        PixelFont.DrawCentered(sb, pixel, title, cx, 220, 7, UiStyle.Cyan);
        PixelFont.DrawCentered(sb, pixel, subtitle, cx, 300, 3, UiStyle.Text);
    }

    // Story transmission: a panel at the bottom with typed-out text.
    // Drawn BEFORE the ships so it never hides the action.
    public static void DrawTransmission(SpriteBatch sb, Texture2D pixel, WaveManager waves)
    {
        if (!waves.HasTransmission)
            return;

        const int scale = 2;
        const int panelWidth = 840;
        var lines = PixelFont.Wrap(waves.TransmissionText, panelWidth - 48, scale);

        int panelHeight = 54 + lines.Count * 22;
        Rectangle panel = new Rectangle(
            (GameConfig.ScreenWidth - panelWidth) / 2,
            GameConfig.ScreenHeight - GameConfig.Margin - panelHeight,
            panelWidth, panelHeight);

        // Fade in at the start and out at the end
        float remaining = waves.TransmissionDuration - waves.TransmissionTime;
        float opacity = MathHelper.Clamp(Math.Min(waves.TransmissionTime / 0.3f, remaining / 0.6f), 0f, 1f);

        sb.Draw(pixel, panel, UiStyle.Panel * (0.75f * opacity));
        UiStyle.DrawBorder(sb, pixel, panel, 2, UiStyle.Purple * opacity);

        PixelFont.DrawShadow(sb, pixel, "INCOMING TRANSMISSION - " + waves.TransmissionSpeaker, panel.X + 24, panel.Y + 12, scale, UiStyle.Gold, opacity);

        // Typewriter effect: show a growing number of characters
        int visible = (int)(waves.TransmissionTime * 45f);
        int y = panel.Y + 38;
        foreach (string line in lines)
        {
            if (visible <= 0)
                break;

            string shown = line.Substring(0, Math.Min(visible, line.Length));
            PixelFont.DrawShadow(sb, pixel, shown, panel.X + 24, y, scale, UiStyle.Text, opacity);

            visible -= line.Length + 1;
            y += 22;
        }
    }

    // Small ship icon (the real ship sprite); a dark empty silhouette when that hit point is lost.
    // Filled vs. empty shape makes health readable without relying on colour only.
    public static void DrawShipIcon(SpriteBatch sb, Texture2D pixel, int x, int y, bool filled)
    {
        sb.Draw(Sprites.Player, new Rectangle(x, y, 32, 36), filled ? Color.White : new Color(38, 48, 76));
    }
}
