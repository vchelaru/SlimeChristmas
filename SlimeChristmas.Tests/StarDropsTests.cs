using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class StarDropsTests
{
    [Theory]
    [InlineData(1f)]
    [InlineData(6f)]
    public void ShouldDrop_SlowOrFastDefeats_AveragesTheSameTime(float secondsPerDefeat)
    {
        var random = new Random(1);
        var drops = new StarDrops();
        const float Total = 100_000f;
        int count = 0;
        for (float time = 0f; time < Total; time += secondsPerDefeat)
        {
            drops.Update(secondsPerDefeat);
            if (drops.ShouldDrop(20f, random.NextDouble())) count++;
        }

        (Total / count).ShouldBe(20f, tolerance: 1.5f);
    }
}
