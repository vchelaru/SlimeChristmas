namespace WiimoteLib;

/// <summary>The button bytes of a report, the second one in the low half.</summary>
[Flags]
public enum WiimoteButtons
{
    None = 0,
    Two = 0x0001,
    One = 0x0002,
    B = 0x0004,
    A = 0x0008,
    Minus = 0x0010,
    Home = 0x0080,
    Left = 0x0100,
    Right = 0x0200,
    Down = 0x0400,
    Up = 0x0800,
    Plus = 0x1000,
}

/// <summary>
/// A light the camera sees, from 0,0 to 1023,767. The image is as seen from behind the remote:
/// X grows to the right and Y grows upward.
/// </summary>
/// <param name="Size">0 to 15.</param>
public readonly record struct IrPoint(int X, int Y, int Size);

/// <summary>What a remote last reported. The report layouts are at wiibrew.org/wiki/Wiimote.</summary>
public record WiimoteState
{
    public const byte StatusReport = 0x20;
    public const byte AcknowledgeReport = 0x22;

    /// <summary>Buttons, accelerometer and infrared camera together.</summary>
    public const byte CameraReport = 0x33;

    private const int AllButtons = 0x1F9F;

    public WiimoteButtons Buttons { get; init; }

    /// <summary>How often A or B went down so far. Comparing counts can't miss a press between two frames.</summary>
    public int FirePresses { get; init; }

    /// <summary>How often + went down so far.</summary>
    public int PlusPresses { get; init; }

    /// <summary>Raw values. About 128 is no acceleration and gravity adds about 25.</summary>
    public (byte X, byte Y, byte Z) Acceleration { get; init; }

    /// <summary>Only the lights that are in view, at most four.</summary>
    public IReadOnlyList<IrPoint> IrPoints { get; init; } = [];

    /// <summary>0 to 100, or null before the first status report.</summary>
    public int? BatteryPercent { get; init; }

    /// <summary>The state after a report, which starts with its id. An unknown report changes nothing.</summary>
    public WiimoteState Apply(ReadOnlySpan<byte> report)
    {
        // Every report from 0x20 to 0x37 has the buttons in the same place.
        if (report.Length < 3 || report[0] is < StatusReport or > 0x37) return this;

        var buttons = (WiimoteButtons)((report[1] << 8 | report[2]) & AllButtons);
        var pressed = buttons & ~Buttons;
        var state = this with
        {
            Buttons = buttons,
            FirePresses = FirePresses + ((pressed & (WiimoteButtons.A | WiimoteButtons.B)) != 0 ? 1 : 0),
            PlusPresses = PlusPresses + (pressed.HasFlag(WiimoteButtons.Plus) ? 1 : 0),
        };

        if (report[0] == StatusReport && report.Length >= 7)
            return state with { BatteryPercent = Math.Min(100, report[6] * 100 / 192) };

        if (report[0] == CameraReport && report.Length >= 18)
        {
            return state with
            {
                Acceleration = (report[3], report[4], report[5]),
                IrPoints = ParseIrPoints(report.Slice(6, 12)),
            };
        }
        return state;
    }

    private static List<IrPoint> ParseIrPoints(ReadOnlySpan<byte> data)
    {
        var points = new List<IrPoint>(4);
        for (int i = 0; i < 12; i += 3)
        {
            // An empty slot is all ones. A real Y never gets past 767.
            int y = data[i + 1] | (data[i + 2] & 0xC0) << 2;
            if (y < 1023) points.Add(new IrPoint(data[i] | (data[i + 2] & 0x30) << 4, y, data[i + 2] & 0x0F));
        }
        return points;
    }
}
