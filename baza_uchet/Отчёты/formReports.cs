using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal sealed class formReports : Form
    {
        private sealed record Choice(int? Id, string Name) { public override string ToString() => Name; }
        private readonly ComboBox _kind = Combo();
        private readonly ComboBox _year = Combo();
        private readonly ComboBox _direction = Combo();
        private readonly ComboBox _status = Combo();
        private readonly DataGridView _grid = new();
        private readonly Label _summary = new()
        {
            Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 8, 0, 8), Margin = Padding.Empty
        };
        private readonly Button _preview = new() { Text = "Предпросмотр и печать", AutoSize = true, Enabled = false };
        private List<ReportDirection> _directions = new();
        private ReportContent? _content;
        private bool _loading;

        public formReports()
        {
            Text = "Отчёты · Подготовительное отделение";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1120, 690);
            MinimumSize = new Size(950, 520);
            BackColor = GridStyle.PageBack;
            Padding = new Padding(12);
            _kind.Items.AddRange(new object[] { "Подавшиеся", "Рейтинг студентов" });
            _kind.SelectedIndex = 0;
            _status.Items.AddRange(new object[] { "Все статусы", "Новая", "В обработке", "Подтверждена" });
            _status.SelectedIndex = 0;
            var filters = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, RowCount = 2 };
            foreach (float size in new[] { 25f, 16, 37, 22 }) filters.ColumnStyles.Add(new(SizeType.Percent, size));
            var labels = new[] { "Отчёт", "Год набора", "Направление", "Статус заявления" };
            Control[] fields = { _kind, _year, _direction, _status };
            for (int i = 0; i < fields.Length; i++)
            {
                filters.Controls.Add(new Label { Text = labels[i], AutoSize = true }, i, 0);
                filters.Controls.Add(fields[i], i, 1);
            }
            var build = new Button { Text = "Сформировать", AutoSize = true };
            GridStyle.ApplyAccentButton(build);
            build.Click += (_, _) => BuildReport();
            var reset = new Button { Text = "Сбросить фильтры", AutoSize = true };
            reset.Click += (_, _) =>
            {
                _year.SelectedIndex = 0;
                _direction.SelectedIndex = 0;
                _status.SelectedIndex = 0;
                BuildReport();
            };
            var filterActions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
            filterActions.Controls.AddRange(new Control[] { build, reset });
            GridStyle.ApplyCardGrid(_grid);
            _grid.Dock = DockStyle.Fill;
            _grid.Margin = Padding.Empty;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            _grid.GridColor = Color.FromArgb(142, 166, 153);
            _preview.Click += (_, _) =>
            {
                if (_content is not null)
                {
                    using var preview = new formReportPreview(_content);
                    FormNavigation.ShowDialog(this, preview);
                }
            };
            GridStyle.ApplyAccentButton(_preview);
            var close = new Button { Text = "Назад", AutoSize = true, DialogResult = DialogResult.Cancel };
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
            actions.Controls.AddRange(new Control[] { _preview, close });
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, _summary.Font.Height * 2 + 16));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(filters, 0, 0);
            layout.Controls.Add(filterActions, 0, 1);
            layout.Controls.Add(_summary, 0, 2);
            layout.Controls.Add(_grid, 0, 3);
            layout.Controls.Add(actions, 0, 4);
            Controls.Add(layout);
            CancelButton = close;
            AcceptButton = build;
            _year.SelectedIndexChanged += (_, _) => { UpdateDirections(); InvalidateReport(); };
            _kind.SelectedIndexChanged += (_, _) => InvalidateReport();
            _direction.SelectedIndexChanged += (_, _) => InvalidateReport();
            _status.SelectedIndexChanged += (_, _) => InvalidateReport();
            Shown += (_, _) => LoadFilters();
        }

        private static ComboBox Combo() => new()
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, DropDownWidth = 420,
            Margin = new Padding(0, 4, 8, 0)
        };

        private void LoadFilters()
        {
            try
            {
                _loading = true;
                _directions = ReportData.LoadDirections();
                _year.Items.Clear();
                _year.Items.Add(new Choice(null, "Все годы"));
                foreach (var year in ReportData.LoadYears()) _year.Items.Add(new Choice(year.Id, year.Year.ToString()));
                _year.SelectedIndex = 0;
                UpdateDirections();
            }
            catch (SqlException) { MessageBox.Show(this, "Не удалось загрузить параметры отчётов. Проверьте подключение к базе.", Text); }
            finally { _loading = false; }
            if (_year.Items.Count > 0) BuildReport();
        }

        private void UpdateDirections()
        {
            int? year = (_year.SelectedItem as Choice)?.Id;
            _direction.Items.Clear();
            _direction.Items.Add(new Choice(null, "Все направления"));
            foreach (var direction in _directions.Where(row => !year.HasValue || row.YearId == year))
                _direction.Items.Add(new Choice(direction.Id, direction.Name + " · " + direction.Year));
            _direction.SelectedIndex = 0;
        }

        private void InvalidateReport()
        {
            if (_loading) return;
            _content = null;
            _preview.Enabled = false;
            _grid.DataSource = null;
            _summary.Text = "Условия изменены. Нажмите «Сформировать».";
        }

        internal void BuildReport()
        {
            try
            {
                var filter = new ReportFilter((_year.SelectedItem as Choice)?.Id, (_direction.SelectedItem as Choice)?.Id,
                    _status.SelectedIndex > 0 ? _status.SelectedItem?.ToString() : null);
                var rows = ReportData.LoadApplications(filter);
                var kind = (ApplicantReportKind)_kind.SelectedIndex;
                string filters = $"Набор: {_year.SelectedItem}. Направление: {_direction.SelectedItem}. Статус: {_status.SelectedItem}.";
                _content = ApplicantReports.Build(kind, rows, filters);
                BindRows(ApplicantReports.Grid(kind, rows));
                _summary.Text = $"Абитуриентов — {rows.Select(row => row.StudentId).Distinct().Count()}. Заявлений — {rows.Count}. " +
                    (rows.Count == 0 ? "По выбранным условиям заявлений нет." : kind == ApplicantReportKind.Submitted
                        ? "Одна строка — одно заявление." : "Место считается внутри направления. Неполные баллы — без места. Одинаковая сумма — одинаковое место.");
                _preview.Enabled = true;
            }
            catch (SqlException)
            {
                InvalidateReport();
                _summary.Text = "Не удалось сформировать отчёт. Проверьте подключение к базе.";
                MessageBox.Show(this, _summary.Text, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindRows(System.Data.DataTable table)
        {
            var names = table.Columns.Cast<System.Data.DataColumn>().Select(column => column.ColumnName).ToArray();
            bool sameColumns = _grid.Columns.Cast<DataGridViewColumn>().Select(column => column.Name).SequenceEqual(names);
            int scroll = _grid.HorizontalScrollingOffset;
            _grid.SuspendLayout();
            try
            {
                if (!sameColumns)
                {
                    _grid.DataSource = null;
                    _grid.Columns.Clear();
                    foreach (string name in names)
                    {
                        int width = name switch
                        {
                            "ФИО" or "Вступительные испытания" => 240,
                            "Направление" => 220,
                            "Гражданство" => 210,
                            "№ заявления" => 190,
                            "Готовность баллов" => 180,
                            "Телефон" => 160,
                            "Статус" => 145,
                            "Договор заключён" => 140,
                            "Дата рождения" or "Дата подачи" => 125,
                            "Основание" or "Сумма баллов" => 120,
                            "№ дела" => 115,
                            "Год набора" => 100,
                            "Место" => 75,
                            _ => 120
                        };
                        _grid.Columns.Add(new DataGridViewTextBoxColumn
                        {
                            Name = name, HeaderText = name, DataPropertyName = name,
                            Width = (int)Math.Round(width * _grid.DeviceDpi / 96f),
                            MinimumWidth = (int)Math.Round(60 * _grid.DeviceDpi / 96f),
                            SortMode = DataGridViewColumnSortMode.NotSortable
                        });
                    }
                }
                _grid.DataSource = table;
                if (sameColumns) _grid.HorizontalScrollingOffset = scroll;
            }
            finally { _grid.ResumeLayout(true); }
        }
    }

    internal sealed class formReportPreview : Form
    {
        private readonly ReportDocument _document;
        private readonly Panel _viewport = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(211, 216, 213) };
        private readonly PictureBox _picture = new();
        private readonly Label _pageLabel = new() { AutoSize = true, Margin = new Padding(8, 9, 8, 0) };
        private readonly ComboBox _zoom = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155 };
        private readonly Button _previous = new() { Text = "←", Width = 40 };
        private readonly Button _next = new() { Text = "→", Width = 40 };
        private int _page;
        private bool _rendering;
        private bool _closed;

        public formReportPreview(ReportContent content)
        {
            _document = new(content);
            Text = content.Title + " · Предпросмотр";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 760);
            MinimumSize = new Size(800, 500);
            BackColor = GridStyle.PageBack;
            var tools = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
            _zoom.Items.AddRange(new object[] { "Страница целиком", "75 %", "100 %", "125 %", "150 %" });
            _zoom.SelectedIndex = 0;
            _previous.Click += (_, _) => { _page--; ShowPage(); };
            _next.Click += (_, _) => { _page++; ShowPage(); };
            _zoom.SelectedIndexChanged += (_, _) => ShowPage();
            var print = new Button { Text = "Печать", AutoSize = true };
            var pdf = new Button { Text = "Сохранить PDF", AutoSize = true };
            GridStyle.ApplyAccentButton(pdf);
            print.Click += (_, _) => PrintReport(null);
            pdf.Click += (_, _) =>
            {
                string filename = string.Concat(content.Title.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
                using var save = new SaveFileDialog { Filter = "Документ PDF (*.pdf)|*.pdf", DefaultExt = "pdf",
                    AddExtension = true, FileName = filename + "_" + content.CreatedAt.ToString("yyyy-MM-dd") + ".pdf" };
                if (save.ShowDialog(this) == DialogResult.OK) PrintReport(save.FileName);
            };
            var close = new Button { Text = "Назад", AutoSize = true, DialogResult = DialogResult.Cancel };
            tools.Controls.AddRange(new Control[] { _previous, _pageLabel, _next, _zoom, print, pdf, close });
            _viewport.Controls.Add(_picture);
            Controls.Add(_viewport);
            Controls.Add(tools);
            CancelButton = close;
            Shown += (_, _) => ShowPage();
            _viewport.Resize += (_, _) =>
            {
                if (!Visible || _rendering || _closed) return;
                if (_zoom.SelectedIndex == 0) ShowPage();
                else PositionPage();
            };
            FormClosed += (_, _) =>
            {
                _closed = true;
                var image = _picture.Image;
                _picture.Image = null;
                image?.Dispose();
            };
        }

        private void ShowPage()
        {
            if (_rendering || _closed || IsDisposed || Disposing) return;
            _rendering = true;
            try
            {
                float scale = _zoom.SelectedIndex switch { 1 => .75f, 2 => 1, 3 => 1.25f, 4 => 1.5f,
                    _ => Math.Max(.1f, Math.Min((_viewport.Width - 32f) / _document.PageSize.Width,
                        (_viewport.Height - 32f) / _document.PageSize.Height)) };
                var image = _document.RenderPage(_page, scale);
                var previous = _picture.Image;
                _viewport.SuspendLayout();
                try
                {
                    _viewport.AutoScrollPosition = Point.Empty;
                    _picture.Image = image;
                    _picture.Size = image.Size;
                    _viewport.AutoScrollMinSize = new Size(image.Width + 32, image.Height + 32);
                }
                finally { _viewport.ResumeLayout(true); }
                PositionPage();
                previous?.Dispose();
                _pageLabel.Text = $"Страница {_page + 1} из {_document.PageCount}";
                _previous.Enabled = _page > 0;
                _next.Enabled = _page + 1 < _document.PageCount;
            }
            finally { _rendering = false; }
        }

        private void PositionPage()
        {
            if (_picture.Image == null || _closed) return;
            Point scroll = _viewport.AutoScrollPosition;
            _picture.Location = new Point(Math.Max(16, (_viewport.ClientSize.Width - _picture.Width) / 2) + scroll.X,
                16 + scroll.Y);
        }

        private void PrintReport(string? path)
        {
            try { _document.Print(this, path); }
            catch (Exception error)
            {
                MessageBox.Show(this, "Не удалось выполнить печать. " + error.Message, Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        internal static void OpenContract(Form owner, int studentId, int applicationId)
        {
            try
            {
                using var preview = new formReportPreview(ApplicantReports.Contract(studentId, applicationId));
                FormNavigation.ShowDialog(owner, preview);
            }
            catch (SqlException)
            {
                MessageBox.Show(owner, "Не удалось загрузить сохранённый договор. Проверьте подключение к базе.", "Договор");
            }
            catch (InvalidOperationException error) { MessageBox.Show(owner, error.Message, "Договор"); }
        }
    }
}
