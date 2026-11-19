using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formDocumentDetail : Form
    {
        private readonly int _studentId;
        private readonly int? _presetGroupId;
        private readonly int? _documentId;

        public formDocumentDetail(int studentId, int? groupId, int? documentId)
        {
            InitializeComponent();
            _studentId = studentId;
            _presetGroupId = groupId;
            _documentId = documentId;
            InitializeDocumentLayout();
        }

        private void InitializeDocumentLayout()
        {
            Text = _documentId.HasValue ? "Документ" : "Добавить документ";
            ClientSize = new Size(595, 480);
            BackColor = GridStyle.PageBack;
            Padding = new Padding(12);
            var category = new GroupBox
                { Text = "Категория документа", AutoSize = true, Dock = DockStyle.Top };
            var details = new GroupBox
                { Text = "Реквизиты документа", AutoSize = true, Dock = DockStyle.Top };
            GridStyle.FillFieldSection(category, 152, (lblGroup, cmbGroup), (lblDocType, cmbDocType));
            GridStyle.FillFieldSection(details, 152, (lblSeries, txtSeries), (lblNumber, txtNumber),
                (lblDate, dtpDate), (lblIssuedBy, txtIssuedBy), (lblDeptCode, txtDeptCode),
                (lblIssuePlace, txtIssuePlace), (lblStatus, cmbStatus));
            txtSeries.MaximumSize = new Size(150, 0);
            txtNumber.MaximumSize = new Size(200, 0);
            dtpDate.MaximumSize = new Size(135, 0);
            txtDeptCode.MaximumSize = new Size(150, 0);
            cmbStatus.MaximumSize = new Size(200, 0);
            var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            body.Controls.Add(details);
            body.Controls.Add(category);

            var actions = new FlowLayoutPanel
                { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            GridStyle.ApplyAccentButton(btnSave, GridStyle.ApplicationAccent);
            actions.Controls.Add(btnSave);
            actions.Controls.Add(btnCancel);
            Controls.Add(body);
            Controls.Add(actions);
            ApplyGroupLayout(0);
        }

        private void formDocumentDetail_Load(object sender, EventArgs e)
        {
            LoadGroups();

            lblStatus.Visible = cmbStatus.Visible = _documentId.HasValue;

            if (_documentId.HasValue)
            {
                cmbGroup.Enabled = false;
                cmbGroup.SelectedValue = _presetGroupId!.Value;
                LoadDocument();
            }
            else if (_presetGroupId.HasValue)
            {
                cmbGroup.SelectedValue = _presetGroupId.Value;
            }
        }

        private void LoadGroups()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            new SqlDataAdapter("SELECT * FROM ТипДокументов", connection).Fill(table);

            cmbGroup.DisplayMember = "Название";
            cmbGroup.ValueMember = "ID";
            cmbGroup.DataSource = table;
            cmbGroup.SelectedIndex = -1;
        }

        private void cmbGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue is not int groupId)
            {
                cmbDocType.Enabled = false;
                ApplyGroupLayout(0);
                return;
            }

            ApplyGroupLayout(groupId);
            LoadDocTypes(groupId);
            cmbDocType.Enabled = true;
        }

        private void ApplyGroupLayout(int groupId)
        {
            bool isIdentity = groupId == 1;

            lblIssuedBy.Visible = txtIssuedBy.Visible = isIdentity;
            lblDeptCode.Visible = txtDeptCode.Visible = isIdentity;
            lblIssuePlace.Visible = txtIssuePlace.Visible = isIdentity;
        }

        private void LoadDocTypes(int groupId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            var command = new SqlCommand("SELECT * FROM ВидыДокументов WHERE ТипДокументаId = @groupId", connection);
            command.Parameters.AddWithValue("@groupId", groupId);
            new SqlDataAdapter(command).Fill(table);

            cmbDocType.DisplayMember = "Название";
            cmbDocType.ValueMember = "ID";
            cmbDocType.DataSource = table;
            cmbDocType.SelectedIndex = -1;
        }

        private static string TableName(int groupId) => groupId switch
        {
            1 => "ДокументыЛичности",
            2 => "ДокументыОбОбразовании",
            _ => "ДокументыАбитуриента"
        };

        private void LoadDocument()
        {
            int groupId = _presetGroupId!.Value;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand($"SELECT * FROM {TableName(groupId)} WHERE ID = @id", connection);
            command.Parameters.AddWithValue("@id", _documentId!.Value);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return;

            if (reader["ВидДокументаId"] != DBNull.Value)
                cmbDocType.SelectedValue = (int)reader["ВидДокументаId"];

            txtSeries.Text = reader["Серия"].ToString();
            txtNumber.Text = reader["Номер"].ToString();

            if (reader["ДатаВыдачи"] != DBNull.Value)
                dtpDate.Value = (DateTime)reader["ДатаВыдачи"];

            if (groupId == 1)
            {
                txtIssuedBy.Text = reader["КемВыдан"].ToString();
                txtDeptCode.Text = reader["КодПодразделения"].ToString();
                txtIssuePlace.Text = reader["МестоВыдачи"].ToString();
            }

            int status = (byte)reader["Статус"];
            cmbStatus.SelectedIndex = status - 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbGroup.SelectedValue is not int groupId)
            {
                MessageBox.Show(this, "Выберите группу документа.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbDocType.SelectedValue is not int docTypeId)
            {
                MessageBox.Show(this, "Выберите вид документа.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int status = _documentId.HasValue
                ? (cmbStatus.SelectedIndex < 0 ? 1 : cmbStatus.SelectedIndex + 1)
                : 3;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();

            SqlCommand command;
            string tableName = TableName(groupId);

            if (_documentId.HasValue)
            {
                string extraSet = groupId == 1
                    ? ", КемВыдан = @issuedBy, КодПодразделения = @deptCode, МестоВыдачи = @issuePlace"
                    : "";

                command = new SqlCommand($@"
                    UPDATE {tableName} SET
                        ВидДокументаId = @docTypeId,
                        Серия = @series,
                        Номер = @number,
                        ДатаВыдачи = @date,
                        Статус = @status
                        {extraSet}
                    WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", _documentId.Value);
            }
            else if (groupId == 1)
            {
                command = new SqlCommand(@"
                    INSERT INTO ДокументыЛичности
                        (СтудентId, ВидДокументаId, Серия, Номер, ДатаВыдачи, КемВыдан, КодПодразделения, МестоВыдачи, Статус)
                    VALUES
                        (@studentId, @docTypeId, @series, @number, @date, @issuedBy, @deptCode, @issuePlace, @status)", connection);
                command.Parameters.AddWithValue("@studentId", _studentId);
            }
            else
            {
                command = new SqlCommand($@"
                    INSERT INTO {tableName}
                        (СтудентId, ВидДокументаId, Серия, Номер, ДатаВыдачи, Статус)
                    VALUES
                        (@studentId, @docTypeId, @series, @number, @date, @status)", connection);
                command.Parameters.AddWithValue("@studentId", _studentId);
            }

            command.Parameters.AddWithValue("@docTypeId", docTypeId);
            command.Parameters.AddWithValue("@series", string.IsNullOrWhiteSpace(txtSeries.Text) ? (object)DBNull.Value : txtSeries.Text.Trim());
            command.Parameters.AddWithValue("@number", string.IsNullOrWhiteSpace(txtNumber.Text) ? (object)DBNull.Value : txtNumber.Text.Trim());
            command.Parameters.AddWithValue("@date", dtpDate.Value.Date);
            command.Parameters.AddWithValue("@status", status);

            if (groupId == 1)
            {
                command.Parameters.AddWithValue("@issuedBy", string.IsNullOrWhiteSpace(txtIssuedBy.Text) ? (object)DBNull.Value : txtIssuedBy.Text.Trim());
                command.Parameters.AddWithValue("@deptCode", string.IsNullOrWhiteSpace(txtDeptCode.Text) ? (object)DBNull.Value : txtDeptCode.Text.Trim());
                command.Parameters.AddWithValue("@issuePlace", string.IsNullOrWhiteSpace(txtIssuePlace.Text) ? (object)DBNull.Value : txtIssuePlace.Text.Trim());
            }

            command.ExecuteNonQuery();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
