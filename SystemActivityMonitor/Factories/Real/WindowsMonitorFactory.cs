namespace SystemActivityMonitor.Factories.Real;

public sealed class WindowsMonitorFactory : IMonitorFactory
{
    public string Name => "реальные данные Windows";

    public ICpuReader CreateCpuReader() => new WindowsCpuReader();
    public IMemoryReader CreateMemoryReader() => new WindowsMemoryReader();
    public IInputReader CreateInputReader() => new WindowsInputReader();
    public IWindowReader CreateWindowReader() => new WindowsWindowReader();
}
