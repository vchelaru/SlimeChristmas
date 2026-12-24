using System.Numerics;
using Shouldly;
using SlimeChristmas.Logic;
using WiimoteLib;
using Xunit;

namespace SlimeChristmas.Tests;

public class RemotePointerTests
{
    private static readonly RemoteTuning Unsmoothed = new() { Sensitivity = 1f, SmoothingSeconds = 0f, VerticalOffset = 0f };

    [Fact]
    public void Update_BarLowerLeftInPicture_PointsUpperRight()
    {
        var pointer = new RemotePointer();

        // The middle is 256 left of the picture's center, a quarter of its width, and 144 below it.
        pointer.Update([new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, Unsmoothed);

        ShouldBeNear(pointer.Position, new Vector2(0.75f, 0.25f));
    }

    [Theory]
    [InlineData(40f)]
    [InlineData(-75f)]
    public void Update_RemoteRolled_PointsAtTheSamePlace(float degrees)
    {
        var pointer = new RemotePointer();

        pointer.Update([Rolled(356, 240, degrees), Rolled(156, 240, degrees)], 0.016f, Unsmoothed);

        ShouldBeNear(pointer.Position, new Vector2(0.75f, 0.25f));
    }

    [Theory]
    [InlineData(416)] // The left end is the one still in view, moved 60 to the right.
    [InlineData(616)] // The right end.
    public void Update_OneEndLost_FollowsTheOther(int x)
    {
        var pointer = new RemotePointer();
        pointer.Update([new IrPoint(356, 384, 3), new IrPoint(556, 384, 3)], 0.016f, Unsmoothed);

        pointer.Update([new IrPoint(x, 384, 3)], 0.016f, Unsmoothed);

        // The middle went from 456 to 516.
        ShouldBeNear(pointer.Position, new Vector2(0.5f - 4f / 1024f, 0.5f));
    }

    [Fact]
    public void IsAiming_OnlyWhileBarIsOrJustWasInView()
    {
        var pointer = new RemotePointer();
        pointer.Update([], 0.016f, Unsmoothed);
        pointer.IsAiming.ShouldBeFalse();

        pointer.Update([new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, Unsmoothed);
        pointer.IsAiming.ShouldBeTrue();

        pointer.Update([], 0.3f, Unsmoothed);
        pointer.IsAiming.ShouldBeTrue();
        pointer.Update([], 0.3f, Unsmoothed);
        pointer.IsAiming.ShouldBeFalse();
    }

    [Fact]
    public void Update_BarSeenAgainAfterAGap_JumpsWithoutSmoothing()
    {
        var pointer = new RemotePointer();

        pointer.Update([new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, new RemoteTuning { Sensitivity = 1f, SmoothingSeconds = 5f, VerticalOffset = 0f });

        ShouldBeNear(pointer.Position, new Vector2(0.75f, 0.25f));
    }

    [Fact]
    public void Update_NoLights_StaysPut()
    {
        var pointer = new RemotePointer();
        pointer.Update([new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, Unsmoothed);

        pointer.Update([], 0.016f, Unsmoothed);

        ShouldBeNear(pointer.Position, new Vector2(0.75f, 0.25f));
    }

    [Fact]
    public void Update_StrayLight_KeepsFollowingTheBar()
    {
        var pointer = new RemotePointer();
        pointer.Update([new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, Unsmoothed);

        pointer.Update([new IrPoint(900, 700, 15), new IrPoint(156, 240, 3), new IrPoint(356, 240, 3)], 0.016f, Unsmoothed);

        ShouldBeNear(pointer.Position, new Vector2(0.75f, 0.25f));
    }

    [Fact]
    public void Update_VerticalOffset_MovesPointerDown()
    {
        var pointer = new RemotePointer();
        var tuning = new RemoteTuning { Sensitivity = 1f, SmoothingSeconds = 0f, VerticalOffset = 0.3f };

        pointer.Update([new IrPoint(412, 384, 3), new IrPoint(612, 384, 3)], 0.016f, tuning);

        ShouldBeNear(pointer.Position, new Vector2(0.5f, 0.8f));
    }

    [Theory]
    [InlineData(4, 0f, 0.5f)] // Tremor: moves less than half of the way in a frame.
    [InlineData(400, 0.9f, 1f)] // A real movement: nearly there at once.
    public void Update_Smoothing_StopsJitterButNotMovement(int moved, float minShare, float maxShare)
    {
        var pointer = new RemotePointer();
        var tuning = new RemoteTuning { Sensitivity = 1f, SmoothingSeconds = 0.05f, VerticalOffset = 0f };

        pointer.Update([new IrPoint(412, 384, 3), new IrPoint(612, 384, 3)], 1f / 60f, tuning);
        pointer.Update([new IrPoint(412 - moved, 384, 3), new IrPoint(612 - moved, 384, 3)], 1f / 60f, tuning);

        float share = (pointer.Position.X - 0.5f) / (moved / 1024f);
        share.ShouldBeInRange(minShare, maxShare);
    }

    private static IrPoint Rolled(int x, int y, float degrees)
    {
        var point = Vector2.Transform(new Vector2(x, y), Matrix3x2.CreateRotation(degrees * MathF.PI / 180f, new Vector2(512f, 384f)));
        return new IrPoint((int)MathF.Round(point.X), (int)MathF.Round(point.Y), 3);
    }

    private static void ShouldBeNear(Vector2 actual, Vector2 expected) =>
        Vector2.Distance(actual, expected).ShouldBeLessThan(0.003f, $"{actual} instead of {expected}");
}
