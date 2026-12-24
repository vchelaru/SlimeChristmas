using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class BestTimesTests
{
    [Fact]
    public void Insert_FullList_KeepsLongestFirstAndDropsTheShortest()
    {
        var times = new List<float> { 90f, 70f, 50f, 30f, 10f };

        BestTimes.Insert(times, 60f).ShouldBe(2);

        times.ShouldBe([90f, 70f, 60f, 50f, 30f]);
    }

    [Fact]
    public void Insert_ShorterThanFullList_ReturnsMinusOne()
    {
        var times = new List<float> { 90f, 70f, 50f, 30f, 10f };

        BestTimes.Insert(times, 5f).ShouldBe(-1);

        times.Count.ShouldBe(5);
    }
}
