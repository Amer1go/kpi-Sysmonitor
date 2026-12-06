using System.Diagnostics;
using System.Text;

namespace SystemActivityMonitor.Factories.Real;

public sealed class WindowsWindowReader : IWindowReader
{
    public WindowInfo? GetActiveWindow()
    {
        IntPtr handle = NativeMethods.GetForegroundWindow();
        if (handle == IntPtr.Zero)
            return null;

        var title = new StringBuilder(256);
        NativeMethods.GetWindowText(handle, title, title.Capacity);
        NativeMethods.GetWindowThreadProcessId(handle, out uint processId);

        return new WindowInfo((int)processId, GetProcessName((int)processId), title.ToString());
    }

    public IReadOnlyList<WindowInfo> GetOpenWindows()
    {
        var result = new List<WindowInfo>();
        foreach (Process process in Process.GetProcesses())
        {
            try
            {
                if (process.MainWindowHandle != IntPtr.Zero && !string.IsNullOrEmpty(process.MainWindowTitle))
                    result.Add(new WindowInfo(process.Id, process.ProcessName, process.MainWindowTitle));
            }
            catch (Exception)
            {
            }
            finally
            {
                process.Dispose();
            }
        }
        return result;
    }

    private static string GetProcessName(int processId)
    {
        try
        {
            using Process process = Process.GetProcessById(processId);
            return process.ProcessName;
        }
        catch (Exception)
        {
            return "unknown";
        }
    }
}
