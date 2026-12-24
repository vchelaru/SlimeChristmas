using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

public class Snowball : Entity
{
    private const float ArtRadius = 26.5f;

    // How far it moves in a frame, in units of its radius, when the trail is at full length.
    private const float FullTrailSpeed = 0.7f;

    private SvgDrawing _drawing = null!;
    private SvgDrawing _shadow = null!;

    public SnowballFlight Flight { get; set; } = null!;
    public float Radius { get; set; }
    public float AimPlaneZ { get; set; }

    public GameScreen Game { get; set; } = null!;

    public override void CustomInitialize()
    {
        _drawing = new SvgDrawing(Game, Game.WorldLayer);
        _shadow = new SvgDrawing(Game, Game.ShadowLayer);
        MoveToFlight();
    }

    public override void CustomActivity(FrameTime time)
    {
        Flight.Advance(time.DeltaSeconds);
        MoveToFlight();
    }

    public override void CustomDestroy()
    {
        _drawing.Remove();
        _shadow.Remove();
    }

    private void MoveToFlight()
    {
        var position = Flight.Position;
        (X, Y, Z) = (position.X, position.Y, position.Z);

        // The throw starts right by the camera, where a true-size ball would fill the screen.
        float distance = World.PerspectiveDistance - Z;
        float radius = Radius * MathF.Min(1f, distance / (World.PerspectiveDistance - AimPlaneZ));

        // The trail points back along the way it moves on screen, where down is positive.
        var moved = OnScreen(position) - OnScreen(Flight.PreviousPosition);
        float angle = MathF.Atan2(moved.Y, moved.X) * 180f / MathF.PI;
        float trail = MathF.Min(1f, moved.Length() / (radius * World.ScaleAt(Z) * FullTrailSpeed));

        _drawing.Begin(position, radius / ArtRadius);
        if (trail > 0.2f) _drawing.Draw(ArtLibrary.Get("snowball-trail"), 0f, 0f, angle, trail, 1f);
        _drawing.Draw(ArtLibrary.Get("snowball"));
        _drawing.End();

        _shadow.Begin(position with { Y = World.GroundY }, radius / 100f);
        _shadow.Draw(ArtLibrary.Get("shadow"));
        _shadow.End();
    }

    private static Vector2 OnScreen(Vector3 position) => new Vector2(position.X, -position.Y) * World.ScaleAt(position.Z);
}
