//////////////////////////////////////////////////////////////////////////////////
//	Wiimote.cs
//	Managed Wiimote Library
//	Written by Brian Peek (http://www.brianpeek.com/)
//	Trimmed and changed for Slime Christmas, see README.md
//////////////////////////////////////////////////////////////////////////////////

using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace WiimoteLib;

/// <summary>
/// One connected remote. All device traffic runs on background tasks. The members can be used from any
/// thread, return at once and don't throw, except that <see cref="Dispose"/> waits briefly.
/// </summary>
public sealed class Wiimote : IDisposable
{
    private const ushort VID = 0x057e;
    private const ushort PID = 0x0306;
    private const ushort PID_TR = 0x0330;

    private const int REPORT_LENGTH = 22;

    private enum OutputReport : byte
    {
        LEDs = 0x11,
        Type = 0x12,
        IR = 0x13,
        Status = 0x15,
        WriteMemory = 0x16,
        IR2 = 0x1a,
    }

    private const int REGISTER_IR = 0x04b00030;
    private const int REGISTER_IR_SENSITIVITY_1 = 0x04b00000;
    private const int REGISTER_IR_SENSITIVITY_2 = 0x04b0001a;
    private const int REGISTER_IR_MODE = 0x04b00033;
    private const byte IR_MODE_EXTENDED = 0x03;

    private static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan AnswerTimeout = TimeSpan.FromSeconds(2);

    // The camera reports about 100 times a second, so silence means something is wrong.
    private const int CameraSilenceMs = 1000;
    private const int LostSilenceMs = 3000;

    private readonly Stream _stream;
    private readonly CancellationTokenSource _stop = new();
    private readonly TaskCompletionSource _firstReport = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Task _service = Task.CompletedTask;
    private volatile TaskCompletionSource<byte>? _acknowledged;
    private volatile WiimoteState _state = new();
    private volatile string? _cameraProblem;
    private volatile int _playerNumber;
    private long _lastReportMs;
    private long _lastCameraReportMs;
    private long _rumbleUntilMs;
    private bool _isRumbling;

    public string DevicePath { get; }

    /// <summary>False once the remote is switched off, out of range or out of battery. It never turns true again.</summary>
    public bool IsConnected => !_stop.IsCancellationRequested;

    public WiimoteState State => _state;

    /// <summary>Whether camera data is arriving, even if no light is in view.</summary>
    public bool IsCameraReporting => Environment.TickCount64 - Interlocked.Read(ref _lastCameraReportMs) < CameraSilenceMs;

    /// <summary>What went wrong the last time the camera was started, or null.</summary>
    public string? CameraProblem => _cameraProblem;

    /// <summary>1 to 4 lights that LED. 0 leaves them as they are.</summary>
    public int PlayerNumber { get => _playerNumber; set => _playerNumber = value; }

    private Wiimote(string devicePath, Stream stream)
    {
        DevicePath = devicePath;
        _stream = stream;
        _lastCameraReportMs = long.MinValue / 2;
    }

    public void Rumble(int milliseconds) => Interlocked.Exchange(ref _rumbleUntilMs, Environment.TickCount64 + milliseconds);

    /// <summary>
    /// The device paths of all remotes Windows knows. One that is switched off can still be among them.
    /// </summary>
    public static List<string> FindDevicePaths()
    {
        var paths = new List<string>();
        HIDImports.HidD_GetHidGuid(out var guid);
        IntPtr hDevInfo = HIDImports.SetupDiGetClassDevsW(ref guid, null, IntPtr.Zero, HIDImports.DIGCF_DEVICEINTERFACE | HIDImports.DIGCF_PRESENT);
        if (hDevInfo == -1) return paths;
        try
        {
            var diData = new HIDImports.SP_DEVICE_INTERFACE_DATA { cbSize = Marshal.SizeOf<HIDImports.SP_DEVICE_INTERFACE_DATA>() };
            for (int index = 0; HIDImports.SetupDiEnumDeviceInterfaces(hDevInfo, IntPtr.Zero, ref guid, index, ref diData); index++)
            {
                if (GetDevicePath(hDevInfo, ref diData) is { } path && IsWiimote(path)) paths.Add(path);
            }
        }
        finally
        {
            HIDImports.SetupDiDestroyDeviceInfoList(hDevInfo);
        }
        return paths;
    }

    private static string? GetDevicePath(IntPtr hDevInfo, ref HIDImports.SP_DEVICE_INTERFACE_DATA diData)
    {
        HIDImports.SetupDiGetDeviceInterfaceDetailW(hDevInfo, ref diData, IntPtr.Zero, 0, out int size, IntPtr.Zero);
        if (size == 0) return null;
        IntPtr detail = Marshal.AllocHGlobal(size);
        try
        {
            // cbSize is the size of the fixed part of the native struct, which depends on its packing.
            Marshal.WriteInt32(detail, IntPtr.Size == 8 ? 8 : 6);
            return HIDImports.SetupDiGetDeviceInterfaceDetailW(hDevInfo, ref diData, detail, size, out _, IntPtr.Zero)
                ? Marshal.PtrToStringUni(detail + 4)
                : null;
        }
        finally
        {
            Marshal.FreeHGlobal(detail);
        }
    }

    private static bool IsWiimote(string devicePath)
    {
        // No access rights are needed to ask for the ids, so this doesn't disturb other devices.
        using var handle = Open(devicePath, 0);
        var attributes = new HIDImports.HIDD_ATTRIBUTES { Size = Marshal.SizeOf<HIDImports.HIDD_ATTRIBUTES>() };
        return !handle.IsInvalid
            && HIDImports.HidD_GetAttributes(handle, ref attributes)
            && attributes is { VendorID: VID, ProductID: PID or PID_TR };
    }

    private static SafeFileHandle Open(string devicePath, FileAccess access) => HIDImports.CreateFileW(
        devicePath, access, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, HIDImports.FILE_FLAG_OVERLAPPED, IntPtr.Zero);

    /// <summary>Connects to a remote and starts its camera. Null when it is switched off or doesn't answer.</summary>
    public static async Task<Wiimote?> ConnectAsync(string devicePath)
    {
        FileStream stream;
        var handle = Open(devicePath, FileAccess.ReadWrite);
        try
        {
            if (handle.IsInvalid) return null;
            stream = new FileStream(handle, FileAccess.ReadWrite, bufferSize: 0, isAsync: true);
        }
        catch (Exception exception) when (IsDeviceError(exception))
        {
            handle.Dispose();
            return null;
        }
        return await ConnectAsync(devicePath, stream).ConfigureAwait(false);
    }

    internal static async Task<Wiimote?> ConnectAsync(string devicePath, Stream stream)
    {
        var wiimote = new Wiimote(devicePath, stream);
        _ = Task.Run(wiimote.ReadReportsAsync);
        try
        {
            // Windows opens a remote that is switched off without complaint. Only a write shows whether it is there.
            await wiimote.WriteReportAsync(OutputReport.Status, 0).ConfigureAwait(false);
            await wiimote._firstReport.Task.WaitAsync(AnswerTimeout, wiimote._stop.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsDeviceError(exception))
        {
            wiimote.Close();
            return null;
        }
        wiimote._service = Task.Run(wiimote.ServeAsync);
        return wiimote;
    }

    private static bool IsDeviceError(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or OperationCanceledException or ObjectDisposedException or TimeoutException;

    private async Task ReadReportsAsync()
    {
        byte[] buffer = new byte[REPORT_LENGTH];
        try
        {
            while (true)
            {
                int length = await _stream.ReadAsync(buffer, _stop.Token).ConfigureAwait(false);
                if (length == 0) break;

                long now = Environment.TickCount64;
                Interlocked.Exchange(ref _lastReportMs, now);
                if (buffer[0] == WiimoteState.CameraReport) Interlocked.Exchange(ref _lastCameraReportMs, now);
                _state = _state.Apply(buffer.AsSpan(0, length));
                if (buffer[0] == WiimoteState.AcknowledgeReport && buffer[3] == (byte)OutputReport.WriteMemory)
                    _acknowledged?.TrySetResult(buffer[4]);
                _firstReport.TrySetResult();
            }
        }
        catch (Exception exception) when (IsDeviceError(exception))
        {
            Debug.WriteLine($"Wiimote read: {exception.Message}");
        }
        _stop.Cancel();
    }

    // The only place that writes once connected, so writes never overlap.
    private async Task ServeAsync()
    {
        try
        {
            int shownPlayer = 0;
            long cameraStartedMs = long.MinValue / 2;
            while (IsConnected)
            {
                long now = Environment.TickCount64;
                // A camera that was only just started gets a moment to begin.
                if (!IsCameraReporting && now - cameraStartedMs > CameraSilenceMs)
                {
                    if (now - Interlocked.Read(ref _lastReportMs) > LostSilenceMs) break;

                    // Plugging in a Nunchuk also stops the reports until they are asked for again.
                    await StartCameraAsync().ConfigureAwait(false);
                    cameraStartedMs = Environment.TickCount64;
                }

                int player = _playerNumber;
                bool shouldRumble = now < Interlocked.Read(ref _rumbleUntilMs);
                if (player != shownPlayer || shouldRumble != _isRumbling)
                {
                    _isRumbling = shouldRumble;
                    await WriteLedsAsync(player).ConfigureAwait(false);
                    shownPlayer = player;
                }
                await Task.Delay(15, _stop.Token).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (IsDeviceError(exception))
        {
            Debug.WriteLine($"Wiimote service: {exception.Message}");
        }

        try
        {
            // It would keep rumbling after the game is gone.
            if (_isRumbling)
            {
                _isRumbling = false;
                await WriteLedsAsync(_playerNumber).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (IsDeviceError(exception))
        {
            Debug.WriteLine($"Wiimote rumble off: {exception.Message}");
        }
        Close();
    }

    private Task WriteLedsAsync(int player) =>
        WriteReportAsync(OutputReport.LEDs, player == 0 ? (byte)0 : (byte)(0x10 << (player - 1)));

    private async Task StartCameraAsync()
    {
        _cameraProblem = null;
        await WriteReportAsync(OutputReport.IR, 0x04).ConfigureAwait(false);
        await Task.Delay(50).ConfigureAwait(false);
        await WriteReportAsync(OutputReport.IR2, 0x04).ConfigureAwait(false);
        await Task.Delay(50).ConfigureAwait(false);

        await WriteDataAsync(REGISTER_IR, 0x08).ConfigureAwait(false);
        // The Wii's own level 3 of 5. The most sensitive setting also picks up lamps and candles.
        await WriteDataAsync(REGISTER_IR_SENSITIVITY_1, 0x02, 0x00, 0x00, 0x71, 0x01, 0x00, 0xaa, 0x00, 0x64).ConfigureAwait(false);
        await WriteDataAsync(REGISTER_IR_SENSITIVITY_2, 0x63, 0x03).ConfigureAwait(false);
        await WriteDataAsync(REGISTER_IR_MODE, IR_MODE_EXTENDED).ConfigureAwait(false);
        await WriteDataAsync(REGISTER_IR, 0x08).ConfigureAwait(false);

        // 0x04 asks for reports all the time instead of only on changes.
        await WriteReportAsync(OutputReport.Type, 0x04, WiimoteState.CameraReport).ConfigureAwait(false);
    }

    private async Task WriteDataAsync(int address, params byte[] data)
    {
        var acknowledged = new TaskCompletionSource<byte>(TaskCreationOptions.RunContinuationsAsynchronously);
        _acknowledged = acknowledged;

        // The remote expects all 16 data bytes even when fewer are used.
        byte[] payload = new byte[21];
        payload[0] = (byte)(address >> 24);
        payload[1] = (byte)(address >> 16);
        payload[2] = (byte)(address >> 8);
        payload[3] = (byte)address;
        payload[4] = (byte)data.Length;
        data.CopyTo(payload, 5);
        await WriteReportAsync(OutputReport.WriteMemory, payload).ConfigureAwait(false);

        try
        {
            byte error = await acknowledged.Task.WaitAsync(TimeSpan.FromMilliseconds(500), _stop.Token).ConfigureAwait(false);
            if (error != 0) _cameraProblem = $"the remote refused a camera setting (register {address:x}, error {error})";
        }
        catch (TimeoutException)
        {
            _cameraProblem = $"the remote did not confirm a camera setting (register {address:x})";
        }
        // The camera can end up without data when it is set up faster than this.
        await Task.Delay(50).ConfigureAwait(false);
    }

    private async Task WriteReportAsync(OutputReport type, params byte[] payload)
    {
        byte[] report = [(byte)type, .. payload];
        // Every report carries the rumble state in this bit.
        if (_isRumbling) report[1] |= 0x01;
        using var timeout = new CancellationTokenSource(WriteTimeout);
        await _stream.WriteAsync(report, timeout.Token).ConfigureAwait(false);
    }

    private void Close()
    {
        _stop.Cancel();
        _stream.Dispose();
    }

    public void Dispose()
    {
        _stop.Cancel();
        _service.Wait(TimeSpan.FromSeconds(1.5));
    }
}
