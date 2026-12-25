using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

/// <summary>
/// A player's predicted throw: a faint dotted arc, a solid ring on the snow where it would
/// land, and a second ring around what it will hit, if anything. Every dot has its own depth, so
/// slimes and presents hide what passes behind them.
/// </summary>
public class ReticleArc : Entity
{
    private const int MaxBeads = 60;
    private const int Samples = 160;

    // The arc is only a guide. More solid than this and it hides the slime that the ring is under.
    private const float BeadOpacity = 0.4f;

    private const float MinHitScreenRadius = 20f;
    private const float HitStroke = 1.1f;

    // Nothing covers the ring around a slime.
    private const float HitSortOffset = 10000f;

    private const float LandingRadius = 42f;
    private const float MinLandingScreenRadius = 26f;

    // How flat the ring's art is, and how much its stroke adds to its radius.
    private const float LandingFlatness = 0.25f;
    private const float LandingStroke = 1.1f;

    // Close to the camera the arc would cover the presents, so it is drawn from partway to the pointer.
    private const float ArcStart = 0.35f;

    private readonly Circle[] _beads = new Circle[MaxBeads];
    private SvgDrawing _landing = null!;
    private SvgDrawing _hit = null!;
    private bool _isShown = true;

    public GameScreen Game { get; set; } = null!;
    public Color Color { get; set; }

    /// <summary>star, bell or flake.</summary>
    public string Shape { get; set; } = "";

    /// <summary>Size of the ring around a slime. Different for each player, so that rings around the same slime all show.</summary>
    public float HitRingScale { get; set; } = 1f;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        for (int i = 0; i < MaxBeads; i++) _beads[i] = AddBead(new Color(Color, BeadOpacity));
        // On the snow, under everything that stands on it.
        _landing = new SvgDrawing(Game, Game.ShadowLayer);
        _hit = new SvgDrawing(Game, Game.WorldLayer);
    }

    /// <param name="target">What the throw will hit, if any.</param>
    /// <param name="endTime">Seconds after the throw at which it hits the target or lands.</param>
    public void Show(Trajectory trajectory, ISnowballTarget? target, float endTime)
    {
        SetShown(true);

        var landing = trajectory.PositionAt(trajectory.LandTime) with { Y = World.GroundY };
        float scale = World.ScaleAt(landing.Z);
        float radius = MathF.Max(LandingRadius, MinLandingScreenRadius / scale);
        _landing.Begin(landing, radius / 100f);
        _landing.Draw(ArtLibrary.Get($"landing-{Shape}"));
        _landing.End();
        var dotsEnd = World.ToScreen(landing);
        var dotsEndRadius = radius * scale * LandingStroke * new Vector2(1f, LandingFlatness);

        _hit.IsVisible = target != null;
        if (target != null)
        {
            var center = target.VisibleCenter;
            float hitScale = World.ScaleAt(center.Z);
            float hitRadius = MathF.Max(target.VisibleRadius, MinHitScreenRadius / hitScale) * HitRingScale;
            _hit.Begin(center, hitRadius / 100f, sortOffset: HitSortOffset);
            _hit.Draw(ArtLibrary.Get($"hit-{Shape}"));
            _hit.End();
            dotsEnd = World.ToScreen(center);
            dotsEndRadius = new Vector2(hitRadius * hitScale * HitStroke);
        }

        ShowBeads(trajectory, endTime, dotsEnd, dotsEndRadius);
    }

    public void Hide() => SetShown(false);

    private void SetShown(bool isShown)
    {
        if (_isShown == isShown) return;
        _isShown = isShown;
        IsVisible = isShown;
        _landing.IsVisible = _hit.IsVisible = isShown;
    }

    /// <summary>Beads at even distances on screen, leaving out those that would touch the ring.</summary>
    private void ShowBeads(Trajectory trajectory, float endTime, Vector2 ringOnScreen, Vector2 ringRadius)
    {
        float start = MathF.Min(trajectory.AimTime * ArcStart, endTime);
        int used = 0;
        float sinceLast = float.MaxValue;
        var previous = Vector2.Zero;
        for (int i = 0; i <= Samples && used < MaxBeads; i++)
        {
            var point = trajectory.PositionAt(start + (endTime - start) * i / Samples);
            float scale = World.ScaleAt(point.Z);
            var onScreen = World.ToScreen(point);
            if (i > 0) sinceLast += Vector2.Distance(onScreen, previous);
            previous = onScreen;

            float radius = Math.Clamp(3f * scale, 2.2f, 4.5f);
            if (sinceLast < radius * 3.4f) continue;
            sinceLast = 0f;
            var fromRing = (onScreen - ringOnScreen) / (ringRadius + new Vector2(radius));
            if (fromRing.Length() < 1f) continue;
            Place(_beads[used++], point, radius / scale);
        }
        for (int i = 0; i < MaxBeads; i++) _beads[i].IsVisible = i < used;
    }

    private Circle AddBead(Color color)
    {
        var bead = new Circle { Color = color, IsFilled = true, IsVisible = true };
        Add(bead, isDefaultCollision: false);
        return bead;
    }

    private static void Place(Circle circle, Vector3 position, float radius)
    {
        circle.X = position.X;
        circle.Y = position.Y;
        circle.Z = position.Z;
        circle.Radius = radius;
    }
}
