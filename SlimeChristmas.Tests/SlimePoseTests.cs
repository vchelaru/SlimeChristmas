using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class SlimePoseTests
{
    private const float NotHit = 99f;

    [Fact]
    public void ChooseFace_Chewing_OpensWideThenChewsThroughEveryMouth()
    {
        SlimePose.ChooseFace(SlimeState.Chewing, 0f, NotHit, 1f).ShouldBe(SlimeFace.MouthOpen);

        var faces = Enumerable.Range(0, 8)
            .Select(i => SlimePose.ChooseFace(SlimeState.Chewing, SlimePose.FirstBiteSeconds + (i + 0.5f) * SlimePose.ChewStepSeconds, NotHit, 1f));

        SlimeFace[] cycle = [SlimeFace.MouthHalf, SlimeFace.MouthShut, SlimeFace.MouthHalf, SlimeFace.MouthOpen];
        faces.ShouldBe(cycle.Concat(cycle));
    }

    [Theory]
    [InlineData(SlimeState.Hopping, 0.1f, SlimeFace.Hit)]
    [InlineData(SlimeState.Hopping, 0.8f, SlimeFace.Happy)]
    [InlineData(SlimeState.Defeated, 0.1f, SlimeFace.Dizzy)]
    public void ChooseFace_AfterHit_LooksHurtForAWhile(SlimeState state, float secondsSinceHit, SlimeFace expected) =>
        SlimePose.ChooseFace(state, 0f, secondsSinceHit, 1f).ShouldBe(expected);

    [Fact]
    public void ChooseFace_Resting_BlinksNowAndThen()
    {
        SlimePose.ChooseFace(SlimeState.Resting, 0f, NotHit, SlimePose.BlinkEverySeconds + 0.01f).ShouldBe(SlimeFace.Blink);
        SlimePose.ChooseFace(SlimeState.Resting, 0f, NotHit, SlimePose.BlinkEverySeconds + 1f).ShouldBe(SlimeFace.Calm);
    }

    [Fact]
    public void GetTargetStretch_AroundAHop_CrouchesThenStretches()
    {
        SlimePose.GetTargetStretch(SlimeState.Resting, 0.9f, SlimeFace.Calm).ShouldBeLessThan(0.9f);
        SlimePose.GetTargetStretch(SlimeState.Hopping, 0f, SlimeFace.Happy).ShouldBeGreaterThan(1.1f);
        SlimePose.GetTargetStretch(SlimeState.Hopping, 0.5f, SlimeFace.Happy).ShouldBe(1f, tolerance: 0.01f);
    }
}
