using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class StartMonitoringCommand : ICommand
{
    private readonly IMonitoringService _monitoring;
    private readonly MonitorSettings _settings;

    public StartMonitoringCommand(IMonitoringService monitoring, MonitorSettings settings)
    {
        _monitoring = monitoring;
        _settings = settings;
    }

    public string Name => "Запуск мониторинга";

    public void Execute()
    {
        _monitoring.Start(
            _settings.CreateFactory(),
            TimeSpan.FromSeconds(_settings.IntervalSeconds),
            TimeSpan.FromMinutes(_settings.IdleMinutes));
    }
}
