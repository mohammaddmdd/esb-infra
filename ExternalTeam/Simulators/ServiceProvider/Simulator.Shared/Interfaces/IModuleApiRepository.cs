using Microsoft.Extensions.Logging;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.PostmanModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IModuleApiRepository
    {
        Task<DbResult<ModuleApi>> GetModuleApi(long id);
        Task<DbResult<bool>> DeleteModuleApi(long id, Role role, int areaId);
        Task<DbResult<ModuleApi>> GetModuleApi(long id, Role role, int areaId);
        Task<DbResult<IEnumerable<ModuleApi>>> GetModuleApis(Role role, int areaId);
        Task<DbResult<IEnumerable<ModuleApiWithRole>>> GetModuleApisByModuleId(long moduleId, string areaName, int areaId, Role role);
        Task<DbResult<bool>> UpSertModuleApi(List<ModuleApi> ModuleApis, long userId, int areaId, Role role);
        Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, int areaId);
        Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(List<Module> moduleQuery, RequestSpec reqSpec, List<int> areaIds);
        Task<DbResult<bool>> SetModuleApiIsDeleted(long moduleApiId);
        Task<DbResult<ModuleApi>> GetModuleApi(string moduleApiname, string moduleName, Role role, int areaId); 
        //Task<List<ModuleApi>> GetModuleApisByPathAndSoapAction(IQueryable<Module> moduleQuery, RequestSpec reqSpec);
        Task<DbResult<Postman>> UpdateModuleApiScenariosPostmans(long moduleId);
        Task<DbResult<Template>> GetModuleApiTemplate(long id, Role role, int areaId);

        Task<DbResult<ModuleApi>> ImportModuleApi(ModuleApi moduleApi);
        Task<DbResult<IEnumerable<ModuleApi>>> ExportModuleApisByModuleId(long moduleId);
    }
}