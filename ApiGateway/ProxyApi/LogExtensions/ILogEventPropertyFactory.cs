using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProxyApi.LogExtensions
{

    public interface ILogEventPropertyFactory
    {
        LogEventProperty CreateProperty(string name, object value, bool destructureObjects = false);
    }
}
