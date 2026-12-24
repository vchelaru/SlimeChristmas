using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Collision;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Entities;

public enum SlimeState { Burrowed, Popping, Resting, Hopping, KnockedBack, Chewing, Leaving, Defeated }

/// <summary>Position is where the slime touches the ground (or the present it sits on).</summary>
public class Slime : Entity
{
    private const float HalfWidth = 55f;
    private const float BodyHeight = 74f;
    private const float PopHeight = 90f;
    private const float DefeatSeconds = 0.35f;

    private static readonly Color BodyColor = new(96, 205, 150);
    private static readonly Color OutlineColor = new(38, 110, 88);
    private static readonly Color ShadowColor = new(126, 151, 197);
    private static readonly Vector2[] BodyPoints = CreateBodyPoints(HalfWidth, BodyHeight);
    private static readonly Vector2[] OutlinePoints = CreateBodyPoints(HalfWidth + 4f, BodyHeight + 4f);
    private static readonly Vector2[] HatPoints = [new(-30f, 62f), new(30f, 62f), new(20f, 78f), new(26f, 104f), new(-6f, 88f)];

    private readonly List<(Circle Circle, Vector2 Offset)> _circles = [];
    private Polygon _outline = null!;
    private Polygon _body = null!;
    private Polygon _hat = null!;
    private Circle _mouth = null!;
    private Polygon _shadow = null!;
    private Polygon _mound = null!;

    private Present? _target;
    private Vector3 _moveFrom;
    private Vector3 _moveTo;
    private float _stateSeconds;
    private float _stateDuration;
    private int _hitsLeft;

    public GameScreen Game { get; set; } = null!;
    public SlimeState State { get; private set; }
    public Present? Target => _target;

    /// <summary>How far through the current state, from 0 to 1.</summary>
    public float Progress => _stateDuration <= 0f ? 1f : MathF.Min(1f, _stateSeconds / _stateDuration);

    public bool CanBeHit => State is SlimeState.Popping or SlimeState.Resting or SlimeState.Hopping
        or SlimeState.KnockedBack or SlimeState.Chewing;

    /// <summary>Still a threat, so it counts toward the number of slimes allowed at once.</summary>
    public bool IsActive => State is not (SlimeState.Leaving or SlimeState.Defeated);

    public Vector3 Center => Feet + new Vector3(0f, BodyHeight / 2f, 0f);
    public Vector3 PreviousCenter { get; private set; }

    private Vector3 Feet
    {
        get => new(X, Y, Z);
        set => (X, Y, Z) = (value.X, value.Y, value.Z);
    }

    private SlimeTuning Tuning => Game.Tuning.Slime;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        Y = World.GroundY;
        _hitsLeft = Tuning.Hits;

        _shadow = ShapeHelper.Ellipse(0f, 0f, HalfWidth, 1f, ShadowColor);
        Add(_shadow, Game.ShadowLayer);
        _mound = ShapeHelper.Ellipse(0f, 0f, HalfWidth, 20f, new Color(250, 252, 255));
        Add(_mound, Game.WorldLayer);

        _outline = ShapeHelper.Polygon(OutlinePoints, OutlineColor);
        _body = ShapeHelper.Polygon(BodyPoints, BodyColor, z: 0.01f);
        _hat = ShapeHelper.Polygon(HatPoints, new Color(214, 48, 58), z: 0.02f);
        Add(_outline);
        Add(_body);
        Add(_hat);
        for (int i = -2; i <= 2; i++) AddCircle(i * 14f, 64f, 9f, Color.White, z: 0.03f);
        AddCircle(28f, 104f, 10f, Color.White, z: 0.03f);
        foreach (float side in new[] { -1f, 1f })
        {
            AddCircle(side * 19f, 42f, 11f, Color.White, z: 0.03f);
            AddCircle(side * 18f, 40f, 6f, new Color(25, 30, 50), z: 0.04f);
            AddCircle(side * 34f, 25f, 6f, new Color(244, 150, 170), z: 0.03f);
        }
        _mouth = AddCircle(0f, 24f, 6f, new Color(90, 25, 50), z: 0.03f);

        Enter(SlimeState.Burrowed, Tuning.WobbleSeconds);
        PreviousCenter = Center;
        UpdateVisuals();
    }

    public override void CustomActivity(FrameTime time)
    {
        PreviousCenter = Center;
        _stateSeconds += time.DeltaSeconds * (State is SlimeState.Hopping or SlimeState.Resting ? Game.SlimeSpeed : 1f);
        UpdateMovement();
        if (Progress >= 1f) FinishState();
        UpdateVisuals();
    }

    /// <summary>One snowball landed. Knocks the slime back, or defeats it on the last hit.</summary>
    public void TakeHit(Vector3 impact)
    {
        AddStuckSnow(impact);
        _hitsLeft--;
        if (_hitsLeft <= 0)
        {
            Enter(SlimeState.Defeated, DefeatSeconds);
            return;
        }

        _moveFrom = Feet;
        _moveTo = new Vector3(X, World.GroundY, MathF.Max(Z - Tuning.KnockbackDistance, Tuning.SpawnFarZ));
        Enter(SlimeState.KnockedBack, Tuning.KnockbackSeconds);
    }

    /// <summary>Puts the slime on the ground, out of the snow and about to hop. For scripted scenes.</summary>
    public void PlaceOnGround(float x, float z, Present? target)
    {
        _target = target;
        Feet = new Vector3(x, World.GroundY, z);
        PreviousCenter = Center;
        Enter(SlimeState.Resting, Tuning.HopRestSeconds);
    }

    private void Enter(SlimeState state, float duration)
    {
        State = state;
        _stateSeconds = 0f;
        _stateDuration = duration;
    }

    private void UpdateMovement()
    {
        switch (State)
        {
            case SlimeState.Popping:
                Y = World.GroundY + Arc(PopHeight);
                break;
            case SlimeState.Hopping:
                Feet = Vector3.Lerp(_moveFrom, _moveTo, Progress) + new Vector3(0f, Arc(Tuning.HopHeight), 0f);
                break;
            case SlimeState.KnockedBack:
                Feet = Vector3.Lerp(_moveFrom, _moveTo, Progress) + new Vector3(0f, Arc(30f), 0f);
                break;
            case SlimeState.Chewing when _target is { IsEaten: false }:
                Y = _target.TopY;
                break;
            case SlimeState.Leaving:
                Y = MathF.Max(World.GroundY, Y - 6f);
                break;
        }
    }

    private float Arc(float height) => 4f * height * Progress * (1f - Progress);

    private void FinishState()
    {
        switch (State)
        {
            case SlimeState.Burrowed:
                Game.SpawnPuff(Feet, 1.3f);
                Enter(SlimeState.Popping, Tuning.PopSeconds);
                break;
            case SlimeState.Popping:
            case SlimeState.KnockedBack:
                Enter(SlimeState.Resting, Tuning.HopRestSeconds);
                break;
            case SlimeState.Resting:
                StartHop();
                break;
            case SlimeState.Hopping:
                if (_target is { IsEaten: false } && Z == World.PresentZ) Enter(SlimeState.Chewing, Tuning.ChewSeconds);
                else Enter(SlimeState.Resting, Tuning.HopRestSeconds);
                break;
            case SlimeState.Chewing:
                // Another slime may have finished this present first.
                if (_target is { IsEaten: false })
                {
                    _target.Eat();
                    Game.SpawnPuff(Feet, 1.5f);
                    Enter(SlimeState.Leaving, Tuning.LeaveSeconds);
                }
                else
                {
                    Y = World.GroundY;
                    Enter(SlimeState.Resting, Tuning.HopRestSeconds);
                }
                break;
            case SlimeState.Leaving:
            case SlimeState.Defeated:
                Game.SpawnPuff(Feet, 1.5f);
                Destroy();
                break;
        }
    }

    private void StartHop()
    {
        if (_target is null or { IsEaten: true }) _target = Game.ChoosePresent();

        _moveFrom = Feet;
        _moveTo = Feet;
        // With every present gone, hop in place to gloat.
        if (_target != null)
        {
            var goal = new Vector3(_target.X, World.GroundY, World.PresentZ);
            var toGoal = goal - Feet;
            float distance = toGoal.Length();
            // Stretch the last hop a little rather than finish with a tiny one.
            _moveTo = distance <= Tuning.HopDistance * 1.3f
                ? goal with { Y = _target.TopY }
                : Feet + toGoal * (Tuning.HopDistance / distance);
        }
        Enter(SlimeState.Hopping, Tuning.HopSeconds);
    }

    private void AddStuckSnow(Vector3 impact)
    {
        float x = Math.Clamp(impact.X - X, -HalfWidth * 0.65f, HalfWidth * 0.65f);
        float y = Math.Clamp(impact.Y - Y, BodyHeight * 0.15f, BodyHeight * 0.75f);
        AddCircle(x, y, 15f, Color.White, z: 0.05f);
        AddCircle(x + 13f, y - 6f, 10f, new Color(235, 243, 252), z: 0.05f);
        AddCircle(x - 12f, y - 7f, 11f, new Color(235, 243, 252), z: 0.05f);
        AddCircle(x + 2f, y - 14f, 9f, Color.White, z: 0.05f);
    }

    private Circle AddCircle(float x, float y, float radius, Color color, float z)
    {
        var circle = ShapeHelper.Circle(x, y, radius, color, z);
        _circles.Add((circle, new Vector2(x, y)));
        Add(circle);
        return circle;
    }

    private void UpdateVisuals()
    {
        bool isBuried = State == SlimeState.Burrowed;
        var stretch = GetStretch();

        SetPoints(_outline, OutlinePoints, stretch);
        SetPoints(_body, BodyPoints, stretch);
        SetPoints(_hat, HatPoints, stretch);
        foreach (var (circle, offset) in _circles)
        {
            circle.X = offset.X * stretch.X;
            circle.Y = offset.Y * stretch.Y;
            circle.IsVisible = !isBuried;
        }
        _outline.IsVisible = _body.IsVisible = _hat.IsVisible = !isBuried;
        _mouth.Radius = State == SlimeState.Chewing ? 10f + 7f * MathF.Sin(_stateSeconds * 22f) : 6f;

        // Snow piles up and shivers before the slime comes out.
        _mound.IsVisible = isBuried;
        if (isBuried)
        {
            float growth = 0.4f + 0.6f * Progress;
            _mound.X = MathF.Sin(_stateSeconds * 38f) * 7f * Progress;
            _mound.SetPoints(ShapeHelper.EllipsePoints(HalfWidth * 1.2f * growth, 34f * growth));
        }

        float height = Y - World.GroundY;
        float shadowWidth = HalfWidth * 1.15f * stretch.X * (1f - 0.35f * MathF.Min(1f, height / 200f));
        if (isBuried) shadowWidth = HalfWidth * 1.4f;
        _shadow.Y = World.GroundY - Y;
        _shadow.SetPoints(ShapeHelper.EllipsePoints(shadowWidth, shadowWidth * MathF.Max(0.2f, ShapeHelper.GroundFlattening(Z))));
    }

    /// <summary>Squash and stretch: above 1 in Y is tall and thin.</summary>
    private Vector2 GetStretch()
    {
        float tall = State switch
        {
            SlimeState.Popping => 0.4f + 0.6f * MathF.Min(1f, Progress * 3f) + 0.25f * MathF.Sin(Progress * MathF.PI),
            SlimeState.Resting => 1f - 0.3f * MathF.Sin(Progress * MathF.PI),
            SlimeState.Hopping => 1f + 0.18f * MathF.Abs(MathF.Cos(Progress * MathF.PI)) - 0.05f,
            SlimeState.KnockedBack => 0.8f,
            SlimeState.Chewing => 1f + 0.12f * MathF.Sin(_stateSeconds * 22f),
            _ => 1f,
        };
        if (State is SlimeState.Defeated or SlimeState.Leaving)
        {
            // Melt into the snow.
            float left = MathF.Max(0.05f, 1f - Progress);
            return new Vector2(1f + 0.4f * Progress, left);
        }
        return new Vector2(1f / MathF.Sqrt(tall), tall);
    }

    private static void SetPoints(Polygon polygon, Vector2[] points, Vector2 stretch) =>
        polygon.SetPoints(points.Select(point => point * stretch));

    private static Vector2[] CreateBodyPoints(float halfWidth, float height)
    {
        const int Count = 18;
        float bottom = height * 0.28f;
        var points = new List<Vector2>();
        for (int i = 0; i <= Count; i++)
        {
            var (sin, cos) = MathF.SinCos(MathF.PI * i / Count);
            points.Add(new Vector2(cos * halfWidth, bottom + sin * (height - bottom)));
        }
        points.Add(new Vector2(-halfWidth * 0.93f, bottom * 0.3f));
        points.Add(new Vector2(-halfWidth * 0.75f, 0f));
        points.Add(new Vector2(halfWidth * 0.75f, 0f));
        points.Add(new Vector2(halfWidth * 0.93f, bottom * 0.3f));
        return points.ToArray();
    }
}
