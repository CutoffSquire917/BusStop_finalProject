using BusStop_finalProject.Interfaces;
using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Repositories
{
    public class BusRepository : IBusRepository
    {
        private readonly object _lock = new();
        private readonly Dictionary<string, Bus> _storage = new();

        public Task<Bus?> GetBusByNumberAsync(string number)
        {
            lock (_lock)
            {
                _storage.TryGetValue(number, out var bus);
                return Task.FromResult<Bus?>(bus);
            }
        }

        public Task AddBusAsync(Bus bus)
        {
            lock (_lock)
            {
                _storage[bus.Number] = bus;
            }
            return Task.CompletedTask;
        }

        public Task UpdateBusAsync(Bus bus)
        {
            lock (_lock)
            {
                if (_storage.ContainsKey(bus.Number))
                    _storage[bus.Number] = bus;
            }
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Bus>> GetAllBusesAsync()
        {
            lock (_lock)
            {
                return Task.FromResult<IReadOnlyList<Bus>>(_storage.Values.ToList());
            }
        }
    }

}
