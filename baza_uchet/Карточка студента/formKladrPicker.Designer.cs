namespace baza_uchet
{
    partial class formKladrPicker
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
            lblRegion = new Label();
            cmbRegion = new ComboBox();
            lblCity = new Label();
            cmbCity = new ComboBox();
            lblStreet = new Label();
            cmbStreet = new ComboBox();
            btnCancel = new Button();
            btnSelect = new Button();
            SuspendLayout();
            //
            // lblRegion
            //
            lblRegion.Location = new Point(16, 16);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(140, 23);
            lblRegion.TabIndex = 0;
            lblRegion.Text = "Регион";
            //
            // cmbRegion
            //
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDown;
            cmbRegion.AutoCompleteMode = AutoCompleteMode.None;
            cmbRegion.Location = new Point(162, 16);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(270, 23);
            cmbRegion.TabIndex = 1;
            cmbRegion.SelectedIndexChanged += cmbRegion_SelectedIndexChanged;
            cmbRegion.TextUpdate += cmbRegion_TextUpdate;
            //
            // lblCity
            //
            lblCity.Location = new Point(16, 50);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(140, 23);
            lblCity.TabIndex = 2;
            lblCity.Text = "Населённый пункт";
            //
            // cmbCity
            //
            cmbCity.DropDownStyle = ComboBoxStyle.DropDown;
            cmbCity.AutoCompleteMode = AutoCompleteMode.None;
            cmbCity.Enabled = false;
            cmbCity.Location = new Point(162, 50);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(270, 23);
            cmbCity.TabIndex = 3;
            cmbCity.SelectedIndexChanged += cmbCity_SelectedIndexChanged;
            cmbCity.TextUpdate += cmbCity_TextUpdate;
            //
            // lblStreet
            //
            lblStreet.Location = new Point(16, 84);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(140, 23);
            lblStreet.TabIndex = 4;
            lblStreet.Text = "Улица";
            //
            // cmbStreet
            //
            cmbStreet.DropDownStyle = ComboBoxStyle.DropDown;
            cmbStreet.AutoCompleteMode = AutoCompleteMode.None;
            cmbStreet.Enabled = false;
            cmbStreet.Location = new Point(162, 84);
            cmbStreet.Name = "cmbStreet";
            cmbStreet.Size = new Size(270, 23);
            cmbStreet.TabIndex = 5;
            cmbStreet.TextUpdate += cmbStreet_TextUpdate;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(197, 128);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 32);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnSelect
            //
            btnSelect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSelect.Location = new Point(322, 128);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(110, 32);
            btnSelect.TabIndex = 7;
            btnSelect.Text = "Выбрать";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            //
            // formKladrPicker
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 178);
            Controls.Add(lblRegion);
            Controls.Add(cmbRegion);
            Controls.Add(lblCity);
            Controls.Add(cmbCity);
            Controls.Add(lblStreet);
            Controls.Add(cmbStreet);
            Controls.Add(btnCancel);
            Controls.Add(btnSelect);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "formKladrPicker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Выбор адреса по КЛАДР";
            Load += formKladrPicker_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegion;
        private ComboBox cmbRegion;
        private Label lblCity;
        private ComboBox cmbCity;
        private Label lblStreet;
        private ComboBox cmbStreet;
        private Button btnCancel;
        private Button btnSelect;
    }
}
