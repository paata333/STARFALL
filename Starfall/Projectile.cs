using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

public class Projectile
{
    public const int Width = 6;
    public const int Height = 20;

    // Speed of the player's bullets in pixels per second
    public const float PlayerSpeed = 650f;

    // Top-left corner of the bullet
    public Vector2 Position;

    // Pixels per second; negative Y means upward
    public Vector2 Velocity;

    // Becomes false when the bullet should be removed
    public bool IsActive = true;

    // Rectangle used later for collision checks
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    public Projectile(Vector2 position, Vector2 velocity)
    {
        Position = position;
        Velocity = velocity;
    }

    public void Update(GameTime gameTime, Rectangle playArea)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Position += Velocity * dt;

        // Fully outside the play area -> mark for removal
        if (!playArea.Intersects(Bounds))
            IsActive = false;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        // Glow + bright core
        spriteBatch.Draw(pixel, Bounds, new Color(255, 200, 60));
        spriteBatch.Draw(pixel,
            new Rectangle((int)Position.X + 2, (int)Position.Y + 2, Width - 4, Height - 4),
            new Color(255, 250, 220));
    }
}
