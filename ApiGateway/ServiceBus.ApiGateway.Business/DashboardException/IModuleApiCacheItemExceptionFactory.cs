using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.Exceptions;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IModuleApiCacheItemExceptionFactory
    {
        EntityException DuplicateCacheItem(string inputSelectorString, string cacheItemId);
        Exception InvalidApiCacheItemDelete(int apiId, Guid id);
        Exception ApiCacheItemNotFound(Guid id);
    }
}