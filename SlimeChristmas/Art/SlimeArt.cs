using System.Numerics;
using Apos.Shapes;
using SlimeChristmas.Logic;

namespace SlimeChristmas.Art;

/// <summary>The size of a slime's art, in art units.</summary>
/// <param name="ChewingScale">How much bigger the art is drawn while it chews.</param>
/// <param name="ArmX">From the middle of the body to where an arm starts.</param>
public record SlimeShape(float HalfWidth, float Height, float ChewingHeight, float ChewingScale, float ArmX);

/// <summary>The pieces of one kind of slime.</summary>
/// <param name="color">One of <see cref="Colors"/>, or "giant".</param>
public class SlimeArt(string color)
{
    public static readonly string[] Colors = ["pink", "mint", "grape", "tang"];

    private bool IsGiant => color == "giant";

    public SlimeShape Shape => IsGiant ? new(120f, 168f, 168f, 1f, 92f) : new(100f, 150f, 196f, 1.0545f, 74f);

    // In the order of SlimeFace.
    private readonly ShapeSvg[] _faces = new[] { "wow", "calm", "blink", "happy", "hit", "dizzy", "full", "chomp0", "chomp1", "chomp2" }
        .Select(face => ArtLibrary.Get($"slime-{color}-{face}")).ToArray();

    public ShapeSvg Body { get; } = ArtLibrary.Get($"slime-{color}-body");

    /// <summary>The body that the chewing faces are drawn for.</summary>
    public ShapeSvg BigBody { get; } = ArtLibrary.Get(color == "giant" ? "slime-giant-body" : $"slime-{color}-bigbody");

    public ShapeSvg Arm { get; } = ArtLibrary.Get($"slime-{color}-nub");

    public ShapeSvg GetFace(SlimeFace face) => _faces[(int)face];
}

/// <summary>Something a slime wears, usually with a loose end that swings.</summary>
/// <param name="pivot">The point of the piece that the loose end hangs from and turns around.</param>
public class Clothing(string name, string? looseEnd = null, Vector2 pivot = default)
{
    public static readonly Clothing Hat = new("hat", "hat-tip", new Vector2(30f, -66f));
    public static readonly Clothing RedScarf = new("scarf-red", "scarf-red-tail", new Vector2(44f, -10f));
    public static readonly Clothing BlueScarf = new("scarf-blue", "scarf-blue-tail", new Vector2(44f, -10f));

    public static readonly Clothing Lights = new("lights", "lights-end", new Vector2(118f, -52f));
    public static readonly Clothing Star = new("star");

    /// <param name="swing">Degrees clockwise that the loose end is turned from where it hangs at rest.</param>
    public void Draw(SvgDrawing drawing, Vector2 position, float rotation, float scale, float swing) =>
        Draw(drawing, position, rotation, new Vector2(scale), scale, swing);

    /// <param name="stretch">Scale of the piece itself, so that it can follow a squashed body.</param>
    /// <param name="endScale">Scale of the loose end, which hangs free of the body.</param>
    /// <param name="swing">Degrees clockwise that the loose end is turned from where it hangs at rest.</param>
    public void Draw(SvgDrawing drawing, Vector2 position, float rotation, Vector2 stretch, float endScale, float swing)
    {
        if (looseEnd != null)
        {
            var (sin, cos) = MathF.SinCos(rotation * MathF.PI / 180f);
            var end = position + Vector2.Transform(pivot * stretch, new Matrix3x2(cos, sin, -sin, cos, 0f, 0f));
            drawing.Draw(ArtLibrary.Get(looseEnd), end.X, end.Y, rotation + swing, endScale);
        }
        drawing.Draw(ArtLibrary.Get(name), position.X, position.Y, rotation, stretch.X, stretch.Y);
    }
}
