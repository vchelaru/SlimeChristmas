using FlatRedBall2;
using SlimeChristmas.Art;
using Color = Microsoft.Xna.Framework.Color;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Screens;

/// <summary>The sky and hills down to the horizon, the snow field below it, and the snow at the players' feet.</summary>
public static class Scenery
{
    // The sky is drawn at the mockup's size, 1920 wide.
    private const float SkyScale = 1280f / 1920f;

    /// <summary>Call before adding the layers that the game draws on.</summary>
    public static Snowfall AddBackground(Screen screen)
    {
        screen.Camera.BackgroundColor = new Color(92, 195, 238);
        var layer = new Layer("Background");
        screen.Layers.Add(layer);
        var picture = new StillPicture(screen, layer);
        picture.Add(ArtLibrary.Get("sky"), World.HorizonY, SkyScale);
        picture.Add(ArtLibrary.Get("field"), World.HorizonY, 1f);
        return new Snowfall(screen);
    }

    /// <summary>Call after adding the layers that the game draws on.</summary>
    public static void AddForeground(Screen screen)
    {
        var layer = new Layer("Foreground");
        screen.Layers.Add(layer);
        new StillPicture(screen, layer).Add(ArtLibrary.Get("snow-front"), screen.Camera.Bottom, 1f);
    }
}
