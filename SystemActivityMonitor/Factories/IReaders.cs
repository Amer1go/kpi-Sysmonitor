namespace SystemActivityMonitor.Factories;

public sealed record MemoryInfo(long UsedMb, long TotalMb);

public sealed record InputCounters(int KeyPresses, int LeftClicks, int RightClicks, double DistancePx);

public sealed record WindowInfo(int ProcessId, string ProcessName, string Title);

public interface ICpuReader
{
    float ReadUsage();
}

public interface IMemoryReader
{
    MemoryInfo Read();
}

public interface IInputReader
{
    void Start();
    void Stop();
    InputCounters TakeCounters();
    TimeSpan GetIdleTime();
}

public interface IWindowReader
{
    WindowInfo? GetActiveWindow();
    IReadOnlyList<WindowInfo> GetOpenWindows();
}
