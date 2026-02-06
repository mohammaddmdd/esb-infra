using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Headers;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Business.Headers
{
    public class SystemHeaderResolverFactory : ISystemHeaderResolverFactory
    {
        private readonly IEnumerable<ISystemHeaderResolver> resolvers;

        public SystemHeaderResolverFactory(IEnumerable<ISystemHeaderResolver> resolvers)
        {
            this.resolvers = resolvers;
        }

        public ISystemHeaderResolver GetResolver(SystemHeaderType systemHeaderType)
        {
            return resolvers.FirstOrDefault(x => x.GetType().Name.StartsWith(systemHeaderType.ToString()));
        }
    }
}