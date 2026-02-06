using System;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Simulator.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Resources;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Microsoft.EntityFrameworkCore;
using Simulator.Shared.Models.ViewModels;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Enums;
using Microsoft.Extensions.Logging;

namespace Simulator.Business
{
    public class ConditionBusiness : IConditionBusiness
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        private readonly IConditionRepository _conditionRepository;
        public readonly IHarimHandler _harimHandler;
        public readonly IManaHandler _manaHandler;
        public readonly ILogger _logger;

        public ConditionBusiness(IConditionRepository conditionRepository,
            IUserRepository userRepository,
            IMemoryCacheManager memoryCacheHelper,
            IConfiguration configuration,
            IHarimHandler harimHandler,
            IManaHandler manaHandler,
            ILogger<ConditionBusiness> logger)
        {
            _conditionRepository = conditionRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _userRepository = userRepository;
            _configuration = configuration;
            _harimHandler = harimHandler;
            _manaHandler = manaHandler;
            _logger = logger;
        }

        public async Task<ApiResult<ConditionModels.Index>> GetCondition(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _conditionRepository.GetCondition(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ConditionModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ConditionModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Condition>).FailureType);
        }

        //public async Task<ApiResult<IEnumerable<ConditionModels.Index>>> GetConditionsByScenarioId(long scenarioId, HttpRequest request)
        //{
        //    var role = request.GetClaimUserRole();
        //    var areaId = request.GetClaimUserArea();
        //   // var result = await _conditionRepository.GetConditionsByScenarioId(scenarioId, role, areaId);
        //    var result = await _conditionRepository.GetConditionsByScenarioId(scenarioId);
        //    if (result.IsSuccess)
        //        return await ApiResultSuccess<IEnumerable<ConditionModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
        //    return await ApiResultFailed<IEnumerable<ConditionModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Condition>>).FailureType);
        //}
        public async Task<ApiResult<IEnumerable<ConditionWithRoleModels.Index>>> GetConditionsByScenarioId(long scenarioId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var areaName = request.GetClaimUserAreaName();
            var result = await _conditionRepository.GetConditionsByScenarioId(scenarioId, role, areaName, areaId);
            //var result = await _conditionRepository.GetConditionsByScenarioId(scenarioId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ConditionWithRoleModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ConditionWithRoleModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ConditionWithRole>>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ConditionModels.Index>>> GetConditions()
        {
            var result = await _conditionRepository.GetConditions();
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ConditionModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ConditionModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Condition>>).FailureType);
        }

        public async Task<ApiResult<bool>> DeleteCondition(long scenarioId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var areaName = request.GetClaimUserAreaName();
            var existenceResult = await _conditionRepository.GetConditionsByScenarioId(scenarioId, role, areaName, areaId);
            // var existenceResult = await _conditionRepository.GetConditionsByScenarioId(scenarioId);

            var result = await _conditionRepository.DeleteCondition(scenarioId);
            if (result.IsSuccess)
            {
                var conditionScenario = existenceResult.ResultData.ToList().First().ConditionScenario;
                if (_configuration.ToBool("UseCache"))
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{conditionScenario.ScenarioModuleApi.Path}#{conditionScenario.ScenarioModuleApi.HttpMethod}#{conditionScenario.ScenarioModuleApi.SoapAction}");
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<bool>> InsertCondition(List<ConditionModels.DTO> DTOConditions, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            ConditionModels.UpSert conditionEntity = null;
            var user = await _userRepository.GetUser(username);
            var existenceResult = await _conditionRepository.GetCondition(DTOConditions.FirstOrDefault().Id, role, areaId);
            var scenarioId = DTOConditions.FirstOrDefault().ScenarioId;
            var delResult = await _conditionRepository.RemoveScenarioConditions(scenarioId);
            var encData = (await _conditionRepository.ExtractEncryptionData(scenarioId)).ResultData;

            if (delResult.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{existenceResult.ResultData.ConditionScenario.ScenarioModuleApi.Path}#{existenceResult.ResultData.ConditionScenario.ScenarioModuleApi.HttpMethod}#{existenceResult.ResultData.ConditionScenario.ScenarioModuleApi.SoapAction}");

                var upsertConditions = DTOConditions.Select(c => c.ToUpsert()).ToList();
                upsertConditions = ConvertToValidModel(upsertConditions, new List<long>());

                foreach (var condition in upsertConditions)
                {
                    conditionEntity = condition;

                    if (!condition.IsValid())
                        return await ApiResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.ConditionIsNotValid));

                    var newCondition = Condition.Set(condition, user.ResultData.Id, areaId);
                    if (encData != null)
                    {
                        switch (encData.TemplateKind)
                        {
                            case "Harim":
                            case "HarimTosan":
                                {
                                    switch (newCondition.KeyCell)
                                    {
                                        case KeyCell.Body:
                                            {
                                                var dec = await _harimHandler.CreatePlainRequestBodyV2(newCondition.KeyValue, encData.HarimTemplate, encData.PrivateKeyPem, _logger);
                                                if (dec.IsSuccess)
                                                    newCondition.PlainText = dec.ResultData;
                                            }
                                            break;
                                    }
                                }
                                break;

                            case "HarimV1":
                                {
                                    switch (newCondition.KeyCell)
                                    {
                                        case KeyCell.Body:
                                            {
                                                var dec = await _harimHandler.CreatePlainRequestBodyV1(newCondition.KeyValue, encData.HarimTemplate, encData.PrivateKeyPem, _logger);
                                                if (dec.IsSuccess)
                                                    newCondition.PlainText = dec.ResultData;
                                            }
                                            break;
                                    }
                                }
                                break;

                            case "Mana":
                                {
                                    switch (newCondition.KeyCell)
                                    {
                                        case KeyCell.Body:
                                            {
                                                var dec = await _manaHandler.CreatePlainRequestBody(newCondition.KeyValue,
                                                    encData.ManaTemplate, encData.PrivateKeyPem, _logger);
                                                if (dec.IsSuccess)
                                                    newCondition.PlainText = dec.ResultData;
                                            }
                                            break;
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }

                    var addResult = await _conditionRepository.AddCondition(newCondition);
                    if (addResult.IsSuccess)
                        return await ApiResultSuccess<bool>.Create(true);
                    else
                        return await ApiResultFailed<bool>.Create(addResult.Message, addResult.RsCode, failureType: (addResult as DbResultFailed<bool>).FailureType);
                }

                return await ApiResultSuccess<bool>.Create(true);
            }
            else
                return await ApiResultFailed<bool>.Create(delResult.Message, delResult.RsCode, failureType: (delResult as DbResultFailed<bool>).FailureType);
        }

        #region PrivateMethods       

        private List<ConditionModels.UpSert> ConvertToValidModel(List<ConditionModels.UpSert> conditions, List<long> keys)
        {
            if (!keys.Any())
                keys.AddRange(conditions.Select(c => c.Key));
            foreach (var condition in conditions)
            {
                if (condition.Parent == 0 || conditions.Any(c => c.Parent == condition.Key))
                {
                    var children = conditions.Where(c => c.Parent == condition.Key);
                    if (children.Any())
                    {
                        if (condition.Conditions == null)
                            condition.Conditions = new List<ConditionModels.UpSert>();
                        condition.Conditions.AddRange(children);
                        foreach (var child in children)
                        {
                            child.Condition = condition;
                        }

                        keys.RemoveAll(k => children.Select(c => c.Key).Contains(k));
                        ConvertToValidModel(condition.Conditions, keys);
                    }
                }
            }
            return conditions.Where(c => keys.Contains(c.Key)).ToList();
        }

        #endregion

    }
}
