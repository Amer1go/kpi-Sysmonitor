namespace SystemActivityMonitor.Factories.Real;

public sealed class WindowsCpuReader : ICpuReader
{
    private long _prevIdle;
    private long _prevKernel;
    private long _prevUser;

    public WindowsCpuReader()
    {
        NativeMethods.GetSystemTimes(out _prevIdle, out _prevKernel, out _prevUser);
    }

    public float ReadUsage()
    {
        NativeMethods.GetSystemTimes(out long idle, out long kernel, out long user);

        long idleDelta = idle - _prevIdle;
        long totalDelta = (kernel - _prevKernel) + (user - _prevUser);

        _prevIdle = idle;
        _prevKernel = kernel;
        _prevUser = user;

        if (totalDelta <= 0)
            return 0;

        return (float)((totalDelta - idleDelta) * 100.0 / totalDelta);
    }
}
