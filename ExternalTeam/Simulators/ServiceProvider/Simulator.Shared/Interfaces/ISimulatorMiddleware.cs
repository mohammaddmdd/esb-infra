using Simulator.Shared.Delegates;
using Simulator.Shared.Models.ContextModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface ISimulatorMiddleware
    {
        Task InvokeAsync(RequestContext context, SimulatorRequestDelegate next);
    }
}
