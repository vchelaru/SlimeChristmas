using Shouldly;
using WiimoteLib;
using Xunit;

namespace SlimeChristmas.Tests;

// The report layouts are from wiibrew.org/wiki/Wiimote.
public class WiimoteStateTests
{
    [Fact]
    public void Apply_CameraReport_ReadsButtonsAccelerationAndLights()
    {
        byte[] report =
        [
            0x33,
            0x68, 0x64, // Up and B, plus the low accelerometer bits, which are not buttons.
            0x80, 0x7F, 0x99,
            0x34, 0x12, 0x94, // X 0x134, Y 0x212, size 4.
            0xFF, 0xFF, 0xFF,
            0xC8, 0x20, 0x23, // X 0x2C8, Y 0x020, size 3.
            0xFF, 0xFF, 0xFF,
        ];

        var state = new WiimoteState().Apply(report);

        state.Buttons.ShouldBe(WiimoteButtons.Up | WiimoteButtons.B);
        state.Acceleration.ShouldBe(((byte)0x80, (byte)0x7F, (byte)0x99));
        state.IrPoints.ShouldBe([new IrPoint(0x134, 0x212, 4), new IrPoint(0x2C8, 0x020, 3)]);
    }

    [Fact]
    public void Apply_StatusReport_ReadsBattery() =>
        new WiimoteState().Apply([0x20, 0x00, 0x00, 0x10, 0x00, 0x00, 0x60]).BatteryPercent.ShouldBe(50);

    [Fact]
    public void FirePresses_AOrBGoesDown_CountsOncePerPress()
    {
        var state = new WiimoteState();

        // B down, B held, up, A down.
        foreach (byte buttons in new byte[] { 0x04, 0x04, 0x00, 0x08 }) state = state.Apply([0x30, 0x00, buttons]);

        state.FirePresses.ShouldBe(2);
    }
}
