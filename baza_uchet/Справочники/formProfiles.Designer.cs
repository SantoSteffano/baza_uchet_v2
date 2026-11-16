namespace baza_uchet
{
    partial class formProfiles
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
            lblHeader = new Label();
            lblYearFilter = new Label();
            cmbYearFilter = new ComboBox();
            lblDepartmentFilter = new Label();
            cmbDepartmentFilter = new ComboBox();
            lblDirectionFilter = new Label();
            cmbDirectionFilter = new ComboBox();
            dgvProfiles = new DataGridView();
            btnAddProfile = new Button();
            btnDeleteProfile = new Button();
            btnBackProfile = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProfiles).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Профили";
            //
            // lblYearFilter
            //
            lblYearFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblYearFilter.Location = new Point(12, 65);
            lblYearFilter.Name = "lblYearFilter";
            lblYearFilter.Size = new Size(100, 23);
            lblYearFilter.TabIndex = 1;
            lblYearFilter.Text = "Год набора:";
            lblYearFilter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbYearFilter
            //
            cmbYearFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbYearFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYearFilter.Location = new Point(118, 62);
            cmbYearFilter.Name = "cmbYearFilter";
            cmbYearFilter.Size = new Size(350, 23);
            cmbYearFilter.TabIndex = 2;
            cmbYearFilter.SelectedIndexChanged += cmbYearFilter_SelectedIndexChanged;
            //
            // lblDepartmentFilter
            //
            lblDepartmentFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblDepartmentFilter.Location = new Point(12, 95);
            lblDepartmentFilter.Name = "lblDepartmentFilter";
            lblDepartmentFilter.Size = new Size(100, 23);
            lblDepartmentFilter.TabIndex = 3;
            lblDepartmentFilter.Text = "Подразделение:";
            lblDepartmentFilter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbDepartmentFilter
            //
            cmbDepartmentFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartmentFilter.Location = new Point(118, 92);
            cmbDepartmentFilter.Name = "cmbDepartmentFilter";
            cmbDepartmentFilter.Size = new Size(350, 23);
            cmbDepartmentFilter.TabIndex = 4;
            cmbDepartmentFilter.SelectedIndexChanged += cmbDepartmentFilter_SelectedIndexChanged;
            //
            // lblDirectionFilter
            //
            lblDirectionFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblDirectionFilter.Location = new Point(12, 125);
            lblDirectionFilter.Name = "lblDirectionFilter";
            lblDirectionFilter.Size = new Size(100, 23);
            lblDirectionFilter.TabIndex = 5;
            lblDirectionFilter.Text = "Направление:";
            lblDirectionFilter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbDirectionFilter
            //
            cmbDirectionFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbDirectionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirectionFilter.Location = new Point(118, 122);
            cmbDirectionFilter.Name = "cmbDirectionFilter";
            cmbDirectionFilter.Size = new Size(350, 23);
            cmbDirectionFilter.TabIndex = 6;
            cmbDirectionFilter.SelectedIndexChanged += cmbDirectionFilter_SelectedIndexChanged;
            //
            // dgvProfiles
            //
            dgvProfiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProfiles.Location = new Point(12, 154);
            dgvProfiles.Name = "dgvProfiles";
            dgvProfiles.Size = new Size(776, 198);
            dgvProfiles.TabIndex = 7;
            //
            // btnAddProfile
            //
            btnAddProfile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddProfile.Location = new Point(12, 358);
            btnAddProfile.Name = "btnAddProfile";
            btnAddProfile.Size = new Size(111, 40);
            btnAddProfile.TabIndex = 4;
            btnAddProfile.Text = "Добавить";
            btnAddProfile.UseVisualStyleBackColor = true;
            btnAddProfile.Click += btnAddProfile_Click;
            //
            // btnDeleteProfile
            //
            btnDeleteProfile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteProfile.Location = new Point(129, 358);
            btnDeleteProfile.Name = "btnDeleteProfile";
            btnDeleteProfile.Size = new Size(111, 40);
            btnDeleteProfile.TabIndex = 5;
            btnDeleteProfile.Text = "Удалить";
            btnDeleteProfile.UseVisualStyleBackColor = true;
            btnDeleteProfile.Click += btnDeleteProfile_Click;
            //
            // btnBackProfile
            //
            btnBackProfile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackProfile.Location = new Point(677, 358);
            btnBackProfile.Name = "btnBackProfile";
            btnBackProfile.Size = new Size(111, 40);
            btnBackProfile.TabIndex = 6;
            btnBackProfile.Text = "Назад";
            btnBackProfile.UseVisualStyleBackColor = true;
            btnBackProfile.Click += btnBackProfile_Click;
            //
            // formProfiles
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackProfile);
            Controls.Add(btnDeleteProfile);
            Controls.Add(btnAddProfile);
            Controls.Add(dgvProfiles);
            Controls.Add(cmbDirectionFilter);
            Controls.Add(lblDirectionFilter);
            Controls.Add(cmbDepartmentFilter);
            Controls.Add(lblDepartmentFilter);
            Controls.Add(cmbYearFilter);
            Controls.Add(lblYearFilter);
            Controls.Add(lblHeader);
            Name = "formProfiles";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Профили";
            WindowState = FormWindowState.Maximized;
            Load += formProfiles_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProfiles).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblYearFilter;
        private ComboBox cmbYearFilter;
        private Label lblDepartmentFilter;
        private ComboBox cmbDepartmentFilter;
        private Label lblDirectionFilter;
        private ComboBox cmbDirectionFilter;
        private DataGridView dgvProfiles;
        private Button btnAddProfile;
        private Button btnDeleteProfile;
        private Button btnBackProfile;
    }
}
