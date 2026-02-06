using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IRequestManager
    {
        Task CheckRouting(RequestContext httpContext);
        Task<List<Module>> GetActiveModules(int areaId, List<int> areaIds, bool searchInGeneral);
        Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, int areaId, List<int> areaIds, bool searchInGeneral);
        List<ModuleApi> FilterModuleApisBasedOnUniqueIdentifier(List<ModuleApi> moduleApis, RequestContext httpContext, RequestSpec reqSpec);
        Task CalculateConditions(List<ModuleApi> moduleAPis, RequestContext httpContext, RequestSpec reqSpec, int areaId, List<int> areaIds, bool searchInGeneral);
        Task CalculateConditions(List<CacheModuleApi> moduleAPis, RequestContext httpContext, RequestSpec reqSpec);
        Task<RequestSpec> ExtractRequestSpec(RequestContext httpContext);
    }
}
