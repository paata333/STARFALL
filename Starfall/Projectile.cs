using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

public enum ProjectileOwner
{
    Player,
    Enemy
}

// One class for player and enemy shots; Owner tells them apart
public class Projectile
{
    // Speed of the player's bullets in pixels per second
    public const float PlayerSpeed = 650f;

    public ProjectileOwner Owner;

    // Top-left corner of the bullet
    public Vector2 Position;

    // Pixels per second; negative Y means upward
    public Vector2 Velocity;

    public int Width;
    public int Height;

    // How much health the bullet removes from what it hits
    public int Damage = 1;

    // Becomes false when the bullet should be removed
    public bool IsActive = true;

    // Rectangle used for collision checks
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    public Vector2 Center => new Vector2(Position.X + Width / 2f, Position.Y + Height / 2f);

    private Projectile(ProjectileOwner owner, Vector2 position, Vector2 velocity, int width, int height)
    {
        Owner = owner;
        Position = position;
        Velocity = velocity;
        Width = width;
        Height = height;
    }

    // muzzle = the point at the nose of the ship where the bullet appears
    public static Projectile CreatePlayerShot(Vector2 muzzle)
    {
        const int w = 6;
        const int h = 20;
        return new Projectile(ProjectileOwner.Player,
            new Vector2(muzzle.X - w / 2f, muzzle.Y - h),
            new Vector2(0f, -PlayerSpeed), w, h);
    }

    public static Projectile CreateEnemyShot(Vector2 center, Vector2 direction, float speed)
    {
        const int size = 12;
        direction.Normalize();
        return new Projectile(ProjectileOwner.Enemy,
            new Vector2(center.X - size / 2f, center.Y - size / 2f),
            direction * speed, size, size);
    }

    public void Update(GameTime gameTime, Rectangle playArea)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Position += Velocity * dt;

        // Fully outside the play area -> mark for removal
        if (!playArea.Intersects(Bounds))
            IsActive = false;
    }

    // Solid part of the bullet (pixel-art batch)
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (Owner == ProjectileOwner.Player)
        {
            spriteBatch.Draw(pixel, Bounds, new Color(0, 190, 255));
            spriteBatch.Draw(pixel,
                new Rectangle((int)Position.X + 2, (int)Position.Y + 2, Width - 4, Height - 4),
                new Color(225, 250, 255));
        }
        else
        {
            spriteBatch.Draw(pixel,
                new Rectangle((int)Position.X + 1, (int)Position.Y + 1, Width - 2, Height - 2),
                new Color(255, 110, 50));
            spriteBatch.Draw(pixel,
                new Rectangle((int)Position.X + 3, (int)Position.Y + 3, Width - 6, Height - 6),
                new Color(255, 240, 170));
        }
    }

    // Soft light around the bullet (glow batch)
    public void DrawGlow(SpriteBatch spriteBatch)
    {
        Vector2 c = Center;

        if (Owner == ProjectileOwner.Player)
        {
            const int w = 34;
            const int h = 66;
            spriteBatch.Draw(Sprites.Glow, new Rectangle((int)(c.X - w / 2f), (int)(c.Y - h / 2f), w, h), new Color(0, 150, 255) * 0.8f);
        }
        else
        {
            const int size = 40;
            spriteBatch.Draw(Sprites.Glow, new Rectangle((int)(c.X - size / 2f), (int)(c.Y - size / 2f), size, size), new Color(255, 70, 40) * 0.85f);
        }
    }
}
