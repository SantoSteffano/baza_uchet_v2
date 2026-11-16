namespace baza_uchet
{
    partial class formCompetitionDetail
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
            lblYear = new Label();
            cmbYear = new ComboBox();
            lblDirection = new Label();
            cmbDirection = new ComboBox();
            lblProfile = new Label();
            cmbProfile = new ComboBox();
            lblForm = new Label();
            cmbForm = new ComboBox();
            lblBasis = new Label();
            cmbBasis = new ComboBox();
            btnCancel = new Button();
            btnSave = new Button();
            SuspendLayout();
            //
            // lblYear
            //
            lblYear.Location = new Point(16, 16);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(140, 23);
            lblYear.TabIndex = 0;
            lblYear.Text = "Год набора";
            //
            // cmbYear
            //
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.Location = new Point(162, 16);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(270, 23);
            cmbYear.TabIndex = 1;
            //
            // lblDirection
            //
            lblDirection.Location = new Point(16, 50);
            lblDirection.Name = "lblDirection";
            lblDirection.Size = new Size(140, 23);
            lblDirection.TabIndex = 2;
            lblDirection.Text = "Направление";
            //
            // cmbDirection
            //
            cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirection.Location = new Point(162, 50);
            cmbDirection.Name = "cmbDirection";
            cmbDirection.Size = new Size(270, 23);
            cmbDirection.TabIndex = 3;
            cmbDirection.SelectedIndexChanged += cmbDirection_SelectedIndexChanged;
            //
            // lblProfile
            //
            lblProfile.Location = new Point(16, 84);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(140, 23);
            lblProfile.TabIndex = 4;
            lblProfile.Text = "Профиль";
            //
            // cmbProfile
            //
            cmbProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfile.Enabled = false;
            cmbProfile.Location = new Point(162, 84);
            cmbProfile.Name = "cmbProfile";
            cmbProfile.Size = new Size(270, 23);
            cmbProfile.TabIndex = 5;
            //
            // lblForm
            //
            lblForm.Location = new Point(16, 118);
            lblForm.Name = "lblForm";
            lblForm.Size = new Size(140, 23);
            lblForm.TabIndex = 6;
            lblForm.Text = "Форма обучения";
            //
            // cmbForm
            //
            cmbForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbForm.Items.AddRange(new object[] { "Очная", "Очно-заочная", "Заочная" });
            cmbForm.Location = new Point(162, 118);
            cmbForm.Name = "cmbForm";
            cmbForm.Size = new Size(270, 23);
            cmbForm.TabIndex = 7;
            //
            // lblBasis
            //
            lblBasis.Location = new Point(16, 152);
            lblBasis.Name = "lblBasis";
            lblBasis.Size = new Size(140, 23);
            lblBasis.TabIndex = 8;
            lblBasis.Text = "Основание";
            //
            // cmbBasis
            //
            cmbBasis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBasis.Items.AddRange(new object[] { "Бюджет", "Внебюджет" });
            cmbBasis.Location = new Point(162, 152);
            cmbBasis.Name = "cmbBasis";
            cmbBasis.Size = new Size(270, 23);
            cmbBasis.TabIndex = 9;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(197, 196);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 32);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnSave
            //
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(322, 196);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 32);
            btnSave.TabIndex = 11;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // formCompetitionDetail
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 242);
            Controls.Add(lblYear);
            Controls.Add(cmbYear);
            Controls.Add(lblDirection);
            Controls.Add(cmbDirection);
            Controls.Add(lblProfile);
            Controls.Add(cmbProfile);
            Controls.Add(lblForm);
            Controls.Add(cmbForm);
            Controls.Add(lblBasis);
            Controls.Add(cmbBasis);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "formCompetitionDetail";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Конкурс";
            Load += formCompetitionDetail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblYear;
        private ComboBox cmbYear;
        private Label lblDirection;
        private ComboBox cmbDirection;
        private Label lblProfile;
        private ComboBox cmbProfile;
        private Label lblForm;
        private ComboBox cmbForm;
        private Label lblBasis;
        private ComboBox cmbBasis;
        private Button btnCancel;
        private Button btnSave;
    }
}
