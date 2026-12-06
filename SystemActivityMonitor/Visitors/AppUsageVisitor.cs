using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Visitors;

public sealed class AppUsageVisitor : ActivityVisitorBase
{
    private static readonly HashSet<string> Browsers = new(StringComparer.OrdinalIgnoreCase)
    {
        "chrome", "msedge", "firefox", "opera", "brave", "vivaldi", "browser"
    };

    public Dictionary<string, TimeSpan> TimeByApp { get; } = new(StringComparer.OrdinalIgnoreCase);
    public TimeSpan TotalTime { get; private set; }
    public TimeSpan BrowserTime { get; private set; }

    public double BrowserPercent =>
        TotalTime.TotalSeconds == 0 ? 0 : BrowserTime.TotalSeconds * 100 / TotalTime.TotalSeconds;

    public static bool IsBrowser(string processName) => Browsers.Contains(processName);

    public override void Visit(WindowActivity activity)
    {
        if (activity.EventType != WindowEventType.Activated)
            return;

        TimeByApp.TryGetValue(activity.ProcessName, out TimeSpan time);
        TimeByApp[activity.ProcessName] = time + activity.FocusDuration;

        TotalTime += activity.FocusDuration;
        if (IsBrowser(activity.ProcessName))
            BrowserTime += activity.FocusDuration;
    }
}
