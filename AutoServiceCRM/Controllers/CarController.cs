using System.ComponentModel;
using AutoServiceCRM.Models;
using AutoServiceCRM.Services;

namespace AutoServiceCRM.Controllers
{
    /// <summary>
    /// Контроллер автомобилей. Реализует CRUD-операции и выступает субъектом
    /// в паттерне «Наблюдатель»: уведомляет представление через события.
    /// </summary>
    public class CarController
    {
        private readonly BindingList<Car> _cars = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public CarController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Car> Cars => _cars;

        private void LoadData()
        {
            var loaded = _dataService.LoadCars();
            _cars.Clear();
            foreach (var car in loaded) _cars.Add(car);
            _nextId = _cars.Any() ? _cars.Max(c => c.Id) + 1 : 1;
        }

        public void AddCar(Car car)
        {
            car.Id = _nextId++;
            car.AddedDate = DateTime.Now;
            _cars.Add(car);
            Save();
            OnStatusChanged($"Добавлен автомобиль: {car.Title} ({car.LicensePlate})");
            OnDataChanged();
        }

        public void UpdateCar(Car car)
        {
            var index = _cars.ToList().FindIndex(c => c.Id == car.Id);
            if (index >= 0)
            {
                _cars[index] = car;
                Save();
                OnStatusChanged($"Обновлён автомобиль: {car.Title} ({car.LicensePlate})");
                OnDataChanged();
            }
        }

        public void DeleteCar(int id)
        {
            var car = _cars.FirstOrDefault(c => c.Id == id);
            if (car != null)
            {
                _cars.Remove(car);
                Save();
                OnStatusChanged($"Удалён автомобиль: {car.Title} ({car.LicensePlate})");
                OnDataChanged();
            }
        }

        public Car GetById(int id) => _cars.FirstOrDefault(c => c.Id == id);

        public List<Car> GetByClient(int clientId) => _cars.Where(c => c.ClientId == clientId).ToList();

        public List<Car> SearchCars(string searchText, BodyType? bodyType = null, bool? activeOnly = null)
        {
            var context = new CarFilterContext();
            if (!string.IsNullOrWhiteSpace(searchText)) context.AddFilter(new SearchTextFilter(searchText));
            if (bodyType.HasValue) context.AddFilter(new BodyTypeFilter(bodyType.Value));
            if (activeOnly == true) context.AddFilter(new ActiveOnlyFilter());
            return context.ApplyFilters(_cars).ToList();
        }

        /// <summary>Обновляет денормализованное имя владельца во всех его автомобилях.</summary>
        public void UpdateOwnerName(int clientId, string ownerName)
        {
            var changed = false;
            foreach (var car in _cars.Where(c => c.ClientId == clientId))
            {
                car.OwnerName = ownerName;
                changed = true;
            }
            if (changed)
            {
                Save();
                OnDataChanged();
            }
        }

        /// <summary>Полностью заменяет коллекцию (используется при отмене/повторе операций).</summary>
        public void ReplaceAll(IEnumerable<Car> cars)
        {
            _cars.Clear();
            foreach (var car in cars) _cars.Add(car);
            _nextId = _cars.Any() ? _cars.Max(c => c.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveCars(_cars.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
