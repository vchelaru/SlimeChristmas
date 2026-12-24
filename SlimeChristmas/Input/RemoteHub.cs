using System.Collections.Concurrent;
using System.Diagnostics;
using SlimeChristmas.Logic;
using WiimoteLib;

namespace SlimeChristmas.Input;

/// <summary>Finds Wii remotes in the background and gives each one a seat. Outlives screens, so a restart keeps the seats.</summary>
public sealed class RemoteHub : IDisposable
{
    public const int SeatCount = 3;

    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(2);

    private readonly SeatAssigner<Wiimote> _assigner = new(SeatCount);
    private readonly ConcurrentQueue<Wiimote> _found = [];
    private readonly CancellationTokenSource _stop = new();
    private Task _scan = Task.CompletedTask;

    public IReadOnlyList<RemoteAimInput> Seats { get; } = [new(), new(), new()];
    public bool IsAnyConnected => Seats.Any(seat => seat.IsConnected);

    public void StartScanning() => _scan = Task.Run(ScanAsync);

    /// <summary>Call once per frame. Seats fill and empty only here.</summary>
    public void Update(float seconds, RemoteTuning tuning)
    {
        _assigner.RemoveWhere(remote => !remote.IsConnected);
        while (_found.TryDequeue(out var remote)) remote.PlayerNumber = _assigner.Add(remote) + 1;
        for (int i = 0; i < SeatCount; i++) Seats[i].Update(_assigner[i], seconds, tuning);
    }

    private async Task ScanAsync()
    {
        var open = new List<Wiimote>();
        try
        {
            while (true)
            {
                open.RemoveAll(remote => !remote.IsConnected);
                foreach (string path in Wiimote.FindDevicePaths().Except(open.Select(remote => remote.DevicePath)).ToList())
                {
                    if (open.Count == SeatCount) break;
                    if (await Wiimote.ConnectAsync(path) is not { } remote) continue;
                    open.Add(remote);
                    _found.Enqueue(remote);
                }
                await Task.Delay(ScanInterval, _stop.Token);
            }
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine("Stopped looking for Wii remotes.");
        }
        Parallel.ForEach(open, remote => remote.Dispose());
    }

    public void Dispose()
    {
        _stop.Cancel();
        _scan.Wait(TimeSpan.FromSeconds(2));
    }
}
