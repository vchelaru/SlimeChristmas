using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>
/// A player's predicted throw: the drawn arc, rings along it from the pointer on, and on the snow a dot
/// under each ring and a target where it lands. Every piece has its own depth, so slimes and presents
/// hide what passes behind them.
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

    private static readonly Color HaloColor = new(20, 25, 50);

    private readonly Circle[] _rings = new Circle[Count];
    private readonly Circle[] _halos = new Circle[Count];
    private readonly Polygon[] _groundDots = new Polygon[Count - 1];
    private readonly Line[] _segments = new Line[SegmentCount];
    private Circle _dot = null!;
    private Polygon _landing = null!;
    private Polygon _landingGap = null!;
    private Polygon _landingCenter = null!;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        for (int i = 0; i < SegmentCount; i++)
        {
            _segments[i] = new Line { Color = Color, LineThickness = 3f, IsVisible = true };
            Add(_segments[i]);
        }
        for (int i = 0; i < Count; i++)
        {
            // The dark ring behind keeps the colored one readable on snow and on slimes.
            _halos[i] = new Circle { Color = HaloColor, IsVisible = true };
            _rings[i] = new Circle { Color = Color, IsVisible = true };
            Add(_halos[i]);
            Add(_rings[i]);
        }
        _dot = ShapeHelper.Circle(0f, 0f, 3f, Color);
        Add(_dot);

        // On the snow, under everything that stands on it.
        for (int i = 0; i < _groundDots.Length; i++) _groundDots[i] = AddToGround(Color.Lerp(GameScreen.ShadowColor, HaloColor, 0.45f));
        _landing = AddToGround(Color);
        _landingGap = AddToGround(Color.White);
        _landingCenter = AddToGround(Color);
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
            _halos[i].Radius = (screenRadius + 1.5f) / scale;
            // Line thickness is in pixels already.
            float thickness = i == 0 ? 3f : 2f;
            Place(_halos[i], points[i], z: 0.01f);
            Place(_rings[i], points[i], z: 0.02f);
            _halos[i].OutlineThickness = thickness + 3f;
            _rings[i].OutlineThickness = thickness;
            if (i < _groundDots.Length) PlaceOnGround(_groundDots[i], points[i], 9f, 0f);
        }
        Place(_dot, points[0], z: 0.02f);

        var landing = points[Count - 1];
        PlaceOnGround(_landing, landing, LandingRadius, 0.01f);
        PlaceOnGround(_landingGap, landing, LandingRadius * 0.72f, 0.02f);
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
            segment.X = fromAtZ.X;
            segment.Y = fromAtZ.Y;
            segment.Z = z;
            segment.EndPoint = toAtZ - fromAtZ;
            from = to;
        }
    }

    private static float ScaleAt(float z) => World.PerspectiveDistance / (World.PerspectiveDistance - z);

    private static Vector2 AtDepth(Vector3 point, float z) =>
        new Vector2(point.X, point.Y) * (ScaleAt(point.Z) / ScaleAt(z));

    private Polygon AddToGround(Color color)
    {
        var ellipse = ShapeHelper.Ellipse(0f, World.GroundY, 1f, 1f, color);
        Add(ellipse, Game.ShadowLayer);
        return ellipse;
    }

    /// <summary>Lays a flat circle on the snow below <paramref name="position"/>.</summary>
    private static void PlaceOnGround(Polygon ellipse, Vector3 position, float radius, float z)
    {
        // True flattening makes a far one a sliver, so keep it tall enough to see.
        float flattening = MathF.Max(ShapeHelper.GroundFlattening(position.Z), 0.28f);
        float shown = MathF.Max(radius, radius / LandingRadius * 24f / ScaleAt(position.Z));
        ellipse.X = position.X;
        ellipse.Y = World.GroundY;
        ellipse.Z = position.Z + z;
        ellipse.SetPoints(ShapeHelper.EllipsePoints(shown, shown * flattening));
    }

    private static void Place(Circle circle, Vector3 position, float z)
    {
        circle.X = position.X;
        circle.Y = position.Y;
        circle.Z = position.Z + z;
    }
}
