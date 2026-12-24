using System.Numerics;
using SlimeChristmas.Logic;
using WiimoteLib;

namespace SlimeChristmas.Input;

/// <summary>One seat's Wii remote, if there is one. Changes only in <see cref="Update"/>.</summary>
public class RemoteAimInput : IAimInput
{
    private const int HitRumbleMs = 150;

    private RemotePointer _pointer = new();
    private int _firePresses;
    private int _plusPresses;

    public Wiimote? Remote { get; private set; }
    public Vector2 ScreenPosition => _pointer.Position;
    public bool WasFirePressed { get; private set; }
    public bool WasPausePressed { get; private set; }
    public bool IsConnected => Remote != null;
    public bool IsAiming => _pointer.IsAiming;

    public void Rumble() => Remote?.Rumble(HitRumbleMs);

    public void Update(Wiimote? remote, float seconds, RemoteTuning tuning)
    {
        if (remote != Remote)
        {
            Remote = remote;
            _pointer = new RemotePointer();
            // The press that woke the remote up is not a throw.
            _firePresses = remote?.State.FirePresses ?? 0;
            _plusPresses = remote?.State.PlusPresses ?? 0;
        }

        WasFirePressed = WasPausePressed = false;
        if (remote == null) return;

        var state = remote.State;
        WasFirePressed = state.FirePresses != _firePresses;
        _firePresses = state.FirePresses;
        WasPausePressed = state.PlusPresses != _plusPresses;
        _plusPresses = state.PlusPresses;
        _pointer.Update(state.IrPoints, seconds, tuning);
    }
}
