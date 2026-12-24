using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>
/// A player's predicted throw: the drawn arc, rings along it from the pointer on, and a target on the snow
/// where it lands. Every piece has its own depth, so slimes and presents hide what passes behind them, and
/// all of it is see-through, so players' arcs blend where they cross.
/// </summary>
public class ReticleArc : Entity
{
    private const int Count = 5;
    private const int SegmentCount = 28;
    private const float Radius = 12f;
    private const float MinScreenRadius = 5f;
    private const float LandingRadius = 42f;

    // Close to the camera the arc would cover the presents, so it is drawn from partway to the pointer.
    private const float ArcStart = 0.35f;

    // On a short throw the rings are nearly at the same depth, so depth alone wouldn't tell them apart.
    private static readonly float[] MaxScreenRadius = [18f, 12f, 9.5f, 7.5f, 5.5f];

    // They also bunch up on screen there, so a ring takes at most this share of the gap to the one before it.
    private static readonly float[] MaxShareOfGap = [0f, 0.65f, 0.58f, 0.5f, 0.42f];

    private const int Alpha = 165;
    private const int LandingAlpha = 100;
    private const float LineThickness = 3f;

    private readonly Circle[] _rings = new Circle[Count];
    private readonly Line[] _segments = new Line[SegmentCount];
    private Circle _dot = null!;
    private Line _landing = null!;
    private Line _landingCenter = null!;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        var color = new Color(Color, Alpha);
        for (int i = 0; i < SegmentCount; i++)
        {
            _segments[i] = new Line { Color = color, LineThickness = LineThickness, IsVisible = true };
            Add(_segments[i]);
        }
        for (int i = 0; i < Count; i++)
        {
            _rings[i] = new Circle { Color = color, IsVisible = true };
            Add(_rings[i]);
        }
        _dot = ShapeHelper.Circle(0f, 0f, 3f, color);
        Add(_dot);

        // On the snow, under everything that stands on it.
        _landing = AddToGround(new Color(Color, LandingAlpha));
        _landingCenter = AddToGround(color);
    }

    public void Show(Trajectory trajectory)
    {
        ShowArc(trajectory);

        Span<Vector3> points = stackalloc Vector3[Count];
        trajectory.GetPreview(points);
        var previousOnScreen = Vector2.Zero;
        for (int i = 0; i < Count; i++)
        {
            float scale = ScaleAt(points[i].Z);
            float screenRadius = Math.Clamp(Radius * scale, MinScreenRadius, MaxScreenRadius[i]);
            var onScreen = new Vector2(points[i].X, points[i].Y) * scale;
            if (i > 0) screenRadius = MathF.Min(screenRadius, MaxShareOfGap[i] * Vector2.Distance(onScreen, previousOnScreen));
            previousOnScreen = onScreen;
            _rings[i].Radius = screenRadius / scale;
            // Line thickness is in pixels already.
            _rings[i].OutlineThickness = i == 0 ? 5f : 4f;
            Place(_rings[i], points[i], z: 0.02f);
        }
        Place(_dot, points[0], z: 0.02f);

        var landing = points[Count - 1];
        PlaceOnGround(_landing, landing, LandingRadius, 0.01f);
        PlaceOnGround(_landingCenter, landing, LandingRadius * 0.36f, 0.03f);
    }

    private void ShowArc(Trajectory trajectory)
    {
        float start = MathF.Min(trajectory.AimTime * ArcStart, trajectory.LandTime);
        var from = trajectory.PositionAt(start);
        for (int i = 0; i < SegmentCount; i++)
        {
            var to = trajectory.PositionAt(start + (trajectory.LandTime - start) * (i + 1) / SegmentCount);
            float z = (from.Z + to.Z) / 2f;
            // A line has one depth, so put its ends where the arc's own points appear on screen.
            var fromAtZ = AtDepth(from, z);
            var toAtZ = AtDepth(to, z);
            var segment = _segments[i];
            // Its rounded ends reach past its points. Pull them in, or the overlaps show as a string of beads.
            var along = toAtZ - fromAtZ;
            float length = along.Length();
            var inset = length > 0f ? along * MathF.Min(0.45f, LineThickness * 0.33f / ScaleAt(z) / length) : Vector2.Zero;
            segment.X = fromAtZ.X + inset.X;
            segment.Y = fromAtZ.Y + inset.Y;
            segment.Z = z;
            segment.EndPoint = along - 2f * inset;
            from = to;
        }
    }

    private static float ScaleAt(float z) => World.PerspectiveDistance / (World.PerspectiveDistance - z);

    private static Vector2 AtDepth(Vector3 point, float z) =>
        new Vector2(point.X, point.Y) * (ScaleAt(point.Z) / ScaleAt(z));

    private Line AddToGround(Color color)
    {
        var disc = new Line { Y = World.GroundY, Color = color, IsVisible = true };
        Add(disc, Game.ShadowLayer);
        return disc;
    }

    /// <summary>Lays a flat disc on the snow below <paramref name="position"/>.</summary>
    /// <remarks>A thick line with round ends: a see-through polygon blends unevenly where its triangles meet.</remarks>
    private static void PlaceOnGround(Line disc, Vector3 position, float radius, float z)
    {
        // True flattening makes a far one a sliver, so keep it tall enough to see.
        float flattening = MathF.Max(ShapeHelper.GroundFlattening(position.Z), 0.28f);
        float scale = ScaleAt(position.Z);
        float shown = MathF.Max(radius, radius / LandingRadius * 24f / scale);
        float halfLength = shown * (1f - flattening);
        disc.LineThickness = 2f * shown * flattening * scale;
        disc.X = position.X - halfLength;
        disc.EndPoint = new Vector2(2f * halfLength, 0f);
        disc.Z = position.Z + z;
    }

    private static void Place(Circle circle, Vector3 position, float z)
    {
        circle.X = position.X;
        circle.Y = position.Y;
        circle.Z = position.Z + z;
    }
}
