using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class ModuleApiCacheItemExceptionFactory : IModuleApiCacheItemExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public ModuleApiCacheItemExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }
        public Exception ApiCacheItemNotFound(Guid id)
        {
            return new EntityNotFoundException(typeof(ModuleApiCacheItem), id.ToString());
        }

        public EntityException DuplicateCacheItem(string inputSelectorString, string cacheItemId)
        {
            return new EntityException("Duplicate Api CacheItem", _stringLocalizer["DuplicateValue", inputSelectorString], typeof(ModuleApiCacheItem), cacheItemId);
        }

        public Exception InvalidApiCacheItemDelete(int apiId, Guid id)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete"], typeof(ModuleApiCacheItem), id.ToString());
        }
    }
}