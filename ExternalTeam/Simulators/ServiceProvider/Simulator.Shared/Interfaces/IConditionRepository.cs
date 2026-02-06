using Microsoft.Extensions.Logging;
using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IConditionRepository
    {
        Task<DbResult<bool>> AddCondition(Condition condition);
        Task<DbResult<bool>> DeleteCondition(long scenarioId);
        Task<DbResult<Condition>> GetCondition(long id, Role role, int areaId);
        Task<DbResult<IEnumerable<Condition>>> GetConditions();
        //Task<DbResult<IEnumerable<Condition>>> GetConditionsByScenarioId(long scenarioId, Role role, int areaId);
        //Task<DbResult<IEnumerable<ConditionWithRole>>> GetConditionsByScenarioId(long scenarioId);
        Task<DbResult<IEnumerable<ConditionWithRole>>> GetConditionsByScenarioId(long scenarioId, Role role, string areaName, int areaId);
        Task<DbResult<bool>> RemoveScenarioConditions(long scenarioId);
        Task<DbResult<bool>> SetConditionIsDeleted(long scenarioId);
        Task<DbResult<EncryptionData>> ExtractEncryptionData(long scenarioId);
        Task<DbResult<bool>> ImportCondition(Condition condition,long userId,int areaId);
    }
}