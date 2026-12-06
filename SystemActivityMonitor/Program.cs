using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Services;
using SystemActivityMonitor.UI;

namespace SystemActivityMonitor;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var history = new ActivityHistory();
        var storage = new JsonStorageService();
        storage.Load(history);

        var services = new ServiceRegistry();
        services.Register(history);
        services.Register<IStorageService>(storage);
        services.Register<IMonitoringService>(new MonitoringService(history, storage));
        services.Register<IReportService>(new ReportService(history));

        Application.Run(new MainForm(services));
    }
}
