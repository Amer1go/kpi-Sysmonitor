using SystemActivityMonitor.Reports;
using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class ExportReportCommand : ICommand
{
    private readonly IReportService _reports;
    private readonly ReportData _data;
    private readonly string _path;

    public ExportReportCommand(IReportService reports, ReportData data, string path)
    {
        _reports = reports;
        _data = data;
        _path = path;
    }

    public string Name => "Экспорт отчёта";

    public void Execute() => _reports.Export(_data, _path);
}
