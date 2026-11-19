using System.Globalization;

namespace baza_uchet
{
    internal sealed class CourseContractFields : UserControl
    {
        private const decimal MaxTuitionAmount = 9_999_999_999.99m;
        private static readonly CultureInfo AmountCulture = CultureInfo.GetCultureInfo("ru-RU");
        private readonly CheckBox _concluded = new() { Text = "Договор заключён", AutoSize = true };
        private readonly TextBox _number = new() { MaxLength = 50, MaximumSize = new Size(180, 0) };
        private readonly DateTimePicker _date = new()
            { Format = DateTimePickerFormat.Short, ShowCheckBox = true, MaximumSize = new Size(135, 0) };
        private readonly TextBox _tuitionAmount = new()
            { MaxLength = 24, PlaceholderText = "0,00", TextAlign = HorizontalAlignment.Right,
                MaximumSize = new Size(180, 0) };
        private readonly ComboBox _payerType = new()
            { DropDownStyle = ComboBoxStyle.DropDownList, MaximumSize = new Size(255, 0), DropDownWidth = 320 };
        private readonly ComboBox _relative = new()
            { DropDownStyle = ComboBoxStyle.DropDownList, MaximumSize = new Size(300, 0), DropDownWidth = 430 };
        private readonly ComboBox _estimate = new()
            { DropDownStyle = ComboBoxStyle.DropDownList, MaximumSize = new Size(255, 0), DropDownWidth = 360 };
        private readonly TextBox _companyName = new() { MaxLength = 250 };
        private readonly TextBox _inn = new() { MaxLength = 12 };
        private readonly TextBox _kpp = new() { MaxLength = 9 };
        private readonly TextBox _ogrn = new() { MaxLength = 13 };
        private readonly TextBox _legalAddress = new() { MaxLength = 300 };
        private readonly TextBox _bankAccount = new() { MaxLength = 20 };
        private readonly TextBox _bik = new() { MaxLength = 9 };
        private readonly Label _relativeLabel = new() { Text = "Родитель из карточки", AutoSize = true };
        private readonly GroupBox _company = new() { Text = "Реквизиты юридического лица", AutoSize = true, Dock = DockStyle.Top };

        public CourseContractFields()
        {
            Dock = DockStyle.Fill;
            AutoScroll = true;
            Padding = new Padding(10);
            BackColor = GridStyle.PageBack;
            _date.Checked = false;
            AddEstimate(0, "Не выбрана");
            _estimate.SelectedIndex = 0;
            _payerType.Items.AddRange(new object[] { "Абитуриент сам за себя", "Физическое лицо", "Юридическое лицо" });
            _relative.DisplayMember = nameof(Relative.Name);

            var requisites = CreateFieldsLayout();
            AddField(requisites, "Наименование", _companyName);
            AddField(requisites, "ИНН", _inn);
            AddField(requisites, "КПП", _kpp);
            AddField(requisites, "ОГРН", _ogrn);
            AddField(requisites, "Юридический адрес", _legalAddress);
            AddField(requisites, "Расчётный счёт", _bankAccount);
            AddField(requisites, "БИК", _bik);
            _company.Controls.Add(requisites);

            var contract = new GroupBox { Text = "Реквизиты и оплата", AutoSize = true, Dock = DockStyle.Top };
            GridStyle.FillFieldSection(contract, 155, 300, (new Label { Text = "" }, _concluded),
                (new Label { Text = "Номер договора" }, _number),
                (new Label { Text = "Дата договора" }, _date), (new Label { Text = "Сумма за обучение, ₽" }, _tuitionAmount),
                (new Label { Text = "Смета" }, _estimate));
            var customer = new GroupBox
            {
                Text = "Заказчик", AutoSize = true, Dock = DockStyle.Top,
                BackColor = Color.White, ForeColor = GridStyle.HeaderText, Padding = new Padding(12)
            };
            var customerFields = CreateFieldsLayout();
            AddField(customerFields, "С кем заключён договор", _payerType);
            AddField(customerFields, _relativeLabel, _relative);
            customerFields.Controls.Add(_company, 0, customerFields.RowCount++);
            customerFields.SetColumnSpan(_company, 2);
            customer.Controls.Add(customerFields);
            Controls.Add(customer);
            Controls.Add(contract);
            Controls.Add(GridStyle.CreateHint("Отметьте «Договор заключён» после подписания договора."));

            _payerType.SelectedIndexChanged += (_, _) => UpdatePayerFields();
            _payerType.SelectedIndex = 0;
        }

        public void AddEstimate(int id, string name) => _estimate.Items.Add(new CourseLookupItem(id, name));

        public void AddRelative(int id, string name) => _relative.Items.Add(new Relative(id, name));

        public void LoadValues(Contract contract)
        {
            _number.Text = contract.Number;
            _concluded.Checked = contract.Concluded;
            if (contract.Date is DateTime date)
                _date.Value = date;
            _date.Checked = contract.Date.HasValue;
            _tuitionAmount.Text = contract.TuitionAmount?.ToString("N2", AmountCulture) ?? "";
            _estimate.SelectedItem = _estimate.Items.Cast<CourseLookupItem>()
                .FirstOrDefault(estimate => estimate.Id == (contract.EstimateId ?? 0));
            _payerType.SelectedIndex = (int)contract.Payer;
            for (int i = 0; i < _relative.Items.Count; i++)
            {
                if (_relative.Items[i] is Relative relative && relative.Id == contract.RelativeId)
                {
                    _relative.SelectedIndex = i;
                    break;
                }
            }

            _companyName.Text = contract.CompanyName;
            _inn.Text = contract.Inn;
            _kpp.Text = contract.Kpp;
            _ogrn.Text = contract.Ogrn;
            _legalAddress.Text = contract.LegalAddress;
            _bankAccount.Text = contract.BankAccount;
            _bik.Text = contract.Bik;
        }

        public Contract ReadValues()
        {
            int? estimateId = _estimate.SelectedItem is CourseLookupItem estimate && estimate.Id != 0 ? estimate.Id : null;
            var payer = (PayerType)_payerType.SelectedIndex;
            var relativeId = (_relative.SelectedItem as Relative)?.Id;
            if (payer == PayerType.Relative && relativeId == null)
                throw new ArgumentException("Выберите родителя на вкладке «Договор». При необходимости добавьте его в разделе «Семья».");

            bool legalEntity = payer == PayerType.Company;
            var contract = new Contract(
                EmptyAsNull(_number.Text), _date.Checked ? _date.Value.Date : null, ReadTuitionAmount(), estimateId, payer,
                payer == PayerType.Relative ? relativeId : null,
                legalEntity ? EmptyAsNull(_companyName.Text) : null,
                legalEntity ? EmptyAsNull(_inn.Text) : null,
                legalEntity ? EmptyAsNull(_kpp.Text) : null,
                legalEntity ? EmptyAsNull(_ogrn.Text) : null,
                legalEntity ? EmptyAsNull(_legalAddress.Text) : null,
                legalEntity ? EmptyAsNull(_bankAccount.Text) : null,
                legalEntity ? EmptyAsNull(_bik.Text) : null, _concluded.Checked);

            if (contract.HasDetails && !contract.TuitionAmount.HasValue)
                throw new ArgumentException("Укажите сумму за обучение на вкладке «Договор».");
            if (contract.Concluded && (contract.Number is null || !contract.Date.HasValue))
                throw new ArgumentException("Для заключённого договора укажите номер и дату.");
            return contract;
        }

        private decimal? ReadTuitionAmount()
        {
            if (string.IsNullOrWhiteSpace(_tuitionAmount.Text))
                return null;

            string value = _tuitionAmount.Text.Trim().Replace(" ", "").Replace("\u00a0", "").Replace("\u202f", "").Replace(',', '.');
            if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amount) ||
                amount < 0.01m || amount > MaxTuitionAmount || decimal.Round(amount, 2) != amount)
                throw new ArgumentException("Введите сумму от 0,01 до 9 999 999 999,99 ₽ с точностью до копеек.");
            return amount;
        }

        private void UpdatePayerFields()
        {
            _relativeLabel.Visible = _relative.Visible = _payerType.SelectedIndex == (int)PayerType.Relative;
            _company.Visible = _payerType.SelectedIndex == (int)PayerType.Company;
        }

        private static string? EmptyAsNull(string text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        private static TableLayoutPanel CreateFieldsLayout()
        {
            var layout = new TableLayoutPanel { ColumnCount = 3, Dock = DockStyle.Top, AutoSize = true };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return layout;
        }

        private static void AddField(TableLayoutPanel layout, string name, Control field) =>
            AddField(layout, new Label { Text = name, AutoSize = true }, field);

        private static void AddField(TableLayoutPanel layout, Label label, Control field)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            label.Anchor = AnchorStyles.Left;
            field.Dock = DockStyle.Fill;
            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(field, 1, row);
        }

        private sealed record Relative(int Id, string Name);

        internal enum PayerType : byte { Applicant, Relative, Company }

        internal sealed record Contract(
            string? Number, DateTime? Date, decimal? TuitionAmount, int? EstimateId, PayerType Payer, int? RelativeId,
            string? CompanyName, string? Inn, string? Kpp, string? Ogrn, string? LegalAddress,
            string? BankAccount, string? Bik, bool Concluded)
        {
            public bool HasDetails => Number != null || Date.HasValue || TuitionAmount.HasValue ||
                EstimateId.HasValue || Payer != PayerType.Applicant || Concluded;
        }
    }
}
