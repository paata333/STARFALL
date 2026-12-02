using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Starfall;

public enum WavePhase
{
    Intro,      // short banner at the start of a wave, no enemies yet
    Spawning,   // enemies appear on a timer
    Clearing,   // spawning finished, waiting until the screen is empty
    Boss,       // the Guardian is on screen
    Finished    // the Guardian is defeated: the mission is won
}

// Controls wave number, spawn timers, story transmissions and the conditions
// to move to the next wave. It only creates enemies; the game decides what
// happens when they are hit.
public class WaveManager
{
    public const int WaveCount = 3;        // normal waves; wave 4 is the Guardian
    private const int MaxActiveEnemies = 9;
    private const int SpawnMargin = 40;

    // Settings per wave (index 0 = wave 1, index 3 = final encounter)
    private static readonly string[] WaveNames = { "THE DEBRIS LINE", "SILENT RELAY", "GUARDIAN APPROACH", "THE GUARDIAN" };
    private static readonly float[] IntroDurations = { 3f, 3f, 3f, 4f };
    private static readonly float[] SpawnDuration = { 40f, 45f, 50f, 0f };   // seconds of spawning
    private static readonly int[] KillTarget = { 10, 14, 20, 0 };             // or this many kills
    private static readonly float[] SpawnInterval = { 2.0f, 1.7f, 1.4f, 0f };  // seconds between spawns
    private static readonly float[] RaiderChance = { 0f, 0.25f, 0.45f, 0f };
    private static readonly float[] AsteroidInterval = { 0f, 9f, 6f, 0f };     // 0 = no asteroids

    // Story transmissions shown at the start of each wave (kept short, never block the action)
    private static readonly string[] TransmissionSpeakers =
        { "FRONTIER CONTROL", "LT. MARA VENN", "FRONTIER CONTROL", "FRONTIER CONTROL" };

    private static readonly string[] TransmissionTexts =
    {
        "ORION-7, unknown contacts ahead. Maintain course.",
        "The relay is damaged, but it did not fail. Someone redirected its transmitter. The signal is coming from deeper inside the sector. Control, do you copy? ...Control?",
        "ORION-7, heavy contacts ahead. Something is guarding the signal source. Weapons free.",
        "Guardian unit detected. Everything you have, Venn. Bring it down."
    };

    private static readonly float[] TransmissionDurations = { 5.5f, 10f, 6f, 5.5f };

    private readonly Random _random;
    private float _spawnTimer;
    private float _asteroidTimer;
    private int _killsThisWave;

    public int CurrentWave { get; private set; } = 1;
    public WavePhase Phase { get; private set; } = WavePhase.Intro;

    // Seconds spent in the current phase
    public float PhaseTime { get; private set; }

    // ---- Current transmission (read by the HUD) ----
    public string TransmissionSpeaker { get; private set; } = "";
    public string TransmissionText { get; private set; } = "";
    public float TransmissionTime { get; private set; }
    public float TransmissionDuration { get; private set; }
    public bool HasTransmission => TransmissionText.Length > 0 && TransmissionTime < TransmissionDuration;

    public bool IsBossWave => CurrentWave > WaveCount;
    public bool AllWavesCleared => Phase == WavePhase.Finished;
    public string WaveName => WaveNames[CurrentWave - 1];

    public WaveManager(Random random)
    {
        _random = random;
    }

    public void Reset()
    {
        CurrentWave = 1;
        StartWave();
    }

    // Called by the game whenever the player destroys an enemy
    public void RegisterKill(EnemyType type)
    {
        if (type == EnemyType.Scout || type == EnemyType.Raider)
            _killsThisWave++;
    }

    // Called by the game when the Guardian is destroyed
    public void NotifyBossDefeated()
    {
        SetPhase(WavePhase.Finished);
    }

    public void Update(GameTime gameTime, List<Enemy> enemies)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        PhaseTime += dt;
        TransmissionTime += dt;
        int w = CurrentWave - 1;

        switch (Phase)
        {
            case WavePhase.Intro:
                if (PhaseTime >= IntroDurations[w])
                {
                    if (IsBossWave)
                        SpawnBoss(enemies);
                    else
                        SetPhase(WavePhase.Spawning);
                }
                break;

            case WavePhase.Spawning:
                UpdateSpawning(dt, enemies, w);
                break;

            case WavePhase.Clearing:
                if (enemies.Count == 0)
                    FinishWave();
                break;
        }
    }

    private void UpdateSpawning(float dt, List<Enemy> enemies, int w)
    {
        _spawnTimer -= dt;
        if (_spawnTimer <= 0f && CountActive(enemies) < MaxActiveEnemies)
        {
            SpawnFormation(enemies);
            // small random variation so the rhythm is not predictable
            _spawnTimer = SpawnInterval[w] * (0.9f + (float)_random.NextDouble() * 0.25f);
        }

        if (AsteroidInterval[w] > 0f)
        {
            _asteroidTimer -= dt;
            if (_asteroidTimer <= 0f)
            {
                SpawnAsteroid(enemies);
                _asteroidTimer = AsteroidInterval[w] * (0.8f + (float)_random.NextDouble() * 0.4f);
            }
        }

        if (PhaseTime >= SpawnDuration[w] || _killsThisWave >= KillTarget[w])
            SetPhase(WavePhase.Clearing);
    }

    private void SetPhase(WavePhase phase)
    {
        Phase = phase;
        PhaseTime = 0f;
        if (phase == WavePhase.Spawning)
            _spawnTimer = 0.3f;
    }

    // Prepares the current wave: intro banner + transmission
    private void StartWave()
    {
        int w = CurrentWave - 1;
        _killsThisWave = 0;
        _asteroidTimer = AsteroidInterval[w] * 0.6f;

        TransmissionSpeaker = TransmissionSpeakers[w];
        TransmissionText = TransmissionTexts[w];
        TransmissionDuration = TransmissionDurations[w];
        TransmissionTime = 0f;

        SetPhase(WavePhase.Intro);
    }

    private void FinishWave()
    {
        CurrentWave++;     // after wave 3 this becomes the boss wave
        StartWave();
    }

    // Only normal ships count against the on-screen limit
    private static int CountActive(List<Enemy> enemies)
    {
        int count = 0;
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Type == EnemyType.Scout || enemy.Type == EnemyType.Raider)
                count++;
        }
        return count;
    }

    // ---- Spawning ----

    private void SpawnBoss(List<Enemy> enemies)
    {
        var boss = new Enemy(EnemyType.Guardian, Vector2.Zero, _random);
        boss.Position = new Vector2((GameConfig.ScreenWidth - boss.Width) / 2f, -boss.Height - 4);
        enemies.Add(boss);
        SetPhase(WavePhase.Boss);
    }

    private void SpawnAsteroid(List<Enemy> enemies)
    {
        var asteroid = new Enemy(EnemyType.Asteroid, Vector2.Zero, _random);
        float x = 60f + (float)_random.NextDouble() * (GameConfig.ScreenWidth - 120f - asteroid.Width);
        asteroid.Position = new Vector2(x, -asteroid.Height - 4);
        enemies.Add(asteroid);
    }

    private void SpawnFormation(List<Enemy> enemies)
    {
        double roll = _random.NextDouble();

        // Later waves use denser formations
        if (CurrentWave == 1)
        {
            if (roll < 0.7) SpawnSingle(enemies); else SpawnPair(enemies);
        }
        else if (CurrentWave == 2)
        {
            if (roll < 0.55) SpawnSingle(enemies); else SpawnPair(enemies);
        }
        else
        {
            if (roll < 0.30) SpawnSingle(enemies);
            else if (roll < 0.65) SpawnPair(enemies);
            else SpawnVFormation(enemies);
        }
    }

    private EnemyType RandomType()
    {
        return _random.NextDouble() < RaiderChance[CurrentWave - 1] ? EnemyType.Raider : EnemyType.Scout;
    }

    private void SpawnSingle(List<Enemy> enemies)
    {
        float x = SpawnMargin + (float)_random.NextDouble() * (GameConfig.ScreenWidth - 2 * SpawnMargin - 60);
        AddEnemy(enemies, RandomType(), x, 0);
    }

    private void SpawnPair(List<Enemy> enemies)
    {
        float left = SpawnMargin + (float)_random.NextDouble() * 680f;
        float right = Math.Min(left + 260f + (float)_random.NextDouble() * 180f, GameConfig.ScreenWidth - 100f);
        AddEnemy(enemies, RandomType(), left, 0);
        AddEnemy(enemies, RandomType(), right, 0);
    }

    // Three ships in a "V" pointing down
    private void SpawnVFormation(List<Enemy> enemies)
    {
        float center = 220f + (float)_random.NextDouble() * (GameConfig.ScreenWidth - 440f - 60f);
        AddEnemy(enemies, RandomType(), center - 130f, -60);
        AddEnemy(enemies, RandomType(), center, 0);
        AddEnemy(enemies, RandomType(), center + 130f, -60);
    }

    // yOffset moves the enemy further above the screen so formations arrive staggered
    private void AddEnemy(List<Enemy> enemies, EnemyType type, float x, float yOffset)
    {
        var enemy = new Enemy(type, new Vector2(x, 0), _random);
        enemy.Position.Y = -enemy.Height - 4 + yOffset;
        enemies.Add(enemy);
    }
}
