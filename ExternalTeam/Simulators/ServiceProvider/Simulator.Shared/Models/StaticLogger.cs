using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models
{
    public class StaticLogger
    {
        public static Serilog.Core.Logger Logger { get; set; }
    }
}
