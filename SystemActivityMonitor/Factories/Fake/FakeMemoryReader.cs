namespace SystemActivityMonitor.Factories.Fake;

public sealed class FakeMemoryReader : IMemoryReader
{
    private readonly Random _random = new();

    public MemoryInfo Read() => new(6000 + _random.Next(0, 3000), 16384);
}
