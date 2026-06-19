using System.ComponentModel;
using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Controllers
{
    /// <summary>
    /// Контроллер заказ-нарядов. Координирует работу контроллеров автомобилей и
    /// клиентов: при создании связывает автомобиль с клиентом, при закрытии
    /// неоплаченного наряда увеличивает задолженность клиента.
    /// </summary>
    public class OrderController
    {
        private readonly BindingList<Order> _orders = new();
        private readonly DataService _dataService;
        private readonly CarController _carController;
        private readonly ClientController _clientController;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public OrderController(DataService dataService, CarController carController, ClientController clientController)
        {
            _dataService = dataService;
            _carController = carController;
            _clientController = clientController;
            LoadData();
        }

        public BindingList<Order> Orders => _orders;

        private void LoadData()
        {
            var loaded = _dataService.LoadOrders();
            _orders.Clear();
            foreach (var order in loaded) _orders.Add(order);
            _nextId = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
        }

        public bool CreateOrder(int carId, int clientId, string description, string mechanic, decimal cost, int days = 3)
        {
            var car = _carController.GetById(carId);
            var client = _clientController.GetById(clientId);
            if (car == null || client == null) return false;

            var order = new Order
            {
                Id = _nextId++,
                CarId = carId,
                ClientId = clientId,
                CarInfo = $"{car.Title} ({car.LicensePlate})",
                ClientName = client.FullName,
                AcceptedDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(days),
                Status = OrderStatus.New,
                Description = description,
                Mechanic = mechanic,
                Cost = cost,
                IsPaid = false
            };
            _orders.Add(order);
            Save();
            OnStatusChanged($"Создан заказ-наряд №{order.Id} на «{car.Title}» для {client.FullName}.");
            OnDataChanged();
            return true;
        }

        public void SetStatus(int orderId, OrderStatus status)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null) return;
            order.Status = status;
            Save();
            OnStatusChanged($"Заказ-наряд №{order.Id}: статус «{status}».");
            OnDataChanged();
        }

        /// <summary>Закрывает наряд (выдаёт автомобиль). Неоплаченная сумма уходит в долг клиента.</summary>
        public void CloseOrder(int orderId, bool isPaid)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null || order.IsClosed) return;

            order.Status = OrderStatus.Issued;
            order.CompletedDate = DateTime.Today;
            order.IsPaid = isPaid;

            if (!isPaid && order.Cost > 0)
            {
                var client = _clientController.GetById(order.ClientId);
                if (client != null)
                {
                    client.TotalDebt += order.Cost;
                    _clientController.UpdateClient(client);
                }
            }

            Save();
            OnStatusChanged($"Заказ-наряд №{order.Id} закрыт. Оплата: {(isPaid ? "получена" : "в долг")} ({order.Cost:C}).");
            OnDataChanged();
        }

        public List<Order> GetOverdueOrders() => _orders.Where(o => o.IsOverdue).ToList();

        public List<Order> GetByCar(int carId) => _orders.Where(o => o.CarId == carId).ToList();

        public void ReplaceAll(IEnumerable<Order> orders)
        {
            _orders.Clear();
            foreach (var order in orders) _orders.Add(order);
            _nextId = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveOrders(_orders.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
