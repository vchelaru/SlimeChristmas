using System.Numerics;
using WiimoteLib;

namespace SlimeChristmas.Logic;

/// <summary>Turns the sensor bar lights that a Wii remote sees into a place on the screen.</summary>
public class RemotePointer
{
    private const float CameraWidth = 1024f;
    private const float ScreenAspect = World.ScreenWidth / World.ScreenHeight;
    private static readonly Vector2 CameraCenter = new(512f, 384f);

    // How far the target has to be, as a share of the screen, for the smoothing to act half as strongly.
    // Hand tremor stays well below it and any real movement goes above it.
    private const float SmoothedDistance = 0.02f;

    // Long enough to ride out a hand passing in front of the bar.
    private const float HoldSeconds = 0.5f;

    private float _secondsSinceSeen = float.PositiveInfinity;
    private Vector2? _left;
    private Vector2? _right;

    /// <summary>0,0 is the top left of the screen and 1,1 the bottom right. Stays put while no light is in view.</summary>
    public Vector2 Position { get; private set; } = new(0.5f, 0.5f);

    /// <summary>False until the sensor bar is seen, and again once it has been out of view for a moment.</summary>
    public bool IsAiming => _secondsSinceSeen < HoldSeconds;

    public void Update(IReadOnlyList<IrPoint> points, float seconds, RemoteTuning tuning)
    {
        if (!TrackBar(points))
        {
            _secondsSinceSeen += seconds;
            return;
        }
        bool wasAiming = IsAiming;
        _secondsSinceSeen = 0f;

        var target = ToScreen(_left!.Value, _right!.Value, tuning);
        float distance = Vector2.Distance(target, Position);
        float smoothing = tuning.SmoothingSeconds / (1f + distance / SmoothedDistance);
        // After a gap it starts where the remote points now instead of sliding there.
        Position = smoothing <= 0f || !wasAiming ? target : Vector2.Lerp(Position, target, 1f - MathF.Exp(-seconds / smoothing));
    }

    /// <returns>Whether both ends of the bar are known: seen, or worked out from the one that is seen.</returns>
    private bool TrackBar(IReadOnlyList<IrPoint> points)
    {
        if (points.Count >= 2)
        {
            var (a, b) = ChooseEnds(points);
            (_left, _right) = a.X <= b.X ? (a, b) : (b, a);
            return true;
        }

        if (points.Count == 0 || _left is not { } left || _right is not { } right) return false;

        // One end is out of view: it moved along with the end that can still be seen.
        var seen = ToVector(points[0]);
        var moved = Vector2.Distance(seen, left) < Vector2.Distance(seen, right) ? seen - left : seen - right;
        (_left, _right) = (left + moved, right + moved);
        return true;
    }

    /// <summary>With more than two lights, the pair closest to the last one, or at first the two biggest.</summary>
    private (Vector2, Vector2) ChooseEnds(IReadOnlyList<IrPoint> points)
    {
        if (points.Count == 2) return (ToVector(points[0]), ToVector(points[1]));
        if (_left is not { } left || _right is not { } right)
        {
            var biggest = points.OrderByDescending(point => point.Size).Take(2).Select(ToVector).ToArray();
            return (biggest[0], biggest[1]);
        }

        return (
            from a in points
            from b in points
            where a != b
            orderby Vector2.Distance(ToVector(a), left) + Vector2.Distance(ToVector(b), right)
            select (ToVector(a), ToVector(b))).First();
    }

    private static Vector2 ToVector(IrPoint point) => new(point.X, point.Y);

    private static Vector2 ToScreen(Vector2 left, Vector2 right, RemoteTuning tuning)
    {
        // The bar is level, so any tilt in the picture is the remote being rolled. Turn it back around the center.
        var bar = right - left;
        float roll = MathF.Atan2(bar.Y, bar.X);
        var middle = Vector2.Transform((left + right) / 2f - CameraCenter, Matrix3x2.CreateRotation(-roll))
            / CameraWidth * tuning.Sensitivity;

        // Pointing right moves the bar to the left in the picture, and pointing up moves it down.
        return Vector2.Clamp(
            new Vector2(0.5f - middle.X, 0.5f + middle.Y * ScreenAspect + tuning.VerticalOffset),
            Vector2.Zero, Vector2.One);
    }
}
