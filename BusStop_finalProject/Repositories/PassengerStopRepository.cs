using BusStop_finalProject.Interfaces;
using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Repositories
{
    public class PassengerStopRepository : IPassengerStopRepository
    {
        private readonly object _lock = new();
        private readonly List<Passenger> _waiting = new();

        public Task<int> GetWaitingCountAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_waiting.Count);
            }
        }

        public Task AddPassengerAsync(Passenger passenger)
        {
            lock (_lock)
            {
                _waiting.Add(passenger);
            }
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Passenger>> RemovePassengersAsync(int count)
        {
            lock (_lock)
            {
                var take = Math.Min(count, _waiting.Count);
                var boarded = _waiting.Take(take).ToList();
                _waiting.RemoveRange(0, take);
                return Task.FromResult<IReadOnlyList<Passenger>>(boarded);
            }
        }

        public Task<IReadOnlyList<Passenger>> GetAllWaitingPassengersAsync()
        {
            lock (_lock)
            {
                return Task.FromResult<IReadOnlyList<Passenger>>(_waiting.ToList());
            }
        }
    }

}
