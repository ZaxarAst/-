using AutoServiceCRM.Controllers;
using AutoServiceCRM.Models;

namespace AutoServiceCRM.Services
{
    /// <summary>
    /// Паттерн «Снимок» (Memento). Хранит копию состояния клиентов, автомобилей
    /// и заказ-нарядов на определённый момент времени.
    /// </summary>
    public class CrmMemento
    {
        public List<Client> Clients { get; }
        public List<Car> Cars { get; }
        public List<Order> Orders { get; }
        public DateTime Timestamp { get; }

        public CrmMemento(IEnumerable<Client> clients, IEnumerable<Car> cars, IEnumerable<Order> orders)
        {
            Clients = clients.Select(c => c.Clone()).ToList();
            Cars = cars.Select(c => c.Clone()).ToList();
            Orders = orders.Select(o => o.Clone()).ToList();
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>Originator: создаёт и восстанавливает снимок состояния по контроллерам.</summary>
    public class CrmState
    {
        private readonly ClientController _clients;
        private readonly CarController _cars;
        private readonly OrderController _orders;

        public CrmState(ClientController clients, CarController cars, OrderController orders)
        {
            _clients = clients;
            _cars = cars;
            _orders = orders;
        }

        public CrmMemento Save() => new(_clients.Clients, _cars.Cars, _orders.Orders);

        public void Restore(CrmMemento memento)
        {
            _clients.ReplaceAll(memento.Clients);
            _cars.ReplaceAll(memento.Cars);
            _orders.ReplaceAll(memento.Orders);
        }
    }

    /// <summary>Caretaker: управляет историей снимков для операций отмены и повтора.</summary>
    public class UndoManager
    {
        private Stack<CrmMemento> _undo = new();
        private readonly Stack<CrmMemento> _redo = new();
        private readonly CrmState _state;
        private const int MaxHistory = 50;

        public UndoManager(CrmState state) => _state = state;

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

       
        public void SaveState()
        {
            _undo.Push(_state.Save());
            _redo.Clear();

            if (_undo.Count > MaxHistory)
            {
                var list = _undo.ToList();
                list.RemoveAt(list.Count - 1);
                list.Reverse();
                _undo = new Stack<CrmMemento>(list);
            }
        }

        public bool Undo()
        {
            if (_undo.Count == 0) return false;
            _redo.Push(_state.Save());
            _state.Restore(_undo.Pop());
            return true;
        }

        public bool Redo()
        {
            if (_redo.Count == 0) return false;
            _undo.Push(_state.Save());
            _state.Restore(_redo.Pop());
            return true;
        }
    }
}
