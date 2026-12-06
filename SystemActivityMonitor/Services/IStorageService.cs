using SystemActivityMonitor.Collections;

namespace SystemActivityMonitor.Services;

public interface IStorageService
{
    string FilePath { get; }
    void Load(ActivityHistory history);
    void Save(ActivityHistory history);
}
