using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using static ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models.ModuleApiPropMappingDto;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Newtonsoft.Json;
using System.Net;
using ServiceBus.Exceptions;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

namespace ServiceBus.Dashboard.Api.Feature.ModuleApis
{
	[ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ModuleApisController : DashboardApiController
    {
        private readonly IMapper mapper;
        private readonly IModuleApiService moduleApiService;
        private readonly ILogger<ModuleApisController> logger;
        private readonly GeneralOptions generalOptions;
        private readonly MediatorsSettingOption mediatorsSettingOption;

        public ModuleApisController(
            IModuleApiService moduleApiService,
            IMapper mapper,
            ILogger<ModuleApisController> logger,
            GeneralOptions generalOptions,
            IHttpContextAccessor httpContextAccessor,
            IRoleService roleService,
            ICurrentUser currentUser,
             MediatorsSettingOption mediatorsSettingOption,
            DeploymentOption deploymentOption)
            : base(logger,httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            this.moduleApiService = moduleApiService;
            this.mapper = mapper;
            this.logger = logger;
            this.generalOptions = generalOptions;
            this.mediatorsSettingOption = mediatorsSettingOption;
        }

        [HttpGet("{moduleApiId}")]
        [ProducesResponseType(typeof(IEnumerable<ModuleApiDTO>), StatusCodes.Status200OK)]

        public async Task<ModuleApiDTO> GetModuleApi([FromRoute] int moduleApiId)
        {
            var moduleApi = await moduleApiService.GetModuleApi(moduleApiId);

            return mapper.Map<ModuleApiDTO>(moduleApi);
        }


        [HttpPost("{moduleApiId}/moduleApiSteps")]
        [ProducesResponseType(typeof(ModuleEndpointDTO), StatusCodes.Status200OK)]

        public async Task<ModuleApiStepDTO> AddModuleApiStep([FromBody] CreateModuleApiStepCommand command, [FromRoute] int moduleApiId)
        {
            if (command.SendAckBeforeProcessUI == 1)
                command.SendAckBeforeProcess = true;
            else if (command.SendAckBeforeProcessUI == 0)
                command.SendAckBeforeProcess = false;
            else
                command.SendAckBeforeProcess = null;

            ModuleApiStepCreateModel moduleApiStepCreateModel = mapper.Map<ModuleApiStepCreateModel>(command);
            var moduleApiStep = await moduleApiService.AddModuleApiStepAsync(moduleApiStepCreateModel, moduleApiId);
            return mapper.Map<ModuleApiStepDTO>(moduleApiStep);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiStepDTO>), StatusCodes.Status200OK)]
        [HttpGet("{moduleApiId}/moduleApiSteps")]

        public async Task<IEnumerable<ModuleApiStepDTO>> GetModuleApiStep([FromRoute] int moduleApiId, [FromHeader] string dashboardVersion)
        {
            List<ModuleApiStep> moduleApiSteps = await moduleApiService.GetModuleApiStepListAsync(moduleApiId);
                if (string.IsNullOrWhiteSpace(dashboardVersion))
                moduleApiSteps = moduleApiSteps.Where(m => m.OperationKind == ApiStepOperationKind.Standard).ToList();

            return mapper.Map<IEnumerable<ModuleApiStepDTO>>(moduleApiSteps);
        }

        [HttpPut("{moduleApiId}/moduleApiSteps")]
        [ProducesResponseType(typeof(ModuleApiStepDTO), StatusCodes.Status200OK)]

        public async Task<ModuleApiStepDTO> UpdateModuleApiStep([FromBody] UpdateModuleApiStepCommand updateModuleApiStepModel, [FromRoute] int moduleApiId)
        {
            if (updateModuleApiStepModel.SendAckBeforeProcessUI == 1)
                updateModuleApiStepModel.SendAckBeforeProcess = true;
            else if (updateModuleApiStepModel.SendAckBeforeProcessUI == 0)
                updateModuleApiStepModel.SendAckBeforeProcess = false;
            else
                updateModuleApiStepModel.SendAckBeforeProcess = null;

            var moduleApiStepUpdateModel = mapper.Map<ModuleApiStepUpdateModel>(updateModuleApiStepModel);
            if ((int)moduleApiStepUpdateModel.CryptographyAlgorithm.GetValueOrDefault() == -1)
                moduleApiStepUpdateModel.CryptographyAlgorithm = null;

            var moduleApiStep = await moduleApiService.UpdateModuleApiStepsAsync(moduleApiId, moduleApiStepUpdateModel);
            return mapper.Map<ModuleApiStepDTO>(moduleApiStep);
        }

        [HttpPut("{moduleApiId}/BulkUpdateModuleApiStepsEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateModuleApiStepsEnabledField([FromRoute] int moduleApiId, [FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await moduleApiService.BulkUpdateModuleApiStepsEnabledAsync(moduleApiId, command.Ids, command.Enabled, cancellationToken);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{moduleApiId}/moduleApiSteps/{apiStepId}")]

        public async Task DeleteModuleApiStep([FromRoute] Guid apiStepId)
        {
            await moduleApiService.DeleteModuleApiStepAsync(apiStepId);
        }

        [ProducesResponseType(typeof(ModuleApiStepDTO), StatusCodes.Status200OK)]
        [HttpGet("moduleApiStep/{apiStepId}")]
        public async Task<ModuleApiStepDTO> GetModuleApiStep([FromRoute] Guid apiStepId)
        {
            ModuleApiStep moduleApiSteps = await moduleApiService.GetModuleApiStepAsync(apiStepId);
            return mapper.Map<ModuleApiStepDTO>(moduleApiSteps);
        }


        [HttpGet("{moduleApiId}/soapModuleApiReplaceItems")]
        [ProducesResponseType(typeof(IEnumerable<SoapModuleApiReplaceItemDTO>), StatusCodes.Status200OK)]

        public async Task<IEnumerable<SoapModuleApiReplaceItemDTO>> GetSoapModuleApiReplaceItems([FromRoute] int moduleApiId)
        {
            var soapModuleApiReplaceItems = await moduleApiService.GetSoapModuleApiReplaceItemsAsync(moduleApiId);

            return mapper.Map<IEnumerable<SoapModuleApiReplaceItemDTO>>(soapModuleApiReplaceItems);
        }

        [HttpPut("{moduleApiId}/soapModuleApiReplaceItems")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateSoapModuleApiReplaceItems([FromBody] List<UpdateSoapModuleApiReplaceItemCommand> updateSoapModuleApiReplaceItems, [FromRoute] int moduleApiId)
        {
            var soapModuleApiReplaceItemUpdateModel = mapper.Map<List<SoapModuleApiReplaceItemUpdateModel>>(updateSoapModuleApiReplaceItems);
            await moduleApiService.UpdateSoapModuleApiReplaceItemsAsync(moduleApiId, soapModuleApiReplaceItemUpdateModel);
            logger.UpdateSoapModuleApiReplaceItem(moduleApiId);
            logger.UpdatedSoapModuleApiReplaceItemInfo(soapModuleApiReplaceItemUpdateModel);
        }

        #region apiRegex
        [HttpPost("{apiId}/apiRegexes")]
        [ProducesResponseType(typeof(ApiRegexDTO), StatusCodes.Status200OK)]

        public async Task<ApiRegexDTO> AddModuleApiRegex([FromBody] CreateApiRegexCommand command, [FromRoute] int apiId)
        {
            ApiRegexCreateModel apiRegexCreateModel = mapper.Map<ApiRegexCreateModel>(command);
            var moduleApi = await moduleApiService.GetModuleApi(apiId);
            var mediatorRegex = await moduleApiService.AddApiRegexAsync(apiRegexCreateModel, moduleApi, false);
            return mapper.Map<ApiRegexDTO>(mediatorRegex);
        }

        [ProducesResponseType(typeof(IEnumerable<ApiRegexDTO>), StatusCodes.Status200OK)]
        [HttpGet("{apiId}/apiRegexes")]

        public async Task<IEnumerable<ApiRegexDTO>> GetmoduleApiRegexs([FromRoute] int apiId)
        {
            List<ModuleApiRegex> apiRegexs = await moduleApiService.GetApiRegexListAsync(apiId);

            return mapper.Map<IEnumerable<ApiRegexDTO>>(apiRegexs);
        }

        [HttpPut("{apiId}/apiRegexes")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateModuleApiRegex([FromBody] UpdateApiRegexCommand updateApiRegex, [FromRoute] int apiId)
        {
            var apiRegexUpdateModel = mapper.Map<ApiRegexUpdateModel>(updateApiRegex);
            await moduleApiService.UpdateApiRegexAsync(apiId, apiRegexUpdateModel);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{apiId}/apiRegexes/{apiRegexId}")]

        [HttpPut("{apiId}/BulkUpdateRegexEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateModuleApiRegexEnabledField([FromRoute] int apiId, [FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await moduleApiService.BulkUpdateRegexEnabledFieldAsync(apiId, command.Ids, command.Enabled, cancellationToken);
        }

        public async Task DeleteModuleApiRegex([FromRoute] Guid apiRegexId)
        {
            await moduleApiService.DeleteApiRegexAsync(apiRegexId);
        }
        #endregion apiRegex

        #region apiInputOutputType

        [HttpPost("{moduleApiId}/ApiInputOutputTypes")]
        [ProducesResponseType(typeof(ApiInputOutputTypeDTO), StatusCodes.Status200OK)]
        public async Task<ApiInputOutputTypeDTO> AddModuleApiInputOutputType([FromBody] CreateApiInputOutputTypeCommand command, [FromRoute] int moduleApiId)
        {
            var apiInputOutputTypeCreateModel = mapper.Map<ApiInputOutputTypeCreateModel>(command);
            var moduleApiInputType = await moduleApiService.AddApiInputOutputTypeAsync(apiInputOutputTypeCreateModel, moduleApiId, false);
            await moduleApiService.ClearModuleApiCacheById(moduleApiId);
            return mapper.Map<ApiInputOutputTypeDTO>(moduleApiInputType);
        }

        [ProducesResponseType(typeof(IEnumerable<ApiInputOutputTypeDTO>), StatusCodes.Status200OK)]
        [HttpGet("{apiId}/apiInputOutputTypes")]

        public async Task<IEnumerable<ApiInputOutputTypeDTO>> GetModuleApiInputOutputTypes([FromRoute] int apiId)
        {
            var apiInputOutputTypes = await moduleApiService.GetApiInputOutputTypeListAsync(apiId);

            return mapper.Map<IEnumerable<ApiInputOutputTypeDTO>>(apiInputOutputTypes);
        }

        [HttpPut("{apiId}/apiInputOutputTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateModuleApiInputOutputType([FromBody] UpdateApiInputTypeCommand updateApiInputOutputType, [FromRoute] int apiId)
        {
            var apiInputOutputTypeUpdateModel = mapper.Map<ApiInputOutputTypeUpdateModel>(updateApiInputOutputType);
            await moduleApiService.UpdateApiInputOutputTypeAsync(apiId, apiInputOutputTypeUpdateModel);
            //await moduleApiService.ClearModuleApiCacheById(apiId);
        }

        [HttpPut("{apiId}/BulkUpdateInputOutputEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateInputOutputEnabledField([FromRoute] int apiId, [FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await moduleApiService.BulkUpdateInputOutputEnabledFieldAsync(apiId, command.Ids, command.Enabled, cancellationToken);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{apiId}/apiInputOutputTypes/{apiInputOutputTypeId}")]

        public async Task DeleteModuleApiInputOutputType([FromRoute] Guid apiInputOutputTypeId, [FromRoute] int apiId)
        {
            await moduleApiService.DeleteApiInputOutputTypeAsync(apiId, apiInputOutputTypeId);
            //await moduleApiService.ClearModuleApiCacheById(apiId);
        }

        [ProducesResponseType(typeof(IEnumerable<ApiInputOutputTypeDTO>), StatusCodes.Status200OK)]
        [HttpGet("{apiId}/apiOutputTypes")]

        public async Task<IEnumerable<AssemblyBasicInfoModel>> GetModuleApiOutputTypes([FromRoute] int apiId)
        {
            IEnumerable<AssemblyBasicInfoModel> outputs = null;
            var apiOutputModels = await moduleApiService.GetApiInputOutputTypeListAsync(apiId);
            if (apiOutputModels != null && apiOutputModels.Any())
            {
                var assemblyByte = apiOutputModels.FirstOrDefault(f => f.Bank.Name == generalOptions.BankName && f.IsOutput && f.IsActive)?.Dll
                                   ?? apiOutputModels.FirstOrDefault(f => f.Bank.Name.ToLower() == "dotin" && f.IsOutput && f.IsActive)?.Dll;
                if (assemblyByte != null)
                {
                    try
                    {
                        var dll = Assembly.Load(assemblyByte);
                        var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals("IResponseBody", StringComparison.OrdinalIgnoreCase)));
                        var counterInput = 1;
                        outputs = AssemblyHelper.GetAssemblyProperties(type, new List<AssemblyBasicInfoModel>(), ref counterInput);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                    }
                }
            }

            return outputs;
        }
        #endregion

        #region apiCacheItem

        [HttpPost("{moduleApiId}/ApiCacheItems")]
        [ProducesResponseType(typeof(ApiCacheItemDTO), StatusCodes.Status200OK)]
        public async Task<ApiCacheItemDTO> AddModuleApiCacheItem([FromBody] CreateApiCacheItemCommand command, [FromRoute] int moduleApiId)
        {
            var apiCacheItemCreateModel = mapper.Map<ModuleApiCacheItemCreateModel>(command);
            var moduleApiInputType = await moduleApiService.AddApiCacheItemAsync(apiCacheItemCreateModel, moduleApiId, false);
            //await moduleApiService.ClearModuleApiCacheById(moduleApiId);
            return mapper.Map<ApiCacheItemDTO>(moduleApiInputType);
        }

        [ProducesResponseType(typeof(IEnumerable<ApiCacheItemDTO>), StatusCodes.Status200OK)]
        [HttpGet("{apiId}/ApiCacheItems")]

        public async Task<IEnumerable<ApiCacheItemDTO>> GetModuleApiCacheItem([FromRoute] int apiId)
        {
            var apiInputOutputTypes = await moduleApiService.GetApiCacheItemAsync(apiId);

            return mapper.Map<IEnumerable<ApiCacheItemDTO>>(apiInputOutputTypes);
        }

        [HttpPut("{apiId}/ApiCacheItems")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task UpdateModuleApiCacheItem([FromBody] UpdateApiCacheItemCommand updateApiCacheItem, [FromRoute] int apiId)
        {
            var apiCacheItemUpdateModel = mapper.Map<ModuleApiCacheItemUpdateModel>(updateApiCacheItem);
            await moduleApiService.UpdateApiCacheItemAsync(apiId, apiCacheItemUpdateModel);
            //await moduleApiService.ClearModuleApiCacheById(apiId);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{apiId}/ApiCacheItems/{apiCacheItemId}")]

        public async Task DeleteModuleApiCacheItem([FromRoute] Guid apiCacheItemId, [FromRoute] int apiId)
        {
            await moduleApiService.DeleteApiCacheItemAsync(apiId, apiCacheItemId);
            //await moduleApiService.ClearModuleApiCacheById(apiId);
        }

        [ProducesResponseType(typeof(IEnumerable<ApiCacheItemDTO>), StatusCodes.Status200OK)]
        [HttpGet("{apiId}/ApiCacheItem")]
        public async Task<ApiCacheItemDTO> GetModuleApiOutputTypesForCache([FromRoute] int apiId)
        {
            var apiCacheItemDTO = new ApiCacheItemDTO();
            var apiOutputModels = await moduleApiService.GetApiInputOutputTypeListAsync(apiId);
            if (apiOutputModels != null && apiOutputModels.Any())
            {
                var assemblyByte = apiOutputModels.FirstOrDefault(f => f.Bank.Name == generalOptions.BankName.ToLower() && !f.IsOutput && f.IsActive)?.Dll
                                   ?? apiOutputModels.FirstOrDefault(f => f.Bank.Name.ToLower() == "dotin" && !f.IsOutput && f.IsActive)?.Dll;
                if (assemblyByte != null)
                {
                    try
                    {
                        var dll = Assembly.Load(assemblyByte);
                        var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals("IRequestBody", StringComparison.OrdinalIgnoreCase)));
                        var counterInput = 1;
                        apiCacheItemDTO.Inputs = AssemblyHelper.GetAssemblyProperties(type, new List<AssemblyBasicInfoModel>(), ref counterInput);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                    }
                }
            }

            return apiCacheItemDTO;
        }

        #endregion

        #region moduleApiProp
        [HttpGet("{moduleApiId}/GetModuleApiProps")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiPropDto>> GetModuleApiProps([FromRoute] int moduleApiId)
        {
            var list = await moduleApiService.GetModuleApiProps(moduleApiId);
            return list.Select(m => ModuleApiPropDto.Set(m)).ToList();
        }

        [HttpPost("{moduleApiId}/AddModuleApiProp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task AddModuleApiProp([FromRoute] int moduleApiId, [FromBody] ModuleApiPropCreateDto moduleApiPropModel)
        {
            moduleApiPropModel.Validate();

            var props = PropCalculator.GetProps(moduleApiPropModel.Name, mediatorsSettingOption.DllsForCompile);
            foreach (var item in props)
            {
                await moduleApiService.AddModuleApiProp(
                moduleApiId,
                new ModuleApiProp
                {
                    Name = item,
                    Description = moduleApiPropModel.Description,
                    DefaultValue = moduleApiPropModel.DefaultValue,
                },
                0);
            }

        }

        [HttpPut("{moduleApiId}/UpdateModuleApiProp")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task UpdateModuleApiProp([FromBody] ModuleApiPropDto moduleApiPropModel)
        {
            await moduleApiService.UpdateModuleApiProp(
                new ModuleApiProp
                {
                    Id = moduleApiPropModel.Id,
                    Name = moduleApiPropModel.Name,
                    Description = moduleApiPropModel.Description,
                    DefaultValue = moduleApiPropModel.DefaultValue,
                },
                0);
        }

        [HttpDelete("{moduleApiId}/DeleteModuleApiProp/{moduleApiPropId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleApiProp([FromRoute] Guid moduleApiPropId)
        {
            await moduleApiService.DeleteModuleApiProp(moduleApiPropId);
        }
        #endregion

        #region moduleApiPropMapping
        [HttpGet("{moduleApiId}/GetModuleApiPropMappings/{apiStepId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiPropMappingDto>> GetModuleApiPropMappings([FromRoute] int moduleApiId, [FromRoute] Guid apiStepId)
        {
            var list = await moduleApiService.GetModuleApiPropMappings(moduleApiId, apiStepId);
            return list.Select(m => ModuleApiPropMappingDto.Set(m)).ToList();
        }

        [HttpPost("{moduleApiId}/AddModuleApiPropMapping")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiPropMappingDto> AddModuleApiPropMappings([FromRoute] int moduleApiId, [FromBody] ModuleApiPropMappingCreateDto moduleApiPropMappingCreateDto)
        {
            moduleApiPropMappingCreateDto.Validate();

            var moduleApiPropMapping = await moduleApiService.AddModuleApiPropMapping(
                moduleApiId,
                new ModuleApiStepPropMapping
                {
                    ValuePlace = moduleApiPropMappingCreateDto.ValuePlace,
                    ContentType = moduleApiPropMappingCreateDto.ContentType,
                    PropName = moduleApiPropMappingCreateDto.PropName,
                    PropValuePaths = moduleApiPropMappingCreateDto.PropValuePaths,
                },
                moduleApiPropMappingCreateDto.ModuleApiStepId,
                moduleApiPropMappingCreateDto.ParentStepId,
                moduleApiPropMappingCreateDto.OperationKind,
                moduleApiPropMappingCreateDto.ModuleApiStepName,
                0,
                moduleApiPropMappingCreateDto.ModuleApiStepRecordStepData ,
                moduleApiPropMappingCreateDto.RequestBodyLogState ,
                moduleApiPropMappingCreateDto.ResponseBodyLogState);

            return ModuleApiPropMappingDto.Set(moduleApiPropMapping);
        }

        [HttpPut("{moduleApiId}/UpdateModuleApiPropMapping")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiPropMappingDto> UpdateModuleApiPropMapping([FromBody] ModuleApiPropMappingDto moduleApiPropMappingModel)
        {
            moduleApiPropMappingModel.Validate();

            var moduleApiPropMapping = await moduleApiService.UpdateModuleApiPropMapping(
                new ModuleApiStepPropMapping
                {
                    Id = moduleApiPropMappingModel.Id,
                    ValuePlace = moduleApiPropMappingModel.ValuePlace,
                    ContentType = moduleApiPropMappingModel.ContentType,
                    PropName = moduleApiPropMappingModel.PropName,
                    PropValuePaths = moduleApiPropMappingModel.PropValuePaths,
                },
                0);

            return ModuleApiPropMappingDto.Set(moduleApiPropMapping);
        }

        [HttpDelete("{moduleApiId}/DeleteModuleApiPropMapping/{moduleApiPropMappingId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleApiPropMapping([FromRoute] Guid moduleApiPropMappingId)
        {
            await moduleApiService.DeleteModuleApiPropMapping(moduleApiPropMappingId);
        }

        [HttpPost("{moduleApiId}/TestModuleApiPropMapping")]
        public async Task<string> TestModuleApiPropMapping([FromBody] ModuleApiPropMappingTestDto moduleApiPropMappingModel)
        {
            object data;
            if (moduleApiPropMappingModel.ModuleApiPropMapping?.ContentType?.ToLower() == "application/json")
                data = PropCalculator.GetValueFromJson(
                    moduleApiPropMappingModel.InputData,
                    moduleApiPropMappingModel.ModuleApiPropMapping?.PropValuePaths?.Split(",").ToList());
            else if (moduleApiPropMappingModel.ModuleApiPropMapping?.ContentType?.ToLower() == "application/xml")
                data = PropCalculator.GetValueFromXml(
                    moduleApiPropMappingModel.InputData,
                    moduleApiPropMappingModel.ModuleApiPropMapping?.PropValuePaths?.Split(",").ToList());
            else throw new EntityException("نوع محتوا تعریف نشده است", "نوع محتوا تعریف نشده است", typeof(ModuleApiPropMappingTestDto));

            return JsonConvert.SerializeObject(data);
        }
        #endregion

        #region moduleApiDataMapping
        [HttpGet("{moduleApiId}/GetModuleApiDataMapping/{apiStepId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiDataMappingDto> GetModuleApiDataMapping([FromRoute] int moduleApiId, [FromRoute] Guid apiStepId)
        {
            var dataMapping = await moduleApiService.GetModuleApiDataMapping(moduleApiId, apiStepId);
            return ModuleApiDataMappingDto.Set(dataMapping);
        }

        [HttpPost("{moduleApiId}/SaveModuleApiDataMapping")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiDataMappingDto> SaveModuleApiDataMapping([FromRoute] int moduleApiId, [FromBody] ModuleApiDataMappingDto moduleApiPropMappingCreateDto)
        {
            moduleApiPropMappingCreateDto.Validate();

            if (moduleApiPropMappingCreateDto != null && moduleApiPropMappingCreateDto.MappingArea == "UrlEncodedParam")
            {
                var paramsKeyVal = new Dictionary<string, string>();
                foreach (var item in moduleApiPropMappingCreateDto.EncodeParams)
                {
                    if (!string.IsNullOrEmpty(item.Key) && !paramsKeyVal.TryGetValue(item.Key, out _))
                        paramsKeyVal.Add(item.Key, item.Value);
                }

                moduleApiPropMappingCreateDto.Content = paramsKeyVal.Any() ? JsonConvert.SerializeObject(paramsKeyVal) : null;
            }

            moduleApiPropMappingCreateDto._Headers.Clear();
            if (moduleApiPropMappingCreateDto != null && moduleApiPropMappingCreateDto.Headers != null)
                foreach (var header in moduleApiPropMappingCreateDto.Headers)
                {
                    if (!string.IsNullOrEmpty(header.Key) && !moduleApiPropMappingCreateDto._Headers.TryGetValue(header.Key, out _))
                        moduleApiPropMappingCreateDto._Headers.Add(header.Key, header.Value);
                }


            var moduleApiPropMapping = await moduleApiService.SaveModuleApiDataMapping(
                moduleApiId,
                new ModuleApiStepDataMapping
                {
                    MappingArea = moduleApiPropMappingCreateDto.MappingArea,
                    ContentType = moduleApiPropMappingCreateDto.ContentType,
                    Content = moduleApiPropMappingCreateDto.Content,
                    Headers = moduleApiPropMappingCreateDto._Headers.Any() ? JsonConvert.SerializeObject(moduleApiPropMappingCreateDto._Headers) : null,
                    HttpStatusCode = (HttpStatusCode?)moduleApiPropMappingCreateDto.HttpStatusCode,
                    MergeContent = moduleApiPropMappingCreateDto.MergeContent
                },
                moduleApiPropMappingCreateDto.ModuleApiStepId,
                moduleApiPropMappingCreateDto.ParentStepId,
                moduleApiPropMappingCreateDto.OperationKind,
                moduleApiPropMappingCreateDto.ModuleApiStepName,
                moduleApiPropMappingCreateDto.ModuleApiStepServiceAddress,
                moduleApiPropMappingCreateDto.ModuleApiStepServiceRequestQueue,
                moduleApiPropMappingCreateDto.ModuleApiStepServiceResponseQueue,
                0,
                moduleApiPropMappingCreateDto.ModuleApiStepRecordStepData ,
                moduleApiPropMappingCreateDto.RequestBodyLogState ,
                moduleApiPropMappingCreateDto.ResponseBodyLogState);

            return ModuleApiDataMappingDto.Set(moduleApiPropMapping);
        }
        #endregion

        #region moduleApiDecisionMapping
        [HttpGet("{moduleApiId}/GetModuleApiDecisionMappings/{apiStepId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiDecisionMappingDto>> GetModuleApiDecisionMappings([FromRoute] int moduleApiId, [FromRoute] Guid apiStepId)
        {
            var list = await moduleApiService.GetModuleApiDecisionMappings(moduleApiId, apiStepId);
            return list.Select(m => ModuleApiDecisionMappingDto.Set(m)).ToList();
        }

        [HttpPost("{moduleApiId}/AddModuleApiDecisionMapping")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiDecisionMappingDto> AddModuleApiDecisionMappings([FromRoute] int moduleApiId, [FromBody] ModuleApiDecisionMappingCreateDto moduleApiDecisionMappingCreateDto)
        {
            moduleApiDecisionMappingCreateDto.Validate();

            var moduleApiPropMapping = await moduleApiService.AddModuleApiDecisionMapping(
                moduleApiId,
                new ModuleApiStepDecision
                {
                    Index = moduleApiDecisionMappingCreateDto.Index,
                    Parameter = moduleApiDecisionMappingCreateDto.Parameter,
                    ParamType = moduleApiDecisionMappingCreateDto.ParamType,
                    Condition = moduleApiDecisionMappingCreateDto.Condition,
                    Value = moduleApiDecisionMappingCreateDto.Value,
                    Kind = moduleApiDecisionMappingCreateDto.Kind,
                    ContentType = moduleApiDecisionMappingCreateDto.ContentType,
                    HttpStatusCode = moduleApiDecisionMappingCreateDto.HttpStatusCode ?? HttpStatusCode.OK,
                    Response = moduleApiDecisionMappingCreateDto.Response,
                    GotoIndex = moduleApiDecisionMappingCreateDto.GotoIndex,
                },
                moduleApiDecisionMappingCreateDto.ModuleApiStepId,
                moduleApiDecisionMappingCreateDto.ParentStepId,
                moduleApiDecisionMappingCreateDto.OperationKind,
                moduleApiDecisionMappingCreateDto.ModuleApiStepName,
                0,
                moduleApiDecisionMappingCreateDto.ModuleApiStepRecordStepData , 
                moduleApiDecisionMappingCreateDto.RequestBodyLogState , 
                moduleApiDecisionMappingCreateDto.ResponseBodyLogState);

            return ModuleApiDecisionMappingDto.Set(moduleApiPropMapping);
        }

        [HttpPut("{moduleApiId}/UpdateModuleApiDecisionMapping")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiDecisionMappingDto> UpdateModuleApiDecisionMapping([FromBody] ModuleApiDecisionMappingDto moduleApiPropMappingModel)
        {
            moduleApiPropMappingModel.Validate();

            var moduleApiPropMapping = await moduleApiService.UpdateModuleApiDecisionMapping(
                new ModuleApiStepDecision
                {
                    Id = moduleApiPropMappingModel.Id,
                    Index = moduleApiPropMappingModel.Index,
                    Parameter = moduleApiPropMappingModel.Parameter,
                    ParamType = moduleApiPropMappingModel.ParamType,
                    Condition = moduleApiPropMappingModel.Condition,
                    Value = moduleApiPropMappingModel.Value,
                    Kind = moduleApiPropMappingModel.Kind,
                    ContentType = moduleApiPropMappingModel.ContentType,
                    HttpStatusCode = moduleApiPropMappingModel.HttpStatusCode ?? HttpStatusCode.OK,
                    Response = moduleApiPropMappingModel.Response,
                    GotoIndex = moduleApiPropMappingModel.GotoIndex,
                    MergeContent = moduleApiPropMappingModel.MergeContent
                },
                0);

            return ModuleApiDecisionMappingDto.Set(moduleApiPropMapping);
        }

        [HttpDelete("{moduleApiId}/DeleteModuleApiDecisionMapping/{moduleApiPropMappingId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleApiDecisionMapping([FromRoute] Guid moduleApiPropMappingId)
        {
            await moduleApiService.DeleteModuleApiDecisionMapping(moduleApiPropMappingId);
        }
        #endregion

        #region ModuleApiStepClient
        [HttpGet("GetModuleApiStepClients/{moduleApiStepId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<ModuleApiStepClientDTO>> GetModuleApiStepClients([FromRoute] Guid moduleApiStepId)
        {
            List<ModuleApiStepClient> list = await moduleApiService.GetModuleApiStepClients(moduleApiStepId);
            return (List<ModuleApiStepClientDTO>)mapper.Map<IEnumerable<ModuleApiStepClientDTO>>(list);
        }


        [HttpPost("AddModuleApiStepClient/{moduleApiStepId}/{clientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ModuleApiStepClientDTO> AddModuleApiStepClient([FromRoute] Guid moduleApiStepId, [FromRoute] int clientId)
        {
            await moduleApiService.AddModuleApiStepClient(moduleApiStepId, clientId);
            return new ModuleApiStepClientDTO()
            {
                ModuleApiStepId = moduleApiStepId,
                ClientId = clientId
            };
        }

        [HttpDelete("DeleteModuleApiStepClient/{moduleApiStepId}/{clientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task DeleteModuleApiStepClient([FromRoute] Guid moduleApiStepId, [FromRoute] int clientId)
        {
            await moduleApiService.DeleteModuleApiStepClient(moduleApiStepId, clientId);
        }
        #endregion

    }
}