using Microsoft.Extensions.Logging;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IModuleRepository
    {
        Task<DbResult<Module>> GetModule(long id);
        Task<DbResult<bool>> DeleteModule(long id, int areaId, Role role);
        Task<DbResult<Module>> GetModule(long id, Role role, int areaId);
        Task<DbResult<IEnumerable<Module>>> GetModules();
        Task<DbResult<bool>> UpSertModule(List<Module> modules, long userId, int areaId, Role role);
        Task<DbResult<IEnumerable<Module>>> GetModulesByUserId(long userId);
        Task<DbResult<IEnumerable<ModuleWithUserRole>>> GetModules(string areaName, int areaId, Role role);
        Task<DbResult<Module>> GetModule(string name, Role role, int areaId);
        Task<DbResult<bool>> DeleteModuleApiAndDependencies(DbResult<ModuleApi> moduleApi);
        Task<List<Module>> GetActiveModules(List<int> areaIds);
        //Task<List<Module>> GetActiveModules(int areaId);
        Task<List<Module>> GetActiveModules(int areaId);
        //Task<DbResult<IEnumerable<Module>>> GetModules(long id, Role role, int areaId);
    }
}