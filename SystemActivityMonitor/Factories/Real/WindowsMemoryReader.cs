using System.Runtime.InteropServices;

namespace SystemActivityMonitor.Factories.Real;

public sealed class WindowsMemoryReader : IMemoryReader
{
    public MemoryInfo Read()
    {
        var status = new NativeMethods.MEMORYSTATUSEX
        {
            dwLength = (uint)Marshal.SizeOf<NativeMethods.MEMORYSTATUSEX>()
        };
        NativeMethods.GlobalMemoryStatusEx(ref status);

        long totalMb = (long)(status.ullTotalPhys / 1024 / 1024);
        long usedMb = (long)((status.ullTotalPhys - status.ullAvailPhys) / 1024 / 1024);
        return new MemoryInfo(usedMb, totalMb);
    }
}
