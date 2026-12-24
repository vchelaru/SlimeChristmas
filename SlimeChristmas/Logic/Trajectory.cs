using System.Numerics;

namespace SlimeChristmas.Logic;

/// <summary>
/// The flight of one snowball: a single arc under gravity from the origin, through the aim point, to the
/// ground. The reticle preview and the thrown ball both read this.
/// </summary>
public readonly struct Trajectory
{
    private readonly Vector3 _origin;
    private readonly Vector3 _velocity;
    private readonly float _gravity;

    public Trajectory(Vector3 origin, Vector3 aimPoint, float speed, float gravity, float groundY)
    {
        _origin = origin;
        _gravity = gravity;
        var toAim = aimPoint - origin;
        AimTime = toAim.Length() / speed;
        // Thrown high enough above the aim point that gravity brings the ball down onto it.
        _velocity = toAim / AimTime + new Vector3(0f, 0.5f * gravity * AimTime, 0f);

        float up = _velocity.Y;
        LandTime = (up + MathF.Sqrt(up * up + 2f * gravity * (origin.Y - groundY))) / gravity;
    }

    /// <summary>Seconds after the throw at which the ball passes through the aim point.</summary>
    public float AimTime { get; }

    /// <summary>Seconds after the throw at which the ball reaches the ground.</summary>
    public float LandTime { get; }

    public Vector3 PositionAt(float seconds)
    {
        var position = _origin + _velocity * seconds;
        position.Y -= 0.5f * _gravity * seconds * seconds;
        return position;
    }

    /// <summary>Fills <paramref name="points"/> along the arc: the first is the aim point, the last the landing.</summary>
    public void GetPreview(Span<Vector3> points)
    {
        float start = MathF.Min(AimTime, LandTime);
        for (int i = 0; i < points.Length; i++)
        {
            // The ball falls faster and faster, so points evenly spaced in time bunch up near the first.
            float along = MathF.Pow(i / (points.Length - 1f), 0.75f);
            points[i] = PositionAt(i == points.Length - 1 ? LandTime : start + (LandTime - start) * along);
        }
    }
}
