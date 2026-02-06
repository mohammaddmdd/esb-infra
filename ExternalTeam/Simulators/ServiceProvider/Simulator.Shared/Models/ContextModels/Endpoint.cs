using Simulator.Shared.Delegates;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.ContextModels
{
    public class Endpoint
    {
        public SimulatorRequestDelegate MyRequestDelegate { get; internal set; }
        public string DisplayName { get; set; }
    }
}
