using System.Numerics;
using Apos.Shapes;
using FlatRedBall2;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using SlimeChristmas.Screens;

namespace SlimeChristmas.Entities;

/// <summary>Position is where the slime touches the ground (or the present it sits on).</summary>
public class Slime : Entity, ISnowballTarget
{
    private const float BodyHeight = 74f;
    private const float PopHeight = 90f;
    private const float KnockbackHeight = 30f;
    private const float DefeatSeconds = 0.85f;

    // The share of the defeat after which the flattened body bursts and only its clothes are left.
    private const float BurstProgress = 0.45f;

    // World units per unit of the art, in which a slime is 200 wide.
    private const float ArtScale = 0.55f;

    // World units above the lid of the present.
    private const float PawHeight = 12f;

    private readonly List<(Vector2 Offset, float Rotation, float Scale)> _stuckSnow = [];
    private readonly JellySpring _stretch = new(0.4f, stiffness: 420f, damping: 15f);

    // How far the hat trails behind the head, in art units.
    private readonly JellySpring _hatLift = new(0f, stiffness: 260f, damping: 13f);

    // Degrees that the loose ends of the clothes are turned.
    private readonly JellySpring _hatSwing = new(0f, stiffness: 190f, damping: 8f);
    private readonly JellySpring _scarfSwing = new(0f, stiffness: 260f, damping: 10f);
    private readonly JellySpring _leftArm = new(0f, stiffness: 1500f, damping: 60f);
    private readonly JellySpring _rightArm = new(0f, stiffness: 1500f, damping: 60f);

    private SlimeArt _art = null!;
    private Clothing? _hat;
    private Clothing? _scarf;
    private SvgDrawing _drawing = null!;
    private SvgDrawing _paws = null!;
    private SvgDrawing _shadow = null!;
    private float _sortOffset;

    private float _age;
    private float _secondsSinceHit = float.MaxValue;
    private float _previousHeight;
    private float _previousX;
    private float _previousTop;
    private bool _hasBurst;

    private Present? _target;
    private Vector3 _moveFrom;
    private Vector3 _moveTo;
    private float _stateSeconds;
    private float _stateDuration;
    private int _hitsLeft;
    private int _bites;

    public GameScreen Game { get; set; } = null!;
    public SlimeState State { get; private set; }

    /// <summary>Set when creating it.</summary>
    public bool IsGiant { get; set; }

    public float HitRadius => IsGiant ? Game.Tuning.Giant.HitRadius : Tuning.HitRadius;

    /// <summary>1 is a small slime as drawn.</summary>
    private float Size => Tuning.Scale * (IsGiant ? Game.Tuning.Giant.Size : 1f);

    private SlimeShape Shape => _art.Shape;
    public Present? Target => _target;
    public int HitsLeft => _hitsLeft;

    /// <summary>Where along the present it sits, so that slimes sharing one are not in the same spot.</summary>
    public float SeatX { get; private set; }

    /// <summary>How far through the current state, from 0 to 1.</summary>
    public float Progress => _stateDuration <= 0f ? 1f : MathF.Min(1f, _stateSeconds / _stateDuration);

    public bool CanBeHit => State is SlimeState.Popping or SlimeState.Resting or SlimeState.Hopping
        or SlimeState.KnockedBack or SlimeState.Chewing;

    /// <summary>Still a threat, so it counts toward the number of slimes allowed at once.</summary>
    public bool IsActive => State is not (SlimeState.Leaving or SlimeState.Defeated);

    /// <summary>Added to Z when sorting, so that slimes at the same depth are drawn one after the other.</summary>
    public float SortOffset => _sortOffset;

    public Vector3 Center => Feet + new Vector3(0f, BodyHeight * Size / 2f, 0f);
    public Vector3 PreviousCenter { get; private set; }

    /// <summary>The middle of the body as drawn. It grows when it chews.</summary>
    public Vector3 VisibleCenter => State == SlimeState.Chewing
        ? Feet + new Vector3(0f, Shape.ChewingHeight * Shape.ChewingScale * ArtScale * Size / 2f, 0f)
        : Center;

    /// <summary>The radius of a circle around the body as drawn.</summary>
    public float VisibleRadius => (State == SlimeState.Chewing && !IsGiant ? 74f : 66f) * Size;

    private Vector3 Feet
    {
        get => new(X, Y, Z);
        set => (X, Y, Z) = (value.X, value.Y, value.Z);
    }

    private float StateSpeed => State is SlimeState.Hopping or SlimeState.Resting ? Game.SlimeSpeed : 1f;

    private float PuffSize => IsGiant ? 1.6f : 1f;

    private SlimeTuning Tuning => Game.Tuning.Slime;

    public override void CustomInitialize()
    {
        Layer = Game.WorldLayer;
        Y = World.GroundY;
        _hitsLeft = IsGiant ? Game.Tuning.Giant.Hits : Tuning.Hits;

        _shadow = new SvgDrawing(Game, Game.ShadowLayer);
        _drawing = new SvgDrawing(Game, Game.WorldLayer);
        _paws = new SvgDrawing(Game, Game.WorldLayer);
        _sortOffset = Game.NextSlimeSortOffset(isBehind: IsGiant);
        _art = new SlimeArt(IsGiant ? "giant" : SlimeArt.Colors[Engine.Random.Next(SlimeArt.Colors.Length)]);
        // A hat, a scarf, or now and then both.
        int clothes = Engine.Random.Next(5);
        if (clothes >= 2) _hat = Clothing.Hat;
        if (clothes <= 2) _scarf = Engine.Random.Next(2) == 0 ? Clothing.RedScarf : Clothing.BlueScarf;
        if (IsGiant) (_hat, _scarf) = (Clothing.Star, Clothing.Lights);
        _age = Engine.Random.Between(0f, 10f);

        Enter(SlimeState.Burrowed, Tuning.WobbleSeconds);
        PreviousCenter = Center;
        UpdateVisuals(0f);
    }

    public override void CustomDestroy()
    {
        _drawing.Remove();
        _shadow.Remove();
        _paws.Remove();
    }

    public override void CustomActivity(FrameTime time)
    {
        PreviousCenter = Center;
        _stateSeconds += time.DeltaSeconds * StateSpeed;
        if (State == SlimeState.Chewing) Chew(time.DeltaSeconds);
        UpdateMovement();
        if (Progress >= 1f) FinishState();
        UpdateVisuals(time.DeltaSeconds);
    }

    /// <summary>One snowball landed. Knocks the slime back, or defeats it on the last hit.</summary>
    public void TakeHit(Vector3 impact)
    {
        AddStuckSnow(impact);
        _secondsSinceHit = 0f;
        _stretch.Kick(-9f);
        _hitsLeft--;
        if (_hitsLeft <= 0)
        {
            Enter(SlimeState.Defeated, DefeatSeconds);
            return;
        }

        _moveFrom = Feet;
        // A giant only drops to the ground where it is, unless it has to get off a present.
        float distance = IsGiant && State != SlimeState.Chewing ? 0f : Tuning.KnockbackDistance;
        _moveTo = new Vector3(X, World.GroundY, MathF.Max(Z - distance, Tuning.SpawnFarZ));
        Enter(SlimeState.KnockedBack, Tuning.KnockbackSeconds);
    }

    /// <summary>Puts the slime on the ground, out of the snow and about to hop. For scripted scenes.</summary>
    public void PlaceOnGround(float x, float z, Present? target)
    {
        SetTarget(target);
        _stretch.Reset(1f);
        Feet = new Vector3(x, World.GroundY, z);
        PreviousCenter = Center;
        Rest();
    }

    /// <summary>For scripted scenes.</summary>
    public void WearEverything() => (_hat, _scarf) = (Clothing.Hat, Clothing.RedScarf);

    /// <summary>Where <see cref="Center"/> will be, if nothing hits it and its present lasts.</summary>
    public Vector3 CenterAfter(float seconds)
    {
        float stateSeconds = _stateSeconds + seconds * StateSpeed;
        var feet = Feet;
        if (State is SlimeState.Popping or SlimeState.Hopping or SlimeState.KnockedBack)
        {
            feet = FeetAt(State, _moveFrom, _moveTo, MathF.Min(1f, stateSeconds / _stateDuration));
        }
        else if (State == SlimeState.Resting && stateSeconds > _stateDuration)
        {
            feet = FeetAt(SlimeState.Hopping, Feet, GetHopEnd(), MathF.Min(1f, (stateSeconds - _stateDuration) / Tuning.HopSeconds));
        }
        return feet + (Center - Feet);
    }

    private void Rest()
    {
        // Chosen before the hop, so that where it goes is known while it rests.
        ChooseTargetIfNone();
        Enter(SlimeState.Resting, HopRest.GetSeconds(Z, World.PresentZ, Tuning.SpawnFarZ, Tuning.NearRestSeconds, Tuning.FarRestSeconds));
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
            case SlimeState.Hopping:
            case SlimeState.KnockedBack:
                Feet = FeetAt(State, _moveFrom, _moveTo, Progress);
                break;
            case SlimeState.Chewing:
                Y = Present.TopY;
                break;
            case SlimeState.Leaving:
                Y = MathF.Max(World.GroundY, Y - 6f);
                break;
        }
    }

    private Vector3 FeetAt(SlimeState state, Vector3 from, Vector3 to, float progress)
    {
        float height = state switch
        {
            SlimeState.Popping => PopHeight,
            SlimeState.Hopping => Tuning.HopHeight,
            _ => from.Z == to.Z ? 0f : KnockbackHeight,
        };
        return Vector3.Lerp(from, to, progress) + new Vector3(0f, 4f * height * progress * (1f - progress), 0f);
    }

    private void FinishState()
    {
        switch (State)
        {
            case SlimeState.Burrowed:
                Game.SpawnPuff(Feet, 1.3f * PuffSize);
                _moveFrom = _moveTo = Feet;
                Enter(SlimeState.Popping, Tuning.PopSeconds);
                break;
            case SlimeState.Popping:
            case SlimeState.KnockedBack:
                Rest();
                break;
            case SlimeState.Resting:
                StartHop();
                break;
            case SlimeState.Hopping:
                Game.LeaveTrack(Feet, Shape.HalfWidth * ArtScale * Size);
                if (_target is { IsEaten: false } && Z == World.PresentZ) StartChewing();
                else Rest();
                break;
            case SlimeState.Leaving:
            case SlimeState.Defeated:
                Game.SpawnPuff(Feet, 1.5f * PuffSize);
                Destroy();
                break;
        }
    }

    private void StartChewing()
    {
        Enter(SlimeState.Chewing, float.PositiveInfinity);
        _bites = 0;
        PlayBites();
        _target!.TakeLandingBite();
        if (_target.IsEaten) Enter(SlimeState.Leaving, Tuning.LeaveSeconds);
    }

    /// <summary>Makes a noise each time the mouth shuts.</summary>
    private void PlayBites()
    {
        int bites = SlimePose.CountBites(_stateSeconds);
        if (bites == _bites) return;
        _bites = bites;
        Game.RequestSound(GameSound.Chomp);
    }

    /// <summary>Lasts until the present is gone or a snowball knocks the slime off.</summary>
    private void Chew(float seconds)
    {
        if (_target!.IsEaten)
        {
            // Another slime had the last bite.
            Y = World.GroundY;
            Rest();
            return;
        }
        PlayBites();
        _target.Chew(seconds);
        if (_target.IsEaten) Enter(SlimeState.Leaving, Tuning.LeaveSeconds);
    }

    private void SetTarget(Present? target)
    {
        _target = target;
        SeatX = target == null || IsGiant ? 0f : Game.ChooseSeat(this);
    }

    private void StartHop()
    {
        ChooseTargetIfNone();
        _moveFrom = Feet;
        _moveTo = GetHopEnd();
        Enter(SlimeState.Hopping, Tuning.HopSeconds);
    }

    private void ChooseTargetIfNone()
    {
        if (_target is null or { IsEaten: true }) SetTarget(Game.ChoosePresent());
    }

    /// <summary>Where a hop that starts here ends.</summary>
    private Vector3 GetHopEnd()
    {
        // With every present gone, hop in place to gloat.
        if (_target == null) return Feet;

        var goal = new Vector3(_target.X + SeatX, World.GroundY, World.PresentZ);
        var toGoal = goal - Feet;
        float distance = toGoal.Length();
        // Stretch the last hop a little rather than finish with a tiny one.
        return distance <= Tuning.HopDistance * 1.3f
            ? goal with { Y = Present.TopY }
            : Feet + toGoal * (Tuning.HopDistance / distance);
    }

    private void AddStuckSnow(Vector3 impact)
    {
        var onBody = new Vector2(impact.X - X, Y - impact.Y) / (ArtScale * Size);
        var min = new Vector2(IsGiant ? -85f : -65f, Shape.Height * -0.68f);
        var max = new Vector2(-min.X, Shape.Height * -0.14f);
        onBody = IsGiant ? SnowSpread.ChooseSpot(onBody, _stuckSnow.Select(snow => snow.Offset), min, max) : Vector2.Clamp(onBody, min, max);
        _stuckSnow.Add((onBody, Engine.Random.Between(0f, 360f), Engine.Random.Between(0.95f, 1.2f)));
    }

    private void UpdateVisuals(float seconds)
    {
        _age += seconds;
        _secondsSinceHit += seconds;
        var face = SlimePose.ChooseFace(State, Progress, _stateSeconds, _secondsSinceHit);
        _stretch.Update(SlimePose.GetTargetStretch(State, Progress, face), seconds);
        // The hat is dragged along behind the head.
        float height = Y - World.GroundY;
        _hatLift.Kick((_previousHeight - height) * 9f);
        _hatLift.Update(0f, seconds);
        _previousHeight = height;

        if (State == SlimeState.Defeated && Progress >= BurstProgress && !_hasBurst)
        {
            _hasBurst = true;
            Game.SpawnPuff(Feet, 1.5f * PuffSize);
            Game.DropStar(Center);
        }

        float tall = Math.Clamp(_stretch.Value, 0.1f, 1.5f);
        var stretch = new Vector2(1f / MathF.Sqrt(MathF.Max(tall, 0.35f)), tall);
        bool isChewing = State == SlimeState.Chewing;
        float scale = ArtScale * Size * (isChewing ? Shape.ChewingScale : 1f);

        UpdateLooseParts(height / scale, tall, scale, seconds);

        // On a present it sits on top of the lid, so it is drawn over it.
        _drawing.Begin(new Vector3(X, World.GroundY, Z), scale, sortOffset: _sortOffset + (isChewing ? Present.SortOffset : 0f));
        if (State == SlimeState.Burrowed) DrawBurrowed();
        else if (_hasBurst) DrawClothesFlyingOff();
        else DrawBody(face, stretch, -height / scale);
        DrawMound();

        // Hands on the edge of the present. Only the front slime at a present reaches in front of it; the
        // hands of one behind belong behind the front slime's body.
        bool isFront = isChewing && Game.IsFrontAtPresent(this);
        if (isChewing && !isFront) DrawPaws(_drawing, face, -(height + PawHeight) / scale);
        _drawing.End();

        _paws.IsVisible = isFront;
        if (isFront)
        {
            _paws.Begin(new Vector3(X, Y + PawHeight, Z), scale, sortOffset: Present.SortOffset * 3f);
            DrawPaws(_paws, face, 0f);
            _paws.End();
        }

        float halfWidth = Shape.HalfWidth * ArtScale * Size;
        float shadowWidth = halfWidth * 1.15f * stretch.X * (1f - 0.35f * MathF.Min(1f, height / 200f));
        if (State == SlimeState.Burrowed) shadowWidth = halfWidth * (0.4f + Progress);
        if (_hasBurst) shadowWidth = halfWidth * (1.05f - Progress);
        _shadow.Begin(new Vector3(X, World.GroundY, Z), shadowWidth / 100f);
        _shadow.Draw(ArtLibrary.Get("shadow"));
        _shadow.End();
    }

    /// <summary>Drags the arms and the loose ends of the clothes along behind the body.</summary>
    /// <param name="feetHeight">Height of the feet above the ground in art units.</param>
    private void UpdateLooseParts(float feetHeight, float tall, float scale, float seconds)
    {
        float top = feetHeight + Shape.Height * tall;
        if (seconds > 0f)
        {
            float swing = SlimePose.GetSwing((top - _previousTop) / seconds, (X - _previousX) / scale / seconds);
            _hatSwing.Update(swing, seconds);
            _scarfSwing.Update(swing * 0.8f, seconds);
        }
        _previousTop = top;
        _previousX = X;
        _leftArm.Update(SlimePose.GetArmAngle(State, Progress, _secondsSinceHit, _age, -1), seconds);
        _rightArm.Update(SlimePose.GetArmAngle(State, Progress, _secondsSinceHit, _age, 1), seconds);
    }

    /// <param name="feet">Y of the feet in art units, where the ground is 0 and up is negative.</param>
    private void DrawBody(SlimeFace face, Vector2 stretch, float feet)
    {
        bool isChewing = State == SlimeState.Chewing;
        float artHeight = isChewing ? Shape.ChewingHeight : Shape.Height;
        float lean = State switch
        {
            SlimeState.Hopping => Math.Clamp((_moveTo.X - _moveFrom.X) * 0.04f, -8f, 8f) * MathF.Cos(Progress * MathF.PI),
            SlimeState.KnockedBack => 14f * MathF.Sin(Progress * MathF.PI * 2f),
            SlimeState.Chewing => 3f * MathF.Sin(_stateSeconds * 11f),
            SlimeState.Defeated => 6f * MathF.Sin(_stateSeconds * 50f),
            _ => 0f,
        };
        var (sin, cos) = MathF.SinCos(lean * MathF.PI / 180f);

        // Leans the body around its feet.
        void Draw(ShapeSvg svg, float x, float y, float rotation, float scaleX, float scaleY) =>
            _drawing.Draw(svg, x * cos - y * sin, feet + x * sin + y * cos, rotation + lean, scaleX, scaleY);

        Vector2 Lean(float x, float y) => new(x * cos - y * sin, feet + x * sin + y * cos);

        void DrawArm(float side, float angle)
        {
            var (up, outward) = MathF.SinCos(angle * MathF.PI / 180f);
            Draw(_art.Arm, side * (Shape.ArmX * stretch.X + 30f * outward), -62f * stretch.Y - 34f * up, -side * angle, 1f, 1f);
        }

        if (!isChewing)
        {
            DrawArm(-1f, _leftArm.Value);
            DrawArm(1f, _rightArm.Value);
        }
        Draw(isChewing ? _art.BigBody : _art.Body, 0f, 0f, 0f, stretch.X, stretch.Y);

        void DrawScarf() => _scarf?.Draw(_drawing, Lean(0f, 4f * stretch.Y), lean, stretch, endScale: 1f, _scarfSwing.Value);

        // The lights go under the face, which they would otherwise cross while it chews.
        if (IsGiant) DrawScarf();
        // The face follows the body but keeps its proportions.
        float faceScale = MathF.Min(1f, stretch.Y * 1.25f);
        // While it rests it looks to one side and then the other.
        float glance = State == SlimeState.Resting ? 15f * SlimePose.GetGlance(Progress) : 0f;
        Draw(_art.GetFace(face), glance, isChewing ? 0f : -82f * stretch.Y, 0f, faceScale, faceScale);
        if (!IsGiant) DrawScarf();
        if (_hat != null)
        {
            float wobble = Math.Clamp(_hatLift.Value, -14f, 26f);
            _hat.Draw(_drawing, Lean(0f, -artHeight * stretch.Y + 14f - MathF.Max(0f, wobble)), lean - 8f - wobble * 0.5f, 0.86f, _hatSwing.Value);
        }
        // Snow stuck to it turns with the face.
        foreach (var (offset, rotation, snowScale) in _stuckSnow)
            Draw(ArtLibrary.Get("splat"), glance + offset.X * stretch.X, offset.Y * stretch.Y * artHeight / Shape.Height, rotation, snowScale, snowScale);
    }

    /// <summary>Before it comes out, a bit of the hat or two hands show above the shivering snow.</summary>
    private void DrawBurrowed()
    {
        float peek = Math.Clamp((Progress - 0.45f) / 0.4f, 0f, 1f);
        if (peek <= 0f) return;
        float sway = MathF.Sin(_stateSeconds * 14f);
        if (_hat != null)
        {
            _hat.Draw(_drawing, new Vector2(0f, 30f - 34f * peek), sway * 5f, 0.6f, -sway * 12f);
            return;
        }
        _drawing.Draw(_art.Arm, -34f, 10f - 46f * peek, 70f + sway * 12f);
        _drawing.Draw(_art.Arm, 34f, 10f - 46f * peek, -70f + sway * 12f);
    }

    private void DrawMound()
    {
        var mound = ArtLibrary.Get("mound");
        if (State == SlimeState.Burrowed)
        {
            // Snow piles up and shivers before the slime comes out.
            _drawing.Draw(mound, MathF.Sin(_stateSeconds * 38f) * 8f * Progress, 0f, 0f, 0.35f + 0.65f * Progress);
        }
        else if (State == SlimeState.Popping && Progress < 1f)
        {
            _drawing.Draw(mound, scale: MathF.Min(1f, (1f - Progress) * 3f) * 1.05f);
        }
        else if (State == SlimeState.Leaving && Progress > SlimePose.SinkStart)
        {
            _drawing.Draw(mound, scale: MathF.Min(1f, (Progress - SlimePose.SinkStart) * 6f) * 1.05f);
        }
    }

    private void DrawClothesFlyingOff()
    {
        float along = (Progress - BurstProgress) / (1f - BurstProgress);
        float up = 4f * 190f * along * (1f - along);
        _hat?.Draw(_drawing, new Vector2(30f * along, -20f - up), 360f * along, 0.86f, -50f * along);
        _scarf?.Draw(_drawing, new Vector2(-20f * along, -up * 0.6f), -180f * along, 0.9f, 50f * along);
    }

    private void DrawPaws(SvgDrawing drawing, SlimeFace face, float y)
    {
        y += face == SlimeFace.MouthOpen ? -5f : 3f;
        float x = Shape.HalfWidth * 0.58f;
        drawing.Draw(_art.Arm, -x, y, -8f);
        drawing.Draw(_art.Arm, x, y, 8f);
    }
}
