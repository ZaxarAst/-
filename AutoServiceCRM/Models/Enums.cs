namespace AutoServiceCRM.Models
{
    /// <summary>Состояние заказ-наряда в автосервисе.</summary>
    public enum OrderStatus
    {
        New,
        InProgress,
        Ready,
        Issued,
        Cancelled
    }

    /// <summary>Тип кузова автомобиля.</summary>
    public enum BodyType
    {
        Sedan,
        Hatchback,
        Universal,
        SUV,
        Crossover,
        Pickup,
        Minivan,
        Coupe,
        Other
    }

    /// <summary>Роль пользователя системы.</summary>
    public enum UserRole
    {
        Admin,
        Manager,
        Mechanic
    }
}
