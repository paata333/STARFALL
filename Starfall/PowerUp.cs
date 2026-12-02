using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

public enum PowerUpType
{
    RapidFire,
    Shield,
    Repair
}

// A pickup that slowly falls down; the player collects it by touching it
public class PowerUp
{
    public const int Size = 30;
    private const float FallSpeed = 95f;

    public PowerUpType Type;
    public Vector2 Position;   // top-left corner
    public bool IsActive = true;

    private float _age;
    private readonly float _startX;

    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

    public PowerUp(PowerUpType type, Vector2 center)
    {
        Type = type;
        Position = new Vector2(center.X - Size / 2f, center.Y - Size / 2f);
        _startX = Position.X;
    }

    public void Update(GameTime gameTime, Rectangle playArea)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _age += dt;

        Position.Y += FallSpeed * dt;
        Position.X = MathHelper.Clamp(_startX + MathF.Sin(_age * 2.5f) * 14f, playArea.Left, playArea.Right - Size);

        if (Position.Y > playArea.Bottom)
            IsActive = false;
    }

    // Letter + colour: R (orange) = Rapid Fire, S (cyan) = Shield, + (green) = Repair
    public static Color ColorOf(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.RapidFire: return new Color(255, 160, 50);
            case PowerUpType.Shield: return new Color(0, 230, 255);
            default: return new Color(90, 255, 140);
        }
    }

    public static string LetterOf(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.RapidFire: return "R";
            case PowerUpType.Shield: return "S";
            default: return "+";
        }
    }

    // Pulsing light around the icon (glow batch)
    public void DrawGlow(SpriteBatch sb)
    {
        float pulse = 0.7f + 0.3f * MathF.Sin(_age * 5f);
        const int size = 64;
        sb.Draw(Sprites.Glow, new Rectangle(Bounds.X + Size / 2 - size / 2, Bounds.Y + Size / 2 - size / 2, size, size), ColorOf(Type) * (0.4f * pulse));
    }

    // Icon: dark tile with a coloured border and a letter (shape + letter + colour)
    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        Color color = ColorOf(Type);
        sb.Draw(pixel, Bounds, UiStyle.Panel);
        UiStyle.DrawBorder(sb, pixel, Bounds, 3, color);
        PixelFont.Draw(sb, pixel, LetterOf(Type), Bounds.X + (Size - PixelFont.Measure("S", 3)) / 2, Bounds.Y + (Size - PixelFont.LineHeight(3)) / 2, 3, color);
    }
}
