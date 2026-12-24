namespace SlimeChristmas.Logic;

public enum SlimeState { Burrowed, Popping, Resting, Hopping, KnockedBack, Chewing, Leaving, Defeated }

public enum SlimeFace { Wow, Calm, Blink, Happy, Hit, Dizzy, Full, MouthOpen, MouthHalf, MouthShut }

/// <summary>What a slime's face and body do in each state.</summary>
public static class SlimePose
{
    public const float HitFaceSeconds = 0.7f;
    public const float FirstBiteSeconds = 0.25f;
    public const float ChewStepSeconds = 0.09f;
    public const float BlinkEverySeconds = 2.3f;
    public const float BlinkSeconds = 0.12f;

    /// <summary>Share of the rest between hops after which the slime crouches for the next one.</summary>
    public const float CrouchStart = 0.75f;

    private static readonly SlimeFace[] ChewCycle = [SlimeFace.MouthHalf, SlimeFace.MouthShut, SlimeFace.MouthHalf, SlimeFace.MouthOpen];

    /// <param name="stateSeconds">Seconds since the slime entered <paramref name="state"/>.</param>
    /// <param name="age">Seconds since the slime appeared.</param>
    public static SlimeFace ChooseFace(SlimeState state, float stateSeconds, float secondsSinceHit, float age) => state switch
    {
        SlimeState.Defeated => SlimeFace.Dizzy,
        SlimeState.Leaving => SlimeFace.Full,
        SlimeState.Chewing => stateSeconds < FirstBiteSeconds
            ? SlimeFace.MouthOpen
            : ChewCycle[(int)((stateSeconds - FirstBiteSeconds) / ChewStepSeconds) % ChewCycle.Length],
        _ when secondsSinceHit < HitFaceSeconds => SlimeFace.Hit,
        SlimeState.Popping => SlimeFace.Wow,
        SlimeState.Hopping => SlimeFace.Happy,
        _ => age % BlinkEverySeconds < BlinkSeconds ? SlimeFace.Blink : SlimeFace.Calm,
    };

    /// <summary>The height the body springs toward, relative to its normal height.</summary>
    public static float GetTargetStretch(SlimeState state, float progress, SlimeFace face) => state switch
    {
        SlimeState.Burrowed => 0.4f,
        SlimeState.Popping => progress < 0.6f ? 1.25f : 1.1f,
        SlimeState.Resting => progress < CrouchStart ? 1f + 0.05f * MathF.Sin(progress * 4f * MathF.PI) : 0.76f,
        // Long at both ends of the hop, where it moves fastest.
        SlimeState.Hopping => 1f + 0.2f * MathF.Abs(MathF.Cos(progress * MathF.PI)),
        SlimeState.KnockedBack => 0.85f,
        SlimeState.Chewing => face switch { SlimeFace.MouthOpen => 1.05f, SlimeFace.MouthShut => 0.93f, _ => 1f },
        SlimeState.Defeated => progress < 0.25f ? 1.2f : 0.1f,
        SlimeState.Leaving => progress < 0.4f ? 1f : 0.3f,
        _ => 1f,
    };
}
