namespace baza_uchet
{
    partial class formAdmissionYears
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
            lblHint = new Label();
            dgvYears = new DataGridView();
            btnAddYear = new Button();
            btnDeleteYear = new Button();
            btnBackYear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvYears).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Годы набора";
            //
            // lblHint
            //
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblHint.ForeColor = Color.FromArgb(120, 120, 120);
            lblHint.Location = new Point(12, 62);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(600, 23);
            lblHint.TabIndex = 1;
            lblHint.Text = "Двойной клик по строке переключает «Активен»";
            //
            // dgvYears
            //
            dgvYears.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvYears.Location = new Point(12, 91);
            dgvYears.Name = "dgvYears";
            dgvYears.Size = new Size(776, 261);
            dgvYears.TabIndex = 2;
            dgvYears.CellDoubleClick += dgvYears_CellDoubleClick;
            //
            // btnAddYear
            //
            btnAddYear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddYear.Location = new Point(12, 358);
            btnAddYear.Name = "btnAddYear";
            btnAddYear.Size = new Size(111, 40);
            btnAddYear.TabIndex = 3;
            btnAddYear.Text = "Добавить";
            btnAddYear.UseVisualStyleBackColor = true;
            btnAddYear.Click += btnAddYear_Click;
            //
            // btnDeleteYear
            //
            btnDeleteYear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteYear.Location = new Point(129, 358);
            btnDeleteYear.Name = "btnDeleteYear";
            btnDeleteYear.Size = new Size(111, 40);
            btnDeleteYear.TabIndex = 4;
            btnDeleteYear.Text = "Удалить";
            btnDeleteYear.UseVisualStyleBackColor = true;
            btnDeleteYear.Click += btnDeleteYear_Click;
            //
            // btnBackYear
            //
            btnBackYear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackYear.Location = new Point(677, 358);
            btnBackYear.Name = "btnBackYear";
            btnBackYear.Size = new Size(111, 40);
            btnBackYear.TabIndex = 5;
            btnBackYear.Text = "Назад";
            btnBackYear.UseVisualStyleBackColor = true;
            btnBackYear.Click += btnBackYear_Click;
            //
            // formAdmissionYears
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackYear);
            Controls.Add(btnDeleteYear);
            Controls.Add(btnAddYear);
            Controls.Add(dgvYears);
            Controls.Add(lblHint);
            Controls.Add(lblHeader);
            Name = "formAdmissionYears";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Годы набора";
            WindowState = FormWindowState.Maximized;
            Load += formAdmissionYears_Load;
            ((System.ComponentModel.ISupportInitialize)dgvYears).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblHint;
        private DataGridView dgvYears;
        private Button btnAddYear;
        private Button btnDeleteYear;
        private Button btnBackYear;
    }
}
