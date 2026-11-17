namespace baza_uchet
{
    partial class formDirections
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeader = new Label();
            lblYearFilter = new Label();
            cmbYearFilter = new ComboBox();
            lblDepartmentFilter = new Label();
            cmbDepartmentFilter = new ComboBox();
            dgvDirections = new DataGridView();
            btnAddDirection = new Button();
            btnEditDirection = new Button();
            btnDeleteDirection = new Button();
            btnBackDirection = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDirections).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Направления обучения";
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
            cmbYearFilter.Size = new Size(300, 23);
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
            cmbDepartmentFilter.Size = new Size(300, 23);
            cmbDepartmentFilter.TabIndex = 4;
            cmbDepartmentFilter.SelectedIndexChanged += cmbDepartmentFilter_SelectedIndexChanged;
            //
            // dgvDirections
            //
            dgvDirections.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDirections.Location = new Point(12, 124);
            dgvDirections.Name = "dgvDirections";
            dgvDirections.Size = new Size(776, 228);
            dgvDirections.TabIndex = 5;
            //
            // btnAddDirection
            //
            btnAddDirection.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddDirection.Location = new Point(12, 358);
            btnAddDirection.Name = "btnAddDirection";
            btnAddDirection.Size = new Size(111, 40);
            btnAddDirection.TabIndex = 2;
            btnAddDirection.Text = "Добавить";
            btnAddDirection.UseVisualStyleBackColor = true;
            btnAddDirection.Click += btnAddDirection_Click;
            //
            // btnEditDirection
            //
            btnEditDirection.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditDirection.Location = new Point(129, 358);
            btnEditDirection.Name = "btnEditDirection";
            btnEditDirection.Size = new Size(111, 40);
            btnEditDirection.TabIndex = 3;
            btnEditDirection.Text = "Открыть";
            btnEditDirection.Enabled = false;
            btnEditDirection.UseVisualStyleBackColor = true;
            btnEditDirection.Click += btnEditDirection_Click;
            //
            // btnDeleteDirection
            //
            btnDeleteDirection.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteDirection.Location = new Point(246, 358);
            btnDeleteDirection.Name = "btnDeleteDirection";
            btnDeleteDirection.Size = new Size(111, 40);
            btnDeleteDirection.TabIndex = 4;
            btnDeleteDirection.Text = "Удалить";
            btnDeleteDirection.UseVisualStyleBackColor = true;
            btnDeleteDirection.Click += btnDeleteDirection_Click;
            //
            // btnBackDirection
            //
            btnBackDirection.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackDirection.Location = new Point(677, 358);
            btnBackDirection.Name = "btnBackDirection";
            btnBackDirection.Size = new Size(111, 40);
            btnBackDirection.TabIndex = 5;
            btnBackDirection.Text = "Назад";
            btnBackDirection.UseVisualStyleBackColor = true;
            btnBackDirection.Click += btnBackDirection_Click;
            //
            // formDirections
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackDirection);
            Controls.Add(btnDeleteDirection);
            Controls.Add(btnEditDirection);
            Controls.Add(btnAddDirection);
            Controls.Add(dgvDirections);
            Controls.Add(cmbDepartmentFilter);
            Controls.Add(lblDepartmentFilter);
            Controls.Add(cmbYearFilter);
            Controls.Add(lblYearFilter);
            Controls.Add(lblHeader);
            Name = "formDirections";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Направления";
            Load += formDirections_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDirections).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblYearFilter;
        private ComboBox cmbYearFilter;
        private Label lblDepartmentFilter;
        private ComboBox cmbDepartmentFilter;
        private DataGridView dgvDirections;
        private Button btnAddDirection;
        private Button btnEditDirection;
        private Button btnDeleteDirection;
        private Button btnBackDirection;
    }
}
