using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class ClearStatsCommand : ICommand
{
    private readonly ActivityHistory _history;
    private readonly IStorageService _storage;

    public ClearStatsCommand(ActivityHistory history, IStorageService storage)
    {
        _history = history;
        _storage = storage;
    }

    public string Name => "Очистка статистики";

    public void Execute()
    {
        _history.Clear();
        _storage.Save(_history);
    }
}
