using System.Numerics;
using Shouldly;
using Xunit;

namespace SlimeChristmas.Tests;

public class WorldTests
{
    // A third of the way down, where everything far away ends up.
    private static readonly Vector2 VanishingPoint = new(0.5f, 1f / 3f);

    [Theory]
    [InlineData(260f)]
    [InlineData(-2400f)]
    public void PointOnPlane_VanishingPoint_IsStraightAheadOfTheCameraAtAnyDepth(float z) =>
        Vector3.Distance(World.PointOnPlane(VanishingPoint, z), new Vector3(0f, 120f, z)).ShouldBe(0f, tolerance: 0.01f);

    [Fact]
    public void PointOnPlane_AwayFromVanishingPoint_GrowsWithDistanceFromTheCamera()
    {
        // At Z -650 the camera is twice as far away as at Z 0, so a screen unit covers two world units.
        var point = World.PointOnPlane(new Vector2(0.75f, 5f / 6f), -650f);

        point.X.ShouldBe(640f, tolerance: 0.01f);
        point.Y.ShouldBe(120f - 720f, tolerance: 0.01f);
    }

    [Fact]
    public void ToScreen_PointOnPlane_IsTheSameScreenPosition()
    {
        var screen = World.ToScreen(World.PointOnPlane(new Vector2(0.2f, 0.7f), 260f));

        screen.X.ShouldBe(0.2f * 1280f, tolerance: 0.01f);
        screen.Y.ShouldBe(0.7f * 720f, tolerance: 0.01f);
    }
}
