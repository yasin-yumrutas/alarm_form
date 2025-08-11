namespace AlarmFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Alarm sekmesi kontrolleri
        private Button btnRefresh;
        private DateTimePicker dtpAlarmTime;
        private CheckBox chkActive;
        private Button btnAddAlarm;
        private System.Windows.Forms.Timer alarmCheckTimer;
        private Button btnDeleteAlarm;
        private Button btnToggleActive;
        private DataGridView dataGridViewAlarms;

        // İlaç sekmesi kontrolleri
        private TextBox txtMedicineName;
        private DateTimePicker dtpMedicineTime;
        private Button btnAddMedicine;
        private FlowLayoutPanel flpMedicineList;

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        //TabPage3 için Pomodoro kontrolleri
        private System.Windows.Forms.Label lblPomodoroTimer;
        private System.Windows.Forms.Button btnStartPomodoro;
        private System.Windows.Forms.Button btnPausePomodoro;
        private System.Windows.Forms.Button btnResetPomodoro;
        private System.Windows.Forms.Timer pomodoroTimer;
        // TabPage4 için dünya saati kontrolleri
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ComboBox cmbTimezones;
        private System.Windows.Forms.Label lblWorldClock;

        //TabPage5 için kronometre kontrolleri
        // Kronometre tabı için kontrolleri ekliyoruz
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Label lblStopwatch;
        private System.Windows.Forms.Button btnStartStopwatch;
        private System.Windows.Forms.Button btnResetStopwatch;
        private System.Windows.Forms.Timer stopwatchTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }



        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnRefresh = new Button();
            dtpAlarmTime = new DateTimePicker();
            chkActive = new CheckBox();
            btnAddAlarm = new Button();
            alarmCheckTimer = new System.Windows.Forms.Timer(components);
            btnDeleteAlarm = new Button();
            btnToggleActive = new Button();
            dataGridViewAlarms = new DataGridView();
            txtMedicineName = new TextBox();
            dtpMedicineTime = new DateTimePicker();
            btnAddMedicine = new Button();
            flpMedicineList = new FlowLayoutPanel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tabPage3 = new TabPage();
            lblPomodoroTimer = new Label();
            btnStartPomodoro = new Button();
            btnPausePomodoro = new Button();
            btnResetPomodoro = new Button();
            tabPage4 = new TabPage();
            cmbTimezones = new ComboBox();
            lblWorldClock = new Label();
            tabPage5 = new TabPage();
            lblStopwatch = new Label();
            btnStartStopwatch = new Button();
            btnResetStopwatch = new Button();
            pomodoroTimer = new System.Windows.Forms.Timer(components);
            stopwatchTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAlarms).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(666, 346);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dtpAlarmTime
            // 
            dtpAlarmTime.Format = DateTimePickerFormat.Time;
            dtpAlarmTime.Location = new Point(82, 89);
            dtpAlarmTime.Name = "dtpAlarmTime";
            dtpAlarmTime.ShowUpDown = true;
            dtpAlarmTime.Size = new Size(250, 27);
            dtpAlarmTime.TabIndex = 4;
            dtpAlarmTime.ValueChanged += dtpAlarmTime_ValueChanged;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Location = new Point(131, 222);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(62, 24);
            chkActive.TabIndex = 3;
            chkActive.Text = "Aktif";
            chkActive.UseVisualStyleBackColor = true;
            chkActive.CheckedChanged += chkActive_CheckedChanged;
            // 
            // btnAddAlarm
            // 
            btnAddAlarm.Location = new Point(134, 346);
            btnAddAlarm.Name = "btnAddAlarm";
            btnAddAlarm.Size = new Size(94, 29);
            btnAddAlarm.TabIndex = 2;
            btnAddAlarm.Text = "Alarm Ekle";
            btnAddAlarm.UseVisualStyleBackColor = true;
            btnAddAlarm.Click += btnAddAlarm_Click;
            // 
            // alarmCheckTimer
            // 
            alarmCheckTimer.Enabled = true;
            alarmCheckTimer.Interval = 10000;
            alarmCheckTimer.Tick += alarmCheckTimer_Tick;
            // 
            // btnDeleteAlarm
            // 
            btnDeleteAlarm.Location = new Point(250, 346);
            btnDeleteAlarm.Name = "btnDeleteAlarm";
            btnDeleteAlarm.Size = new Size(120, 29);
            btnDeleteAlarm.TabIndex = 0;
            btnDeleteAlarm.Text = "Alarmı Sil";
            btnDeleteAlarm.UseVisualStyleBackColor = true;
            btnDeleteAlarm.Click += btnDeleteAlarm_Click;
            // 
            // btnToggleActive
            // 
            btnToggleActive.Location = new Point(400, 346);
            btnToggleActive.Name = "btnToggleActive";
            btnToggleActive.Size = new Size(120, 29);
            btnToggleActive.TabIndex = 1;
            btnToggleActive.Text = "Aktif/Pasif Yap";
            btnToggleActive.UseVisualStyleBackColor = true;
            btnToggleActive.Click += btnToggleActive_Click;
            // 
            // dataGridViewAlarms
            // 
            dataGridViewAlarms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAlarms.ColumnHeadersHeight = 29;
            dataGridViewAlarms.Location = new Point(20, 100);
            dataGridViewAlarms.Name = "dataGridViewAlarms";
            dataGridViewAlarms.RowHeadersWidth = 51;
            dataGridViewAlarms.Size = new Size(740, 200);
            dataGridViewAlarms.TabIndex = 6;
            dataGridViewAlarms.CellContentClick += dataGridViewAlarms_CellContentClick;
            // 
            // txtMedicineName
            // 
            txtMedicineName.Location = new Point(20, 20);
            txtMedicineName.Name = "txtMedicineName";
            txtMedicineName.PlaceholderText = "İlaç Adı";
            txtMedicineName.Size = new Size(250, 27);
            txtMedicineName.TabIndex = 0;
            // 
            // dtpMedicineTime
            // 
            dtpMedicineTime.Format = DateTimePickerFormat.Time;
            dtpMedicineTime.Location = new Point(20, 60);
            dtpMedicineTime.Name = "dtpMedicineTime";
            dtpMedicineTime.ShowUpDown = true;
            dtpMedicineTime.Size = new Size(100, 27);
            dtpMedicineTime.TabIndex = 1;
            dtpMedicineTime.ValueChanged += dtpMedicineTime_ValueChanged;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.Location = new Point(140, 60);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(100, 27);
            btnAddMedicine.TabIndex = 2;
            btnAddMedicine.Text = "İlaç Ekle";
            btnAddMedicine.Click += BtnAddMedicine_Click;
            // 
            // flpMedicineList
            // 
            flpMedicineList.AutoScroll = true;
            flpMedicineList.Location = new Point(20, 100);
            flpMedicineList.Name = "flpMedicineList";
            flpMedicineList.Size = new Size(740, 290);
            flpMedicineList.TabIndex = 3;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnDeleteAlarm);
            tabPage1.Controls.Add(btnToggleActive);
            tabPage1.Controls.Add(btnAddAlarm);
            tabPage1.Controls.Add(chkActive);
            tabPage1.Controls.Add(dtpAlarmTime);
            tabPage1.Controls.Add(btnRefresh);
            tabPage1.Controls.Add(dataGridViewAlarms);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(792, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Alarm";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtMedicineName);
            tabPage2.Controls.Add(dtpMedicineTime);
            tabPage2.Controls.Add(btnAddMedicine);
            tabPage2.Controls.Add(flpMedicineList);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "İlaç";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(lblPomodoroTimer);
            tabPage3.Controls.Add(btnStartPomodoro);
            tabPage3.Controls.Add(btnPausePomodoro);
            tabPage3.Controls.Add(btnResetPomodoro);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(792, 417);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Pomodoro";
            // 
            // lblPomodoroTimer
            // 
            lblPomodoroTimer.Font = new Font("Arial", 36F, FontStyle.Bold);
            lblPomodoroTimer.Location = new Point(150, 50);
            lblPomodoroTimer.Name = "lblPomodoroTimer";
            lblPomodoroTimer.Size = new Size(200, 60);
            lblPomodoroTimer.TabIndex = 0;
            lblPomodoroTimer.Text = "25:00";
            lblPomodoroTimer.Click += lblPomodoroTimer_Click;
            // 
            // btnStartPomodoro
            // 
            btnStartPomodoro.Location = new Point(100, 150);
            btnStartPomodoro.Name = "btnStartPomodoro";
            btnStartPomodoro.Size = new Size(75, 30);
            btnStartPomodoro.TabIndex = 1;
            btnStartPomodoro.Text = "Başla";
            btnStartPomodoro.Click += btnStartPomodoro_Click;
            // 
            // btnPausePomodoro
            // 
            btnPausePomodoro.Location = new Point(200, 150);
            btnPausePomodoro.Name = "btnPausePomodoro";
            btnPausePomodoro.Size = new Size(75, 30);
            btnPausePomodoro.TabIndex = 2;
            btnPausePomodoro.Text = "Duraklat";
            btnPausePomodoro.Click += btnPausePomodoro_Click;
            // 
            // btnResetPomodoro
            // 
            btnResetPomodoro.Location = new Point(300, 150);
            btnResetPomodoro.Name = "btnResetPomodoro";
            btnResetPomodoro.Size = new Size(75, 30);
            btnResetPomodoro.TabIndex = 3;
            btnResetPomodoro.Text = "Sıfırla";
            btnResetPomodoro.Click += btnResetPomodoro_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(cmbTimezones);
            tabPage4.Controls.Add(lblWorldClock);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(792, 417);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Dünya Saatleri";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // cmbTimezones
            // 
            cmbTimezones.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTimezones.FormattingEnabled = true;
            cmbTimezones.Location = new Point(30, 30);
            cmbTimezones.Name = "cmbTimezones";
            cmbTimezones.Size = new Size(300, 28);
            cmbTimezones.TabIndex = 0;
            cmbTimezones.SelectedIndexChanged += CmbTimezones_SelectedIndexChanged;
            // 
            // lblWorldClock
            // 
            lblWorldClock.AutoSize = true;
            lblWorldClock.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWorldClock.Location = new Point(30, 80);
            lblWorldClock.Name = "lblWorldClock";
            lblWorldClock.Size = new Size(208, 46);
            lblWorldClock.TabIndex = 1;
            lblWorldClock.Text = "Saat: --:--:--";
            lblWorldClock.Click += lblWorldClock_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(lblStopwatch);
            tabPage5.Controls.Add(btnStartStopwatch);
            tabPage5.Controls.Add(btnResetStopwatch);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(792, 417);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Kronometre";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // lblStopwatch
            // 
            lblStopwatch.AutoSize = true;
            lblStopwatch.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblStopwatch.Location = new Point(250, 50);
            lblStopwatch.Name = "lblStopwatch";
            lblStopwatch.Size = new Size(363, 81);
            lblStopwatch.TabIndex = 0;
            lblStopwatch.Text = "00:00:00:00";
            lblStopwatch.Click += lblStopwatch_Click;
            // 
            // btnStartStopwatch
            // 
            btnStartStopwatch.Location = new Point(250, 150);
            btnStartStopwatch.Name = "btnStartStopwatch";
            btnStartStopwatch.Size = new Size(100, 40);
            btnStartStopwatch.TabIndex = 1;
            btnStartStopwatch.Text = "Başlat";
            btnStartStopwatch.Click += btnStartStopwatch_Click;
            // 
            // btnResetStopwatch
            // 
            btnResetStopwatch.Location = new Point(370, 150);
            btnResetStopwatch.Name = "btnResetStopwatch";
            btnResetStopwatch.Size = new Size(100, 40);
            btnResetStopwatch.TabIndex = 2;
            btnResetStopwatch.Text = "Sıfırla";
            btnResetStopwatch.Click += btnResetStopwatch_Click;
            // 
            // stopwatchTimer
            // 
            stopwatchTimer.Interval = 10;
            stopwatchTimer.Tick += stopwatchTimer_Tick;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Alarm Uygulaması";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAlarms).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ResumeLayout(false);
        }
    }
}
