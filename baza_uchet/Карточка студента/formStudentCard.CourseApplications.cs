using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formStudentCard
    {
        private readonly DataGridView _courseApplications = new();
        private readonly Button _editCourseApplication = new() { Text = "Открыть", AutoSize = true, Enabled = false };

        private void InitializeCourseApplications()
        {
            GridStyle.ApplyGrid(_courseApplications);
            _courseApplications.Dock = DockStyle.Fill;
            _courseApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "ID", HeaderText = "Номер", FillWeight = 18 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "Дата", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }, FillWeight = 25 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Курсы", FillWeight = 100 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 35 });
            _courseApplications.CurrentCellChanged += (_, _) =>
                _editCourseApplication.Enabled = SelectedCourseApplicationId.HasValue;
            _courseApplications.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && SelectedCourseApplicationId is int applicationId)
                    OpenCourseApplication(applicationId);
            };

            var add = new Button { Text = "Добавить заявку", AutoSize = true };
            GridStyle.ApplyAccentButton(add);
            add.Click += (_, _) => OpenCourseApplication();
            _editCourseApplication.Click += (_, _) =>
            {
                if (SelectedCourseApplicationId is int applicationId)
                    OpenCourseApplication(applicationId);
            };

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            actions.Controls.AddRange(new Control[] { add, _editCourseApplication });
            tabPage4.Padding = new Padding(10);
            tabPage4.Controls.Add(_courseApplications);
            tabPage4.Controls.Add(actions);
            tabControl1.Selected += (_, e) =>
            {
                if (e.TabPage == tabPage4)
                    LoadCourseApplications();
            };
        }

        private int? SelectedCourseApplicationId => _courseApplications.CurrentRow?.Cells["ID"].Value is int id ? id : null;

        private void OpenCourseApplication(int? applicationId = null)
        {
            if (_studentId is not int studentId)
            {
                MessageBox.Show(this, "Сначала сохраните карточку абитуриента.", "Заявки на курсы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var editor = new formCourseApplication(studentId, applicationId);
            if (editor.ShowDialog(this) == DialogResult.OK)
                LoadCourseApplications();
        }

        private void LoadCourseApplications()
        {
            if (_studentId is not int studentId)
                return;

            _courseApplications.Rows.Clear();
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(@"
                    SELECT з.ID, з.[ДатаСоздания], з.[Статус], к.[Название]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    LEFT JOIN dbo.[КурсыЗаявки] с ON с.[ЗаявкаId] = з.ID
                    LEFT JOIN dbo.[ПодготовительныеКурсы] к ON к.ID = с.[КурсId]
                    WHERE з.[СтудентId] = @studentId
                    ORDER BY з.ID DESC, к.[Название]", connection);
                command.Parameters.Add("@studentId", SqlDbType.Int).Value = studentId;
                using var adapter = new SqlDataAdapter(command);
                var table = new DataTable();
                adapter.Fill(table);

                foreach (var rows in table.AsEnumerable().GroupBy(row => row.Field<int>("ID")))
                {
                    var application = rows.First();
                    var courses = rows.Select(row => row.Field<string>("Название")).OfType<string>();
                    _courseApplications.Rows.Add(rows.Key, application["ДатаСоздания"],
                        string.Join(", ", courses), application["Статус"]);
                }
            }
            catch (SqlException exception) when (exception.Number == 208)
            {
                MessageBox.Show(this, "Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.",
                    "Заявки на курсы", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось загрузить заявки на курсы.", "Заявки на курсы",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
