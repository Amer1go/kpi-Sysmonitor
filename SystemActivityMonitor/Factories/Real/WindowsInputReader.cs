using System.Runtime.InteropServices;

namespace SystemActivityMonitor.Factories.Real;

public sealed class WindowsInputReader : IInputReader
{
    private readonly NativeMethods.HookProc _keyboardProc;
    private readonly NativeMethods.HookProc _mouseProc;
    private IntPtr _keyboardHook;
    private IntPtr _mouseHook;

    private int _keys;
    private int _leftClicks;
    private int _rightClicks;
    private double _distance;
    private Point? _lastPoint;

    public WindowsInputReader()
    {
        _keyboardProc = KeyboardCallback;
        _mouseProc = MouseCallback;
    }

    public void Start()
    {
        IntPtr module = NativeMethods.GetModuleHandle(null);
        _keyboardHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _keyboardProc, module, 0);
        _mouseHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _mouseProc, module, 0);
    }

    public void Stop()
    {
        if (_keyboardHook != IntPtr.Zero)
            NativeMethods.UnhookWindowsHookEx(_keyboardHook);
        if (_mouseHook != IntPtr.Zero)
            NativeMethods.UnhookWindowsHookEx(_mouseHook);

        _keyboardHook = IntPtr.Zero;
        _mouseHook = IntPtr.Zero;
    }

    public InputCounters TakeCounters()
    {
        var result = new InputCounters(_keys, _leftClicks, _rightClicks, _distance);
        _keys = 0;
        _leftClicks = 0;
        _rightClicks = 0;
        _distance = 0;
        return result;
    }

    public TimeSpan GetIdleTime()
    {
        var info = new NativeMethods.LASTINPUTINFO
        {
            cbSize = (uint)Marshal.SizeOf<NativeMethods.LASTINPUTINFO>()
        };
        NativeMethods.GetLastInputInfo(ref info);

        uint idleMs = (uint)Environment.TickCount - info.dwTime;
        return TimeSpan.FromMilliseconds(idleMs);
    }

    private IntPtr KeyboardCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int message = (int)wParam;
            if (message == NativeMethods.WM_KEYDOWN || message == NativeMethods.WM_SYSKEYDOWN)
                _keys++;
        }
        return NativeMethods.CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
    }

    private IntPtr MouseCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int message = (int)wParam;
            if (message == NativeMethods.WM_LBUTTONDOWN)
            {
                _leftClicks++;
            }
            else if (message == NativeMethods.WM_RBUTTONDOWN)
            {
                _rightClicks++;
            }
            else if (message == NativeMethods.WM_MOUSEMOVE)
            {
                var point = new Point(Marshal.ReadInt32(lParam), Marshal.ReadInt32(lParam, 4));
                if (_lastPoint.HasValue)
                {
                    int dx = point.X - _lastPoint.Value.X;
                    int dy = point.Y - _lastPoint.Value.Y;
                    _distance += Math.Sqrt(dx * dx + dy * dy);
                }
                _lastPoint = point;
            }
        }
        return NativeMethods.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
    }
}
