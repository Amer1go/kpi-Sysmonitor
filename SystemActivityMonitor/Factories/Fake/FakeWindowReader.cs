namespace SystemActivityMonitor.Factories.Fake;

public sealed class FakeWindowReader : IWindowReader
{
    private readonly WindowInfo[] _windows =
    {
        new(1001, "chrome", "YouTube — Google Chrome"),
        new(1002, "devenv", "SystemActivityMonitor — Microsoft Visual Studio"),
        new(1003, "Telegram", "Telegram"),
        new(1004, "firefox", "GitHub — Mozilla Firefox"),
        new(1005, "explorer", "Проводник")
    };

    public WindowInfo? GetActiveWindow()
    {
        DateTime now = DateTime.Now;
        int index = (now.Minute * 4 + now.Second / 15) % _windows.Length;
        return _windows[index];
    }

    public IReadOnlyList<WindowInfo> GetOpenWindows() => _windows;
}
