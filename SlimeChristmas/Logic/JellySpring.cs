namespace SlimeChristmas.Logic;

/// <summary>A value that is pulled toward a target, overshoots it and settles, like jelly.</summary>
public class JellySpring(float value, float stiffness, float damping)
{
    private float _velocity;

    public float Value { get; private set; } = value;

    /// <summary>Pushes the value; it swings away and comes back.</summary>
    public void Kick(float velocity) => _velocity += velocity;

    /// <summary>Puts the value at rest.</summary>
    public void Reset(float value)
    {
        Value = value;
        _velocity = 0f;
    }

    public void Update(float target, float seconds)
    {
        _velocity += ((target - Value) * stiffness - _velocity * damping) * seconds;
        Value += _velocity * seconds;
    }
}
