using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Interfaces
{
    public interface IPassengerStopRepository
    {
        Task<int> GetWaitingCountAsync();
        Task AddPassengerAsync(Passenger passenger);
        Task<IReadOnlyList<Passenger>> RemovePassengersAsync(int count);
        Task<IReadOnlyList<Passenger>> GetAllWaitingPassengersAsync();
    }
}
