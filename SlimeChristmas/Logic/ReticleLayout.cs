using System.Numerics;

namespace SlimeChristmas.Logic;

public static class ReticleLayout
{
    /// <summary>
    /// The radius at which a reticle doesn't touch the ones already placed: smaller than wanted if it has to
    /// be, or 0, which means leaving it out, when even <paramref name="minRadius"/> is too big.
    /// </summary>
    public static float FitRadius(Vector2 center, float wantedRadius, float minRadius, ReadOnlySpan<(Vector2 Center, float Radius)> placed)
    {
        float radius = wantedRadius;
        foreach (var (otherCenter, otherRadius) in placed)
        {
            if (otherRadius > 0f) radius = MathF.Min(radius, Vector2.Distance(center, otherCenter) - otherRadius);
        }
        return radius >= minRadius ? radius : 0f;
    }
}
