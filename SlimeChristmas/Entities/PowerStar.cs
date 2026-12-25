using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

/// <summary>A big star that floats across the screen. The player who hits it gets rapid fire.</summary>
public class PowerStar : Entity, ISnowballTarget
{
    private const float ArtRadius = 100f;
    private const float BobHeight = 22f;

    private SvgDrawing _drawing = null!;
    private SvgDrawing _shadow = null!;
    private float _age;

    public GameScreen Game { get; set; } = null!;

    /// <summary>-1 floats to the left, 1 to the right.</summary>
    public int Direction { get; set; }

    public bool CanBeHit => true;
    public float HitRadius => Tuning.Radius;
    public Vector3 Center => CenterAfter(0f);
    public Vector3 PreviousCenter { get; private set; }
    public Vector3 VisibleCenter => Center;
    public float VisibleRadius => Tuning.Radius * 1.15f;

    private PowerStarTuning Tuning => Game.Tuning.PowerStar;

    // Out of sight on either side.
    private float EdgeX => World.ScreenWidth / 2f / World.ScaleAt(Tuning.Z) + Tuning.Radius * 1.5f;

    public Vector3 CenterAfter(float seconds)
    {
        float age = _age + seconds;
        return new Vector3(Direction * (Tuning.Speed * age - EdgeX), Tuning.Y + BobHeight * MathF.Sin(age * 2.4f), Tuning.Z);
    }

    public override void CustomInitialize()
    {
        _drawing = new SvgDrawing(Game, Game.WorldLayer);
        _shadow = new SvgDrawing(Game, Game.ShadowLayer);
        PreviousCenter = Center;
        UpdateVisuals();
    }

    public override void CustomActivity(FrameTime time)
    {
        PreviousCenter = Center;
        _age += time.DeltaSeconds;
        UpdateVisuals();
        if (Direction * Center.X > EdgeX) Destroy();
    }

    public override void CustomDestroy()
    {
        _drawing.Remove();
        _shadow.Remove();
    }

    private void UpdateVisuals()
    {
        var center = Center;
        (X, Y, Z) = (center.X, center.Y, center.Z);
        float pulse = 1f + 0.05f * MathF.Sin(_age * 6f);
        _drawing.Begin(center, Tuning.Radius / ArtRadius);
        _drawing.Draw(ArtLibrary.Get("power-star"), rotation: 12f * MathF.Sin(_age * 2f), scale: pulse);
        _drawing.End();
        _shadow.Begin(center with { Y = World.GroundY }, Tuning.Radius * 0.7f / 100f);
        _shadow.Draw(ArtLibrary.Get("shadow"));
        _shadow.End();
    }
}
