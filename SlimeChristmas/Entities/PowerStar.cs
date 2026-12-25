using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

/// <summary>A big star that pops out of a defeated slime and floats there for a while. The player who hits it gets rapid fire.</summary>
public class PowerStar : Entity, ISnowballTarget
{
    private const float ArtRadius = 100f;
    private const float BobHeight = 22f;
    private const float PopSeconds = 0.7f;
    private const float PopHeight = 130f;

    // Blinks before it goes away.
    private const float BlinkSeconds = 1.8f;

    // Far enough from the edge of the screen to be seen whole, in screen units from the middle.
    private const float MaxScreenX = 560f;

    private SvgDrawing _drawing = null!;
    private SvgDrawing _shadow = null!;
    private float _age;

    public GameScreen Game { get; set; } = null!;

    /// <summary>The middle of the slime that it comes out of.</summary>
    public Vector3 Origin { get; set; }

    /// <summary>Not before it is out, or the snowballs that defeated the slime would take it unseen.</summary>
    public bool CanBeHit => _age >= PopSeconds;
    public float HitRadius => Tuning.Radius;
    public Vector3 Center => CenterAfter(0f);
    public Vector3 PreviousCenter { get; private set; }
    public Vector3 VisibleCenter => Center;
    public float VisibleRadius => Tuning.Radius * 1.15f;

    private PowerStarTuning Tuning => Game.Tuning.PowerStar;

    public Vector3 CenterAfter(float seconds)
    {
        float age = _age + seconds;
        // It goes to the same depth from everywhere, so that it is always the same size, but stays above the slime on screen.
        float screenX = Math.Clamp(Origin.X * World.ScaleAt(Origin.Z), -MaxScreenX, MaxScreenX);
        var end = new Vector3(screenX / World.ScaleAt(Tuning.Z), Tuning.Y, Tuning.Z);
        if (age >= PopSeconds) return end + new Vector3(0f, BobHeight * MathF.Sin((age - PopSeconds) * 2.4f), 0f);

        float along = age / PopSeconds;
        return Vector3.Lerp(Origin, end, along) + new Vector3(0f, 4f * PopHeight * along * (1f - along), 0f);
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
        if (_age >= Tuning.StaySeconds)
        {
            Game.SpawnPuff(Center, 0.8f);
            Destroy();
        }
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
        float pulse = (1f + 0.05f * MathF.Sin(_age * 6f)) * Math.Clamp(_age / PopSeconds, 0.25f, 1f);
        bool isBlinking = _age > Tuning.StaySeconds - BlinkSeconds && _age % 0.24f < 0.09f;
        _drawing.IsVisible = !isBlinking;
        _drawing.Begin(center, Tuning.Radius / ArtRadius);
        _drawing.Draw(ArtLibrary.Get("power-star"), rotation: _age < PopSeconds ? 360f * _age / PopSeconds : 12f * MathF.Sin((_age - PopSeconds) * 2f), scale: pulse);
        _drawing.End();
        _shadow.Begin(center with { Y = World.GroundY }, Tuning.Radius * 0.7f / 100f);
        _shadow.Draw(ArtLibrary.Get("shadow"));
        _shadow.End();
    }
}
