namespace SlimeChristmas.Logic;

public enum SlimeState { Burrowed, Popping, Resting, Hopping, KnockedBack, Chewing, Leaving, Defeated }

public enum SlimeFace { Wow, Calm, Blink, Happy, Hit, Dizzy, Full, MouthOpen, MouthHalf, MouthShut }

/// <summary>What a slime's face and body do in each state.</summary>
public static class SlimePose
{
    public const float HitFaceSeconds = 0.7f;
    public const float ChewStepSeconds = 0.09f;

    /// <summary>Share of the rest between hops after which the slime crouches for the next one.</summary>
    public const float CrouchStart = 0.82f;

    /// <summary>Share of leaving after which the slime sinks into the snow.</summary>
    public const float SinkStart = 0.68f;

    // Between looking to one side and to the other.
    private const float RestBlinkStart = 0.32f;
    private const float RestBlinkEnd = 0.45f;

    // It bites as it lands.
    private static readonly SlimeFace[] ChewCycle = [SlimeFace.MouthShut, SlimeFace.MouthHalf, SlimeFace.MouthOpen, SlimeFace.MouthHalf];

    /// <param name="progress">Share of <paramref name="state"/> that has passed.</param>
    /// <param name="stateSeconds">Seconds since the slime entered <paramref name="state"/>.</param>
    public static SlimeFace ChooseFace(SlimeState state, float progress, float stateSeconds, float secondsSinceHit) => state switch
    {
        SlimeState.Defeated => SlimeFace.Dizzy,
        SlimeState.Leaving => SlimeFace.Full,
        SlimeState.Chewing => ChewCycle[(int)(stateSeconds / ChewStepSeconds) % ChewCycle.Length],
        _ when secondsSinceHit < HitFaceSeconds => SlimeFace.Hit,
        SlimeState.Popping => SlimeFace.Wow,
        SlimeState.Hopping => SlimeFace.Happy,
        SlimeState.Resting => progress is >= RestBlinkStart and < RestBlinkEnd ? SlimeFace.Blink : SlimeFace.Calm,
        _ => SlimeFace.Calm,
    };

    /// <summary>How often the mouth has shut since the slime landed on the present, counting the landing.</summary>
    public static int CountBites(float chewingSeconds) => 1 + (int)(chewingSeconds / ChewStepSeconds) / ChewCycle.Length;

    /// <summary>The height the body springs toward, relative to its normal height.</summary>
    public static float GetTargetStretch(SlimeState state, float progress, SlimeFace face) => state switch
    {
        SlimeState.Burrowed => 0.4f,
        SlimeState.Popping => progress < 0.6f ? 1.25f : 1.1f,
        SlimeState.Resting => progress < CrouchStart ? 1f + 0.05f * MathF.Sin(progress * 4f * MathF.PI) : 0.58f,
        // Long at both ends of the hop, where it moves fastest.
        SlimeState.Hopping => 1f + 0.2f * MathF.Abs(MathF.Cos(progress * MathF.PI)),
        SlimeState.KnockedBack => 0.85f,
        SlimeState.Chewing => face switch { SlimeFace.MouthOpen => 1.05f, SlimeFace.MouthShut => 0.93f, _ => 1f },
        SlimeState.Defeated => progress < 0.25f ? 1.2f : 0.1f,
        // Gulp: tall while it goes down, then fat, then away into the snow.
        SlimeState.Leaving => progress < 0.3f ? 1.45f : progress < SinkStart ? 0.66f : 0.3f,
        _ => 1f,
    };

    /// <summary>How far the face is turned while resting, from -1 (left) to 1 (right).</summary>
    public static float GetGlance(float progress) => progress switch
    {
        < RestBlinkStart => -Ease(progress / 0.12f),
        < CrouchStart => -1f + 2f * Ease((progress - RestBlinkStart) / (RestBlinkEnd - RestBlinkStart)),
        _ => 1f - Ease((progress - CrouchStart) / 0.12f),
    };

    /// <summary>Degrees that an arm points above straight out to the side.</summary>
    /// <param name="age">Seconds since the slime appeared.</param>
    /// <param name="side">-1 for the left arm, 1 for the right.</param>
    public static float GetArmAngle(SlimeState state, float progress, float secondsSinceHit, float age, int side)
    {
        if (state == SlimeState.Defeated || (state != SlimeState.Chewing && secondsSinceHit < HitFaceSeconds))
            return 20f + 70f * MathF.Sin(age * 42f + side);
        return state switch
        {
            SlimeState.Popping => 65f + 15f * MathF.Sin(age * 25f),
            SlimeState.Hopping => 50f + 32f * MathF.Sin(age * 22f + side * 0.9f),
            // Swung back for the jump.
            SlimeState.Resting when progress >= CrouchStart => -55f,
            _ => 6f * MathF.Sin(age * 7f),
        };
    }

    /// <summary>Degrees clockwise that the loose end of a hat or scarf, hanging at the right, is dragged to.</summary>
    /// <param name="riseSpeed">How fast it is carried up, in art units per second.</param>
    /// <param name="sideSpeed">How fast it is carried to the right, in art units per second.</param>
    public static float GetSwing(float riseSpeed, float sideSpeed) =>
        Math.Clamp(riseSpeed * 0.045f + sideSpeed * 0.03f, -85f, 15f);

    private static float Ease(float along)
    {
        along = Math.Clamp(along, 0f, 1f);
        return along * along * (3f - 2f * along);
    }
}
