using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>A burst of snow.</summary>
public class Puff : Entity
{
    private const float Lifetime = 0.45f;
    private const float Gravity = 700f;

    private readonly List<(Circle Circle, Vector2 Velocity, float Radius)> _clumps = [];
    private float _age;

    public GameScreen Game { get; set; } = null!;
    public float Size { get; set; } = 1f;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        for (int i = 0; i < 9; i++)
        {
            float radius = Size * Engine.Random.Between(6f, 13f);
            var color = i % 2 == 0 ? Color.White : new Color(200, 220, 240);
            var clump = ShapeHelper.Circle(0f, 0f, radius, color);
            var velocity = Size * new Vector2(Engine.Random.Between(-190f, 190f), Engine.Random.Between(60f, 260f));
            _clumps.Add((clump, velocity, radius));
            Add(clump);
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

        foreach (var (circle, velocity, radius) in _clumps)
        {
            circle.X = velocity.X * _age;
            circle.Y = velocity.Y * _age - 0.5f * Gravity * _age * _age;
            circle.Radius = radius * (1f - _age / Lifetime);
        }
    }
}
