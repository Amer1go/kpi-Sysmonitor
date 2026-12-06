using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Visitors;

namespace SystemActivityMonitor.Reports;

public sealed class LoadByHourReport : Report
{
    public LoadByHourReport(IReportRenderer renderer) : base(renderer)
    {
    }

    protected override ReportData BuildData(ActivityHistory history, ActivityFilter filter)
    {
        var visitor = new LoadByHourVisitor();
        history.Accept(visitor, filter);

        var data = new ReportData
        {
            Title = "Средняя загрузка CPU и RAM по часам",
            Columns = new[] { "Час", "CPU, %", "RAM, %", "Замеров" }
        };

        for (int hour = 0; hour < 24; hour++)
        {
            if (visitor.Count(hour) == 0)
                continue;

            data.Rows.Add(new[]
            {
                $"{hour:00}:00 - {hour:00}:59",
                visitor.AverageCpu(hour).ToString("0.0"),
                visitor.AverageRam(hour).ToString("0.0"),
                visitor.Count(hour).ToString()
            });
        }

        data.Summary = $"Средняя загрузка CPU за период: {visitor.OverallCpu:0.0} %";
        return data;
    }
}
