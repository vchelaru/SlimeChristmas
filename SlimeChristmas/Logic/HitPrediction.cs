using System.Numerics;

namespace SlimeChristmas.Logic;

public static class HitPrediction
{
    // Coarser than a frame. The sweep covers what happens in between.
    private const float StepSeconds = 1f / 30f;

    /// <summary>Whether a snowball thrown now hits something before it lands.</summary>
    /// <param name="centerAfter">Where the middle of the target is this many seconds from now.</param>
    /// <param name="combinedRadius">The radius of the ball plus that of the target.</param>
    /// <param name="hitTime">Seconds until the hit.</param>
    public static bool WillHit(Trajectory trajectory, Func<float, Vector3> centerAfter, float combinedRadius, out float hitTime)
    {
        var ball = trajectory.PositionAt(0f);
        var target = centerAfter(0f);
        for (hitTime = 0f; hitTime < trajectory.LandTime;)
        {
            float next = MathF.Min(hitTime + StepSeconds, trajectory.LandTime);
            var nextBall = trajectory.PositionAt(next);
            var nextTarget = centerAfter(next);
            if (SweptSphere.Touches(ball, nextBall, target, nextTarget, combinedRadius, out float along))
            {
                hitTime += (next - hitTime) * along;
                return true;
            }
            (hitTime, ball, target) = (next, nextBall, nextTarget);
        }
        return false;
    }
}
