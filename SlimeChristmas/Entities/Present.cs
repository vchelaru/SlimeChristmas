using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

public class Present : Entity
{
    public const float Width = 104f;
    public const float Height = 78f;

    /// <summary>Keeps a present in front of the slime that chews it at the same depth.</summary>
    public const float SortOffset = 0.1f;

    private AARect _box = null!;
    private AARect _lid = null!;
    private AARect _ribbon = null!;
    private Circle _bowLeft = null!;
    private Circle _bowRight = null!;
    private float _shakeSeconds;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }
    public Color RibbonColor { get; set; }
    public bool IsEaten { get; private set; }

    /// <summary>0 is untouched, 1 is fully chewed. Set every frame by the screen.</summary>
    public float ChewedAmount { get; set; }

    /// <summary>World Y of the top, where a chewing slime sits.</summary>
    public float TopY => World.GroundY + Height * RemainingHeight;

    private float RemainingHeight => 1f - 0.6f * ChewedAmount;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        Y = World.GroundY;
        Z = World.PresentZ + SortOffset;

        Add(ShapeHelper.Ellipse(0f, 0f, Width * 0.62f, 18f, GameScreen.ShadowColor), Game.ShadowLayer);
        _box = ShapeHelper.Rect(0f, 0f, Width, Height, Color);
        _lid = ShapeHelper.Rect(0f, 0f, Width * 1.1f, 18f, Color.Lerp(Color, Color.White, 0.25f), z: 0.01f);
        _ribbon = ShapeHelper.Rect(0f, 0f, 16f, Height, RibbonColor, z: 0.02f);
        _bowLeft = ShapeHelper.Circle(0f, 0f, 11f, RibbonColor, z: 0.03f);
        _bowRight = ShapeHelper.Circle(0f, 0f, 11f, RibbonColor, z: 0.03f);
        foreach (var part in new IAttachable[] { _box, _lid, _ribbon, _bowLeft, _bowRight }) Add(part);
        Arrange();
    }

    public override void CustomActivity(FrameTime time)
    {
        _shakeSeconds = ChewedAmount > 0f ? _shakeSeconds + time.DeltaSeconds : 0f;
        Arrange();
    }

    public void Eat()
    {
        IsEaten = true;
        Destroy();
    }

    private void Arrange()
    {
        float height = Height * RemainingHeight;
        float shake = MathF.Sin(_shakeSeconds * 45f) * 4f;
        _box.X = _lid.X = _ribbon.X = shake;
        _box.Height = _ribbon.Height = height;
        _box.Y = _ribbon.Y = height / 2f;
        _lid.Y = height - 9f;
        _bowLeft.X = shake - 11f;
        _bowRight.X = shake + 11f;
        _bowLeft.Y = _bowRight.Y = height + 7f;
    }
}
