namespace baza_uchet
{
    partial class formLanguages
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
            dgvLanguages = new DataGridView();
            btnAddLanguage = new Button();
            btnDeleteLanguage = new Button();
            btnBackLanguage = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLanguages).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Языки изучения";
            //
            // dgvLanguages
            //
            dgvLanguages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLanguages.Location = new Point(12, 63);
            dgvLanguages.Name = "dgvLanguages";
            dgvLanguages.Size = new Size(776, 289);
            dgvLanguages.TabIndex = 1;
            //
            // btnAddLanguage
            //
            btnAddLanguage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddLanguage.Location = new Point(12, 358);
            btnAddLanguage.Name = "btnAddLanguage";
            btnAddLanguage.Size = new Size(111, 40);
            btnAddLanguage.TabIndex = 2;
            btnAddLanguage.Text = "Добавить";
            btnAddLanguage.UseVisualStyleBackColor = true;
            btnAddLanguage.Click += btnAddLanguage_Click;
            //
            // btnDeleteLanguage
            //
            btnDeleteLanguage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteLanguage.Location = new Point(129, 358);
            btnDeleteLanguage.Name = "btnDeleteLanguage";
            btnDeleteLanguage.Size = new Size(111, 40);
            btnDeleteLanguage.TabIndex = 3;
            btnDeleteLanguage.Text = "Удалить";
            btnDeleteLanguage.UseVisualStyleBackColor = true;
            btnDeleteLanguage.Click += btnDeleteLanguage_Click;
            //
            // btnBackLanguage
            //
            btnBackLanguage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackLanguage.Location = new Point(677, 358);
            btnBackLanguage.Name = "btnBackLanguage";
            btnBackLanguage.Size = new Size(111, 40);
            btnBackLanguage.TabIndex = 4;
            btnBackLanguage.Text = "Назад";
            btnBackLanguage.UseVisualStyleBackColor = true;
            btnBackLanguage.Click += btnBackLanguage_Click;
            //
            // formLanguages
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackLanguage);
            Controls.Add(btnDeleteLanguage);
            Controls.Add(btnAddLanguage);
            Controls.Add(dgvLanguages);
            Controls.Add(lblHeader);
            Name = "formLanguages";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Языки изучения";
            WindowState = FormWindowState.Maximized;
            Load += formLanguages_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLanguages).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private DataGridView dgvLanguages;
        private Button btnAddLanguage;
        private Button btnDeleteLanguage;
        private Button btnBackLanguage;
    }
}
