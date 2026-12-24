namespace SlimeChristmas.Logic;

/// <summary>How hard the game is at one moment.</summary>
public readonly record struct Difficulty(float SpawnInterval, int MaxSlimes, float SpeedMultiplier)
{
    public static Difficulty At(float seconds, RampTuning ramp) => new(
        MathF.Max(ramp.MinSpawnInterval, ramp.StartSpawnInterval / (1f + seconds / ramp.SpawnHalvingSeconds)),
        Math.Min(ramp.MaxSlimes, 1 + (int)(seconds / ramp.SecondsPerExtraSlime)),
        1f + ramp.SpeedGainPerMinute * seconds / 60f);
}
