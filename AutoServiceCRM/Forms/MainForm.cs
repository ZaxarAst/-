using AutoServiceCRM.Controllers;
using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Forms
{
    /// <summary>
    /// Главная форма приложения. Объединяет клиентов, автомобили и заказ-наряды,
    /// связывает представление с контроллерами (паттерн «Наблюдатель»), обеспечивает
    /// автосохранение и отмену операций (паттерн «Снимок»).
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly DataService _dataService;
        private readonly ClientController _clientController;
        private readonly CarController _carController;
        private readonly OrderController _orderController;
        private readonly ExportService _exportService;
        private readonly UndoManager _undoManager;

        private TabControl _tabControl;
        private DataGridView _clientsGrid, _carsGrid, _ordersGrid;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel, _userLabel;
        private TextBox _searchBox;
        private ComboBox _bodyTypeFilter;
        private CheckBox _activeOnly;
        private ToolStripMenuItem _undoItem, _redoItem;

        private System.Windows.Forms.Timer _autoSaveTimer;
        private bool _isDirty;

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            _dataService = new DataService();
            _clientController = new ClientController(_dataService);
            _carController = new CarController(_dataService);
            _orderController = new OrderController(_dataService, _carController, _clientController);
            _exportService = new ExportService(_clientController, _carController, _orderController);

            var state = new CrmState(_clientController, _carController, _orderController);
            _undoManager = new UndoManager(state);

            SetupUi();
            SetupObservers();
            SetupAutoSave();
            UpdateUiForRole(currentUser.Role);
            UpdateUndoRedoState();
        }

        private void SetupUi()
        {
            Text = "CRM для автосервиса";
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9f);

            _tabControl = new TabControl { Dock = DockStyle.Fill };

            var clientsTab = new TabPage("Клиенты");
            _clientsGrid = CreateGrid();
            _clientsGrid.DataSource = _clientController.Clients;
            ConfigureClientsGrid();
            clientsTab.Controls.Add(_clientsGrid);

            var carsTab = new TabPage("Автомобили");
            _carsGrid = CreateGrid();
            _carsGrid.DataSource = _carController.Cars;
            ConfigureCarsGrid();
            carsTab.Controls.Add(_carsGrid);

            var ordersTab = new TabPage("Заказ-наряды");
            _ordersGrid = CreateGrid();
            _ordersGrid.DataSource = _orderController.Orders;
            ConfigureOrdersGrid();
            ordersTab.Controls.Add(_ordersGrid);

            _tabControl.TabPages.AddRange(new[] { clientsTab, carsTab, ordersTab });

            _statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel("Готов") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            _userLabel = new ToolStripStatusLabel();
            _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _userLabel });

            // Порядок добавления важен для стыковки (docking): элемент с Dock=Fill
            // добавляется первым, иначе он перекрывает панель меню и инструментов,
            // скрывая полосу вкладок.
            Controls.Add(_tabControl);
            Controls.Add(_statusStrip);
            BuildToolbar();
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Сохранить", null, (s, e) => SaveAll());
            fileMenu.DropDownItems.Add("Обновить", null, (s, e) => RefreshAll());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            var editMenu = new ToolStripMenuItem("Правка");
            _undoItem = new ToolStripMenuItem("Отменить", null, (s, e) => Undo()) { ShortcutKeys = Keys.Control | Keys.Z };
            _redoItem = new ToolStripMenuItem("Повторить", null, (s, e) => Redo()) { ShortcutKeys = Keys.Control | Keys.Y };
            editMenu.DropDownItems.Add(_undoItem);
            editMenu.DropDownItems.Add(_redoItem);

            var reportMenu = new ToolStripMenuItem("Отчёты");
            reportMenu.DropDownItems.Add("Сформировать отчёт...", null, (s, e) => OpenReports());
            reportMenu.DropDownItems.Add("Статистика по статусам...", null, (s, e) => OpenStatistics());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => { using var f = new AboutForm(); f.ShowDialog(this); });

            menu.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, reportMenu, helpMenu });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void BuildToolbar()
        {
            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };

            toolbar.Items.Add(new ToolStripButton("Добавить", null, (s, e) => AddCurrent()));
            toolbar.Items.Add(new ToolStripButton("Изменить", null, (s, e) => EditCurrent()));
            toolbar.Items.Add(new ToolStripButton("Удалить", null, (s, e) => DeleteCurrent()));
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripButton("Новый заказ-наряд", null, (s, e) => CreateOrder()));
            toolbar.Items.Add(new ToolStripButton("Закрыть наряд", null, (s, e) => CloseOrder()));
            toolbar.Items.Add(new ToolStripSeparator());

            toolbar.Items.Add(new ToolStripLabel("Поиск:"));
            var searchHost = new ToolStripControlHost(_searchBox = new TextBox { Width = 160 });
            toolbar.Items.Add(searchHost);

            _bodyTypeFilter = new ComboBox { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _bodyTypeFilter.Items.Add("Все кузова");
            _bodyTypeFilter.Items.AddRange(Enum.GetNames(typeof(BodyType)));
            _bodyTypeFilter.SelectedIndex = 0;
            toolbar.Items.Add(new ToolStripControlHost(_bodyTypeFilter));

            _activeOnly = new CheckBox { Text = "Только активные", BackColor = Color.Transparent };
            toolbar.Items.Add(new ToolStripControlHost(_activeOnly));

            _searchBox.TextChanged += (s, e) => RefreshCarsView();
            _bodyTypeFilter.SelectedIndexChanged += (s, e) => RefreshCarsView();
            _activeOnly.CheckedChanged += (s, e) => RefreshCarsView();

            Controls.Add(toolbar);
        }

        private DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        private void ConfigureClientsGrid()
        {
            SetHeader(_clientsGrid, "Id", "ID");
            SetHeader(_clientsGrid, "FullName", "ФИО");
            SetHeader(_clientsGrid, "Phone", "Телефон");
            SetHeader(_clientsGrid, "Email", "Email");
            SetHeader(_clientsGrid, "TotalDebt", "Задолженность");
            SetHeader(_clientsGrid, "IsActive", "Активен");
            HideColumns(_clientsGrid, "FirstName", "LastName", "MiddleName", "Address", "RegistrationDate");

            if (_clientsGrid.Columns.Contains("TotalDebt"))
                _clientsGrid.Columns["TotalDebt"].DefaultCellStyle.Format = "C2";

            _clientsGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCurrent(); };
        }

        private void ConfigureCarsGrid()
        {
            SetHeader(_carsGrid, "Id", "ID");
            SetHeader(_carsGrid, "Make", "Марка");
            SetHeader(_carsGrid, "Model", "Модель");
            SetHeader(_carsGrid, "Year", "Год");
            SetHeader(_carsGrid, "LicensePlate", "Госномер");
            SetHeader(_carsGrid, "BodyType", "Кузов");
            SetHeader(_carsGrid, "Mileage", "Пробег");
            SetHeader(_carsGrid, "OwnerName", "Владелец");
            SetHeader(_carsGrid, "IsActive", "Активен");
            HideColumns(_carsGrid, "ClientId", "Vin", "Color", "AddedDate", "Notes", "Title");

            _carsGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null) return;
                if (_carsGrid.Columns[e.ColumnIndex].DataPropertyName == "IsActive" && e.Value is bool active)
                {
                    e.CellStyle.ForeColor = active ? Color.Green : Color.Gray;
                    e.CellStyle.Font = new Font(_carsGrid.Font, FontStyle.Bold);
                }
            };
            _carsGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCurrent(); };
        }

        private void ConfigureOrdersGrid()
        {
            SetHeader(_ordersGrid, "Id", "№");
            SetHeader(_ordersGrid, "CarInfo", "Автомобиль");
            SetHeader(_ordersGrid, "ClientName", "Клиент");
            SetHeader(_ordersGrid, "AcceptedDate", "Принят");
            SetHeader(_ordersGrid, "DueDate", "Срок");
            SetHeader(_ordersGrid, "Status", "Статус");
            SetHeader(_ordersGrid, "Cost", "Стоимость");
            SetHeader(_ordersGrid, "IsPaid", "Оплачен");
            HideColumns(_ordersGrid, "CarId", "ClientId", "CompletedDate", "Description",
                "Mechanic", "Notes", "IsClosed", "IsOverdue", "DaysOverdue");

            if (_ordersGrid.Columns.Contains("AcceptedDate")) _ordersGrid.Columns["AcceptedDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (_ordersGrid.Columns.Contains("DueDate")) _ordersGrid.Columns["DueDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (_ordersGrid.Columns.Contains("Cost")) _ordersGrid.Columns["Cost"].DefaultCellStyle.Format = "C2";

            _ordersGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null) return;
                if (_ordersGrid.Columns[e.ColumnIndex].DataPropertyName == "DueDate" &&
                    _ordersGrid.Rows[e.RowIndex].DataBoundItem is Order order && order.IsOverdue)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(_ordersGrid.Font, FontStyle.Bold);
                }
            };
        }

        private static void SetHeader(DataGridView grid, string column, string header)
        {
            if (grid.Columns.Contains(column)) grid.Columns[column].HeaderText = header;
        }

        private static void HideColumns(DataGridView grid, params string[] columns)
        {
            foreach (var column in columns)
                if (grid.Columns.Contains(column)) grid.Columns[column].Visible = false;
        }

        // ----- Паттерн «Наблюдатель»: подписка представления на события контроллеров -----
        private void SetupObservers()
        {
            EventHandler markDirty = (s, e) => MarkDirty();
            EventHandler<string> updateStatus = (s, msg) => UpdateStatus(msg);

            _clientController.DataChanged += markDirty;
            _carController.DataChanged += markDirty;
            _orderController.DataChanged += markDirty;

            _clientController.StatusChanged += updateStatus;
            _carController.StatusChanged += updateStatus;
            _orderController.StatusChanged += updateStatus;
        }

        private void SetupAutoSave()
        {
            _autoSaveTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _autoSaveTimer.Tick += (s, e) => { if (_isDirty) SaveAll(); };
            _autoSaveTimer.Start();
        }

        private void UpdateUiForRole(UserRole role)
        {
            _userLabel.Text = $"Пользователь: {_currentUser.Login} ({role})";
        }

        private void MarkDirty()
        {
            _isDirty = true;
            RefreshGrids();
        }

        private void RefreshGrids()
        {
            _clientsGrid.Refresh();
            _carsGrid.Refresh();
            _ordersGrid.Refresh();
        }

        private void UpdateStatus(string message) => _statusLabel.Text = message;

        // ----- Операции CRUD (с сохранением состояния для отмены) -----
        private void AddCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    using (var form = new ClientForm())
                        if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _clientController.AddClient(form.Client); UpdateUndoRedoState(); }
                    break;
                case 1:
                    if (_clientController.Clients.Count == 0)
                    {
                        MessageBox.Show("Сначала добавьте хотя бы одного клиента.", "Автомобили");
                        return;
                    }
                    using (var form = new CarForm(_clientController.Clients))
                        if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _carController.AddCar(form.Car); UpdateUndoRedoState(); }
                    break;
                case 2:
                    CreateOrder();
                    break;
            }
        }

        private void EditCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    if (_clientsGrid.CurrentRow?.DataBoundItem is Client client)
                        using (var form = new ClientForm(client))
                            if (form.ShowDialog(this) == DialogResult.OK)
                            {
                                _undoManager.SaveState();
                                _clientController.UpdateClient(form.Client);
                                _carController.UpdateOwnerName(form.Client.Id, form.Client.FullName);
                                UpdateUndoRedoState();
                            }
                    break;
                case 1:
                    if (_carsGrid.CurrentRow?.DataBoundItem is Car car)
                        using (var form = new CarForm(_clientController.Clients, car))
                            if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _carController.UpdateCar(form.Car); UpdateUndoRedoState(); }
                    break;
            }
        }

        private void DeleteCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    if (_clientsGrid.CurrentRow?.DataBoundItem is Client client && Confirm($"Удалить клиента «{client.FullName}»?"))
                    { _undoManager.SaveState(); _clientController.DeleteClient(client.Id); UpdateUndoRedoState(); }
                    break;
                case 1:
                    if (_carsGrid.CurrentRow?.DataBoundItem is Car car && Confirm($"Удалить автомобиль «{car.Title}»?"))
                    { _undoManager.SaveState(); _carController.DeleteCar(car.Id); UpdateUndoRedoState(); }
                    break;
            }
        }

        private void CreateOrder()
        {
            if (_carController.Cars.Count == 0)
            {
                MessageBox.Show("Сначала добавьте автомобиль.", "Заказ-наряд");
                return;
            }
            using var form = new OrderForm(_carController, _clientController);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _undoManager.SaveState();
                _orderController.CreateOrder(form.CarId, form.ClientId, form.Description, form.Mechanic, form.Cost, form.Days);
                UpdateUndoRedoState();
            }
        }

        private void CloseOrder()
        {
            if (_ordersGrid.CurrentRow?.DataBoundItem is Order order)
            {
                if (order.IsClosed) { MessageBox.Show("Заказ-наряд уже закрыт.", "Заказ-наряд"); return; }
                var paid = MessageBox.Show("Оплата получена?", "Закрытие заказ-наряда",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
                _undoManager.SaveState();
                _orderController.CloseOrder(order.Id, paid);
                UpdateUndoRedoState();
            }
            else
            {
                _tabControl.SelectedIndex = 2;
                MessageBox.Show("Выберите заказ-наряд на вкладке «Заказ-наряды».", "Заказ-наряд");
            }
        }

        private void Undo()
        {
            if (_undoManager.Undo()) UpdateStatus("Операция отменена.");
            UpdateUndoRedoState();
        }

        private void Redo()
        {
            if (_undoManager.Redo()) UpdateStatus("Операция повторена.");
            UpdateUndoRedoState();
        }

        private void UpdateUndoRedoState()
        {
            _undoItem.Enabled = _undoManager.CanUndo;
            _redoItem.Enabled = _undoManager.CanRedo;
        }

        private void RefreshCarsView()
        {
            var bodyType = _bodyTypeFilter.SelectedIndex > 0 ? Enum.Parse<BodyType>((string)_bodyTypeFilter.SelectedItem) : (BodyType?)null;
            var hasFilter = !string.IsNullOrWhiteSpace(_searchBox.Text) || bodyType.HasValue || _activeOnly.Checked;

            if (!hasFilter)
            {
                _carsGrid.DataSource = _carController.Cars;
            }
            else
            {
                var results = _carController.SearchCars(_searchBox.Text, bodyType, _activeOnly.Checked);
                _carsGrid.DataSource = new System.ComponentModel.BindingList<Car>(results);
            }
            ConfigureCarsGrid();
            UpdateStatus($"Отображается автомобилей: {_carsGrid.RowCount}");
        }

        private void OpenReports()
        {
            using var form = new ReportForm(_exportService);
            form.ShowDialog(this);
        }

        private void OpenStatistics()
        {
            using var form = new StatisticsForm(_orderController);
            form.ShowDialog(this);
        }

        private void SaveAll()
        {
            _dataService.SaveClients(_clientController.Clients.ToList());
            _dataService.SaveCars(_carController.Cars.ToList());
            _dataService.SaveOrders(_orderController.Orders.ToList());
            _isDirty = false;
            UpdateStatus($"Данные сохранены ({DateTime.Now:HH:mm:ss}).");
        }

        private void RefreshAll()
        {
            RefreshGrids();
            UpdateStatus("Данные обновлены.");
        }

        private static bool Confirm(string message)
            => MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isDirty) SaveAll();
            _autoSaveTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
