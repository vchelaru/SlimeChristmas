using System.Numerics;
using SlimeChristmas.Entities;
using SlimeChristmas.Input;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas;

/// <summary>One of the three co-op seats. A seat with no connected input takes no part in the game.</summary>
/// <param name="seat">-1 is the left end of the screen, 1 the right.</param>
public class PlayerSlot(Color color, float seat, IAimInput? input)
{
    /// <summary>The names of the seats' reticle art, from left to right.</summary>
    public static readonly string[] Shapes = ["star", "bell", "flake"];

    private readonly ThrowTimer _throwTimer = new();

    public Color Color { get; } = color;
    public IAimInput? Input => input is { IsConnected: true } ? input : null;
    public bool IsConnected => Input != null;
    public required ReticleArc Reticles { get; init; }

    /// <summary>The throw the player would make right now.</summary>
    /// <param name="isAlone">A lone player throws from the middle instead of from their own seat.</param>
    public Trajectory GetTrajectory(bool isAlone, ThrowTuning tuning) => new(
        new Vector3(isAlone ? 0f : seat * tuning.OriginSpreadX, tuning.OriginY, tuning.OriginZ),
        World.PointOnPlane(Input!.ScreenPosition, tuning.AimPlaneZ),
        tuning.Speed, tuning.Gravity, World.GroundY);

    /// <summary>How much longer snowballs leave by themselves.</summary>
    public float RapidSeconds => _throwTimer.RapidSeconds;

    public void StartRapidFire(float seconds) => _throwTimer.StartRapidFire(seconds);

    /// <summary>Lets time pass and returns whether a snowball leaves this frame.</summary>
    public bool TryThrow(float seconds, Tuning tuning) =>
        _throwTimer.Update(seconds, Input!.WasFirePressed, tuning.Throw.CooldownSeconds, tuning.PowerStar.RapidCooldownSeconds);
}
