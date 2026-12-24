using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

/// <summary>A dent in the snow that fills in again.</summary>
public class Track : Entity
{
    private const float FadeStepSeconds = 1.3f;
    private const int FadeSteps = 4;

    private SvgDrawing _drawing = null!;
    private float _age;
    private int _shownStep = -1;

    public GameScreen Game { get; set; } = null!;
    public float HalfWidth { get; set; }

    public override void CustomInitialize()
    {
        _drawing = new SvgDrawing(Game, Game.TrackLayer);
        ShowStep(0);
    }

    public override void CustomActivity(FrameTime time)
    {
        _age += time.DeltaSeconds;
        int step = (int)(_age / FadeStepSeconds);
        if (step >= FadeSteps) Destroy();
        else if (step != _shownStep) ShowStep(step);
    }

    public override void CustomDestroy() => _drawing.Remove();

    private void ShowStep(int step)
    {
        _shownStep = step;
        _drawing.Begin(new Vector3(X, World.GroundY, Z), HalfWidth / 100f);
        _drawing.Draw(ArtLibrary.Get($"track-{step}"));
        _drawing.End();
    }
}
