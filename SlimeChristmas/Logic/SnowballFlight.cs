using System.Numerics;

namespace SlimeChristmas.Logic;

/// <summary>A snowball moving along its <see cref="Trajectory"/>, one frame at a time.</summary>
public class SnowballFlight
{
    private readonly Trajectory _trajectory;
    private float _elapsed;

    public SnowballFlight(Trajectory trajectory)
    {
        _trajectory = trajectory;
        Position = PreviousPosition = trajectory.PositionAt(0f);
    }

    public Vector3 PreviousPosition { get; private set; }
    public Vector3 Position { get; private set; }
    public bool HasLanded => _elapsed >= _trajectory.LandTime;

    public void Advance(float seconds)
    {
        _elapsed = MathF.Min(_elapsed + seconds, _trajectory.LandTime);
        PreviousPosition = Position;
        Position = _trajectory.PositionAt(_elapsed);
    }
}
