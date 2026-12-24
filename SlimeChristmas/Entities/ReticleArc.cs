using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>Rings along a player's predicted throw: the first under the pointer, the last where it lands.</summary>
public class ReticleArc : Entity
{
    private const int Count = 5;
    private const float Radius = 12f;
    private const float MinScreenRadius = 5f;

    // On a short throw the rings are nearly at the same depth, so depth alone wouldn't tell them apart.
    private static readonly float[] MaxScreenRadius = [18f, 12f, 9.5f, 7.5f, 5.5f];

    // They also bunch up on screen there, so a ring takes at most this share of the gap to the one before it.
    private static readonly float[] MaxShareOfGap = [0f, 0.65f, 0.58f, 0.5f, 0.42f];

    private readonly Circle[] _rings = new Circle[Count];
    private readonly Circle[] _halos = new Circle[Count];
    private Circle _dot = null!;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }

    public override void CustomInitialize()
    {
        Layer = Game.ReticleLayer;
        for (int i = 0; i < Count; i++)
        {
            // The dark ring behind keeps the colored one readable on snow and on slimes.
            _halos[i] = new Circle { Color = new Color(20, 25, 50), IsVisible = true };
            _rings[i] = new Circle { Color = Color, IsVisible = true };
            Add(_halos[i]);
            Add(_rings[i]);
        }
        _dot = ShapeHelper.Circle(0f, 0f, 3f, Color);
        Add(_dot);
    }

    public void Show(Trajectory trajectory)
    {
        Span<Vector3> points = stackalloc Vector3[Count];
        trajectory.GetPreview(points);
        var previousOnScreen = Vector2.Zero;
        for (int i = 0; i < Count; i++)
        {
            float scale = World.PerspectiveDistance / (World.PerspectiveDistance - points[i].Z);
            float screenRadius = Math.Clamp(Radius * scale, MinScreenRadius, MaxScreenRadius[i]);
            var onScreen = new Vector2(points[i].X, points[i].Y) * scale;
            if (i > 0) screenRadius = MathF.Min(screenRadius, MaxShareOfGap[i] * Vector2.Distance(onScreen, previousOnScreen));
            previousOnScreen = onScreen;
            _rings[i].Radius = screenRadius / scale;
            _halos[i].Radius = (screenRadius + 1.5f) / scale;
            // Line thickness is in pixels already.
            float thickness = i == 0 ? 3f : 2f;
            Place(_halos[i], points[i], z: 0f);
            Place(_rings[i], points[i], z: 0.01f);
            _halos[i].OutlineThickness = thickness + 3f;
            _rings[i].OutlineThickness = thickness;
        }
        Place(_dot, points[0], z: 0.01f);
    }

    private static void Place(Circle circle, Vector3 position, float z)
    {
        circle.X = position.X;
        circle.Y = position.Y;
        circle.Z = position.Z + z;
    }
}
