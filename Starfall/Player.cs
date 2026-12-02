using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starfall;

// What happened when the player was hit
public enum HitResult
{
    Ignored,        // invulnerable or already dead
    ShieldAbsorbed, // the shield took the hit, no health lost
    HealthLost
}

public class Player
{
    // Ship size in pixels (a 16x18 pixel-art sprite drawn at 3x scale)
    public const int Width = 48;
    public const int Height = 54;

    public const int MaxHealth = 3;
    public const float InvulnerabilityTime = 0.9f;

    public const float BaseCooldown = 0.22f;
    public const float RapidCooldown = 0.11f;
    public const float RapidFireDuration = 8f;

    // Top-left corner of the ship. X grows to the right, Y grows downward.
    public Vector2 Position;

    // Pixels per second (independent of frame rate)
    public float Speed = 360f;

    public int Health = MaxHealth;

    // Seconds between two shots (halved while Rapid Fire is active)
    public float ShootCooldown => HasRapidFire ? RapidCooldown : BaseCooldown;
    private float _cooldownTimer;

    // ---- Power-up effects ----
    public bool HasShield;
    public float RapidFireTimer;
    public bool HasRapidFire => RapidFireTimer > 0f;

    // Counts down after a hit; while > 0 the player cannot be damaged
    public float InvulnerableTimer;

    // Short light flash at the nose when a bullet is fired
    public float MuzzleTimer;
    private float _age;

    public bool IsInvulnerable => InvulnerableTimer > 0f;
    public bool IsDead => Health <= 0;

    // Full sprite rectangle
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    // Smaller rectangle used for hits: fairer than the full sprite
    public Rectangle HitBox => CollisionHelper.Shrink(Bounds, 8);

    public Vector2 Center => new Vector2(Position.X + Width / 2f, Position.Y + Height / 2f);

    public Player(Vector2 startPosition)
    {
        Position = startPosition;
    }

    // Puts everything back to the start-of-run values (used by Restart)
    public void Reset(Vector2 startPosition)
    {
        Position = startPosition;
        Health = MaxHealth;
        InvulnerableTimer = 0f;
        _cooldownTimer = 0f;
        HasShield = false;
        RapidFireTimer = 0f;
        MuzzleTimer = 0f;
    }

    public void ApplyPowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.RapidFire:
                RapidFireTimer = RapidFireDuration; // picking up again only refreshes the timer
                break;
            case PowerUpType.Shield:
                HasShield = true;
                break;
            case PowerUpType.Repair:
                Health = Math.Min(Health + 1, MaxHealth);
                break;
        }
    }

    public HitResult TakeDamage()
    {
        if (IsDead || IsInvulnerable)
            return HitResult.Ignored;

        // The shield absorbs exactly one hit, then disappears
        if (HasShield)
        {
            HasShield = false;
            InvulnerableTimer = 0.6f;
            return HitResult.ShieldAbsorbed;
        }

        Health--;
        InvulnerableTimer = InvulnerabilityTime;
        return HitResult.HealthLost;
    }

    public void Update(GameTime gameTime, KeyboardState keyboard, Rectangle playArea, List<Projectile> bullets)
    {
        // Seconds since the previous frame
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (InvulnerableTimer > 0f)
            InvulnerableTimer -= dt;
        if (RapidFireTimer > 0f)
            RapidFireTimer -= dt;
        if (MuzzleTimer > 0f)
            MuzzleTimer -= dt;
        _age += dt;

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
        // The bullet appears at the nose of the ship
        Vector2 muzzle = new Vector2(Position.X + Width / 2f, Position.Y);
        bullets.Add(Projectile.CreatePlayerShot(muzzle));
        MuzzleTimer = 0.06f;
    }

    // False while the ship blinks after a hit (and when it is destroyed)
    private bool IsVisible
    {
        get
        {
            if (IsDead)
                return false;
            return !(IsInvulnerable && ((int)(InvulnerableTimer / 0.08f)) % 2 == 0);
        }
    }

    // Engine flame colour: cyan normally, orange during Rapid Fire
    private Color EngineColor => HasRapidFire ? new Color(255, 150, 40) : new Color(0, 170, 255);

    // Sprite and flame (pixel-art batch)
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (!IsVisible)
            return;

        int x = (int)Position.X;
        int y = (int)Position.Y;
        int centerX = x + Width / 2;

        // Flickering flame behind the ship
        int length = 8 + (int)(5f * MathF.Sin(_age * 45f)) + (HasRapidFire ? 7 : 0);
        spriteBatch.Draw(pixel, new Rectangle(centerX - 4, y + Height - 6, 8, length + 6), EngineColor);
        spriteBatch.Draw(pixel, new Rectangle(centerX - 2, y + Height - 6, 4, length + 2), new Color(235, 250, 255));

        spriteBatch.Draw(Sprites.Player, Bounds, Color.White);
    }

    // Engine light, muzzle flash and shield (glow batch)
    public void DrawGlow(SpriteBatch spriteBatch)
    {
        int x = (int)Position.X;
        int y = (int)Position.Y;
        int centerX = x + Width / 2;

        if (IsVisible)
        {
            spriteBatch.Draw(Sprites.Glow, new Rectangle(centerX - 26, y + Height - 12, 52, 60), EngineColor * 0.75f);

            if (MuzzleTimer > 0f)
                spriteBatch.Draw(Sprites.Glow, new Rectangle(centerX - 22, y - 22, 44, 44), new Color(170, 240, 255));
        }

        if (HasShield && !IsDead)
        {
            float pulse = 0.75f + 0.25f * MathF.Sin(_age * 6f);
            spriteBatch.Draw(Sprites.Ring, new Rectangle(centerX - 62, y + Height / 2 - 66, 124, 132), new Color(0, 230, 255) * pulse);
        }
    }
}
