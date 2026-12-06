namespace SystemActivityMonitor.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabMonitor = new System.Windows.Forms.TabPage();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.tabSettings = new System.Windows.Forms.TabPage();

            this.grpCurrent = new System.Windows.Forms.GroupBox();
            this.lblCpuCaption = new System.Windows.Forms.Label();
            this.pbCpu = new System.Windows.Forms.ProgressBar();
            this.lblCpuValue = new System.Windows.Forms.Label();
            this.lblRamCaption = new System.Windows.Forms.Label();
            this.pbRam = new System.Windows.Forms.ProgressBar();
            this.lblRamValue = new System.Windows.Forms.Label();
            this.lblKeysCaption = new System.Windows.Forms.Label();
            this.lblKeysValue = new System.Windows.Forms.Label();
            this.lblMouseCaption = new System.Windows.Forms.Label();
            this.lblMouseValue = new System.Windows.Forms.Label();
            this.lblWindowCaption = new System.Windows.Forms.Label();
            this.lblWindowValue = new System.Windows.Forms.Label();
            this.lblStateCaption = new System.Windows.Forms.Label();
            this.lblStateValue = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblLog = new System.Windows.Forms.Label();
            this.lvLog = new System.Windows.Forms.ListView();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.colType = new System.Windows.Forms.ColumnHeader();
            this.colDescription = new System.Windows.Forms.ColumnHeader();

            this.lblReportType = new System.Windows.Forms.Label();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.lblRenderer = new System.Windows.Forms.Label();
            this.cmbRenderer = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.chkExcludeIdle = new System.Windows.Forms.CheckBox();
            this.btnBuildReport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlReportOutput = new System.Windows.Forms.Panel();

            this.grpSource = new System.Windows.Forms.GroupBox();
            this.rbReal = new System.Windows.Forms.RadioButton();
            this.rbSimulated = new System.Windows.Forms.RadioButton();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.lblInterval = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.lblIdleThreshold = new System.Windows.Forms.Label();
            this.nudIdleThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnApplySettings = new System.Windows.Forms.Button();
            this.btnClearStats = new System.Windows.Forms.Button();

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslRecords = new System.Windows.Forms.ToolStripStatusLabel();

            this.tabMain.SuspendLayout();
            this.tabMonitor.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.grpCurrent.SuspendLayout();
            this.grpSource.SuspendLayout();
            this.grpParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdleThreshold)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            this.tabMain.Controls.Add(this.tabMonitor);
            this.tabMain.Controls.Add(this.tabReports);
            this.tabMain.Controls.Add(this.tabSettings);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(884, 539);
            this.tabMain.TabIndex = 0;

            this.tabMonitor.Controls.Add(this.grpCurrent);
            this.tabMonitor.Controls.Add(this.btnStart);
            this.tabMonitor.Controls.Add(this.btnStop);
            this.tabMonitor.Controls.Add(this.lblLog);
            this.tabMonitor.Controls.Add(this.lvLog);
            this.tabMonitor.Location = new System.Drawing.Point(4, 24);
            this.tabMonitor.Name = "tabMonitor";
            this.tabMonitor.Padding = new System.Windows.Forms.Padding(3);
            this.tabMonitor.Size = new System.Drawing.Size(876, 511);
            this.tabMonitor.TabIndex = 0;
            this.tabMonitor.Text = "Мониторинг";
            this.tabMonitor.UseVisualStyleBackColor = true;

            this.grpCurrent.Controls.Add(this.lblCpuCaption);
            this.grpCurrent.Controls.Add(this.pbCpu);
            this.grpCurrent.Controls.Add(this.lblCpuValue);
            this.grpCurrent.Controls.Add(this.lblRamCaption);
            this.grpCurrent.Controls.Add(this.pbRam);
            this.grpCurrent.Controls.Add(this.lblRamValue);
            this.grpCurrent.Controls.Add(this.lblKeysCaption);
            this.grpCurrent.Controls.Add(this.lblKeysValue);
            this.grpCurrent.Controls.Add(this.lblMouseCaption);
            this.grpCurrent.Controls.Add(this.lblMouseValue);
            this.grpCurrent.Controls.Add(this.lblWindowCaption);
            this.grpCurrent.Controls.Add(this.lblWindowValue);
            this.grpCurrent.Controls.Add(this.lblStateCaption);
            this.grpCurrent.Controls.Add(this.lblStateValue);
            this.grpCurrent.Location = new System.Drawing.Point(12, 10);
            this.grpCurrent.Name = "grpCurrent";
            this.grpCurrent.Size = new System.Drawing.Size(560, 225);
            this.grpCurrent.TabIndex = 0;
            this.grpCurrent.TabStop = false;
            this.grpCurrent.Text = "Текущее состояние";

            this.lblCpuCaption.AutoSize = true;
            this.lblCpuCaption.Location = new System.Drawing.Point(15, 32);
            this.lblCpuCaption.Name = "lblCpuCaption";
            this.lblCpuCaption.Text = "Процессор:";

            this.pbCpu.Location = new System.Drawing.Point(130, 29);
            this.pbCpu.Name = "pbCpu";
            this.pbCpu.Size = new System.Drawing.Size(260, 20);

            this.lblCpuValue.AutoSize = true;
            this.lblCpuValue.Location = new System.Drawing.Point(400, 32);
            this.lblCpuValue.Name = "lblCpuValue";
            this.lblCpuValue.Text = "0 %";

            this.lblRamCaption.AutoSize = true;
            this.lblRamCaption.Location = new System.Drawing.Point(15, 64);
            this.lblRamCaption.Name = "lblRamCaption";
            this.lblRamCaption.Text = "Память:";

            this.pbRam.Location = new System.Drawing.Point(130, 61);
            this.pbRam.Name = "pbRam";
            this.pbRam.Size = new System.Drawing.Size(260, 20);

            this.lblRamValue.AutoSize = true;
            this.lblRamValue.Location = new System.Drawing.Point(400, 64);
            this.lblRamValue.Name = "lblRamValue";
            this.lblRamValue.Text = "0 / 0 МБ";

            this.lblKeysCaption.AutoSize = true;
            this.lblKeysCaption.Location = new System.Drawing.Point(15, 96);
            this.lblKeysCaption.Name = "lblKeysCaption";
            this.lblKeysCaption.Text = "Нажатий клавиш:";

            this.lblKeysValue.AutoSize = true;
            this.lblKeysValue.Location = new System.Drawing.Point(130, 96);
            this.lblKeysValue.Name = "lblKeysValue";
            this.lblKeysValue.Text = "0";

            this.lblMouseCaption.AutoSize = true;
            this.lblMouseCaption.Location = new System.Drawing.Point(15, 126);
            this.lblMouseCaption.Name = "lblMouseCaption";
            this.lblMouseCaption.Text = "Мышь:";

            this.lblMouseValue.AutoSize = true;
            this.lblMouseValue.Location = new System.Drawing.Point(130, 126);
            this.lblMouseValue.Name = "lblMouseValue";
            this.lblMouseValue.Text = "0 кликов, 0 px";

            this.lblWindowCaption.AutoSize = true;
            this.lblWindowCaption.Location = new System.Drawing.Point(15, 156);
            this.lblWindowCaption.Name = "lblWindowCaption";
            this.lblWindowCaption.Text = "Активное окно:";

            this.lblWindowValue.AutoEllipsis = true;
            this.lblWindowValue.Location = new System.Drawing.Point(130, 156);
            this.lblWindowValue.Name = "lblWindowValue";
            this.lblWindowValue.Size = new System.Drawing.Size(415, 18);
            this.lblWindowValue.Text = "—";

            this.lblStateCaption.AutoSize = true;
            this.lblStateCaption.Location = new System.Drawing.Point(15, 188);
            this.lblStateCaption.Name = "lblStateCaption";
            this.lblStateCaption.Text = "Статус:";

            this.lblStateValue.AutoSize = true;
            this.lblStateValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStateValue.Location = new System.Drawing.Point(130, 188);
            this.lblStateValue.Name = "lblStateValue";
            this.lblStateValue.Text = "Остановлен";

            this.btnStart.Location = new System.Drawing.Point(590, 18);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(160, 38);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "▶  Старт";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(590, 64);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(160, 38);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "■  Стоп";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(12, 243);
            this.lblLog.Name = "lblLog";
            this.lblLog.Text = "Журнал событий:";

            this.lvLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lvLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colTime,
                this.colType,
                this.colDescription});
            this.lvLog.FullRowSelect = true;
            this.lvLog.GridLines = true;
            this.lvLog.Location = new System.Drawing.Point(12, 263);
            this.lvLog.Name = "lvLog";
            this.lvLog.Size = new System.Drawing.Size(852, 240);
            this.lvLog.TabIndex = 3;
            this.lvLog.UseCompatibleStateImageBehavior = false;
            this.lvLog.View = System.Windows.Forms.View.Details;

            this.colTime.Text = "Время";
            this.colTime.Width = 140;
            this.colType.Text = "Тип";
            this.colType.Width = 110;
            this.colDescription.Text = "Описание";
            this.colDescription.Width = 580;

            this.tabReports.Controls.Add(this.lblReportType);
            this.tabReports.Controls.Add(this.cmbReport);
            this.tabReports.Controls.Add(this.lblRenderer);
            this.tabReports.Controls.Add(this.cmbRenderer);
            this.tabReports.Controls.Add(this.lblFrom);
            this.tabReports.Controls.Add(this.dtpFrom);
            this.tabReports.Controls.Add(this.lblTo);
            this.tabReports.Controls.Add(this.dtpTo);
            this.tabReports.Controls.Add(this.chkExcludeIdle);
            this.tabReports.Controls.Add(this.btnBuildReport);
            this.tabReports.Controls.Add(this.btnExport);
            this.tabReports.Controls.Add(this.pnlReportOutput);
            this.tabReports.Location = new System.Drawing.Point(4, 24);
            this.tabReports.Name = "tabReports";
            this.tabReports.Padding = new System.Windows.Forms.Padding(3);
            this.tabReports.Size = new System.Drawing.Size(876, 511);
            this.tabReports.TabIndex = 1;
            this.tabReports.Text = "Отчёты";
            this.tabReports.UseVisualStyleBackColor = true;

            this.lblReportType.AutoSize = true;
            this.lblReportType.Location = new System.Drawing.Point(12, 16);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Text = "Отчёт:";

            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReport.Location = new System.Drawing.Point(90, 12);
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Size = new System.Drawing.Size(280, 23);
            this.cmbReport.TabIndex = 0;

            this.lblRenderer.AutoSize = true;
            this.lblRenderer.Location = new System.Drawing.Point(12, 50);
            this.lblRenderer.Name = "lblRenderer";
            this.lblRenderer.Text = "Вид:";

            this.cmbRenderer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRenderer.Location = new System.Drawing.Point(90, 46);
            this.cmbRenderer.Name = "cmbRenderer";
            this.cmbRenderer.Size = new System.Drawing.Size(280, 23);
            this.cmbRenderer.TabIndex = 1;

            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(390, 16);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "С:";

            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(420, 12);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 23);
            this.dtpFrom.TabIndex = 2;

            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(390, 50);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "По:";

            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(420, 46);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 23);
            this.dtpTo.TabIndex = 3;

            this.chkExcludeIdle.AutoSize = true;
            this.chkExcludeIdle.Checked = true;
            this.chkExcludeIdle.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExcludeIdle.Location = new System.Drawing.Point(575, 14);
            this.chkExcludeIdle.Name = "chkExcludeIdle";
            this.chkExcludeIdle.TabIndex = 4;
            this.chkExcludeIdle.Text = "Не учитывать простой";
            this.chkExcludeIdle.UseVisualStyleBackColor = true;

            this.btnBuildReport.Location = new System.Drawing.Point(575, 42);
            this.btnBuildReport.Name = "btnBuildReport";
            this.btnBuildReport.Size = new System.Drawing.Size(140, 30);
            this.btnBuildReport.TabIndex = 5;
            this.btnBuildReport.Text = "Построить";
            this.btnBuildReport.UseVisualStyleBackColor = true;
            this.btnBuildReport.Click += new System.EventHandler(this.btnBuildReport_Click);

            this.btnExport.Location = new System.Drawing.Point(724, 42);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 30);
            this.btnExport.TabIndex = 6;
            this.btnExport.Text = "Экспорт...";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.pnlReportOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReportOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportOutput.Location = new System.Drawing.Point(12, 85);
            this.pnlReportOutput.Name = "pnlReportOutput";
            this.pnlReportOutput.Size = new System.Drawing.Size(852, 418);
            this.pnlReportOutput.TabIndex = 7;

            this.tabSettings.Controls.Add(this.grpSource);
            this.tabSettings.Controls.Add(this.grpParams);
            this.tabSettings.Controls.Add(this.btnApplySettings);
            this.tabSettings.Controls.Add(this.btnClearStats);
            this.tabSettings.Location = new System.Drawing.Point(4, 24);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabSettings.Size = new System.Drawing.Size(876, 511);
            this.tabSettings.TabIndex = 2;
            this.tabSettings.Text = "Настройки";
            this.tabSettings.UseVisualStyleBackColor = true;

            this.grpSource.Controls.Add(this.rbReal);
            this.grpSource.Controls.Add(this.rbSimulated);
            this.grpSource.Location = new System.Drawing.Point(12, 12);
            this.grpSource.Name = "grpSource";
            this.grpSource.Size = new System.Drawing.Size(360, 90);
            this.grpSource.TabIndex = 0;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Источник данных";

            this.rbReal.AutoSize = true;
            this.rbReal.Checked = true;
            this.rbReal.Location = new System.Drawing.Point(15, 26);
            this.rbReal.Name = "rbReal";
            this.rbReal.TabIndex = 0;
            this.rbReal.TabStop = true;
            this.rbReal.Text = "Реальные данные Windows";
            this.rbReal.UseVisualStyleBackColor = true;

            this.rbSimulated.AutoSize = true;
            this.rbSimulated.Location = new System.Drawing.Point(15, 54);
            this.rbSimulated.Name = "rbSimulated";
            this.rbSimulated.TabIndex = 1;
            this.rbSimulated.Text = "Симуляция (демо-данные)";
            this.rbSimulated.UseVisualStyleBackColor = true;

            this.grpParams.Controls.Add(this.lblInterval);
            this.grpParams.Controls.Add(this.nudInterval);
            this.grpParams.Controls.Add(this.lblIdleThreshold);
            this.grpParams.Controls.Add(this.nudIdleThreshold);
            this.grpParams.Location = new System.Drawing.Point(12, 115);
            this.grpParams.Name = "grpParams";
            this.grpParams.Size = new System.Drawing.Size(360, 95);
            this.grpParams.TabIndex = 1;
            this.grpParams.TabStop = false;
            this.grpParams.Text = "Параметры";

            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(15, 30);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Text = "Интервал замеров, сек:";

            this.nudInterval.Location = new System.Drawing.Point(230, 27);
            this.nudInterval.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.nudInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudInterval.Name = "nudInterval";
            this.nudInterval.Size = new System.Drawing.Size(110, 23);
            this.nudInterval.TabIndex = 0;
            this.nudInterval.Value = new decimal(new int[] { 5, 0, 0, 0 });

            this.lblIdleThreshold.AutoSize = true;
            this.lblIdleThreshold.Location = new System.Drawing.Point(15, 62);
            this.lblIdleThreshold.Name = "lblIdleThreshold";
            this.lblIdleThreshold.Text = "Порог простоя, мин:";

            this.nudIdleThreshold.Location = new System.Drawing.Point(230, 59);
            this.nudIdleThreshold.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.nudIdleThreshold.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudIdleThreshold.Name = "nudIdleThreshold";
            this.nudIdleThreshold.Size = new System.Drawing.Size(110, 23);
            this.nudIdleThreshold.TabIndex = 1;
            this.nudIdleThreshold.Value = new decimal(new int[] { 2, 0, 0, 0 });

            this.btnApplySettings.Location = new System.Drawing.Point(12, 225);
            this.btnApplySettings.Name = "btnApplySettings";
            this.btnApplySettings.Size = new System.Drawing.Size(175, 32);
            this.btnApplySettings.TabIndex = 2;
            this.btnApplySettings.Text = "Применить";
            this.btnApplySettings.UseVisualStyleBackColor = true;
            this.btnApplySettings.Click += new System.EventHandler(this.btnApplySettings_Click);

            this.btnClearStats.Location = new System.Drawing.Point(197, 225);
            this.btnClearStats.Name = "btnClearStats";
            this.btnClearStats.Size = new System.Drawing.Size(175, 32);
            this.btnClearStats.TabIndex = 3;
            this.btnClearStats.Text = "Очистить статистику";
            this.btnClearStats.UseVisualStyleBackColor = true;
            this.btnClearStats.Click += new System.EventHandler(this.btnClearStats_Click);

            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tslStatus,
                this.tslRecords});
            this.statusStrip.Location = new System.Drawing.Point(0, 539);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(884, 22);

            this.tslStatus.Name = "tslStatus";
            this.tslStatus.Spring = true;
            this.tslStatus.Text = "Готово";
            this.tslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tslRecords.Name = "tslRecords";
            this.tslRecords.Text = "Записей: 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "System Activity Monitor";

            this.tabMain.ResumeLayout(false);
            this.tabMonitor.ResumeLayout(false);
            this.tabMonitor.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tabReports.PerformLayout();
            this.tabSettings.ResumeLayout(false);
            this.grpCurrent.ResumeLayout(false);
            this.grpCurrent.PerformLayout();
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            this.grpParams.ResumeLayout(false);
            this.grpParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdleThreshold)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabMonitor;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.TabPage tabSettings;

        private System.Windows.Forms.GroupBox grpCurrent;
        private System.Windows.Forms.Label lblCpuCaption;
        private System.Windows.Forms.ProgressBar pbCpu;
        private System.Windows.Forms.Label lblCpuValue;
        private System.Windows.Forms.Label lblRamCaption;
        private System.Windows.Forms.ProgressBar pbRam;
        private System.Windows.Forms.Label lblRamValue;
        private System.Windows.Forms.Label lblKeysCaption;
        private System.Windows.Forms.Label lblKeysValue;
        private System.Windows.Forms.Label lblMouseCaption;
        private System.Windows.Forms.Label lblMouseValue;
        private System.Windows.Forms.Label lblWindowCaption;
        private System.Windows.Forms.Label lblWindowValue;
        private System.Windows.Forms.Label lblStateCaption;
        private System.Windows.Forms.Label lblStateValue;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListView lvLog;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colDescription;

        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.Label lblRenderer;
        private System.Windows.Forms.ComboBox cmbRenderer;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.CheckBox chkExcludeIdle;
        private System.Windows.Forms.Button btnBuildReport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlReportOutput;

        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.RadioButton rbReal;
        private System.Windows.Forms.RadioButton rbSimulated;
        private System.Windows.Forms.GroupBox grpParams;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.Label lblIdleThreshold;
        private System.Windows.Forms.NumericUpDown nudIdleThreshold;
        private System.Windows.Forms.Button btnApplySettings;
        private System.Windows.Forms.Button btnClearStats;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tslStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslRecords;
    }
}
