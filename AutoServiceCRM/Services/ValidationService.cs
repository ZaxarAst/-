using System.Text.RegularExpressions;
using AutoServiceCRM.Models;

namespace AutoServiceCRM.Services
{
    /// <summary>Проверка корректности данных моделей перед сохранением.</summary>
    public static class ValidationService
    {
        public static List<string> ValidateClient(Client client)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(client.LastName))
                errors.Add("Не указана фамилия клиента.");
            if (string.IsNullOrWhiteSpace(client.FirstName))
                errors.Add("Не указано имя клиента.");
            if (string.IsNullOrWhiteSpace(client.Phone))
                errors.Add("Не указан телефон клиента.");
            if (!string.IsNullOrWhiteSpace(client.Email) && !IsValidEmail(client.Email))
                errors.Add("Некорректный адрес электронной почты.");
            return errors;
        }

        public static List<string> ValidateCar(Car car)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(car.Make))
                errors.Add("Не указана марка автомобиля.");
            if (string.IsNullOrWhiteSpace(car.Model))
                errors.Add("Не указана модель автомобиля.");
            if (car.ClientId <= 0)
                errors.Add("Не выбран владелец автомобиля.");
            if (car.Year < 1900 || car.Year > DateTime.Today.Year + 1)
                errors.Add("Некорректный год выпуска.");
            if (car.Mileage < 0)
                errors.Add("Пробег не может быть отрицательным.");
            return errors;
        }

        public static bool IsValidEmail(string email)
            => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
