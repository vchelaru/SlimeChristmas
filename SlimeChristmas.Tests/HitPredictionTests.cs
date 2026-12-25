using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class HitPredictionTests
{
    private static readonly Trajectory Throw = new(new Vector3(0f, 28f, 520f), new Vector3(60f, 100f, 260f), speed: 2600f, gravity: 2100f, World.GroundY);

    [Theory]
    [InlineData(0f, true)]
    [InlineData(62f, true)]
    [InlineData(66f, false)]
    public void WillHit_TargetBesideTheArc_OnlyWithinTheRadius(float sideways, bool expected)
    {
        var target = Throw.PositionAt(Throw.LandTime * 0.7f) + new Vector3(sideways, 0f, 0f);

        HitPrediction.WillHit(Throw, _ => target, 63f, out _).ShouldBe(expected);
    }

    [Fact]
    public void WillHit_TargetHops_JudgesWhereItWillBe()
    {
        float meet = Throw.LandTime * 0.7f;
        var meeting = Throw.PositionAt(meet);
        var velocity = new Vector3(900f, 0f, 0f);

        // One is on the arc now and leaves. The other arrives together with the ball.
        HitPrediction.WillHit(Throw, seconds => meeting + velocity * seconds, 63f, out _).ShouldBeFalse();
        HitPrediction.WillHit(Throw, seconds => meeting + velocity * (seconds - meet), 63f, out float hitTime).ShouldBeTrue();
        hitTime.ShouldBeInRange(0f, meet);
        Vector3.Distance(Throw.PositionAt(hitTime), meeting + velocity * (hitTime - meet)).ShouldBe(63f, tolerance: 2f);
    }
}
