using SystemActivityMonitor.Collections;

namespace SystemActivityMonitor.Reports;

public abstract class Report
{
    protected Report(IReportRenderer renderer)
    {
        Renderer = renderer;
    }

    protected IReportRenderer Renderer { get; }

    protected abstract ReportData BuildData(ActivityHistory history, ActivityFilter filter);

    public ReportData Show(ActivityHistory history, ActivityFilter filter, Control target)
    {
        ReportData data = BuildData(history, filter);
        Renderer.Render(data, target);
        return data;
    }
}
