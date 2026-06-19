using System.ComponentModel;
using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Controllers
{
    /// <summary>Контроллер клиентов: CRUD-операции и уведомления представления.</summary>
    public class ClientController
    {
        private readonly BindingList<Client> _clients = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public ClientController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Client> Clients => _clients;

        private void LoadData()
        {
            var loaded = _dataService.LoadClients();
            _clients.Clear();
            foreach (var client in loaded) _clients.Add(client);
            _nextId = _clients.Any() ? _clients.Max(c => c.Id) + 1 : 1;
        }

        public void AddClient(Client client)
        {
            client.Id = _nextId++;
            client.RegistrationDate = DateTime.Now;
            _clients.Add(client);
            Save();
            OnStatusChanged($"Добавлен клиент: {client.FullName}");
            OnDataChanged();
        }

        public void UpdateClient(Client client)
        {
            var index = _clients.ToList().FindIndex(c => c.Id == client.Id);
            if (index >= 0)
            {
                _clients[index] = client;
                Save();
                OnStatusChanged($"Обновлён клиент: {client.FullName}");
                OnDataChanged();
            }
        }

        public void DeleteClient(int id)
        {
            var client = _clients.FirstOrDefault(c => c.Id == id);
            if (client != null)
            {
                _clients.Remove(client);
                Save();
                OnStatusChanged($"Удалён клиент: {client.FullName}");
                OnDataChanged();
            }
        }

        public Client GetById(int id) => _clients.FirstOrDefault(c => c.Id == id);

        public List<Client> GetDebtors() => _clients.Where(c => c.TotalDebt > 0).ToList();

        public void ReplaceAll(IEnumerable<Client> clients)
        {
            _clients.Clear();
            foreach (var client in clients) _clients.Add(client);
            _nextId = _clients.Any() ? _clients.Max(c => c.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveClients(_clients.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
