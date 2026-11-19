namespace baza_uchet
{
    internal sealed class formLookupEntry : Form
    {
        private readonly TextBox _name;
        private readonly TextBox _code;
        private readonly CheckBox _active;

        public string EntryName => _name.Text.Trim();
        public string EntryCode => _code.Text.Trim();
        public bool Active => _active.Checked;

        public formLookupEntry(string title, string label, string value = "", int maxLength = 200,
            string? codeLabel = null, string code = "", int codeLength = 20, bool? active = null)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, 210);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;
            _name = new TextBox { Text = value, MaxLength = maxLength };
            _code = new TextBox { Text = code, MaxLength = codeLength, MaximumSize = new Size(200, 0) };
            _active = new CheckBox { Text = "Активный год набора", Checked = active ?? true, AutoSize = true };
            var section = new GroupBox { Text = "Данные записи", Dock = DockStyle.Top, AutoSize = true };
            GridStyle.FillFieldSection(section, 100, (new Label { Text = label }, _name));
            var layout = (TableLayoutPanel)section.Controls[0];
            if (codeLabel is not null)
            {
                int row = layout.RowCount++;
                _code.Dock = DockStyle.Fill;
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(new Label { Text = codeLabel, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
                layout.Controls.Add(_code, 1, row);
            }
            if (active.HasValue)
            {
                int row = layout.RowCount++;
                layout.Controls.Add(_active, 1, row);
            }
            var save = new Button { Text = "Сохранить", AutoSize = true, MinimumSize = new Size(100, 30) };
            GridStyle.ApplyAccentButton(save);
            save.Click += (_, _) =>
            {
                if (EntryName.Length == 0 || (codeLabel is not null && EntryCode.Length == 0))
                {
                    MessageBox.Show(this, "Заполните поля записи.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DialogResult = DialogResult.OK;
            };
            var cancel = new Button { Text = "Отмена", AutoSize = true, MinimumSize = new Size(85, 30), DialogResult = DialogResult.Cancel };
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
            actions.Controls.AddRange(new Control[] { save, cancel });
            Controls.Add(section);
            Controls.Add(actions);
            AcceptButton = save;
            CancelButton = cancel;
        }
    }
}
