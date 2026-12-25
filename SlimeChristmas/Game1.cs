using FlatRedBall2;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using SlimeChristmas.Input;
using SlimeChristmas.Screens;

namespace SlimeChristmas;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly RemoteHub _remotes = new();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this) { GraphicsProfile = GraphicsProfile.HiDef };
        Content.RootDirectory = "Content";
        Window.Title = "Slime Christmas";

        var display = FlatRedBallService.Default.DisplaySettings;
        display.ResolutionWidth = (int)World.ScreenWidth;
        display.ResolutionHeight = (int)World.ScreenHeight;
        display.PreferredWindowWidth = 1280;
        display.PreferredWindowHeight = 720;
        display.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        bool isScripted = Environment.GetCommandLineArgs().Contains("--frb-auto");
        var engine = FlatRedBallService.Default;
        engine.EnableAutomationMode();
        engine.Initialize<StartScreen>(this, new EngineInitSettings
        {
            UseFontOversampling = true,
            StorageName = "SlimeChristmas",
            // Scripted runs must not touch the family's best times.
            StorageRootDirectory = isScripted ? Path.Combine(AppContext.BaseDirectory, "scripted-saves") : null,
        }, screen => screen.Remotes = _remotes);
        // Scripted runs are silent.
        if (isScripted) (SoundEffect.MasterVolume, MediaPlayer.IsMuted) = (0f, true);
        // Scripted runs play with their own pointer.
        if (!isScripted) _remotes.StartScanning();
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();
        FlatRedBallService.Default.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _remotes.Dispose();
        base.Dispose(disposing);
    }

    protected override void Draw(GameTime gameTime)
    {
        FlatRedBallService.Default.Draw();
        base.Draw(gameTime);
    }
}
