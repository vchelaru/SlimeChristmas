using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class SweptSphereTests
{
    [Fact]
    public void Touches_BallJumpsPastSlimeInOneFrame_ReturnsTrueAtFirstContact()
    {
        var slime = new Vector3(0f, 0f, -100f);

        // Neither end of the 200 unit move is within 20 of the slime.
        SweptSphere.Touches(Vector3.Zero, new Vector3(0f, 0f, -200f), slime, slime, 20f, out float time).ShouldBeTrue();

        time.ShouldBe(0.4f, tolerance: 0.001f);
    }

    [Fact]
    public void Touches_SamePlaceAtDifferentMoments_ReturnsFalse()
    {
        // Both cross the origin, but the slime has left it by the time the ball arrives.
        SweptSphere.Touches(
            new Vector3(0f, 0f, 100f), Vector3.Zero,
            Vector3.Zero, new Vector3(100f, 0f, 0f), 20f, out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData(30f, 0f, -200f)]  // passes 30 to the side
    [InlineData(0f, 0f, -70f)]    // stops 30 short
    public void Touches_ClosestApproachOutsideRadius_ReturnsFalse(float x, float y, float endZ)
    {
        var slime = new Vector3(0f, 0f, -100f);

        SweptSphere.Touches(new Vector3(x, y, 0f), new Vector3(x, y, endZ), slime, slime, 20f, out _).ShouldBeFalse();
    }
}
