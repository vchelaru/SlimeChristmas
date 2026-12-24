using FlatRedBall2;
using FlatRedBall2.Collision;
using Color = Microsoft.Xna.Framework.Color;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Screens;

/// <summary>Snowflakes drifting down behind the action.</summary>
public class Snowfall
{
    private const int Count = 70;

    private readonly Screen _screen;
    private readonly List<(Circle Circle, float X, float Speed, float Phase)> _flakes = [];
    private float _seconds;

    public Snowfall(Screen screen)
    {
        _screen = screen;
        var layer = new Layer("Snowfall");
        screen.Layers.Add(layer);
        var random = new Random(4);
        for (int i = 0; i < Count; i++)
        {
            float radius = 1.3f + 2.2f * random.NextSingle() * random.NextSingle();
            var circle = new Circle
            {
                Y = screen.Camera.Bottom + random.NextSingle() * screen.Camera.OrthogonalHeight,
                Radius = radius, Color = new Color(255, 255, 255, 210), IsFilled = true, IsVisible = true,
            };
            screen.Add(circle, layer);
            float x = screen.Camera.Left + random.NextSingle() * screen.Camera.OrthogonalWidth;
            _flakes.Add((circle, x, 16f + 14f * radius, random.NextSingle() * MathF.Tau));
        }
    }

    public void Update(float seconds)
    {
        _seconds += seconds;
        foreach (var (circle, x, speed, phase) in _flakes)
        {
            circle.X = x + 14f * MathF.Sin(_seconds * 0.8f + phase);
            circle.Y -= speed * seconds;
            if (circle.Y < _screen.Camera.Bottom) circle.Y += _screen.Camera.OrthogonalHeight;
        }
    }
}
