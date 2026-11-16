namespace baza_uchet
{
    partial class formStudentCard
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            grpPersonal = new GroupBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblPatronymic = new Label();
            txtPatronymic = new TextBox();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblBirthPlace = new Label();
            txtBirthPlace = new TextBox();
            grpOther = new GroupBox();
            lblSnils = new Label();
            mskSnils = new MaskedTextBox();
            chkNoSnils = new CheckBox();
            txtCaseNumber = new TextBox();
            chkForeigner = new CheckBox();
            lblCaseNumber = new Label();
            lblCitizenship = new Label();
            cmbCitizenship = new ComboBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            chkEmailConfirmed = new CheckBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            grpNotes = new GroupBox();
            txtNotes = new TextBox();
            tabPage5 = new TabPage();
            grpEducation = new GroupBox();
            lblInstitution = new Label();
            txtInstitution = new TextBox();
            lblInstitutionType = new Label();
            cmbInstitutionType = new ComboBox();
            lblCountry = new Label();
            cmbCountry = new ComboBox();
            lblLanguage = new Label();
            cmbLanguage = new ComboBox();
            lblEducationType = new Label();
            cmbEducationType = new ComboBox();
            lblEduDocType = new Label();
            cmbEduDocType = new ComboBox();
            lblSeries = new Label();
            txtSeries = new TextBox();
            lblNumber = new Label();
            txtNumber = new TextBox();
            lblIssueDate = new Label();
            dtpIssueDate = new DateTimePicker();
            tabPage2 = new TabPage();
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
            chkAddressSame = new CheckBox();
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
            tabPage6 = new TabPage();
            lvDocuments = new ListView();
            colDocType = new ColumnHeader();
            colSeriesNumber = new ColumnHeader();
            colDate = new ColumnHeader();
            colStatus = new ColumnHeader();
            btnAddDocument = new Button();
            btnDeleteDocument = new Button();
            tabPage3 = new TabPage();
            lvFamily = new ListView();
            colRole = new ColumnHeader();
            colFullName = new ColumnHeader();
            colFamilyPhone = new ColumnHeader();
            btnAddFamily = new Button();
            btnDeleteFamily = new Button();
            tabPage4 = new TabPage();
            btnBackCard = new Button();
            btnPrintCard = new Button();
            btnSaveCard = new Button();
            lblStudentName = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            grpPersonal.SuspendLayout();
            grpOther.SuspendLayout();
            grpNotes.SuspendLayout();
            tabPage5.SuspendLayout();
            grpEducation.SuspendLayout();
            tabPage2.SuspendLayout();
            grpAddress.SuspendLayout();
            grpAddressFact.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(12, 54);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(836, 507);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(244, 245, 247);
            tabPage1.Controls.Add(grpPersonal);
            tabPage1.Controls.Add(grpOther);
            tabPage1.Controls.Add(grpNotes);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(828, 479);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Основное";
            // 
            // grpPersonal
            // 
            grpPersonal.BackColor = Color.White;
            grpPersonal.Controls.Add(lblSurname);
            grpPersonal.Controls.Add(txtSurname);
            grpPersonal.Controls.Add(lblFirstName);
            grpPersonal.Controls.Add(txtFirstName);
            grpPersonal.Controls.Add(lblPatronymic);
            grpPersonal.Controls.Add(txtPatronymic);
            grpPersonal.Controls.Add(lblBirthDate);
            grpPersonal.Controls.Add(dtpBirthDate);
            grpPersonal.Controls.Add(lblGender);
            grpPersonal.Controls.Add(cmbGender);
            grpPersonal.Controls.Add(lblBirthPlace);
            grpPersonal.Controls.Add(txtBirthPlace);
            grpPersonal.Location = new Point(16, 12);
            grpPersonal.Name = "grpPersonal";
            grpPersonal.Size = new Size(390, 232);
            grpPersonal.TabIndex = 0;
            grpPersonal.TabStop = false;
            grpPersonal.Text = "Личные данные";
            // 
            // lblSurname
            // 
            lblSurname.Location = new Point(14, 26);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(100, 23);
            lblSurname.TabIndex = 0;
            lblSurname.Text = "Фамилия";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(120, 26);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(250, 23);
            txtSurname.TabIndex = 1;
            txtSurname.KeyPress += NameOnlyTextBox_KeyPress;
            // 
            // lblFirstName
            // 
            lblFirstName.Location = new Point(14, 60);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(100, 23);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "Имя";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(120, 60);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(250, 23);
            txtFirstName.TabIndex = 3;
            txtFirstName.KeyPress += NameOnlyTextBox_KeyPress;
            // 
            // lblPatronymic
            // 
            lblPatronymic.Location = new Point(14, 94);
            lblPatronymic.Name = "lblPatronymic";
            lblPatronymic.Size = new Size(100, 23);
            lblPatronymic.TabIndex = 4;
            lblPatronymic.Text = "Отчество";
            // 
            // txtPatronymic
            // 
            txtPatronymic.Location = new Point(120, 94);
            txtPatronymic.Name = "txtPatronymic";
            txtPatronymic.Size = new Size(250, 23);
            txtPatronymic.TabIndex = 5;
            txtPatronymic.KeyPress += NameOnlyTextBox_KeyPress;
            // 
            // lblBirthDate
            // 
            lblBirthDate.Location = new Point(14, 128);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(100, 23);
            lblBirthDate.TabIndex = 6;
            lblBirthDate.Text = "Дата рождения";
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(120, 128);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(250, 23);
            dtpBirthDate.TabIndex = 7;
            // 
            // lblGender
            // 
            lblGender.Location = new Point(14, 162);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(100, 23);
            lblGender.TabIndex = 8;
            lblGender.Text = "Пол";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "М", "Ж" });
            cmbGender.Location = new Point(120, 162);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(250, 23);
            cmbGender.TabIndex = 9;
            // 
            // lblBirthPlace
            // 
            lblBirthPlace.Location = new Point(14, 196);
            lblBirthPlace.Name = "lblBirthPlace";
            lblBirthPlace.Size = new Size(100, 23);
            lblBirthPlace.TabIndex = 10;
            lblBirthPlace.Text = "Место рождения";
            // 
            // txtBirthPlace
            // 
            txtBirthPlace.Location = new Point(120, 196);
            txtBirthPlace.Name = "txtBirthPlace";
            txtBirthPlace.Size = new Size(250, 23);
            txtBirthPlace.TabIndex = 11;
            txtBirthPlace.KeyPress += NameOnlyTextBox_KeyPress;
            // 
            // grpOther
            // 
            grpOther.BackColor = Color.White;
            grpOther.Controls.Add(lblSnils);
            grpOther.Controls.Add(mskSnils);
            grpOther.Controls.Add(chkNoSnils);
            grpOther.Controls.Add(txtCaseNumber);
            grpOther.Controls.Add(chkForeigner);
            grpOther.Controls.Add(lblCaseNumber);
            grpOther.Controls.Add(lblCitizenship);
            grpOther.Controls.Add(cmbCitizenship);
            grpOther.Controls.Add(lblEmail);
            grpOther.Controls.Add(txtEmail);
            grpOther.Controls.Add(chkEmailConfirmed);
            grpOther.Controls.Add(lblPhone);
            grpOther.Controls.Add(txtPhone);
            grpOther.Location = new Point(422, 12);
            grpOther.Name = "grpOther";
            grpOther.Size = new Size(390, 264);
            grpOther.TabIndex = 1;
            grpOther.TabStop = false;
            grpOther.Text = "Документы и контакты";
            // 
            // lblSnils
            // 
            lblSnils.Location = new Point(14, 26);
            lblSnils.Name = "lblSnils";
            lblSnils.Size = new Size(90, 23);
            lblSnils.TabIndex = 0;
            lblSnils.Text = "СНИЛС";
            // 
            // mskSnils
            // 
            mskSnils.Location = new Point(120, 26);
            mskSnils.Mask = "000-000-000 00";
            mskSnils.Name = "mskSnils";
            mskSnils.Size = new Size(130, 23);
            mskSnils.TabIndex = 1;
            // 
            // chkNoSnils
            // 
            chkNoSnils.Location = new Point(258, 26);
            chkNoSnils.Name = "chkNoSnils";
            chkNoSnils.Size = new Size(126, 23);
            chkNoSnils.TabIndex = 2;
            chkNoSnils.Text = "НЕТ СНИЛС";
            chkNoSnils.CheckedChanged += chkNoSnils_CheckedChanged;
            // 
            // txtCaseNumber
            // 
            txtCaseNumber.Location = new Point(120, 224);
            txtCaseNumber.Name = "txtCaseNumber";
            txtCaseNumber.ReadOnly = true;
            txtCaseNumber.Size = new Size(250, 23);
            txtCaseNumber.TabIndex = 6;
            // 
            // chkForeigner
            // 
            chkForeigner.Location = new Point(120, 91);
            chkForeigner.Name = "chkForeigner";
            chkForeigner.Size = new Size(200, 23);
            chkForeigner.TabIndex = 12;
            chkForeigner.Text = "Иностранец";
            // 
            // lblCaseNumber
            // 
            lblCaseNumber.Location = new Point(14, 224);
            lblCaseNumber.Name = "lblCaseNumber";
            lblCaseNumber.Size = new Size(100, 23);
            lblCaseNumber.TabIndex = 5;
            lblCaseNumber.Text = "Номер дела";
            // 
            // lblCitizenship
            // 
            lblCitizenship.Location = new Point(14, 60);
            lblCitizenship.Name = "lblCitizenship";
            lblCitizenship.Size = new Size(100, 23);
            lblCitizenship.TabIndex = 3;
            lblCitizenship.Text = "Гражданство";
            // 
            // cmbCitizenship
            // 
            cmbCitizenship.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCitizenship.Location = new Point(120, 60);
            cmbCitizenship.Name = "cmbCitizenship";
            cmbCitizenship.Size = new Size(250, 23);
            cmbCitizenship.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(14, 120);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 23);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(120, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 23);
            txtEmail.TabIndex = 8;
            // 
            // chkEmailConfirmed
            // 
            chkEmailConfirmed.Location = new Point(120, 154);
            chkEmailConfirmed.Name = "chkEmailConfirmed";
            chkEmailConfirmed.Size = new Size(250, 23);
            chkEmailConfirmed.TabIndex = 9;
            chkEmailConfirmed.Text = "Email подтвержден";
            // 
            // lblPhone
            // 
            lblPhone.Location = new Point(14, 188);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(100, 23);
            lblPhone.TabIndex = 10;
            lblPhone.Text = "Телефон";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(120, 188);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(250, 23);
            txtPhone.TabIndex = 11;
            txtPhone.Enter += txtPhone_Enter;
            txtPhone.KeyPress += txtPhone_KeyPress;
            txtPhone.Leave += txtPhone_Leave;
            // 
            // grpNotes
            // 
            grpNotes.BackColor = Color.White;
            grpNotes.Controls.Add(txtNotes);
            grpNotes.Location = new Point(16, 284);
            grpNotes.Name = "grpNotes";
            grpNotes.Size = new Size(796, 147);
            grpNotes.TabIndex = 2;
            grpNotes.TabStop = false;
            grpNotes.Text = "Заметки";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(14, 22);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(768, 113);
            txtNotes.TabIndex = 0;
            // 
            // tabPage5
            // 
            tabPage5.BackColor = Color.FromArgb(244, 245, 247);
            tabPage5.Controls.Add(grpEducation);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(828, 479);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Учеба";
            // 
            // grpEducation
            // 
            grpEducation.BackColor = Color.White;
            grpEducation.Controls.Add(lblInstitution);
            grpEducation.Controls.Add(txtInstitution);
            grpEducation.Controls.Add(lblInstitutionType);
            grpEducation.Controls.Add(cmbInstitutionType);
            grpEducation.Controls.Add(lblCountry);
            grpEducation.Controls.Add(cmbCountry);
            grpEducation.Controls.Add(lblLanguage);
            grpEducation.Controls.Add(cmbLanguage);
            grpEducation.Controls.Add(lblEducationType);
            grpEducation.Controls.Add(cmbEducationType);
            grpEducation.Controls.Add(lblEduDocType);
            grpEducation.Controls.Add(cmbEduDocType);
            grpEducation.Controls.Add(lblSeries);
            grpEducation.Controls.Add(txtSeries);
            grpEducation.Controls.Add(lblNumber);
            grpEducation.Controls.Add(txtNumber);
            grpEducation.Controls.Add(lblIssueDate);
            grpEducation.Controls.Add(dtpIssueDate);
            grpEducation.Location = new Point(16, 12);
            grpEducation.Name = "grpEducation";
            grpEducation.Size = new Size(580, 325);
            grpEducation.TabIndex = 0;
            grpEducation.TabStop = false;
            grpEducation.Text = "Документ об образовании";
            // 
            // lblInstitution
            // 
            lblInstitution.Location = new Point(14, 26);
            lblInstitution.Name = "lblInstitution";
            lblInstitution.Size = new Size(190, 23);
            lblInstitution.TabIndex = 0;
            lblInstitution.Text = "Название учебного заведения";
            // 
            // txtInstitution
            // 
            txtInstitution.Location = new Point(210, 26);
            txtInstitution.Name = "txtInstitution";
            txtInstitution.Size = new Size(350, 23);
            txtInstitution.TabIndex = 1;
            // 
            // lblInstitutionType
            // 
            lblInstitutionType.Location = new Point(14, 58);
            lblInstitutionType.Name = "lblInstitutionType";
            lblInstitutionType.Size = new Size(190, 23);
            lblInstitutionType.TabIndex = 2;
            lblInstitutionType.Text = "Тип учебного заведения";
            // 
            // cmbInstitutionType
            // 
            cmbInstitutionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInstitutionType.Location = new Point(210, 58);
            cmbInstitutionType.Name = "cmbInstitutionType";
            cmbInstitutionType.Size = new Size(350, 23);
            cmbInstitutionType.TabIndex = 3;
            // 
            // lblCountry
            // 
            lblCountry.Location = new Point(14, 90);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(190, 23);
            lblCountry.TabIndex = 4;
            lblCountry.Text = "Страна";
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.Location = new Point(210, 90);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(350, 23);
            cmbCountry.TabIndex = 5;
            // 
            // lblLanguage
            // 
            lblLanguage.Location = new Point(14, 122);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(190, 23);
            lblLanguage.TabIndex = 6;
            lblLanguage.Text = "Изучаемый язык";
            // 
            // cmbLanguage
            // 
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.Location = new Point(210, 122);
            cmbLanguage.Name = "cmbLanguage";
            cmbLanguage.Size = new Size(350, 23);
            cmbLanguage.TabIndex = 7;
            // 
            // lblEducationType
            // 
            lblEducationType.Location = new Point(14, 154);
            lblEducationType.Name = "lblEducationType";
            lblEducationType.Size = new Size(190, 23);
            lblEducationType.TabIndex = 8;
            lblEducationType.Text = "Вид образования";
            // 
            // cmbEducationType
            // 
            cmbEducationType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEducationType.Location = new Point(210, 154);
            cmbEducationType.Name = "cmbEducationType";
            cmbEducationType.Size = new Size(350, 23);
            cmbEducationType.TabIndex = 9;
            // 
            // lblEduDocType
            // 
            lblEduDocType.Location = new Point(14, 186);
            lblEduDocType.Name = "lblEduDocType";
            lblEduDocType.Size = new Size(190, 23);
            lblEduDocType.TabIndex = 10;
            lblEduDocType.Text = "Вид документа";
            // 
            // cmbEduDocType
            // 
            cmbEduDocType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEduDocType.Location = new Point(210, 186);
            cmbEduDocType.Name = "cmbEduDocType";
            cmbEduDocType.Size = new Size(350, 23);
            cmbEduDocType.TabIndex = 11;
            // 
            // lblSeries
            // 
            lblSeries.Location = new Point(14, 218);
            lblSeries.Name = "lblSeries";
            lblSeries.Size = new Size(190, 23);
            lblSeries.TabIndex = 12;
            lblSeries.Text = "Серия";
            // 
            // txtSeries
            // 
            txtSeries.Location = new Point(210, 218);
            txtSeries.Name = "txtSeries";
            txtSeries.Size = new Size(350, 23);
            txtSeries.TabIndex = 13;
            // 
            // lblNumber
            // 
            lblNumber.Location = new Point(14, 250);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(190, 23);
            lblNumber.TabIndex = 14;
            lblNumber.Text = "Номер";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(210, 250);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(350, 23);
            txtNumber.TabIndex = 15;
            // 
            // lblIssueDate
            // 
            lblIssueDate.Location = new Point(14, 282);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(190, 23);
            lblIssueDate.TabIndex = 16;
            lblIssueDate.Text = "Дата выдачи";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Format = DateTimePickerFormat.Short;
            dtpIssueDate.Location = new Point(210, 282);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(350, 23);
            dtpIssueDate.TabIndex = 17;
            // 
            // tabPage2
            //
            tabPage2.AutoScroll = true;
            tabPage2.BackColor = Color.FromArgb(244, 245, 247);
            tabPage2.Controls.Add(grpAddressFact);
            tabPage2.Controls.Add(chkAddressSame);
            tabPage2.Controls.Add(grpAddress);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(828, 479);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Адрес";
            tabPage2.UseVisualStyleBackColor = true;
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
            grpAddress.Location = new Point(16, 12);
            grpAddress.Name = "grpAddress";
            grpAddress.Size = new Size(500, 260);
            grpAddress.TabIndex = 0;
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
            lblRegion.Size = new Size(100, 23);
            lblRegion.TabIndex = 1;
            lblRegion.Text = "Регион";
            //
            // txtRegion
            //
            txtRegion.Location = new Point(120, 60);
            txtRegion.Name = "txtRegion";
            txtRegion.ReadOnly = true;
            txtRegion.Size = new Size(366, 23);
            txtRegion.TabIndex = 2;
            //
            // lblCity
            //
            lblCity.Location = new Point(14, 94);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(100, 23);
            lblCity.TabIndex = 3;
            lblCity.Text = "Населённый пункт";
            //
            // txtCity
            //
            txtCity.Location = new Point(120, 94);
            txtCity.Name = "txtCity";
            txtCity.ReadOnly = true;
            txtCity.Size = new Size(366, 23);
            txtCity.TabIndex = 4;
            //
            // lblStreet
            //
            lblStreet.Location = new Point(14, 128);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(100, 23);
            lblStreet.TabIndex = 5;
            lblStreet.Text = "Улица";
            //
            // txtStreet
            //
            txtStreet.Location = new Point(120, 128);
            txtStreet.Name = "txtStreet";
            txtStreet.ReadOnly = true;
            txtStreet.Size = new Size(366, 23);
            txtStreet.TabIndex = 6;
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
            //
            // btnPickAddress
            //
            btnPickAddress.Location = new Point(120, 196);
            btnPickAddress.Name = "btnPickAddress";
            btnPickAddress.Size = new Size(180, 32);
            btnPickAddress.TabIndex = 13;
            btnPickAddress.Text = "Выбрать по КЛАДР";
            btnPickAddress.UseVisualStyleBackColor = true;
            btnPickAddress.Click += btnPickAddress_Click;
            //
            // chkAddressSame
            //
            chkAddressSame.Checked = true;
            chkAddressSame.CheckState = CheckState.Checked;
            chkAddressSame.Location = new Point(16, 280);
            chkAddressSame.Name = "chkAddressSame";
            chkAddressSame.Size = new Size(400, 23);
            chkAddressSame.TabIndex = 1;
            chkAddressSame.Text = "Совпадает с адресом по прописке";
            chkAddressSame.CheckedChanged += chkAddressSame_CheckedChanged;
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
            grpAddressFact.Location = new Point(16, 312);
            grpAddressFact.Name = "grpAddressFact";
            grpAddressFact.Size = new Size(500, 260);
            grpAddressFact.TabIndex = 2;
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
            lblRegionFact.Size = new Size(100, 23);
            lblRegionFact.TabIndex = 1;
            lblRegionFact.Text = "Регион";
            //
            // txtRegionFact
            //
            txtRegionFact.Location = new Point(120, 60);
            txtRegionFact.Name = "txtRegionFact";
            txtRegionFact.ReadOnly = true;
            txtRegionFact.Size = new Size(366, 23);
            txtRegionFact.TabIndex = 2;
            //
            // lblCityFact
            //
            lblCityFact.Location = new Point(14, 94);
            lblCityFact.Name = "lblCityFact";
            lblCityFact.Size = new Size(100, 23);
            lblCityFact.TabIndex = 3;
            lblCityFact.Text = "Населённый пункт";
            //
            // txtCityFact
            //
            txtCityFact.Location = new Point(120, 94);
            txtCityFact.Name = "txtCityFact";
            txtCityFact.ReadOnly = true;
            txtCityFact.Size = new Size(366, 23);
            txtCityFact.TabIndex = 4;
            //
            // lblStreetFact
            //
            lblStreetFact.Location = new Point(14, 128);
            lblStreetFact.Name = "lblStreetFact";
            lblStreetFact.Size = new Size(100, 23);
            lblStreetFact.TabIndex = 5;
            lblStreetFact.Text = "Улица";
            //
            // txtStreetFact
            //
            txtStreetFact.Location = new Point(120, 128);
            txtStreetFact.Name = "txtStreetFact";
            txtStreetFact.ReadOnly = true;
            txtStreetFact.Size = new Size(366, 23);
            txtStreetFact.TabIndex = 6;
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
            //
            // btnPickAddressFact
            //
            btnPickAddressFact.Location = new Point(120, 196);
            btnPickAddressFact.Name = "btnPickAddressFact";
            btnPickAddressFact.Size = new Size(180, 32);
            btnPickAddressFact.TabIndex = 13;
            btnPickAddressFact.Text = "Выбрать по КЛАДР";
            btnPickAddressFact.UseVisualStyleBackColor = true;
            btnPickAddressFact.Click += btnPickAddressFact_Click;
            //
            // tabPage6
            // 
            tabPage6.BackColor = Color.FromArgb(244, 245, 247);
            tabPage6.Controls.Add(lvDocuments);
            tabPage6.Controls.Add(btnAddDocument);
            tabPage6.Controls.Add(btnDeleteDocument);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(828, 479);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Документы";
            // 
            // lvDocuments
            // 
            lvDocuments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvDocuments.BackColor = Color.White;
            lvDocuments.BorderStyle = BorderStyle.FixedSingle;
            lvDocuments.Columns.AddRange(new ColumnHeader[] { colDocType, colSeriesNumber, colDate, colStatus });
            lvDocuments.Font = new Font("Segoe UI", 10.5F);
            lvDocuments.FullRowSelect = true;
            lvDocuments.GridLines = true;
            lvDocuments.Location = new Point(16, 16);
            lvDocuments.MultiSelect = false;
            lvDocuments.Name = "lvDocuments";
            lvDocuments.OwnerDraw = true;
            lvDocuments.Size = new Size(796, 403);
            lvDocuments.TabIndex = 0;
            lvDocuments.UseCompatibleStateImageBehavior = false;
            lvDocuments.View = View.Details;
            lvDocuments.DrawColumnHeader += lvDocuments_DrawColumnHeader;
            lvDocuments.DrawItem += lvDocuments_DrawItem;
            lvDocuments.DrawSubItem += lvDocuments_DrawSubItem;
            lvDocuments.MouseDoubleClick += lvDocuments_MouseDoubleClick;
            lvDocuments.Resize += lvDocuments_Resize;
            // 
            // colDocType
            // 
            colDocType.Text = "Вид документа";
            colDocType.Width = 260;
            // 
            // colSeriesNumber
            // 
            colSeriesNumber.Text = "Серия и номер";
            colSeriesNumber.Width = 180;
            // 
            // colDate
            // 
            colDate.Text = "Дата";
            colDate.Width = 120;
            // 
            // colStatus
            // 
            colStatus.Text = "Статус";
            colStatus.Width = 150;
            // 
            // btnAddDocument
            // 
            btnAddDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddDocument.Location = new Point(16, 431);
            btnAddDocument.Name = "btnAddDocument";
            btnAddDocument.Size = new Size(115, 40);
            btnAddDocument.TabIndex = 1;
            btnAddDocument.Text = "Добавить";
            btnAddDocument.UseVisualStyleBackColor = true;
            btnAddDocument.Click += btnAddDocument_Click;
            // 
            // btnDeleteDocument
            // 
            btnDeleteDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteDocument.Location = new Point(137, 431);
            btnDeleteDocument.Name = "btnDeleteDocument";
            btnDeleteDocument.Size = new Size(115, 40);
            btnDeleteDocument.TabIndex = 2;
            btnDeleteDocument.Text = "Удалить";
            btnDeleteDocument.UseVisualStyleBackColor = true;
            btnDeleteDocument.Click += btnDeleteDocument_Click;
            // 
            // tabPage3
            //
            tabPage3.BackColor = Color.FromArgb(244, 245, 247);
            tabPage3.Controls.Add(lvFamily);
            tabPage3.Controls.Add(btnAddFamily);
            tabPage3.Controls.Add(btnDeleteFamily);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(828, 479);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Семья";
            tabPage3.UseVisualStyleBackColor = true;
            //
            // lvFamily
            //
            lvFamily.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvFamily.BackColor = Color.White;
            lvFamily.BorderStyle = BorderStyle.FixedSingle;
            lvFamily.Columns.AddRange(new ColumnHeader[] { colRole, colFullName, colFamilyPhone });
            lvFamily.Font = new Font("Segoe UI", 10.5F);
            lvFamily.FullRowSelect = true;
            lvFamily.GridLines = true;
            lvFamily.Location = new Point(16, 16);
            lvFamily.MultiSelect = false;
            lvFamily.Name = "lvFamily";
            lvFamily.OwnerDraw = true;
            lvFamily.Size = new Size(796, 403);
            lvFamily.TabIndex = 0;
            lvFamily.UseCompatibleStateImageBehavior = false;
            lvFamily.View = View.Details;
            lvFamily.DrawColumnHeader += lvFamily_DrawColumnHeader;
            lvFamily.DrawItem += lvFamily_DrawItem;
            lvFamily.DrawSubItem += lvFamily_DrawSubItem;
            lvFamily.MouseDoubleClick += lvFamily_MouseDoubleClick;
            lvFamily.Resize += lvFamily_Resize;
            //
            // colRole
            //
            colRole.Text = "Роль";
            colRole.Width = 150;
            //
            // colFullName
            //
            colFullName.Text = "ФИО";
            colFullName.Width = 400;
            //
            // colFamilyPhone
            //
            colFamilyPhone.Text = "Телефон";
            colFamilyPhone.Width = 200;
            //
            // btnAddFamily
            //
            btnAddFamily.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddFamily.Location = new Point(16, 431);
            btnAddFamily.Name = "btnAddFamily";
            btnAddFamily.Size = new Size(115, 40);
            btnAddFamily.TabIndex = 1;
            btnAddFamily.Text = "Добавить";
            btnAddFamily.UseVisualStyleBackColor = true;
            btnAddFamily.Click += btnAddFamily_Click;
            //
            // btnDeleteFamily
            //
            btnDeleteFamily.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteFamily.Location = new Point(137, 431);
            btnDeleteFamily.Name = "btnDeleteFamily";
            btnDeleteFamily.Size = new Size(115, 40);
            btnDeleteFamily.TabIndex = 2;
            btnDeleteFamily.Text = "Удалить";
            btnDeleteFamily.UseVisualStyleBackColor = true;
            btnDeleteFamily.Click += btnDeleteFamily_Click;
            //
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(828, 479);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Заявления и договор";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnBackCard
            // 
            btnBackCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackCard.Location = new Point(729, 567);
            btnBackCard.Name = "btnBackCard";
            btnBackCard.Size = new Size(115, 43);
            btnBackCard.TabIndex = 1;
            btnBackCard.Text = "Назад";
            btnBackCard.UseVisualStyleBackColor = true;
            btnBackCard.Click += btnBackCard_Click;
            // 
            // btnPrintCard
            // 
            btnPrintCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPrintCard.Location = new Point(608, 567);
            btnPrintCard.Name = "btnPrintCard";
            btnPrintCard.Size = new Size(115, 43);
            btnPrintCard.TabIndex = 2;
            btnPrintCard.Text = "Отчеты";
            btnPrintCard.UseVisualStyleBackColor = true;
            // 
            // btnSaveCard
            // 
            btnSaveCard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveCard.BackColor = Color.FromArgb(0, 120, 215);
            btnSaveCard.FlatAppearance.BorderSize = 0;
            btnSaveCard.FlatStyle = FlatStyle.Flat;
            btnSaveCard.ForeColor = Color.White;
            btnSaveCard.Location = new Point(487, 567);
            btnSaveCard.Name = "btnSaveCard";
            btnSaveCard.Size = new Size(115, 43);
            btnSaveCard.TabIndex = 4;
            btnSaveCard.Text = "Сохранить";
            btnSaveCard.UseVisualStyleBackColor = false;
            btnSaveCard.Click += btnSaveCard_Click;
            // 
            // lblStudentName
            // 
            lblStudentName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStudentName.BackColor = Color.FromArgb(230, 238, 245);
            lblStudentName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStudentName.ForeColor = Color.FromArgb(30, 50, 70);
            lblStudentName.Location = new Point(12, 9);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(836, 42);
            lblStudentName.TabIndex = 3;
            lblStudentName.TextAlign = ContentAlignment.MiddleCenter;
            //
            // formStudentCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(860, 623);
            Controls.Add(lblStudentName);
            Controls.Add(btnPrintCard);
            Controls.Add(btnSaveCard);
            Controls.Add(btnBackCard);
            Controls.Add(tabControl1);
            Name = "formStudentCard";
            Text = "Карточка";
            WindowState = FormWindowState.Maximized;
            Shown += formStudentCard_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            grpOther.ResumeLayout(false);
            grpOther.PerformLayout();
            grpNotes.ResumeLayout(false);
            grpNotes.PerformLayout();
            tabPage5.ResumeLayout(false);
            grpEducation.ResumeLayout(false);
            grpEducation.PerformLayout();
            tabPage2.ResumeLayout(false);
            grpAddress.ResumeLayout(false);
            grpAddress.PerformLayout();
            grpAddressFact.ResumeLayout(false);
            grpAddressFact.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage5;
        private TabPage tabPage2;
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
        private CheckBox chkAddressSame;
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
        private TabPage tabPage3;
        private ListView lvFamily;
        private ColumnHeader colRole;
        private ColumnHeader colFullName;
        private ColumnHeader colFamilyPhone;
        private Button btnAddFamily;
        private Button btnDeleteFamily;
        private TabPage tabPage4;
        private Button btnBackCard;
        private Button btnPrintCard;
        private Button btnSaveCard;
        private Label lblStudentName;
        private TabPage tabPage6;
        private GroupBox grpPersonal;
        private GroupBox grpOther;
        private GroupBox grpNotes;
        private TextBox txtSurname;
        private TextBox txtFirstName;
        private TextBox txtPatronymic;
        private DateTimePicker dtpBirthDate;
        private ComboBox cmbGender;
        private MaskedTextBox mskSnils;
        private CheckBox chkNoSnils;
        private TextBox txtEmail;
        private CheckBox chkEmailConfirmed;
        private ComboBox cmbCitizenship;
        private TextBox txtCaseNumber;
        private TextBox txtBirthPlace;
        private TextBox txtNotes;
        private TextBox txtPhone;
        private Label lblSurname;
        private Label lblFirstName;
        private Label lblPatronymic;
        private Label lblBirthDate;
        private Label lblGender;
        private Label lblSnils;
        private Label lblEmail;
        private Label lblCitizenship;
        private Label lblCaseNumber;
        private Label lblBirthPlace;
        private Label lblPhone;
        private CheckBox chkForeigner;
        private GroupBox grpEducation;
        private Label lblInstitution;
        private TextBox txtInstitution;
        private Label lblInstitutionType;
        private ComboBox cmbInstitutionType;
        private Label lblCountry;
        private ComboBox cmbCountry;
        private Label lblLanguage;
        private ComboBox cmbLanguage;
        private Label lblEducationType;
        private ComboBox cmbEducationType;
        private Label lblEduDocType;
        private ComboBox cmbEduDocType;
        private Label lblSeries;
        private TextBox txtSeries;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblIssueDate;
        private DateTimePicker dtpIssueDate;
        private ListView lvDocuments;
        private ColumnHeader colDocType;
        private ColumnHeader colSeriesNumber;
        private ColumnHeader colDate;
        private ColumnHeader colStatus;
        private Button btnAddDocument;
        private Button btnDeleteDocument;
    }
}
