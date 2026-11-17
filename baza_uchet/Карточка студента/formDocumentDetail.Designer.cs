namespace baza_uchet
{
    partial class formDocumentDetail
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
            lblGroup = new Label();
            cmbGroup = new ComboBox();
            lblDocType = new Label();
            cmbDocType = new ComboBox();
            lblSeries = new Label();
            txtSeries = new TextBox();
            lblNumber = new Label();
            txtNumber = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblIssuedBy = new Label();
            txtIssuedBy = new TextBox();
            lblDeptCode = new Label();
            txtDeptCode = new TextBox();
            lblIssuePlace = new Label();
            txtIssuePlace = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnCancel = new Button();
            btnSave = new Button();
            SuspendLayout();
            //
            // lblGroup
            //
            lblGroup.Location = new Point(16, 16);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(140, 23);
            lblGroup.TabIndex = 0;
            lblGroup.Text = "Группа документа";
            //
            // cmbGroup
            //
            cmbGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroup.Location = new Point(162, 16);
            cmbGroup.Name = "cmbGroup";
            cmbGroup.Size = new Size(270, 23);
            cmbGroup.TabIndex = 1;
            cmbGroup.SelectedIndexChanged += cmbGroup_SelectedIndexChanged;
            //
            // lblDocType
            //
            lblDocType.Location = new Point(16, 50);
            lblDocType.Name = "lblDocType";
            lblDocType.Size = new Size(140, 23);
            lblDocType.TabIndex = 2;
            lblDocType.Text = "Вид документа";
            //
            // cmbDocType
            //
            cmbDocType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDocType.Location = new Point(162, 50);
            cmbDocType.Name = "cmbDocType";
            cmbDocType.Size = new Size(270, 23);
            cmbDocType.TabIndex = 3;
            cmbDocType.Enabled = false;
            //
            // lblSeries
            //
            lblSeries.Location = new Point(16, 84);
            lblSeries.Name = "lblSeries";
            lblSeries.Size = new Size(140, 23);
            lblSeries.TabIndex = 4;
            lblSeries.Text = "Серия";
            //
            // txtSeries
            //
            txtSeries.Location = new Point(162, 84);
            txtSeries.Name = "txtSeries";
            txtSeries.Size = new Size(270, 23);
            txtSeries.TabIndex = 5;
            //
            // lblNumber
            //
            lblNumber.Location = new Point(16, 118);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(140, 23);
            lblNumber.TabIndex = 6;
            lblNumber.Text = "Номер";
            //
            // txtNumber
            //
            txtNumber.Location = new Point(162, 118);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(270, 23);
            txtNumber.TabIndex = 7;
            //
            // lblDate
            //
            lblDate.Location = new Point(16, 152);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(140, 23);
            lblDate.TabIndex = 8;
            lblDate.Text = "Дата выдачи";
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(162, 152);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(270, 23);
            dtpDate.TabIndex = 9;
            //
            // lblIssuedBy
            //
            lblIssuedBy.Location = new Point(16, 186);
            lblIssuedBy.Name = "lblIssuedBy";
            lblIssuedBy.Size = new Size(140, 23);
            lblIssuedBy.TabIndex = 10;
            lblIssuedBy.Text = "Кем выдан";
            //
            // txtIssuedBy
            //
            txtIssuedBy.Location = new Point(162, 186);
            txtIssuedBy.Name = "txtIssuedBy";
            txtIssuedBy.Size = new Size(270, 23);
            txtIssuedBy.TabIndex = 11;
            //
            // lblDeptCode
            //
            lblDeptCode.Location = new Point(16, 220);
            lblDeptCode.Name = "lblDeptCode";
            lblDeptCode.Size = new Size(140, 23);
            lblDeptCode.TabIndex = 12;
            lblDeptCode.Text = "Код подразделения";
            //
            // txtDeptCode
            //
            txtDeptCode.Location = new Point(162, 220);
            txtDeptCode.Name = "txtDeptCode";
            txtDeptCode.Size = new Size(270, 23);
            txtDeptCode.TabIndex = 13;
            //
            // lblIssuePlace
            //
            lblIssuePlace.Location = new Point(16, 254);
            lblIssuePlace.Name = "lblIssuePlace";
            lblIssuePlace.Size = new Size(140, 23);
            lblIssuePlace.TabIndex = 14;
            lblIssuePlace.Text = "Место выдачи";
            //
            // txtIssuePlace
            //
            txtIssuePlace.Location = new Point(162, 254);
            txtIssuePlace.Name = "txtIssuePlace";
            txtIssuePlace.Size = new Size(270, 23);
            txtIssuePlace.TabIndex = 15;
            //
            // lblStatus
            //
            lblStatus.Location = new Point(16, 288);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(140, 23);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "Статус";
            //
            // cmbStatus
            //
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Не проверен", "В обработке", "Проверен" });
            cmbStatus.Location = new Point(162, 288);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(270, 23);
            cmbStatus.TabIndex = 17;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(197, 332);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 32);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnSave
            //
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(322, 332);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 32);
            btnSave.TabIndex = 19;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // formDocumentDetail
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 382);
            Controls.Add(lblGroup);
            Controls.Add(cmbGroup);
            Controls.Add(lblDocType);
            Controls.Add(cmbDocType);
            Controls.Add(lblSeries);
            Controls.Add(txtSeries);
            Controls.Add(lblNumber);
            Controls.Add(txtNumber);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblIssuedBy);
            Controls.Add(txtIssuedBy);
            Controls.Add(lblDeptCode);
            Controls.Add(txtDeptCode);
            Controls.Add(lblIssuePlace);
            Controls.Add(txtIssuePlace);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "formDocumentDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Документ";
            Load += formDocumentDetail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGroup;
        private ComboBox cmbGroup;
        private Label lblDocType;
        private ComboBox cmbDocType;
        private Label lblSeries;
        private TextBox txtSeries;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblIssuedBy;
        private TextBox txtIssuedBy;
        private Label lblDeptCode;
        private TextBox txtDeptCode;
        private Label lblIssuePlace;
        private TextBox txtIssuePlace;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnCancel;
        private Button btnSave;
    }
}
