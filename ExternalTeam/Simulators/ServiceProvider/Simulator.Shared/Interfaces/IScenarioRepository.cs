using System.Threading.Tasks;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;

namespace Simulator.Shared.Interfaces
{
    public interface IScenarioRepository
    {
        Task<DbResult<bool>> DeleteScenario(long id, Role role, int areaId);
        Task<DbResult<Scenario>> GetScenario(long id);
        Task<DbResult<Scenario>> GetScenario(long id, Role role, int areaId);
        Task<DbResult<Scenario>> GetScenarioCondition(long id, Role role, int areaId);
        Task<DbResult<IEnumerable<Scenario>>> GetScenarios();
        Task<DbResult<IEnumerable<ScenarioWithRole>>> GetScenariosByModuleApiId(long moduleApiId, string areaName, int areaId, Role role);
        Task<DbResult<bool>> UpSertScenario(List<Scenario> Scenarios, long userId, int areaId, Role role);
        Task<DbResult<Scenario>> UpdateScenarioPostman(long id);
        Task<DbResult<bool>> SetScenarioIsDeleted(long scenarioId);
        Task<DbResult<Scenario>> ImportScenario(Scenario Scenarios, long userId, int areaId);
    }
}