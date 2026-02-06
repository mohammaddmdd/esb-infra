using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Interfaces
{
    public interface IDbRequestHandlerServiceResolver
    {
        IDbHandler GetServiceByName(string name);
    }
}
