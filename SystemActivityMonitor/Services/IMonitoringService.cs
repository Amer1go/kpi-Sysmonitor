using SystemActivityMonitor.Factories;

namespace SystemActivityMonitor.Services;

public interface IMonitoringService
{
    event Action<MonitorSnapshot>? Updated;
    event Action<string, string>? Log;

    bool IsRunning { get; }

    void Start(IMonitorFactory factory, TimeSpan interval, TimeSpan idleThreshold);
    void Stop();
}
