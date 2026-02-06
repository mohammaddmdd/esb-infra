using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ORMProvider.Interfaces
{
    public interface IDbRequestHandlerServiceResolver
    {
        IDbHandler GetServiceByName(string name);
    }
}
