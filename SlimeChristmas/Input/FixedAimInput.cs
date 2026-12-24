using System.Numerics;

namespace SlimeChristmas.Input;

/// <summary>A pointer that stays at one place, for scripted scenes.</summary>
public record FixedAimInput(Vector2 ScreenPosition, bool WasFirePressed = false) : IAimInput
{
    public bool IsConnected => true;
}
