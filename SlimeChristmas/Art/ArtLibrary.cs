using Apos.Shapes;
using FlatRedBall2.IO;

namespace SlimeChristmas.Art;

/// <summary>The drawings in Content/Art, each parsed once.</summary>
public static class ArtLibrary
{
    private static readonly Dictionary<string, ShapeSvg> Loaded = [];

    /// <param name="name">File name without the extension.</param>
    public static ShapeSvg Get(string name)
    {
        if (!Loaded.TryGetValue(name, out var svg))
        {
            using var stream = TitleContent.OpenStream($"Content/Art/{name}.svg");
            Loaded[name] = svg = new ShapeSvg(stream);
        }
        return svg;
    }
}
