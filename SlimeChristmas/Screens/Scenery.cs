using System.Numerics;
using FlatRedBall2;
using FlatRedBall2.Rendering;
using SlimeChristmas.Entities;
using Color = Microsoft.Xna.Framework.Color;

namespace SlimeChristmas.Screens;

/// <summary>Flat-color placeholder backdrop: evening sky, hills, and a snow field that ends at the horizon.</summary>
public static class Scenery
{
    public static void AddTo(Screen screen)
    {
        float width = screen.Camera.OrthogonalWidth;
        float height = screen.Camera.OrthogonalHeight;
        screen.Camera.BackgroundColor = new Color(72, 92, 150);

        // Sky and hills are drawn at Z = 0, so these are screen positions; draw order is add order.
        screen.Add(ShapeHelper.Circle(430f, 250f, 44f, new Color(250, 244, 214)));
        var farHill = new Color(150, 172, 212);
        screen.Add(ShapeHelper.Ellipse(-420f, -10f, 420f, 130f, farHill));
        screen.Add(ShapeHelper.Ellipse(330f, -10f, 520f, 105f, farHill));
        for (int i = 0; i < 26; i++)
        {
            float x = -width / 2f + 20f + i * 50f + (i * 37 % 23);
            AddTree(screen, x, 34f + i * 53 % 29);
        }
        screen.Add(ShapeHelper.Rect(0f, -height / 4f, width, height / 2f, new Color(226, 236, 248)));

        // Drifts lie on the ground at real depths, which makes the field read as receding.
        // Their own layer, because their negative Z would sort them behind the field.
        var drifts = new Layer("Drifts");
        screen.Layers.Add(drifts);
        var random = new Random(7);
        for (int i = 0; i < 46; i++)
        {
            float z = -2600f + 3000f * MathF.Sqrt(i / 46f);
            float halfWidth = 640f * (World.PerspectiveDistance - z) / World.PerspectiveDistance;
            float radius = 70f + 110f * random.NextSingle();
            var drift = ShapeHelper.Ellipse(
                (random.NextSingle() * 2f - 1f) * halfWidth, World.GroundY,
                radius, radius * 0.5f * ShapeHelper.GroundFlattening(z),
                i % 2 == 0 ? new Color(240, 246, 253) : new Color(214, 226, 243));
            drift.Z = z;
            screen.Add(drift, drifts);
        }
    }

    private static void AddTree(Screen screen, float x, float height) => screen.Add(ShapeHelper.Polygon(
        [new Vector2(x - height * 0.32f, -2f), new Vector2(x + height * 0.32f, -2f), new Vector2(x, height)],
        new Color(70, 104, 128)));
}
