using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class PresentHealthTests
{
    [Fact]
    public void Chew_InSeparateVisits_AddsUp()
    {
        var health = new PresentHealth();
        health.Chew(2f, secondsToEat: 6f);
        health.Damage.ShouldBe(1f / 3f, 0.001f);

        health.Chew(1f, secondsToEat: 6f);
        health.Damage.ShouldBe(0.5f, 0.001f);
        health.IsEaten.ShouldBeFalse();

        health.Chew(3.01f, secondsToEat: 6f);
        health.IsEaten.ShouldBeTrue();
    }

    [Fact]
    public void Stage_WhileChewed_GoesThroughEveryStageInOrder()
    {
        var health = new PresentHealth();
        var stages = new List<int> { health.Stage };
        while (!health.IsEaten)
        {
            health.Chew(0.1f, secondsToEat: 6f);
            stages.Add(health.Stage);
        }
        stages.Distinct().ShouldBe(Enumerable.Range(0, PresentHealth.Stages));
        stages.ShouldBeInOrder();
    }
}
