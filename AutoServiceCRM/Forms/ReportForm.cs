using System.Data;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Forms
{
    /// <summary>Форма формирования и экспорта отчётов в разных форматах.</summary>
    public class ReportForm : Form
    {
        private readonly ExportService _exportService;
        private ComboBox _reportType;
        private ComboBox _format;

        public ReportForm(ExportService exportService)
        {
            _exportService = exportService;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Формирование отчёта";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(400, 190);
            Font = new Font("Segoe UI", 9f);

            Controls.Add(new Label { Text = "Отчёт:", Location = new Point(20, 25), AutoSize = true });
            _reportType = new ComboBox { Location = new Point(130, 22), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            _reportType.Items.AddRange(new object[] { "Список клиентов", "Каталог автомобилей", "Журнал заказ-нарядов", "Должники" });
            _reportType.SelectedIndex = 0;
            Controls.Add(_reportType);

            Controls.Add(new Label { Text = "Формат:", Location = new Point(20, 65), AutoSize = true });
            _format = new ComboBox { Location = new Point(130, 62), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            _format.Items.AddRange(ReportFactory.GetAvailableFormats().Cast<object>().ToArray());
            _format.SelectedIndex = 0;
            Controls.Add(_format);

            var generate = new Button { Text = "Сформировать...", Location = new Point(190, 130), Width = 120 };
            generate.Click += Generate_Click;
            var cancel = new Button { Text = "Закрыть", Location = new Point(315, 130), Width = 60, DialogResult = DialogResult.Cancel };

            AcceptButton = generate;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { generate, cancel });
        }

        private void Generate_Click(object sender, EventArgs e)
        {
            var (title, data) = BuildSelected();
            var format = (string)_format.SelectedItem;
            var report = ReportFactory.CreateReport(format);

            using var dialog = new SaveFileDialog
            {
                FileName = $"{title}_{DateTime.Now:yyyyMMdd}{report.FileExtension}",
                Filter = $"{report.Description} (*{report.FileExtension})|*{report.FileExtension}"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                _exportService.Export(data, format, dialog.FileName, title);
                MessageBox.Show($"Отчёт сохранён:\n{dialog.FileName}", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка формирования отчёта", ex);
                MessageBox.Show($"Не удалось сформировать отчёт: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (string title, DataTable data) BuildSelected() => _reportType.SelectedIndex switch
        {
            0 => ("Список клиентов", _exportService.BuildClientsTable()),
            1 => ("Каталог автомобилей", _exportService.BuildCarsTable()),
            2 => ("Журнал заказ-нарядов", _exportService.BuildOrdersTable()),
            3 => ("Должники", BuildDebtors()),
            _ => ("Отчёт", _exportService.BuildClientsTable())
        };

        private DataTable BuildDebtors()
        {
            var table = _exportService.BuildClientsTable();
            for (int i = table.Rows.Count - 1; i >= 0; i--)
            {
                var debt = decimal.Parse(table.Rows[i]["Задолженность"].ToString());
                if (debt <= 0) table.Rows.RemoveAt(i);
            }
            return table;
        }
    }
}
