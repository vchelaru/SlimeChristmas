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
    public void Draw(SvgDrawing drawing, Vector2 position, float rotation, float scale, float swing) =>
        Draw(drawing, position, rotation, new Vector2(scale), scale, swing);

    /// <param name="stretch">Scale of the piece itself, so that it can follow a squashed body.</param>
    /// <param name="endScale">Scale of the loose end, which hangs free of the body.</param>
    /// <param name="swing">Degrees clockwise that the loose end is turned from where it hangs at rest.</param>
    public void Draw(SvgDrawing drawing, Vector2 position, float rotation, Vector2 stretch, float endScale, float swing)
    {
        var (sin, cos) = MathF.SinCos(rotation * MathF.PI / 180f);
        var end = position + Vector2.Transform(pivot * stretch, new Matrix3x2(cos, sin, -sin, cos, 0f, 0f));
        drawing.Draw(ArtLibrary.Get(looseEnd), end.X, end.Y, rotation + swing, endScale);
        drawing.Draw(ArtLibrary.Get(name), position.X, position.Y, rotation, stretch.X, stretch.Y);
    }
}
