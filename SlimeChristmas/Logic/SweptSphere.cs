using System.Numerics;

namespace SlimeChristmas.Logic;

public static class SweptSphere
{
    /// <summary>
    /// Whether two spheres that each moved in a straight line during a frame touched at any moment of it.
    /// </summary>
    /// <param name="combinedRadius">The sum of both radii.</param>
    /// <param name="time">When they first touched, from 0 (frame start) to 1 (frame end).</param>
    public static bool Touches(Vector3 fromA, Vector3 toA, Vector3 fromB, Vector3 toB, float combinedRadius, out float time)
    {
        // Seen from B, A moves along one segment and B stands still at the origin.
        var start = fromA - fromB;
        var move = (toA - toB) - start;

        time = 0f;
        float c = start.LengthSquared() - combinedRadius * combinedRadius;
        if (c <= 0f) return true;

        float a = move.LengthSquared();
        float b = Vector3.Dot(start, move);
        float discriminant = b * b - a * c;
        if (b >= 0f || discriminant < 0f) return false;

        time = (-b - MathF.Sqrt(discriminant)) / a;
        return time <= 1f;
    }
}
