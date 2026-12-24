using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using Xunit;

namespace SlimeChristmas.Tests;

public class TrajectoryTests
{
    private const float GroundY = -190f;
    private static readonly Vector3 Origin = new(40f, -80f, 900f);

    private static Trajectory ThrowAt(Vector3 aimPoint) => new(Origin, aimPoint, speed: 2000f, gravity: 1174f, GroundY);

    [Fact]
    public void PositionAt_AimTime_IsAimPointReachedInAStraightLine()
    {
        var aimPoint = new Vector3(-120f, 60f, 480f);
        var trajectory = ThrowAt(aimPoint);

        Vector3.Distance(trajectory.PositionAt(trajectory.AimTime), aimPoint).ShouldBe(0f, tolerance: 0.01f);
        Vector3.Distance(trajectory.PositionAt(trajectory.AimTime / 2f), (Origin + aimPoint) / 2f).ShouldBe(0f, tolerance: 0.01f);
    }

    [Fact]
    public void PositionAt_AfterAimTime_FallsBelowTheStraightLine()
    {
        var trajectory = ThrowAt(new Vector3(0f, 0f, 480f));
        float seconds = trajectory.AimTime + 0.5f;

        var straight = Origin + (new Vector3(0f, 0f, 480f) - Origin) * (seconds / trajectory.AimTime);

        // 1/2 * 1174 * 0.5^2
        (straight.Y - trajectory.PositionAt(seconds).Y).ShouldBe(146.75f, tolerance: 0.1f);
    }

    [Fact]
    public void GetPreview_FlownWithUnevenFrames_BallPassesEveryPointAndEndsOnTheLast()
    {
        var trajectory = ThrowAt(new Vector3(80f, 30f, 480f));
        var preview = new Vector3[5];
        trajectory.GetPreview(preview);

        var closest = Enumerable.Repeat(float.MaxValue, 5).ToArray();
        var flight = new SnowballFlight(trajectory);
        float[] frames = [0.016f, 0.021f, 0.009f];
        for (int frame = 0; !flight.HasLanded; frame++)
        {
            flight.Advance(frames[frame % 3]);
            for (int i = 0; i < 5; i++)
                closest[i] = MathF.Min(closest[i], DistanceToSegment(preview[i], flight.PreviousPosition, flight.Position));
        }

        closest.ShouldAllBe(distance => distance < 0.5f);
        flight.Position.ShouldBe(preview[4]);
        preview[4].Y.ShouldBe(GroundY, tolerance: 0.05f);
    }

    [Fact]
    public void LandTime_AimPointUnderground_StopsAtTheGroundBeforeIt()
    {
        var trajectory = ThrowAt(new Vector3(0f, -300f, 480f));

        trajectory.LandTime.ShouldBeLessThan(trajectory.AimTime);
        trajectory.PositionAt(trajectory.LandTime).Y.ShouldBe(GroundY, tolerance: 0.01f);
    }

    private static float DistanceToSegment(Vector3 point, Vector3 from, Vector3 to)
    {
        var segment = to - from;
        float along = Math.Clamp(Vector3.Dot(point - from, segment) / segment.LengthSquared(), 0f, 1f);
        return Vector3.Distance(point, from + segment * along);
    }
}
