namespace SystemActivityMonitor.Reports;

public sealed class GridRenderer : IReportRenderer
{
    public string Name => "Таблица";

    public void Render(ReportData data, Control target)
    {
        while (target.Controls.Count > 0)
            target.Controls[0].Dispose();

        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window
        };

        foreach (string column in data.Columns)
            grid.Columns.Add(column, column);

        foreach (string[] row in data.Rows)
            grid.Rows.Add(row);

        var summary = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            Text = data.Summary,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        target.Controls.Add(grid);
        target.Controls.Add(summary);
    }
}
