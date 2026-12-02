using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// All artwork is created in code at start-up: small pixel-art maps are turned into
// textures, and soft glow/ring/nebula textures are generated with simple maths.
// No image files are needed, so the art is original and has no licence issues.
public static class Sprites
{
    public static Texture2D Player;
    public static Texture2D Scout, Raider, Guardian, Asteroid;

    // Pure white copies of the sprites, drawn on top for the "hit flash"
    public static Texture2D ScoutWhite, RaiderWhite, GuardianWhite, AsteroidWhite;

    public static Texture2D Glow;    // soft round light
    public static Texture2D Ring;    // thin glowing ring (shield, shockwaves)
    public static Texture2D Nebula;  // soft purple/blue clouds for the background

    // ------------------------------------------------------------------
    //  Pixel-art maps. Each letter is a palette colour, '.' is transparent.
    //  Symmetrical ships only store their LEFT half; it is mirrored automatically.
    //  Player faces up; enemies face down.
    // ------------------------------------------------------------------

    private static readonly string[] PlayerHalf =
    {
        ".......o",
        "......oc",
        "......oC",
        ".....ocC",
        ".....ocw",
        ".....ocw",
        "....occw",
        "....ocbc",
        ".o..ocbc",
        ".oo.ocbb",
        "oco.ocbb",
        "ocoocbbd",
        "ocbcbbbd",
        "ocbbbbdd",
        "odbbbddo",
        "odddbdoo",
        ".ooodpoo",
        "....oroo"
    };

    private static readonly Dictionary<char, Color> PlayerPalette = new Dictionary<char, Color> { { 'o', new Color(10, 20, 56) }, { 'c', new Color(0, 214, 255) }, { 'C', new Color(160, 248, 255) }, { 'b', new Color(0, 128, 205) }, { 'd', new Color(0, 70, 140) }, { 'w', new Color(235, 250, 255) }, { 'p', new Color(160, 100, 255) }, { 'r', new Color(255, 160, 60) } };

    private static readonly string[] ScoutHalf =
    {
        ".oooooo",
        "oRrrrrr",
        "orrdrrr",
        "orddrrr",
        ".odrrry",
        ".odrrry",
        "..odrrr",
        "..ooRrr",
        "...odrr",
        "....odr",
        ".....oy",
        "......o"
    };

    private static readonly Dictionary<char, Color> ScoutPalette = new Dictionary<char, Color> { { 'o', new Color(52, 10, 24) }, { 'r', new Color(232, 64, 64) }, { 'R', new Color(255, 130, 110) }, { 'd', new Color(150, 30, 56) }, { 'y', new Color(255, 214, 90) } };

    private static readonly string[] RaiderHalf =
    {
        "....ooooo",
        "..ooMmmmm",
        ".oMmmmddm",
        "oppmmmddm",
        "opppmmmmm",
        "opdpoMyyy",
        "opdpoMyyy",
        "opdpomddm",
        "odkpoommm",
        "okkpo.omm",
        "okrpo..om",
        "okr.o...o",
        ".or......",
        "..o......"
    };

    private static readonly Dictionary<char, Color> RaiderPalette = new Dictionary<char, Color> { { 'o', new Color(44, 10, 54) }, { 'm', new Color(212, 62, 150) }, { 'M', new Color(255, 136, 206) }, { 'p', new Color(122, 52, 174) }, { 'd', new Color(84, 30, 124) }, { 'y', new Color(255, 222, 120) }, { 'k', new Color(104, 104, 136) }, { 'r', new Color(255, 84, 84) } };

    private static readonly string[] GuardianHalf =
    {
        "...oooooooooooo",
        "..oPPPPPPPPPPPP",
        ".oPppppppppppdd",
        "oPppkkkkkkkkpdd",
        "oPpkKKKKKKKKkpd",
        "oPpkKkkkkkkkkpd",
        "oppkKkddddddkpd",
        "oppkKkdmmmmmmpd",
        "opdkkkdmmmmmmpd",
        "oodkddmmMMMMmdd",
        ".ooodmmMrrrrMmd",
        "..oopmMrywwyrMm",
        "..oopmMrywwyrMm",
        "...oopmMrrrrMmd",
        "...oopmmMMMMmdd",
        "....ooppmmmmpdd",
        "....ooopppppddd",
        ".....ooodddddko",
        "......oookkkkko",
        ".......oookkko.",
        "........oookko.",
        ".........ooooo."
    };

    private static readonly Dictionary<char, Color> GuardianPalette = new Dictionary<char, Color> { { 'o', new Color(30, 10, 40) }, { 'p', new Color(122, 62, 186) }, { 'P', new Color(176, 116, 238) }, { 'd', new Color(70, 30, 112) }, { 'm', new Color(206, 62, 134) }, { 'M', new Color(255, 130, 190) }, { 'k', new Color(92, 92, 124) }, { 'K', new Color(150, 150, 184) }, { 'r', new Color(255, 84, 72) }, { 'y', new Color(255, 210, 96) }, { 'w', new Color(255, 250, 230) } };

    private static readonly string[] AsteroidMap =
    {
        "....oooooo......",
        "...oGGGGGgo.....",
        "..oGGGGGGGgoo...",
        ".oGGgGGGGGGGgo..",
        ".oGGGGGdGGGGGgo.",
        "oGGGGGGdGGGGGgo.",
        "oGgGGGGGGGGgGGgo",
        "oGGGGGGGGGGGGGgo",
        "oGGGgGGGGGdGGGgo",
        "oGGGGGGGGGGGGGgo",
        ".oGGGGGGgGGGGgo.",
        ".oGGdGGGGGGGGgo.",
        "..oGGGGGGGGGgo..",
        "...oGGGgGGGgoo..",
        "....ooGGGGgo....",
        "......oooooo...."
    };

    private static readonly Dictionary<char, Color> AsteroidPalette = new Dictionary<char, Color> { { 'o', new Color(26, 24, 38) }, { 'G', new Color(124, 116, 140) }, { 'g', new Color(86, 80, 104) }, { 'd', new Color(60, 56, 78) } };


    public static void Load(GraphicsDevice device)
    {
        Player = FromMap(device, Mirror(PlayerHalf), PlayerPalette, false);
        Scout = FromMap(device, Mirror(ScoutHalf), ScoutPalette, false);
        Raider = FromMap(device, Mirror(RaiderHalf), RaiderPalette, false);
        Guardian = FromMap(device, Mirror(GuardianHalf), GuardianPalette, false);
        Asteroid = FromMap(device, AsteroidMap, AsteroidPalette, false);

        ScoutWhite = FromMap(device, Mirror(ScoutHalf), ScoutPalette, true);
        RaiderWhite = FromMap(device, Mirror(RaiderHalf), RaiderPalette, true);
        GuardianWhite = FromMap(device, Mirror(GuardianHalf), GuardianPalette, true);
        AsteroidWhite = FromMap(device, AsteroidMap, AsteroidPalette, true);

        Glow = MakeGlow(device, 64);
        Ring = MakeRing(device, 96);
        Nebula = MakeNebula(device, 256, 144);
    }

    private static string[] Mirror(string[] half)
    {
        var rows = new string[half.Length];
        for (int i = 0; i < half.Length; i++)
        {
            char[] reversed = half[i].ToCharArray();
            Array.Reverse(reversed);
            rows[i] = half[i] + new string(reversed);
        }
        return rows;
    }

    private static Texture2D FromMap(GraphicsDevice device, string[] rows, Dictionary<char, Color> palette, bool whiteSilhouette)
    {
        int h = rows.Length;
        int w = rows[0].Length;
        var data = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                char c = rows[y][x];
                if (c == '.' || !palette.ContainsKey(c))
                    data[y * w + x] = Color.Transparent;
                else
                    data[y * w + x] = whiteSilhouette ? Color.White : palette[c];
            }
        }

        var texture = new Texture2D(device, w, h);
        texture.SetData(data);
        return texture;
    }

    // ------------------------------------------------------------------
    //  Light textures. They use alpha = 0 with bright colour values, which
    //  makes the normal blending ADD their light to whatever is behind them.
    // ------------------------------------------------------------------

    private static Texture2D MakeGlow(GraphicsDevice device, int size)
    {
        var data = new Color[size * size];
        float half = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - half) / half;
                float dy = (y + 0.5f - half) / half;
                float d = MathF.Sqrt(dx * dx + dy * dy);
                float f = Math.Max(0f, 1f - d);
                int v = (int)(255 * f * f);
                data[y * size + x] = new Color(v, v, v, 0);
            }
        }

        var texture = new Texture2D(device, size, size);
        texture.SetData(data);
        return texture;
    }

    private static Texture2D MakeRing(GraphicsDevice device, int size)
    {
        var data = new Color[size * size];
        float half = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - half) / half;
                float dy = (y + 0.5f - half) / half;
                float d = MathF.Sqrt(dx * dx + dy * dy);

                // thin bright ring near the edge + a faint inner haze
                float ring = MathF.Exp(-MathF.Pow((d - 0.86f) / 0.07f, 2f));
                float haze = d < 0.86f ? 0.10f * d * d : 0f;
                int v = (int)(255 * Math.Min(1f, ring + haze));
                data[y * size + x] = new Color(v, v, v, 0);
            }
        }

        var texture = new Texture2D(device, size, size);
        texture.SetData(data);
        return texture;
    }

    // ------------------------------------------------------------------
    //  Nebula: layered "value noise" that wraps around, so it can scroll forever.
    // ------------------------------------------------------------------

    private static Texture2D MakeNebula(GraphicsDevice device, int w, int h)
    {
        var random = new Random(2189); // fixed seed = same nebula every run
        float[][,] cloudLayers = new float[4][,];
        float[][,] tintLayers = new float[2][,];

        for (int k = 0; k < cloudLayers.Length; k++)
            cloudLayers[k] = RandomLattice(random, 4 << k, 3 << k);
        for (int k = 0; k < tintLayers.Length; k++)
            tintLayers[k] = RandomLattice(random, 3 << k, 2 << k);

        var data = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)w;
                float v = y / (float)h;

                float cloud = 0f;
                float amplitude = 0.55f;
                float total = 0f;
                for (int k = 0; k < cloudLayers.Length; k++)
                {
                    cloud += Sample(cloudLayers[k], u, v) * amplitude;
                    total += amplitude;
                    amplitude *= 0.5f;
                }
                cloud /= total;

                float tint = (Sample(tintLayers[0], u, v) + Sample(tintLayers[1], u, v) * 0.5f) / 1.5f;

                // keep only the brighter parts of the noise: soft clouds with dark gaps
                float intensity = MathF.Pow(Math.Clamp((cloud - 0.46f) * 2.6f, 0f, 1f), 1.5f) * 0.42f;

                // blend between purple and blue
                float r = 110 + (30 - 110) * tint;
                float g = 40 + (70 - 40) * tint;
                float b = 170 + (190 - 170) * tint;

                data[y * w + x] = new Color((int)(r * intensity), (int)(g * intensity), (int)(b * intensity), 0);
            }
        }

        var texture = new Texture2D(device, w, h);
        texture.SetData(data);
        return texture;
    }

    private static float[,] RandomLattice(Random random, int cellsX, int cellsY)
    {
        var lattice = new float[cellsX, cellsY];
        for (int x = 0; x < cellsX; x++)
            for (int y = 0; y < cellsY; y++)
                lattice[x, y] = (float)random.NextDouble();
        return lattice;
    }

    // Smooth interpolation between lattice values; wraps at the edges
    private static float Sample(float[,] lattice, float u, float v)
    {
        int cx = lattice.GetLength(0);
        int cy = lattice.GetLength(1);

        float fx = u * cx;
        float fy = v * cy;
        int x0 = (int)MathF.Floor(fx) % cx;
        int y0 = (int)MathF.Floor(fy) % cy;
        int x1 = (x0 + 1) % cx;
        int y1 = (y0 + 1) % cy;

        float tx = fx - MathF.Floor(fx);
        float ty = fy - MathF.Floor(fy);
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);

        float top = MathHelper.Lerp(lattice[x0, y0], lattice[x1, y0], tx);
        float bottom = MathHelper.Lerp(lattice[x0, y1], lattice[x1, y1], tx);
        return MathHelper.Lerp(top, bottom, ty);
    }
}
