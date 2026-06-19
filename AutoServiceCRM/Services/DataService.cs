using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using AutoServiceCRM.Models;

namespace AutoServiceCRM.Services
{
    /// <summary>
    /// Сервис хранения данных. Отвечает за сериализацию и десериализацию
    /// коллекций предметной области в JSON-файлы каталога Data.
    /// </summary>
    public class DataService
    {
        private readonly string _dataDir;
        private readonly JsonSerializerOptions _options;

        public DataService()
        {
            _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_dataDir);

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        private string PathFor(string name) => Path.Combine(_dataDir, name);

        public bool HasData() => File.Exists(PathFor("clients.json"));

        // ----- Клиенты -----
        public List<Client> LoadClients() => Load<Client>("clients.json");
        public void SaveClients(List<Client> clients) => Save("clients.json", clients);

        // ----- Автомобили -----
        public List<Car> LoadCars() => Load<Car>("cars.json");
        public void SaveCars(List<Car> cars) => Save("cars.json", cars);

        // ----- Заказ-наряды -----
        public List<Order> LoadOrders() => Load<Order>("orders.json");
        public void SaveOrders(List<Order> orders) => Save("orders.json", orders);

        // ----- Пользователи -----
        public List<User> LoadUsers() => Load<User>("users.json");
        public void SaveUsers(List<User> users) => Save("users.json", users);

        private List<T> Load<T>(string fileName)
        {
            var path = PathFor(fileName);
            if (!File.Exists(path)) return new List<T>();

            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка чтения {fileName}", ex);
                return new List<T>();
            }
        }

        private void Save<T>(string fileName, List<T> items)
        {
            try
            {
                var json = JsonSerializer.Serialize(items, _options);
                File.WriteAllText(PathFor(fileName), json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Ошибка записи {fileName}", ex);
            }
        }

        public void InitializeSampleData()
        {
            var clients = new List<Client>
            {
                new Client { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Phone = "+7 (900) 111-22-33", Email = "ivanov@example.com", Address = "г. Елец, ул. Ленина, д. 1", RegistrationDate = DateTime.Now.AddMonths(-10), IsActive = true, TotalDebt = 0 },
                new Client { Id = 2, LastName = "Петрова", FirstName = "Мария", MiddleName = "Сергеевна", Phone = "+7 (900) 222-33-44", Email = "petrova@example.com", Address = "г. Елец, ул. Мира, д. 15", RegistrationDate = DateTime.Now.AddMonths(-6), IsActive = true, TotalDebt = 0 },
                new Client { Id = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Павлович", Phone = "+7 (900) 333-44-55", Email = "sidorov@example.com", Address = "г. Елец, ул. Коммунаров, д. 7", RegistrationDate = DateTime.Now.AddMonths(-3), IsActive = true, TotalDebt = 0 }
            };

            var cars = new List<Car>
            {
                new Car { Id = 1, ClientId = 1, OwnerName = "Иванов Иван Иванович", Make = "Lada", Model = "Vesta", Year = 2019, Vin = "XTA21099L0000001", LicensePlate = "А123ВС48", BodyType = BodyType.Sedan, Color = "Белый", Mileage = 78000, IsActive = true, AddedDate = DateTime.Now.AddMonths(-9) },
                new Car { Id = 2, ClientId = 1, OwnerName = "Иванов Иван Иванович", Make = "Toyota", Model = "Corolla", Year = 2015, Vin = "JTDBL40E199000002", LicensePlate = "В456ОР48", BodyType = BodyType.Sedan, Color = "Серебристый", Mileage = 142000, IsActive = true, AddedDate = DateTime.Now.AddMonths(-5) },
                new Car { Id = 3, ClientId = 2, OwnerName = "Петрова Мария Сергеевна", Make = "Kia", Model = "Rio", Year = 2018, Vin = "Z94C241BBLR000003", LicensePlate = "Е789КХ48", BodyType = BodyType.Hatchback, Color = "Синий", Mileage = 64000, IsActive = true, AddedDate = DateTime.Now.AddMonths(-4) },
                new Car { Id = 4, ClientId = 3, OwnerName = "Сидоров Алексей Павлович", Make = "Renault", Model = "Duster", Year = 2017, Vin = "X7LHSRGY000000004", LicensePlate = "Н321МТ48", BodyType = BodyType.SUV, Color = "Коричневый", Mileage = 98000, IsActive = true, AddedDate = DateTime.Now.AddMonths(-2) }
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, CarId = 1, ClientId = 1, CarInfo = "Lada Vesta (А123ВС48)", ClientName = "Иванов Иван Иванович", AcceptedDate = DateTime.Today.AddDays(-6), DueDate = DateTime.Today.AddDays(-2), Status = OrderStatus.InProgress, Description = "Замена масла и масляного фильтра, диагностика подвески", Mechanic = "Кузнецов А.А.", Cost = 4500m, IsPaid = false },
                new Order { Id = 2, CarId = 3, ClientId = 2, CarInfo = "Kia Rio (Е789КХ48)", ClientName = "Петрова Мария Сергеевна", AcceptedDate = DateTime.Today.AddDays(-1), DueDate = DateTime.Today.AddDays(3), Status = OrderStatus.New, Description = "Замена передних тормозных колодок", Mechanic = "Кузнецов А.А.", Cost = 3200m, IsPaid = false }
            };

            var users = new List<User>
            {
                new User { Id = 1, Login = "admin", PasswordHash = AuthService.HashPassword("admin"), Role = UserRole.Admin, CreatedAt = DateTime.Now },
                new User { Id = 2, Login = "manager", PasswordHash = AuthService.HashPassword("123456"), Role = UserRole.Manager, CreatedAt = DateTime.Now }
            };

            SaveClients(clients);
            SaveCars(cars);
            SaveOrders(orders);
            SaveUsers(users);
            Logger.LogInfo("Демонстрационные данные инициализированы.");
        }
    }
}
