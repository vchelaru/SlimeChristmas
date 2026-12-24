using System.Numerics;
using FlatRedBall2.Rendering;

namespace SlimeChristmas;

/// <summary>
/// The fixed layout of the scene. The camera sits at Z = <see cref="PerspectiveDistance"/> looking
/// toward lower Z, so the flat ground's horizon is always at the middle of the screen.
/// </summary>
public static class World
{
    public const float PerspectiveDistance = 1000f;
    public const float GroundY = -190f;
    public const float PresentZ = 330f;
    public static readonly float[] PresentX = [-330f, -110f, 110f, 330f];

    /// <summary>The point at depth <paramref name="z"/> that is drawn at this screen position.</summary>
    /// <param name="normalizedScreen">0,0 is the top left of the screen and 1,1 the bottom right.</param>
    public static Vector3 PointOnPlane(Vector2 normalizedScreen, float z, Camera camera)
    {
        float unitsPerScreenUnit = (PerspectiveDistance - z) / PerspectiveDistance;
        return new Vector3(
            (normalizedScreen.X - 0.5f) * camera.OrthogonalWidth * unitsPerScreenUnit,
            (0.5f - normalizedScreen.Y) * camera.OrthogonalHeight * unitsPerScreenUnit,
            z);
    }
}
