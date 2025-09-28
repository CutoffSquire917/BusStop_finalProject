using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusStop_finalProject.Interfaces
{
    public interface IDispatcherService
    {
        Task RunSimulationAsync(CancellationToken token);
    }

}
