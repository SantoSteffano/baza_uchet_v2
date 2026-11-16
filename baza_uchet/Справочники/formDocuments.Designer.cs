namespace baza_uchet
{
    partial class formDocuments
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
            lblGroupFilter = new Label();
            cmbGroupFilter = new ComboBox();
            dgvDocuments = new DataGridView();
            btnAddDocument = new Button();
            btnDeleteDocument = new Button();
            btnBackDocument = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDocuments).BeginInit();
            SuspendLayout();
            //
            // lblHeader
            //
            lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHeader.Location = new Point(12, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(776, 42);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Виды документов";
            //
            // lblGroupFilter
            //
            lblGroupFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblGroupFilter.Location = new Point(12, 65);
            lblGroupFilter.Name = "lblGroupFilter";
            lblGroupFilter.Size = new Size(90, 23);
            lblGroupFilter.TabIndex = 1;
            lblGroupFilter.Text = "Категория:";
            lblGroupFilter.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbGroupFilter
            //
            cmbGroupFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbGroupFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupFilter.Location = new Point(108, 62);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(300, 23);
            cmbGroupFilter.TabIndex = 2;
            cmbGroupFilter.SelectedIndexChanged += cmbGroupFilter_SelectedIndexChanged;
            //
            // dgvDocuments
            //
            dgvDocuments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDocuments.Location = new Point(12, 94);
            dgvDocuments.Name = "dgvDocuments";
            dgvDocuments.Size = new Size(776, 258);
            dgvDocuments.TabIndex = 3;
            //
            // btnAddDocument
            //
            btnAddDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddDocument.Location = new Point(12, 358);
            btnAddDocument.Name = "btnAddDocument";
            btnAddDocument.Size = new Size(111, 40);
            btnAddDocument.TabIndex = 4;
            btnAddDocument.Text = "Добавить";
            btnAddDocument.UseVisualStyleBackColor = true;
            btnAddDocument.Click += btnAddDocument_Click;
            //
            // btnDeleteDocument
            //
            btnDeleteDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteDocument.Location = new Point(129, 358);
            btnDeleteDocument.Name = "btnDeleteDocument";
            btnDeleteDocument.Size = new Size(111, 40);
            btnDeleteDocument.TabIndex = 5;
            btnDeleteDocument.Text = "Удалить";
            btnDeleteDocument.UseVisualStyleBackColor = true;
            btnDeleteDocument.Click += btnDeleteDocument_Click;
            //
            // btnBackDocument
            //
            btnBackDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBackDocument.Location = new Point(677, 358);
            btnBackDocument.Name = "btnBackDocument";
            btnBackDocument.Size = new Size(111, 40);
            btnBackDocument.TabIndex = 6;
            btnBackDocument.Text = "Назад";
            btnBackDocument.UseVisualStyleBackColor = true;
            btnBackDocument.Click += btnBackDocument_Click;
            //
            // formDocuments
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 410);
            Controls.Add(btnBackDocument);
            Controls.Add(btnDeleteDocument);
            Controls.Add(btnAddDocument);
            Controls.Add(dgvDocuments);
            Controls.Add(cmbGroupFilter);
            Controls.Add(lblGroupFilter);
            Controls.Add(lblHeader);
            Name = "formDocuments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Виды документов";
            WindowState = FormWindowState.Maximized;
            Load += formDocuments_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDocuments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblGroupFilter;
        private ComboBox cmbGroupFilter;
        private DataGridView dgvDocuments;
        private Button btnAddDocument;
        private Button btnDeleteDocument;
        private Button btnBackDocument;
    }
}
