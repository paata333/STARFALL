using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starfall;

public class Player
{
    // Ship size in pixels (placeholder art, replaced by a sprite on Day 7)
    public const int Width = 48;
    public const int Height = 56;

    // Top-left corner of the ship. X grows to the right, Y grows downward.
    public Vector2 Position;

    // Pixels per second (independent of frame rate)
    public float Speed = 360f;

    public int Health = 3;

    // Seconds between two shots
    public float ShootCooldown = 0.22f;
    private float _cooldownTimer;

    // Rectangle used later for collision checks
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    public Player(Vector2 startPosition)
    {
        Position = startPosition;
    }

    public void Update(GameTime gameTime, KeyboardState keyboard, Rectangle playArea, List<Projectile> bullets)
    {
        // Seconds since the previous frame
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // ---- Movement ----
        Vector2 direction = Vector2.Zero;

        if (keyboard.IsKeyDown(Keys.A) || keyboard.IsKeyDown(Keys.Left))
            direction.X -= 1;
        if (keyboard.IsKeyDown(Keys.D) || keyboard.IsKeyDown(Keys.Right))
            direction.X += 1;
        if (keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up))
            direction.Y -= 1;
        if (keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down))
            direction.Y += 1;

        // Normalize so diagonal movement is not faster
        if (direction != Vector2.Zero)
            direction.Normalize();

        Position += direction * Speed * dt;

        // Keep the ship inside the play area
        Position.X = MathHelper.Clamp(Position.X, playArea.Left, playArea.Right - Width);
        Position.Y = MathHelper.Clamp(Position.Y, playArea.Top, playArea.Bottom - Height);

        // ---- Shooting ----
        if (_cooldownTimer > 0f)
            _cooldownTimer -= dt;

        if (keyboard.IsKeyDown(Keys.Space) && _cooldownTimer <= 0f)
        {
            Shoot(bullets);
            _cooldownTimer = ShootCooldown;
        }
    }

    private void Shoot(List<Projectile> bullets)
    {
        // The bullet starts at the nose of the ship, centred horizontally
        float bulletX = Position.X + (Width - Projectile.Width) / 2f;
        float bulletY = Position.Y - Projectile.Height;

        bullets.Add(new Projectile(
            new Vector2(bulletX, bulletY),
            new Vector2(0f, -Projectile.PlayerSpeed)));
    }

    // Placeholder ship drawn from rectangles using a 1x1 white texture
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int x = (int)Position.X;
        int y = (int)Position.Y;

        Color hull = new Color(0, 220, 255);      // cyan
        Color wing = new Color(0, 150, 200);      // darker cyan
        Color cockpit = new Color(230, 250, 255); // almost white

        // Wings
        spriteBatch.Draw(pixel, new Rectangle(x, y + 28, 18, 24), wing);
        spriteBatch.Draw(pixel, new Rectangle(x + 30, y + 28, 18, 24), wing);

        // Fuselage
        spriteBatch.Draw(pixel, new Rectangle(x + 18, y, 12, Height), hull);

        // Cockpit
        spriteBatch.Draw(pixel, new Rectangle(x + 20, y + 10, 8, 14), cockpit);
    }
}
