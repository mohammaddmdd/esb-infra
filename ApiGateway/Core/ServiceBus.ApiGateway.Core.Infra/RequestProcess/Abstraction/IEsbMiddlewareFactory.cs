using System;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction
{
    public interface IEsbMiddlewareFactory
    {
        IEsbMiddleware Create(Type middlewareType);

        void Release(IEsbMiddleware middleware);
    }
}