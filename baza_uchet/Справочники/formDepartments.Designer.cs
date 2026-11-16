namespace baza_uchet
{
    partial class formDepartments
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
            dgvDepartments = new DataGridView();
            btnAddDepartment = new Button();
            btnDeleteDepartment = new Button();
            btnBackDepartment = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Подразделения";
            //
            // dgvDepartments
            //
            dgvDepartments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDepartments.Location = new Point(12, 63);
            dgvDepartments.Name = "dgvDepartments";
            dgvDepartments.Size = new Size(776, 289);
            dgvDepartments.TabIndex = 1;
            //
            // btnAddDepartment
            //
            btnAddDepartment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddDepartment.Location = new Point(12, 358);
            btnAddDepartment.Name = "btnAddDepartment";
            btnAddDepartment.Size = new Size(111, 40);
            btnAddDepartment.TabIndex = 2;
            btnAddDepartment.Text = "Добавить";
            btnAddDepartment.UseVisualStyleBackColor = true;
            btnAddDepartment.Click += btnAddDepartment_Click;
            //
            // btnDeleteDepartment
            //
            btnDeleteDepartment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteDepartment.Location = new Point(129, 358);
            btnDeleteDepartment.Name = "btnDeleteDepartment";
            btnDeleteDepartment.Size = new Size(111, 40);
            btnDeleteDepartment.TabIndex = 3;
            btnDeleteDepartment.Text = "Удалить";
            btnDeleteDepartment.UseVisualStyleBackColor = true;
            btnDeleteDepartment.Click += btnDeleteDepartment_Click;
            //
            // btnBackDepartment
            //
            btnBackDepartment.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackDepartment.Location = new Point(677, 358);
            btnBackDepartment.Name = "btnBackDepartment";
            btnBackDepartment.Size = new Size(111, 40);
            btnBackDepartment.TabIndex = 4;
            btnBackDepartment.Text = "Назад";
            btnBackDepartment.UseVisualStyleBackColor = true;
            btnBackDepartment.Click += btnBackDepartment_Click;
            //
            // formDepartments
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackDepartment);
            Controls.Add(btnDeleteDepartment);
            Controls.Add(btnAddDepartment);
            Controls.Add(dgvDepartments);
            Controls.Add(lblHeader);
            Name = "formDepartments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Подразделения";
            WindowState = FormWindowState.Maximized;
            Load += formDepartments_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private DataGridView dgvDepartments;
        private Button btnAddDepartment;
        private Button btnDeleteDepartment;
        private Button btnBackDepartment;
    }
}
