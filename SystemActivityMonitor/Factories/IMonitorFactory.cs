namespace SystemActivityMonitor.Factories;

public interface IMonitorFactory
{
    string Name { get; }
    ICpuReader CreateCpuReader();
    IMemoryReader CreateMemoryReader();
    IInputReader CreateInputReader();
    IWindowReader CreateWindowReader();
}
