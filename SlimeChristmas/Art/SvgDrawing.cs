using System.Numerics;
using Apos.Shapes;
using FlatRedBall2;
using FlatRedBall2.UI;
using Gum.DataTypes;
using Gum.GueDeriving;
using RenderingLibrary.Graphics;
using Layer = FlatRedBall2.Rendering.Layer;

namespace SlimeChristmas.Art;

/// <summary>
/// Several SVGs drawn as one object at a point in the 3D scene. Call <see cref="Begin"/>, then
/// <see cref="Draw(ShapeSvg, float, float, float, float, float)"/> for each piece from back to front, then
/// <see cref="End"/>, every time it changes.
/// </summary>
/// <remarks>
/// Gum ignores the camera's perspective, so this works out the scale and place on screen itself. It adds
/// its own <see cref="GumRenderable"/> instead of using Entity.Add because that positions the visual as if
/// it were at Z = 0. Once Gum follows the perspective, this projection can go.
/// </remarks>
public class SvgDrawing
{
    private readonly Screen _screen;
    private readonly ContainerRuntime _root = new();
    private readonly GumRenderable _renderable;
    private readonly List<SvgRuntime> _pieces = [];
    private int _count;
    private Vector2 _origin;
    private float _scale;
    private float _tilt;

    public SvgDrawing(Screen screen, Layer? layer)
    {
        _screen = screen;
        _renderable = new GumRenderable(_root);
        screen.Add(_renderable, layer);
    }

    public bool IsVisible { set => _root.Visible = value; }

    /// <param name="position">Where the point 0,0 of the pieces goes. Its Z also sorts the whole drawing.</param>
    /// <param name="scale">World units per SVG unit.</param>
    /// <param name="tilt">Degrees clockwise that the whole drawing turns around <paramref name="position"/>.</param>
    /// <param name="sortOffset">Added to Z for sorting only.</param>
    public void Begin(Vector3 position, float scale, float tilt = 0f, float sortOffset = 0f)
    {
        var camera = _screen.Camera;
        float perspective = World.ScaleAt(position.Z);
        _origin = new Vector2(
            camera.OrthogonalWidth / 2f + position.X * perspective,
            camera.OrthogonalHeight / 2f - position.Y * perspective);
        _scale = scale * perspective;
        _tilt = tilt;
        _renderable.Z = position.Z + sortOffset;
        _count = 0;
    }

    /// <param name="x">SVG units right of the drawing's position.</param>
    /// <param name="y">SVG units below the drawing's position.</param>
    /// <param name="rotation">Degrees clockwise.</param>
    /// <param name="scaleX">Different from <paramref name="scaleY"/> costs two extra draw calls.</param>
    public void Draw(ShapeSvg svg, float x, float y, float rotation, float scaleX, float scaleY)
    {
        if (_count == _pieces.Count)
        {
            var added = new SvgRuntime
            {
                XOrigin = HorizontalAlignment.Center, YOrigin = VerticalAlignment.Center,
                HeightUnits = DimensionUnitType.Absolute,
            };
            _root.Children.Add(added);
            _pieces.Add(added);
        }

        var piece = _pieces[_count++];
        var (sin, cos) = MathF.SinCos(_tilt * MathF.PI / 180f);
        // Lay the piece out once instead of once per property.
        piece.SuspendLayout();
        if (piece.Texture != svg) piece.Texture = svg;
        piece.X = _origin.X + (x * cos - y * sin) * _scale;
        piece.Y = _origin.Y + (x * sin + y * cos) * _scale;
        piece.Rotation = -(rotation + _tilt);
        piece.Width = svg.Width * scaleX * _scale;
        piece.Height = svg.Height * scaleY * _scale;
        piece.Visible = true;
        piece.ResumeLayout();
    }

    public void Draw(ShapeSvg svg, float x = 0f, float y = 0f, float rotation = 0f, float scale = 1f) =>
        Draw(svg, x, y, rotation, scale, scale);

    public void End()
    {
        for (int i = _count; i < _pieces.Count; i++) _pieces[i].Visible = false;
    }

    public void Remove() => _screen.Remove(_renderable);
}
