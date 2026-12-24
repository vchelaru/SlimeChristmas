using FlatRedBall2;
using FlatRedBall2.Rendering;
using Gum.GueDeriving;
using Gum.Wireframe;
using RenderingLibrary.Graphics;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Screens;

public class Hud
{
    private readonly TextRuntime _time;
    private readonly TextRuntime _sceneLabel;
    private readonly RectangleRuntime _panel;
    private readonly TextRuntime _gameOver;

    public Hud(Screen screen)
    {
        var layer = new Layer("HUD");
        screen.Layers.Add(layer);

        _time = new TextRuntime { FontSize = 48, Color = Color.White, Text = "0:00.0" };
        _time.Anchor(Anchor.Top);
        _time.Y = 14f;
        screen.Add(_time, layer);

        _panel = new RectangleRuntime
        {
            Width = 560f, Height = 500f, CornerRadius = 24f,
            IsFilled = true, FillColor = new Color(24, 30, 62, 225), StrokeColor = Color.White,
            Visible = false,
        };
        _panel.Anchor(Anchor.Center);
        screen.Add(_panel, layer);

        _gameOver = new TextRuntime
        {
            FontSize = 34, Color = Color.White, HorizontalAlignment = HorizontalAlignment.Center, Visible = false,
        };
        _gameOver.Anchor(Anchor.Center);
        screen.Add(_gameOver, layer);

        _sceneLabel = new TextRuntime { FontSize = 26, Color = Color.Yellow, Visible = false, X = 14f, Y = 12f };
        screen.Add(_sceneLabel, layer);
    }

    public void ShowTime(float seconds)
    {
        string text = BestTimes.Format(seconds);
        // Assigning Text re-parses it even when it is the same.
        if (_time.Text != text) _time.Text = text;
    }

    /// <param name="rank">Index of this game's time in <paramref name="bestTimes"/>, or -1.</param>
    public void ShowGameOver(float seconds, IReadOnlyList<float> bestTimes, int rank)
    {
        var lines = new List<string>
        {
            "The slimes ate Christmas!",
            $"You lasted {BestTimes.Format(seconds)}",
            "",
            "Best times",
        };
        lines.AddRange(bestTimes.Select((time, i) => i == rank
            ? $"> {i + 1}.  {BestTimes.Format(time)} <"
            : $"{i + 1}.  {BestTimes.Format(time)}"));
        lines.Add("");
        lines.Add("Throw to play again");
        _gameOver.Text = string.Join("\n", lines);
        _panel.Visible = _gameOver.Visible = true;
    }

    public void ShowSceneLabel(string text)
    {
        _sceneLabel.Text = text;
        _sceneLabel.Visible = true;
    }
}
