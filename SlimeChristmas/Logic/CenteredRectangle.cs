using System.Numerics;

namespace SlimeChristmas.Logic;

/// <summary>A rectangle in the middle of the screen, as shares of the screen's size.</summary>
public readonly record struct CenteredRectangle(float Width, float Height)
{
    /// <param name="position">0,0 is the top left of the screen and 1,1 the bottom right.</param>
    public bool Contains(Vector2 position) =>
        MathF.Abs(position.X - 0.5f) <= Width / 2f && MathF.Abs(position.Y - 0.5f) <= Height / 2f;
}
