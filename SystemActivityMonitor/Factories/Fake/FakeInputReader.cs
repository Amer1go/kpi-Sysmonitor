namespace SystemActivityMonitor.Factories.Fake;

public sealed class FakeInputReader : IInputReader
{
    private readonly Random _random = new();
    private DateTime _lastInput = DateTime.Now;

    public void Start()
    {
        _lastInput = DateTime.Now;
    }

    public void Stop()
    {
    }

    public InputCounters TakeCounters()
    {
        if (InIdlePhase())
            return new InputCounters(0, 0, 0, 0);

        return new InputCounters(
            _random.Next(5, 60),
            _random.Next(0, 8),
            _random.Next(0, 2),
            _random.Next(200, 3000));
    }

    public TimeSpan GetIdleTime()
    {
        if (!InIdlePhase())
            _lastInput = DateTime.Now;

        return DateTime.Now - _lastInput;
    }

    private static bool InIdlePhase() => DateTime.Now.Minute % 10 >= 6;
}
