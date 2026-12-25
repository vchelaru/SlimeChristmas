using System.Text.Json;

namespace SlimeChristmas.Logic;

/// <summary>Everything in Content/tuning.json. Every value is required there, so a typo is an error.</summary>
public class Tuning
{
    public required ThrowTuning Throw { get; init; }
    public required SlimeTuning Slime { get; init; }
    public required GiantTuning Giant { get; init; }
    public required PresentTuning Present { get; init; }
    public required PowerStarTuning PowerStar { get; init; }
    public required RampTuning Ramp { get; init; }
    public required RemoteTuning Remote { get; init; }
    public required AudioTuning Audio { get; init; }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <exception cref="JsonException">The text is not valid JSON or a value is missing.</exception>
    public static Tuning FromJson(Stream json) => JsonSerializer.Deserialize<Tuning>(json, Options)
        ?? throw new JsonException("The tuning file is empty.");
}

public class ThrowTuning
{
    public required float Speed { get; init; }
    public required float Gravity { get; init; }
    public required float CooldownSeconds { get; init; }
    public required float SnowballRadius { get; init; }
    public required float OriginY { get; init; }
    public required float OriginZ { get; init; }
    public required float OriginSpreadX { get; init; }
    public required float AimPlaneZ { get; init; }
}

public class AudioTuning
{
    public required float MusicVolume { get; init; }
    public required float SoundVolume { get; init; }
}

public class RemoteTuning
{
    public required float Sensitivity { get; init; }
    public required float SmoothingSeconds { get; init; }
    public required float VerticalOffset { get; init; }
}

public class SlimeTuning
{
    public required int Hits { get; init; }
    public required float Scale { get; init; }
    public required float HitRadius { get; init; }
    public required float WobbleSeconds { get; init; }
    public required float PopSeconds { get; init; }
    public required float HopSeconds { get; init; }
    public required float NearRestSeconds { get; init; }
    public required float FarRestSeconds { get; init; }
    public required float HopHeight { get; init; }
    public required float HopDistance { get; init; }
    public required float KnockbackDistance { get; init; }
    public required float KnockbackSeconds { get; init; }
    public required float LeaveSeconds { get; init; }
    public required float SpawnNearZ { get; init; }
    public required float SpawnFarZ { get; init; }
    public required float SpawnHalfWidth { get; init; }
}

/// <summary>Where the giant slime differs from the others.</summary>
public class GiantTuning
{
    public required int Hits { get; init; }
    public required float Size { get; init; }
    public required float HitRadius { get; init; }
    public required float Chance { get; init; }
}

public class PowerStarTuning
{
    public required float MinWaitSeconds { get; init; }
    public required float MaxWaitSeconds { get; init; }
    public required float Radius { get; init; }
    public required float Speed { get; init; }
    public required float Y { get; init; }
    public required float Z { get; init; }
    public required float RapidFireSeconds { get; init; }
    public required float RapidCooldownSeconds { get; init; }
}

public class PresentTuning
{
    public required float SecondsToEat { get; init; }
    public required float LandingDamage { get; init; }
}

public class RampTuning
{
    public required float FirstSpawnSeconds { get; init; }
    public required float StartSpawnInterval { get; init; }
    public required float MinSpawnInterval { get; init; }
    public required float SpawnHalvingSeconds { get; init; }
    public required float SecondsPerExtraSlime { get; init; }
    public required int MaxSlimes { get; init; }
    public required float SpeedGainPerMinute { get; init; }
}
