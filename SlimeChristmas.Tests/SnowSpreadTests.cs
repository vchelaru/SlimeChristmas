using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class SnowSpreadTests
{
    private static readonly Vector2 Min = new(-85f, -114f);
    private static readonly Vector2 Max = new(85f, -24f);

    [Fact]
    public void ChooseSpot_SameHitNineTimes_SpreadsOverTheBody()
    {
        var hit = new Vector2(10f, -60f);
        var spots = new List<Vector2>();
        for (int i = 0; i < 9; i++) spots.Add(SnowSpread.ChooseSpot(hit, spots, Min, Max));

        spots[0].ShouldBe(hit);
        spots.ShouldAllBe(spot => spot == Vector2.Clamp(spot, Min, Max));
        foreach (var spot in spots)
            spots.Where(other => other != spot).Min(other => Vector2.Distance(spot, other)).ShouldBeGreaterThan(25f);
        (spots.Max(spot => spot.X) - spots.Min(spot => spot.X)).ShouldBeGreaterThan(120f);
    }
}
