namespace SystemActivityMonitor.Factories.Fake;

public sealed class FakeMonitorFactory : IMonitorFactory
{
    public string Name => "симуляция";

    public ICpuReader CreateCpuReader() => new FakeCpuReader();
    public IMemoryReader CreateMemoryReader() => new FakeMemoryReader();
    public IInputReader CreateInputReader() => new FakeInputReader();
    public IWindowReader CreateWindowReader() => new FakeWindowReader();
}
