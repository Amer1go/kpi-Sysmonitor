namespace SystemActivityMonitor.Commands;

public sealed class CommandInvoker
{
    private readonly List<string> _history = new();

    public event Action<ICommand>? Executed;

    public IReadOnlyList<string> History => _history;

    public void Run(ICommand command)
    {
        command.Execute();
        _history.Add($"{DateTime.Now:HH:mm:ss} {command.Name}");
        Executed?.Invoke(command);
    }
}
