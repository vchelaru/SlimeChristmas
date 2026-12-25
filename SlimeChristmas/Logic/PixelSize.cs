namespace SlimeChristmas.Logic;

/// <summary>The size of a picture in pixels.</summary>
public readonly record struct PixelSize(int Width, int Height)
{
    /// <summary>Whether a picture drawn at <paramref name="drawn"/> has to be drawn again to be shown at this size.</summary>
    /// <param name="drawn">Null when it was never drawn.</param>
    public bool NeedsRedraw(PixelSize? drawn) =>
        // A minimized window can have no size, and a texture can't.
        Width > 0 && Height > 0 && drawn != this;
}
