namespace baza_uchet
{
    internal static class GridStyle
    {
        public static readonly Color HeaderBack = Color.FromArgb(230, 238, 245);
        public static readonly Color HeaderText = Color.FromArgb(30, 50, 70);
        public static readonly Color PageBack = Color.FromArgb(244, 245, 247);
        public static readonly Color Accent = Color.FromArgb(0, 120, 215);
        public static readonly Color ApplicationAccent = Color.FromArgb(16, 104, 89);
        public static readonly Color ExamBack = Color.FromArgb(234, 246, 240);
        public static readonly Color ContractBack = Color.FromArgb(246, 240, 250);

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

            grid.Font = new Font("Segoe UI", 10F);
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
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
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 240, 243);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(38, 46, 55);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 232, 234);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 43, 47);
            grid.RowTemplate.Height = 32;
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
