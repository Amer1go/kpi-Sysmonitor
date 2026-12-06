using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Visitors;

namespace SystemActivityMonitor.Reports;

public sealed class InputByHourReport : Report
{
    public InputByHourReport(IReportRenderer renderer) : base(renderer)
    {
    }

    protected override ReportData BuildData(ActivityHistory history, ActivityFilter filter)
    {
        var visitor = new InputByHourVisitor();
        history.Accept(visitor, filter);

        var data = new ReportData
        {
            Title = "Активность клавиатуры и мыши по часам",
            Columns = new[] { "Час", "Нажатий клавиш", "Кликов мыши", "Путь мыши, px" }
        };

        for (int hour = 0; hour < 24; hour++)
        {
            if (visitor.Keys[hour] == 0 && visitor.Clicks[hour] == 0 && visitor.Distance[hour] == 0)
                continue;

            data.Rows.Add(new[]
            {
                $"{hour:00}:00 - {hour:00}:59",
                visitor.Keys[hour].ToString(),
                visitor.Clicks[hour].ToString(),
                visitor.Distance[hour].ToString("0")
            });
        }

        data.Summary = $"Всего: {visitor.Keys.Sum()} нажатий, {visitor.Clicks.Sum()} кликов, " +
                       $"{visitor.Distance.Sum():0} px пути мыши";
        return data;
    }
}
