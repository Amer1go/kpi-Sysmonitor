namespace SystemActivityMonitor.Services;

public sealed class ServiceRegistry
{
    private readonly Dictionary<Type, object> _services = new();

    public void Register<T>(T service) where T : class
    {
        _services[typeof(T)] = service;
    }

    public T Get<T>() where T : class
    {
        if (_services.TryGetValue(typeof(T), out object? service))
            return (T)service;

        throw new InvalidOperationException($"Сервис {typeof(T).Name} не зарегистрирован.");
    }
}
