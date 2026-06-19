using System.Data;
using AutoServiceCRM.Controllers;

namespace AutoServiceCRM.Services
{
    /// <summary>
    /// Формирует наборы данных (DataTable) для отчётов и сохраняет их в файл
    /// через фабрику отчётов <see cref="ReportFactory"/>.
    /// </summary>
    public class ExportService
    {
        private readonly ClientController _clients;
        private readonly CarController _cars;
        private readonly OrderController _orders;

        public ExportService(ClientController clients, CarController cars, OrderController orders)
        {
            _clients = clients;
            _cars = cars;
            _orders = orders;
        }

        public DataTable BuildClientsTable()
        {
            var table = NewTable("ID", "ФИО", "Телефон", "Email", "Дата регистрации", "Задолженность", "Активен");
            foreach (var c in _clients.Clients)
                table.Rows.Add(c.Id, c.FullName, c.Phone, c.Email,
                    c.RegistrationDate.ToString("dd.MM.yyyy"), c.TotalDebt.ToString("0.00"),
                    c.IsActive ? "да" : "нет");
            return table;
        }

        public DataTable BuildCarsTable()
        {
            var table = NewTable("ID", "Марка", "Модель", "Год", "Госномер", "VIN", "Кузов", "Пробег", "Владелец");
            foreach (var c in _cars.Cars)
                table.Rows.Add(c.Id, c.Make, c.Model, c.Year, c.LicensePlate, c.Vin,
                    c.BodyType, c.Mileage, c.OwnerName);
            return table;
        }

        public DataTable BuildOrdersTable()
        {
            var table = NewTable("ID", "Автомобиль", "Клиент", "Принят", "Срок", "Статус", "Стоимость", "Оплачен");
            foreach (var o in _orders.Orders)
                table.Rows.Add(o.Id, o.CarInfo, o.ClientName,
                    o.AcceptedDate.ToString("dd.MM.yyyy"), o.DueDate.ToString("dd.MM.yyyy"),
                    o.Status, o.Cost.ToString("0.00"), o.IsPaid ? "да" : "нет");
            return table;
        }

        public void Export(DataTable data, string format, string filePath, string title)
        {
            var report = ReportFactory.CreateReport(format);
            report.Generate(data, filePath, title);
            Logger.LogInfo($"Сформирован отчёт «{title}» в формате {format}: {filePath}");
        }

        private static DataTable NewTable(params string[] columns)
        {
            var table = new DataTable();
            foreach (var name in columns) table.Columns.Add(name);
            return table;
        }
    }
}
