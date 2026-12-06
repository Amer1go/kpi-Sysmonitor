using System.Text;

namespace SystemActivityMonitor.Reports;

public sealed class ReportData
{
    public string Title { get; init; } = "";
    public string[] Columns { get; init; } = Array.Empty<string>();
    public List<string[]> Rows { get; } = new();
    public string Summary { get; set; } = "";

    public string ToCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine(Title);
        sb.AppendLine(string.Join(";", Columns));
        foreach (string[] row in Rows)
            sb.AppendLine(string.Join(";", row));
        sb.AppendLine();
        sb.AppendLine(Summary);
        return sb.ToString();
    }

    public static string FormatTime(TimeSpan time) =>
        $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}";
}
