using BusStop_finalProject.Interfaces;
using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Repositories
{
    public class PassengerRepository : IPassengerRepository
    {
        private readonly object _lock = new();
        private readonly Dictionary<int, Passenger> _storage = new();

        public Task AddPassengerAsync(Passenger passenger)
        {
            lock (_lock)
            {
                _storage[passenger.Id] = passenger;
            }
            return Task.CompletedTask;
        }

        public Task RemovePassengerAsync(int passengerId)
        {
            lock (_lock)
            {
                _storage.Remove(passengerId);
            }
            return Task.CompletedTask;
        }

        public Task<Passenger?> GetPassengerByIdAsync(int passengerId)
        {
            lock (_lock)
            {
                _storage.TryGetValue(passengerId, out var p);
                return Task.FromResult<Passenger?>(p);
            }
        }

        public Task<IReadOnlyList<Passenger>> GetAllPassengersAsync()
        {
            lock (_lock)
            {
                return Task.FromResult<IReadOnlyList<Passenger>>(_storage.Values.ToList());
            }
        }

        public Task UpdatePassengerAsync(Passenger passenger)
        {
            lock (_lock)
            {
                if (_storage.ContainsKey(passenger.Id))
                    _storage[passenger.Id] = passenger;
            }
            return Task.CompletedTask;
        }
    }

}
