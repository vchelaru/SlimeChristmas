using System.Numerics;
using FlatRedBall2.Collision;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>Placeholder art building blocks.</summary>
public static class ShapeHelper
{
    public static Circle Circle(float x, float y, float radius, Color color, float z = 0f) =>
        new() { X = x, Y = y, Z = z, Radius = radius, Color = color, IsFilled = true, IsVisible = true };

    public static AARect Rect(float x, float y, float width, float height, Color color, float z = 0f) =>
        new() { X = x, Y = y, Z = z, Width = width, Height = height, Color = color, IsFilled = true, IsVisible = true };

    public static Polygon Polygon(IEnumerable<Vector2> points, Color color, float z = 0f)
    {
        var polygon = FlatRedBall2.Collision.Polygon.FromPoints(points);
        polygon.Z = z;
        polygon.Color = color;
        polygon.IsFilled = true;
        polygon.IsVisible = true;
        return polygon;
    }

    public static Polygon Ellipse(float x, float y, float radiusX, float radiusY, Color color, float z = 0f)
    {
        var ellipse = Polygon(EllipsePoints(radiusX, radiusY), color, z);
        ellipse.X = x;
        ellipse.Y = y;
        return ellipse;
    }

    public static IEnumerable<Vector2> EllipsePoints(float radiusX, float radiusY)
    {
        const int Count = 36;
        for (int i = 0; i < Count; i++)
        {
            var (sin, cos) = MathF.SinCos(MathF.Tau * i / Count);
            yield return new Vector2(cos * radiusX, sin * radiusY);
        }
    }

    /// <summary>How flat a circle on the ground looks from the camera at depth <paramref name="z"/>.</summary>
    public static float GroundFlattening(float z) => -World.GroundY / (World.PerspectiveDistance - z);
}
