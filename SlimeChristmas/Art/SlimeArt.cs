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
