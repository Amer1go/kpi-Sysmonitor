using System.Text;

namespace SystemActivityMonitor.Reports;

public sealed class PlainTextRenderer : IReportRenderer
{
    public string Name => "Текст";

    public void Render(ReportData data, Control target)
    {
        while (target.Controls.Count > 0)
            target.Controls[0].Dispose();

        var box = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false,
            Font = new Font("Consolas", 10F),
            Text = BuildText(data)
        };

        target.Controls.Add(box);
    }

    private static string BuildText(ReportData data)
    {
        int[] widths = new int[data.Columns.Length];
        for (int i = 0; i < widths.Length; i++)
        {
            widths[i] = data.Columns[i].Length;
            foreach (string[] row in data.Rows)
                widths[i] = Math.Max(widths[i], row[i].Length);
        }

        var sb = new StringBuilder();
        sb.AppendLine(data.Title);
        sb.AppendLine(new string('=', data.Title.Length));
        sb.AppendLine();
        sb.AppendLine(FormatRow(data.Columns, widths));
        sb.AppendLine(string.Join("-+-", widths.Select(w => new string('-', w))));

        foreach (string[] row in data.Rows)
            sb.AppendLine(FormatRow(row, widths));

        sb.AppendLine();
        sb.AppendLine(data.Summary);
        return sb.ToString();
    }

    private static string FormatRow(string[] cells, int[] widths) =>
        string.Join(" | ", cells.Select((cell, i) => cell.PadRight(widths[i])));
}
