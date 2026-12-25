using System.Numerics;
using FlatRedBall2;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework.Media;
using RenderingLibrary.Graphics;
using SlimeChristmas.Art;
using SlimeChristmas.Input;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Screens;

/// <summary>One big button. Whatever presses it, the mouse or a Wii remote, is what the game is played with.</summary>
public class StartScreen : Screen
{
    private const float ButtonWidth = 460f;
    private const float ButtonHeight = 170f;

    private static readonly CenteredRectangle ButtonArea = new(ButtonWidth / World.ScreenWidth, ButtonHeight / World.ScreenHeight);
    private static readonly Color ButtonColor = Color.White;
    private static readonly Color HoverColor = new(255, 226, 236);

    private readonly SvgDrawing[] _pointers = new SvgDrawing[PlayerSlot.Shapes.Length];
    private IReadOnlyList<IAimInput> _remoteInputs = [];
    private Snowfall _snowfall = null!;
    private Tuning _tuning = null!;
    private MouseAimInput _mouse = null!;
    private RectangleRuntime _face = null!;

    public RemoteHub Remotes { get; set; } = null!;

    public override void CustomInitialize()
    {
        _tuning = GameScreen.ReadTuning();
        // Plays on through every game.
        Engine.Audio.MusicVolume = _tuning.Audio.MusicVolume;
        Engine.Audio.PlaySong(Song.FromUri("song", new Uri(Path.Combine(AppContext.BaseDirectory, "Content/Audio/song.ogg"))));
        _mouse = new MouseAimInput(Engine.Input.Cursor, Camera);
        _remoteInputs = Remotes.Seats;
        Engine.Game.IsMouseVisible = true;

        _snowfall = Scenery.AddBackground(this);
        Scenery.AddForeground(this);
        AddButton();
        var pointerLayer = new Layer("Pointers");
        Layers.Add(pointerLayer);
        for (int i = 0; i < _pointers.Length; i++) _pointers[i] = new SvgDrawing(this, pointerLayer);

        // For scripted runs: a remote that points at the button (1) or also presses it (2).
        Engine.RegisterValueSetter("Start", "Remote", value =>
            _remoteInputs = [new FixedAimInput(new Vector2(0.6f, 0.55f), WasFirePressed: (int)value == 2)]);
    }

    public override void CustomActivity(FrameTime time)
    {
        _snowfall.Update(time.DeltaSeconds);
        Remotes.Update(time.DeltaSeconds, _tuning.Remote);

        bool isPointedAt = ButtonArea.Contains(_mouse.ScreenPosition);
        for (int i = 0; i < _pointers.Length; i++)
        {
            var input = i < _remoteInputs.Count && _remoteInputs[i] is { IsConnected: true, IsAiming: true } aiming ? aiming : null;
            _pointers[i].IsVisible = input != null;
            if (input == null) continue;

            _pointers[i].Begin(World.PointOnPlane(input.ScreenPosition, 0f), 0.75f);
            _pointers[i].Draw(ArtLibrary.Get($"reticle-{PlayerSlot.Shapes[i]}"));
            _pointers[i].End();
            if (!ButtonArea.Contains(input.ScreenPosition)) continue;
            isPointedAt = true;
            if (input.WasFirePressed) StartGame(usesRemotes: true);
        }
        _face.FillColor = isPointedAt ? HoverColor : ButtonColor;
    }

    private void AddButton()
    {
        var layer = new Layer("Button");
        Layers.Add(layer);
        _face = new RectangleRuntime
        {
            CornerRadius = ButtonHeight / 2f, IsFilled = true, FillColor = ButtonColor, StrokeColor = Hud.EdgeColor, StrokeWidth = 8f,
        };
        _face.Dock(Dock.Fill);
        var text = new TextRuntime
        {
            Font = Hud.FontFile, FontSize = 96, Color = Hud.TextColor, Text = "Start", HorizontalAlignment = HorizontalAlignment.Center,
        };
        text.Anchor(Anchor.Center);
        var visual = new ContainerRuntime { Width = ButtonWidth, Height = ButtonHeight };
        visual.Anchor(Anchor.Center);
        visual.Children.Add(_face);
        visual.Children.Add(text);
        var button = new Button(visual);
        button.Click += (_, _) => StartGame(usesRemotes: false);
        Add(button, layer);
    }

    private void StartGame(bool usesRemotes) => MoveToScreen<GameScreen>(game =>
    {
        game.Remotes = Remotes;
        game.UsesRemotes = usesRemotes;
    });
}
