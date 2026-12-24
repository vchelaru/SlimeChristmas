using System.Numerics;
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
        Engine.RegisterStateProvider("performance", () => new { Report = Engine.Performance.GenerateReport(), Wall = Environment.TickCount64 });
        Engine.RegisterStateProvider("game", () => new
        {
            Time = _survivedSeconds,
            IsGameOver = _isGameOver,
            Presents = _presents.Count,
            Slimes = _slimes.Instances.Select(s => new { s.X, s.Y, s.Z, State = s.State.ToString() }).ToArray(),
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
        switch (number)
        {
            case 1:
                _hud.ShowSceneLabel("START");
                break;
            case 2:
                _hud.ShowSceneLabel("SLIMES AT SEVERAL DEPTHS");
                SpawnSlime(-620f, -1500f);
                PlaceSlime(520f, -1300f);
                PlaceSlime(-420f, -800f);
                PlaceSlime(330f, -350f);
                PlaceSlime(-160f, 0f);
                break;
            case 3:
                _hud.ShowSceneLabel("SNOWBALL IN FLIGHT");
                PlaceSlime(0f, -900f);
                break;
            case 4:
                _hud.ShowSceneLabel("HIT SLIME (2 OF 3 HITS)");
                PlaceSlime(0f, -100f, _presents[1]);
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
                PlaceSlime(440f, -350f);
                break;
            case 13:
                _hud.ShowSceneLabel("ON TARGET");
                PlaceSlime(440f, -350f);
                break;
            case 14:
                _hud.ShowSceneLabel("OVERSHOOT");
                PlaceSlime(440f, -350f);
                break;
            case 11:
                _hud.ShowSceneLabel("TO THE SIDE");
                break;
            case 9:
                _hud.ShowSceneLabel("STRAIGHT AHEAD: FAR");
                break;
            case 16:
                _hud.ShowSceneLabel("LARGE AND SMALL");
                PlaceSlime(-150f, 300f);
                PlaceSlime(60f, 100f);
                PlaceSlime(420f, -300f);
                PlaceSlime(-500f, -900f);
                PlaceSlime(150f, -1500f);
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
                PlaceSlime(-600f, -500f);
                PlaceSlime(-440f, -160f);
                PlaceSlime(World.PresentX[1] - 60f, World.PresentZ - 200f, _presents[1]);
                PlaceSlime(World.PresentX[1] + 60f, World.PresentZ - 200f, _presents[1]);
                PlaceSlime(150f, 150f, _presents[2]);
                PlaceSlime(440f, -350f);
                PlaceSlime(610f, -1000f);
                break;
            case 21:
                _hud.ShowSceneLabel("THREE PLAYERS");
                Connect(1, new Vector2(0.52f, 0.4f));
                Connect(2, new Vector2(0.62f, 0.5f));
                PlaceSlime(-60f, -500f);
                PlaceSlime(330f, -250f);
                break;
            case 22:
                _hud.ShowSceneLabel("DEFEATED");
                PlaceSlime(0f, 0f);
                var slime = _slimes.Instances[0];
                for (int i = 0; i < Tuning.Slime.Hits; i++) slime.TakeHit(slime.Center + new Vector3(25f * i - 25f, 0f, 0f));
                break;
            case 17:
                _hud.ShowSceneLabel("16 SLIMES");
                for (int i = 0; i < 16; i++) PlaceSlime(-700f + 93f * i, -1300f + 400f * (i % 4));
                Engine.Performance.IsEnabled = true;
                break;
            case 6:
                _hud.ShowSceneLabel("GAME OVER");
                foreach (var present in _presents) PlaceSlime(present.X, World.PresentZ - 200f, present);
                break;
        }
    }

    /// <summary>Gives a seat a pointer that stays at one place.</summary>
    private void Connect(int seat, Vector2 screenPosition) => _players[seat] =
        new PlayerSlot(_players[seat].Color, seat - 1f, new FixedAimInput(screenPosition)) { Reticles = _players[seat].Reticles };

    private record FixedAimInput(Vector2 ScreenPosition) : IAimInput
    {
        public bool WasFirePressed => false;
        public bool IsConnected => true;
    }

    private void PlaceSlime(float x, float z, Present? target = null)
    {
        var slime = SpawnSlime(x, z);
        slime.PlaceOnGround(x, z, target);
    }
}
