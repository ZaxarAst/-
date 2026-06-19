using AutoServiceCRM.Models;

namespace AutoServiceCRM.Services
{
    /// <summary>
    /// Паттерн «Стратегия». Каждый фильтр автомобилей — отдельная стратегия с
    /// единым интерфейсом; контекст последовательно применяет набор фильтров.
    /// </summary>
    public interface ICarFilter
    {
        IEnumerable<Car> Filter(IEnumerable<Car> cars);
        string Description { get; }
    }

    /// <summary>Поиск по марке, модели, госномеру и VIN.</summary>
    public class SearchTextFilter : ICarFilter
    {
        private readonly string _text;
        public SearchTextFilter(string text) => _text = (text ?? string.Empty).ToLowerInvariant();

        public IEnumerable<Car> Filter(IEnumerable<Car> cars)
        {
            if (string.IsNullOrWhiteSpace(_text)) return cars;
            return cars.Where(c =>
                c.Make.ToLowerInvariant().Contains(_text) ||
                c.Model.ToLowerInvariant().Contains(_text) ||
                c.LicensePlate.ToLowerInvariant().Contains(_text) ||
                c.Vin.ToLowerInvariant().Contains(_text) ||
                c.OwnerName.ToLowerInvariant().Contains(_text));
        }

        public string Description => $"Поиск: \"{_text}\"";
    }

    /// <summary>Фильтр по типу кузова.</summary>
    public class BodyTypeFilter : ICarFilter
    {
        private readonly BodyType _bodyType;
        public BodyTypeFilter(BodyType bodyType) => _bodyType = bodyType;

        public IEnumerable<Car> Filter(IEnumerable<Car> cars) => cars.Where(c => c.BodyType == _bodyType);

        public string Description => $"Тип кузова: {_bodyType}";
    }

    /// <summary>Только автомобили, находящиеся на обслуживании.</summary>
    public class ActiveOnlyFilter : ICarFilter
    {
        public IEnumerable<Car> Filter(IEnumerable<Car> cars) => cars.Where(c => c.IsActive);
        public string Description => "Только активные";
    }

    /// <summary>Контекст стратегии: накапливает и применяет фильтры.</summary>
    public class CarFilterContext
    {
        private readonly List<ICarFilter> _filters = new();

        public void AddFilter(ICarFilter filter) => _filters.Add(filter);

        public void ClearFilters() => _filters.Clear();

        public IEnumerable<Car> ApplyFilters(IEnumerable<Car> cars)
        {
            var result = cars;
            foreach (var filter in _filters)
                result = filter.Filter(result);
            return result;
        }

        public string GetFilterDescription()
            => _filters.Count == 0 ? "Без фильтров" : string.Join(" + ", _filters.Select(f => f.Description));
    }
}
