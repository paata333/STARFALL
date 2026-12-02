using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

public enum EnemyType
{
    Scout,
    Raider,
    Guardian,   // final boss
    Asteroid    // obstacle, no score
}

public class Enemy
{
    public EnemyType Type;

    // Top-left corner. Enemies start above the screen (negative Y).
    public Vector2 Position;

    public int Width;
    public int Height;
    public int Health;
    public int MaxHealth;
    public int ScoreValue;

    // Downward speed in pixels per second
    public float Speed;

    // False = remove from the game (destroyed or left the screen)
    public bool IsActive = true;

    // Seconds of "hit flash" left (used for drawing feedback)
    public float HitFlash;

    // Asteroids slowly spin
    public float Rotation;

    public bool IsBoss => Type == EnemyType.Guardian;

    // The boss flies in first and only then starts to attack
    public bool IsEntering => IsBoss && !_inPosition;

    // Sideways "drift" is a sine wave around the spawn column
    private float _baseX;
    private float _driftAmplitude;
    private float _driftSpeed;
    private float _driftPhase;
    private float _age;

    // Asteroid movement
    private float _driftVelocity;
    private float _spinSpeed;

    // Shooting (raider and guardian)
    private float _fireTimer;
    private readonly Random _random;

    // Guardian pattern
    private bool _inPosition;
    private float _sweepPhase;
    private int _volleyCount;

    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

    // Hits use a slightly smaller rectangle than the sprite
    public Rectangle HitBox => CollisionHelper.Shrink(Bounds, Type == EnemyType.Guardian ? 10 : 4);

    public Vector2 Center => new Vector2(Position.X + Width / 2f, Position.Y + Height / 2f);

    public Enemy(EnemyType type, Vector2 position, Random random)
    {
        Type = type;
        Position = position;
        _random = random;
        _baseX = position.X;
        _driftPhase = (float)random.NextDouble() * MathHelper.TwoPi;

        switch (type)
        {
            case EnemyType.Scout:
                Width = 42;
                Height = 36;
                Health = 1;
                ScoreValue = 100;
                // 125 px/s, varied by +-15% so enemies do not move in lockstep
                Speed = 125f * (0.85f + (float)random.NextDouble() * 0.30f);
                _driftAmplitude = 25f + (float)random.NextDouble() * 35f;
                _driftSpeed = 1.2f + (float)random.NextDouble() * 1.0f;
                break;

            case EnemyType.Raider:
                Width = 54;
                Height = 42;
                Health = 2;
                ScoreValue = 200;
                Speed = 95f * (0.9f + (float)random.NextDouble() * 0.2f);
                _driftAmplitude = 12f + (float)random.NextDouble() * 20f;
                _driftSpeed = 0.8f + (float)random.NextDouble() * 0.8f;
                _fireTimer = 1.0f + (float)random.NextDouble() * 1.2f;
                break;

            case EnemyType.Guardian:
                Width = 150;
                Height = 110;
                Health = 16;
                ScoreValue = 1000;
                Speed = 90f;        // speed of the fly-in
                _fireTimer = 1.4f;  // first volley shortly after arriving
                break;

            case EnemyType.Asteroid:
                Width = Height = random.NextDouble() < 0.5 ? 48 : 64;
                Health = 3;
                ScoreValue = 0;
                Speed = 90f + (float)random.NextDouble() * 60f;
                _driftVelocity = ((float)random.NextDouble() - 0.5f) * 80f;
                _spinSpeed = ((float)random.NextDouble() - 0.5f) * 3f;
                break;
        }

        MaxHealth = Health;
    }

    // Applies damage; returns true when this hit destroyed the enemy
    public bool Hit(int damage)
    {
        Health -= damage;
        HitFlash = 0.07f;
        return Health <= 0;
    }

    public void Update(GameTime gameTime, Rectangle playArea, Vector2 playerCenter, List<Projectile> enemyBullets)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _age += dt;

        if (HitFlash > 0f)
            HitFlash -= dt;

        switch (Type)
        {
            case EnemyType.Scout:
            case EnemyType.Raider:
                // Move down and drift left/right
                Position.Y += Speed * dt;
                Position.X = _baseX + MathF.Sin(_age * _driftSpeed + _driftPhase) * _driftAmplitude;
                Position.X = MathHelper.Clamp(Position.X, playArea.Left, playArea.Right - Width);

                if (Type == EnemyType.Raider)
                    UpdateRaiderFire(dt, playerCenter, enemyBullets);
                break;

            case EnemyType.Asteroid:
                Position.Y += Speed * dt;
                Position.X += _driftVelocity * dt;
                Rotation += _spinSpeed * dt;

                if (Position.X + Width < -80 || Position.X > playArea.Right + 80)
                    IsActive = false;
                break;

            case EnemyType.Guardian:
                UpdateGuardian(dt, playerCenter, enemyBullets);
                return; // the boss never leaves through the bottom
        }

        // Left the bottom of the screen -> remove (no score)
        if (Position.Y > playArea.Bottom)
            IsActive = false;
    }

    // ------------------------------------------------------------------
    //  Raider
    // ------------------------------------------------------------------

    private void UpdateRaiderFire(float dt, Vector2 playerCenter, List<Projectile> enemyBullets)
    {
        _fireTimer -= dt;
        if (_fireTimer > 0f)
            return;

        Vector2 muzzle = new Vector2(Position.X + Width / 2f, Position.Y + Height);

        // Only shoot while on screen and while the player is clearly below us
        bool onScreen = Position.Y > 10f;
        bool playerBelow = playerCenter.Y > muzzle.Y + 80f;

        if (onScreen && playerBelow)
        {
            Vector2 direction = playerCenter - muzzle;
            enemyBullets.Add(Projectile.CreateEnemyShot(muzzle, direction, 280f)); // slow shot
            _fireTimer = 2.2f + (float)_random.NextDouble() * 1.0f;
        }
        else
        {
            _fireTimer = 0.4f; // check again soon
        }
    }

    // ------------------------------------------------------------------
    //  Guardian (boss)
    //  Phase 1: slow sweep, aimed 3-shot fan, ring burst every 4th volley.
    //  Phase 2 (half health): faster sweep, 5-shot fan, quicker volleys.
    // ------------------------------------------------------------------

    private void UpdateGuardian(float dt, Vector2 playerCenter, List<Projectile> enemyBullets)
    {
        const float fightY = 135f;

        if (!_inPosition)
        {
            Position.Y += Speed * dt;
            if (Position.Y >= fightY)
            {
                Position.Y = fightY;
                _inPosition = true;
            }
            return;
        }

        bool enraged = Health <= MaxHealth / 2;

        // Sweep left and right across the screen (a phase accumulator avoids jumps when the speed changes)
        _sweepPhase += (enraged ? 1.15f : 0.75f) * dt;
        float centerX = (GameConfig.ScreenWidth - Width) / 2f;
        Position.X = centerX + MathF.Sin(_sweepPhase) * 420f;
        Position.Y = fightY + MathF.Sin(_age * 1.7f) * 8f;

        _fireTimer -= dt;
        if (_fireTimer <= 0f)
        {
            GuardianAttack(playerCenter, enemyBullets, enraged);
            _fireTimer = enraged ? 0.95f : 1.5f;
        }
    }

    private void GuardianAttack(Vector2 playerCenter, List<Projectile> bullets, bool enraged)
    {
        _volleyCount++;
        Vector2 muzzle = new Vector2(Position.X + Width / 2f, Position.Y + Height - 10f);
        int burstEvery = enraged ? 3 : 4;

        if (_volleyCount % burstEvery == 0)
        {
            // Ring burst: shots in every direction; the gaps shift each time
            int count = enraged ? 14 : 12;
            float step = MathHelper.TwoPi / count;
            float offset = (_volleyCount % 2) * step / 2f;

            for (int i = 0; i < count; i++)
            {
                float angle = offset + i * step;
                Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                bullets.Add(Projectile.CreateEnemyShot(muzzle, direction, 210f));
            }
        }
        else
        {
            // Aimed fan: centred on the player's position
            Vector2 aim = playerCenter - muzzle;
            float baseAngle = MathF.Atan2(aim.Y, aim.X);
            int shots = enraged ? 5 : 3;
            float spread = MathHelper.ToRadians(enraged ? 13f : 17f);

            for (int i = 0; i < shots; i++)
            {
                float angle = baseAngle + (i - (shots - 1) / 2f) * spread;
                Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
                bullets.Add(Projectile.CreateEnemyShot(muzzle, direction, enraged ? 320f : 290f));
            }
        }
    }

    // ------------------------------------------------------------------
    //  Drawing: pixel-art sprites (pixel batch) and light effects (glow batch)
    // ------------------------------------------------------------------

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        switch (Type)
        {
            case EnemyType.Scout:
                spriteBatch.Draw(Sprites.Scout, Bounds, Color.White);
                DrawFlash(spriteBatch, Sprites.ScoutWhite);
                break;

            case EnemyType.Raider:
                spriteBatch.Draw(Sprites.Raider, Bounds, Color.White);
                DrawFlash(spriteBatch, Sprites.RaiderWhite);
                break;

            case EnemyType.Guardian:
                spriteBatch.Draw(Sprites.Guardian, Bounds, Color.White);
                DrawFlash(spriteBatch, Sprites.GuardianWhite);
                break;

            case EnemyType.Asteroid:
            {
                // Rotated around its centre; the map is 16x16 pixels
                Rectangle dest = new Rectangle((int)Center.X, (int)Center.Y, Width, Height);
                Vector2 origin = new Vector2(8f, 8f);
                spriteBatch.Draw(Sprites.Asteroid, dest, null, Color.White, Rotation, origin, SpriteEffects.None, 0f);

                if (HitFlash > 0f)
                    spriteBatch.Draw(Sprites.AsteroidWhite, dest, null, Color.White * 0.6f, Rotation, origin, SpriteEffects.None, 0f);
                break;
            }
        }
    }

    // White copy of the sprite on top = "I was hit" feedback
    private void DrawFlash(SpriteBatch spriteBatch, Texture2D whiteSprite)
    {
        if (HitFlash > 0f)
            spriteBatch.Draw(whiteSprite, Bounds, Color.White * 0.6f);
    }

    public void DrawGlow(SpriteBatch spriteBatch)
    {
        int x = (int)Position.X;
        int y = (int)Position.Y;

        if (Type == EnemyType.Guardian)
        {
            // The two glowing "eyes" pulse
            float pulse = 0.65f + 0.35f * MathF.Sin(_age * 5f);
            Color eye = new Color(255, 80, 60) * pulse;
            spriteBatch.Draw(Sprites.Glow, new Rectangle(x + 47 - 45, y + 57 - 45, 90, 90), eye);
            spriteBatch.Draw(Sprites.Glow, new Rectangle(x + 103 - 45, y + 57 - 45, 90, 90), eye);
        }
        else if (Type == EnemyType.Scout)
        {
            spriteBatch.Draw(Sprites.Glow, new Rectangle(x + Width / 2 - 14, y + 15 - 14, 28, 28), new Color(255, 200, 60) * 0.55f);
        }
    }
}
