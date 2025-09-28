using BusStop_finalProject.Interfaces;
using BusStop_finalProject.Models;
using BusStop_finalProject.Repositories;
using BusStop_finalProject.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.UI
{
    using System.Diagnostics.Metrics;
    using System.Text;

    public static class ConsoleApp
    {
        private static readonly List<string> _history = new();
        private static readonly object _historyLock = new();

        static ConsoleApp()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
        }

        public static async Task Run()
        {
            var busRepo = new BusRepository();
            var passengerRepo = new PassengerRepository();
            var stopRepo = new PassengerStopRepository();

            await busRepo.AddBusAsync(new Bus { Number = "150", Capacity = 12 });

            var busService = new BusService(busRepo, stopRepo, passengerRepo, 3, AddHistory);
            var dispatcher = new DispatcherService(stopRepo, passengerRepo, AddHistory);

            using var cts = new CancellationTokenSource();

            _ = dispatcher.RunSimulationAsync(cts.Token);

            _ = Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    await DrawUI(stopRepo);
                    await Task.Delay(2000, cts.Token);
                }
            }, cts.Token);

            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Escape)
                {
                    cts.Cancel();
                    break;
                }
                if (key.Key == ConsoleKey.Enter)
                {
                    await busService.RunOnceAsync("150", CancellationToken.None);
                    await DrawUI(stopRepo);
                }
            }

            PrintWithColor("✅ Simulation finished.", ConsoleColor.Green);
        }

        private static async Task DrawUI(IPassengerStopRepository stopRepo)
        {
            Console.Clear();

            var waiting = await stopRepo.GetWaitingCountAsync();
            PrintWithColor("=== 🚏 Bus Terminal Simulation ===", ConsoleColor.Yellow);
            Console.Write("Passengers waiting: ");
            PrintWithColor(waiting.ToString(), ConsoleColor.Magenta);
            PrintWithColor("[Enter] Send bus", ConsoleColor.Green, false);
            Console.Write(" | ");
            PrintWithColor("[Esc] Exit", ConsoleColor.Red);
            Console.WriteLine();

            PrintWithColor("=== 📜 History (last 10 events) ===", ConsoleColor.Cyan);
            ConsoleColor variability = ConsoleColor.White;
            lock (_historyLock)
            {
                foreach (var line in _history.TakeLast(10).Reverse())
                {
                    PrintWithColor(line, variability);
                    if (variability == ConsoleColor.White) variability = ConsoleColor.Gray;
                    else variability = ConsoleColor.White;
                }
            }
        }

        private static void AddHistory(string message)
        {
            lock (_historyLock)
            {
                _history.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
                if (_history.Count > 100)
                    _history.RemoveAt(0);
            }
        }

        private static void PrintWithColor(string text, ConsoleColor color, bool newLine = true)
        {
            Console.ForegroundColor = color;
            if (newLine) Console.WriteLine(text);
            else Console.Write(text);
            Console.ResetColor();
        }

    }
}
