using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Helpers
{
    public class MemoryCacheHelper : IMemoryCacheHelper
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCacheHelper(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public Task SetSimulatedRequest(RequestSpec request, List<ModuleApi> moduleApis)
        {
            return Task.Run(() =>
            {
                var cacheModels = moduleApis.Select(m => m.ToCache()).ToList();
                _memoryCache.Set($"{request.Path}#{request.HttpMethod}#{request.SoapAction}", cacheModels.ToJson());
            });
        }

        public Task<List<CacheModuleApi>> GetSimulatedRequest(RequestSpec request)
        {
            return Task.Run(() =>
             {
                 var cachedModuleApis = _memoryCache.Get($"{request.Path}#{request.HttpMethod}#{request.SoapAction}");
                 return cachedModuleApis?.ToString()?.Deserialize<List<CacheModuleApi>>();
             });
        }

        public Task DeleteSimulatedRequest(string key)
        {
            return Task.Run(() => _memoryCache.Remove(key));
        }
    }
}
