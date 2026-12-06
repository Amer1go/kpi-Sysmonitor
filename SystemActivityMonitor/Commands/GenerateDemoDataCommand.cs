using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class GenerateDemoDataCommand : ICommand
{
    private readonly ActivityHistory _history;
    private readonly IStorageService _storage;

    public GenerateDemoDataCommand(ActivityHistory history, IStorageService storage)
    {
        _history = history;
        _storage = storage;
    }

    public string Name => "Генерация демо-данных";

    public void Execute()
    {
        DemoDataGenerator.Generate(_history);
        _storage.Save(_history);
    }
}
