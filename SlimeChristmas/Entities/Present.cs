using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

public class Present : Entity
{
    public const float Height = 78f;

    /// <summary>Keeps a present in front of slimes on the ground at the same depth.</summary>
    public const float SortOffset = 0.1f;

    // World units per unit of the art, in which the front is 260 wide.
    private const float ArtScale = 108f / 260f;

    private SvgDrawing _drawing = null!;
    private float _shakeSeconds;
    private int _shownStage;
    private bool _isBeingChewed;
    private PresentHealth _health = new();

    public GameScreen Game { get; set; } = null!;

    /// <summary>One of <see cref="World.PresentColors"/>.</summary>
    public string Color { get; set; } = "";

    public bool IsEaten { get; private set; }
    public float Damage => _health.Damage;

    /// <summary>World Y of the middle of the lid, where a chewing slime sits.</summary>
    public const float TopY = World.GroundY + Height + 13f;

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
        _shakeSeconds = _isBeingChewed ? _shakeSeconds + time.DeltaSeconds : 0f;
        _isBeingChewed = false;

        int stage = _health.Stage;
        if (stage > _shownStage) Game.SpawnPuff(new Vector3(X, TopY, Z + SortOffset), 1f, $"scrap-{Color}");
        _shownStage = stage;
        Show($"present-{Color}-{stage}", MathF.Sin(_shakeSeconds * 45f) * 4f);
    }

    /// <summary>Called every frame by each slime that is on it, so two slimes eat it twice as fast.</summary>
    public void Chew(float seconds)
    {
        _health.Chew(seconds, Game.Tuning.Present.SecondsToEat);
        _isBeingChewed = true;
        if (_health.IsEaten) Eat();
    }

    /// <summary>A slime landed on it and took the first bite.</summary>
    public void TakeLandingBite()
    {
        _health.Chew(Game.Tuning.Present.LandingDamage, secondsToEat: 1f);
        _shownStage = _health.Stage;
        if (_health.IsEaten) Eat();
        else Game.SpawnPuff(new Vector3(X, TopY, Z + SortOffset), 1f, $"scrap-{Color}");
    }

    /// <summary>For scripted scenes.</summary>
    public void SetDamage(float damage)
    {
        _health = new PresentHealth();
        _health.Chew(damage, secondsToEat: 1f);
    }

    /// <summary>Leaves only torn paper in the snow.</summary>
    private void Eat()
    {
        IsEaten = true;
        Game.SpawnPuff(new Vector3(X, TopY, Z + SortOffset), 1.1f, $"scrap-{Color}");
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
