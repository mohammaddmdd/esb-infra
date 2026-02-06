using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Shared.Interfaces
{
    public interface IScenarioBusiness
    {
        Task<ApiResult<IEnumerable<ScenarioModels.Index>>> GetScenarios();
        Task<ApiResult<ScenarioModels.Index>> GetScenario(long id, HttpRequest request);
        Task<ApiResult<ScenarioModels.Index>> GetScenario(long id);
        Task<ApiResult<IEnumerable<ScenarioWithRoleModels.Index>>> GetScenariosByModuleApiId(long moduleApiId, HttpRequest request);
        Task<ApiResult<ScenarioModels.AggregateCondition>> GetScenarioCondition(long id, HttpRequest request);
        Task<ApiResult<bool>> DeleteScenario(long id, HttpRequest request);
        Task<ApiResult<bool>> UpSertScenario(List<ScenarioModels.UpSert> scenarios, HttpRequest request);
        //Task<ApiResult<ScenarioModels.Index>> UpdateScenarioPostman(long scenarioId);

        Task<ApiResult<ScenarioModels.Index>> UpdateScenarioPostman(long scenarioId, HttpRequest request);
    }
}