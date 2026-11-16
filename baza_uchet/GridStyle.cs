namespace baza_uchet
{
    internal static class GridStyle
    {
        public static readonly Color HeaderBack = Color.FromArgb(230, 238, 245);
        public static readonly Color HeaderText = Color.FromArgb(30, 50, 70);
        public static readonly Color PageBack = Color.FromArgb(244, 245, 247);
        public static readonly Color Accent = Color.FromArgb(0, 120, 215);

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

        public static void ApplyAccentButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
        }
    }
}
