using AutoServiceCRM.Controllers;

namespace AutoServiceCRM.Forms
{
    /// <summary>Диалог создания заказ-наряда на обслуживание автомобиля.</summary>
    public class OrderForm : Form
    {
        private readonly CarController _carController;
        private readonly ClientController _clientController;
        private ComboBox _carBox;
        private TextBox _description, _mechanic;
        private NumericUpDown _cost, _days;

        public int CarId { get; private set; }
        public int ClientId { get; private set; }
        public string Description { get; private set; }
        public string Mechanic { get; private set; }
        public decimal Cost { get; private set; }
        public int Days { get; private set; }

        public OrderForm(CarController carController, ClientController clientController)
        {
            _carController = carController;
            _clientController = clientController;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Новый заказ-наряд";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, 320);
            Font = new Font("Segoe UI", 9f);

            Controls.Add(new Label { Text = "Автомобиль:", Location = new Point(20, 25), AutoSize = true });
            _carBox = new ComboBox { Location = new Point(140, 22), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var car in _carController.Cars.Where(c => c.IsActive))
                _carBox.Items.Add(new Item(car.Id, car.ClientId, $"{car.Make} {car.Model} ({car.LicensePlate}) — {car.OwnerName}"));
            if (_carBox.Items.Count > 0) _carBox.SelectedIndex = 0;
            Controls.Add(_carBox);

            Controls.Add(new Label { Text = "Работы:", Location = new Point(20, 65), AutoSize = true });
            _description = new TextBox { Location = new Point(140, 62), Width = 310, Height = 70, Multiline = true };
            Controls.Add(_description);

            Controls.Add(new Label { Text = "Мастер:", Location = new Point(20, 150), AutoSize = true });
            _mechanic = new TextBox { Location = new Point(140, 147), Width = 310 };
            Controls.Add(_mechanic);

            Controls.Add(new Label { Text = "Стоимость, ₽:", Location = new Point(20, 190), AutoSize = true });
            _cost = new NumericUpDown { Location = new Point(140, 187), Width = 120, Minimum = 0, Maximum = 10000000, DecimalPlaces = 2, Increment = 100 };
            Controls.Add(_cost);

            Controls.Add(new Label { Text = "Срок (дней):", Location = new Point(20, 225), AutoSize = true });
            _days = new NumericUpDown { Location = new Point(140, 222), Width = 80, Minimum = 1, Maximum = 90, Value = 3 };
            Controls.Add(_days);

            var ok = new Button { Text = "Создать", Location = new Point(260, 270), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(360, 270), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            if (_carBox.SelectedItem is not Item car)
            {
                MessageBox.Show("Выберите автомобиль.", "Заказ-наряд",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_description.Text))
            {
                MessageBox.Show("Укажите перечень работ.", "Заказ-наряд",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CarId = car.Id;
            ClientId = car.ClientId;
            Description = _description.Text.Trim();
            Mechanic = _mechanic.Text.Trim();
            Cost = _cost.Value;
            Days = (int)_days.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private sealed class Item
        {
            public int Id { get; }
            public int ClientId { get; }
            private readonly string _text;
            public Item(int id, int clientId, string text) { Id = id; ClientId = clientId; _text = text; }
            public override string ToString() => _text;
        }
    }
}
