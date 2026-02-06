using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation
{
    public class EsbMiddlewareFactory : IEsbMiddlewareFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public EsbMiddlewareFactory(IServiceProvider serviceProvider)
        {
            this._serviceProvider = serviceProvider;
        }
        public IEsbMiddleware? Create(Type middlewareType)
        {
            return _serviceProvider.GetRequiredService(middlewareType) as IEsbMiddleware; 
        }

        public void Release(IEsbMiddleware middleware)
        {
            
        }
    }
}
