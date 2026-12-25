using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class ThrowTimerTests
{
    private static int CountThrows(ThrowTimer timer, float seconds, bool isPressed, float frame = 1f / 60f)
    {
        int count = 0;
        for (int i = 0; i < (int)MathF.Round(seconds / frame); i++)
            if (timer.Update(frame, isPressed, cooldownSeconds: 0.35f, rapidCooldownSeconds: 0.1f)) count++;
        return count;
    }

    [Theory]
    [InlineData(1f / 60f)]
    [InlineData(1f / 144f)]
    public void Update_RapidFire_ThrowsByItselfAndThenStops(float frame)
    {
        var timer = new ThrowTimer();
        CountThrows(timer, 1f, isPressed: false, frame).ShouldBe(0);

        timer.StartRapidFire(12f);

        CountThrows(timer, 12.1f, isPressed: false, frame).ShouldBeInRange(119, 121);
        timer.RapidSeconds.ShouldBe(0f);
        CountThrows(timer, 1f, isPressed: false, frame).ShouldBe(0);
    }

    [Fact]
    public void Update_WithoutRapidFire_ThrowsOnPressOncePerCooldown()
    {
        var timer = new ThrowTimer();

        timer.Update(0.016f, isPressed: true, 0.35f, 0.1f).ShouldBeTrue();
        timer.Update(0.3f, isPressed: true, 0.35f, 0.1f).ShouldBeFalse();
        timer.Update(0.1f, isPressed: true, 0.35f, 0.1f).ShouldBeTrue();
    }
}
