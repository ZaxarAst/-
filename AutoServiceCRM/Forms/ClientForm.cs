using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Forms
{
    /// <summary>Диалог добавления и редактирования клиента.</summary>
    public class ClientForm : Form
    {
        private TextBox _lastName, _firstName, _middleName, _phone, _email, _address;
        private CheckBox _isActive;

        public Client Client { get; private set; }

        public ClientForm(Client client = null)
        {
            Client = client?.Clone() ?? new Client { IsActive = true };
            BuildUi(client == null);
            LoadValues();
        }

        private void BuildUi(bool isNew)
        {
            Text = isNew ? "Добавление клиента" : "Редактирование клиента";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 320);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            _lastName = AddField("Фамилия:", ref y);
            _firstName = AddField("Имя:", ref y);
            _middleName = AddField("Отчество:", ref y);
            _phone = AddField("Телефон:", ref y);
            _email = AddField("Email:", ref y);
            _address = AddField("Адрес:", ref y);

            _isActive = new CheckBox { Text = "Активен", Location = new Point(150, y), AutoSize = true, Checked = true };
            Controls.Add(_isActive);
            y += 40;

            var ok = new Button { Text = "Сохранить", Location = new Point(220, y), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(320, y), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private TextBox AddField(string caption, ref int y)
        {
            Controls.Add(new Label { Text = caption, Location = new Point(20, y), AutoSize = true });
            var box = new TextBox { Location = new Point(150, y - 3), Width = 260 };
            Controls.Add(box);
            y += 35;
            return box;
        }

        private void LoadValues()
        {
            _lastName.Text = Client.LastName;
            _firstName.Text = Client.FirstName;
            _middleName.Text = Client.MiddleName;
            _phone.Text = Client.Phone;
            _email.Text = Client.Email;
            _address.Text = Client.Address;
            _isActive.Checked = Client.IsActive;
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            Client.LastName = _lastName.Text.Trim();
            Client.FirstName = _firstName.Text.Trim();
            Client.MiddleName = _middleName.Text.Trim();
            Client.Phone = _phone.Text.Trim();
            Client.Email = _email.Text.Trim();
            Client.Address = _address.Text.Trim();
            Client.IsActive = _isActive.Checked;

            var errors = ValidationService.ValidateClient(Client);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
