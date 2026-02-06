using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Interfaces;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Extensions;
using Newtonsoft.Json;
using Simulator.Shared.Models.PostmanModels;

namespace Simulator.Business
{
    public class ModuleApiBusiness : IModuleApiBusiness
    {
        private readonly IModuleApiRepository _moduleApiRepository;
        private readonly IScenarioRepository _scenarioApiRepository;
        private readonly IConditionRepository _conditionApiRepository;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public ModuleApiBusiness(IModuleApiRepository moduleApiRepository, IUserRepository userRepository, IMemoryCacheManager memoryCacheHelper, IScenarioRepository scenarioRepository ,IConditionRepository conditionRepository, IConfiguration configuration)
        {
            _moduleApiRepository = moduleApiRepository;
            _conditionApiRepository= conditionRepository;
            _scenarioApiRepository= scenarioRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<ApiResult<ModuleApiModels.Index>> GetModuleApi(long id)
        {
            var result = await _moduleApiRepository.GetModuleApi(id);
            if (result.IsSuccess)
                return await ApiResultSuccess<ModuleApiModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ModuleApiModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<ModuleApi>).FailureType);
        }

        public async Task<ApiResult<ModuleApiModels.Index>> GetModuleApi(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _moduleApiRepository.GetModuleApi(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ModuleApiModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ModuleApiModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<ModuleApi>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ModuleApiModels.Index>>> GetModuleApis(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _moduleApiRepository.GetModuleApis(role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleApiModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ModuleApiModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleApi>>).FailureType);
        }

        //public async Task<ApiResult<IEnumerable<string>>> GetModuleApiNames(HttpRequest request)
        //{
        //    var role = request.GetClaimUserRole();
        //    var areaId = request.GetClaimUserArea();
        //    var result = await _moduleApiRepository.GetModuleApis(role, areaId);
        //    if (result.IsSuccess)
        //        return await ApiResultSuccess<IEnumerable<string>>.Create(result.ResultData.Select(m => m.Name).ToList());
        //    return await ApiResultFailed<IEnumerable<string>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleApi>>).FailureType);
        //}
        public async Task<ApiResult<IEnumerable<ModuleApiData>>> GetModuleApiNames(HttpRequest request)
        {
            try
            {
                var role = request.GetClaimUserRole();
                var areaId = request.GetClaimUserArea();
                var result = await _moduleApiRepository.GetModuleApis(role, areaId);
                if (result.IsSuccess)
                {
                    var names = await ApiResultSuccess<IEnumerable<ModuleApiData>>.Create(result.ResultData.Select(m => m.ToApiData()));
                    return names;
                }
                return await ApiResultFailed<IEnumerable<ModuleApiData>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleApi>>).FailureType);
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<ApiResult<IEnumerable<ModuleApiWithRoleModels.Index>>> GetModuleApisByModuleId(long moduleId, HttpRequest request)
        {
            var areaName = request.GetClaimUserAreaName();
            var areaId = request.GetClaimUserArea();
            var role = request.GetClaimUserRole();
            var result = await _moduleApiRepository.GetModuleApisByModuleId(moduleId, areaName, areaId, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleApiWithRoleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());

            return await ApiResultFailed<IEnumerable<ModuleApiWithRoleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleApiWithRole>>).FailureType);
        }

        public async Task<ApiResult<bool>> DeleteModuleApi(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var existenceResult = await _moduleApiRepository.GetModuleApi(id, role, areaId);

            var result = await _moduleApiRepository.DeleteModuleApi(id, role, areaId);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{existenceResult.ResultData.Path}#{existenceResult.ResultData.HttpMethod}#{existenceResult.ResultData.SoapAction}");
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<bool>> UpSertModuleApi(List<ModuleApiModels.UpSert> moduleApis, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            var dbModuleApis = moduleApis.Select(m => m.ToDb()).ToList();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

            var result = await _moduleApiRepository.UpSertModuleApi(dbModuleApis, user.ResultData.Id, areaId, role);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                {
                    var api = moduleApis.FirstOrDefault();
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{api.Path}#{api.HttpMethod}#{api.SoapAction}");
                }
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }
        public async Task<ApiResult<Postman>> GetPostman(long moduleApiId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var dbModuleApi = await _moduleApiRepository.GetModuleApi(moduleApiId, role, areaId);
            if (dbModuleApi.IsSuccess)
            {
                var result = await _moduleApiRepository.UpdateModuleApiScenariosPostmans(moduleApiId);
                if (result.IsSuccess)
                {
                    if (_configuration.ToBool("UseCache"))
                    {
                        await _memoryCacheHelper.DeleteSimulatedRequest($"{dbModuleApi.ResultData.Path}#{dbModuleApi.ResultData.HttpMethod}#{dbModuleApi.ResultData.SoapAction}");
                    }
                    return await ApiResultSuccess<Postman>.Create(result.ResultData);
                }
                return await ApiResultFailed<Postman>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<Postman>).FailureType);
            }
            return await ApiResultFailed<Postman>.Create(dbModuleApi.Message, dbModuleApi.RsCode, failureType: Shared.Enums.FailureType.BadRequest);

        }

        public async Task<ApiResult<TemplateViewModels.Index>> GetTemplate(long moduleApiId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _moduleApiRepository.GetModuleApiTemplate(moduleApiId, role, areaId);
            if (result.IsSuccess)
            {
                if (result.ResultData != null)
                    return await ApiResultSuccess<TemplateViewModels.Index>.Create(result.ResultData?.ToIndex());
                else
                    return await ApiResultSuccess<TemplateViewModels.Index>.Create(result.ResultData?.ToIndex());
            }

            return await ApiResultFailed<TemplateViewModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Template>).FailureType);
        }

        public async Task<ApiResult<bool>> ImportAsync(string fileString,HttpRequest request)
        {
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

            var deserialize = JsonConvert.DeserializeObject<DeserializeModuleApi>(fileString);
            if(deserialize is not null)
            {
                var result=await _moduleApiRepository.ImportModuleApi(deserialize.ModuleApi);
            
                if (result.IsSuccess)
                {
                    var scenario =new DbResult<Scenario>();
                    foreach (var scenarios in deserialize.Scenarios)
                    {
                        scenarios.ModuleApiId = result.ResultData.Id;
                        scenario = await _scenarioApiRepository.ImportScenario(scenarios,user.ResultData.Id, areaId);
                    }
                    foreach (var conditions in deserialize.Conditions)
                    {
                        conditions.ScenarioId = scenario.ResultData.Id;
                        await _conditionApiRepository.ImportCondition(conditions, user.ResultData.Id, areaId);
                    }
                    return await ApiResultSuccess<bool>.Create(true);
                }
              return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, true, (result as DbResultFailed<ModuleApi>).FailureType);
            }
            return await ApiResultFailed<bool>.Create();
        }

        public async Task<ApiResult<IEnumerable<ModuleApi>>> ExportAsync(long moduleId)
        {
            var result = await _moduleApiRepository.ExportModuleApisByModuleId(moduleId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ModuleApi>>.Create(result.ResultData.ToList());

            return await ApiResultFailed<IEnumerable<ModuleApi>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ModuleApi>>).FailureType);
        }
    }
    
}
