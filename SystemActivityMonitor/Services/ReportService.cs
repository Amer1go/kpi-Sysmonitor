using System.Text;
using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Reports;

namespace SystemActivityMonitor.Services;

public sealed class ReportService : IReportService
{
    private readonly ActivityHistory _history;
    private readonly IReportRenderer[] _renderers = { new GridRenderer(), new PlainTextRenderer() };

    public ReportService(ActivityHistory history)
    {
        _history = history;
    }

    public IReadOnlyList<string> ReportNames { get; } = new[]
    {
        "Средняя загрузка CPU и RAM по часам",
        "Время по приложениям и % в браузере",
        "Время работы ПК по дням",
        "Клавиатура и мышь по часам"
    };

    public IReadOnlyList<string> RendererNames => _renderers.Select(r => r.Name).ToList();

    public ReportData Build(int reportIndex, int rendererIndex, ActivityFilter filter, Control target)
    {
        Report report = CreateReport(reportIndex, _renderers[rendererIndex]);
        return report.Show(_history, filter, target);
    }

    public void Export(ReportData data, string path)
    {
        File.WriteAllText(path, data.ToCsv(), new UTF8Encoding(true));
    }

    private static Report CreateReport(int index, IReportRenderer renderer) => index switch
    {
        0 => new LoadByHourReport(renderer),
        1 => new AppUsageReport(renderer),
        2 => new UptimeByDayReport(renderer),
        3 => new InputByHourReport(renderer),
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}
