namespace baza_uchet
{
    partial class formCitizenships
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
            dgvCitizenships = new DataGridView();
            btnAddCitizenship = new Button();
            btnDeleteCitizenship = new Button();
            btnBackCitizenship = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCitizenships).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Гражданство";
            //
            // dgvCitizenships
            //
            dgvCitizenships.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCitizenships.Location = new Point(12, 63);
            dgvCitizenships.Name = "dgvCitizenships";
            dgvCitizenships.Size = new Size(776, 289);
            dgvCitizenships.TabIndex = 1;
            //
            // btnAddCitizenship
            //
            btnAddCitizenship.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddCitizenship.Location = new Point(12, 358);
            btnAddCitizenship.Name = "btnAddCitizenship";
            btnAddCitizenship.Size = new Size(111, 40);
            btnAddCitizenship.TabIndex = 2;
            btnAddCitizenship.Text = "Добавить";
            btnAddCitizenship.UseVisualStyleBackColor = true;
            btnAddCitizenship.Click += btnAddCitizenship_Click;
            //
            // btnDeleteCitizenship
            //
            btnDeleteCitizenship.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteCitizenship.Location = new Point(129, 358);
            btnDeleteCitizenship.Name = "btnDeleteCitizenship";
            btnDeleteCitizenship.Size = new Size(111, 40);
            btnDeleteCitizenship.TabIndex = 3;
            btnDeleteCitizenship.Text = "Удалить";
            btnDeleteCitizenship.UseVisualStyleBackColor = true;
            btnDeleteCitizenship.Click += btnDeleteCitizenship_Click;
            //
            // btnBackCitizenship
            //
            btnBackCitizenship.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackCitizenship.Location = new Point(677, 358);
            btnBackCitizenship.Name = "btnBackCitizenship";
            btnBackCitizenship.Size = new Size(111, 40);
            btnBackCitizenship.TabIndex = 4;
            btnBackCitizenship.Text = "Назад";
            btnBackCitizenship.UseVisualStyleBackColor = true;
            btnBackCitizenship.Click += btnBackCitizenship_Click;
            //
            // formCitizenships
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackCitizenship);
            Controls.Add(btnDeleteCitizenship);
            Controls.Add(btnAddCitizenship);
            Controls.Add(dgvCitizenships);
            Controls.Add(lblHeader);
            Name = "formCitizenships";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Гражданство";
            WindowState = FormWindowState.Maximized;
            Load += formCitizenships_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCitizenships).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private DataGridView dgvCitizenships;
        private Button btnAddCitizenship;
        private Button btnDeleteCitizenship;
        private Button btnBackCitizenship;
    }
}
