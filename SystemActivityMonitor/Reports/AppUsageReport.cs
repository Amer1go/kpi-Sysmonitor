using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Visitors;

namespace SystemActivityMonitor.Reports;

public sealed class AppUsageReport : Report
{
    public AppUsageReport(IReportRenderer renderer) : base(renderer)
    {
    }

    protected override ReportData BuildData(ActivityHistory history, ActivityFilter filter)
    {
        var visitor = new AppUsageVisitor();
        history.Accept(visitor, filter);

        var data = new ReportData
        {
            Title = "Время по приложениям и % в веб-браузере",
            Columns = new[] { "Приложение", "Время", "% времени", "Браузер" }
        };

        foreach (var pair in visitor.TimeByApp.OrderByDescending(p => p.Value))
        {
            double percent = visitor.TotalTime.TotalSeconds == 0
                ? 0
                : pair.Value.TotalSeconds * 100 / visitor.TotalTime.TotalSeconds;

            data.Rows.Add(new[]
            {
                pair.Key,
                ReportData.FormatTime(pair.Value),
                percent.ToString("0.0"),
                AppUsageVisitor.IsBrowser(pair.Key) ? "да" : ""
            });
        }

        data.Summary = $"В веб-браузере: {visitor.BrowserPercent:0.0} % " +
                       $"({ReportData.FormatTime(visitor.BrowserTime)} из {ReportData.FormatTime(visitor.TotalTime)})";
        return data;
    }
}
