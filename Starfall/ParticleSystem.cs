using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// Short-lived visual effects: explosions, sparks and shockwave rings.
// They never affect gameplay; they only make hits and kills easier to read.
public class ParticleSystem
{
    private class Particle
    {
        public Vector2 Position, Velocity;
        public float Life, MaxLife, Size;
        public Color Color;
        public bool Glowing;   // also draws a soft light around the particle
    }

    private class Shockwave
    {
        public Vector2 Center;
        public float Age, Duration, MaxSize;
        public Color Color;
    }

    private readonly List<Particle> _particles = new List<Particle>();
    private readonly List<Shockwave> _rings = new List<Shockwave>();
    private readonly Random _random;

    public ParticleSystem(Random random)
    {
        _random = random;
    }

    public void Clear()
    {
        _particles.Clear();
        _rings.Clear();
    }

    private float Range(float min, float max)
    {
        return min + (float)_random.NextDouble() * (max - min);
    }

    // size: 1 = small ship, 2 = player death, 3 = boss
    public void Explode(Vector2 center, int size)
    {
        int count = 8 + size * 9;

        for (int i = 0; i < count; i++)
        {
            float angle = Range(0f, MathHelper.TwoPi);
            float speed = Range(50f, 150f + 70f * size);

            var p = new Particle();
            p.Position = center;
            p.Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed;
            p.MaxLife = p.Life = Range(0.35f, 0.55f + 0.12f * size);
            p.Size = Range(3f, 4f + size * 1.5f);
            p.Glowing = i % 2 == 0;

            double roll = _random.NextDouble();
            p.Color = roll < 0.35 ? new Color(255, 215, 110)
                    : roll < 0.75 ? new Color(255, 140, 50)
                    : roll < 0.92 ? new Color(255, 70, 50)
                    : Color.White;

            _particles.Add(p);
        }

        // bright flash + expanding shockwave
        _rings.Add(new Shockwave { Center = center, Age = 0f, Duration = 0.18f + 0.05f * size, MaxSize = 50f * size + 25f, Color = new Color(255, 230, 170) });
        _rings.Add(new Shockwave { Center = center, Age = 0f, Duration = 0.4f + 0.08f * size, MaxSize = 90f * size + 40f, Color = new Color(255, 140, 60) });
    }

    // A few quick sparks where a bullet hits
    public void Sparks(Vector2 center, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = Range(0f, MathHelper.TwoPi);
            var p = new Particle();
            p.Position = center;
            p.Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * Range(60f, 190f);
            p.MaxLife = p.Life = Range(0.15f, 0.3f);
            p.Size = Range(2f, 3.5f);
            p.Color = color;
            p.Glowing = true;
            _particles.Add(p);
        }
    }

    // A ring that expands and fades (shield hit, pickup)
    public void RingBurst(Vector2 center, Color color, float maxSize)
    {
        _rings.Add(new Shockwave { Center = center, Age = 0f, Duration = 0.35f, MaxSize = maxSize, Color = color });
    }

    public void Update(float dt)
    {
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            Particle p = _particles[i];
            p.Life -= dt;
            p.Position += p.Velocity * dt;
            p.Velocity *= 1f - 2.2f * dt;   // slow down like drag in thin air

            if (p.Life <= 0f)
                _particles.RemoveAt(i);
        }

        for (int i = _rings.Count - 1; i >= 0; i--)
        {
            _rings[i].Age += dt;
            if (_rings[i].Age >= _rings[i].Duration)
                _rings.RemoveAt(i);
        }
    }

    // Solid little squares (drawn in the pixel-art batch)
    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        foreach (Particle p in _particles)
        {
            float fade = MathHelper.Clamp(p.Life / p.MaxLife, 0f, 1f);
            int size = Math.Max(1, (int)(p.Size * (0.4f + 0.6f * fade)));
            sb.Draw(pixel, new Rectangle((int)(p.Position.X - size / 2f), (int)(p.Position.Y - size / 2f), size, size), p.Color * fade);
        }
    }

    // Soft light (drawn in the glow batch)
    public void DrawGlow(SpriteBatch sb)
    {
        foreach (Particle p in _particles)
        {
            if (!p.Glowing)
                continue;

            float fade = MathHelper.Clamp(p.Life / p.MaxLife, 0f, 1f);
            int size = (int)(p.Size * 6f);
            sb.Draw(Sprites.Glow, new Rectangle((int)(p.Position.X - size / 2f), (int)(p.Position.Y - size / 2f), size, size), p.Color * (0.6f * fade));
        }

        foreach (Shockwave ring in _rings)
        {
            float t = ring.Age / ring.Duration;
            int size = (int)(ring.MaxSize * (0.25f + 0.75f * t));
            Rectangle r = new Rectangle((int)(ring.Center.X - size / 2f), (int)(ring.Center.Y - size / 2f), size, size);

            // bright flash at the start (glow), expanding ring after that
            sb.Draw(Sprites.Ring, r, ring.Color * (1f - t));
            if (t < 0.5f)
                sb.Draw(Sprites.Glow, r, ring.Color * (0.9f * (1f - t * 2f)));
        }
    }
}
