using System.Numerics;

namespace SlimeChristmas;

/// <summary>
/// The fixed layout of the scene. The camera sits at Z = <see cref="PerspectiveDistance"/> looking toward
/// lower Z. Where slimes come out and how throws fly is in tuning.json.
/// </summary>
public static class World
{
    public const float ScreenWidth = 1280f;
    public const float ScreenHeight = 720f;

    /// <summary>Lower makes distant things smaller. Changing it moves the presents on screen.</summary>
    public const float PerspectiveDistance = 650f;

    /// <summary>Where the horizon is, as a share of the screen's height from the top.</summary>
    public const float HorizonFromTop = 1f / 3f;

    public const float GroundY = -150.4f;
    public const float PresentZ = 214.5f;
    public static readonly float[] PresentX = [-330f, -110f, 110f, 330f];
    public static readonly string[] PresentColors = ["red", "yellow", "green", "blue"];

    /// <summary>The height of the camera. Whatever is at this Y stays on the horizon at any depth.</summary>
    public const float HorizonY = (0.5f - HorizonFromTop) * ScreenHeight;

    /// <summary>How much bigger something at depth <paramref name="z"/> looks than at Z = 0.</summary>
    public static float ScaleAt(float z) => PerspectiveDistance / (PerspectiveDistance - z);

    /// <summary>Where a point is drawn, in screen units right of and below the top left corner.</summary>
    public static Vector2 ToScreen(Vector3 point)
    {
        float scale = ScaleAt(point.Z);
        return new Vector2(
            ScreenWidth / 2f + point.X * scale,
            ScreenHeight * HorizonFromTop + (HorizonY - point.Y) * scale);
    }

    /// <summary>The point at depth <paramref name="z"/> that is drawn at this screen position.</summary>
    /// <param name="normalizedScreen">0,0 is the top left of the screen and 1,1 the bottom right.</param>
    public static Vector3 PointOnPlane(Vector2 normalizedScreen, float z)
    {
        float scale = ScaleAt(z);
        return new Vector3(
            (normalizedScreen.X - 0.5f) * ScreenWidth / scale,
            HorizonY + (HorizonFromTop - normalizedScreen.Y) * ScreenHeight / scale,
            z);
    }
}
