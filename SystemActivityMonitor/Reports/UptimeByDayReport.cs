using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Visitors;

namespace SystemActivityMonitor.Reports;

public sealed class UptimeByDayReport : Report
{
    public UptimeByDayReport(IReportRenderer renderer) : base(renderer)
    {
    }

    protected override ReportData BuildData(ActivityHistory history, ActivityFilter filter)
    {
        var visitor = new UptimeByDayVisitor();
        history.Accept(visitor, filter);

        var data = new ReportData
        {
            Title = "Время работы компьютера по дням",
            Columns = new[] { "День", "Время работы", "Простой", "Активное время" }
        };

        TimeSpan activeTotal = TimeSpan.Zero;
        foreach (var pair in visitor.Uptime)
        {
            TimeSpan idle = visitor.IdleOn(pair.Key);
            TimeSpan active = pair.Value - idle;
            if (active < TimeSpan.Zero)
                active = TimeSpan.Zero;
            activeTotal += active;

            data.Rows.Add(new[]
            {
                pair.Key.ToString("dd.MM.yyyy (ddd)"),
                ReportData.FormatTime(pair.Value),
                ReportData.FormatTime(idle),
                ReportData.FormatTime(active)
            });
        }

        TimeSpan averageActive = visitor.Uptime.Count == 0
            ? TimeSpan.Zero
            : TimeSpan.FromTicks(activeTotal.Ticks / visitor.Uptime.Count);

        data.Summary = $"В среднем за день: работа {ReportData.FormatTime(visitor.AverageUptime)}, " +
                       $"активно {ReportData.FormatTime(averageActive)}";
        return data;
    }
}
