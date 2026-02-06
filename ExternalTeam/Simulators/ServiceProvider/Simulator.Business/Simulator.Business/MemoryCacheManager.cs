using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.PostmanModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Business
{
    public class MemoryCacheManager : IMemoryCacheManager
    {
        private readonly IMemoryCache _memoryCache;

        public MemoryCacheManager(IMemoryCache memoryCache)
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

        public void SetHarimPostman(Postman postman)
        {
            _memoryCache.Set(postman.Info.Name, postman.ToJson(), DateTimeOffset.Now.AddHours(1));
        }

        public string Get(string postmanName)
        {
            return _memoryCache.Get(postmanName)?.ToString();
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
