using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Starfall;

// A tiny built-in 5x7 bitmap font, so text needs no font files or content pipeline.
// Every pixel of a letter is drawn as a small rectangle, scaled by 'scale'.
// Supports A-Z, 0-9 and common punctuation (lower case is shown as upper case).
public static class PixelFont
{
    public const int GlyphWidth = 5;
    public const int GlyphHeight = 7;
    private const int Spacing = 1; // blank column between letters

    private static readonly Dictionary<char, string[]> Glyphs = new Dictionary<char, string[]>();

    static PixelFont()
    {
        Add('A', ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
        Add('B', "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####.");
        Add('C', ".###.", "#...#", "#....", "#....", "#....", "#...#", ".###.");
        Add('D', "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####.");
        Add('E', "#####", "#....", "#....", "####.", "#....", "#....", "#####");
        Add('F', "#####", "#....", "#....", "####.", "#....", "#....", "#....");
        Add('G', ".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".###.");
        Add('H', "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
        Add('I', ".###.", "..#..", "..#..", "..#..", "..#..", "..#..", ".###.");
        Add('J', "..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##..");
        Add('K', "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#");
        Add('L', "#....", "#....", "#....", "#....", "#....", "#....", "#####");
        Add('M', "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#");
        Add('N', "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#");
        Add('O', ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
        Add('P', "####.", "#...#", "#...#", "####.", "#....", "#....", "#....");
        Add('Q', ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#");
        Add('R', "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#");
        Add('S', ".####", "#....", "#....", ".###.", "....#", "....#", "####.");
        Add('T', "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#..");
        Add('U', "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
        Add('V', "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#..");
        Add('W', "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#");
        Add('X', "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#");
        Add('Y', "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#..");
        Add('Z', "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####");
        Add('0', ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###.");
        Add('1', "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###.");
        Add('2', ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####");
        Add('3', ".###.", "#...#", "....#", "..##.", "....#", "#...#", ".###.");
        Add('4', "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#.");
        Add('5', "#####", "#....", "####.", "....#", "....#", "#...#", ".###.");
        Add('6', "..##.", ".#...", "#....", "####.", "#...#", "#...#", ".###.");
        Add('7', "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#...");
        Add('8', ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###.");
        Add('9', ".###.", "#...#", "#...#", ".####", "....#", "...#.", ".##..");
        Add('.', ".....", ".....", ".....", ".....", ".....", ".##..", ".##..");
        Add(',', ".....", ".....", ".....", ".....", ".##..", "..#..", ".#...");
        Add('!', "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#..");
        Add('?', ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#..");
        Add('\'', "..#..", "..#..", ".#...", ".....", ".....", ".....", ".....");
        Add('"', ".#.#.", ".#.#.", ".....", ".....", ".....", ".....", ".....");
        Add('-', ".....", ".....", ".....", ".###.", ".....", ".....", ".....");
        Add('+', ".....", "..#..", "..#..", "#####", "..#..", "..#..", ".....");
        Add('/', "....#", "....#", "...#.", "..#..", ".#...", "#....", "#....");
        Add(':', ".....", "..#..", ".....", ".....", ".....", "..#..", ".....");
        Add('(', "...#.", "..#..", ".#...", ".#...", ".#...", "..#..", "...#.");
        Add(')', ".#...", "..#..", "...#.", "...#.", "...#.", "..#..", ".#...");
        Add('>', "#....", ".#...", "..#..", "...#.", "..#..", ".#...", "#....");
        Add('<', "....#", "...#.", "..#..", ".#...", "..#..", "...#.", "....#");
        Add('=', ".....", ".....", "#####", ".....", "#####", ".....", ".....");
        Add('%', "##..#", "##..#", "...#.", "..#..", ".#...", "#..##", "#..##");
        Add('*', ".....", "#.#.#", ".###.", "#####", ".###.", "#.#.#", ".....");
        Add('_', ".....", ".....", ".....", ".....", ".....", ".....", "#####");
        Add(' ', ".....", ".....", ".....", ".....", ".....", ".....", ".....");
    }

    private static void Add(char c, params string[] rows)
    {
        Glyphs[c] = rows;
    }

    private static string[] GetGlyph(char c)
    {
        c = char.ToUpperInvariant(c);
        return Glyphs.ContainsKey(c) ? Glyphs[c] : Glyphs['?'];
    }

    // Width in pixels of a text at the given scale
    public static int Measure(string text, int scale)
    {
        if (string.IsNullOrEmpty(text))
            return 0;
        return text.Length * (GlyphWidth + Spacing) * scale - Spacing * scale;
    }

    public static int LineHeight(int scale)
    {
        return GlyphHeight * scale;
    }

    public static void Draw(SpriteBatch sb, Texture2D pixel, string text, int x, int y, int scale, Color color)
    {
        int cursorX = x;
        foreach (char c in text)
        {
            string[] glyph = GetGlyph(c);
            for (int row = 0; row < GlyphHeight; row++)
            {
                int col = 0;
                while (col < GlyphWidth)
                {
                    if (glyph[row][col] != '#')
                    {
                        col++;
                        continue;
                    }

                    // Join neighbouring pixels of one row into a single rectangle
                    int start = col;
                    while (col < GlyphWidth && glyph[row][col] == '#')
                        col++;

                    sb.Draw(pixel, new Rectangle(cursorX + start * scale, y + row * scale, (col - start) * scale, scale), color);
                }
            }
            cursorX += (GlyphWidth + Spacing) * scale;
        }
    }

    // Text with a dark drop shadow: stays readable on bright backgrounds
    // opacity (0..1) fades both the text and its shadow
    public static void DrawShadow(SpriteBatch sb, Texture2D pixel, string text, int x, int y, int scale, Color color, float opacity = 1f)
    {
        Draw(sb, pixel, text, x + scale, y + scale, scale, Color.Black * (0.75f * opacity));
        Draw(sb, pixel, text, x, y, scale, color * opacity);
    }

    public static void DrawCentered(SpriteBatch sb, Texture2D pixel, string text, int centerX, int y, int scale, Color color, float opacity = 1f)
    {
        DrawShadow(sb, pixel, text, centerX - Measure(text, scale) / 2, y, scale, color, opacity);
    }

    public static void DrawRight(SpriteBatch sb, Texture2D pixel, string text, int rightX, int y, int scale, Color color, float opacity = 1f)
    {
        DrawShadow(sb, pixel, text, rightX - Measure(text, scale), y, scale, color, opacity);
    }

    // Splits a long text into lines that fit into maxWidth pixels
    public static List<string> Wrap(string text, int maxWidth, int scale)
    {
        var lines = new List<string>();
        var line = new StringBuilder();

        foreach (string word in text.Split(' '))
        {
            string candidate = line.Length == 0 ? word : line + " " + word;
            if (Measure(candidate, scale) > maxWidth && line.Length > 0)
            {
                lines.Add(line.ToString());
                line.Clear();
                line.Append(word);
            }
            else
            {
                line.Clear();
                line.Append(candidate);
            }
        }

        if (line.Length > 0)
            lines.Add(line.ToString());

        return lines;
    }
}
