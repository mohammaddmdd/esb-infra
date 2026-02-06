using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IConditionBusiness
    {
        Task<ApiResult<bool>> DeleteCondition(long id, HttpRequest request);
        Task<ApiResult<ConditionModels.Index>> GetCondition(long id, HttpRequest request);
        Task<ApiResult<IEnumerable<ConditionModels.Index>>> GetConditions();
        //Task<ApiResult<IEnumerable<ConditionModels.Index>>> GetConditionsByScenarioId(long scenarioId, HttpRequest request);
        Task<ApiResult<IEnumerable<ConditionWithRoleModels.Index>>> GetConditionsByScenarioId(long scenarioId, HttpRequest request);
        Task<ApiResult<bool>> InsertCondition(List<ConditionModels.DTO> DTOConditions, HttpRequest request);
    }
}