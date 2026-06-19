using AutoServiceCRM.Controllers;
using AutoServiceCRM.Models;

namespace AutoServiceCRM.Forms
{
    /// <summary>
    /// Форма статистики. Демонстрирует наблюдателя: при изменении данных в
    /// контроллере график перерисовывается средствами GDI+.
    /// </summary>
    public class StatisticsForm : Form
    {
        private readonly OrderController _orderController;
        private readonly Panel _chart;

        private static readonly Dictionary<OrderStatus, string> StatusNames = new()
        {
            { OrderStatus.New, "Новый" },
            { OrderStatus.InProgress, "В работе" },
            { OrderStatus.Ready, "Готов" },
            { OrderStatus.Issued, "Выдан" },
            { OrderStatus.Cancelled, "Отменён" }
        };

        public StatisticsForm(OrderController orderController)
        {
            _orderController = orderController;

            Text = "Статистика по заказ-нарядам";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(640, 420);
            Font = new Font("Segoe UI", 9f);

            _chart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            _chart.Paint += Chart_Paint;
            Controls.Add(_chart);

            _orderController.DataChanged += OnDataChanged;
            FormClosed += (s, e) => _orderController.DataChanged -= OnDataChanged;
        }

        private void OnDataChanged(object sender, EventArgs e) => _chart.Invalidate();

        private void Chart_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var data = Enum.GetValues<OrderStatus>()
                .Select(status => (Status: status, Count: _orderController.Orders.Count(o => o.Status == status)))
                .ToList();

            int max = Math.Max(1, data.Max(d => d.Count));
            int marginLeft = 110, marginBottom = 40, marginTop = 30;
            int chartHeight = _chart.Height - marginBottom - marginTop;
            int barHeight = 28, gap = 18;
            int y = marginTop;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            g.DrawString("Количество заказ-нарядов по статусам", titleFont, Brushes.Black, marginLeft, 6);

            var colors = new[] { Color.SteelBlue, Color.Goldenrod, Color.SeaGreen, Color.MediumPurple, Color.IndianRed };

            for (int i = 0; i < data.Count; i++)
            {
                var (status, count) = data[i];
                int barWidth = (int)((double)count / max * (_chart.Width - marginLeft - 80));
                var color = colors[i % colors.Length];

                g.DrawString(StatusNames[status], Font, Brushes.Black, 8, y + 6);
                using (var brush = new SolidBrush(color))
                    g.FillRectangle(brush, marginLeft, y, Math.Max(barWidth, 1), barHeight);
                g.DrawString(count.ToString(), Font, Brushes.Black, marginLeft + Math.Max(barWidth, 1) + 6, y + 6);

                y += barHeight + gap;
                if (y > marginTop + chartHeight) break;
            }
        }
    }
}
