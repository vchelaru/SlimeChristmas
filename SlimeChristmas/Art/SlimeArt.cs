using System.Numerics;
using Apos.Shapes;
using SlimeChristmas.Logic;

namespace SlimeChristmas.Art;

/// <summary>The pieces of a slime in one color.</summary>
public class SlimeArt(string color)
{
    public static readonly string[] Colors = ["pink", "mint", "grape", "tang"];

    // In the order of SlimeFace.
    private readonly ShapeSvg[] _faces = new[] { "wow", "calm", "blink", "happy", "hit", "dizzy", "full", "chomp0", "chomp1", "chomp2" }
        .Select(face => ArtLibrary.Get($"slime-{color}-{face}")).ToArray();

    public ShapeSvg Body { get; } = ArtLibrary.Get($"slime-{color}-body");

    /// <summary>The taller body that the chewing faces are drawn for.</summary>
    public ShapeSvg BigBody { get; } = ArtLibrary.Get($"slime-{color}-bigbody");

    public ShapeSvg Arm { get; } = ArtLibrary.Get($"slime-{color}-nub");

    public ShapeSvg GetFace(SlimeFace face) => _faces[(int)face];
}

/// <summary>Something a slime wears, with a loose end that swings.</summary>
/// <param name="pivot">The point of the piece that the loose end hangs from and turns around.</param>
public class Clothing(string name, string looseEnd, Vector2 pivot)
{
    public static readonly Clothing Hat = new("hat", "hat-tip", new Vector2(30f, -66f));
    public static readonly Clothing RedScarf = new("scarf-red", "scarf-red-tail", new Vector2(44f, -10f));
    public static readonly Clothing BlueScarf = new("scarf-blue", "scarf-blue-tail", new Vector2(44f, -10f));

    /// <param name="swing">Degrees clockwise that the loose end is turned from where it hangs at rest.</param>
    public void Draw(SvgDrawing drawing, Vector2 position, float rotation, float scale, float swing)
    {
        var (sin, cos) = MathF.SinCos(rotation * MathF.PI / 180f);
        var end = position + scale * new Vector2(pivot.X * cos - pivot.Y * sin, pivot.X * sin + pivot.Y * cos);
        drawing.Draw(ArtLibrary.Get(looseEnd), end.X, end.Y, rotation + swing, scale);
        drawing.Draw(ArtLibrary.Get(name), position.X, position.Y, rotation, scale);
    }
}
