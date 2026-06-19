using System.Text.Json.Serialization;

namespace AutoServiceCRM.Models
{
    /// <summary>Клиент автосервиса (владелец автомобилей).</summary>
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal TotalDebt { get; set; }

        [JsonIgnore]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public Client Clone() => (Client)MemberwiseClone();

        public override string ToString() => FullName;
    }
}
