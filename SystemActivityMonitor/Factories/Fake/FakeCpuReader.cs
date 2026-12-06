namespace SystemActivityMonitor.Factories.Fake;

public sealed class FakeCpuReader : ICpuReader
{
    private readonly Random _random = new();

    public float ReadUsage() => (float)(15 + _random.NextDouble() * 45);
}
