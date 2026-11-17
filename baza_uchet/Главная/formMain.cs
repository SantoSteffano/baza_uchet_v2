using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formMain : Form
    {
        public formMain()
        {
            InitializeComponent();
            GridStyle.ApplyGrid(dataGridView1);

            btnAdd.Click += btnAdd_Click;
        }
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var card = new formStudentCard();
            card.ShowDialog(this);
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
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter(@"
                SELECT с.ID, с.Имя, с.Фамилия, с.Отчество, п.Название AS [Программа обучения]
                FROM Студенты с
                LEFT JOIN [Программы обучения] п ON с.ProgramId = п.ID", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dataGridView1.DataSource = table;

            GridStyle.ShrinkIdColumn(dataGridView1);
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void подразделенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formDepartments();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void направленияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formDirections();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void профилиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formProfiles();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void годыНабораToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formAdmissionYears();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void языкиИзученияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formLanguages();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void подготовительныеКурсыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new formPreparatoryCourses();
            form.ShowDialog(this);
        }

        private void предметыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new formCourseLookup(CourseLookup.Subjects);
            form.ShowDialog(this);
        }

        private void сметыToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new formCourseLookup(CourseLookup.Estimates);
            form.ShowDialog(this);
        }

        private void гражданствоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formCitizenships();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void документыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new formDocuments();
            form.ShowDialog();
            LoadStudents();
            this.Show();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int studentId = (int)dataGridView1.Rows[e.RowIndex].Cells["ID"].Value;

            this.Hide();
            var card = new formStudentCard(studentId);
            card.ShowDialog();
            LoadStudents();
            this.Show();
        }
    }
}
