using SystemActivityMonitor.Collections;
using SystemActivityMonitor.Commands;
using SystemActivityMonitor.Reports;
using SystemActivityMonitor.Services;

namespace SystemActivityMonitor.UI;

public partial class MainForm : Form
{
    private readonly ActivityHistory _history;
    private readonly IMonitoringService _monitoring;
    private readonly IStorageService _storage;
    private readonly IReportService _reports;
    private readonly CommandInvoker _invoker = new();
    private readonly MonitorSettings _settings = new();
    private ReportData? _lastReport;

    public MainForm(ServiceRegistry services)
    {
        InitializeComponent();

        _history = services.Get<ActivityHistory>();
        _monitoring = services.Get<IMonitoringService>();
        _storage = services.Get<IStorageService>();
        _reports = services.Get<IReportService>();

        _monitoring.Updated += OnMonitorUpdated;
        _monitoring.Log += AddLog;
        _invoker.Executed += command => AddLog("Команда", command.Name);
        FormClosing += MainForm_FormClosing;

        FillLists();
        AddDemoButton();
        UpdateRecordCount();
    }

    private void FillLists()
    {
        foreach (string name in _reports.ReportNames)
            cmbReport.Items.Add(name);
        cmbReport.SelectedIndex = 0;

        foreach (string name in _reports.RendererNames)
            cmbRenderer.Items.Add(name);
        cmbRenderer.SelectedIndex = 0;

        dtpFrom.Value = DateTime.Today.AddDays(-7);
        dtpTo.Value = DateTime.Today;
    }

    private void AddDemoButton()
    {
        var button = new Button
        {
            Text = "Сгенерировать демо-данные за 7 дней",
            Location = new Point(12, 267),
            Size = new Size(360, 32),
            UseVisualStyleBackColor = true
        };
        button.Click += btnDemoData_Click;
        tabSettings.Controls.Add(button);
    }

    private void btnStart_Click(object? sender, EventArgs e)
    {
        ApplySettings();
        _invoker.Run(new StartMonitoringCommand(_monitoring, _settings));
        SetRunningState(true);
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _invoker.Run(new StopMonitoringCommand(_monitoring));
        SetRunningState(false);
    }

    private void btnBuildReport_Click(object? sender, EventArgs e)
    {
        var filter = new ActivityFilter
        {
            From = dtpFrom.Value.Date,
            To = dtpTo.Value.Date.AddDays(1).AddTicks(-1),
            ExcludeIdle = chkExcludeIdle.Checked
        };

        var command = new BuildReportCommand(_reports, cmbReport.SelectedIndex, cmbRenderer.SelectedIndex,
            filter, pnlReportOutput);
        _invoker.Run(command);

        _lastReport = command.Result;
        tslStatus.Text = $"Отчёт построен: {cmbReport.Text}";
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (_lastReport == null)
        {
            MessageBox.Show("Сначала постройте отчёт.", "Экспорт");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        _invoker.Run(new ExportReportCommand(_reports, _lastReport, dialog.FileName));
        tslStatus.Text = $"Отчёт сохранён: {dialog.FileName}";
    }

    private void btnApplySettings_Click(object? sender, EventArgs e)
    {
        ApplySettings();
        tslStatus.Text = _monitoring.IsRunning
            ? "Настройки сохранены, применятся при следующем запуске"
            : "Настройки применены";
    }

    private void btnClearStats_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Удалить всю собранную статистику?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        _invoker.Run(new ClearStatsCommand(_history, _storage));
        lvLog.Items.Clear();
        pnlReportOutput.Controls.Clear();
        _lastReport = null;
        UpdateRecordCount();
    }

    private void btnDemoData_Click(object? sender, EventArgs e)
    {
        _invoker.Run(new GenerateDemoDataCommand(_history, _storage));
        UpdateRecordCount();
        tslStatus.Text = "Демо-данные за 7 дней добавлены";
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_monitoring.IsRunning)
            _invoker.Run(new StopMonitoringCommand(_monitoring));
    }

    private void ApplySettings()
    {
        _settings.UseSimulation = rbSimulated.Checked;
        _settings.IntervalSeconds = (int)nudInterval.Value;
        _settings.IdleMinutes = (int)nudIdleThreshold.Value;
    }

    private void SetRunningState(bool running)
    {
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        grpSource.Enabled = !running;
        lblStateValue.Text = running ? "Активен" : "Остановлен";
        lblStateValue.ForeColor = running ? Color.Green : SystemColors.ControlText;
        tslStatus.Text = running ? "Мониторинг запущен" : "Мониторинг остановлен";
    }

    private void OnMonitorUpdated(MonitorSnapshot snapshot)
    {
        pbCpu.Value = (int)Math.Clamp(snapshot.CpuPercent, 0, 100);
        lblCpuValue.Text = $"{snapshot.CpuPercent:0} %";

        int ramPercent = snapshot.TotalMb == 0 ? 0 : (int)(snapshot.UsedMb * 100 / snapshot.TotalMb);
        pbRam.Value = Math.Clamp(ramPercent, 0, 100);
        lblRamValue.Text = $"{snapshot.UsedMb} / {snapshot.TotalMb} МБ";

        lblKeysValue.Text = snapshot.TotalKeys.ToString();
        lblMouseValue.Text = $"{snapshot.TotalClicks} кликов, {snapshot.TotalDistancePx:0} px";
        lblWindowValue.Text = snapshot.ActiveWindow;

        lblStateValue.Text = snapshot.IsIdle ? "Простой (пользователь отсутствует)" : "Активен";
        lblStateValue.ForeColor = snapshot.IsIdle ? Color.DarkOrange : Color.Green;

        UpdateRecordCount();
    }

    private void UpdateRecordCount()
    {
        tslRecords.Text = $"Записей: {_history.Count}";
    }

    private void AddLog(string type, string description)
    {
        var item = new ListViewItem(DateTime.Now.ToString("dd.MM HH:mm:ss"));
        item.SubItems.Add(type);
        item.SubItems.Add(description);
        lvLog.Items.Insert(0, item);

        if (lvLog.Items.Count > 500)
            lvLog.Items.RemoveAt(lvLog.Items.Count - 1);
    }
}
