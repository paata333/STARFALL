using Microsoft.Xna.Framework;

namespace Starfall;

// Small helper for rectangle (AABB) collision checks
public static class CollisionHelper
{
    // True when the two rectangles overlap
    public static bool Intersects(Rectangle a, Rectangle b)
    {
        return a.Intersects(b);
    }

    // Returns a copy of the rectangle made smaller by 'amount' pixels on every side.
    // Hitboxes slightly smaller than the sprite feel fairer to the player.
    public static Rectangle Shrink(Rectangle rect, int amount)
    {
        rect.Inflate(-amount, -amount);
        return rect;
    }
}
