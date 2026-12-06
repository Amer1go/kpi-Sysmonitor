using SystemActivityMonitor.Factories;
using SystemActivityMonitor.Factories.Fake;
using SystemActivityMonitor.Factories.Real;

namespace SystemActivityMonitor.Services;

public sealed class MonitorSettings
{
    public bool UseSimulation { get; set; }
    public int IntervalSeconds { get; set; } = 5;
    public int IdleMinutes { get; set; } = 2;

    public IMonitorFactory CreateFactory() =>
        UseSimulation ? new FakeMonitorFactory() : new WindowsMonitorFactory();
}
