using BusStop_finalProject.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Services
{
    public class BusService : IBusService
    {
        private readonly IBusRepository _busRepo;
        private readonly IPassengerStopRepository _stopRepo;
        private readonly IPassengerRepository _passengerRepo;
        private readonly SemaphoreSlim _boardingSemaphore;
        private readonly Action<string> _log;

        public BusService(IBusRepository busRepo, IPassengerStopRepository stopRepo, IPassengerRepository passengerRepo, int parallelBoardingSlots, Action<string> log)
        {
            _busRepo = busRepo;
            _stopRepo = stopRepo;
            _passengerRepo = passengerRepo;
            _boardingSemaphore = new SemaphoreSlim(parallelBoardingSlots);
            _log = log;
        }

        public async Task RunOnceAsync(string busNumber, CancellationToken token)
        {
            var bus = await _busRepo.GetBusByNumberAsync(busNumber);
            if (bus is null) return;

            var waiting = await _stopRepo.GetWaitingCountAsync();
            if (waiting == 0)
            {
                _log($"Bus {bus.Number} arrived, but no passengers waiting.");
                return;
            }

            var toBoardCount = Math.Min(bus.Capacity, waiting);
            var passengersToBoard = await _stopRepo.RemovePassengersAsync(toBoardCount);

            _log($"Bus {bus.Number} arrived. Boarding {passengersToBoard.Count} passengers...");

            foreach (var p in passengersToBoard)
            {
                await Task.Delay(200, token);
                _log($"Passenger {p.Id} boarded bus {bus.Number}.");
            }

            _log($"Bus {bus.Number} departed with {passengersToBoard.Count} passengers.");
        }
    }

}
