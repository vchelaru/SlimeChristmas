using SlimeChristmas.Input;
using SlimeChristmas.Logic;
using WiimoteLib;
using WiiRemoteTest;

// Shows what the game would get from the Wii remotes, and what to do when something is missing.
const int FrameMs = 16;
const int FramesPerRefresh = 12;

using var json = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "tuning.json"));
var tuning = Tuning.FromJson(json).Remote;
using var remotes = new RemoteHub();
remotes.StartScanning();

bool isRunning = true;
Console.CancelKeyPress += (_, e) => { e.Cancel = true; isRunning = false; };
string lastText = "";
if (!Console.IsOutputRedirected) Console.Clear();

for (int frame = 0; isRunning; frame++)
{
    remotes.Update(FrameMs / 1000f, tuning);
    if (frame % FramesPerRefresh == 0) Show(Describe());
    Thread.Sleep(FrameMs);
}

string Describe()
{
    var lines = new List<string> { "WII REMOTE TEST   (Ctrl+C stops it)", "" };
    var paired = BluetoothRemotes.Find();
    int ready = remotes.Seats.Count(seat => seat.IsConnected);

    if (paired != null)
    {
        lines.Add($"Paired with Windows: {paired.Count}");
        lines.AddRange(paired.Select(remote => $"  {remote.Name}: {(remote.IsConnected ? "connected" : "not connected")}"));
    }
    lines.Add($"Connected to this test: {ready}");
    lines.Add("");

    for (int i = 0; i < remotes.Seats.Count; i++)
    {
        if (remotes.Seats[i].IsConnected) lines.AddRange(DescribeRemote(i + 1, remotes.Seats[i]));
    }

    if (ready == 0) lines.AddRange(ExplainNoRemote(paired));
    else if (paired != null && paired.Count > ready && ready < RemoteHub.SeatCount)
        lines.Add("To add another paired remote, press any button on it. It takes a few seconds.");
    return string.Join("\n", lines);
}

static string[] ExplainNoRemote(List<BluetoothRemotes.Paired>? paired)
{
    if (paired == null)
    {
        return
        [
            "PROBLEM: Bluetooth is switched off, or this PC has none.",
            "WHAT TO DO: Turn it on in Settings > Bluetooth & devices, or plug in a Bluetooth adapter.",
        ];
    }
    if (paired.Count == 0)
    {
        return
        [
            "PROBLEM: No Wii remote is paired with this PC.",
            "WHAT TO DO:",
            "  1. Press Windows+R, paste this and press Enter:",
            "       shell:::{A8A91A66-3A7D-4424-8D24-04E180695C7A}",
            "  2. Click 'Add a device'.",
            "  3. Take off the remote's battery cover and press the small red SYNC button. The lights blink.",
            "  4. Pick 'Nintendo RVL-CNT-01' (or '...-01-TR') and click Next.",
            "  5. When it asks for a code, leave it empty and click Next.",
            "  If the lights stop blinking before you are done, press SYNC again.",
            "This window notices the remote by itself.",
        ];
    }
    if (paired.All(remote => !remote.IsConnected))
    {
        return
        [
            "PROBLEM: A Wii remote is paired, but it is not connected right now.",
            "WHAT TO DO: Press any button on it and wait a few seconds.",
            "  If the lights blink and go out again, check the batteries. If those are good, remove the remote in",
            "  Settings > Bluetooth & devices > Devices, then pair it again.",
        ];
    }
    return
    [
        "PROBLEM: Windows says a remote is connected, but it does not answer.",
        "WHAT TO DO: Wait 10 seconds. If this stays, hold the remote's POWER button until its lights go out, then",
        "  press any other button. If that doesn't help, remove it in Settings > Bluetooth & devices > Devices",
        "  and pair it again. Close other programs that use Wii remotes, such as Dolphin or Steam.",
    ];
}

static IEnumerable<string> DescribeRemote(int player, RemoteAimInput seat)
{
    var remote = seat.Remote!;
    var state = remote.State;
    var (x, y, z) = state.Acceleration;
    yield return $"PLAYER {player}   battery {(state.BatteryPercent is { } percent ? $"about {percent}%" : "unknown")}";
    yield return $"  Buttons:         {(state.Buttons == WiimoteButtons.None ? "none pressed" : state.Buttons)}   (throws: {state.FirePresses})";
    yield return $"  Accelerometer:   {x}, {y}, {z}";
    yield return $"  Lights in view:  {(state.IrPoints.Count == 0 ? "none" : string.Join("  ", state.IrPoints.Select(point => $"({point.X}, {point.Y})")))}";
    yield return $"  Aiming at:       {seat.ScreenPosition.X * 100f:0}% from the left, {seat.ScreenPosition.Y * 100f:0}% from the top";

    if (!remote.IsCameraReporting)
    {
        yield return "  PROBLEM: The buttons work, but the remote's camera sends nothing, so it can't aim.";
        yield return "  WHAT TO DO: Wait 5 seconds, it is retried by itself. If this stays, take a battery out, put it back";
        yield return $"    and press a button. Detail to pass on: {remote.CameraProblem ?? "the camera settings were accepted"}.";
    }
    else if (state.IrPoints.Count == 0)
    {
        yield return "  PROBLEM: The remote's camera works, but it sees no sensor bar.";
        yield return "  WHAT TO DO: Point it at the sensor bar from 1 to 3 meters away. The bar needs power: a Wii that is on,";
        yield return "    USB or batteries. A phone camera can often show its lights glowing.";
    }
    else if (state.IrPoints.Count == 1)
    {
        yield return "  NOTE: It sees one end of the sensor bar only. Step back or point more toward the middle of the bar.";
    }
    else if (state.IrPoints.Count > 2)
    {
        yield return "  NOTE: It sees extra lights. Lamps, candles, fairy lights and the sun can confuse the aim.";
    }
    else
    {
        yield return "  GOOD: Everything works.";
    }
    yield return "";
}

void Show(string text)
{
    if (text == lastText) return;
    if (Console.IsOutputRedirected)
    {
        Console.WriteLine(text + "\n");
    }
    else
    {
        // Overwriting in place doesn't flicker. Spaces cover what the last text left behind.
        int width = Math.Max(1, Console.WindowWidth - 1);
        var lines = text.Split('\n').ToList();
        while (lines.Count < lastText.Split('\n').Length) lines.Add("");
        Console.SetCursorPosition(0, 0);
        Console.Write(string.Join("\n", lines
            .Take(Math.Max(1, Console.WindowHeight - 1))
            .Select(line => (line.Length > width ? line[..width] : line).PadRight(width))));
    }
    lastText = text;
}
