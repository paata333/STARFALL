using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starfall;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // 1x1 white texture; tinted and stretched to draw placeholder shapes
    private Texture2D _pixel;

    // ---- State and input ----
    private GameState _state = GameState.MainMenu;
    private float _stateTime;   // seconds spent in the current state (for blinking text)
    private KeyboardState _keys, _prevKeys;
    private MouseState _mouse, _prevMouse;

    // ---- Run data (reset by StartNewRun) ----
    private Player _player;
    private readonly List<Projectile> _bullets = new List<Projectile>();
    private readonly List<Projectile> _enemyBullets = new List<Projectile>();
    private readonly List<Enemy> _enemies = new List<Enemy>();
    private readonly List<PowerUp> _powerUps = new List<PowerUp>();
    private readonly Random _random = new Random();
    private WaveManager _waves;
    private int _score;
    private int _highScore;
    private bool _newHighScore;
    private int _killsSinceDrop;
    private float _deathTimer;
    private float _victoryTimer;

    // ---- Visual effects ----
    private Starfield _starfield;
    private ParticleSystem _particles;
    private float _damageFlash;      // red screen-edge flash after the player is hit
    private float _blastTick;        // timer for the chain of explosions on the dying Guardian
    private Rectangle _bossBounds;

    // ---- Menus ----
    private Menu _mainMenu;
    private Menu _pauseMenu;
    private Menu _gameOverMenu;
    private Menu _victoryMenu;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = GameConfig.ScreenWidth;
        _graphics.PreferredBackBufferHeight = GameConfig.ScreenHeight;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "STARFALL: The Last Signal";
    }

    protected override void Initialize()
    {
        _player = new Player(PlayerStartPosition());
        _waves = new WaveManager(_random);
        _highScore = SaveData.LoadHighScore();
        _starfield = new Starfield(_random);
        _particles = new ParticleSystem(_random);

        int cx = GameConfig.ScreenWidth / 2;

        _mainMenu = new Menu("START", "CONTROLS", "EXIT");
        _mainMenu.Layout(cx, 330);

        _pauseMenu = new Menu("RESUME", "RESTART", "MAIN MENU");
        _pauseMenu.Layout(cx, 290);

        _gameOverMenu = new Menu("RESTART", "MAIN MENU");
        _gameOverMenu.Layout(cx, 380);

        _victoryMenu = new Menu("RESTART", "MAIN MENU");
        _victoryMenu.Layout(cx, 500);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Sprites.Load(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    private static Vector2 PlayerStartPosition()
    {
        // Bottom-centre of the play area
        return new Vector2(
            (GameConfig.ScreenWidth - Player.Width) / 2f,
            GameConfig.ScreenHeight - Player.Height - 40);
    }

    // ------------------------------------------------------------------
    //  State handling
    // ------------------------------------------------------------------

    private void ChangeState(GameState newState)
    {
        _state = newState;
        _stateTime = 0f;
    }

    // True only on the frame a key goes from "up" to "down" (one-time press)
    private bool WasPressed(Keys key)
    {
        return _keys.IsKeyDown(key) && _prevKeys.IsKeyUp(key);
    }

    // Resets every piece of run data and starts playing from wave 1
    private void StartNewRun()
    {
        _player.Reset(PlayerStartPosition());
        _bullets.Clear();
        _enemyBullets.Clear();
        _enemies.Clear();
        _powerUps.Clear();
        _particles.Clear();
        _damageFlash = 0f;
        _blastTick = 0f;
        _waves.Reset();
        _score = 0;
        _newHighScore = false;
        _killsSinceDrop = 0;
        _deathTimer = 0f;
        _victoryTimer = 0f;
        ChangeState(GameState.Playing);
    }

    // Saves the high score and shows the Game Over or Victory screen
    private void EndRun(bool victory)
    {
        _newHighScore = _score > _highScore;
        if (_newHighScore)
        {
            _highScore = _score;
            SaveData.SaveHighScore(_highScore);
        }

        if (victory)
        {
            _victoryMenu.Reset();
            ChangeState(GameState.Victory);
        }
        else
        {
            _gameOverMenu.Reset();
            ChangeState(GameState.GameOver);
        }
    }

    // ------------------------------------------------------------------
    //  Update
    // ------------------------------------------------------------------

    protected override void Update(GameTime gameTime)
    {
        _keys = Keyboard.GetState();
        _mouse = Mouse.GetState();
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _stateTime += dt;

        // Background and effects keep moving everywhere except in the pause menu
        if (_state != GameState.Paused)
        {
            _starfield.Update(dt);
            _particles.Update(dt);
            if (_damageFlash > 0f)
                _damageFlash -= dt;
        }

        switch (_state)
        {
            case GameState.MainMenu: UpdateMainMenu(); break;
            case GameState.Controls: UpdateControls(); break;
            case GameState.StoryIntro: UpdateStoryIntro(); break;
            case GameState.Playing: UpdatePlaying(gameTime); break;
            case GameState.Paused: UpdatePaused(); break;
            case GameState.GameOver: UpdateGameOver(); break;
            case GameState.Victory: UpdateVictory(); break;
        }

        _prevKeys = _keys;
        _prevMouse = _mouse;

        base.Update(gameTime);
    }

    private void UpdateMainMenu()
    {
        switch (_mainMenu.Update(_keys, _prevKeys, _mouse, _prevMouse))
        {
            case 0: ChangeState(GameState.StoryIntro); break;
            case 1: ChangeState(GameState.Controls); break;
            case 2: Exit(); break;
        }
    }

    private void UpdateControls()
    {
        if (WasPressed(Keys.Enter) || WasPressed(Keys.Escape))
            ChangeState(GameState.MainMenu);
    }

    private void UpdateStoryIntro()
    {
        if (WasPressed(Keys.Enter))
            StartNewRun();
    }

    private void UpdatePlaying(GameTime gameTime)
    {
        if (WasPressed(Keys.Escape))
        {
            _pauseMenu.Reset();
            ChangeState(GameState.Paused);
            return;
        }

        UpdateGameplay(gameTime);
    }

    private void UpdatePaused()
    {
        if (WasPressed(Keys.Escape))
        {
            ChangeState(GameState.Playing);
            return;
        }

        switch (_pauseMenu.Update(_keys, _prevKeys, _mouse, _prevMouse))
        {
            case 0: ChangeState(GameState.Playing); break;
            case 1: StartNewRun(); break;
            case 2: _mainMenu.Reset(); ChangeState(GameState.MainMenu); break;
        }
    }

    private void UpdateGameOver()
    {
        if (WasPressed(Keys.R))
        {
            StartNewRun();
            return;
        }

        switch (_gameOverMenu.Update(_keys, _prevKeys, _mouse, _prevMouse))
        {
            case 0: StartNewRun(); break;
            case 1: _mainMenu.Reset(); ChangeState(GameState.MainMenu); break;
        }
    }

    private void UpdateVictory()
    {
        switch (_victoryMenu.Update(_keys, _prevKeys, _mouse, _prevMouse))
        {
            case 0: StartNewRun(); break;
            case 1: _mainMenu.Reset(); ChangeState(GameState.MainMenu); break;
        }
    }

    // ------------------------------------------------------------------
    //  Gameplay simulation (only runs in the Playing state)
    // ------------------------------------------------------------------

    private void UpdateGameplay(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // After the last hit the world is frozen for a moment, then Game Over appears
        if (_player.IsDead)
        {
            _deathTimer -= dt;
            if (_deathTimer <= 0f)
                EndRun(false);
            return;
        }

        // ---- Player, waves, movement ----
        _player.Update(gameTime, _keys, GameConfig.PlayArea, _bullets);
        _waves.Update(gameTime, _enemies);

        foreach (Projectile bullet in _bullets)
            bullet.Update(gameTime, GameConfig.PlayArea);

        foreach (Projectile bullet in _enemyBullets)
            bullet.Update(gameTime, GameConfig.PlayArea);

        // Enemies may add new shots to _enemyBullets while updating
        foreach (Enemy enemy in _enemies)
            enemy.Update(gameTime, GameConfig.PlayArea, _player.Center, _enemyBullets);

        foreach (PowerUp powerUp in _powerUps)
            powerUp.Update(gameTime, GameConfig.PlayArea);

        // ---- Collisions ----
        CollidePlayerBulletsWithEnemies();
        CollideEnemyBulletsWithPlayer();
        CollideEnemiesWithPlayer();
        CollectPowerUps();

        // ---- Remove finished objects AFTER all loops ----
        _bullets.RemoveAll(b => !b.IsActive);
        _enemyBullets.RemoveAll(b => !b.IsActive);
        _enemies.RemoveAll(e => !e.IsActive);
        _powerUps.RemoveAll(p => !p.IsActive);

        // ---- Win condition: short pause after the Guardian explodes ----
        if (_waves.AllWavesCleared)
        {
            _victoryTimer -= dt;

            // A chain of explosions where the Guardian used to be
            _blastTick -= dt;
            if (_blastTick <= 0f && _victoryTimer > 1.0f)
            {
                _blastTick = 0.17f;
                Vector2 point = new Vector2(
                    _bossBounds.X + (float)_random.NextDouble() * _bossBounds.Width,
                    _bossBounds.Y + (float)_random.NextDouble() * _bossBounds.Height);
                _particles.Explode(point, 1);
            }

            if (_victoryTimer <= 0f)
                EndRun(true);
        }
    }

    private void CollidePlayerBulletsWithEnemies()
    {
        foreach (Projectile bullet in _bullets)
        {
            if (!bullet.IsActive)
                continue;

            foreach (Enemy enemy in _enemies)
            {
                if (!enemy.IsActive)
                    continue;

                if (CollisionHelper.Intersects(bullet.Bounds, enemy.HitBox))
                {
                    bullet.IsActive = false;   // the bullet is used up

                    if (enemy.Hit(bullet.Damage))
                    {
                        enemy.IsActive = false;      // destroyed: removed after the loops
                        _score += enemy.ScoreValue;  // awarded exactly once
                        OnEnemyDestroyed(enemy, true);
                    }
                    else
                    {
                        _particles.Sparks(bullet.Center, new Color(120, 220, 255), 4);
                    }

                    break; // one bullet hits only one enemy
                }
            }
        }
    }

    private void CollideEnemyBulletsWithPlayer()
    {
        foreach (Projectile bullet in _enemyBullets)
        {
            if (!bullet.IsActive || _player.IsInvulnerable)
                continue;

            if (CollisionHelper.Intersects(bullet.Bounds, _player.HitBox))
            {
                bullet.IsActive = false;
                DamagePlayer();
            }
        }
    }

    private void CollideEnemiesWithPlayer()
    {
        foreach (Enemy enemy in _enemies)
        {
            if (!enemy.IsActive || _player.IsInvulnerable)
                continue;

            if (CollisionHelper.Intersects(enemy.HitBox, _player.HitBox))
            {
                DamagePlayer();

                // Ships and asteroids are destroyed by the crash (no score); the Guardian is not
                if (!enemy.IsBoss)
                {
                    enemy.IsActive = false;
                    OnEnemyDestroyed(enemy, false);
                }
            }
        }
    }

    private void CollectPowerUps()
    {
        foreach (PowerUp powerUp in _powerUps)
        {
            if (!powerUp.IsActive)
                continue;

            if (CollisionHelper.Intersects(powerUp.Bounds, _player.Bounds))
            {
                _player.ApplyPowerUp(powerUp.Type);
                powerUp.IsActive = false;

                Color color = PowerUp.ColorOf(powerUp.Type);
                _particles.Sparks(_player.Center, color, 10);
                _particles.RingBurst(_player.Center, color, 130f);
            }
        }
    }

    // Common work for every destroyed enemy; byPlayerShot = false when it crashed into the ship
    private void OnEnemyDestroyed(Enemy enemy, bool byPlayerShot)
    {
        _waves.RegisterKill(enemy.Type);
        _particles.Explode(enemy.Center, enemy.IsBoss ? 3 : 1);

        if (byPlayerShot)
            TryDropPowerUp(enemy);

        if (enemy.IsBoss)
        {
            _waves.NotifyBossDefeated();
            _enemyBullets.Clear();      // the ring of shots disappears with the boss
            _victoryTimer = 2.5f;
            _bossBounds = enemy.Bounds;
        }
    }

    private void DamagePlayer()
    {
        HitResult result = _player.TakeDamage();

        if (result == HitResult.HealthLost)
        {
            _damageFlash = 0.35f;
            _particles.Explode(_player.Center, _player.IsDead ? 2 : 1);

            if (_player.IsDead)
                _deathTimer = 0.9f;
        }
        else if (result == HitResult.ShieldAbsorbed)
        {
            _particles.RingBurst(_player.Center, UiStyle.Cyan, 170f);
            _particles.Sparks(_player.Center, UiStyle.Cyan, 8);
        }
    }

    // ------------------------------------------------------------------
    //  Power-up drops
    // ------------------------------------------------------------------

    private void TryDropPowerUp(Enemy enemy)
    {
        if (enemy.IsBoss || enemy.Type == EnemyType.Asteroid || _powerUps.Count >= 2)
            return;

        _killsSinceDrop++;

        // 8% for scouts, 18% for raiders, and a guaranteed drop after 12 kills without one
        float chance = enemy.Type == EnemyType.Raider ? 0.18f : 0.08f;
        bool guaranteed = _killsSinceDrop >= 12;

        if (!guaranteed && _random.NextDouble() >= chance)
            return;

        _killsSinceDrop = 0;
        _powerUps.Add(new PowerUp(ChoosePowerUpType(), enemy.Center));
    }

    private PowerUpType ChoosePowerUpType()
    {
        double roll = _random.NextDouble();
        PowerUpType type = roll < 0.40 ? PowerUpType.RapidFire
                         : roll < 0.75 ? PowerUpType.Shield
                         : PowerUpType.Repair;

        // Do not offer something that would be wasted
        if (type == PowerUpType.Repair && _player.Health >= Player.MaxHealth)
            type = PowerUpType.Shield;
        if (type == PowerUpType.Shield && _player.HasShield)
            type = PowerUpType.RapidFire;

        return type;
    }

    // ------------------------------------------------------------------
    //  Draw (never changes the game state)
    //  Four passes: 1 nebula (smooth), 2 stars + pixel art, 3 glow/light, 4 interface
    // ------------------------------------------------------------------

    private bool IsWorldVisible =>
        _state == GameState.Playing || _state == GameState.Paused ||
        _state == GameState.GameOver || _state == GameState.Victory;

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(UiStyle.Background);

        // 1. Nebula clouds need smooth filtering
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _starfield.DrawNebula(_spriteBatch);
        _spriteBatch.End();

        // 2. Stars and pixel-art sprites need sharp (point) filtering
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _starfield.DrawStars(_spriteBatch, _pixel);
        if (IsWorldVisible)
            DrawWorldPixels();
        _spriteBatch.End();

        // 3. Light effects
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        if (IsWorldVisible)
            DrawWorldGlow();
        else if (_state == GameState.MainMenu)
            Screens.DrawMenuGlow(_spriteBatch, _stateTime);
        _spriteBatch.End();

        // 4. HUD, menus and story screens
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawInterface();
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawWorldPixels()
    {
        // Story panel first, so ships and bullets stay visible on top of it
        Hud.DrawTransmission(_spriteBatch, _pixel, _waves);

        foreach (PowerUp powerUp in _powerUps)
            powerUp.Draw(_spriteBatch, _pixel);

        foreach (Projectile bullet in _bullets)
            bullet.Draw(_spriteBatch, _pixel);

        foreach (Projectile bullet in _enemyBullets)
            bullet.Draw(_spriteBatch, _pixel);

        foreach (Enemy enemy in _enemies)
            enemy.Draw(_spriteBatch, _pixel);

        _player.Draw(_spriteBatch, _pixel);
        _particles.Draw(_spriteBatch, _pixel);
    }

    private void DrawWorldGlow()
    {
        foreach (PowerUp powerUp in _powerUps)
            powerUp.DrawGlow(_spriteBatch);

        foreach (Enemy enemy in _enemies)
            enemy.DrawGlow(_spriteBatch);

        foreach (Projectile bullet in _bullets)
            bullet.DrawGlow(_spriteBatch);

        foreach (Projectile bullet in _enemyBullets)
            bullet.DrawGlow(_spriteBatch);

        _player.DrawGlow(_spriteBatch);
        _particles.DrawGlow(_spriteBatch);
    }

    private void DrawInterface()
    {
        switch (_state)
        {
            case GameState.MainMenu:
                Screens.DrawMenuDecor(_spriteBatch, _pixel, _stateTime);
                Screens.DrawMainMenu(_spriteBatch, _pixel, _mainMenu, _stateTime, _highScore);
                break;

            case GameState.Controls:
                Screens.DrawControls(_spriteBatch, _pixel, _stateTime);
                break;

            case GameState.StoryIntro:
                Screens.DrawBriefing(_spriteBatch, _pixel, _stateTime);
                break;

            case GameState.Playing:
                DrawHud();
                break;

            case GameState.Paused:
                DrawHud();
                Screens.DrawPause(_spriteBatch, _pixel, _pauseMenu);
                break;

            case GameState.GameOver:
                DrawHud();
                Screens.DrawGameOver(_spriteBatch, _pixel, _score, _highScore, _newHighScore, _gameOverMenu);
                break;

            case GameState.Victory:
                Screens.DrawVictory(_spriteBatch, _pixel, _score, _highScore, _newHighScore, _victoryMenu);
                break;
        }
    }

    private Enemy FindBoss()
    {
        foreach (Enemy enemy in _enemies)
        {
            if (enemy.IsBoss && enemy.IsActive)
                return enemy;
        }
        return null;
    }

    private void DrawHud()
    {
        DrawDamageFlash();
        Hud.Draw(_spriteBatch, _pixel, _player, _score, _waves, FindBoss());

        if (_waves.AllWavesCleared)
            Hud.DrawCenterMessage(_spriteBatch, _pixel, "GUARDIAN DESTROYED", "SIGNAL SOURCE SECURED");
    }

    // Red frame around the screen right after the player is hit
    private void DrawDamageFlash()
    {
        if (_damageFlash <= 0f)
            return;

        Color red = new Color(255, 40, 40) * (0.5f * MathHelper.Clamp(_damageFlash / 0.35f, 0f, 1f));
        int w = GameConfig.ScreenWidth;
        int h = GameConfig.ScreenHeight;
        const int t = 22;
        _spriteBatch.Draw(_pixel, new Rectangle(0, 0, w, t), red);
        _spriteBatch.Draw(_pixel, new Rectangle(0, h - t, w, t), red);
        _spriteBatch.Draw(_pixel, new Rectangle(0, t, t, h - 2 * t), red);
        _spriteBatch.Draw(_pixel, new Rectangle(w - t, t, t, h - 2 * t), red);
    }
}
