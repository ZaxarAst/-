using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Forms
{
    /// <summary>Диалог добавления и редактирования автомобиля.</summary>
    public class CarForm : Form
    {
        private readonly List<Client> _clients;
        private TextBox _make, _model, _vin, _plate, _color, _notes;
        private NumericUpDown _year, _mileage;
        private ComboBox _bodyType, _owner;
        private CheckBox _isActive;

        public Car Car { get; private set; }

        public CarForm(IEnumerable<Client> clients, Car car = null)
        {
            _clients = clients.ToList();
            Car = car?.Clone() ?? new Car
            {
                Year = DateTime.Today.Year,
                BodyType = BodyType.Sedan,
                IsActive = true
            };
            BuildUi(car == null);
            LoadValues();
        }

        private void BuildUi(bool isNew)
        {
            Text = isNew ? "Добавление автомобиля" : "Редактирование автомобиля";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 450);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            AddLabel("Владелец:", y);
            _owner = new ComboBox { Location = new Point(150, y - 3), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var c in _clients) _owner.Items.Add(new Item(c.Id, c.FullName));
            Controls.Add(_owner);
            y += 35;

            _make = AddField("Марка:", ref y);
            _model = AddField("Модель:", ref y);

            AddLabel("Тип кузова:", y);
            _bodyType = new ComboBox { Location = new Point(150, y - 3), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            _bodyType.Items.AddRange(Enum.GetNames(typeof(BodyType)));
            Controls.Add(_bodyType);
            y += 35;

            AddLabel("Год выпуска:", y);
            _year = new NumericUpDown { Location = new Point(150, y - 3), Width = 100, Minimum = 1900, Maximum = DateTime.Today.Year + 1, Value = DateTime.Today.Year };
            Controls.Add(_year);
            y += 35;

            _plate = AddField("Госномер:", ref y);
            _vin = AddField("VIN:", ref y);
            _color = AddField("Цвет:", ref y);

            AddLabel("Пробег, км:", y);
            _mileage = new NumericUpDown { Location = new Point(150, y - 3), Width = 120, Minimum = 0, Maximum = 5000000 };
            Controls.Add(_mileage);
            y += 35;

            AddLabel("Примечание:", y);
            _notes = new TextBox { Location = new Point(150, y - 3), Width = 280, Height = 45, Multiline = true };
            Controls.Add(_notes);
            y += 55;

            _isActive = new CheckBox { Text = "На обслуживании", Location = new Point(150, y), AutoSize = true, Checked = true };
            Controls.Add(_isActive);
            y += 35;

            var ok = new Button { Text = "Сохранить", Location = new Point(240, y), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(340, y), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private TextBox AddField(string caption, ref int y)
        {
            AddLabel(caption, y);
            var box = new TextBox { Location = new Point(150, y - 3), Width = 280 };
            Controls.Add(box);
            y += 35;
            return box;
        }

        private void AddLabel(string text, int y)
            => Controls.Add(new Label { Text = text, Location = new Point(20, y), AutoSize = true });

        private void LoadValues()
        {
            var owner = _owner.Items.Cast<Item>().FirstOrDefault(i => i.Id == Car.ClientId);
            if (owner != null) _owner.SelectedItem = owner;
            else if (_owner.Items.Count > 0) _owner.SelectedIndex = 0;

            _make.Text = Car.Make;
            _model.Text = Car.Model;
            _bodyType.SelectedItem = Car.BodyType.ToString();
            if (_bodyType.SelectedIndex < 0) _bodyType.SelectedIndex = 0;
            _year.Value = Math.Clamp(Car.Year, (int)_year.Minimum, (int)_year.Maximum);
            _plate.Text = Car.LicensePlate;
            _vin.Text = Car.Vin;
            _color.Text = Car.Color;
            _mileage.Value = Math.Clamp(Car.Mileage, 0, (int)_mileage.Maximum);
            _notes.Text = Car.Notes;
            _isActive.Checked = Car.IsActive;
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            if (_owner.SelectedItem is Item owner)
            {
                Car.ClientId = owner.Id;
                Car.OwnerName = owner.ToString();
            }
            Car.Make = _make.Text.Trim();
            Car.Model = _model.Text.Trim();
            Car.BodyType = Enum.Parse<BodyType>((string)_bodyType.SelectedItem);
            Car.Year = (int)_year.Value;
            Car.LicensePlate = _plate.Text.Trim();
            Car.Vin = _vin.Text.Trim();
            Car.Color = _color.Text.Trim();
            Car.Mileage = (int)_mileage.Value;
            Car.Notes = _notes.Text.Trim();
            Car.IsActive = _isActive.Checked;

            var errors = ValidationService.ValidateCar(Car);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private sealed class Item
        {
            public int Id { get; }
            private readonly string _text;
            public Item(int id, string text) { Id = id; _text = text; }
            public override string ToString() => _text;
        }
    }
}
