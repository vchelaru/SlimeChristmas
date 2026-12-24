using System.Threading.Channels;
using Shouldly;
using SlimeChristmas.Input;
using SlimeChristmas.Logic;
using WiimoteLib;
using Xunit;

namespace SlimeChristmas.Tests;

public class WiimoteTests
{
    [Fact]
    public async Task ConnectAsync_RemoteAnswers_StartsCameraAndLightsPlayerLed()
    {
        using var device = new FakeRemote();
        using var wiimote = (await Wiimote.ConnectAsync("fake", device)).ShouldNotBeNull();
        wiimote.PlayerNumber = 2;

        await WaitUntil(() => wiimote.IsCameraReporting && device.LastLeds != null);

        device.LastLeds.ShouldBe((byte)0x20);
        wiimote.CameraProblem.ShouldBeNull();
    }

    [Fact]
    public async Task ConnectAsync_RemoteIsSwitchedOff_ReturnsNull()
    {
        using var device = new FakeRemote { IsSwitchedOff = true };

        (await Wiimote.ConnectAsync("fake", device)).ShouldBeNull();
    }

    [Fact]
    public async Task IsCameraReporting_ReportsStopped_StartsThemAgain()
    {
        using var device = new FakeRemote();
        using var wiimote = (await Wiimote.ConnectAsync("fake", device)).ShouldNotBeNull();
        await WaitUntil(() => wiimote.IsCameraReporting);

        // What plugging in a Nunchuk does.
        device.IsReporting = false;
        await WaitUntil(() => !wiimote.IsCameraReporting);

        await WaitUntil(() => wiimote.IsCameraReporting);
        wiimote.IsConnected.ShouldBeTrue();
    }

    [Theory]
    [InlineData(true)] // Windows reports the loss.
    [InlineData(false)] // The remote just goes quiet.
    public async Task IsConnected_RemoteLost_TurnsFalse(bool isReported)
    {
        using var device = new FakeRemote();
        using var wiimote = (await Wiimote.ConnectAsync("fake", device)).ShouldNotBeNull();
        await WaitUntil(() => wiimote.IsCameraReporting);

        if (isReported) device.FailReads();
        else device.IsSilent = true;

        await WaitUntil(() => !wiimote.IsConnected);
    }

    [Fact]
    public async Task WasPausePressed_PlusHeld_IsTrueForOneUpdate()
    {
        using var device = new FakeRemote();
        using var wiimote = (await Wiimote.ConnectAsync("fake", device)).ShouldNotBeNull();
        var tuning = new RemoteTuning { Sensitivity = 1f, SmoothingSeconds = 0f, VerticalOffset = 0f };
        var input = new RemoteAimInput();
        input.Update(wiimote, 0.016f, tuning);
        input.WasPausePressed.ShouldBeFalse();

        device.HighButtons = 0x10;
        await WaitUntil(() => wiimote.State.Buttons == WiimoteButtons.Plus);

        input.Update(wiimote, 0.016f, tuning);
        input.WasPausePressed.ShouldBeTrue();
        input.WasFirePressed.ShouldBeFalse();
        input.Update(wiimote, 0.016f, tuning);
        input.WasPausePressed.ShouldBeFalse();
    }

    [Fact]
    public async Task Dispose_WhileRumbling_StopsTheRumble()
    {
        using var device = new FakeRemote();
        var wiimote = (await Wiimote.ConnectAsync("fake", device)).ShouldNotBeNull();
        wiimote.PlayerNumber = 1;
        wiimote.Rumble(60_000);
        await WaitUntil(() => device.LastLeds == 0x11);

        wiimote.Dispose();

        device.LastLeds.ShouldBe((byte)0x10);
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (int i = 0; i < 1000 && !condition(); i++) await Task.Delay(10);
        condition().ShouldBeTrue();
    }

    /// <summary>Answers like a remote does, per wiibrew.org/wiki/Wiimote.</summary>
    private sealed class FakeRemote : Stream
    {
        private readonly Channel<byte[]> _reports = Channel.CreateUnbounded<byte[]>();
        private readonly Timer _timer;

        /// <summary>The byte with the D-pad and +.</summary>
        public byte HighButtons { get; set; }

        public FakeRemote() => _timer = new Timer(_ =>
        {
            if (IsReporting && !IsSilent) _reports.Writer.TryWrite([0x33, HighButtons, 0, 0x80, 0x80, 0x99, .. Enumerable.Repeat((byte)0xFF, 12)]);
        }, null, 0, 10);

        public volatile bool IsSwitchedOff;
        public volatile bool IsReporting;

        /// <summary>Takes everything it is sent and never answers.</summary>
        public volatile bool IsSilent;

        public byte? LastLeds { get; private set; }

        public void FailReads() => _reports.Writer.TryComplete(new IOException("The device is not connected."));

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
        {
            try
            {
                byte[] report = await _reports.Reader.ReadAsync(token);
                report.CopyTo(buffer);
                return report.Length;
            }
            catch (ChannelClosedException exception)
            {
                throw exception.InnerException!;
            }
        }

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> report, CancellationToken token = default)
        {
            if (IsSwitchedOff) throw new IOException("The I/O operation has been aborted.");
            if (IsSilent) return ValueTask.CompletedTask;
            switch (report.Span[0])
            {
                case 0x11: LastLeds = report.Span[1]; break;
                case 0x12: IsReporting = report.Span[2] == 0x33; break;
                case 0x15: _reports.Writer.TryWrite([0x20, 0, 0, 0x10, 0, 0, 0xC0]); break;
                case 0x16: _reports.Writer.TryWrite([0x22, 0, 0, 0x16, 0]); break;
            }
            return ValueTask.CompletedTask;
        }

        protected override void Dispose(bool disposing) => _timer.Dispose();

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
