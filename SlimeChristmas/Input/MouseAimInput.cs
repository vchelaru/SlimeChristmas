using System.Numerics;
using FlatRedBall2.Input;
using FlatRedBall2.Rendering;

namespace SlimeChristmas.Input;

public class MouseAimInput(ICursor cursor, Camera camera) : IAimInput
{
    public Vector2 ScreenPosition
    {
        get
        {
            // WorldPosition already accounts for window size and letterboxing.
            var world = cursor.WorldPosition;
            return Vector2.Clamp(
                new Vector2(
                    (world.X - camera.Left) / (camera.Right - camera.Left),
                    (camera.Top - world.Y) / (camera.Top - camera.Bottom)),
                Vector2.Zero, Vector2.One);
        }
    }

    public bool WasFirePressed => cursor.PrimaryPressed;
    public bool IsConnected => true;
}
