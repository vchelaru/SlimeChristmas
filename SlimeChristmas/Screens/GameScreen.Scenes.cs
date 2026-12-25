using System.Numerics;
using Microsoft.Xna.Framework.Media;
using SlimeChristmas.Entities;
using SlimeChristmas.Input;
using SlimeChristmas.Logic;

namespace SlimeChristmas.Screens;

// Scripted states for tools/capture.ps1. They exist only while the engine's automation mode is on.
public partial class GameScreen
{
    private void RegisterScenes()
    {
        Engine.RegisterValueSetter("Scene", "Number", number => SetUpScene((int)number));
        Engine.RegisterValueSetter("Scene", "TogglePause", _ => TogglePause());
        Engine.RegisterStateProvider("performance", () => new { Report = Engine.Performance.GenerateReport(), Wall = Environment.TickCount64 });
        Engine.RegisterStateProvider("game", () => new
        {
            Time = _survivedSeconds,
            IsGameOver = _isGameOver,
            UsesRemotes,
            IsPaused,
            Music = MediaPlayer.State.ToString(),
            Sounds = _sounds.Values.Select(sound => Engine.Audio.IsPlaying(sound)).ToArray(),
            Presents = _presents.Count,
            Rapid = _players.Select(player => player.RapidSeconds).ToArray(),
            Balls = _snowballs.Instances.Count,
            Stars = _powerStars.Instances.Select(star => new { star.X, star.Y }).ToArray(),
            Damage = _presents.Select(present => present.Damage).ToArray(),
            Predicted = _players.Select(p => p.Input is { IsAiming: true } && PredictHit(p.GetTrajectory(_players.Count(o => o.IsConnected) == 1, Tuning.Throw), out _) is Slime s ? _slimes.Instances.ToList().IndexOf(s) : -1).ToArray(),
            Slimes = _slimes.Instances.Select(s => new { s.X, s.Y, s.Z, State = s.State.ToString(), s.HitsLeft }).ToArray(),
        });
    }

    private void SetUpScene(int number)
    {
        _isSpawning = false;
        if (number == 10)
        {
            _hud.ShowSceneLabel("HIT WHILE CHEWING: LETS GO");
            return;
        }
        _slimes.DestroyAll();
        _snowballs.DestroyAll();
        foreach (var present in _presents) present.SetDamage(0f);
        switch (number)
        {
            case 1:
                _hud.ShowSceneLabel("START");
                break;
            case 2:
                _hud.ShowSceneLabel("SLIMES AT SEVERAL DEPTHS");
                SpawnSlime(-900f, -2330f);
                PlaceSlime(800f, -2050f);
                PlaceSlime(-520f, -1350f);
                PlaceSlime(370f, -730f);
                PlaceSlime(-160f, -245f);
                break;
            case 3:
                _hud.ShowSceneLabel("SNOWBALL IN FLIGHT");
                PlaceSlime(0f, -1500f);
                break;
            case 4:
                _hud.ShowSceneLabel("HIT SLIME (2 OF 3 HITS)");
                PlaceSlime(0f, -245f, _presents[1]);
                break;
            case 5:
                _hud.ShowSceneLabel("SLIME CHEWING A PRESENT");
                PlaceSlime(World.PresentX[1], World.PresentZ - 200f, _presents[1]);
                break;
            case 7:
                _hud.ShowSceneLabel("STRAIGHT AHEAD: NEAR");
                break;
            case 8:
                _hud.ShowSceneLabel("STRAIGHT AHEAD: MIDDLE");
                break;
            case 12:
                _hud.ShowSceneLabel("SHORT");
                PlaceSlime(480f, -730f);
                break;
            case 13:
                _hud.ShowSceneLabel("ON TARGET");
                PlaceSlime(480f, -730f);
                break;
            case 14:
                _hud.ShowSceneLabel("OVERSHOOT");
                PlaceSlime(480f, -730f);
                break;
            case 11:
                _hud.ShowSceneLabel("TO THE SIDE");
                break;
            case 9:
                _hud.ShowSceneLabel("STRAIGHT AHEAD: FAR");
                break;
            case 16:
                _hud.ShowSceneLabel("LARGE AND SMALL");
                PlaceSlime(-150f, 170f);
                PlaceSlime(60f, -105f);
                PlaceSlime(460f, -660f);
                PlaceSlime(-600f, -1500f);
                PlaceSlime(300f, -2330f);
                break;
            case 18:
                Engine.Performance.IsEnabled = true;
                break;
            case 19:
                _hud.ShowSceneLabel("TWO SLIMES AT ONE PRESENT");
                PlaceSlime(World.PresentX[1] - 60f, World.PresentZ - 200f, _presents[1]);
                PlaceSlime(World.PresentX[1] + 60f, World.PresentZ - 200f, _presents[1]);
                break;
            case 20:
                _hud.ShowSceneLabel("DEPTH ORDER");
                PlaceSlime(-700f, -940f);
                PlaceSlime(-480f, -470f);
                PlaceSlime(World.PresentX[1] - 60f, World.PresentZ - 200f, _presents[1]);
                PlaceSlime(World.PresentX[1] + 60f, World.PresentZ - 200f, _presents[1]);
                PlaceSlime(150f, 0f, _presents[2]);
                PlaceSlime(480f, -730f);
                PlaceSlime(760f, -1640f);
                break;
            case 21:
                _hud.ShowSceneLabel("THREE PLAYERS");
                Connect(1, new Vector2(0.52f, 0.4f));
                Connect(2, new Vector2(0.62f, 0.5f));
                PlaceSlime(-60f, -940f);
                PlaceSlime(360f, -590f);
                break;
            case 22:
                _hud.ShowSceneLabel("DEFEATED");
                PlaceSlime(0f, -245f);
                var slime = _slimes.Instances[0];
                for (int i = 0; i < Tuning.Slime.Hits; i++) slime.TakeHit(slime.Center + new Vector3(25f * i - 25f, 0f, 0f));
                break;
            case 23:
                _hud.ShowSceneLabel("HOP, REST, HIT, CHEW");
                PlaceSlime(60f, -300f, _presents[1]);
                _slimes.Instances[0].WearEverything();
                break;
            case 24:
            case 25:
                _hud.ShowSceneLabel(number == 24 ? "PRESENT DAMAGE 0 TO 3" : "PRESENT DAMAGE 2 TO 5");
                for (int i = 0; i < _presents.Count; i++) _presents[i].SetDamage((i + (number == 24 ? -0.5f : 1.5f)) / (PresentHealth.Stages - 1));
                break;
            case 26:
                _hud.ShowSceneLabel("SNOW TURNS WITH THE FACE");
                PlaceSlime(0f, 0f);
                var snowy = _slimes.Instances[0];
                snowy.TakeHit(snowy.Center + new Vector3(8f, 4f, 0f));
                break;
            case 27:
                _hud.ShowSceneLabel("GIANT");
                PlaceSlime(0f, -245f, _presents[1], isGiant: true);
                PlaceSlime(330f, -300f, _presents[2]);
                break;
            case 28:
                _hud.ShowSceneLabel("GIANT, 9 HITS");
                PlaceSlime(0f, -245f, _presents[1], isGiant: true);
                for (int i = 0; i < 9; i++) _slimes.Instances[0].TakeHit(_slimes.Instances[0].Center);
                break;
            case 29:
                _hud.ShowSceneLabel("POWER STAR");
                _starDrops.Update(1000f);
                PlaceSlime(-300f, -1000f);
                PlaceSlime(250f, -700f);
                for (int i = 0; i < Tuning.Slime.Hits; i++) _slimes.Instances[0].TakeHit(_slimes.Instances[0].Center);
                break;
            case 30:
                _hud.ShowSceneLabel("RAPID FIRE FOR TWO");
                Connect(1, new Vector2(0.52f, 0.4f));
                Connect(2, new Vector2(0.72f, 0.45f));
                _players[1].StartRapidFire(12f);
                _players[2].StartRapidFire(7f);
                break;
            case 17:
                _hud.ShowSceneLabel("16 SLIMES");
                for (int i = 0; i < 16; i++) PlaceSlime(-1000f + 133f * i, -2050f + 560f * (i % 4));
                Engine.Performance.IsEnabled = true;
                break;
            case 6:
                _hud.ShowSceneLabel("GAME OVER");
                foreach (var present in _presents) present.SetDamage(0.6f);
                foreach (var present in _presents) PlaceSlime(present.X, World.PresentZ - 200f, present);
                break;
        }
    }

    /// <summary>Gives a seat a pointer that stays at one place.</summary>
    private void Connect(int seat, Vector2 screenPosition) => _players[seat] =
        new PlayerSlot(_players[seat].Color, seat - 1f, new FixedAimInput(screenPosition)) { Reticles = _players[seat].Reticles };

    private void PlaceSlime(float x, float z, Present? target = null, bool isGiant = false)
    {
        var slime = SpawnSlime(x, z, isGiant);
        slime.PlaceOnGround(x, z, target);
    }
}
