using Simulator.Shared.Models.ContextModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Delegates
{
    public delegate Task SimulatorRequestDelegate(RequestContext context);
}
