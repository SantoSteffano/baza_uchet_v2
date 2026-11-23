using System.Drawing.Printing;
using System.Drawing.Text;

namespace baza_uchet
{
    internal sealed class ReportDocument
    {
        private sealed record Paint(string Text, RectangleF Bounds, int Font, bool Border = false, bool Fill = false);
        private readonly List<List<Paint>> _pages = new();
        private readonly ReportContent _content;
        public Size PageSize { get; }
        public int PageCount => _pages.Count;
        private const float Margin = 40, Padding = 6;
        private static readonly StringFormat TextFormat = new(StringFormat.GenericTypographic)
            { FormatFlags = StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap };

        public ReportDocument(ReportContent content)
        {
            _content = content;
            PageSize = content.Landscape ? new Size(1123, 794) : new Size(794, 1123);
            using var bitmap = new Bitmap(1, 1);
            bitmap.SetResolution(96, 96);
            using var graphics = Graphics.FromImage(bitmap);
            using var fonts = new Fonts();
            float width = PageSize.Width - Margin * 2, bottom = PageSize.Height - 52;
            float y = 0;
            List<Paint> page = null!;

            float LineHeight(int font) => (float)Math.Ceiling(fonts[font].GetHeight(96)) + 2;
            List<string> Lines(string value, float available, int font) => Wrap(graphics, fonts[font], value, available);
            void Text(string value, float x, float top, float available, int font)
            {
                foreach (string line in Lines(value, available, font))
                {
                    page.Add(new(line, new(x, top, available, LineHeight(font)), font));
                    top += LineHeight(font);
                }
            }
            void Paragraph(string value, int font)
            {
                var lines = Lines(value, width, font);
                Text(value, Margin, y, width, font);
                y += lines.Count * LineHeight(font);
            }
            void NewPage()
            {
                page = new();
                _pages.Add(page);
                y = Margin;
                Paragraph(content.Title, 0);
                y += 5;
                Paragraph(content.Subtitle, 6);
                y += 14;
            }
            void Heading(ReportSection section, bool continuation)
            {
                Paragraph(section.Title + (continuation ? " · продолжение" : ""), 1);
                if (!string.IsNullOrEmpty(section.Note))
                {
                    y += 4;
                    Paragraph(section.Note, 4);
                }
                y += 8;
            }

            NewPage();
            bool hasSection = false;
            foreach (var section in content.Sections)
            {
                float headingHeight = Lines(section.Title, width, 1).Count * LineHeight(1) + 8 +
                    (section.Note.Length == 0 ? 0 : Lines(section.Note, width, 4).Count * LineHeight(4) + 4);
                bool table = section.Columns.Length > 0;
                float[] widths = table ? section.Columns.Select(column => width * column.Weight / section.Columns.Sum(c => c.Weight)).ToArray() :
                    new[] { width };
                var headers = section.Columns.Select((column, i) => Lines(column.Title, widths[i] - Padding * 2, 3)).ToArray();
                float headerHeight = table ? headers.Max(lines => lines.Count) * LineHeight(3) + Padding * 2 : 0;
                if (hasSection && (section.NewPage || y + headingHeight + headerHeight + 48 > bottom)) NewPage();
                Heading(section, false);
                hasSection = true;

                void TableHeader()
                {
                    if (!table) return;
                    float x = Margin;
                    for (int i = 0; i < widths.Length; i++)
                    {
                        page.Add(new("", new(x, y, widths[i], headerHeight), 3, true, true));
                        for (int line = 0; line < headers[i].Count; line++)
                            page.Add(new(headers[i][line], new(x + Padding, y + Padding + line * LineHeight(3),
                                widths[i] - Padding * 2, LineHeight(3)), 3));
                        x += widths[i];
                    }
                    y += headerHeight;
                }
                void Continue()
                {
                    NewPage();
                    Heading(section, true);
                    TableHeader();
                }

                TableHeader();
                int bodyFont = table ? 2 : 5;
                float lineHeight = LineHeight(bodyFont), gap = table ? Padding * 2 : 10;
                foreach (string[] row in section.Rows)
                {
                    if (row.Length != widths.Length) throw new InvalidOperationException("Некорректная строка отчёта.");
                    var lines = row.Select((cell, i) => Lines(cell, widths[i] - (table ? Padding * 2 : 0), bodyFont)).ToArray();
                    int count = lines.Max(cell => cell.Count), offset = 0;
                    // Move ordinary rows intact; split only a row taller than a whole usable page.
                    float completeHeight = count * lineHeight + gap;
                    float freshCapacity = bottom - (Margin + Lines(content.Title, width, 0).Count * LineHeight(0) + 5 +
                        Lines(content.Subtitle, width, 6).Count * LineHeight(6) + 14 + headingHeight + LineHeight(1) + headerHeight);
                    if (y + completeHeight > bottom && completeHeight <= freshCapacity) Continue();
                    while (offset < count)
                    {
                        int capacity = (int)Math.Floor((bottom - y - gap) / lineHeight);
                        if (capacity < 1) { Continue(); continue; }
                        int take = Math.Min(capacity, count - offset);
                        float height = take * lineHeight + gap, x = Margin;
                        for (int i = 0; i < widths.Length; i++)
                        {
                            if (table) page.Add(new("", new(x, y, widths[i], height), bodyFont, true));
                            for (int line = offset; line < Math.Min(lines[i].Count, offset + take); line++)
                                page.Add(new(lines[i][line], new(x + (table ? Padding : 0),
                                    y + (table ? Padding : 0) + (line - offset) * lineHeight,
                                    widths[i] - (table ? Padding * 2 : 0), lineHeight), bodyFont));
                            x += widths[i];
                        }
                        y += height;
                        offset += take;
                        if (offset < count) Continue();
                    }
                }
                y += 14;
            }
            for (int i = 0; i < _pages.Count; i++)
            {
                _pages[i].Add(new(content.Footer + " · " + content.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    new(Margin, PageSize.Height - 32, width - 110, 20), 4));
                _pages[i].Add(new($"Стр. {i + 1} из {_pages.Count}",
                    new(PageSize.Width - Margin - 95, PageSize.Height - 32, 100, 20), 4));
                if (_pages[i].Any(paint => paint.Bounds.Bottom > PageSize.Height - 8 || paint.Bounds.Left < 0 ||
                    paint.Bounds.Right > PageSize.Width || paint.Bounds.Top < 0))
                    throw new InvalidOperationException("Содержимое отчёта выходит за границы страницы.");
            }
        }

        public Bitmap RenderPage(int page, float scale = 1)
        {
            var bitmap = new Bitmap((int)Math.Ceiling(PageSize.Width * scale), (int)Math.Ceiling(PageSize.Height * scale));
            bitmap.SetResolution(96, 96);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            DrawPage(graphics, page, scale, scale);
            return bitmap;
        }

        private void DrawPage(Graphics graphics, int page, float scaleX, float scaleY)
        {
            var state = graphics.Save();
            graphics.ScaleTransform(scaleX, scaleY);
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var fonts = new Fonts();
            using var border = new Pen(Color.FromArgb(146, 157, 150), 0.6f);
            using var header = new SolidBrush(Color.FromArgb(232, 244, 237));
            foreach (var paint in _pages[page])
            {
                if (paint.Fill) graphics.FillRectangle(header, paint.Bounds);
                if (paint.Border) graphics.DrawRectangle(border, paint.Bounds.X, paint.Bounds.Y, paint.Bounds.Width, paint.Bounds.Height);
                if (paint.Text.Length > 0)
                    graphics.DrawString(paint.Text, fonts[paint.Font], Brushes.Black, paint.Bounds.Location, TextFormat);
            }
            graphics.Restore(state);
        }

        public bool Print(IWin32Window owner, string? pdfPath = null)
        {
            // The Windows PDF driver can misencode Cyrillic print-job metadata.
            // The document itself and the saved filename keep their Russian titles.
            string jobName = _content.Title switch
            {
                "Подавшиеся" => "VShTE - Applications",
                "Рейтинг студентов" => "VShTE - Ranking",
                _ => "VShTE - Preparatory course contract"
            };
            using var document = new PrintDocument { DocumentName = jobName, OriginAtMargins = false };
            document.PrinterSettings.MinimumPage = 1;
            document.PrinterSettings.MaximumPage = PageCount;
            document.PrinterSettings.FromPage = 1;
            document.PrinterSettings.ToPage = PageCount;
            if (pdfPath != null)
            {
                document.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!document.PrinterSettings.IsValid)
                    throw new InvalidOperationException("На этом ПК недоступен принтер Microsoft Print to PDF. Используйте кнопку «Печать» и выберите доступный PDF-принтер.");
                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = pdfPath;
            }
            else
            {
                using var dialog = new PrintDialog { Document = document, UseEXDialog = true, AllowSomePages = true };
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
            }
            document.DefaultPageSettings.PaperSize = document.PrinterSettings.PaperSizes.Cast<PaperSize>()
                .FirstOrDefault(size => size.Kind == PaperKind.A4) ?? new PaperSize("A4", 827, 1169);
            document.DefaultPageSettings.Landscape = _content.Landscape;
            document.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            int first = document.PrinterSettings.PrintRange == PrintRange.SomePages ? document.PrinterSettings.FromPage - 1 : 0;
            int last = document.PrinterSettings.PrintRange == PrintRange.SomePages ? document.PrinterSettings.ToPage - 1 : PageCount - 1;
            int index = first;
            document.BeginPrint += (_, _) => index = first;
            document.PrintPage += (_, e) =>
            {
                var graphics = e.Graphics ?? throw new InvalidOperationException("Не удалось подготовить страницу для печати.");
                var state = graphics.Save();
                graphics.PageUnit = GraphicsUnit.Pixel;
                float dpiX = graphics.DpiX, dpiY = graphics.DpiY;
                graphics.TranslateTransform(-e.PageSettings.HardMarginX * dpiX / 100, -e.PageSettings.HardMarginY * dpiY / 100);
                DrawPage(graphics, index, e.PageBounds.Width * dpiX / 100 / PageSize.Width,
                    e.PageBounds.Height * dpiY / 100 / PageSize.Height);
                graphics.Restore(state);
                e.HasMorePages = ++index <= last;
            };
            document.Print();
            return true;
        }

#if DEMO_VERIFICATION
        internal string PageText(int page) => string.Join("\n", _pages[page].Select(paint => paint.Text));
#endif

        private static List<string> Wrap(Graphics graphics, Font font, string text, float width)
        {
            var result = new List<string>();
            float Measure(string value) => graphics.MeasureString(value, font, 100000, TextFormat).Width;
            foreach (string paragraph in text.Replace("\r", "").Split('\n'))
            {
                string line = "";
                foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (line.Length > 0 && Measure(line + " " + word) > width) { result.Add(line); line = ""; }
                    string pending = word;
                    while (Measure(pending) > width)
                    {
                        int length = 1;
                        while (length < pending.Length && Measure(pending[..(length + 1)]) <= width) length++;
                        if (line.Length > 0) { result.Add(line); line = ""; }
                        result.Add(pending[..length]);
                        pending = pending[length..];
                    }
                    if (pending.Length > 0) line = line.Length == 0 ? pending : line + " " + pending;
                }
                result.Add(line);
            }
            return result;
        }

        private sealed class Fonts : IDisposable
        {
            private readonly Font[] _fonts = {
                new("Arial", 23, FontStyle.Bold, GraphicsUnit.Pixel), new("Arial", 15, FontStyle.Bold, GraphicsUnit.Pixel),
                new("Arial", 12, FontStyle.Regular, GraphicsUnit.Pixel), new("Arial", 12, FontStyle.Bold, GraphicsUnit.Pixel),
                new("Arial", 11, FontStyle.Regular, GraphicsUnit.Pixel), new("Times New Roman", 15, FontStyle.Regular, GraphicsUnit.Pixel),
                new("Arial", 12, FontStyle.Regular, GraphicsUnit.Pixel) };
            public Font this[int index] => _fonts[index];
            public void Dispose() { foreach (var font in _fonts) font.Dispose(); }
        }
    }
}
