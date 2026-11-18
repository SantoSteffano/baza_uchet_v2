namespace baza_uchet
{
    partial class formFamilyMember
    {
        private System.ComponentModel.IContainer components = null;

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
            lblRole = new Label();
            cmbRole = new ComboBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblPatronymic = new Label();
            txtPatronymic = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            tabControl1 = new TabControl();
            tabDocuments = new TabPage();
            lblCitizenship = new Label();
            cmbCitizenship = new ComboBox();
            lblDocType = new Label();
            cmbDocType = new ComboBox();
            lblSeries = new Label();
            txtSeries = new TextBox();
            lblNumber = new Label();
            txtNumber = new TextBox();
            lblIssuedBy = new Label();
            txtIssuedBy = new TextBox();
            lblIssueDate = new Label();
            dtpIssueDate = new DateTimePicker();
            lblDeptCode = new Label();
            txtDeptCode = new TextBox();
            lblBirthPlace = new Label();
            txtBirthPlace = new TextBox();
            lblSnils = new Label();
            txtSnils = new TextBox();
            lblInn = new Label();
            txtInn = new TextBox();
            tabAddress = new TabPage();
            chkAddressSame = new CheckBox();
            grpAddress = new GroupBox();
            chkKladr = new CheckBox();
            lblRegion = new Label();
            txtRegion = new TextBox();
            lblCity = new Label();
            txtCity = new TextBox();
            lblStreet = new Label();
            txtStreet = new TextBox();
            lblHouse = new Label();
            txtHouse = new TextBox();
            lblLit = new Label();
            txtLit = new TextBox();
            lblApartment = new Label();
            txtApartment = new TextBox();
            btnPickAddress = new Button();
            lblFullAddressReg = new Label();
            txtFullAddressReg = new TextBox();
            grpAddressFact = new GroupBox();
            chkKladrFact = new CheckBox();
            lblRegionFact = new Label();
            txtRegionFact = new TextBox();
            lblCityFact = new Label();
            txtCityFact = new TextBox();
            lblStreetFact = new Label();
            txtStreetFact = new TextBox();
            lblHouseFact = new Label();
            txtHouseFact = new TextBox();
            lblLitFact = new Label();
            txtLitFact = new TextBox();
            lblApartmentFact = new Label();
            txtApartmentFact = new TextBox();
            btnPickAddressFact = new Button();
            lblFullAddressActual = new Label();
            txtFullAddressActual = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            tabControl1.SuspendLayout();
            tabDocuments.SuspendLayout();
            tabAddress.SuspendLayout();
            grpAddress.SuspendLayout();
            grpAddressFact.SuspendLayout();
            SuspendLayout();
            // 
            // lblRole
            // 
            lblRole.Location = new Point(14, 12);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(140, 23);
            lblRole.TabIndex = 0;
            lblRole.Text = "Роль";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Мать", "Отец", "Брат", "Сестра", "Муж", "Жена", "Опекун" });
            cmbRole.Location = new Point(162, 12);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(270, 23);
            cmbRole.TabIndex = 1;
            // 
            // lblSurname
            // 
            lblSurname.Location = new Point(14, 42);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(140, 23);
            lblSurname.TabIndex = 2;
            lblSurname.Text = "Фамилия";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(162, 42);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(270, 23);
            txtSurname.TabIndex = 3;
            txtSurname.TextChanged += NameField_TextChanged;
            // 
            // lblFirstName
            // 
            lblFirstName.Location = new Point(14, 72);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(140, 23);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "Имя";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(162, 72);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(270, 23);
            txtFirstName.TabIndex = 5;
            txtFirstName.TextChanged += NameField_TextChanged;
            // 
            // lblPatronymic
            // 
            lblPatronymic.Location = new Point(14, 102);
            lblPatronymic.Name = "lblPatronymic";
            lblPatronymic.Size = new Size(140, 23);
            lblPatronymic.TabIndex = 6;
            lblPatronymic.Text = "Отчество";
            // 
            // txtPatronymic
            // 
            txtPatronymic.Location = new Point(162, 102);
            txtPatronymic.Name = "txtPatronymic";
            txtPatronymic.Size = new Size(270, 23);
            txtPatronymic.TabIndex = 7;
            txtPatronymic.TextChanged += NameField_TextChanged;
            // 
            // lblFullName
            // 
            lblFullName.Location = new Point(14, 132);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(140, 23);
            lblFullName.TabIndex = 8;
            lblFullName.Text = "Полные ФИО";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(162, 132);
            txtFullName.Name = "txtFullName";
            txtFullName.ReadOnly = true;
            txtFullName.Size = new Size(270, 23);
            txtFullName.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.Location = new Point(14, 162);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(140, 23);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Телефон";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(162, 162);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(270, 23);
            txtPhone.TabIndex = 11;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDocuments);
            tabControl1.Controls.Add(tabAddress);
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Location = new Point(14, 194);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(600, 410);
            tabControl1.TabIndex = 12;
            // 
            // tabDocuments
            // 
            tabDocuments.AutoScroll = true;
            tabDocuments.BackColor = Color.FromArgb(244, 245, 247);
            tabDocuments.Controls.Add(lblCitizenship);
            tabDocuments.Controls.Add(cmbCitizenship);
            tabDocuments.Controls.Add(lblDocType);
            tabDocuments.Controls.Add(cmbDocType);
            tabDocuments.Controls.Add(lblSeries);
            tabDocuments.Controls.Add(txtSeries);
            tabDocuments.Controls.Add(lblNumber);
            tabDocuments.Controls.Add(txtNumber);
            tabDocuments.Controls.Add(lblIssuedBy);
            tabDocuments.Controls.Add(txtIssuedBy);
            tabDocuments.Controls.Add(lblIssueDate);
            tabDocuments.Controls.Add(dtpIssueDate);
            tabDocuments.Controls.Add(lblDeptCode);
            tabDocuments.Controls.Add(txtDeptCode);
            tabDocuments.Controls.Add(lblBirthPlace);
            tabDocuments.Controls.Add(txtBirthPlace);
            tabDocuments.Controls.Add(lblSnils);
            tabDocuments.Controls.Add(txtSnils);
            tabDocuments.Controls.Add(lblInn);
            tabDocuments.Controls.Add(txtInn);
            tabDocuments.Location = new Point(4, 24);
            tabDocuments.Name = "tabDocuments";
            tabDocuments.Padding = new Padding(3);
            tabDocuments.Size = new Size(592, 372);
            tabDocuments.TabIndex = 0;
            tabDocuments.Text = "Документы";
            // 
            // lblCitizenship
            // 
            lblCitizenship.Location = new Point(14, 14);
            lblCitizenship.Name = "lblCitizenship";
            lblCitizenship.Size = new Size(150, 23);
            lblCitizenship.TabIndex = 0;
            lblCitizenship.Text = "Гражданство";
            // 
            // cmbCitizenship
            // 
            cmbCitizenship.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCitizenship.Location = new Point(180, 14);
            cmbCitizenship.Name = "cmbCitizenship";
            cmbCitizenship.Size = new Size(350, 23);
            cmbCitizenship.TabIndex = 1;
            // 
            // lblDocType
            // 
            lblDocType.Location = new Point(14, 44);
            lblDocType.Name = "lblDocType";
            lblDocType.Size = new Size(150, 23);
            lblDocType.TabIndex = 2;
            lblDocType.Text = "Документ, удостоверяющий личность";
            // 
            // cmbDocType
            // 
            cmbDocType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDocType.Location = new Point(180, 44);
            cmbDocType.Name = "cmbDocType";
            cmbDocType.Size = new Size(350, 23);
            cmbDocType.TabIndex = 3;
            // 
            // lblSeries
            // 
            lblSeries.Location = new Point(14, 74);
            lblSeries.Name = "lblSeries";
            lblSeries.Size = new Size(150, 23);
            lblSeries.TabIndex = 4;
            lblSeries.Text = "Серия";
            // 
            // txtSeries
            // 
            txtSeries.Location = new Point(180, 74);
            txtSeries.Name = "txtSeries";
            txtSeries.Size = new Size(100, 23);
            txtSeries.TabIndex = 5;
            // 
            // lblNumber
            // 
            lblNumber.Location = new Point(290, 74);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(60, 23);
            lblNumber.TabIndex = 6;
            lblNumber.Text = "Номер";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(356, 74);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(174, 23);
            txtNumber.TabIndex = 7;
            // 
            // lblIssuedBy
            // 
            lblIssuedBy.Location = new Point(14, 104);
            lblIssuedBy.Name = "lblIssuedBy";
            lblIssuedBy.Size = new Size(150, 23);
            lblIssuedBy.TabIndex = 8;
            lblIssuedBy.Text = "Кем выдан";
            // 
            // txtIssuedBy
            // 
            txtIssuedBy.Location = new Point(180, 104);
            txtIssuedBy.Name = "txtIssuedBy";
            txtIssuedBy.Size = new Size(350, 23);
            txtIssuedBy.TabIndex = 9;
            // 
            // lblIssueDate
            // 
            lblIssueDate.Location = new Point(14, 134);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(150, 23);
            lblIssueDate.TabIndex = 10;
            lblIssueDate.Text = "Дата выдачи";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Format = DateTimePickerFormat.Short;
            dtpIssueDate.Location = new Point(180, 134);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(200, 23);
            dtpIssueDate.TabIndex = 11;
            // 
            // lblDeptCode
            // 
            lblDeptCode.Location = new Point(14, 164);
            lblDeptCode.Name = "lblDeptCode";
            lblDeptCode.Size = new Size(150, 23);
            lblDeptCode.TabIndex = 12;
            lblDeptCode.Text = "Код подразделения";
            // 
            // txtDeptCode
            // 
            txtDeptCode.Location = new Point(180, 164);
            txtDeptCode.Name = "txtDeptCode";
            txtDeptCode.Size = new Size(150, 23);
            txtDeptCode.TabIndex = 13;
            // 
            // lblBirthPlace
            // 
            lblBirthPlace.Location = new Point(14, 194);
            lblBirthPlace.Name = "lblBirthPlace";
            lblBirthPlace.Size = new Size(150, 23);
            lblBirthPlace.TabIndex = 14;
            lblBirthPlace.Text = "Место рождения";
            // 
            // txtBirthPlace
            // 
            txtBirthPlace.Location = new Point(180, 194);
            txtBirthPlace.Name = "txtBirthPlace";
            txtBirthPlace.Size = new Size(350, 23);
            txtBirthPlace.TabIndex = 15;
            // 
            // lblSnils
            // 
            lblSnils.Location = new Point(14, 224);
            lblSnils.Name = "lblSnils";
            lblSnils.Size = new Size(150, 23);
            lblSnils.TabIndex = 16;
            lblSnils.Text = "СНИЛС";
            // 
            // txtSnils
            // 
            txtSnils.Location = new Point(180, 224);
            txtSnils.Name = "txtSnils";
            txtSnils.Size = new Size(150, 23);
            txtSnils.TabIndex = 17;
            // 
            // lblInn
            // 
            lblInn.Location = new Point(14, 254);
            lblInn.Name = "lblInn";
            lblInn.Size = new Size(150, 23);
            lblInn.TabIndex = 18;
            lblInn.Text = "ИНН";
            // 
            // txtInn
            // 
            txtInn.Location = new Point(180, 254);
            txtInn.Name = "txtInn";
            txtInn.Size = new Size(150, 23);
            txtInn.TabIndex = 19;
            // 
            // tabAddress
            // 
            tabAddress.AutoScroll = true;
            tabAddress.BackColor = Color.FromArgb(244, 245, 247);
            tabAddress.Controls.Add(chkAddressSame);
            tabAddress.Controls.Add(grpAddress);
            tabAddress.Controls.Add(lblFullAddressReg);
            tabAddress.Controls.Add(txtFullAddressReg);
            tabAddress.Controls.Add(grpAddressFact);
            tabAddress.Controls.Add(lblFullAddressActual);
            tabAddress.Controls.Add(txtFullAddressActual);
            tabAddress.Location = new Point(4, 24);
            tabAddress.Name = "tabAddress";
            tabAddress.Padding = new Padding(3);
            tabAddress.Size = new Size(592, 612);
            tabAddress.TabIndex = 1;
            tabAddress.Text = "Адрес";
            // 
            // chkAddressSame
            // 
            chkAddressSame.Checked = true;
            chkAddressSame.CheckState = CheckState.Checked;
            chkAddressSame.Location = new Point(10, 10);
            chkAddressSame.Name = "chkAddressSame";
            chkAddressSame.Size = new Size(400, 23);
            chkAddressSame.TabIndex = 0;
            chkAddressSame.Text = "Совпадает с адресом по прописке";
            chkAddressSame.CheckedChanged += chkAddressSame_CheckedChanged;
            // 
            // grpAddress
            // 
            grpAddress.BackColor = Color.FromArgb(232, 242, 252);
            grpAddress.Controls.Add(chkKladr);
            grpAddress.Controls.Add(lblRegion);
            grpAddress.Controls.Add(txtRegion);
            grpAddress.Controls.Add(lblCity);
            grpAddress.Controls.Add(txtCity);
            grpAddress.Controls.Add(lblStreet);
            grpAddress.Controls.Add(txtStreet);
            grpAddress.Controls.Add(lblHouse);
            grpAddress.Controls.Add(txtHouse);
            grpAddress.Controls.Add(lblLit);
            grpAddress.Controls.Add(txtLit);
            grpAddress.Controls.Add(lblApartment);
            grpAddress.Controls.Add(txtApartment);
            grpAddress.Controls.Add(btnPickAddress);
            grpAddress.Location = new Point(10, 40);
            grpAddress.Name = "grpAddress";
            grpAddress.Size = new Size(560, 246);
            grpAddress.TabIndex = 1;
            grpAddress.TabStop = false;
            grpAddress.Text = "Адрес по прописке";
            // 
            // chkKladr
            // 
            chkKladr.Checked = true;
            chkKladr.CheckState = CheckState.Checked;
            chkKladr.Location = new Point(14, 26);
            chkKladr.Name = "chkKladr";
            chkKladr.Size = new Size(300, 23);
            chkKladr.TabIndex = 0;
            chkKladr.Text = "Ввод через КЛАДР";
            chkKladr.CheckedChanged += chkKladr_CheckedChanged;
            // 
            // lblRegion
            // 
            lblRegion.Location = new Point(14, 60);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(180, 23);
            lblRegion.TabIndex = 1;
            lblRegion.Text = "Регион/Область";
            // 
            // txtRegion
            // 
            txtRegion.Location = new Point(200, 60);
            txtRegion.Name = "txtRegion";
            txtRegion.ReadOnly = true;
            txtRegion.Size = new Size(346, 23);
            txtRegion.TabIndex = 2;
            txtRegion.TextChanged += AddressReg_TextChanged;
            // 
            // lblCity
            // 
            lblCity.Location = new Point(14, 94);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(180, 23);
            lblCity.TabIndex = 3;
            lblCity.Text = "Город/Населённый пункт";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(200, 94);
            txtCity.Name = "txtCity";
            txtCity.ReadOnly = true;
            txtCity.Size = new Size(346, 23);
            txtCity.TabIndex = 4;
            txtCity.TextChanged += AddressReg_TextChanged;
            // 
            // lblStreet
            // 
            lblStreet.Location = new Point(14, 128);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(180, 23);
            lblStreet.TabIndex = 5;
            lblStreet.Text = "Улица";
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(200, 128);
            txtStreet.Name = "txtStreet";
            txtStreet.ReadOnly = true;
            txtStreet.Size = new Size(346, 23);
            txtStreet.TabIndex = 6;
            txtStreet.TextChanged += AddressReg_TextChanged;
            // 
            // lblHouse
            // 
            lblHouse.Location = new Point(14, 162);
            lblHouse.Name = "lblHouse";
            lblHouse.Size = new Size(60, 23);
            lblHouse.TabIndex = 7;
            lblHouse.Text = "Дом";
            // 
            // txtHouse
            // 
            txtHouse.Location = new Point(80, 162);
            txtHouse.Name = "txtHouse";
            txtHouse.Size = new Size(70, 23);
            txtHouse.TabIndex = 8;
            txtHouse.TextChanged += AddressReg_TextChanged;
            // 
            // lblLit
            // 
            lblLit.Location = new Point(160, 162);
            lblLit.Name = "lblLit";
            lblLit.Size = new Size(40, 23);
            lblLit.TabIndex = 9;
            lblLit.Text = "Лит.";
            // 
            // txtLit
            // 
            txtLit.Location = new Point(202, 162);
            txtLit.Name = "txtLit";
            txtLit.Size = new Size(60, 23);
            txtLit.TabIndex = 10;
            txtLit.TextChanged += AddressReg_TextChanged;
            // 
            // lblApartment
            // 
            lblApartment.Location = new Point(272, 162);
            lblApartment.Name = "lblApartment";
            lblApartment.Size = new Size(30, 23);
            lblApartment.TabIndex = 11;
            lblApartment.Text = "Кв.";
            // 
            // txtApartment
            // 
            txtApartment.Location = new Point(304, 162);
            txtApartment.Name = "txtApartment";
            txtApartment.Size = new Size(70, 23);
            txtApartment.TabIndex = 12;
            txtApartment.TextChanged += AddressReg_TextChanged;
            // 
            // btnPickAddress
            // 
            btnPickAddress.Location = new Point(200, 196);
            btnPickAddress.Name = "btnPickAddress";
            btnPickAddress.Size = new Size(180, 32);
            btnPickAddress.TabIndex = 13;
            btnPickAddress.Text = "Выбрать по КЛАДР";
            btnPickAddress.UseVisualStyleBackColor = true;
            btnPickAddress.Click += btnPickAddress_Click;
            // 
            // lblFullAddressReg
            // 
            lblFullAddressReg.Location = new Point(9, 292);
            lblFullAddressReg.Name = "lblFullAddressReg";
            lblFullAddressReg.Size = new Size(90, 20);
            lblFullAddressReg.TabIndex = 2;
            lblFullAddressReg.Text = "Полный адрес";
            // 
            // txtFullAddressReg
            // 
            txtFullAddressReg.Location = new Point(103, 292);
            txtFullAddressReg.Name = "txtFullAddressReg";
            txtFullAddressReg.ReadOnly = true;
            txtFullAddressReg.Size = new Size(466, 23);
            txtFullAddressReg.TabIndex = 3;
            // 
            // grpAddressFact
            // 
            grpAddressFact.BackColor = Color.FromArgb(255, 244, 224);
            grpAddressFact.Controls.Add(chkKladrFact);
            grpAddressFact.Controls.Add(lblRegionFact);
            grpAddressFact.Controls.Add(txtRegionFact);
            grpAddressFact.Controls.Add(lblCityFact);
            grpAddressFact.Controls.Add(txtCityFact);
            grpAddressFact.Controls.Add(lblStreetFact);
            grpAddressFact.Controls.Add(txtStreetFact);
            grpAddressFact.Controls.Add(lblHouseFact);
            grpAddressFact.Controls.Add(txtHouseFact);
            grpAddressFact.Controls.Add(lblLitFact);
            grpAddressFact.Controls.Add(txtLitFact);
            grpAddressFact.Controls.Add(lblApartmentFact);
            grpAddressFact.Controls.Add(txtApartmentFact);
            grpAddressFact.Controls.Add(btnPickAddressFact);
            grpAddressFact.Location = new Point(9, 322);
            grpAddressFact.Name = "grpAddressFact";
            grpAddressFact.Size = new Size(560, 245);
            grpAddressFact.TabIndex = 4;
            grpAddressFact.TabStop = false;
            grpAddressFact.Text = "Адрес фактического проживания";
            grpAddressFact.Visible = false;
            // 
            // chkKladrFact
            // 
            chkKladrFact.Checked = true;
            chkKladrFact.CheckState = CheckState.Checked;
            chkKladrFact.Location = new Point(14, 26);
            chkKladrFact.Name = "chkKladrFact";
            chkKladrFact.Size = new Size(300, 23);
            chkKladrFact.TabIndex = 0;
            chkKladrFact.Text = "Ввод через КЛАДР";
            chkKladrFact.CheckedChanged += chkKladrFact_CheckedChanged;
            // 
            // lblRegionFact
            // 
            lblRegionFact.Location = new Point(14, 60);
            lblRegionFact.Name = "lblRegionFact";
            lblRegionFact.Size = new Size(180, 23);
            lblRegionFact.TabIndex = 1;
            lblRegionFact.Text = "Регион/Область";
            // 
            // txtRegionFact
            // 
            txtRegionFact.Location = new Point(200, 60);
            txtRegionFact.Name = "txtRegionFact";
            txtRegionFact.ReadOnly = true;
            txtRegionFact.Size = new Size(346, 23);
            txtRegionFact.TabIndex = 2;
            txtRegionFact.TextChanged += AddressFact_TextChanged;
            // 
            // lblCityFact
            // 
            lblCityFact.Location = new Point(14, 94);
            lblCityFact.Name = "lblCityFact";
            lblCityFact.Size = new Size(180, 23);
            lblCityFact.TabIndex = 3;
            lblCityFact.Text = "Город/Населённый пункт";
            // 
            // txtCityFact
            // 
            txtCityFact.Location = new Point(200, 94);
            txtCityFact.Name = "txtCityFact";
            txtCityFact.ReadOnly = true;
            txtCityFact.Size = new Size(346, 23);
            txtCityFact.TabIndex = 4;
            txtCityFact.TextChanged += AddressFact_TextChanged;
            // 
            // lblStreetFact
            // 
            lblStreetFact.Location = new Point(14, 128);
            lblStreetFact.Name = "lblStreetFact";
            lblStreetFact.Size = new Size(180, 23);
            lblStreetFact.TabIndex = 5;
            lblStreetFact.Text = "Улица";
            // 
            // txtStreetFact
            // 
            txtStreetFact.Location = new Point(200, 128);
            txtStreetFact.Name = "txtStreetFact";
            txtStreetFact.ReadOnly = true;
            txtStreetFact.Size = new Size(346, 23);
            txtStreetFact.TabIndex = 6;
            txtStreetFact.TextChanged += AddressFact_TextChanged;
            // 
            // lblHouseFact
            // 
            lblHouseFact.Location = new Point(14, 162);
            lblHouseFact.Name = "lblHouseFact";
            lblHouseFact.Size = new Size(60, 23);
            lblHouseFact.TabIndex = 7;
            lblHouseFact.Text = "Дом";
            // 
            // txtHouseFact
            // 
            txtHouseFact.Location = new Point(80, 162);
            txtHouseFact.Name = "txtHouseFact";
            txtHouseFact.Size = new Size(70, 23);
            txtHouseFact.TabIndex = 8;
            txtHouseFact.TextChanged += AddressFact_TextChanged;
            // 
            // lblLitFact
            // 
            lblLitFact.Location = new Point(160, 162);
            lblLitFact.Name = "lblLitFact";
            lblLitFact.Size = new Size(40, 23);
            lblLitFact.TabIndex = 9;
            lblLitFact.Text = "Лит.";
            // 
            // txtLitFact
            // 
            txtLitFact.Location = new Point(202, 162);
            txtLitFact.Name = "txtLitFact";
            txtLitFact.Size = new Size(60, 23);
            txtLitFact.TabIndex = 10;
            txtLitFact.TextChanged += AddressFact_TextChanged;
            // 
            // lblApartmentFact
            // 
            lblApartmentFact.Location = new Point(272, 162);
            lblApartmentFact.Name = "lblApartmentFact";
            lblApartmentFact.Size = new Size(30, 23);
            lblApartmentFact.TabIndex = 11;
            lblApartmentFact.Text = "Кв.";
            // 
            // txtApartmentFact
            // 
            txtApartmentFact.Location = new Point(304, 162);
            txtApartmentFact.Name = "txtApartmentFact";
            txtApartmentFact.Size = new Size(70, 23);
            txtApartmentFact.TabIndex = 12;
            txtApartmentFact.TextChanged += AddressFact_TextChanged;
            // 
            // btnPickAddressFact
            // 
            btnPickAddressFact.Location = new Point(200, 196);
            btnPickAddressFact.Name = "btnPickAddressFact";
            btnPickAddressFact.Size = new Size(180, 32);
            btnPickAddressFact.TabIndex = 13;
            btnPickAddressFact.Text = "Выбрать по КЛАДР";
            btnPickAddressFact.UseVisualStyleBackColor = true;
            btnPickAddressFact.Click += btnPickAddressFact_Click;
            // 
            // lblFullAddressActual
            // 
            lblFullAddressActual.Location = new Point(7, 573);
            lblFullAddressActual.Name = "lblFullAddressActual";
            lblFullAddressActual.Size = new Size(90, 20);
            lblFullAddressActual.TabIndex = 5;
            lblFullAddressActual.Text = "Полный адрес";
            lblFullAddressActual.Visible = false;
            // 
            // txtFullAddressActual
            // 
            txtFullAddressActual.Location = new Point(103, 573);
            txtFullAddressActual.Name = "txtFullAddressActual";
            txtFullAddressActual.ReadOnly = true;
            txtFullAddressActual.Size = new Size(466, 23);
            txtFullAddressActual.TabIndex = 6;
            txtFullAddressActual.Visible = false;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(376, 616);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 32);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(504, 616);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 32);
            btnSave.TabIndex = 14;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // formFamilyMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(630, 660);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(lblSurname);
            Controls.Add(txtSurname);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblPatronymic);
            Controls.Add(txtPatronymic);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(tabControl1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "formFamilyMember";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Родственник";
            Load += formFamilyMember_Load;
            tabControl1.ResumeLayout(false);
            tabDocuments.ResumeLayout(false);
            tabDocuments.PerformLayout();
            tabAddress.ResumeLayout(false);
            tabAddress.PerformLayout();
            grpAddress.ResumeLayout(false);
            grpAddress.PerformLayout();
            grpAddressFact.ResumeLayout(false);
            grpAddressFact.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblSurname;
        private TextBox txtSurname;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblPatronymic;
        private TextBox txtPatronymic;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private TabControl tabControl1;
        private TabPage tabDocuments;
        private Label lblCitizenship;
        private ComboBox cmbCitizenship;
        private Label lblDocType;
        private ComboBox cmbDocType;
        private Label lblSeries;
        private TextBox txtSeries;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblIssuedBy;
        private TextBox txtIssuedBy;
        private Label lblIssueDate;
        private DateTimePicker dtpIssueDate;
        private Label lblDeptCode;
        private TextBox txtDeptCode;
        private Label lblBirthPlace;
        private TextBox txtBirthPlace;
        private Label lblSnils;
        private TextBox txtSnils;
        private Label lblInn;
        private TextBox txtInn;
        private TabPage tabAddress;
        private CheckBox chkAddressSame;
        private GroupBox grpAddress;
        private CheckBox chkKladr;
        private Label lblRegion;
        private TextBox txtRegion;
        private Label lblCity;
        private TextBox txtCity;
        private Label lblStreet;
        private TextBox txtStreet;
        private Label lblHouse;
        private TextBox txtHouse;
        private Label lblLit;
        private TextBox txtLit;
        private Label lblApartment;
        private TextBox txtApartment;
        private Button btnPickAddress;
        private Label lblFullAddressReg;
        private TextBox txtFullAddressReg;
        private GroupBox grpAddressFact;
        private CheckBox chkKladrFact;
        private Label lblRegionFact;
        private TextBox txtRegionFact;
        private Label lblCityFact;
        private TextBox txtCityFact;
        private Label lblStreetFact;
        private TextBox txtStreetFact;
        private Label lblHouseFact;
        private TextBox txtHouseFact;
        private Label lblLitFact;
        private TextBox txtLitFact;
        private Label lblApartmentFact;
        private TextBox txtApartmentFact;
        private Button btnPickAddressFact;
        private Label lblFullAddressActual;
        private TextBox txtFullAddressActual;
        private Button btnCancel;
        private Button btnSave;
    }
}
