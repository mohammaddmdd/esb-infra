using Simulator.Shared.Delegates;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Interfaces
{
    public interface IAppBuilder
    {
        IServiceProvider ApplicationServices { get; set; }

        IDictionary<string, object> Properties { get; }

        IAppBuilder Use(Func<SimulatorRequestDelegate, SimulatorRequestDelegate> middleware);

        //IAppBuilder New();

        SimulatorRequestDelegate Build();
        SimulatorRequestDelegate RequestDelegate { get; }
    }
}
