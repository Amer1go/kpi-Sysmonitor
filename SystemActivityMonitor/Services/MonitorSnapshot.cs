namespace SystemActivityMonitor.Services;

public sealed record MonitorSnapshot(
    float CpuPercent,
    long UsedMb,
    long TotalMb,
    int TotalKeys,
    int TotalClicks,
    double TotalDistancePx,
    string ActiveWindow,
    bool IsIdle);
