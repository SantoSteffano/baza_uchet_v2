using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formMain : Form
    {
        public formMain()
        {
            InitializeComponent();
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
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var adapter = new SqlDataAdapter(@"
                    SELECT с.ID, с.[НомерДела], с.[Фамилия], с.[Имя], с.[Отчество],
                        с.[ДатаРождения], с.[Телефон], г.[Название] AS [Гражданство]
                    FROM Студенты с
                    LEFT JOIN dbo.[Гражданство] г ON г.ID = с.[ГражданствоId]
                    ORDER BY с.ID DESC", connection);
                var table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
            catch (SqlException error)
            {
                MessageBox.Show(this, $"Не удалось загрузить список абитуриентов. Код SQL — {error.Number}.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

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
