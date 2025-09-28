using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Interfaces
{
    public interface IPassengerRepository
    {
        Task AddPassengerAsync(Passenger passenger);
        Task RemovePassengerAsync(int passengerId);
        Task<Passenger?> GetPassengerByIdAsync(int passengerId);
        Task<IReadOnlyList<Passenger>> GetAllPassengersAsync();
        Task UpdatePassengerAsync(Passenger passenger);
    }
}
