namespace baza_uchet
{
    internal static class GridStyle
    {
        public static readonly Color HeaderBack = Color.FromArgb(232, 244, 237);
        public static readonly Color HeaderText = Color.FromArgb(40, 66, 54);
        public static readonly Color PageBack = Color.FromArgb(245, 248, 246);
        public static readonly Color Accent = Color.FromArgb(14, 140, 77);
        public static readonly Color ApplicationAccent = Accent;
        public static readonly Color ExamBack = Color.FromArgb(255, 247, 222);
        public static readonly Color ContractBack = Color.FromArgb(235, 246, 239);

        public static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.RowHeadersVisible = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.MultiSelect = false;
            grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.GridColor = Color.FromArgb(225, 228, 232);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.EnableHeadersVisualStyles = false;

            grid.Font = new Font("Segoe UI", 10F);
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeaderText;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(grid.Font, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void ApplyCardGrid(DataGridView grid)
        {
            ApplyGrid(grid);
            grid.AutoGenerateColumns = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(208, 234, 220);
            grid.DefaultCellStyle.SelectionForeColor = HeaderText;
            grid.RowTemplate.Height = 32;
        }

        public static Label CreateHint(string text) => new()
        {
            Text = text, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8),
            BackColor = HeaderBack, ForeColor = HeaderText
        };

        public static void FillFieldSection(GroupBox section, int labelWidth,
            params (Label Label, Control Field)[] fields) =>
            FillFieldSection(section, labelWidth, 0, fields);

        public static void FillFieldSection(GroupBox section, int labelWidth, int fieldWidth,
            params (Label Label, Control Field)[] fields)
        {
            section.BackColor = Color.White;
            section.ForeColor = HeaderText;
            section.Padding = new Padding(12, 8, 12, 12);
            var layout = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Top, AutoSize = true };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
            layout.ColumnStyles.Add(fieldWidth > 0
                ? new ColumnStyle(SizeType.Absolute, fieldWidth)
                : new ColumnStyle(SizeType.Percent, 100));
            if (fieldWidth > 0)
            {
                layout.ColumnCount = 3;
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            }
            foreach (var (label, field) in fields)
            {
                int row = layout.RowCount++;
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                label.AutoSize = true;
                label.Anchor = AnchorStyles.Left;
                label.Margin = new Padding(0, 4, 6, 4);
                field.Dock = DockStyle.Fill;
                field.Margin = new Padding(0, 4, 0, 4);
                field.ForeColor = SystemColors.WindowText;
                if (field is DateTimePicker date)
                {
                    date.Format = DateTimePickerFormat.Custom;
                    date.CustomFormat = "dd.MM.yyyy";
                }
                layout.Controls.Add(label, 0, row);
                layout.Controls.Add(field, 1, row);
            }
            section.Controls.Add(layout);
        }

        public static (Color Background, Color Text)? StatusColors(string? status) => status switch
        {
            "Новая" or "Не проверен" => (Color.FromArgb(235, 238, 241), Color.FromArgb(53, 62, 72)),
            "В обработке" => (Color.FromArgb(255, 237, 197), Color.FromArgb(98, 60, 12)),
            "Подтверждена" or "Проверен" => (Color.FromArgb(200, 230, 200), Color.FromArgb(20, 90, 20)),
            _ => null
        };

        /// <summary>Делает колонку ID узкой полоской вместо равной доли ширины (актуально при AutoSizeColumnsMode.Fill).</summary>
        public static void ShrinkIdColumn(DataGridView grid, string columnName = "ID", float fillWeight = 20F)
        {
            if (grid.Columns[columnName] is DataGridViewColumn column)
            {
                column.FillWeight = fillWeight;
                column.DefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
            }
        }

        public static void ApplyHeaderBanner(Label label)
        {
            label.BackColor = HeaderBack;
            label.ForeColor = HeaderText;
            label.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void ApplyAccentButton(Button button, Color? background = null)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = background ?? Accent;
            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
        }
    }
}
