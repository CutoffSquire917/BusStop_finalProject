using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Interfaces
{
    public interface IBusRepository
    {
        Task<Bus?> GetBusByNumberAsync(string number);
        Task AddBusAsync(Bus bus);
        Task UpdateBusAsync(Bus bus);
        Task<IReadOnlyList<Bus>> GetAllBusesAsync();
    }
}
