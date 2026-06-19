using System.Text.Json.Serialization;

namespace AutoServiceCRM.Models
{
    /// <summary>Автомобиль клиента, обслуживаемый в автосервисе.</summary>
    public class Car
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Vin { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public BodyType BodyType { get; set; }
        public string Color { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime AddedDate { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Денормализованное имя владельца — для отображения в таблицах.
        public string OwnerName { get; set; } = string.Empty;

        [JsonIgnore]
        public string Title => $"{Make} {Model}".Trim();

        public Car Clone() => (Car)MemberwiseClone();

        public override string ToString() => $"{Make} {Model} ({LicensePlate})";
    }
}
