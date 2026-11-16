namespace baza_uchet
{
    partial class formCompetitions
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
            dgvCompetitions = new DataGridView();
            btnAddCompetition = new Button();
            btnDeleteCompetition = new Button();
            btnBackCompetition = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCompetitions).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Конкурсы";
            //
            // dgvCompetitions
            //
            dgvCompetitions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCompetitions.Location = new Point(12, 63);
            dgvCompetitions.Name = "dgvCompetitions";
            dgvCompetitions.Size = new Size(776, 289);
            dgvCompetitions.TabIndex = 1;
            dgvCompetitions.CellDoubleClick += dgvCompetitions_CellDoubleClick;
            //
            // btnAddCompetition
            //
            btnAddCompetition.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddCompetition.Location = new Point(12, 358);
            btnAddCompetition.Name = "btnAddCompetition";
            btnAddCompetition.Size = new Size(111, 40);
            btnAddCompetition.TabIndex = 2;
            btnAddCompetition.Text = "Добавить";
            btnAddCompetition.UseVisualStyleBackColor = true;
            btnAddCompetition.Click += btnAddCompetition_Click;
            //
            // btnDeleteCompetition
            //
            btnDeleteCompetition.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteCompetition.Location = new Point(129, 358);
            btnDeleteCompetition.Name = "btnDeleteCompetition";
            btnDeleteCompetition.Size = new Size(111, 40);
            btnDeleteCompetition.TabIndex = 3;
            btnDeleteCompetition.Text = "Удалить";
            btnDeleteCompetition.UseVisualStyleBackColor = true;
            btnDeleteCompetition.Click += btnDeleteCompetition_Click;
            //
            // btnBackCompetition
            //
            btnBackCompetition.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackCompetition.Location = new Point(677, 358);
            btnBackCompetition.Name = "btnBackCompetition";
            btnBackCompetition.Size = new Size(111, 40);
            btnBackCompetition.TabIndex = 4;
            btnBackCompetition.Text = "Назад";
            btnBackCompetition.UseVisualStyleBackColor = true;
            btnBackCompetition.Click += btnBackCompetition_Click;
            //
            // formCompetitions
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackCompetition);
            Controls.Add(btnDeleteCompetition);
            Controls.Add(btnAddCompetition);
            Controls.Add(dgvCompetitions);
            Controls.Add(lblHeader);
            Name = "formCompetitions";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Конкурсы";
            WindowState = FormWindowState.Maximized;
            Load += formCompetitions_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCompetitions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private DataGridView dgvCompetitions;
        private Button btnAddCompetition;
        private Button btnDeleteCompetition;
        private Button btnBackCompetition;
    }
}
