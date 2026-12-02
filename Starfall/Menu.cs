using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starfall;

// A vertical list of buttons controlled with W/S, arrows, Enter or the mouse.
// The menu only reports which item was chosen; the game decides what happens.
public class Menu
{
    private readonly string[] _items;
    private Rectangle[] _rects;

    public int Selected { get; private set; }

    public Menu(params string[] items)
    {
        _items = items;
        _rects = new Rectangle[items.Length];
    }

    public void Reset()
    {
        Selected = 0;
    }

    // Computes the button rectangles (needed for mouse hit-testing and drawing)
    public void Layout(int centerX, int topY, int itemWidth = 380, int itemHeight = 54, int gap = 14)
    {
        for (int i = 0; i < _items.Length; i++)
            _rects[i] = new Rectangle(centerX - itemWidth / 2, topY + i * (itemHeight + gap), itemWidth, itemHeight);
    }

    // Returns the index of the chosen item, or -1 when nothing was chosen this frame
    public int Update(KeyboardState keys, KeyboardState prevKeys, MouseState mouse, MouseState prevMouse)
    {
        int count = _items.Length;

        bool up = Pressed(keys, prevKeys, Keys.Up) || Pressed(keys, prevKeys, Keys.W);
        bool down = Pressed(keys, prevKeys, Keys.Down) || Pressed(keys, prevKeys, Keys.S);

        if (up)
            Selected = (Selected + count - 1) % count;
        if (down)
            Selected = (Selected + 1) % count;

        // Mouse hover only selects when the mouse actually moved
        bool mouseMoved = mouse.X != prevMouse.X || mouse.Y != prevMouse.Y;
        Point mousePoint = new Point(mouse.X, mouse.Y);
        for (int i = 0; i < count; i++)
        {
            if (mouseMoved && _rects[i].Contains(mousePoint))
                Selected = i;
        }

        // Left click on a button
        bool clicked = mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton == ButtonState.Released;
        if (clicked)
        {
            for (int i = 0; i < count; i++)
            {
                if (_rects[i].Contains(mousePoint))
                {
                    Selected = i;
                    return i;
                }
            }
        }

        if (Pressed(keys, prevKeys, Keys.Enter))
            return Selected;

        return -1;
    }

    private static bool Pressed(KeyboardState keys, KeyboardState prevKeys, Keys key)
    {
        return keys.IsKeyDown(key) && prevKeys.IsKeyUp(key);
    }

    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            Rectangle r = _rects[i];
            bool selected = i == Selected;

            // Selected button: brighter fill, thick border AND arrow markers (not colour only)
            sb.Draw(pixel, r, selected ? UiStyle.Cyan * 0.22f : UiStyle.Panel * 0.8f);
            UiStyle.DrawBorder(sb, pixel, r, selected ? 3 : 2, selected ? UiStyle.Cyan : UiStyle.CyanDim * 0.8f);

            int textY = r.Y + (r.Height - PixelFont.LineHeight(3)) / 2;
            Color textColor = selected ? Color.White : UiStyle.TextDim;
            PixelFont.DrawCentered(sb, pixel, _items[i], r.X + r.Width / 2, textY, 3, textColor);

            if (selected)
            {
                PixelFont.Draw(sb, pixel, ">", r.X + 16, textY, 3, UiStyle.Cyan);
                PixelFont.Draw(sb, pixel, "<", r.Right - 16 - PixelFont.Measure("<", 3), textY, 3, UiStyle.Cyan);
            }
        }
    }
}
