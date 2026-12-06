using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class StopMonitoringCommand : ICommand
{
    private readonly IMonitoringService _monitoring;

    public StopMonitoringCommand(IMonitoringService monitoring)
    {
        _monitoring = monitoring;
    }

    public string Name => "Остановка мониторинга";

    public void Execute() => _monitoring.Stop();
}
