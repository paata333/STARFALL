using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// Scrolling space background: slow nebula clouds plus three layers of stars.
// Slower layers look further away (parallax), which gives the screen depth.
public class Starfield
{
    private class Star
    {
        public float X, Y, Speed, Phase, TwinkleSpeed;
        public int Size;
        public Color Color;
    }

    private readonly Star[] _stars;
    private float _time;
    private float _nebulaScroll;

    public Starfield(Random random)
    {
        _stars = new Star[110];

        for (int i = 0; i < _stars.Length; i++)
        {
            var star = new Star();
            star.X = (float)random.NextDouble() * GameConfig.ScreenWidth;
            star.Y = (float)random.NextDouble() * GameConfig.ScreenHeight;
            star.Phase = (float)random.NextDouble() * MathHelper.TwoPi;
            star.TwinkleSpeed = 1.5f + (float)random.NextDouble() * 2.5f;

            if (i < 65)            // far layer: tiny, slow, dim
            {
                star.Speed = 14f + (float)random.NextDouble() * 8f;
                star.Size = 1;
                star.Color = new Color(120, 140, 200);
            }
            else if (i < 100)      // middle layer
            {
                star.Speed = 40f + (float)random.NextDouble() * 15f;
                star.Size = 2;
                star.Color = new Color(180, 200, 255);
            }
            else                   // near layer: bigger and fast
            {
                star.Speed = 95f + (float)random.NextDouble() * 35f;
                star.Size = 3;
                star.Color = i % 2 == 0 ? new Color(200, 245, 255) : Color.White;
            }

            _stars[i] = star;
        }
    }

    public void Update(float dt)
    {
        _time += dt;
        _nebulaScroll = (_nebulaScroll + 10f * dt) % GameConfig.ScreenHeight;

        foreach (Star star in _stars)
        {
            star.Y += star.Speed * dt;
            if (star.Y > GameConfig.ScreenHeight)
                star.Y -= GameConfig.ScreenHeight + 4;
        }
    }

    // Nebula clouds: must be drawn in a batch with smooth (linear) filtering
    public void DrawNebula(SpriteBatch sb)
    {
        int w = GameConfig.ScreenWidth;
        int h = GameConfig.ScreenHeight;
        int y = (int)_nebulaScroll;

        // The texture wraps vertically, so two copies stacked fill the screen while it scrolls
        sb.Draw(Sprites.Nebula, new Rectangle(0, y, w, h), Color.White * 0.9f);
        sb.Draw(Sprites.Nebula, new Rectangle(0, y - h, w, h), Color.White * 0.9f);
    }

    public void DrawStars(SpriteBatch sb, Texture2D pixel)
    {
        foreach (Star star in _stars)
        {
            // gentle twinkling
            float twinkle = 0.65f + 0.35f * MathF.Sin(_time * star.TwinkleSpeed + star.Phase);
            sb.Draw(pixel, new Rectangle((int)star.X, (int)star.Y, star.Size, star.Size), star.Color * twinkle);
        }
    }
}
