using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Simulator.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.Business
{
    public class ScenarioBusiness : IScenarioBusiness
    {
        private readonly IScenarioRepository _scenarioRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        private readonly IConfiguration _configuration;
        public ScenarioBusiness(IScenarioRepository scenarioRepository, IUserRepository userRepository, IMemoryCacheManager memoryCacheHelper, IConfiguration configuration)
        {
            _scenarioRepository = scenarioRepository;
            _userRepository = userRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _configuration = configuration;
        }

        public async Task<ApiResult<ScenarioModels.Index>> GetScenario(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _scenarioRepository.GetScenario(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ScenarioModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ScenarioModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Scenario>).FailureType);
        }

        public async Task<ApiResult<ScenarioModels.Index>> GetScenario(long id)
        {
            var result = await _scenarioRepository.GetScenario(id);
            if (result.IsSuccess)
            {
                var resultToIndex = result.ResultData.ToIndex();
                return await ApiResultSuccess<ScenarioModels.Index>.Create(resultToIndex);
            }

            return await ApiResultFailed<ScenarioModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Scenario>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ScenarioWithRoleModels.Index>>> GetScenariosByModuleApiId(long moduleApiId, HttpRequest request)
        {
            var areaName = request.GetClaimUserAreaName();
            var areaId = request.GetClaimUserArea();
            var role = request.GetClaimUserRole();
            var result = await _scenarioRepository.GetScenariosByModuleApiId(moduleApiId, areaName, areaId, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ScenarioWithRoleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ScenarioWithRoleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ScenarioWithRole>>).FailureType);
        }

        public async Task<ApiResult<ScenarioModels.AggregateCondition>> GetScenarioCondition(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _scenarioRepository.GetScenarioCondition(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ScenarioModels.AggregateCondition>.Create(result.ResultData.ToAggregateCondition());
            return await ApiResultFailed<ScenarioModels.AggregateCondition>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Scenario>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ScenarioModels.Index>>> GetScenarios()
        {
            var result = await _scenarioRepository.GetScenarios();
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ScenarioModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ScenarioModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Scenario>>).FailureType);
        }

        public async Task<ApiResult<bool>> DeleteScenario(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var existenceResult = await _scenarioRepository.GetScenario(id, role, areaId);

            var result = await _scenarioRepository.DeleteScenario(id, role, areaId);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{existenceResult.ResultData.ScenarioModuleApi.Path}#{existenceResult.ResultData.ScenarioModuleApi.HttpMethod}#{existenceResult.ResultData.ScenarioModuleApi.SoapAction}");
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<bool>> UpSertScenario(List<ScenarioModels.UpSert> scenarios, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            var dbScenarios = scenarios.Select(m => m.ToDb()).ToList();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

            var result = await _scenarioRepository.UpSertScenario(dbScenarios, user.ResultData.Id, areaId, role);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                {
                    var api = dbScenarios.FirstOrDefault();
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{api.ScenarioModuleApi.Path}#{api.ScenarioModuleApi.HttpMethod}#{api.ScenarioModuleApi.SoapAction}");
                }
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<ScenarioModels.Index>> UpdateScenarioPostman(long scenarioId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var dbScenario = await _scenarioRepository.GetScenario(scenarioId, role, areaId);
            if (dbScenario.IsSuccess)
            {
                var result = await _scenarioRepository.UpdateScenarioPostman(scenarioId);
                if (result.IsSuccess)
                {
                    if (_configuration.ToBool("UseCache"))
                    {
                        await _memoryCacheHelper.DeleteSimulatedRequest($"{dbScenario.ResultData.ScenarioModuleApi.Path}#{dbScenario.ResultData.ScenarioModuleApi.HttpMethod}#{dbScenario.ResultData.ScenarioModuleApi.SoapAction}");
                    }
                    return await ApiResultSuccess<ScenarioModels.Index>.Create(result.ResultData.ToIndex());
                }
                return await ApiResultFailed<ScenarioModels.Index>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<Scenario>).FailureType);
            }
            return await ApiResultFailed<ScenarioModels.Index>.Create(dbScenario.Message, dbScenario.RsCode, failureType: (dbScenario as DbResultFailed<Scenario>).FailureType);
        }
    }
}
