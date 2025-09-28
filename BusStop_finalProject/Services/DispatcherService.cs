using BusStop_finalProject.Interfaces;
using BusStop_finalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Services
{
    public class DispatcherService : IDispatcherService
    {
        private readonly IPassengerStopRepository _stopRepo;
        private readonly IPassengerRepository _passengerRepo;
        private readonly Action<string> _log;

        public DispatcherService(IPassengerStopRepository stopRepo, IPassengerRepository passengerRepo, Action<string> log)
        {
            _stopRepo = stopRepo;
            _passengerRepo = passengerRepo;
            _log = log;
        }

        public async Task RunSimulationAsync(CancellationToken token)
        {
            var rnd = new Random();

            while (!token.IsCancellationRequested)
            {
                var passenger = new Passenger
                {
                    Id = GeneratePassengerId(),
                    Name = $"P{Guid.NewGuid():N}".Substring(0, 4),
                    ArrivalTime = DateTime.Now
                };

                await _passengerRepo.AddPassengerAsync(passenger);
                await _stopRepo.AddPassengerAsync(passenger);

                _log($"Passenger {passenger.Id} arrived at the stop.");

                await Task.Delay(rnd.Next(3000, 6000), token);
            }
        }

        private static int _nextPassengerId = 0;
        private static int GeneratePassengerId() => Interlocked.Increment(ref _nextPassengerId);
    }

}
