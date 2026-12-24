using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class DifficultyTests
{
    private static readonly RampTuning Ramp = new()
    {
        FirstSpawnSeconds = 1f,
        StartSpawnInterval = 4f,
        MinSpawnInterval = 0.5f,
        SpawnHalvingSeconds = 60f,
        SecondsPerExtraSlime = 20f,
        MaxSlimes = 10,
        SpeedGainPerMinute = 0.25f,
    };

    [Fact]
    public void At_Start_IsOneSlowSlime() =>
        Difficulty.At(0f, Ramp).ShouldBe(new Difficulty(SpawnInterval: 4f, MaxSlimes: 1, SpeedMultiplier: 1f));

    [Fact]
    public void At_OneMinute_IsFasterAndMoreFrequent() =>
        Difficulty.At(60f, Ramp).ShouldBe(new Difficulty(SpawnInterval: 2f, MaxSlimes: 4, SpeedMultiplier: 1.25f));

    [Fact]
    public void At_VeryLongGame_StopsAtSpawnLimitsButKeepsGettingFaster()
    {
        var difficulty = Difficulty.At(3600f, Ramp);

        difficulty.SpawnInterval.ShouldBe(0.5f);
        difficulty.MaxSlimes.ShouldBe(10);
        difficulty.SpeedMultiplier.ShouldBe(16f);
    }
}
