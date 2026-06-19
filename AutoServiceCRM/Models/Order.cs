using System.Text.Json.Serialization;

namespace AutoServiceCRM.Models
{
    /// <summary>Заказ-наряд: связывает автомобиль и клиента с перечнем работ.</summary>
    public class Order
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int ClientId { get; set; }
        public DateTime AcceptedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public OrderStatus Status { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Mechanic { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public bool IsPaid { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Денормализованные данные для отображения в таблицах.
        public string CarInfo { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsClosed => Status == OrderStatus.Issued || Status == OrderStatus.Cancelled;

        [JsonIgnore]
        public bool IsOverdue => !IsClosed && DateTime.Today > DueDate;

        [JsonIgnore]
        public int DaysOverdue => IsOverdue ? (DateTime.Today - DueDate).Days : 0;

        public Order Clone() => (Order)MemberwiseClone();

        public override string ToString() => $"Заказ-наряд №{Id} — {CarInfo}";
    }
}
