using System.Numerics;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

/// <summary>A burst of snow or wrapping paper.</summary>
public class Puff : Entity
{
    private const float Lifetime = 0.5f;
    private const float Gravity = 700f;

    private readonly List<(Vector2 Velocity, float Scale, float Spin)> _bits = [];
    private SvgDrawing _drawing = null!;
    private float _age;

    public GameScreen Game { get; set; } = null!;
    public float Size { get; set; } = 1f;
    public string Art { get; set; } = "";

    public override void CustomInitialize()
    {
        _drawing = new SvgDrawing(Game, Game.WorldLayer);
        for (int i = 0; i < 9; i++)
        {
            _bits.Add((
                Size * new Vector2(Engine.Random.Between(-190f, 190f), Engine.Random.Between(60f, 260f)),
                Size * Engine.Random.Between(0.6f, 1.25f),
                Engine.Random.Between(-700f, 700f)));
        }
    }

    public override void CustomActivity(FrameTime time)
    {
        _age += time.DeltaSeconds;
        if (_age >= Lifetime)
        {
            Destroy();
            return;
        }

        var svg = ArtLibrary.Get(Art);
        _drawing.Begin(new Vector3(X, Y, Z), 1f);
        foreach (var (velocity, scale, spin) in _bits)
        {
            float fall = 0.5f * Gravity * _age * _age;
            _drawing.Draw(svg, velocity.X * _age, fall - velocity.Y * _age, spin * _age, scale * (1f - _age / Lifetime));
        }
        _drawing.End();
    }

    public override void CustomDestroy() => _drawing.Remove();
}
