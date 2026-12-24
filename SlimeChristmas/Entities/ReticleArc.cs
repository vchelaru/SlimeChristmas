using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>
/// A player's predicted throw: the arc as a string of beads, reticles in the player's shape along it from
/// the pointer on, and a target on the snow where it lands. Every piece has its own depth, so slimes and
/// presents hide what passes behind them, and all of it is see-through, so players' arcs blend where they cross.
/// </summary>
public class ReticleArc : Entity
{
    private const int Count = 5;
    private const int MaxBeads = 60;
    private const int Samples = 160;
    private const float LandingRadius = 42f;
    private const float MinLandingScreenRadius = 26f;

    // Reticle radius in the art, without its white edge.
    private const float ArtRadius = 46f;
    private const float Radius = 22f;
    private const float MinScreenRadius = 8f;

    // Close to the camera the arc would cover the presents, so it is drawn from partway to the pointer.
    private const float ArcStart = 0.35f;

    // On a short throw the reticles are nearly at the same depth, so depth alone wouldn't tell them apart.
    private static readonly float[] MaxScreenRadius = [23f, 17f, 14.5f, 12.5f, 11f];

    // They also bunch up on screen there, so one takes at most this share of the gap to the one before it.
    private static readonly float[] MaxShareOfGap = [0f, 0.8f, 0.75f, 0.7f, 0.65f];

    private readonly SvgDrawing[] _reticles = new SvgDrawing[Count];
    private readonly (Vector2 OnScreen, float Radius)[] _taken = new (Vector2, float)[Count];
    private readonly Circle[] _beads = new Circle[MaxBeads];
    private readonly Circle[] _beadEdges = new Circle[MaxBeads];
    private SvgDrawing _landing = null!;
    private bool _isShown = true;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }

    /// <summary>star, bell or flake.</summary>
    public string Shape { get; set; } = "";

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        for (int i = 0; i < MaxBeads; i++)
        {
            _beadEdges[i] = AddBead(new Color(255, 255, 255, 120));
            _beads[i] = AddBead(new Color(Color, 190));
        }
        for (int i = 0; i < Count; i++) _reticles[i] = new SvgDrawing(Game, Game.WorldLayer);
        // On the snow, under everything that stands on it.
        _landing = new SvgDrawing(Game, Game.ShadowLayer);
    }

    public void Show(Trajectory trajectory)
    {
        SetShown(true);
        Span<Vector3> points = stackalloc Vector3[Count];
        trajectory.GetPreview(points);
        for (int i = 0; i < Count; i++)
        {
            float scale = World.ScaleAt(points[i].Z);
            float screenRadius = Math.Clamp(Radius * scale, MinScreenRadius, MaxScreenRadius[i]);
            var onScreen = OnScreen(points[i]);
            if (i > 0)
            {
                float gap = Vector2.Distance(onScreen, _taken[i - 1].OnScreen);
                screenRadius = MathF.Max(MinScreenRadius, MathF.Min(screenRadius, MaxShareOfGap[i] * gap));
            }
            _taken[i] = (onScreen, screenRadius);
            _reticles[i].Begin(points[i], screenRadius / scale / ArtRadius);
            _reticles[i].Draw(ArtLibrary.Get($"reticle-{Shape}"));
            _reticles[i].End();
        }

        var landing = points[Count - 1];
        _landing.Begin(landing with { Y = World.GroundY }, MathF.Max(LandingRadius, MinLandingScreenRadius / World.ScaleAt(landing.Z)) / 100f);
        _landing.Draw(ArtLibrary.Get($"landing-{Shape}"));
        _landing.End();
        ShowBeads(trajectory);
    }

    public void Hide() => SetShown(false);

    private void SetShown(bool isShown)
    {
        if (_isShown == isShown) return;
        _isShown = isShown;
        IsVisible = isShown;
        _landing.IsVisible = isShown;
        foreach (var reticle in _reticles) reticle.IsVisible = isShown;
    }

    /// <summary>Beads at even distances on screen, leaving out those a reticle would cover.</summary>
    private void ShowBeads(Trajectory trajectory)
    {
        float start = MathF.Min(trajectory.AimTime * ArcStart, trajectory.LandTime);
        int used = 0;
        float sinceLast = float.MaxValue;
        var previous = Vector2.Zero;
        for (int i = 0; i <= Samples && used < MaxBeads; i++)
        {
            var point = trajectory.PositionAt(start + (trajectory.LandTime - start) * i / Samples);
            float scale = World.ScaleAt(point.Z);
            var onScreen = OnScreen(point);
            if (i > 0) sinceLast += Vector2.Distance(onScreen, previous);
            previous = onScreen;

            float radius = Math.Clamp(3f * scale, 2.2f, 4.5f);
            if (sinceLast < radius * 3.4f) continue;
            sinceLast = 0f;
            if (IsUnderReticle(onScreen, radius)) continue;
            Place(_beadEdges[used], point, (radius + 1.6f) / scale);
            Place(_beads[used], point, radius / scale);
            used++;
        }
        for (int i = 0; i < MaxBeads; i++) _beads[i].IsVisible = _beadEdges[i].IsVisible = i < used;
    }

    private bool IsUnderReticle(Vector2 onScreen, float radius)
    {
        foreach (var (center, reticleRadius) in _taken)
        {
            if (Vector2.Distance(center, onScreen) < reticleRadius * 1.15f + radius) return true;
        }
        return false;
    }

    private Circle AddBead(Color color)
    {
        var bead = new Circle { Color = color, IsFilled = true, IsVisible = true };
        Add(bead, isDefaultCollision: false);
        return bead;
    }

    private static Vector2 OnScreen(Vector3 point) => new Vector2(point.X, point.Y) * World.ScaleAt(point.Z);

    private static void Place(Circle circle, Vector3 position, float radius)
    {
        circle.X = position.X;
        circle.Y = position.Y;
        circle.Z = position.Z;
        circle.Radius = radius;
    }
}
