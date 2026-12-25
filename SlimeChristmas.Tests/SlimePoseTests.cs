using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class SlimePoseTests
{
    private const float NotHit = 99f;

    [Fact]
    public void CountBites_GoesUpExactlyWhenTheMouthShuts()
    {
        SlimeFace FaceAt(int frame) => SlimePose.ChooseFace(SlimeState.Chewing, 0f, frame / 60f, NotHit);

        SlimePose.CountBites(0f).ShouldBe(1);
        for (int frame = 1; frame < 120; frame++)
        {
            bool hasBitten = SlimePose.CountBites(frame / 60f) > SlimePose.CountBites((frame - 1) / 60f);
            hasBitten.ShouldBe(FaceAt(frame) == SlimeFace.MouthShut && FaceAt(frame - 1) != SlimeFace.MouthShut, $"frame {frame}");
        }
    }

    [Fact]
    public void ChooseFace_Chewing_BitesOnLandingThenChewsThroughEveryMouth()
    {
        SlimePose.ChooseFace(SlimeState.Chewing, 0f, 0f, NotHit).ShouldBe(SlimeFace.MouthShut);

        var faces = Enumerable.Range(0, 8)
            .Select(i => SlimePose.ChooseFace(SlimeState.Chewing, 0f, (i + 0.5f) * SlimePose.ChewStepSeconds, NotHit));

        SlimeFace[] cycle = [SlimeFace.MouthShut, SlimeFace.MouthHalf, SlimeFace.MouthOpen, SlimeFace.MouthHalf];
        faces.ShouldBe(cycle.Concat(cycle));
    }

    [Theory]
    [InlineData(SlimeState.Hopping, 0.1f, SlimeFace.Hit)]
    [InlineData(SlimeState.Hopping, 0.8f, SlimeFace.Happy)]
    [InlineData(SlimeState.Defeated, 0.1f, SlimeFace.Dizzy)]
    public void ChooseFace_AfterHit_LooksHurtForAWhile(SlimeState state, float secondsSinceHit, SlimeFace expected) =>
        SlimePose.ChooseFace(state, 0f, 0f, secondsSinceHit).ShouldBe(expected);

    [Fact]
    public void GetGlance_Resting_LooksLeftBlinksLooksRight()
    {
        SlimePose.GetGlance(0f).ShouldBe(0f);
        SlimePose.GetGlance(0.25f).ShouldBe(-1f);
        SlimePose.ChooseFace(SlimeState.Resting, 0.25f, 0f, NotHit).ShouldBe(SlimeFace.Calm);
        SlimePose.ChooseFace(SlimeState.Resting, 0.4f, 0f, NotHit).ShouldBe(SlimeFace.Blink);
        SlimePose.GetGlance(0.6f).ShouldBe(1f);
        SlimePose.GetGlance(1f).ShouldBe(0f);
    }

    [Fact]
    public void GetArmAngle_AroundAHop_SwingsBackThenWavesInTheAir()
    {
        SlimePose.GetArmAngle(SlimeState.Resting, 0.9f, NotHit, 1f, side: 1).ShouldBeLessThan(-40f);

        var inTheAir = Enumerable.Range(0, 60).Select(i => SlimePose.GetArmAngle(SlimeState.Hopping, 0.5f, NotHit, i / 60f, side: 1)).ToList();
        inTheAir.Min().ShouldBeGreaterThan(0f);
        (inTheAir.Max() - inTheAir.Min()).ShouldBeGreaterThan(40f);
    }

    [Fact]
    public void GetArmAngle_JustHit_FlailsAboveAndBelow()
    {
        var angles = Enumerable.Range(0, 30).Select(i => SlimePose.GetArmAngle(SlimeState.KnockedBack, 0.5f, 0.1f, i / 60f, side: -1)).ToList();
        angles.Min().ShouldBeLessThan(-30f);
        angles.Max().ShouldBeGreaterThan(60f);
    }

    [Theory]
    [InlineData(-1200f, 0f, -54f)] // Falling lifts it.
    [InlineData(200f, 0f, 9f)]
    [InlineData(-9000f, 0f, -85f)]
    [InlineData(0f, 300f, 9f)] // Moving right leaves it behind on the left.
    public void GetSwing_CarriedAlong_TrailsBehindTheMotion(float riseSpeed, float sideSpeed, float expected) =>
        SlimePose.GetSwing(riseSpeed, sideSpeed).ShouldBe(expected, tolerance: 0.01f);

    [Fact]
    public void GetTargetStretch_Leaving_GulpsTallThenFat()
    {
        SlimePose.GetTargetStretch(SlimeState.Leaving, 0.1f, SlimeFace.Full).ShouldBeGreaterThan(1.2f);
        SlimePose.GetTargetStretch(SlimeState.Leaving, 0.5f, SlimeFace.Full).ShouldBeLessThan(0.8f);
    }

    [Fact]
    public void GetTargetStretch_AroundAHop_CrouchesThenStretches()
    {
        SlimePose.GetTargetStretch(SlimeState.Resting, 0.9f, SlimeFace.Calm).ShouldBeLessThan(0.9f);
        SlimePose.GetTargetStretch(SlimeState.Hopping, 0f, SlimeFace.Happy).ShouldBeGreaterThan(1.1f);
        SlimePose.GetTargetStretch(SlimeState.Hopping, 0.5f, SlimeFace.Happy).ShouldBe(1f, tolerance: 0.01f);
    }
}
