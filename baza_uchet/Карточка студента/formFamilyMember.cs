using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formFamilyMember : Form
    {
        private readonly int _studentId;
        private readonly int? _familyMemberId;

        public formFamilyMember(int studentId, int? familyMemberId)
        {
            InitializeComponent();
            _studentId = studentId;
            _familyMemberId = familyMemberId;
            InitializeFamilyLayout();
        }

        private void InitializeFamilyLayout()
        {
            Text = _familyMemberId.HasValue ? "Родственник" : "Добавить родственника";
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyAccentButton(btnSave, GridStyle.ApplicationAccent);
            tabDocuments.BackColor = Color.White;
            tabAddress.BackColor = GridStyle.PageBack;
            grpAddress.BackColor = GridStyle.HeaderBack;
            grpAddressFact.BackColor = Color.White;
            lblRole.Text = "Кем приходится";
            lblDocType.Text = "Вид документа";

            var identity = new GroupBox { Text = "Фамилия, имя, отчество", Dock = DockStyle.Fill };
            var details = new GroupBox { Text = "Данные родственника", Dock = DockStyle.Fill };
            GridStyle.FillFieldSection(identity, 82, (lblSurname, txtSurname),
                (lblFirstName, txtFirstName), (lblPatronymic, txtPatronymic));
            GridStyle.FillFieldSection(details, 117, (lblRole, cmbRole),
                (lblPhone, txtPhone), (lblFullName, txtFullName));
            var personal = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(14, 10), Size = new Size(600, 136), ColumnCount = 2, RowCount = 1
            };
            personal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            personal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            personal.Controls.Add(identity, 0, 0);
            personal.Controls.Add(details, 1, 0);
            tabControl1.Top = 156;
            tabControl1.Height = 448;
            Controls.Add(personal);
        }

        private void formFamilyMember_Load(object sender, EventArgs e)
        {
            LoadLookups();

            if (_familyMemberId.HasValue)
            {
                LoadFamilyMember();
            }
        }

        private void LoadLookups()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);

            var citizenships = new DataTable();
            new SqlDataAdapter("SELECT * FROM Гражданство", connection).Fill(citizenships);
            cmbCitizenship.DisplayMember = "Название";
            cmbCitizenship.ValueMember = "ID";
            cmbCitizenship.DataSource = citizenships;
            cmbCitizenship.SelectedIndex = -1;

            var docTypes = new DataTable();
            new SqlDataAdapter("SELECT * FROM ВидыДокументов WHERE ТипДокументаId = 1", connection).Fill(docTypes);
            cmbDocType.DisplayMember = "Название";
            cmbDocType.ValueMember = "ID";
            cmbDocType.DataSource = docTypes;
            cmbDocType.SelectedIndex = -1;
        }

        private void NameField_TextChanged(object sender, EventArgs e)
        {
            txtFullName.Text = string.Join(" ",
                new[] { txtSurname.Text.Trim(), txtFirstName.Text.Trim(), txtPatronymic.Text.Trim() }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        private void chkAddressSame_CheckedChanged(object sender, EventArgs e)
        {
            bool differs = !chkAddressSame.Checked;
            grpAddressFact.Visible = differs;
            lblFullAddressActual.Visible = differs;
            txtFullAddressActual.Visible = differs;
        }

        private void chkKladr_CheckedChanged(object sender, EventArgs e)
        {
            bool viaKladr = chkKladr.Checked;
            txtRegion.ReadOnly = viaKladr;
            txtCity.ReadOnly = viaKladr;
            txtStreet.ReadOnly = viaKladr;
            btnPickAddress.Enabled = viaKladr;
        }

        private void btnPickAddress_Click(object sender, EventArgs e)
        {
            using var dialog = new formKladrPicker();
            if (FormNavigation.ShowDialog(this, dialog) != DialogResult.OK) return;

            txtRegion.Text = dialog.SelectedRegion;
            txtCity.Text = dialog.SelectedCity;
            txtStreet.Text = dialog.SelectedStreet;
        }

        private void chkKladrFact_CheckedChanged(object sender, EventArgs e)
        {
            bool viaKladr = chkKladrFact.Checked;
            txtRegionFact.ReadOnly = viaKladr;
            txtCityFact.ReadOnly = viaKladr;
            txtStreetFact.ReadOnly = viaKladr;
            btnPickAddressFact.Enabled = viaKladr;
        }

        private void btnPickAddressFact_Click(object sender, EventArgs e)
        {
            using var dialog = new formKladrPicker();
            if (FormNavigation.ShowDialog(this, dialog) != DialogResult.OK) return;

            txtRegionFact.Text = dialog.SelectedRegion;
            txtCityFact.Text = dialog.SelectedCity;
            txtStreetFact.Text = dialog.SelectedStreet;
        }

        private void AddressReg_TextChanged(object sender, EventArgs e)
        {
            txtFullAddressReg.Text = BuildFullAddressText(txtRegion.Text, txtCity.Text, txtStreet.Text, txtHouse.Text, txtLit.Text, txtApartment.Text);
        }

        private void AddressFact_TextChanged(object sender, EventArgs e)
        {
            txtFullAddressActual.Text = BuildFullAddressText(txtRegionFact.Text, txtCityFact.Text, txtStreetFact.Text, txtHouseFact.Text, txtLitFact.Text, txtApartmentFact.Text);
        }

        private static string BuildFullAddressText(string region, string city, string street, string house, string lit, string apartment)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(region)) parts.Add(region.Trim());
            if (!string.IsNullOrWhiteSpace(city)) parts.Add(city.Trim());
            if (!string.IsNullOrWhiteSpace(street)) parts.Add(street.Trim());

            if (!string.IsNullOrWhiteSpace(house))
            {
                string houseText = $"д. {house.Trim()}";
                if (!string.IsNullOrWhiteSpace(lit)) houseText += $" лит. {lit.Trim()}";
                parts.Add(houseText);
            }

            if (!string.IsNullOrWhiteSpace(apartment)) parts.Add($"кв. {apartment.Trim()}");

            return string.Join(", ", parts);
        }

        private void LoadFamilyMember()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand("SELECT * FROM СемьяСтудента WHERE ID = @id", connection);
            command.Parameters.AddWithValue("@id", _familyMemberId!.Value);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return;

            cmbRole.SelectedItem = reader["Роль"].ToString();
            txtSurname.Text = reader["Фамилия"].ToString();
            txtFirstName.Text = reader["Имя"].ToString();
            txtPatronymic.Text = reader["Отчество"].ToString();
            txtPhone.Text = reader["Телефон"].ToString();

            if (reader["ГражданствоId"] != DBNull.Value)
                cmbCitizenship.SelectedValue = (int)reader["ГражданствоId"];

            if (reader["ВидДокументаId"] != DBNull.Value)
                cmbDocType.SelectedValue = (int)reader["ВидДокументаId"];

            txtSeries.Text = reader["Серия"].ToString();
            txtNumber.Text = reader["Номер"].ToString();
            txtIssuedBy.Text = reader["КемВыдан"].ToString();

            if (reader["ДатаВыдачи"] != DBNull.Value)
                dtpIssueDate.Value = (DateTime)reader["ДатаВыдачи"];

            txtDeptCode.Text = reader["КодПодразделения"].ToString();
            txtBirthPlace.Text = reader["МестоРождения"].ToString();
            txtSnils.Text = reader["Снилс"].ToString();
            txtInn.Text = reader["Инн"].ToString();

            txtRegion.Text = reader["Регион"].ToString();
            txtCity.Text = reader["Город"].ToString();
            txtStreet.Text = reader["Улица"].ToString();
            txtHouse.Text = reader["Дом"].ToString();
            txtLit.Text = reader["Литера"].ToString();
            txtApartment.Text = reader["Квартира"].ToString();
            chkKladr.Checked = (bool)reader["ВводАдресаЧерезКладр"];

            txtRegionFact.Text = reader["РегионФакт"].ToString();
            txtCityFact.Text = reader["ГородФакт"].ToString();
            txtStreetFact.Text = reader["УлицаФакт"].ToString();
            txtHouseFact.Text = reader["ДомФакт"].ToString();
            txtLitFact.Text = reader["ЛитераФакт"].ToString();
            txtApartmentFact.Text = reader["КвартираФакт"].ToString();
            chkKladrFact.Checked = (bool)reader["ВводАдресаЧерезКладрФакт"];

            chkAddressSame.Checked = (bool)reader["СовпадаетСПропиской"];
            bool differs = !chkAddressSame.Checked;
            grpAddressFact.Visible = differs;
            lblFullAddressActual.Visible = differs;
            txtFullAddressActual.Visible = differs;
        }

        private bool ValidateRequiredFields()
        {
            var missing = new List<string>();

            if (cmbRole.SelectedItem == null) missing.Add("Роль");
            if (string.IsNullOrWhiteSpace(txtSurname.Text)) missing.Add("Фамилия");
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) missing.Add("Имя");

            if (missing.Count > 0)
            {
                MessageBox.Show(this,
                    "Не заполнены обязательные поля:\n" + string.Join("\n", missing),
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields()) return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();

            SqlCommand command;

            if (_familyMemberId.HasValue)
            {
                command = new SqlCommand(@"
                    UPDATE СемьяСтудента SET
                        Роль = @role,
                        Фамилия = @surname,
                        Имя = @firstName,
                        Отчество = @patronymic,
                        Телефон = @phone,
                        ГражданствоId = @citizenshipId,
                        ВидДокументаId = @docTypeId,
                        Серия = @series,
                        Номер = @number,
                        КемВыдан = @issuedBy,
                        ДатаВыдачи = @issueDate,
                        КодПодразделения = @deptCode,
                        МестоРождения = @birthPlace,
                        Снилс = @snils,
                        Инн = @inn,
                        Регион = @region,
                        Город = @city,
                        Улица = @street,
                        Дом = @house,
                        Литера = @lit,
                        Квартира = @apartment,
                        ВводАдресаЧерезКладр = @viaKladr,
                        СовпадаетСПропиской = @addressSame,
                        РегионФакт = @regionFact,
                        ГородФакт = @cityFact,
                        УлицаФакт = @streetFact,
                        ДомФакт = @houseFact,
                        ЛитераФакт = @litFact,
                        КвартираФакт = @apartmentFact,
                        ВводАдресаЧерезКладрФакт = @viaKladrFact
                    WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", _familyMemberId.Value);
            }
            else
            {
                command = new SqlCommand(@"
                    INSERT INTO СемьяСтудента
                        (СтудентId, Роль, Фамилия, Имя, Отчество, Телефон, ГражданствоId, ВидДокументаId, Серия, Номер, КемВыдан, ДатаВыдачи, КодПодразделения, МестоРождения, Снилс, Инн,
                         Регион, Город, Улица, Дом, Литера, Квартира, ВводАдресаЧерезКладр, СовпадаетСПропиской,
                         РегионФакт, ГородФакт, УлицаФакт, ДомФакт, ЛитераФакт, КвартираФакт, ВводАдресаЧерезКладрФакт)
                    VALUES
                        (@studentId, @role, @surname, @firstName, @patronymic, @phone, @citizenshipId, @docTypeId, @series, @number, @issuedBy, @issueDate, @deptCode, @birthPlace, @snils, @inn,
                         @region, @city, @street, @house, @lit, @apartment, @viaKladr, @addressSame,
                         @regionFact, @cityFact, @streetFact, @houseFact, @litFact, @apartmentFact, @viaKladrFact)", connection);
                command.Parameters.AddWithValue("@studentId", _studentId);
            }

            command.Parameters.AddWithValue("@role", cmbRole.SelectedItem!.ToString());
            command.Parameters.AddWithValue("@surname", txtSurname.Text.Trim());
            command.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
            command.Parameters.AddWithValue("@patronymic", string.IsNullOrWhiteSpace(txtPatronymic.Text) ? (object)DBNull.Value : txtPatronymic.Text.Trim());
            command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
            command.Parameters.AddWithValue("@citizenshipId", (object)cmbCitizenship.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@docTypeId", (object)cmbDocType.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@series", string.IsNullOrWhiteSpace(txtSeries.Text) ? (object)DBNull.Value : txtSeries.Text.Trim());
            command.Parameters.AddWithValue("@number", string.IsNullOrWhiteSpace(txtNumber.Text) ? (object)DBNull.Value : txtNumber.Text.Trim());
            command.Parameters.AddWithValue("@issuedBy", string.IsNullOrWhiteSpace(txtIssuedBy.Text) ? (object)DBNull.Value : txtIssuedBy.Text.Trim());
            command.Parameters.AddWithValue("@issueDate", dtpIssueDate.Value.Date);
            command.Parameters.AddWithValue("@deptCode", string.IsNullOrWhiteSpace(txtDeptCode.Text) ? (object)DBNull.Value : txtDeptCode.Text.Trim());
            command.Parameters.AddWithValue("@birthPlace", string.IsNullOrWhiteSpace(txtBirthPlace.Text) ? (object)DBNull.Value : txtBirthPlace.Text.Trim());
            command.Parameters.AddWithValue("@snils", string.IsNullOrWhiteSpace(txtSnils.Text) ? (object)DBNull.Value : txtSnils.Text.Trim());
            command.Parameters.AddWithValue("@inn", string.IsNullOrWhiteSpace(txtInn.Text) ? (object)DBNull.Value : txtInn.Text.Trim());
            command.Parameters.AddWithValue("@region", string.IsNullOrWhiteSpace(txtRegion.Text) ? (object)DBNull.Value : txtRegion.Text.Trim());
            command.Parameters.AddWithValue("@city", string.IsNullOrWhiteSpace(txtCity.Text) ? (object)DBNull.Value : txtCity.Text.Trim());
            command.Parameters.AddWithValue("@street", string.IsNullOrWhiteSpace(txtStreet.Text) ? (object)DBNull.Value : txtStreet.Text.Trim());
            command.Parameters.AddWithValue("@house", string.IsNullOrWhiteSpace(txtHouse.Text) ? (object)DBNull.Value : txtHouse.Text.Trim());
            command.Parameters.AddWithValue("@lit", string.IsNullOrWhiteSpace(txtLit.Text) ? (object)DBNull.Value : txtLit.Text.Trim());
            command.Parameters.AddWithValue("@apartment", string.IsNullOrWhiteSpace(txtApartment.Text) ? (object)DBNull.Value : txtApartment.Text.Trim());
            command.Parameters.AddWithValue("@viaKladr", chkKladr.Checked);
            command.Parameters.AddWithValue("@addressSame", chkAddressSame.Checked);
            command.Parameters.AddWithValue("@regionFact", string.IsNullOrWhiteSpace(txtRegionFact.Text) ? (object)DBNull.Value : txtRegionFact.Text.Trim());
            command.Parameters.AddWithValue("@cityFact", string.IsNullOrWhiteSpace(txtCityFact.Text) ? (object)DBNull.Value : txtCityFact.Text.Trim());
            command.Parameters.AddWithValue("@streetFact", string.IsNullOrWhiteSpace(txtStreetFact.Text) ? (object)DBNull.Value : txtStreetFact.Text.Trim());
            command.Parameters.AddWithValue("@houseFact", string.IsNullOrWhiteSpace(txtHouseFact.Text) ? (object)DBNull.Value : txtHouseFact.Text.Trim());
            command.Parameters.AddWithValue("@litFact", string.IsNullOrWhiteSpace(txtLitFact.Text) ? (object)DBNull.Value : txtLitFact.Text.Trim());
            command.Parameters.AddWithValue("@apartmentFact", string.IsNullOrWhiteSpace(txtApartmentFact.Text) ? (object)DBNull.Value : txtApartmentFact.Text.Trim());
            command.Parameters.AddWithValue("@viaKladrFact", chkKladrFact.Checked);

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
