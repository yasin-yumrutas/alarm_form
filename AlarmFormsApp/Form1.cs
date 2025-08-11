using AlarmFormsApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using Newtonsoft.Json.Linq;





namespace AlarmFormsApp
{
    public partial class Form1 : Form
    {
        private readonly string supabaseUrl = "https://supabase.com";
        private readonly string supabaseKey = "anonkey";
        private ListBox listBoxMedications;
        Timer medTimer;
        private int pomodoroTimeLeft = 25 * 60;
        private int remainingTime;
        // Pomodoro için tanımlar


        private int pomodoroTimeInSeconds = 25 * 60;

        private bool isPomodoroRunning = false;

        //Dünya Saati için
        private Timer worldClockTimer;
        private bool worldClockHasError = false;
        //Kronometre için
        private DateTime stopwatchStartTime;
        private TimeSpan elapsedBeforePause = TimeSpan.Zero;
        private bool stopwatchRunning = false;




        public Form1()
        {

            InitializeComponent();
            this.Load += Form1_Load;
            this.Shown += Form1_Shown;


            cmbTimezones.Items.AddRange(new string[]
{
    "Europe/Istanbul",
    "Europe/London",
    "Asia/Tokyo",
    "America/New_York",
    "Australia/Sydney"
});
            cmbTimezones.SelectedIndex = 0;
            cmbTimezones.SelectedIndexChanged += CmbTimezones_SelectedIndexChanged;







            // İlaç Listesi için Panel

            flpMedicineList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            //İlaçların 10 saniyede bir güncellenmesi için Timer
            medTimer = new Timer();
            medTimer.Interval = 10000;
            medTimer.Tick += MedTimer_Tick;
            medTimer.Start();

            tabPage2.Controls.Add(flpMedicineList);

            this.StartPosition = FormStartPosition.CenterScreen;

            pomodoroTimer = new Timer();
            pomodoroTimer.Interval = 1000;
            pomodoroTimer.Tick += PomodoroTimer_Tick;
            remainingTime = pomodoroTimeInSeconds;
            lblPomodoroTimer.Text = FormatTime(remainingTime);


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnRefresh.PerformClick();


            //Ekrandaki Konumlama Ayarları00
            dtpAlarmTime.Location = new Point(20, 20);
            dtpAlarmTime.Size = new Size(100, 25);

            chkActive.Location = new Point(140, 22);

            btnAddAlarm.Location = new Point(20, 60);
            btnDeleteAlarm.Location = new Point(120, 60);
            btnToggleActive.Location = new Point(220, 60);
            btnRefresh.Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 40);

            dataGridViewAlarms.Location = new Point(20, 100);
            dataGridViewAlarms.Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - 150);

            //Ekrandaki Konumlama Ayarları01
            dataGridViewAlarms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnAddAlarm.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteAlarm.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnToggleActive.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            dtpAlarmTime.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            chkActive.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnRefresh.PerformClick();


            flpMedicineList.Size = new Size(tabPage2.ClientSize.Width - 40, tabPage2.ClientSize.Height - 120);

            this.Resize += Form1_Resize;

            Form1_Resize(this, EventArgs.Empty);


        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            await LoadMedicationsToUI();
            await UpdateWorldClock();
            InitializeWorldClockLogic();
        }


        private async void alarmCheckTimer_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now.TimeOfDay;
            var alarms = await GetAlarmsFromSupabase();

            foreach (var alarm in alarms)
            {
                if (alarm.active && TimeSpan.TryParse(alarm.time, out TimeSpan alarmTime))
                {
                    if (Math.Abs((now - alarmTime).TotalSeconds) <= 30)
                    {
                        PlayAlarmSound();
                    }
                }
            }
        }

        private void PlayAlarmSound()
        {
            try
            {
                string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "alarm.wav");

                if (!File.Exists(soundPath))
                {
                    MessageBox.Show("Ses dosyası bulunamadı:\n" + soundPath);
                    return;
                }

                var player = new System.Media.SoundPlayer(soundPath);
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses çalınamadı: " + ex.Message);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            var alarms = await GetAlarmsFromSupabase();
            dataGridViewAlarms.DataSource = null;
            dataGridViewAlarms.DataSource = alarms;
        }

        private async void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dataGridViewAlarms.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewAlarms.SelectedRows[0];
                var alarm = (Alarm)selectedRow.DataBoundItem;

                var updatedAlarm = new Dictionary<string, object> { { "active", !alarm.active } };

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(supabaseUrl);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                    client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var json = JsonSerializer.Serialize(updatedAlarm);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PatchAsync($"/rest/v1/alarms?id=eq.{alarm.id}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Aktiflik durumu değiştirildi!");
                        btnRefresh.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Güncelleme başarısız: " + response.StatusCode);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir alarm seçin.");
            }
        }

        private async void btnDeleteAlarm_Click(object sender, EventArgs e)
        {
            if (dataGridViewAlarms.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewAlarms.SelectedRows[0];
                var alarm = (Alarm)selectedRow.DataBoundItem;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(supabaseUrl);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                    client.DefaultRequestHeaders.Add("apikey", supabaseKey);

                    var response = await client.DeleteAsync($"/rest/v1/alarms?id=eq.{alarm.id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Alarm silindi!");
                        btnRefresh.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Silme işlemi başarısız: " + response.StatusCode);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek alarmı seçin.");
            }
        }

        private async void btnAddAlarm_Click(object sender, EventArgs e)
        {
            var selectedTime = dtpAlarmTime.Value.TimeOfDay.ToString(@"hh\:mm\:ss");
            bool isActive = chkActive.Checked;

            var newAlarm = new Dictionary<string, object>
            {
                { "time", selectedTime },
                { "active", isActive }
            };

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var json = JsonSerializer.Serialize(newAlarm);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/rest/v1/alarms", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Alarm başarıyla eklendi!");
                    btnRefresh.PerformClick();
                }
                else
                {
                    MessageBox.Show("Alarm eklenemedi: " + response.StatusCode);
                }
            }
        }

        private async Task<List<Alarm>> GetAlarmsFromSupabase()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);

                var response = await client.GetAsync("/rest/v1/alarms?select=*");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var alarms = JsonSerializer.Deserialize<List<Alarm>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return alarms ?? new List<Alarm>();
                }
                else
                {
                    MessageBox.Show("Veri alınamadı: " + response.StatusCode);
                    return new List<Alarm>();
                }
            }
        }

        private async void BtnAddMedicine_Click(object sender, EventArgs e)
        {
            string name = txtMedicineName.Text.Trim();
            string time = dtpMedicineTime.Value.ToString("HH:mm:ss");

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Lütfen ilaç adını girin.");
                return;
            }

            var newMed = new Dictionary<string, object>
    {
        { "name", name },
        { "time", time },
        { "active", true }
    };

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var json = JsonSerializer.Serialize(newMed);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PostAsync("/rest/v1/medications", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("İlaç eklendi!");
                    await LoadMedicationsToUI();
                }
                else
                {
                    MessageBox.Show("İlaç eklenemedi: " + response.StatusCode);
                }
            }
        }

        private async Task LoadMedicationsToUI()
        {
            var meds = await GetMedicationsFromSupabase();

            flpMedicineList.Controls.Clear();

            foreach (var med in meds)
            {
                Panel panel = new Panel
                {
                    Width = flpMedicineList.ClientSize.Width - 25,
                    Height = 30,
                    BackColor = Color.LightGray,
                    Margin = new Padding(3),
                    Tag = med
                };

                Label lbl = new Label
                {
                    Text = $"{med.name} - {med.time}",
                    AutoSize = true,
                    Location = new Point(5, 5)
                };

                CheckBox chk = new CheckBox
                {
                    Checked = med.active,
                    Location = new Point(panel.Width - 25, 5),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                chk.CheckedChanged += ToggleMedicineActive;

                Button btnDelete = new Button
                {
                    Text = "Sil",
                    Size = new Size(50, 25),
                    Location = new Point(panel.Width - 90, 2),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Tag = med
                };
                btnDelete.Click += BtnDeleteMedicine_Click;
                panel.Controls.Add(btnDelete);
                panel.Controls.Add(lbl);
                panel.Controls.Add(chk);
                flpMedicineList.Controls.Add(panel);
            }
        }


        private async void BtnDeleteMedicine_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var med = btn?.Tag as Medication;
            if (med == null) return;

            var confirm = MessageBox.Show($"{med.name} adlı ilacı silmek istediğinize emin misiniz?", "Sil", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);

                var response = await client.DeleteAsync($"/rest/v1/medications?id=eq.{med.id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("İlaç silindi!");
                    await LoadMedicationsToUI();
                }
                else
                {
                    MessageBox.Show("İlaç silinemedi: " + response.StatusCode);
                }
            }
        }


        private async Task<List<Medication>> GetMedicationsFromSupabase()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);

                var response = await client.GetAsync("/rest/v1/medications?select=*");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var meds = JsonSerializer.Deserialize<List<Medication>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return meds ?? new List<Medication>();
                }
                else
                {
                    MessageBox.Show("İlaçlar alınamadı: " + response.StatusCode);
                    return new List<Medication>();
                }
            }
        }
        private async void ToggleMedicineActive(object sender, EventArgs e)
        {
            var chk = sender as CheckBox;
            var panel = chk?.Parent as Panel;
            var med = panel?.Tag as Medication;

            if (med == null) return;

            var update = new Dictionary<string, object> { { "active", chk.Checked } };

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(supabaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supabaseKey);
                client.DefaultRequestHeaders.Add("apikey", supabaseKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var json = JsonSerializer.Serialize(update);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await client.PatchAsync($"/rest/v1/medications?id=eq.{med.id}", content);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Güncelleme başarısız: " + response.StatusCode);
                }
            }
        }


        private async void MedTimer_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now.ToString("HH:mm");
            var meds = await GetMedicationsFromSupabase();

            foreach (var med in meds)
            {
                if (med.active && med.time.StartsWith(now))
                {
                    PlayAlarmSound();
                }
            }

            await LoadMedicationsToUI();
        }


        private void PomodoroTimer_Tick(object sender, EventArgs e)
        {
            if (remainingTime > 0)
            {
                remainingTime--;
                lblPomodoroTimer.Text = FormatTime(remainingTime);
            }
            else
            {
                pomodoroTimer.Stop();
                isPomodoroRunning = false;
                System.Media.SystemSounds.Beep.Play();
                MessageBox.Show("Pomodoro süresi doldu!", "Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private string FormatTime(int seconds)
        {
            int minutes = seconds / 60;
            int secs = seconds % 60;
            return $"{minutes:D2}:{secs:D2}";
        }


        private void btnStartPomodoro_Click(object sender, EventArgs e)
        {
            if (!isPomodoroRunning)
            {
                pomodoroTimer.Start();
                isPomodoroRunning = true;
            }
        }

        private void btnPausePomodoro_Click(object sender, EventArgs e)
        {
            pomodoroTimer.Stop();
            isPomodoroRunning = false;
        }

        private void btnResetPomodoro_Click(object sender, EventArgs e)
        {
            pomodoroTimer.Stop();
            isPomodoroRunning = false;
            remainingTime = pomodoroTimeInSeconds;
            lblPomodoroTimer.Text = FormatTime(remainingTime);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (lblPomodoroTimer != null && tabPage3 != null)
            {
                // Label'ı ortala
                lblPomodoroTimer.Left = (tabPage3.ClientSize.Width - lblPomodoroTimer.Width) / 2;
                lblPomodoroTimer.Top = 50;

                // Butonlar
                int centerX = tabPage3.ClientSize.Width / 2;

                btnStartPomodoro.Left = centerX - 150;
                btnStartPomodoro.Top = 150;

                btnPausePomodoro.Left = centerX - 50;
                btnPausePomodoro.Top = 150;

                btnResetPomodoro.Left = centerX + 50;
                btnResetPomodoro.Top = 150;
            }
        }



        private async void InitializeWorldClockLogic()
        {
            worldClockTimer = new Timer();
            worldClockTimer.Interval = 1000;
            worldClockTimer.Tick += async (s, e) =>
            {
                await UpdateWorldClock();
            };
            worldClockTimer.Start();

            await UpdateWorldClock();
        }



        private async Task UpdateWorldClock()
        {
            if (cmbTimezones.SelectedItem == null)
                return;

            string timezone = cmbTimezones.SelectedItem.ToString();
            string apiKey = "YCN7YORJTOR4";
            string url = $"http://api.timezonedb.com/v2.1/get-time-zone?key={apiKey}&format=json&by=zone&zone={timezone}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string response = await client.GetStringAsync(url);
                    var json = JObject.Parse(response);
                    string time = json["formatted"]?.ToString();

                    if (!string.IsNullOrEmpty(time))
                    {
                        DateTime parsedTime = DateTime.Parse(time);
                        lblWorldClock.Text = "Saat: " + parsedTime.ToString("HH:mm:ss");
                        worldClockHasError = false;
                    }
                    else
                    {
                        lblWorldClock.Text = "Saat alınamadı.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblWorldClock.Text = "Saat alınamadı.";

                if (!worldClockHasError)
                {
                    worldClockHasError = true;
                }
            }
        }



        private void CmbTimezones_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ = UpdateWorldClock();
        }




        // Timer Tick
        private void stopwatchTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed = DateTime.Now - stopwatchStartTime + elapsedBeforePause;
            lblStopwatch.Text = string.Format("{0:00}:{1:00}:{2:00}:{3:00}",
                elapsed.Hours, elapsed.Minutes, elapsed.Seconds, elapsed.Milliseconds / 10);
        }


        private void btnStartStopwatch_Click(object sender, EventArgs e)
        {
            if (!stopwatchRunning)
            {
                stopwatchStartTime = DateTime.Now;
                stopwatchTimer.Start();
                stopwatchRunning = true;
                btnStartStopwatch.Text = "Duraklat";
            }
            else
            {
                stopwatchTimer.Stop();
                elapsedBeforePause += DateTime.Now - stopwatchStartTime;
                stopwatchRunning = false;
                btnStartStopwatch.Text = "Başlat";
            }
        }

        private void btnResetStopwatch_Click(object sender, EventArgs e)
        {
            stopwatchTimer.Stop();
            stopwatchRunning = false;
            elapsedBeforePause = TimeSpan.Zero;
            lblStopwatch.Text = "00:00:00:00";
            btnStartStopwatch.Text = "Başlat";
        }

        private void dtpAlarmTime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewAlarms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblPomodoroTimer_Click(object sender, EventArgs e)
        {

        }

        private void dtpMedicineTime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chkActive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblStopwatch_Click(object sender, EventArgs e)
        {

        }

        private void lblWorldClock_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }

}
