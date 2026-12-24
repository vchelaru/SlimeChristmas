using System.Runtime.InteropServices;

namespace WiiRemoteTest;

/// <summary>What Windows itself knows about paired Wii remotes. Only reads, never pairs or searches.</summary>
public static class BluetoothRemotes
{
    public record Paired(string Name, bool IsConnected);

    /// <returns>Null when Bluetooth is off or missing.</returns>
    public static List<Paired>? Find()
    {
        var radioParameters = new BLUETOOTH_FIND_RADIO_PARAMS { dwSize = Marshal.SizeOf<BLUETOOTH_FIND_RADIO_PARAMS>() };
        IntPtr radioSearch = BluetoothFindFirstRadio(ref radioParameters, out IntPtr radio);
        if (radioSearch == IntPtr.Zero) return null;
        CloseHandle(radio);
        BluetoothFindRadioClose(radioSearch);

        var remotes = new List<Paired>();
        var parameters = new BLUETOOTH_DEVICE_SEARCH_PARAMS
        {
            dwSize = Marshal.SizeOf<BLUETOOTH_DEVICE_SEARCH_PARAMS>(),
            fReturnAuthenticated = true, fReturnRemembered = true, fReturnConnected = true,
        };
        var device = new BLUETOOTH_DEVICE_INFO { dwSize = Marshal.SizeOf<BLUETOOTH_DEVICE_INFO>() };
        IntPtr search = BluetoothFindFirstDevice(ref parameters, ref device);
        if (search == IntPtr.Zero) return remotes;
        do
        {
            if (device.szName.StartsWith("Nintendo RVL-CNT")) remotes.Add(new Paired(device.szName, device.fConnected));
        }
        while (BluetoothFindNextDevice(search, ref device));
        BluetoothFindDeviceClose(search);
        return remotes;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BLUETOOTH_FIND_RADIO_PARAMS
    {
        public int dwSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BLUETOOTH_DEVICE_SEARCH_PARAMS
    {
        public int dwSize;
        public bool fReturnAuthenticated;
        public bool fReturnRemembered;
        public bool fReturnUnknown;
        public bool fReturnConnected;
        public bool fIssueInquiry;
        public byte cTimeoutMultiplier;
        public IntPtr hRadio;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEMTIME
    {
        public ushort wYear, wMonth, wDayOfWeek, wDay, wHour, wMinute, wSecond, wMilliseconds;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct BLUETOOTH_DEVICE_INFO
    {
        public int dwSize;
        public ulong Address;
        public uint ulClassofDevice;
        public bool fConnected;
        public bool fRemembered;
        public bool fAuthenticated;
        public SYSTEMTIME stLastSeen;
        public SYSTEMTIME stLastUsed;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 248)]
        public string szName;
    }

    [DllImport("bthprops.cpl", SetLastError = true)]
    private static extern IntPtr BluetoothFindFirstRadio(ref BLUETOOTH_FIND_RADIO_PARAMS parameters, out IntPtr radio);

    [DllImport("bthprops.cpl", SetLastError = true)]
    private static extern bool BluetoothFindRadioClose(IntPtr search);

    [DllImport("bthprops.cpl", SetLastError = true)]
    private static extern IntPtr BluetoothFindFirstDevice(ref BLUETOOTH_DEVICE_SEARCH_PARAMS parameters, ref BLUETOOTH_DEVICE_INFO device);

    [DllImport("bthprops.cpl", SetLastError = true)]
    private static extern bool BluetoothFindNextDevice(IntPtr search, ref BLUETOOTH_DEVICE_INFO device);

    [DllImport("bthprops.cpl", SetLastError = true)]
    private static extern bool BluetoothFindDeviceClose(IntPtr search);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);
}
