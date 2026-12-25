using System.Numerics;

namespace SlimeChristmas.Logic;

/// <summary>Finds room for each snowball that sticks, so that many hits cover a slime instead of piling up in one place.</summary>
public static class SnowSpread
{
    // Closer together than this, one splat mostly hides the other. In art units, in which a splat is 72 wide.
    private const float Spacing = 48f;

    /// <param name="hit">Where the snowball hit.</param>
    /// <param name="min">Top left of the area that snow can stick to.</param>
    /// <param name="max">Bottom right of it.</param>
    public static Vector2 ChooseSpot(Vector2 hit, IEnumerable<Vector2> taken, Vector2 min, Vector2 max)
    {
        hit = Vector2.Clamp(hit, min, max);
        var best = hit;
        float bestScore = float.MinValue;
        for (int ring = 0; ring <= 4; ring++)
        {
            for (int i = 0; i < 12; i++)
            {
                var (sin, cos) = MathF.SinCos(i * MathF.Tau / 12f);
                var spot = Vector2.Clamp(hit + ring * 32f * new Vector2(cos, sin), min, max);
                float room = taken.Select(other => Vector2.Distance(other, spot)).Append(Spacing).Min();
                // Near the hit when there is room there.
                float score = room - 0.1f * Vector2.Distance(hit, spot);
                if (score > bestScore) (best, bestScore) = (spot, score);
            }
        }
        return best;
    }
}
