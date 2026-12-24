using System.Numerics;

namespace SlimeChristmas.Logic;

/// <summary>
/// The flight of one snowball: straight and at constant speed from the origin through the aim point,
/// then an arc under gravity until it reaches the ground. The reticle preview and the thrown ball both
/// read this.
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
        _velocity = Vector3.Normalize(toAim) * speed;
        AimTime = toAim.Length() / speed;

        if (aimPoint.Y <= groundY)
        {
            LandTime = (groundY - origin.Y) / _velocity.Y;
        }
        else
        {
            float height = aimPoint.Y - groundY;
            float up = _velocity.Y;
            LandTime = AimTime + (up + MathF.Sqrt(up * up + 2f * gravity * height)) / gravity;
        }
    }

    /// <summary>Seconds after the throw at which the ball passes through the aim point.</summary>
    public float AimTime { get; }

    /// <summary>Seconds after the throw at which the ball reaches the ground.</summary>
    public float LandTime { get; }

    public Vector3 PositionAt(float seconds)
    {
        var position = _origin + _velocity * seconds;
        float falling = MathF.Max(0f, seconds - AimTime);
        position.Y -= 0.5f * _gravity * falling * falling;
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
