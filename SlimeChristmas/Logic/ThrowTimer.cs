namespace SlimeChristmas.Logic;

/// <summary>Decides when a player's next snowball leaves: on a press, or by itself during a rapid fire.</summary>
public class ThrowTimer
{
    private float _cooldown;

    /// <summary>How long snowballs keep coming by themselves.</summary>
    public float RapidSeconds { get; private set; }

    public void StartRapidFire(float seconds)
    {
        RapidSeconds = seconds;
        _cooldown = 0f;
    }

    /// <summary>Lets time pass and returns whether a snowball leaves this frame.</summary>
    public bool Update(float seconds, bool isPressed, float cooldownSeconds, float rapidCooldownSeconds)
    {
        _cooldown -= seconds;
        bool isRapid = RapidSeconds > 0f;
        RapidSeconds = MathF.Max(0f, RapidSeconds - seconds);
        if (_cooldown > 0f || !(isPressed || isRapid)) return false;

        // Keeps what is left over from this frame, so that the rate doesn't depend on the frame rate.
        _cooldown = isRapid ? MathF.Max(_cooldown, -seconds) + rapidCooldownSeconds : cooldownSeconds;
        return true;
    }
}
