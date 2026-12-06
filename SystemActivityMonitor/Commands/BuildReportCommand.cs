using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Reports;
using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.Commands;

public sealed class BuildReportCommand : ICommand
{
    private readonly IReportService _reports;
    private readonly int _reportIndex;
    private readonly int _rendererIndex;
    private readonly ActivityFilter _filter;
    private readonly Control _target;

    public BuildReportCommand(IReportService reports, int reportIndex, int rendererIndex,
        ActivityFilter filter, Control target)
    {
        _reports = reports;
        _reportIndex = reportIndex;
        _rendererIndex = rendererIndex;
        _filter = filter;
        _target = target;
    }

    public string Name => "Построение отчёта";

    public ReportData? Result { get; private set; }

    public void Execute()
    {
        Result = _reports.Build(_reportIndex, _rendererIndex, _filter, _target);
    }
}
