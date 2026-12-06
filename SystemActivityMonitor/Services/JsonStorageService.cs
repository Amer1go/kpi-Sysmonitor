using System.Text.Json;
using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Domain;

namespace SystemActivityMonitor.Services;

public sealed class JsonStorageService : IStorageService
{
    public string FilePath { get; }

    public JsonStorageService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SystemActivityMonitor");
        Directory.CreateDirectory(folder);
        FilePath = Path.Combine(folder, "history.json");
    }

    public void Load(ActivityHistory history)
    {
        history.Clear();
        if (!File.Exists(FilePath))
            return;

        try
        {
            string json = File.ReadAllText(FilePath);
            var records = JsonSerializer.Deserialize<List<ActivityRecord>>(json);
            if (records != null)
                history.AddRange(records);
        }
        catch (JsonException)
        {
        }
    }

    public void Save(ActivityHistory history)
    {
        string json = JsonSerializer.Serialize(history.ToList());
        File.WriteAllText(FilePath, json);
    }
}
