namespace SystemActivityMonitor.Reports;

public interface IReportRenderer
{
    string Name { get; }
    void Render(ReportData data, Control target);
}
