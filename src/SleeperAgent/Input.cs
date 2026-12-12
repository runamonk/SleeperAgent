using System.Runtime.InteropServices;

namespace SleeperAgent;

// How long since the last keyboard, mouse or controller use. Windows tracks the first two;
// controllers don't count with Windows, so they're polled.
internal sealed class Input : IDisposable
{
    private const int MaxControllers = 4;
    private long _controllerUsed = Environment.TickCount64;
    private volatile bool _running = true;

    public Input() => new Thread(PollControllers) { IsBackground = true, Name = "Controllers" }.Start();

    public TimeSpan Idle
    {
        get
        {
            var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() };
            // Both are 32-bit tick counts, so the subtraction survives the wrap every 49 days.
            var keyboardAndMouse = GetLastInputInfo(ref info) ? unchecked((uint)Environment.TickCount - info.dwTime) : 0u;
            var controller = Environment.TickCount64 - Interlocked.Read(ref _controllerUsed);
            return TimeSpan.FromMilliseconds(Math.Min(keyboardAndMouse, controller));
        }
    }

    public void Dispose() => _running = false;

    private void PollControllers()
    {
        var last = new XINPUT_STATE?[MaxControllers];
        while (_running)
        {
            try
            {
                for (var i = 0; i < MaxControllers; i++)
                {
                    if (XInputGetState(i, out var state) != 0) continue; // Not connected.
                    if (last[i] is { } before && Used(before, state)) Interlocked.Exchange(ref _controllerUsed, Environment.TickCount64);
                    last[i] = state;
                }
            }
            catch (Exception e) when (e is DllNotFoundException or EntryPointNotFoundException) { return; } // No XInput here.
            Thread.Sleep(250);
        }
    }

    // Buttons and triggers count; sticks only past a small wobble, so a resting controller doesn't keep it awake.
    private static bool Used(XINPUT_STATE a, XINPUT_STATE b) =>
        a.dwPacketNumber != b.dwPacketNumber && (a.wButtons != b.wButtons || a.bLeftTrigger != b.bLeftTrigger || a.bRightTrigger != b.bRightTrigger ||
            Math.Abs(a.sThumbLX - b.sThumbLX) > 1000 || Math.Abs(a.sThumbLY - b.sThumbLY) > 1000 ||
            Math.Abs(a.sThumbRX - b.sThumbRX) > 1000 || Math.Abs(a.sThumbRY - b.sThumbRY) > 1000);

    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO { public uint cbSize; public uint dwTime; }

    [StructLayout(LayoutKind.Sequential)]
    private struct XINPUT_STATE
    {
        public uint dwPacketNumber;
        public ushort wButtons;
        public byte bLeftTrigger, bRightTrigger;
        public short sThumbLX, sThumbLY, sThumbRX, sThumbRY;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LASTINPUTINFO info);

    [DllImport("xinput1_4.dll")]
    private static extern int XInputGetState(int userIndex, out XINPUT_STATE state);
}
