using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Rendering;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Wireframe;
using RenderingLibrary.Graphics;
using SlimeChristmas.Art;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Screens;

public class Hud
{
    // Gum looks for it inside Content.
    public const string FontFile = "Fonts/Baloo2-Bold.ttf";
    public static readonly Color TextColor = new(179, 51, 107);
    public static readonly Color EdgeColor = new(255, 143, 184);

    private const float RapidFireWidth = 270f;

    private readonly RectangleRuntime _timePill;
    private readonly TextRuntime _time;
    private readonly TextRuntime _sceneLabel;
    private readonly RectangleRuntime _scenePill;
    private readonly (RectangleRuntime Pill, RectangleRuntime Bar, TextRuntime Text)[] _rapidFire = new (RectangleRuntime, RectangleRuntime, TextRuntime)[3];
    private readonly RectangleRuntime _pausedPill;
    private readonly RectangleRuntime _panel;
    private readonly SvgDrawing _hero;
    private readonly TextRuntime _title;
    private readonly TextRuntime _gameOver;

    public Hud(Screen screen)
    {
        var layer = new Layer("HUD");
        screen.Layers.Add(layer);

        // A fixed width, so that it doesn't twitch while the digits change.
        _timePill = CreatePill(176f, 54f, 27f);
        _timePill.Anchor(Anchor.Top);
        _timePill.Y = 14f;
        _time = AddCenteredText(_timePill, 36);
        _time.Text = "0:00.0";
        screen.Add(_timePill, layer);

        for (int i = 0; i < _rapidFire.Length; i++)
        {
            var pill = CreatePill(RapidFireWidth, 40f, 20f);
            pill.Anchor(Anchor.Top);
            pill.Y = 78f;
            pill.Visible = false;
            var bar = new RectangleRuntime { X = 5f, Y = 5f, Height = 30f, CornerRadius = 15f, IsFilled = true, StrokeWidth = 0f };
            pill.Children.Add(bar);
            _rapidFire[i] = (pill, bar, AddCenteredText(pill, 22));
            screen.Add(pill, layer);
        }

        _pausedPill = CreatePill(420f, 150f, 75f);
        _pausedPill.Anchor(Anchor.Center);
        _pausedPill.Visible = false;
        AddCenteredText(_pausedPill, 84).Text = "Paused";
        screen.Add(_pausedPill, layer);

        _panel = CreatePill(600f, 540f, 40f);
        _panel.Anchor(Anchor.Center);
        _panel.Visible = false;
        _title = AddCenteredText(_panel, 42);
        _title.Text = "The slimes ate Christmas!";
        _title.Y = -56f;
        _gameOver = AddCenteredText(_panel, 24);
        _gameOver.LineHeightMultiplier = 0.72f;
        _gameOver.Y = 106f;
        screen.Add(_panel, layer);

        _hero = new SvgDrawing(screen, layer);

        _scenePill = CreatePill(36f, 44f, 22f);
        _scenePill.WidthUnits = DimensionUnitType.RelativeToChildren;
        _scenePill.X = _scenePill.Y = 14f;
        _scenePill.Visible = false;
        _sceneLabel = AddCenteredText(_scenePill, 22);
        screen.Add(_scenePill, layer);
    }

    private static RectangleRuntime CreatePill(float width, float height, float cornerRadius) => new()
    {
        Width = width, Height = height, CornerRadius = cornerRadius,
        IsFilled = true, FillColor = Color.White, StrokeColor = EdgeColor, StrokeWidth = 3f,
    };

    private static TextRuntime AddCenteredText(RectangleRuntime pill, int fontSize)
    {
        var text = new TextRuntime
        {
            Font = FontFile, FontSize = fontSize, Color = TextColor, HorizontalAlignment = HorizontalAlignment.Center,
        };
        text.Anchor(Anchor.Center);
        pill.Children.Add(text);
        return text;
    }

    public void ShowTime(float seconds)
    {
        string text = BestTimes.Format(seconds);
        // Assigning Text re-parses it even when it is the same.
        if (_time.Text != text) _time.Text = text;
    }

    /// <summary>Shows how much rapid fire a player has left, or nothing when there is none.</summary>
    /// <param name="offsetX">From the middle of the screen.</param>
    public void ShowRapidFire(int player, float seconds, float totalSeconds, Color color, float offsetX)
    {
        var (pill, bar, text) = _rapidFire[player];
        pill.Visible = seconds > 0f;
        if (seconds <= 0f) return;

        pill.X = offsetX;
        bar.FillColor = Color.Lerp(color, Color.White, 0.5f);
        bar.Width = MathF.Max(30f, (RapidFireWidth - 10f) * MathF.Min(1f, seconds / totalSeconds));
        string label = $"Snowball frenzy!  {MathF.Ceiling(seconds)}";
        if (text.Text != label) text.Text = label;
    }

    public void ShowPaused(bool isPaused) => _pausedPill.Visible = isPaused;

    /// <param name="rank">Index of this game's time in <paramref name="bestTimes"/>, or -1.</param>
    public void ShowGameOver(float seconds, IReadOnlyList<float> bestTimes, int rank)
    {
        var lines = new List<string>
        {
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
        _panel.Visible = true;
        _timePill.Visible = false;
        _hero.Begin(new Vector3(0f, 122f, 0f), 0.72f);
        _hero.Draw(ArtLibrary.Get("slime-hero"));
        _hero.End();
    }

    public void ShowSceneLabel(string text)
    {
        _sceneLabel.Text = text;
        _scenePill.Visible = true;
    }
}
