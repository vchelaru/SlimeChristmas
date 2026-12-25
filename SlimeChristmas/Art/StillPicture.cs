using System.Numerics;
using Apos.Shapes;
using FlatRedBall2;
using FlatRedBall2.Rendering;
using Gum.Renderables;
using Microsoft.Xna.Framework.Graphics;
using SlimeChristmas.Logic;
using Color = Microsoft.Xna.Framework.Color;
using Matrix = Microsoft.Xna.Framework.Matrix;

namespace SlimeChristmas.Art;

/// <summary>
/// SVGs that never move, drawn once into a texture as big as the camera's part of the window. They are
/// drawn again only when that size changes.
/// </summary>
/// <remarks>
/// It is its own batch because <see cref="Begin"/> is where no other batch is open, so the render target
/// can be changed there. The back buffer has to keep its contents for that, see <see cref="Game1"/>.
/// </remarks>
public class StillPicture : IRenderable, IRenderBatch
{
    private readonly List<(ShapeSvg Svg, Vector2 TopLeft, float Height)> _pieces = [];
    private RenderTarget2D? _texture;

    public StillPicture(Screen screen, Layer layer)
    {
        screen.Add(this, layer);
        screen.Destroyed += () => _texture?.Dispose();
    }

    public float Z => 0f;
    public Layer? Layer { get; set; }
    public IRenderBatch Batch => this;
    public string? Name => null;
    public bool FlipsY => false;

    /// <param name="y">The world Y of the SVG's center, which is in the middle of the screen from left to right.</param>
    /// <param name="scale">World units per SVG unit.</param>
    public void Add(ShapeSvg svg, float y, float scale)
    {
        var size = new Vector2(svg.Width, svg.Height) * scale;
        _pieces.Add((svg, World.ToScreen(new Vector3(0f, y, 0f)) - size / 2f, size.Y));
    }

    public void Begin(SpriteBatch spriteBatch, Camera camera)
    {
        var device = spriteBatch.GraphicsDevice;
        var needed = new PixelSize(device.Viewport.Width, device.Viewport.Height);
        PixelSize? drawn = _texture == null ? null : new PixelSize(_texture.Width, _texture.Height);
        if (needed.NeedsRedraw(drawn)) Redraw(device, needed, camera.PixelsPerUnit);
        // The texture has the size of the viewport, so nothing is scaled.
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
    }

    public void Draw(SpriteBatch spriteBatch, Camera camera)
    {
        if (_texture != null) spriteBatch.Draw(_texture, Microsoft.Xna.Framework.Vector2.Zero, Color.White);
    }

    public void End(SpriteBatch spriteBatch) => spriteBatch.End();

    private void Redraw(GraphicsDevice device, PixelSize size, float pixelsPerUnit)
    {
        _texture?.Dispose();
        _texture = new RenderTarget2D(device, size.Width, size.Height);
        var viewport = device.Viewport;
        device.SetRenderTarget(_texture);
        device.Clear(Color.Transparent);
        var shapes = ShapeRenderer.Self.ShapeBatch;
        shapes.Begin(Matrix.CreateScale(pixelsPerUnit, pixelsPerUnit, 1f));
        // The same edge softness as the SVGs that Gum draws.
        foreach (var (svg, topLeft, height) in _pieces) shapes.DrawSvg(svg, topLeft, height, aaSize: 1f);
        shapes.End();
        device.SetRenderTarget(null);
        device.Viewport = viewport;
    }
}
