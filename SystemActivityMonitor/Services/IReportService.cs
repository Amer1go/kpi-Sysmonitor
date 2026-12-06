using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Reports;

namespace SystemActivityMonitor.Services;

public interface IReportService
{
    IReadOnlyList<string> ReportNames { get; }
    IReadOnlyList<string> RendererNames { get; }

    ReportData Build(int reportIndex, int rendererIndex, ActivityFilter filter, Control target);
    void Export(ReportData data, string path);
}
