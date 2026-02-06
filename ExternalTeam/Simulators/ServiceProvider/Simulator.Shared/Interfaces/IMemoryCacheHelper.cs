using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IMemoryCacheHelper
    {
        Task<List<CacheModuleApi>> GetSimulatedRequest(RequestSpec request);
        Task SetSimulatedRequest(RequestSpec request, List<ModuleApi> moduleApis);
        Task DeleteSimulatedRequest(string key);
    }
}