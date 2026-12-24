using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

public class Present : Entity
{
    public const float Height = 78f;

    /// <summary>Keeps a present in front of the slimes that chew it at the same depth.</summary>
    public const float SortOffset = 0.1f;

    // World units per unit of the art, in which the front is 260 wide.
    private const float ArtScale = 108f / 260f;
    private const int BiteStages = 6;

    private SvgDrawing _drawing = null!;
    private float _shakeSeconds;
    private int _shownStage;

    public GameScreen Game { get; set; } = null!;

    /// <summary>One of <see cref="World.PresentColors"/>.</summary>
    public string Color { get; set; } = "";

    public bool IsEaten { get; private set; }

    /// <summary>0 is untouched, 1 is fully chewed. Set every frame by the screen.</summary>
    public float ChewedAmount { get; set; }

    /// <summary>World Y of the top, where a chewing slime sits.</summary>
    public float TopY => World.GroundY + Height * (1f - 0.6f * ChewedAmount);

    public override void CustomInitialize()
    {
        Y = World.GroundY;
        Z = World.PresentZ;
        _drawing = new SvgDrawing(Game, Game.WorldLayer);
        Show($"present-{Color}-0", 0f);
    }

    public override void CustomActivity(FrameTime time)
    {
        if (IsEaten) return;
        _shakeSeconds = ChewedAmount > 0f ? _shakeSeconds + time.DeltaSeconds : 0f;

        // The first bite shows at once.
        int stage = ChewedAmount > 0.02f ? Math.Min(BiteStages - 1, 1 + (int)(ChewedAmount * (BiteStages - 1))) : 0;
        if (stage > _shownStage) Game.SpawnPuff(new Vector3(X, TopY, Z + SortOffset), 1f, $"scrap-{Color}");
        _shownStage = stage;
        Show($"present-{Color}-{stage}", MathF.Sin(_shakeSeconds * 45f) * 4f);
    }

    /// <summary>Leaves only torn paper in the snow.</summary>
    public void Eat()
    {
        IsEaten = true;
        Game.SpawnPuff(new Vector3(X, TopY, Z + SortOffset), 1.6f, $"scrap-{Color}");
        Show($"present-{Color}-eaten", 0f);
    }

    public override void CustomDestroy() => _drawing.Remove();

    private void Show(string art, float shake)
    {
        _drawing.Begin(new Vector3(X + shake, Y, Z), ArtScale, sortOffset: SortOffset);
        _drawing.Draw(ArtLibrary.Get(art));
        _drawing.End();
    }
}
