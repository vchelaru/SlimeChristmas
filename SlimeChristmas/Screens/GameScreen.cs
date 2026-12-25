using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using FlatRedBall2;
using FlatRedBall2.IO;
using FlatRedBall2.Rendering;
using Microsoft.Xna.Framework.Audio;
using SlimeChristmas.Entities;
using SlimeChristmas.Input;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Screens;

public partial class GameScreen : Screen
{
    private const string TuningFile = "tuning.json";
    private const string BestTimesKey = "best-times.json";

    // Long enough that a throw in progress when the last present goes doesn't restart the game.
    private const float RestartDelaySeconds = 0.7f;

    private static readonly float[] SeatX = [0f, -44f, 44f];

    private readonly PlayerSlot[] _players = new PlayerSlot[3];
    private readonly List<Present> _presents = [];
    private Factory<Slime> _slimes = null!;
    private Factory<Snowball> _snowballs = null!;
    private Factory<PowerStar> _powerStars = null!;
    private Factory<Puff> _puffs = null!;
    private Factory<Track> _tracks = null!;
    private Snowfall _snowfall = null!;
    private Hud _hud = null!;
    private readonly FrameSound _frameSound = new();
    private Dictionary<GameSound, SoundEffect> _sounds = null!;

    private bool _isSpawning = true;
    private bool _isGameOver;
    private float _spawnTimer;
    private float _powerStarTimer;
    private float _survivedSeconds;
    private float _gameOverSeconds;
    private int _slimeCount;

    public Layer TrackLayer { get; } = new("Tracks");
    public Layer ShadowLayer { get; } = new("Shadows");
    public Layer WorldLayer { get; } = new("World");

    public RemoteHub Remotes { get; set; } = null!;

    /// <summary>Played with every connected Wii remote, or else with the mouse by one player.</summary>
    public bool UsesRemotes { get; set; }

    public Tuning Tuning { get; private set; } = null!;

    /// <summary>Hop speed relative to the start of the game.</summary>
    public float SlimeSpeed => Difficulty.At(_survivedSeconds, Tuning.Ramp).SpeedMultiplier;

    public override void CustomInitialize()
    {
        Camera.PerspectiveDistance = World.PerspectiveDistance;
        Camera.VanishingPoint = new Vector2(0.5f, World.HorizonFromTop);

        Tuning = ReadTuning();
        ApplyVolume();
        WatchContentDirectory("Content", path => { if (path == TuningFile) ReloadTuning(); });
        // The reticle sits exactly under the pointer and replaces it.
        Engine.Game.IsMouseVisible = false;
        _spawnTimer = Tuning.Ramp.FirstSpawnSeconds;

        _snowfall = Scenery.AddBackground(this);
        Layers.Add(TrackLayer);
        Layers.Add(ShadowLayer);
        Layers.Add(WorldLayer);
        Scenery.AddForeground(this);
        _hud = new Hud(this);
        _sounds = Enum.GetValues<GameSound>().ToDictionary(sound => sound, sound => LoadSound(sound.ToString().ToLowerInvariant()));

        _slimes = new Factory<Slime>(this);
        _snowballs = new Factory<Snowball>(this);
        _powerStars = new Factory<PowerStar>(this);
        _powerStarTimer = GetPowerStarWait();
        _puffs = new Factory<Puff>(this);
        _tracks = new Factory<Track>(this);
        CreatePresents();
        CreatePlayers();
        RegisterScenes();
    }

    public override void CustomActivity(FrameTime time)
    {
        float seconds = time.DeltaSeconds;

        Remotes.Update(seconds, Tuning.Remote);
        if (!_isGameOver && _players.Any(player => player.Input?.WasPausePressed == true)) TogglePause();
        if (IsPaused) return;

        _snowfall.Update(seconds);
        ResolveSnowballs();
        UpdatePlayers(seconds);
        if (_frameSound.Take() is { } sound) Engine.Audio.Play(_sounds[sound]);
        _presents.RemoveAll(present => present.IsEaten);

        if (_isGameOver)
        {
            _gameOverSeconds += seconds;
            return;
        }

        _survivedSeconds += seconds;
        _hud.ShowTime(_survivedSeconds);
        if (_presents.Count == 0) EndGame();
        else if (_isSpawning) UpdateSpawning(seconds);
    }

    private void TogglePause()
    {
        if (IsPaused)
        {
            UnpauseThisScreen();
            Engine.Audio.ResumeSong();
        }
        else
        {
            PauseThisScreen();
            Engine.Audio.PauseSong();
        }
        _hud.ShowPaused(IsPaused);
    }

    /// <summary>The present the fewest slimes are after, or null when none are left.</summary>
    public Present? ChoosePresent()
    {
        var options = _presents.Where(present => !present.IsEaten)
            .GroupBy(present => _slimes.Count(slime => slime.IsActive && slime.Target == present))
            .MinBy(group => group.Key)?.ToList();
        return options?[Engine.Random.Next(options.Count)];
    }

    /// <summary>A sort offset no other slime on screen has. All of them stay below <see cref="Present.SortOffset"/>.</summary>
    /// <param name="isBehind">Behind all others at the same depth, for one so big that it would hide them.</param>
    public float NextSlimeSortOffset(bool isBehind) => Present.SortOffset * (isBehind ? 0.5f : 1 + _slimeCount++ % 64) / 66f;

    /// <summary>The first place at the slime's present that no other slime going for it has taken.</summary>
    public float ChooseSeat(Slime slime)
    {
        var taken = _slimes.Instances.Where(other => other != slime && other.IsActive && other.Target == slime.Target).Select(other => other.SeatX);
        float[] free = SeatX.Except(taken).ToArray();
        return free.Length > 0 ? free[0] : SeatX[0];
    }

    /// <summary>Whether no other slime chewing the same present is drawn over this one.</summary>
    public bool IsFrontAtPresent(Slime slime) => _slimes.Instances.All(other =>
        other.State != SlimeState.Chewing || other.Target != slime.Target || other.SortOffset <= slime.SortOffset);

    /// <summary>Plays it this frame, unless something more important sounds.</summary>
    public void RequestSound(GameSound sound) => _frameSound.Request(sound);

    /// <summary>Marks the snow where a slime landed.</summary>
    public void LeaveTrack(Vector3 position, float halfWidth) => _tracks.Create(track =>
    {
        track.Game = this;
        track.X = position.X;
        track.Z = position.Z;
        track.HalfWidth = halfWidth;
    });

    /// <param name="art">What flies around. Snow when not given.</param>
    public void SpawnPuff(Vector3 position, float size, string art = "snow-clump")
    {
        var puff = _puffs.Create(p => { p.Game = this; p.Size = size; p.Art = art; });
        puff.X = position.X;
        puff.Y = position.Y;
        // In front of whatever it hit.
        puff.Z = position.Z + 1f;
    }

    private SoundEffect LoadSound(string name)
    {
        using var stream = TitleContent.OpenStream($"Content/Audio/{name}.wav");
        var sound = SoundEffect.FromStream(stream);
        Engine.Content.Track(sound);
        return sound;
    }

    public static Tuning ReadTuning()
    {
        using var stream = TitleContent.OpenStream("Content/" + TuningFile);
        return Tuning.FromJson(stream);
    }

    private void ApplyVolume() => (Engine.Audio.MusicVolume, Engine.Audio.SoundVolume) = (Tuning.Audio.MusicVolume, Tuning.Audio.SoundVolume);

    private void ReloadTuning()
    {
        try
        {
            Tuning = ReadTuning();
            ApplyVolume();
        }
        catch (JsonException exception)
        {
            // Saved mid-edit: keep playing with the previous values.
            Debug.WriteLine($"{TuningFile}: {exception.Message}");
        }
    }

    private void CreatePresents()
    {
        var presents = new Factory<Present>(this);
        for (int i = 0; i < World.PresentX.Length; i++)
        {
            _presents.Add(presents.Create(present =>
            {
                present.Game = this;
                present.X = World.PresentX[i];
                present.Color = World.PresentColors[i];
            }));
        }
    }

    private void CreatePlayers()
    {
        var reticles = new Factory<ReticleArc>(this);
        Color[] colors = [new(242, 48, 76), new(18, 161, 80), new(34, 114, 240)];
        IAimInput?[] inputs = UsesRemotes ? [.. Remotes.Seats] : [new MouseAimInput(Engine.Input.Cursor, Camera), null, null];
        for (int i = 0; i < _players.Length; i++)
        {
            var color = colors[i];
            string shape = PlayerSlot.Shapes[i];
            float ringScale = 1f + 0.16f * i;
            _players[i] = new PlayerSlot(color, seat: i - 1f, inputs[i])
            {
                Reticles = reticles.Create(arc => { arc.Game = this; arc.Color = color; arc.Shape = shape; arc.HitRingScale = ringScale; }),
            };
        }
    }

    private void UpdatePlayers(float seconds)
    {
        bool isAlone = _players.Count(player => player.IsConnected) == 1;
        for (int i = 0; i < _players.Length; i++)
        {
            var player = _players[i];
            _hud.ShowRapidFire(i, player.IsConnected && !_isGameOver ? player.RapidSeconds : 0f, Tuning.PowerStar.RapidFireSeconds, player.Color, isAlone ? 0f : (i - 1) * 290f);
            if (!player.IsConnected)
            {
                player.Reticles.Hide();
                continue;
            }

            if (_isGameOver && _gameOverSeconds >= RestartDelaySeconds && player.Input!.WasFirePressed) RestartScreen();
            bool isThrowing = player.TryThrow(seconds, Tuning);
            if (!player.Input!.IsAiming)
            {
                player.Reticles.Hide();
                continue;
            }

            var trajectory = player.GetTrajectory(isAlone, Tuning.Throw);
            var target = PredictHit(trajectory, out float endTime);
            player.Reticles.Show(trajectory, target, endTime);

            if (isThrowing && !_isGameOver)
            {
                _frameSound.Request(GameSound.Throw);
                _snowballs.Create(ball =>
                {
                    ball.Game = this;
                    ball.Player = player;
                    ball.Flight = new SnowballFlight(trajectory);
                    ball.Radius = Tuning.Throw.SnowballRadius;
                    ball.AimPlaneZ = Tuning.Throw.AimPlaneZ;
                });
            }
        }
    }

    private IEnumerable<ISnowballTarget> Targets => _slimes.Instances.Concat<ISnowballTarget>(_powerStars.Instances);

    /// <summary>What a snowball thrown now hits first, or null when it lands on the snow.</summary>
    /// <param name="endTime">Seconds until it hits or lands.</param>
    private ISnowballTarget? PredictHit(Trajectory trajectory, out float endTime)
    {
        ISnowballTarget? first = null;
        endTime = trajectory.LandTime;
        foreach (var target in Targets)
        {
            if (target.CanBeHit
                && HitPrediction.WillHit(trajectory, target.CenterAfter, Tuning.Throw.SnowballRadius + target.HitRadius, out float time)
                && time < endTime)
            {
                (first, endTime) = (target, time);
            }
        }
        return first;
    }

    private void ResolveSnowballs()
    {
        // Enumerating a factory walks a copy, so destroying as we go is safe.
        foreach (var ball in _snowballs)
        {
            ISnowballTarget? hit = null;
            float firstTime = float.MaxValue;
            foreach (var target in Targets)
            {
                if (target.CanBeHit
                    && SweptSphere.Touches(ball.Flight.PreviousPosition, ball.Flight.Position,
                        target.PreviousCenter, target.Center, ball.Radius + target.HitRadius, out float time)
                    && time < firstTime)
                {
                    hit = target;
                    firstTime = time;
                }
            }

            if (hit != null)
            {
                var impact = Vector3.Lerp(ball.Flight.PreviousPosition, ball.Flight.Position, firstTime);
                if (hit is Slime slime)
                {
                    slime.TakeHit(impact);
                    _frameSound.Request(slime.State == SlimeState.Defeated ? GameSound.Defeat : GameSound.Hit);
                }
                else if (hit is PowerStar star)
                {
                    CollectPowerStar(star, ball.Player);
                }
                ball.Player.Input?.Rumble();
                SpawnPuff(impact, 1f);
                ball.Destroy();
            }
            else if (ball.Flight.HasLanded)
            {
                SpawnPuff(ball.Flight.Position, 0.8f);
                ball.Destroy();
            }
        }
    }

    private void CollectPowerStar(PowerStar star, PlayerSlot player)
    {
        player.StartRapidFire(Tuning.PowerStar.RapidFireSeconds);
        _frameSound.Request(GameSound.PowerUp);
        SpawnPuff(star.Center, 1.8f, "star");
        star.Destroy();
    }

    private float GetPowerStarWait() => Engine.Random.Between(Tuning.PowerStar.MinWaitSeconds, Tuning.PowerStar.MaxWaitSeconds);

    private void SpawnPowerStar() => _powerStars.Create(star =>
    {
        star.Game = this;
        star.Direction = Engine.Random.Next(2) * 2 - 1;
    });

    private void UpdateSpawning(float seconds)
    {
        _powerStarTimer -= seconds;
        if (_powerStarTimer <= 0f)
        {
            _powerStarTimer = GetPowerStarWait();
            SpawnPowerStar();
        }

        var difficulty = Difficulty.At(_survivedSeconds, Tuning.Ramp);
        _spawnTimer -= seconds;
        if (_spawnTimer > 0f || _slimes.Count(slime => slime.IsActive) >= difficulty.MaxSlimes) return;

        _spawnTimer = difficulty.SpawnInterval;
        var tuning = Tuning.Slime;
        SpawnSlime(
            Engine.Random.Between(-tuning.SpawnHalfWidth, tuning.SpawnHalfWidth),
            Engine.Random.Between(tuning.SpawnFarZ, tuning.SpawnNearZ),
            isGiant: Engine.Random.NextDouble() < Tuning.Giant.Chance);
    }

    private Slime SpawnSlime(float x, float z, bool isGiant = false) => _slimes.Create(slime =>
    {
        slime.IsGiant = isGiant;
        slime.Game = this;
        slime.X = x;
        slime.Z = z;
    });

    private async void EndGame()
    {
        _isGameOver = true;
        var times = new List<float>();
        try
        {
            if (await Engine.Storage.ReadTextAsync(BestTimesKey, Token) is { } json)
                times = JsonSerializer.Deserialize<List<float>>(json) ?? times;
        }
        catch (JsonException exception)
        {
            Debug.WriteLine($"{BestTimesKey}: {exception.Message}");
        }

        int rank = BestTimes.Insert(times, _survivedSeconds);
        _hud.ShowGameOver(_survivedSeconds, times, rank);
        if (rank >= 0) await Engine.Storage.WriteTextAsync(BestTimesKey, JsonSerializer.Serialize(times));
    }
}
