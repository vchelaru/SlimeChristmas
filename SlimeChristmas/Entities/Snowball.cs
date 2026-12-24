using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

public class Snowball : Entity
{
    private Polygon _shadow = null!;
    private Circle _outline = null!;
    private Circle _ball = null!;

    public SnowballFlight Flight { get; set; } = null!;
    public float Radius { get; set; }
    public float AimPlaneZ { get; set; }

    public GameScreen Game { get; set; } = null!;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        _shadow = ShapeHelper.Ellipse(0f, 0f, Radius, Radius * 0.3f, GameScreen.ShadowColor);
        Add(_shadow, Game.ShadowLayer);
        _outline = ShapeHelper.Circle(0f, 0f, Radius, new Color(120, 150, 190));
        _ball = ShapeHelper.Circle(0f, 0f, Radius, Color.White, z: 0.01f);
        Add(_outline);
        Add(_ball);
        MoveToFlight();
    }

    public override void CustomActivity(FrameTime time)
    {
        Flight.Advance(time.DeltaSeconds);
        MoveToFlight();
    }

    private void MoveToFlight()
    {
        Vector3 position = Flight.Position;
        X = position.X;
        Y = position.Y;
        Z = position.Z;
        _shadow.Y = World.GroundY - Y;

        // The throw starts right by the camera, where a true-size ball would fill the screen.
        float distance = World.PerspectiveDistance - Z;
        _ball.Radius = Radius * MathF.Min(1f, distance / (World.PerspectiveDistance - AimPlaneZ));
        _outline.Radius = _ball.Radius * 1.12f;
    }
}
