using System.Numerics;

namespace SlimeChristmas.Input;

/// <summary>One player's pointer: the mouse or a Wii remote.</summary>
public interface IAimInput
{
    /// <summary>0,0 is the top left of the screen and 1,1 the bottom right.</summary>
    Vector2 ScreenPosition { get; }

    /// <summary>True only on the frame the throw button goes down.</summary>
    bool WasFirePressed { get; }

    /// <summary>True only on the frame the pause button goes down, on devices that have one.</summary>
    bool WasPausePressed => false;

    bool IsConnected { get; }

    /// <summary>False while <see cref="ScreenPosition"/> is not known, because a remote does not see the sensor bar.</summary>
    bool IsAiming => true;

    /// <summary>A short buzz, where the device can.</summary>
    void Rumble() { }
}
