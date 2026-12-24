using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class JellySpringTests
{
    [Fact]
    public void Update_TowardTarget_OvershootsThenSettles()
    {
        var spring = new JellySpring(1f, stiffness: 420f, damping: 15f);
        float lowest = 1f;
        for (int i = 0; i < 120; i++)
        {
            spring.Update(0.7f, 1f / 60f);
            lowest = MathF.Min(lowest, spring.Value);
        }

        lowest.ShouldBeLessThan(0.65f);
        spring.Value.ShouldBe(0.7f, tolerance: 0.005f);
    }

    [Fact]
    public void Kick_AtRest_SwingsAwayAndComesBack()
    {
        var spring = new JellySpring(1f, stiffness: 420f, damping: 15f);
        spring.Kick(-9f);
        spring.Update(1f, 1f / 60f);
        spring.Value.ShouldBeLessThan(0.9f);
        for (int i = 0; i < 120; i++) spring.Update(1f, 1f / 60f);
        spring.Value.ShouldBe(1f, tolerance: 0.005f);
    }
}
