using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HospitalMonitoringApp
{
    // ===================== МОДЕЛИ И ТЕСТОВЫЕ ДАННЫЕ =====================

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public class Patient
    {
        public int Id { get; set; }
        public string Fio { get; set; }
        public string CardNumber { get; set; }
        public string Ward { get; set; }
    }

    public class IndicatorType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class Indicator
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public int TypeId { get; set; }
    }

    public class MeasurementResult
    {
        public int IndicatorId { get; set; }
        public decimal Value { get; set; }
        public bool Deviation { get; set; }
    }

    public class Measurement
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public string State { get; set; }
        public int PatientId { get; set; }
        public int UserId { get; set; }
        public List<MeasurementResult> Results { get; set; } = new List<MeasurementResult>();
    }

    public static class DataStore
    {
        public static List<User> Users = new List<User>();
        public static List<Patient> Patients = new List<Patient>();
        public static List<IndicatorType> Types = new List<IndicatorType>();
        public static List<Indicator> Indicators = new List<Indicator>();
        public static List<Measurement> Measurements = new List<Measurement>();

        static DataStore()
        {
            InitTestData();
        }

        public static int NextPatientId => Patients.Count == 0 ? 1 : Patients.Max(p => p.Id) + 1;
        public static int NextTypeId => Types.Count == 0 ? 1 : Types.Max(t => t.Id) + 1;
        public static int NextIndicatorId => Indicators.Count == 0 ? 1 : Indicators.Max(i => i.Id) + 1;
        public static int NextMeasurementId => Measurements.Count == 0 ? 1 : Measurements.Max(m => m.Id) + 1;

        private static void InitTestData()
        {
            Users.Add(new User { Id = 1, Login = "nurse01", Password = "12345", Role = "Медсестра" });
            Users.Add(new User { Id = 2, Login = "doctor01", Password = "12345", Role = "Врач" });
            Users.Add(new User { Id = 3, Login = "admin", Password = "admin", Role = "Администратор" });
            Users.Add(new User { Id = 4, Login = "head01", Password = "12345", Role = "Заведующий отделением" });

            Types.Add(new IndicatorType { Id = 1, Name = "Температура", Description = "Показатели терморегуляции организма" });
            Types.Add(new IndicatorType { Id = 2, Name = "Гемодинамика", Description = "Показатели кровообращения и давления" });
            Types.Add(new IndicatorType { Id = 3, Name = "Дыхательная система", Description = "Показатели частоты дыхания и насыщения кислородом" });

            Patients.Add(new Patient { Id = 1, Fio = "Иванов Иван Иванович", CardNumber = "МК-001", Ward = "101" });
            Patients.Add(new Patient { Id = 2, Fio = "Петрова Анна Сергеевна", CardNumber = "МК-002", Ward = "102" });
            Patients.Add(new Patient { Id = 3, Fio = "Сидоров Пётр Алексеевич", CardNumber = "МК-003", Ward = "103" });

            Indicators.Add(new Indicator { Id = 1, Name = "Температура тела", Unit = "°C", Min = 36.00m, Max = 37.50m, TypeId = 1 });
            Indicators.Add(new Indicator { Id = 2, Name = "Артериальное давление систолическое", Unit = "мм рт. ст.", Min = 100.00m, Max = 140.00m, TypeId = 2 });
            Indicators.Add(new Indicator { Id = 3, Name = "Пульс", Unit = "уд/мин", Min = 60.00m, Max = 100.00m, TypeId = 2 });
            Indicators.Add(new Indicator { Id = 4, Name = "Частота дыхания", Unit = "в мин", Min = 12.00m, Max = 20.00m, TypeId = 3 });
            Indicators.Add(new Indicator { Id = 5, Name = "Насыщение кислородом (SpO2)", Unit = "%", Min = 95.00m, Max = 100.00m, TypeId = 3 });

            var m1 = new Measurement { Id = 1, DateTime = DateTime.Now.AddHours(-6), State = "Норма", PatientId = 1, UserId = 1 };
            m1.Results.Add(new MeasurementResult { IndicatorId = 1, Value = 36.7m, Deviation = false });
            m1.Results.Add(new MeasurementResult { IndicatorId = 2, Value = 120.0m, Deviation = false });
            m1.Results.Add(new MeasurementResult { IndicatorId = 3, Value = 75.0m, Deviation = false });
            m1.Results.Add(new MeasurementResult { IndicatorId = 4, Value = 16.0m, Deviation = false });
            m1.Results.Add(new MeasurementResult { IndicatorId = 5, Value = 98.0m, Deviation = false });
            Measurements.Add(m1);

            var m2 = new Measurement { Id = 2, DateTime = DateTime.Now.AddHours(-3), State = "Отклонение", PatientId = 2, UserId = 1 };
            m2.Results.Add(new MeasurementResult { IndicatorId = 1, Value = 38.2m, Deviation = true });
            m2.Results.Add(new MeasurementResult { IndicatorId = 2, Value = 145.0m, Deviation = true });
            m2.Results.Add(new MeasurementResult { IndicatorId = 3, Value = 95.0m, Deviation = false });
            m2.Results.Add(new MeasurementResult { IndicatorId = 4, Value = 21.0m, Deviation = true });
            m2.Results.Add(new MeasurementResult { IndicatorId = 5, Value = 94.0m, Deviation = true });
            Measurements.Add(m2);

            var m3 = new Measurement { Id = 3, DateTime = DateTime.Now.AddHours(-1), State = "Критическое", PatientId = 3, UserId = 1 };
            m3.Results.Add(new MeasurementResult { IndicatorId = 1, Value = 39.5m, Deviation = true });
            m3.Results.Add(new MeasurementResult { IndicatorId = 2, Value = 85.0m, Deviation = true });
            m3.Results.Add(new MeasurementResult { IndicatorId = 3, Value = 130.0m, Deviation = true });
            m3.Results.Add(new MeasurementResult { IndicatorId = 4, Value = 28.0m, Deviation = true });
            m3.Results.Add(new MeasurementResult { IndicatorId = 5, Value = 88.0m, Deviation = true });
            Measurements.Add(m3);
        }
    }

    // ===================== ТОЧКА ВХОДА =====================

    static class Program
    {
        public static User CurrentUser;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    // ===================== ФОРМА АВТОРИЗАЦИИ =====================

    public class LoginForm : Form
    {
        private TextBox txtLogin, txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            Text = "Авторизация - Система мониторинга пациентов";
            Size = new Size(360, 220);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitle = new Label { Text = "Вход в систему", Left = 90, Top = 15, Width = 180, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            var lblLogin = new Label { Text = "Логин:", Left = 30, Top = 60, Width = 80 };
            txtLogin = new TextBox { Left = 120, Top = 57, Width = 190 };
            var lblPass = new Label { Text = "Пароль:", Left = 30, Top = 95, Width = 80 };
            txtPassword = new TextBox { Left = 120, Top = 92, Width = 190, PasswordChar = '*' };
            btnLogin = new Button { Text = "Войти", Left = 120, Top = 130, Width = 100, Height = 30 };

            btnLogin.Click += BtnLogin_Click;
            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblTitle, lblLogin, txtLogin, lblPass, txtPassword, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DataStore.Users.FirstOrDefault(u => u.Login == login && u.Password == pass);
            if (user != null)
            {
                Program.CurrentUser = user;
                Hide();
                new MainForm().ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }

    // ===================== ГЛАВНАЯ ФОРМА =====================

    public class MainForm : Form
    {
        private DataGridView dgvMain;
        private Label lblRole;
        private Button btnIndicators, btnTypes, btnPatients, btnMeasurement, btnReports, btnAlerts, btnBackup;

        public MainForm()
        {
            Text = "Система мониторинга пациентов в больнице";
            Size = new Size(950, 560);
            StartPosition = FormStartPosition.CenterScreen;

            lblRole = new Label
            {
                Left = 20, Top = 15, Width = 600, Height = 25,
                Text = $"Пользователь: {Program.CurrentUser.Login} | Роль: {Program.CurrentUser.Role}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            btnMeasurement = new Button { Text = "Регистрация измерений", Width = 170, Height = 35 };
            btnPatients = new Button { Text = "Пациенты", Width = 110, Height = 35 };
            btnIndicators = new Button { Text = "Показатели", Width = 110, Height = 35 };
            btnTypes = new Button { Text = "Типы показателей", Width = 140, Height = 35 };
            btnAlerts = new Button { Text = "Отклонения", Width = 110, Height = 35, BackColor = Color.Orange };
            btnReports = new Button { Text = "Отчеты", Width = 100, Height = 35, BackColor = Color.MediumPurple, ForeColor = Color.White };
            btnBackup = new Button { Text = "Резервная копия", Width = 140, Height = 35 };

            btnMeasurement.Click += (s, e) => { new MeasurementForm().ShowDialog(); LoadOverview(); };
            btnPatients.Click += (s, e) => { new PatientsForm().ShowDialog(); LoadOverview(); };
            btnIndicators.Click += (s, e) => new IndicatorsForm().ShowDialog();
            btnTypes.Click += (s, e) => new TypesForm().ShowDialog();
            btnAlerts.Click += (s, e) => { new AlertsForm().ShowDialog(); LoadOverview(); };
            btnReports.Click += (s, e) => new ReportsForm().ShowDialog();
            btnBackup.Click += BtnBackup_Click;

            var panel = new FlowLayoutPanel { Left = 15, Top = 45, Width = 900, Height = 85, WrapContents = true };
            panel.Controls.AddRange(new Control[] { btnMeasurement, btnPatients, btnIndicators, btnTypes, btnAlerts, btnReports, btnBackup });

            dgvMain = new DataGridView
            {
                Left = 15, Top = 140, Width = 900, Height = 370,
                ReadOnly = true, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            Controls.Add(lblRole);
            Controls.Add(panel);
            Controls.Add(dgvMain);

            ApplyRolePermissions();
            LoadOverview();
        }

        private void ApplyRolePermissions()
        {
            string role = Program.CurrentUser.Role;

            if (role == "Медсестра")
            {
                btnIndicators.Visible = false;
                btnTypes.Visible = false;
                btnReports.Visible = false;
                btnAlerts.Visible = false;
                btnBackup.Visible = false;
            }
            else if (role == "Врач")
            {
                btnMeasurement.Visible = false;
                btnPatients.Visible = false;
                btnIndicators.Visible = false;
                btnTypes.Visible = false;
                btnBackup.Visible = false;
            }
            else if (role == "Администратор")
            {
                btnReports.Visible = false;
            }
            else if (role == "Заведующий отделением")
            {
                btnMeasurement.Visible = false;
                btnPatients.Visible = false;
                btnIndicators.Visible = false;
                btnTypes.Visible = false;
                btnAlerts.Visible = false;
                btnBackup.Visible = false;
            }
        }

        private void LoadOverview()
        {
            var dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Пациент", typeof(string));
            dt.Columns.Add("Палата", typeof(string));
            dt.Columns.Add("Дата", typeof(DateTime));
            dt.Columns.Add("Состояние", typeof(string));
            dt.Columns.Add("Сотрудник", typeof(string));

            foreach (var m in DataStore.Measurements.OrderByDescending(x => x.DateTime))
            {
                var p = DataStore.Patients.FirstOrDefault(x => x.Id == m.PatientId);
                var u = DataStore.Users.FirstOrDefault(x => x.Id == m.UserId);
                dt.Rows.Add(m.Id, p?.Fio, p?.Ward, m.DateTime, m.State, u?.Login);
            }

            dgvMain.DataSource = dt;

            foreach (DataGridViewRow row in dgvMain.Rows)
            {
                string state = row.Cells["Состояние"].Value?.ToString();
                if (state == "Критическое")
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                else if (state == "Отклонение")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            string fileName = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            using (var sw = new StreamWriter(fileName))
            {
                sw.WriteLine("ПАЦИЕНТЫ");
                foreach (var p in DataStore.Patients)
                    sw.WriteLine($"{p.Id};{p.Fio};{p.CardNumber};{p.Ward}");

                sw.WriteLine("ПОКАЗАТЕЛИ");
                foreach (var i in DataStore.Indicators)
                    sw.WriteLine($"{i.Id};{i.Name};{i.Unit};{i.Min};{i.Max};{i.TypeId}");

                sw.WriteLine("ИЗМЕРЕНИЯ");
                foreach (var m in DataStore.Measurements)
                    sw.WriteLine($"{m.Id};{m.DateTime:yyyy-MM-dd HH:mm};{m.State};{m.PatientId};{m.UserId}");
            }
            MessageBox.Show($"Резервная копия сохранена в файл:\n{Path.GetFullPath(fileName)}", "Готово");
        }
    }

    // ===================== ПАЦИЕНТЫ =====================

    public class PatientsForm : Form
    {
        private DataGridView dgv;
        private TextBox txtFio, txtCard, txtWard;
        private Button btnNew, btnSave, btnDelete, btnRefresh, btnSearch;
        private int _editingId = 0;

        public PatientsForm()
        {
            Text = "Управление пациентами";
            Size = new Size(750, 500);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 15, Top = 15, Width = 700, Height = 220, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgv.SelectionChanged += Dgv_SelectionChanged;

            var l1 = new Label { Text = "ФИО:", Left = 15, Top = 255, Width = 80 };
            txtFio = new TextBox { Left = 100, Top = 252, Width = 250 };
            var l2 = new Label { Text = "Номер карты:", Left = 15, Top = 290, Width = 80 };
            txtCard = new TextBox { Left = 100, Top = 287, Width = 250 };
            var l3 = new Label { Text = "Палата:", Left = 15, Top = 325, Width = 80 };
            txtWard = new TextBox { Left = 100, Top = 322, Width = 250 };

            btnNew = new Button { Text = "Новый", Left = 380, Top = 250, Width = 150, Height = 35 };
            btnSearch = new Button { Text = "Поиск (ФИО/Карта)", Left = 380, Top = 290, Width = 150, Height = 35 };
            btnSave = new Button { Text = "Сохранить", Left = 540, Top = 250, Width = 120, Height = 35 };
            btnDelete = new Button { Text = "Удалить", Left = 540, Top = 290, Width = 120, Height = 35 };
            btnRefresh = new Button { Text = "Обновить", Left = 380, Top = 330, Width = 150, Height = 35 };

            btnNew.Click += (s, e) => { _editingId = 0; txtFio.Clear(); txtCard.Clear(); txtWard.Clear(); };
            btnSearch.Click += (s, e) => LoadData(txtFio.Text.Trim(), txtCard.Text.Trim());
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            Controls.AddRange(new Control[] { dgv, l1, txtFio, l2, txtCard, l3, txtWard, btnNew, btnSearch, btnSave, btnDelete, btnRefresh });
            LoadData();
        }

        private void LoadData(string fioFilter = "", string cardFilter = "")
        {
            var dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("ФИО", typeof(string));
            dt.Columns.Add("Номер карты", typeof(string));
            dt.Columns.Add("Палата", typeof(string));

            foreach (var p in DataStore.Patients
                .Where(p => (string.IsNullOrEmpty(fioFilter) || p.Fio.IndexOf(fioFilter, StringComparison.OrdinalIgnoreCase) >= 0)
                         && (string.IsNullOrEmpty(cardFilter) || p.CardNumber.IndexOf(cardFilter, StringComparison.OrdinalIgnoreCase) >= 0)))
            {
                dt.Rows.Add(p.Id, p.Fio, p.CardNumber, p.Ward);
            }

            dgv.DataSource = dt;
            dgv.Columns["id"].Visible = false;
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            _editingId = Convert.ToInt32(dgv.CurrentRow.Cells["id"].Value);
            txtFio.Text = dgv.CurrentRow.Cells["ФИО"].Value?.ToString();
            txtCard.Text = dgv.CurrentRow.Cells["Номер карты"].Value?.ToString();
            txtWard.Text = dgv.CurrentRow.Cells["Палата"].Value?.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFio.Text) || string.IsNullOrWhiteSpace(txtCard.Text) || string.IsNullOrWhiteSpace(txtWard.Text))
            {
                MessageBox.Show("Заполните ФИО, номер карты и палату.");
                return;
            }

            if (_editingId == 0)
            {
                DataStore.Patients.Add(new Patient
                {
                    Id = DataStore.NextPatientId,
                    Fio = txtFio.Text.Trim(),
                    CardNumber = txtCard.Text.Trim(),
                    Ward = txtWard.Text.Trim()
                });
            }
            else
            {
                var p = DataStore.Patients.FirstOrDefault(x => x.Id == _editingId);
                if (p != null)
                {
                    p.Fio = txtFio.Text.Trim();
                    p.CardNumber = txtCard.Text.Trim();
                    p.Ward = txtWard.Text.Trim();
                }
            }
            LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_editingId == 0) return;
            if (DataStore.Measurements.Any(m => m.PatientId == _editingId))
            {
                MessageBox.Show("Невозможно удалить пациента: имеются связанные измерения.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataStore.Patients.RemoveAll(p => p.Id == _editingId);
            _editingId = 0;
            txtFio.Clear(); txtCard.Clear(); txtWard.Clear();
            LoadData();
        }
    }

    // ===================== ТИПЫ ПОКАЗАТЕЛЕЙ =====================

    public class TypesForm : Form
    {
        private DataGridView dgv;
        private TextBox txtName, txtDesc;
        private Button btnNew, btnSave, btnDelete, btnRefresh;
        private int _editingId = 0;

        public TypesForm()
        {
            Text = "Управление типами показателей";
            Size = new Size(700, 450);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 15, Top = 15, Width = 650, Height = 200, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                _editingId = Convert.ToInt32(dgv.CurrentRow.Cells["id"].Value);
                txtName.Text = dgv.CurrentRow.Cells["Название"].Value?.ToString();
                txtDesc.Text = dgv.CurrentRow.Cells["Описание"].Value?.ToString();
            };

            var l1 = new Label { Text = "Название:", Left = 15, Top = 235, Width = 80 };
            txtName = new TextBox { Left = 100, Top = 232, Width = 250 };
            var l2 = new Label { Text = "Описание:", Left = 15, Top = 270, Width = 80 };
            txtDesc = new TextBox { Left = 100, Top = 267, Width = 250, Height = 60, Multiline = true };

            btnNew = new Button { Text = "Новый", Left = 380, Top = 230, Width = 140, Height = 35 };
            btnSave = new Button { Text = "Сохранить", Left = 530, Top = 230, Width = 120, Height = 35 };
            btnDelete = new Button { Text = "Удалить", Left = 380, Top = 275, Width = 140, Height = 35 };
            btnRefresh = new Button { Text = "Обновить", Left = 530, Top = 275, Width = 120, Height = 35 };

            btnNew.Click += (s, e) => { _editingId = 0; txtName.Clear(); txtDesc.Clear(); };
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            Controls.AddRange(new Control[] { dgv, l1, txtName, l2, txtDesc, btnNew, btnSave, btnDelete, btnRefresh });
            LoadData();
        }

        private void LoadData()
        {
            var dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("Название", typeof(string));
            dt.Columns.Add("Описание", typeof(string));
            foreach (var t in DataStore.Types)
                dt.Rows.Add(t.Id, t.Name, t.Description);

            dgv.DataSource = dt;
            dgv.Columns["id"].Visible = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название типа."); return; }

            if (_editingId == 0)
            {
                DataStore.Types.Add(new IndicatorType
                {
                    Id = DataStore.NextTypeId,
                    Name = txtName.Text.Trim(),
                    Description = txtDesc.Text.Trim()
                });
            }
            else
            {
                var t = DataStore.Types.FirstOrDefault(x => x.Id == _editingId);
                if (t != null)
                {
                    t.Name = txtName.Text.Trim();
                    t.Description = txtDesc.Text.Trim();
                }
            }
            LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_editingId == 0) return;
            if (DataStore.Indicators.Any(i => i.TypeId == _editingId))
            {
                MessageBox.Show("Нельзя удалить тип: к нему привязаны показатели.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataStore.Types.RemoveAll(t => t.Id == _editingId);
            _editingId = 0;
            txtName.Clear(); txtDesc.Clear();
            LoadData();
        }
    }

    // ===================== ПОКАЗАТЕЛИ =====================

    public class IndicatorsForm : Form
    {
        private DataGridView dgv;
        private TextBox txtName, txtUnit, txtMin, txtMax;
        private ComboBox cmbType;
        private Button btnNew, btnSave, btnDelete, btnRefresh;
        private int _editingId = 0;

        public IndicatorsForm()
        {
            Text = "Управление показателями";
            Size = new Size(800, 520);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 15, Top = 15, Width = 750, Height = 220, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                _editingId = Convert.ToInt32(dgv.CurrentRow.Cells["id"].Value);
                txtName.Text = dgv.CurrentRow.Cells["Название"].Value?.ToString();
                txtUnit.Text = dgv.CurrentRow.Cells["Ед.изм"].Value?.ToString();
                txtMin.Text = dgv.CurrentRow.Cells["Мин"].Value?.ToString();
                txtMax.Text = dgv.CurrentRow.Cells["Макс"].Value?.ToString();
                cmbType.SelectedValue = dgv.CurrentRow.Cells["typeId"].Value;
            };

            var l1 = new Label { Text = "Название:", Left = 15, Top = 255, Width = 90 };
            txtName = new TextBox { Left = 110, Top = 252, Width = 200 };
            var l2 = new Label { Text = "Ед. изм.:", Left = 15, Top = 290, Width = 90 };
            txtUnit = new TextBox { Left = 110, Top = 287, Width = 200 };
            var l3 = new Label { Text = "Мин. порог:", Left = 15, Top = 325, Width = 90 };
            txtMin = new TextBox { Left = 110, Top = 322, Width = 90 };
            var l4 = new Label { Text = "Макс. порог:", Left = 210, Top = 325, Width = 90 };
            txtMax = new TextBox { Left = 300, Top = 322, Width = 90 };
            var l5 = new Label { Text = "Тип:", Left = 15, Top = 360, Width = 90 };
            cmbType = new ComboBox { Left = 110, Top = 357, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            btnNew = new Button { Text = "Новый", Left = 420, Top = 250, Width = 140, Height = 35 };
            btnSave = new Button { Text = "Сохранить", Left = 570, Top = 250, Width = 120, Height = 35 };
            btnDelete = new Button { Text = "Удалить", Left = 420, Top = 295, Width = 140, Height = 35 };
            btnRefresh = new Button { Text = "Обновить", Left = 570, Top = 295, Width = 120, Height = 35 };

            btnNew.Click += (s, e) => { _editingId = 0; txtName.Clear(); txtUnit.Clear(); txtMin.Clear(); txtMax.Clear(); };
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            Controls.AddRange(new Control[] { dgv, l1, txtName, l2, txtUnit, l3, txtMin, l4, txtMax, l5, cmbType, btnNew, btnSave, btnDelete, btnRefresh });
            LoadData();
        }

        private void LoadData()
        {
            var typeDt = new DataTable();
            typeDt.Columns.Add("Id", typeof(int));
            typeDt.Columns.Add("Name", typeof(string));
            foreach (var t in DataStore.Types)
                typeDt.Rows.Add(t.Id, t.Name);

            cmbType.DataSource = typeDt;
            cmbType.DisplayMember = "Name";
            cmbType.ValueMember = "Id";

            var dt = new DataTable();
            dt.Columns.Add("id", typeof(int));
            dt.Columns.Add("Название", typeof(string));
            dt.Columns.Add("Ед.изм", typeof(string));
            dt.Columns.Add("Мин", typeof(decimal));
            dt.Columns.Add("Макс", typeof(decimal));
            dt.Columns.Add("typeId", typeof(int));
            dt.Columns.Add("Тип", typeof(string));

            foreach (var i in DataStore.Indicators)
            {
                var type = DataStore.Types.FirstOrDefault(t => t.Id == i.TypeId);
                dt.Rows.Add(i.Id, i.Name, i.Unit, i.Min, i.Max, i.TypeId, type?.Name);
            }

            dgv.DataSource = dt;
            dgv.Columns["id"].Visible = false;
            dgv.Columns["typeId"].Visible = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMin.Text, out decimal min) || !decimal.TryParse(txtMax.Text, out decimal max) || min > max)
            {
                MessageBox.Show("Проверьте пороговые значения (мин <= макс).");
                return;
            }
            if (cmbType.SelectedValue == null) { MessageBox.Show("Выберите тип."); return; }

            if (_editingId == 0)
            {
                DataStore.Indicators.Add(new Indicator
                {
                    Id = DataStore.NextIndicatorId,
                    Name = txtName.Text.Trim(),
                    Unit = txtUnit.Text.Trim(),
                    Min = min,
                    Max = max,
                    TypeId = Convert.ToInt32(cmbType.SelectedValue)
                });
            }
            else
            {
                var i = DataStore.Indicators.FirstOrDefault(x => x.Id == _editingId);
                if (i != null)
                {
                    i.Name = txtName.Text.Trim();
                    i.Unit = txtUnit.Text.Trim();
                    i.Min = min;
                    i.Max = max;
                    i.TypeId = Convert.ToInt32(cmbType.SelectedValue);
                }
            }
            LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_editingId == 0) return;
            bool used = DataStore.Measurements.Any(m => m.Results.Any(r => r.IndicatorId == _editingId));
            if (used)
            {
                MessageBox.Show("Нельзя удалить показатель: он используется в результатах измерений.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataStore.Indicators.RemoveAll(i => i.Id == _editingId);
            _editingId = 0;
            txtName.Clear(); txtUnit.Clear(); txtMin.Clear(); txtMax.Clear();
            LoadData();
        }
    }

    // ===================== РЕГИСТРАЦИЯ ИЗМЕРЕНИЙ =====================

    public class MeasurementForm : Form
    {
        private ComboBox cmbPatient, cmbIndicator;
        private TextBox txtValue;
        private Button btnAdd, btnClear, btnSave;
        private DataGridView dgv;
        private Label lblSummary;
        private DataTable currentItems;

        public MeasurementForm()
        {
            Text = "Регистрация измерений";
            Size = new Size(820, 560);
            StartPosition = FormStartPosition.CenterParent;

            var l1 = new Label { Text = "Пациент:", Left = 15, Top = 20, Width = 70 };
            cmbPatient = new ComboBox { Left = 90, Top = 17, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            var l2 = new Label { Text = "Показатель:", Left = 15, Top = 55, Width = 70 };
            cmbIndicator = new ComboBox { Left = 90, Top = 52, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            var l3 = new Label { Text = "Значение:", Left = 15, Top = 90, Width = 70 };
            txtValue = new TextBox { Left = 90, Top = 87, Width = 100 };

            btnAdd = new Button { Text = "Добавить в измерение", Left = 210, Top = 85, Width = 160, Height = 28 };
            btnClear = new Button { Text = "Очистить", Left = 380, Top = 85, Width = 110, Height = 28 };
            btnSave = new Button { Text = "Сохранить измерение", Left = 500, Top = 85, Width = 170, Height = 28, BackColor = Color.LightGreen };

            dgv = new DataGridView { Left = 15, Top = 130, Width = 770, Height = 310, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            lblSummary = new Label { Left = 15, Top = 460, Width = 700, Height = 30, Font = new Font("Segoe UI", 11, FontStyle.Bold) };

            btnAdd.Click += BtnAdd_Click;
            btnClear.Click += (s, e) => InitTable();
            btnSave.Click += BtnSave_Click;

            Controls.AddRange(new Control[] { l1, cmbPatient, l2, cmbIndicator, l3, txtValue, btnAdd, btnClear, btnSave, dgv, lblSummary });

            LoadDictionaries();
            InitTable();
        }

        private void LoadDictionaries()
        {
            var patients = new DataTable();
            patients.Columns.Add("Id", typeof(int));
            patients.Columns.Add("Display", typeof(string));
            foreach (var p in DataStore.Patients)
                patients.Rows.Add(p.Id, $"{p.Fio} ({p.CardNumber}, пал. {p.Ward})");
            cmbPatient.DataSource = patients;
            cmbPatient.DisplayMember = "Display";
            cmbPatient.ValueMember = "Id";

            var indicators = new DataTable();
            indicators.Columns.Add("Id", typeof(int));
            indicators.Columns.Add("Display", typeof(string));
            indicators.Columns.Add("Min", typeof(decimal));
            indicators.Columns.Add("Max", typeof(decimal));
            foreach (var i in DataStore.Indicators)
                indicators.Rows.Add(i.Id, $"{i.Name} ({i.Unit})", i.Min, i.Max);
            cmbIndicator.DataSource = indicators;
            cmbIndicator.DisplayMember = "Display";
            cmbIndicator.ValueMember = "Id";
        }

        private void InitTable()
        {
            currentItems = new DataTable();
            currentItems.Columns.Add("IndicatorId", typeof(int));
            currentItems.Columns.Add("Показатель", typeof(string));
            currentItems.Columns.Add("Значение", typeof(decimal));
            currentItems.Columns.Add("Отклонение", typeof(bool));
            currentItems.Columns.Add("Min", typeof(decimal));
            currentItems.Columns.Add("Max", typeof(decimal));

            dgv.DataSource = currentItems;
            dgv.Columns["IndicatorId"].Visible = false;
            dgv.Columns["Min"].Visible = false;
            dgv.Columns["Max"].Visible = false;

            UpdateSummary();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cmbIndicator.SelectedItem == null || !decimal.TryParse(txtValue.Text, out decimal val) || val < 0)
            {
                MessageBox.Show("Введите корректное неотрицательное значение.");
                return;
            }

            var row = (DataRowView)cmbIndicator.SelectedItem;
            int idInd = Convert.ToInt32(row["Id"]);
            decimal min = Convert.ToDecimal(row["Min"]);
            decimal max = Convert.ToDecimal(row["Max"]);
            bool dev = val < min || val > max;

            foreach (DataRow r in currentItems.Rows)
            {
                if (Convert.ToInt32(r["IndicatorId"]) == idInd)
                {
                    r["Значение"] = val;
                    r["Отклонение"] = dev;
                    UpdateSummary();
                    return;
                }
            }

            currentItems.Rows.Add(idInd, row["Display"].ToString(), val, dev, min, max);
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            bool anyDev = false, anyCrit = false;
            foreach (DataRow r in currentItems.Rows)
            {
                bool dev = Convert.ToBoolean(r["Отклонение"]);
                if (dev) anyDev = true;

                decimal val = Convert.ToDecimal(r["Значение"]);
                decimal min = Convert.ToDecimal(r["Min"]);
                decimal max = Convert.ToDecimal(r["Max"]);
                if (dev && (val < min - (max - min) || val > max + (max - min)))
                    anyCrit = true;
            }

            string state = anyCrit ? "Критическое" : (anyDev ? "Отклонение" : "Норма");
            lblSummary.Text = $"Итоговое состояние: {state} | Позиций: {currentItems.Rows.Count}";
            lblSummary.ForeColor = anyCrit ? Color.Red : (anyDev ? Color.DarkOrange : Color.Green);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || currentItems.Rows.Count == 0)
            {
                MessageBox.Show("Выберите пациента и добавьте хотя бы один показатель.");
                return;
            }

            string state = lblSummary.Text.Contains("Критическое") ? "Критическое"
                         : lblSummary.Text.Contains("Отклонение") ? "Отклонение" : "Норма";

            var m = new Measurement
            {
                Id = DataStore.NextMeasurementId,
                DateTime = DateTime.Now,
                State = state,
                PatientId = Convert.ToInt32(cmbPatient.SelectedValue),
                UserId = Program.CurrentUser.Id
            };

            foreach (DataRow r in currentItems.Rows)
            {
                m.Results.Add(new MeasurementResult
                {
                    IndicatorId = Convert.ToInt32(r["IndicatorId"]),
                    Value = Convert.ToDecimal(r["Значение"]),
                    Deviation = Convert.ToBoolean(r["Отклонение"])
                });
            }

            DataStore.Measurements.Add(m);
            MessageBox.Show("Измерение успешно сохранено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            InitTable();
        }
    }

    // ===================== ОТЧЕТЫ =====================

    public class ReportsForm : Form
    {
        private ComboBox cmbReport;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnBuild, btnExport;
        private DataGridView dgv;
        private DataTable currentReport;

        public ReportsForm()
        {
            Text = "Формирование отчетов";
            Size = new Size(850, 520);
            StartPosition = FormStartPosition.CenterParent;

            var l1 = new Label { Text = "Отчет:", Left = 15, Top = 20, Width = 60 };
            cmbReport = new ComboBox { Left = 80, Top = 17, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReport.Items.AddRange(new object[] {
                "Динамика показателей за период",
                "Критические отклонения",
                "Сводка по отделению / палатам"
            });
            cmbReport.SelectedIndex = 0;

            var l2 = new Label { Text = "С:", Left = 380, Top = 20, Width = 20 };
            dtpFrom = new DateTimePicker { Left = 405, Top = 17, Width = 120, Format = DateTimePickerFormat.Short };
            dtpFrom.Value = DateTime.Today.AddDays(-7);

            var l3 = new Label { Text = "По:", Left = 535, Top = 20, Width = 25 };
            dtpTo = new DateTimePicker { Left = 565, Top = 17, Width = 120, Format = DateTimePickerFormat.Short };

            btnBuild = new Button { Text = "Сформировать", Left = 15, Top = 55, Width = 150, Height = 32 };
            btnExport = new Button { Text = "Экспорт в Excel (CSV)", Left = 175, Top = 55, Width = 180, Height = 32 };

            dgv = new DataGridView { Left = 15, Top = 100, Width = 800, Height = 360, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            btnBuild.Click += BtnBuild_Click;
            btnExport.Click += BtnExport_Click;

            Controls.AddRange(new Control[] { l1, cmbReport, l2, dtpFrom, l3, dtpTo, btnBuild, btnExport, dgv });
        }

        private void BtnBuild_Click(object sender, EventArgs e)
        {
            if (cmbReport.SelectedIndex == 0) BuildDynamics();
            else if (cmbReport.SelectedIndex == 1) BuildCritical();
            else BuildSummary();
            dgv.DataSource = currentReport;
        }

        private void BuildDynamics()
        {
            currentReport = new DataTable();
            currentReport.Columns.Add("Пациент", typeof(string));
            currentReport.Columns.Add("Дата", typeof(DateTime));
            currentReport.Columns.Add("Показатель", typeof(string));
            currentReport.Columns.Add("Значение", typeof(decimal));
            currentReport.Columns.Add("Ед.изм", typeof(string));
            currentReport.Columns.Add("Отклонение", typeof(string));

            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1);

            foreach (var m in DataStore.Measurements.Where(x => x.DateTime >= from && x.DateTime < to).OrderByDescending(x => x.DateTime))
            {
                var p = DataStore.Patients.FirstOrDefault(x => x.Id == m.PatientId);
                foreach (var r in m.Results)
                {
                    var ind = DataStore.Indicators.FirstOrDefault(i => i.Id == r.IndicatorId);
                    currentReport.Rows.Add(p?.Fio, m.DateTime, ind?.Name, r.Value, ind?.Unit, r.Deviation ? "Да" : "Нет");
                }
            }
        }

        private void BuildCritical()
        {
            currentReport = new DataTable();
            currentReport.Columns.Add("Пациент", typeof(string));
            currentReport.Columns.Add("Палата", typeof(string));
            currentReport.Columns.Add("Дата", typeof(DateTime));
            currentReport.Columns.Add("Показатель", typeof(string));
            currentReport.Columns.Add("Значение", typeof(decimal));
            currentReport.Columns.Add("Мин", typeof(decimal));
            currentReport.Columns.Add("Макс", typeof(decimal));
            currentReport.Columns.Add("Состояние", typeof(string));

            foreach (var m in DataStore.Measurements.Where(x => x.State != "Норма").OrderByDescending(x => x.DateTime))
            {
                var p = DataStore.Patients.FirstOrDefault(x => x.Id == m.PatientId);
                foreach (var r in m.Results.Where(r => r.Deviation))
                {
                    var ind = DataStore.Indicators.FirstOrDefault(i => i.Id == r.IndicatorId);
                    currentReport.Rows.Add(p?.Fio, p?.Ward, m.DateTime, ind?.Name, r.Value, ind?.Min, ind?.Max, m.State);
                }
            }
        }

        private void BuildSummary()
        {
            currentReport = new DataTable();
            currentReport.Columns.Add("Палата", typeof(string));
            currentReport.Columns.Add("Пациентов", typeof(int));
            currentReport.Columns.Add("Измерений", typeof(int));
            currentReport.Columns.Add("Критических", typeof(int));
            currentReport.Columns.Add("Отклонений", typeof(int));

            foreach (var g in DataStore.Patients.GroupBy(p => p.Ward).OrderBy(g => g.Key))
            {
                var pids = g.Select(p => p.Id).ToList();
                var ms = DataStore.Measurements.Where(m => pids.Contains(m.PatientId)).ToList();
                currentReport.Rows.Add(
                    g.Key,
                    g.Count(),
                    ms.Count,
                    ms.Count(m => m.State == "Критическое"),
                    ms.Count(m => m.State == "Отклонение"));
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (currentReport == null || currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчет.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = "report.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < currentReport.Columns.Count; i++)
                    {
                        sb.Append(currentReport.Columns[i].ColumnName);
                        if (i < currentReport.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in currentReport.Rows)
                    {
                        for (int i = 0; i < currentReport.Columns.Count; i++)
                        {
                            sb.Append(row[i]?.ToString()?.Replace(";", ","));
                            if (i < currentReport.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Отчет экспортирован.", "Готово");
                }
            }
        }
    }

    // ===================== КРИТИЧЕСКИЕ ОТКЛОНЕНИЯ =====================

    public class AlertsForm : Form
    {
        private DataGridView dgv;
        private Button btnProcess, btnRefresh, btnClose;

        public AlertsForm()
        {
            Text = "Критические отклонения (оповещения)";
            Size = new Size(850, 480);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 15, Top = 15, Width = 800, Height = 280, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

            var lblWarn = new Label
            {
                Left = 15, Top = 305, Width = 800, Height = 25,
                Text = "Внимание! Обнаружены критические отклонения. Требуется реакция врача.",
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnProcess = new Button { Text = "Обработать (закрыть оповещение)", Left = 15, Top = 345, Width = 240, Height = 35 };
            btnRefresh = new Button { Text = "Обновить", Left = 270, Top = 345, Width = 120, Height = 35 };
            btnClose = new Button { Text = "Закрыть", Left = 405, Top = 345, Width = 120, Height = 35 };

            btnProcess.Click += BtnProcess_Click;
            btnRefresh.Click += (s, e) => LoadAlerts();
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { dgv, lblWarn, btnProcess, btnRefresh, btnClose });
            LoadAlerts();
        }

        private void LoadAlerts()
        {
            var dt = new DataTable();
            dt.Columns.Add("measurementId", typeof(int));
            dt.Columns.Add("Пациент", typeof(string));
            dt.Columns.Add("Палата", typeof(string));
            dt.Columns.Add("Показатель", typeof(string));
            dt.Columns.Add("Значение", typeof(decimal));
            dt.Columns.Add("Дата", typeof(DateTime));
            dt.Columns.Add("Состояние", typeof(string));

            foreach (var m in DataStore.Measurements.Where(x => x.State != "Норма").OrderByDescending(x => x.DateTime))
            {
                var p = DataStore.Patients.FirstOrDefault(x => x.Id == m.PatientId);
                foreach (var r in m.Results.Where(r => r.Deviation))
                {
                    var ind = DataStore.Indicators.FirstOrDefault(i => i.Id == r.IndicatorId);
                    dt.Rows.Add(m.Id, p?.Fio, p?.Ward, ind?.Name, r.Value, m.DateTime, m.State);
                }
            }

            dgv.DataSource = dt;
            dgv.Columns["measurementId"].Visible = false;
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int measId = Convert.ToInt32(dgv.CurrentRow.Cells["measurementId"].Value);

            var result = MessageBox.Show("Закрыть оповещение и перевести измерение в состояние «Норма»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                var m = DataStore.Measurements.FirstOrDefault(x => x.Id == measId);
                if (m != null) m.State = "Норма";
                LoadAlerts();
            }
        }
    }
}