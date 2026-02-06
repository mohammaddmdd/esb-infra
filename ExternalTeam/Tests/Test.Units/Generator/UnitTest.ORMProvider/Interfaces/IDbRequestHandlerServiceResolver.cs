using System;
using System.Collections.Generic;
using System.Text;

namespace UnitTest.Interfaces
{
    public interface IDbRequestHandlerServiceResolver
    {
        IDbHandler GetServiceByName(string name);
    }
}
