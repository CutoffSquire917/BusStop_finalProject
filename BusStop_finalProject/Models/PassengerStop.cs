using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Models
{
    public class PassengerStop
    {
        private readonly object _lock = new();
        private readonly List<Passenger> _waitingPassengers = new();

        public IReadOnlyList<Passenger> WaitingPassengers
        {
            get
            {
                lock (_lock)
                {
                    return _waitingPassengers.ToList();
                }
            }
        }

    }
}
