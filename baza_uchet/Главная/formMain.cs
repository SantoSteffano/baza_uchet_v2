using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formMain : Form
    {
        private readonly TextBox _searchText = new()
        {
            Name = "searchText", Dock = DockStyle.Fill, MaxLength = 200,
            PlaceholderText = "ФИО, телефон или номер дела"
        };
        private readonly ComboBox _citizenshipFilter = new()
        {
            Name = "citizenshipFilter", Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 360
        };
        private readonly Button _searchButton = new() { Name = "searchButton", Text = "Поиск", Dock = DockStyle.Fill };
        private readonly Button _clearButton = new() { Name = "clearButton", Text = "Очистить", Dock = DockStyle.Fill };
        private readonly Label _searchStatus = new() { AutoSize = true, ForeColor = GridStyle.HeaderText };
        private string _appliedSearch = "";
        private int? _appliedCitizenshipId;

        public formMain()
        {
            InitializeComponent();
            InitializeSearch();
            GridStyle.ApplyCardGrid(dataGridView1);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.GridColor = Color.FromArgb(142, 166, 153);
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "ID", DataPropertyName = "ID", Visible = false },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "НомерДела", HeaderText = "№ дела", MinimumWidth = 100, FillWeight = 20 },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "Фамилия", HeaderText = "Фамилия", MinimumWidth = 110, FillWeight = 28 },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "Имя", HeaderText = "Имя", MinimumWidth = 95, FillWeight = 23 },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "Отчество", HeaderText = "Отчество", MinimumWidth = 110, FillWeight = 28 },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "ДатаРождения", HeaderText = "Дата рождения", MinimumWidth = 110, FillWeight = 23,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
                },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "Телефон", HeaderText = "Телефон", MinimumWidth = 130, FillWeight = 28 },
                new DataGridViewTextBoxColumn
                    { DataPropertyName = "Гражданство", HeaderText = "Гражданство", MinimumWidth = 150, FillWeight = 40 });
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyAccentButton(btnAdd);

            btnAdd.Click += btnAdd_Click;
            btnPrint.Click += (_, _) =>
            {
                using var reports = new formReports();
                FormNavigation.ShowDialog(this, reports);
            };
        }

        private void InitializeSearch()
        {
            MinimumSize = new Size(980, 480);
            var filters = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(12, 32), Size = new Size(ClientSize.Width - 24, 88),
                ColumnCount = 4, RowCount = 3, TabIndex = 0
            };
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            filters.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filters.Controls.Add(new Label { Text = "Поиск по ФИО, телефону и номеру дела", AutoSize = true }, 0, 0);
            filters.Controls.Add(new Label { Text = "Гражданство", AutoSize = true }, 1, 0);
            filters.Controls.Add(_searchText, 0, 1);
            filters.Controls.Add(_citizenshipFilter, 1, 1);
            filters.Controls.Add(_searchButton, 2, 1);
            filters.Controls.Add(_clearButton, 3, 1);
            filters.Controls.Add(_searchStatus, 0, 2);
            filters.SetColumnSpan(_searchStatus, 4);
            _searchText.TabIndex = 0;
            _citizenshipFilter.TabIndex = 1;
            _searchButton.TabIndex = 2;
            _clearButton.TabIndex = 3;
            dataGridView1.TabIndex = 1;
            btnAdd.TabIndex = 2;
            btnPrint.TabIndex = 3;
            btnDelete.TabIndex = 4;
            btnExit.TabIndex = 5;
            GridStyle.ApplyAccentButton(_searchButton);
            _searchButton.Click += (_, _) =>
            {
                _appliedSearch = _searchText.Text.Trim();
                _appliedCitizenshipId = _citizenshipFilter.SelectedValue is int id && id != 0 ? id : null;
                LoadStudents();
            };
            _clearButton.Click += (_, _) =>
            {
                _searchText.Clear();
                if (_citizenshipFilter.Items.Count > 0)
                    _citizenshipFilter.SelectedIndex = 0;
                _appliedSearch = "";
                _appliedCitizenshipId = null;
                LoadStudents();
                _searchText.Focus();
            };
            _searchText.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _searchButton.PerformClick();
                }
            };
            Controls.Add(filters);
        }
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var card = new formStudentCard();
            FormNavigation.ShowDialog(this, card);
            if (card.HasSavedStudent)
                LoadStudents();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void formMain_Load(object sender, EventArgs e)
        {
            LoadCitizenshipFilter();
            LoadStudents();
        }

        private void LoadCitizenshipFilter()
        {
            try
            {
                int selectedId = _citizenshipFilter.SelectedValue is int id ? id : 0;
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var adapter = new SqlDataAdapter(
                    "SELECT ID, [Название] FROM dbo.[Гражданство] ORDER BY [Название], ID", connection);
                var countries = new DataTable();
                adapter.Fill(countries);
                var all = countries.NewRow();
                all["ID"] = 0;
                all["Название"] = "Все гражданства";
                countries.Rows.InsertAt(all, 0);
                _citizenshipFilter.DisplayMember = "Название";
                _citizenshipFilter.ValueMember = "ID";
                _citizenshipFilter.DataSource = countries;
                _citizenshipFilter.SelectedValue = selectedId;
                if (_citizenshipFilter.SelectedIndex < 0)
                    _citizenshipFilter.SelectedIndex = 0;
                if (_appliedCitizenshipId.HasValue && countries.Rows.Cast<DataRow>()
                    .All(row => row.Field<int>("ID") != _appliedCitizenshipId.Value))
                    _appliedCitizenshipId = null;
            }
            catch (SqlException error)
            {
                MessageBox.Show(this, $"Не удалось загрузить список гражданств. Код SQL — {error.Number}.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadStudents()
        {
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand { Connection = connection };
                var conditions = new List<string>();
                if (_appliedCitizenshipId is int citizenshipId)
                {
                    conditions.Add("с.[ГражданствоId] = @citizenship");
                    command.Parameters.Add("@citizenship", SqlDbType.Int).Value = citizenshipId;
                }
                string[] words = _appliedSearch.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                for (int index = 0; index < words.Length; index++)
                {
                    string word = words[index];
                    string pattern = "@text" + index;
                    string phonePattern = "@phone" + index;
                    command.Parameters.Add(pattern, SqlDbType.NVarChar, 402).Value = ContainsPattern(word);
                    bool phonePart = word.Any(char.IsDigit) &&
                        word.All(character => char.IsDigit(character) || character is '+' or '-' or '(' or ')' or '.');
                    string phone = phonePart ? new string(word.Where(char.IsDigit).ToArray()) : word;
                    command.Parameters.Add(phonePattern, SqlDbType.NVarChar, 402).Value = ContainsPattern(phone);
                    conditions.Add($@"(
                        CONCAT(с.[Фамилия], N' ', с.[Имя], N' ', с.[Отчество]) COLLATE Cyrillic_General_100_CI_AI LIKE {pattern} ESCAPE N'\'
                        OR с.[НомерДела] COLLATE Cyrillic_General_100_CI_AI LIKE {pattern} ESCAPE N'\'
                        OR с.[Телефон] LIKE {pattern} ESCAPE N'\'
                        OR REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
                            с.[Телефон], N'+', N''), N'-', N''), N'(', N''), N')', N''), N' ', N''), NCHAR(160), N''), N'.', N'')
                            LIKE {phonePattern} ESCAPE N'\')");
                }
                string where = conditions.Count == 0 ? "" : "WHERE " + string.Join(" AND ", conditions);
                command.CommandText = @"
                    SELECT с.ID, с.[НомерДела], с.[Фамилия], с.[Имя], с.[Отчество],
                        с.[ДатаРождения], с.[Телефон], г.[Название] AS [Гражданство]
                    FROM Студенты с
                    LEFT JOIN dbo.[Гражданство] г ON г.ID = с.[ГражданствоId] "
                    + where + " ORDER BY с.ID DESC";
                using var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
                _searchStatus.Text = table.Rows.Count == 0
                    ? "Ничего не найдено. Измените условия поиска."
                    : $"Найдено записей — {table.Rows.Count}";
            }
            catch (SqlException error)
            {
                _searchStatus.Text = "Не удалось обновить результаты поиска.";
                MessageBox.Show(this, $"Не удалось загрузить список абитуриентов. Код SQL — {error.Number}.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string ContainsPattern(string text) =>
            "%" + text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[") + "%";

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void подразделенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formDepartments();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void направленияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formDirections();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void профилиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formProfiles();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void годыНабораToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formAdmissionYears();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void языкиИзученияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formLanguages();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void предметыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new formCourseLookup(CourseLookup.Subjects);
            FormNavigation.ShowDialog(this, form);
        }

        private void сметыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new formCourseLookup(CourseLookup.Estimates);
            FormNavigation.ShowDialog(this, form);
        }

        private void гражданствоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formCitizenships();
            FormNavigation.ShowDialog(this, form);
            LoadCitizenshipFilter();
            LoadStudents();
        }

        private void документыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new formDocuments();
            FormNavigation.ShowDialog(this, form);
            LoadStudents();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int studentId = (int)dataGridView1.Rows[e.RowIndex].Cells["ID"].Value;

            using var card = new formStudentCard(studentId);
            FormNavigation.ShowDialog(this, card);
            if (card.HasSavedStudent)
                LoadStudents();
        }
    }
}
