using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Interfaces
{
    public interface ISimulatorMiddlewareFactory
    {
        ISimulatorMiddleware Create(Type middlewareType);

        void Release(ISimulatorMiddleware middleware);
    }
}
