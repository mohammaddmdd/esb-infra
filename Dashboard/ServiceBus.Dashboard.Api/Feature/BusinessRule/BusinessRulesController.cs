using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.Dashboard.Api.Exceptions;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Models;
using ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

namespace ServiceBus.Dashboard.Api.Feature.BusinessRule
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class BusinessRulesController : ControllerBase
    {
        private readonly IBusinessRuleService businessRuleService;
        private readonly IModuleApiService moduleApiService;
        private readonly ISubscriptionApiService subscriptionApiService;
        private readonly GeneralOptions generalOptions;
        private readonly IMapper mapper;
        private readonly ILogger<BusinessRulesController> logger;

        public BusinessRulesController(
            ILogger<BusinessRulesController> logger,
            IMapper mapper,
            GeneralOptions generalOptions,
            IBusinessRuleService businessRuleService,
            IModuleApiService moduleApiService,
            ISubscriptionApiService subscriptionApiService)
        {
            this.businessRuleService = businessRuleService;
            this.moduleApiService = moduleApiService;
            this.subscriptionApiService = subscriptionApiService;
            this.generalOptions = generalOptions;
            this.mapper = mapper;
            this.logger = logger;
        }

        #region BusinessRuleTemplates

        [HttpGet("Templates/{isActive?}")]
        [ProducesResponseType(typeof(IEnumerable<BusinessRuleTemplateDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BusinessRuleTemplateDTO>> GetBusinessRuleTemplates([FromRoute] bool? isActive)
        {
            var businessRuleTemplates = await businessRuleService.GetBusinessRuleTemplatesAsync(isActive);
            return mapper.Map<IEnumerable<BusinessRuleTemplateDTO>>(businessRuleTemplates);
        }

        [HttpPost("Templates")]
        [ProducesResponseType(typeof(BusinessRuleTemplateDTO), StatusCodes.Status200OK)]
        public async Task<BusinessRuleTemplateDTO> AddBusinessRuleTemplate([FromBody] BusinessRuleTemplateCommand command)
        {
            BusinessRuleTemplateModel businessRuleTemplateModel = mapper.Map<BusinessRuleTemplateModel>(command);
            var businessRuleTemplate = await businessRuleService.AddBusinessRuleTemplateAsync(businessRuleTemplateModel);
            return mapper.Map<BusinessRuleTemplateDTO>(businessRuleTemplate);
        }

        [HttpPut("Templates")]
        [ProducesResponseType(typeof(BusinessRuleTemplateDTO), StatusCodes.Status200OK)]
        public async Task<BusinessRuleTemplateDTO> UpdateBusinessRuleTemplate([FromBody] BusinessRuleTemplateCommand command)
        {
            BusinessRuleTemplateModel businessRuleTemplateModel = mapper.Map<BusinessRuleTemplateModel>(command);
            BusinessRuleTemplate BusinessRuleTemplate = await businessRuleService.UpdateBusinessRuleTemplateAsync(businessRuleTemplateModel);
            return mapper.Map<BusinessRuleTemplateDTO>(BusinessRuleTemplate);
        }

        [HttpPut("BulkUpdateEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

        public async Task<bool> BulkUpdateEnabledField([FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await businessRuleService.BulkUpdateBusinessRuleTemplateEnabledAsync(command.Ids, command.Enabled, cancellationToken);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("Templates/{businessRuleTemplateId}")]
        public async Task DeleteBusinessRuleTemplate([FromRoute] Guid businessRuleTemplateId)
        {
            await businessRuleService.DeleteBusinessRuleTemplateAsync(businessRuleTemplateId);
        }

        [HttpGet("Templates/{businessRuleTemplateId}/ExportBrtFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> ExportBrtFile([FromRoute] Guid businessRuleTemplateId)
        {
            string result = await businessRuleService.ExportBrtListAsync(businessRuleTemplateId);
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }

        [HttpPost("Templates/ImportBrtFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ImportBrtFileCommandResponse> ImportBrtFromFile([FromForm] ImportBrtFileCommand command)
        {
            try
            {
                string fileContent = await ReadFileContentAsync(command.file);

                bool hasDuplicates = await businessRuleService.IsExistImportBrtFromUploadedFile(fileContent);
                if (!hasDuplicates)
                {
                    await businessRuleService.ImportBrtFromFile(fileContent);
                    return new ImportBrtFileCommandResponse(Result: true, DuplicatedRecordFound: false);
                }

                return await HandleDuplicateScenarioAsync(command, fileContent);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error importing BRT file . ");
                return new ImportBrtFileCommandResponse(Result: false, DuplicatedRecordFound: false);
            }
        }

        private async Task<string> ReadFileContentAsync(IFormFile file)
        {
            using var streamReader = new StreamReader(file.OpenReadStream());
            return await streamReader.ReadToEndAsync();
        }

        private async Task<ImportBrtFileCommandResponse> HandleDuplicateScenarioAsync(ImportBrtFileCommand command, string fileContent)
        {
            if (!command.dublicate)
                return new ImportBrtFileCommandResponse(Result: false, DuplicatedRecordFound: true);

            await businessRuleService.UpdateBusinessRuleTemplateAsync(fileContent);
            return new ImportBrtFileCommandResponse(Result: true, DuplicatedRecordFound: true);
        }

        #endregion

        #region BrtProps

        [HttpGet("Props/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(IEnumerable<BrtPropDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BrtPropDTO>> GetBrtProps([FromRoute] Guid businessRuleTemplateId)
        {
            var brtProps = await businessRuleService.GetBrtPropsAsync(businessRuleTemplateId);
            return mapper.Map<IEnumerable<BrtPropDTO>>(brtProps);
        }

        [HttpPost("Props/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtPropDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropDTO> AddBrtProp([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtPropCommand command)
        {
            BrtPropModel brtPropModel = mapper.Map<BrtPropModel>(command);
            var brtProp = await businessRuleService.AddBrtPropAsync(businessRuleTemplateId, brtPropModel);
            return mapper.Map<BrtPropDTO>(brtProp);
        }

        [HttpPut("Props/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtPropDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropDTO> UpdateBrtProp([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtPropCommand command)
        {
            BrtPropModel brtPropModel = mapper.Map<BrtPropModel>(command);
            BusinessRuleTemplateProp businessRuleTemplateProp = await businessRuleService.UpdateBrtPropAsync(businessRuleTemplateId, brtPropModel);
            return mapper.Map<BrtPropDTO>(businessRuleTemplateProp);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("Props/{brtPropId}")]
        public async Task DeleteBrtProp([FromRoute] Guid brtPropId)
        {
            await businessRuleService.DeleteBrtPropAsync(brtPropId);
        }

        #endregion

        #region BrtMediators

        [HttpGet("Mediators/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(IEnumerable<BrtMediatorDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BrtMediatorDTO>> GetBrtMediators([FromRoute] Guid businessRuleTemplateId)
        {
            var brtMediators = await businessRuleService.GetBrtMediatorsAsync(businessRuleTemplateId);
            return mapper.Map<IEnumerable<BrtMediatorDTO>>(brtMediators);
        }

        [HttpPost("Mediators/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtMediatorDTO), StatusCodes.Status200OK)]
        public async Task<BrtMediatorDTO> AddBrtMediator([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtMediatorCommand command)
        {
            BrtMediatorModel brtMediatorModel = mapper.Map<BrtMediatorModel>(command);
            var brtMediator = await businessRuleService.AddBrtMediatorAsync(businessRuleTemplateId, brtMediatorModel);
            return mapper.Map<BrtMediatorDTO>(brtMediator);
        }

        [HttpPut("Mediators/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtMediatorDTO), StatusCodes.Status200OK)]
        public async Task<BrtMediatorDTO> UpdateBrtMediator([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtMediatorCommand command)
        {
            BrtMediatorModel brtMediatorModel = mapper.Map<BrtMediatorModel>(command);
            BusinessRuleTemplateMediator businessRuleTemplateMediator = await businessRuleService.UpdateBrtMediatorAsync(businessRuleTemplateId, brtMediatorModel);
            return mapper.Map<BrtMediatorDTO>(businessRuleTemplateMediator);
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("Mediators/{brtMediatorId}")]
        public async Task DeleteBrtMediator([FromRoute] Guid brtMediatorId)
        {
            await businessRuleService.DeleteBrtMediatorAsync(brtMediatorId);
        }

        #endregion

        #region BrtPropTypes

        [HttpGet("PropTypes")]
        [ProducesResponseType(typeof(IEnumerable<BrtPropTypeDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BrtPropTypeDTO>> GetBrtPropTypes()
        {
            var brtPropTypes = await businessRuleService.GetBrtPropTypesAsync();
            return mapper.Map<IEnumerable<BrtPropTypeDTO>>(brtPropTypes);
        }

        [HttpPost("PropTypes")]
        [ProducesResponseType(typeof(BrtPropTypeDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropTypeDTO> AddBrtPropType([FromBody] BrtPropTypeCommand command)
        {
            BrtPropTypeModel brtPropTypeModel = mapper.Map<BrtPropTypeModel>(command);
            var brtPropType = await businessRuleService.AddBrtPropTypeAsync(brtPropTypeModel);
            return mapper.Map<BrtPropTypeDTO>(brtPropType);
        }

        [HttpPut("PropTypes")]
        [ProducesResponseType(typeof(BrtPropTypeDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropTypeDTO> UpdateBrtPropType([FromBody] BrtPropTypeCommand command)
        {
            BrtPropTypeModel brtPropTypeModel = mapper.Map<BrtPropTypeModel>(command);
            var brtPropType = await businessRuleService.UpdateBrtPropTypeAsync(brtPropTypeModel);
            return mapper.Map<BrtPropTypeDTO>(brtPropType);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("PropTypes/{brtPropTypeId}")]
        public async Task DeleteBrtPropType([FromRoute] Guid brtPropTypeId)
        {
            await businessRuleService.DeleteBrtPropTypeAsync(brtPropTypeId);
        }

        #endregion

        #region BrtPropTypeMaps

        [HttpGet("PropTypeMaps/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(IEnumerable<BrtPropTypeMapDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BrtPropTypeMapDTO>> GetBrtPropTypeMaps([FromRoute] Guid businessRuleTemplateId)
        {
            var brtPropTypeMaps = await businessRuleService.GetBrtPropTypeMapsAsync(businessRuleTemplateId);
            return mapper.Map<IEnumerable<BrtPropTypeMapDTO>>(brtPropTypeMaps);
        }

        [HttpPost("PropTypeMaps/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtPropTypeDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropTypeMapDTO> AddBrtPropTypeMap([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtPropTypeMapCommand command)
        {
            BrtPropTypeMapModel brtPropTypeMapModel = mapper.Map<BrtPropTypeMapModel>(command);
            var brtPropTypeMap = await businessRuleService.AddBrtPropTypeMapAsync(businessRuleTemplateId, brtPropTypeMapModel);
            return mapper.Map<BrtPropTypeMapDTO>(brtPropTypeMap);
        }

        [HttpPut("PropTypeMaps/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(BrtPropTypeDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropTypeMapDTO> UpdateBrtPropTypeMap([FromRoute] Guid businessRuleTemplateId, [FromBody] BrtPropTypeMapCommand command)
        {
            BrtPropTypeMapModel brtPropTypeMapModel = mapper.Map<BrtPropTypeMapModel>(command);
            var brtPropTypeMap = await businessRuleService.UpdateBrtPropTypeMapAsync(businessRuleTemplateId, brtPropTypeMapModel);
            return mapper.Map<BrtPropTypeMapDTO>(brtPropTypeMap);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("PropTypeMaps/{brtPropTypeMapId}")]
        public async Task DeleteBrtPropTypeMap([FromRoute] Guid brtPropTypeMapId)
        {
            await businessRuleService.DeleteBrtPropTypeMapAsync(brtPropTypeMapId);
        }

        #endregion

        #region BrtPropOperators

        [HttpGet("PropOperators")]
        [ProducesResponseType(typeof(IEnumerable<BrtPropOperatorDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BrtPropOperatorDTO>> GetBrtPropOperators()
        {
            var brtPropOperators = await businessRuleService.GetBrtPropOperatorsAsync();
            return mapper.Map<IEnumerable<BrtPropOperatorDTO>>(brtPropOperators);
        }
        [HttpPost("PropOperators")]
        [ProducesResponseType(typeof(BrtPropOperatorDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropOperatorDTO> AddBrtPropOperator([FromBody] BrtPropOperatorCommand command)
        {
            BrtPropOperatorModel brtPropOperatorModel = mapper.Map<BrtPropOperatorModel>(command);
            var brtPropOperator = await businessRuleService.AddBrtPropOperatorAsync(brtPropOperatorModel);
            return mapper.Map<BrtPropOperatorDTO>(brtPropOperator);
        }
        [HttpPut("PropOperators")]
        [ProducesResponseType(typeof(BrtPropOperatorDTO), StatusCodes.Status200OK)]
        public async Task<BrtPropOperatorDTO> UpdateBrtPropOperator([FromBody] BrtPropOperatorCommand command)
        {
            BrtPropOperatorModel brtPropOperatorModel = mapper.Map<BrtPropOperatorModel>(command);
            var brtPropOperator = await businessRuleService.UpdateBrtPropOperatorAsync(brtPropOperatorModel);
            return mapper.Map<BrtPropOperatorDTO>(brtPropOperator);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("PropOperators/{brtPropOperatorId}")]
        public async Task DeleteBrtPropOperator([FromRoute] Guid brtPropOperatorId)
        {
            await businessRuleService.DeleteBrtPropOperatorAsync(brtPropOperatorId);
        }

        #endregion

        #region BusinessRule

        [HttpGet("Rules/{moduleApiId}/{subscriptionApiId}/{businessRuleId?}")]
        [ProducesResponseType(typeof(IEnumerable<BusinessRuleBaseDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BusinessRuleBaseDTO>> GetBusinessRule([FromRoute] int moduleApiId, [FromRoute] int subscriptionApiId, [FromRoute] Guid? businessRuleId)
        {
            var businessRule = await businessRuleService.GetBusinessRuleAsync(moduleApiId, subscriptionApiId, businessRuleId);
            return mapper.Map<IEnumerable<BusinessRuleBaseDTO>>(businessRule);
        }

        [HttpPut("InsertRule")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertBusinessRule([FromBody] BusinessRuleCommand command)
        {
            var model = mapper.Map<BusinessRuleInsertModel>(command);
            await businessRuleService.InsertBusinessRuleAsync(model);

            return true;
        }

        [HttpPut("UpdateRule")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> UpdateBusinessRule([FromBody] BusinessRuleCommand command)
        {
            var model = mapper.Map<BusinessRuleUpdateModel>(command);

            var updateResult = await businessRuleService.UpdateBusinessRuleAsync(model);
            try
            {
                if (updateResult.Any())
                {
                    foreach (var item in updateResult)
                    {
                        if (item.SubscriptionApiId != null)
                            await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                        else
                            await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return true;
        }

        [HttpDelete("DeleteRule/{businessRuleId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteBusinessRule([FromRoute] Guid businessRuleId)
        {
            var businessRule = await businessRuleService.GetBusinessRuleByIdAsync(businessRuleId);
            var deleteResult = await businessRuleService.DeleteBusinessRuleAsync(businessRuleId);
            try
            {
                if (deleteResult && businessRule.BusinessRuleMaps.Any())
                {
                    foreach (var item in businessRule.BusinessRuleMaps)
                    {
                        if (item.SubscriptionApiId != null)
                            await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                        else
                            await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return deleteResult;
        }

        #endregion

        #region BusinessRuleOutput

        [HttpGet("RuleOutput/{businessRuleId}")]
        [ProducesResponseType(typeof(BusinessRuleOutputDto), StatusCodes.Status200OK)]
        public async Task<BusinessRuleOutputDto> GetBusinessRuleOutput([FromRoute] Guid businessRuleId)
        {
            var businessRule = await businessRuleService.GetBusinessRuleOutputAsync(businessRuleId);
            return mapper.Map<BusinessRuleOutputDto>(businessRule);
        }

        [HttpPut("InsertOrUpdateRuleOutput")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertBusinessRuleOutput([FromBody] BusinessRuleOutputCommand command)
        {
            var model = mapper.Map<BusinessRuleOutputModel>(command);
            var result = await businessRuleService.InsertOrUpdateBusinessRuleOutputAsync(model);

            try
            {
                if (result)
                {
                    if (model.SubscriptionApiId != 0)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(model.SubscriptionApiId);
                    else
                        await moduleApiService.ClearModuleApiCacheById(model.ModuleApiId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return result;
        }

        [HttpDelete("DeleteRuleOutput/{businessRuleId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteBusinessRuleOutput([FromRoute] Guid businessRuleId)
        {
            var businessRule = await businessRuleService.GetBusinessRuleByIdAsync(businessRuleId);
            var deleteResult = await businessRuleService.DeleteBusinessRuleAsync(businessRuleId);
            try
            {
                if (deleteResult && businessRule.BusinessRuleMaps.Any())
                {
                    foreach (var item in businessRule.BusinessRuleMaps)
                    {
                        if (item.SubscriptionApiId != null)
                            await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                        else
                            await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return deleteResult;
        }


        #endregion

        #region BusinessRuleItem

        [HttpGet("BusinessRuleItems/{businessRuleId}")]
        [ProducesResponseType(typeof(BusinessRuleDTO), StatusCodes.Status200OK)]
        public async Task<BusinessRuleDTO> GetBusinessRuleItems([FromRoute] Guid businessRuleId)
        {
            IEnumerable<AssemblyBasicInfoModel> inputs = null;
            IEnumerable<AssemblyBasicInfoModel> clientEntity = null;
            IEnumerable<AssemblyBasicInfoModel> outPuts = null;

            var businessRule = await businessRuleService.GetBusinessRuleIncludeMapAndTemplateByIdAsync(businessRuleId);
            var mapModel = businessRule.BusinessRuleMaps.Single();
            var apiId = mapModel.ModuleApiId ?? (await subscriptionApiService.GetSubscriptionApiAsync(mapModel.SubscriptionApiId.GetValueOrDefault())).ModuleApiId;
            //var mapModel = businessRule.BusinessRuleMaps.FirstOrDefault();
            //var apiId = (mapModel?.ModuleApiId != null) ? (await subscriptionApiService.GetSubscriptionApiAsync(mapModel.SubscriptionApiId.GetValueOrDefault())).ModuleApiId : 0;
            var apiInputModels = await moduleApiService.GetApiInputOutputTypeListAsync(apiId);
            if (apiInputModels != null && apiInputModels.Any())
            {
                var assemblyByte = apiInputModels.FirstOrDefault(f => f.Bank.Name == generalOptions.BankName && !f.IsOutput && f.IsActive)?.Dll
                                      ?? apiInputModels.FirstOrDefault(f => f.Bank.Name.ToLower() == "dotin" && !f.IsOutput && f.IsActive)?.Dll;
                if (assemblyByte != null)
                {
                    try
                    {
                        var dll = Assembly.Load(assemblyByte);
                        var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals("IRequestBody", StringComparison.OrdinalIgnoreCase)));
                        var counterInput = 1;
                        inputs = AssemblyHelper.GetAssemblyProperties(type, new List<AssemblyBasicInfoModel>(), ref counterInput);
                        //var counterClient = 1;
                        //clientEntity = GetAssemblyRootValueTypeProperties(typeof(Client), new List<BusinessRuleInputOutputAssembly>(), ref counterClient);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, ex.Message);
                    }
                }

                if (businessRule.BusinessRuleTemplate.RuleType == RuleTemplateType.OutPutFilter)
                {
                    var assemblyByteOut = apiInputModels.FirstOrDefault(f => f.Bank.Name == generalOptions.BankName && f.IsOutput && f.IsActive)?.Dll
                                          ?? apiInputModels.FirstOrDefault(f => f.Bank.Name.ToLower() == "dotin" && f.IsOutput && f.IsActive)?.Dll;
                    if (assemblyByteOut != null)
                    {
                        try
                        {
                            var dll = Assembly.Load(assemblyByteOut);
                            var type = dll.GetTypes().SingleOrDefault(t => !t.IsInterface && t.GetInterfaces().Any(a => a.Name.Equals("IResponseBody", StringComparison.OrdinalIgnoreCase)));
                            var counterOutPut = 1;
                            outPuts = AssemblyHelper.GetAssemblyProperties(type, new List<AssemblyBasicInfoModel>(), ref counterOutPut);
                            //var counterClient = 1;
                            //clientEntity = GetAssemblyRootValueTypeProperties(typeof(Client), new List<BusinessRuleInputOutputAssembly>(), ref counterClient);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, ex.Message);
                        }
                    }
                }
            }

            try
            {
                var counterClient = 1;
                clientEntity = AssemblyHelper.GetAssemblyRootValueTypeProperties(typeof(Client), new List<AssemblyBasicInfoModel>(), ref counterClient);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }

            switch (businessRule.BusinessRuleTemplate.RuleType)
            {
                case RuleTemplateType.Internal:
                    {
                        var dbModel = await businessRuleService.GetBusinessRuleItemsInternalAsync(businessRuleId);
                        if (dbModel == null)
                            throw new Exception(".پیدا نشد BusinessRule Internal");

                        var result = mapper.Map<BusinessRuleInternalDTO>(dbModel);
                        result.Inputs = inputs;
                        result.ClientEntity = clientEntity;
                        result.RuleTemplateType = businessRule.BusinessRuleTemplate.RuleType;
                        return result;
                    }
                case RuleTemplateType.ServiceOriented:
                    {
                        var dbModel = await businessRuleService.GetBusinessRuleItemsServiceAsync(businessRuleId);

                        if (dbModel == null)
                            throw new Exception(".پیدا نشد BusinessRule ServiceOriented");

                        var result = mapper.Map<BusinessRuleServiceDTO>(dbModel);
                        result.Inputs = inputs;
                        result.ClientEntity = clientEntity;
                        result.RuleTemplateType = businessRule.BusinessRuleTemplate.RuleType;
                        return result;
                    }
                case RuleTemplateType.OuTPut:
                    {
                        return null;
                    }
                case RuleTemplateType.OutPutFilter:
                    {
                        var dbModel = await businessRuleService.GetBusinessRuleItemsInternalAsync(businessRuleId);
                        if (dbModel == null)
                            throw new Exception(".پیدا نشد BusinessRule OutPutFilter");

                        var result = mapper.Map<BusinessRuleInternalDTO>(dbModel);
                        result.Inputs = inputs;
                        result.OutPuts = outPuts;
                        result.ClientEntity = clientEntity;
                        result.RuleTemplateType = businessRule.BusinessRuleTemplate.RuleType;
                        return result;
                    }
                default:
                    throw new Exception("معتبر نیست. RuleType ");
            }
        }

        [HttpPut("InsertOrUpdateItem")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertOrUpdateItem([FromBody] BusinessRuleItemCommand command)
        {
            var model = mapper.Map<BusinessRuleItemModel>(command);

            var ruleMapModels = await businessRuleService.InsertOrUpdateBusinessRuleItemAsync(model);
            if (ruleMapModels.RuleMaps.Any())
            {
                foreach (var item in ruleMapModels.RuleMaps)
                {
                    if (item.SubscriptionApiId != null)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                    else
                        await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                }
            }
            return true;
        }

        [HttpDelete("DeleteRuleItem/{businessRuleItemId}/{businessRuleId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteBusinessRuleItem([FromRoute] Guid businessRuleItemId, [FromRoute] Guid businessRuleId)
        {
            var businessRuleModel = await businessRuleService.GetBusinessRuleByIdAsync(businessRuleId);
            var deleteResult = await businessRuleService.DeleteBusinessRuleItemAsync(businessRuleItemId);
            try
            {
                if (deleteResult && businessRuleModel.BusinessRuleMaps.Any())
                {
                    foreach (var item in businessRuleModel.BusinessRuleMaps)
                    {
                        if (item.SubscriptionApiId != null)
                            await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                        else
                            await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }
            return deleteResult;
        }

        #endregion

        #region BusinessRuleMapWithRule

        [HttpGet("RuleMapsWithRule/{moduleApiId}/{subscriptionApiId}")]
        [ProducesResponseType(typeof(IEnumerable<BusinessRuleBaseDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BusinessRuleBaseDTO>> GetBusinessRuleMapWithRule([FromRoute] int moduleApiId, [FromRoute] int subscriptionApiId)
        {
            var businessRuleMaps = await businessRuleService.GetBusinessRuleMapsAsync(moduleApiId, subscriptionApiId);
            var businessRules = businessRuleMaps?.Select(s => new BusinessRuleByMapId { BusinessRule = s.BusinessRule, Id = s.Id }).ToList();
            return mapper.Map<IEnumerable<BusinessRuleBaseDTO>>(businessRules);
        }

        [HttpPut("InsertRuleMapWithRule")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertBusinessRuleMapWithRule([FromBody] BusinessRuleMapCommand command)
        {
            if (command.IsBadInsertRequest())
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "moduleApiId and SubscriptionApiId empty");

            var insertRuleModel = mapper.Map<BusinessRuleInsertModel>(command);
            var insertRuleId = await businessRuleService.InsertBusinessRuleAsync(insertRuleModel);
            var insertRuleMapModel = mapper.Map<BusinessRuleMapInsertModel>(command);
            insertRuleMapModel.BusinessRuleId = insertRuleId;
            var insertRuleMapResult = await businessRuleService.InsertBusinessRuleMapAsync(insertRuleMapModel);

            if (insertRuleMapResult)
            {
                if (insertRuleMapModel.SubscriptionApiId != null)
                    await subscriptionApiService.ClearSubscriptionApiCacheById(insertRuleMapModel.SubscriptionApiId.GetValueOrDefault());
                else
                    await moduleApiService.ClearModuleApiCacheById(insertRuleMapModel.ModuleApiId.GetValueOrDefault());
            }

            return insertRuleMapResult;
        }

        [HttpPut("UpdateRuleMapWithRule")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> UpdateBusinessRuleMapWithRule([FromBody] BusinessRuleMapCommand command)
        {
            if (command.IsBadUpdateRequest())
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "moduleApiId and SubscriptionApiId Or Id empty");

            var updateRuleModel = mapper.Map<BusinessRuleUpdateModel>(command);
            var updateRuleResult = await businessRuleService.UpdateBusinessRuleAsync(updateRuleModel);

            var updateRuleMapModel = mapper.Map<BusinessRuleMapUpdateModel>(command);
            var updateRuleMapResult = await businessRuleService.UpdateBusinessRuleMapAsync(updateRuleMapModel);

            try
            {
                if (updateRuleResult.Any())
                {
                    foreach (var item in updateRuleResult)
                    {
                        if (item.SubscriptionApiId != null)
                            await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                        else
                            await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return updateRuleMapResult;
        }

        [HttpPut("BulkUpdateBusinessRuleEnabledField")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> BulkUpdateBusinessRuleEnabledField([FromBody] BulkUpdateEnabledFieldCommand<Guid> command, CancellationToken cancellationToken)
        {
            return await businessRuleService.BulkUpdateBusinessRuleEnabledFieldAsync(command.Ids, command.Enabled, cancellationToken);
        }

        #endregion

        #region BusinessRuleMap

        [HttpGet("RuleMaps/{moduleApiId}/{subscriptionApiId}")]
        [ProducesResponseType(typeof(IEnumerable<BusinessRuleBaseDTO>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<BusinessRuleMapDto>> GetBusinessRuleMap([FromRoute] int moduleApiId, [FromRoute] int subscriptionApiId)
        {
            var businessRuleMaps = await businessRuleService.GetBusinessRuleMapsAsync(moduleApiId, subscriptionApiId);
            return mapper.Map<IEnumerable<BusinessRuleMapDto>>(businessRuleMaps);
        }

        [HttpGet("RuleMaps/{businessRuleTemplateId}")]
        [ProducesResponseType(typeof(IEnumerable<BusinessRuleBaseDTO>), StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<IEnumerable<BusinessRuleMapDto>> GetBusinessRuleMap([FromRoute] Guid businessRuleTemplateId)
        {
            var businessRuleMaps = await businessRuleService.GetBusinessRuleMapsAsync(businessRuleTemplateId);
            return mapper.Map<IEnumerable<BusinessRuleMapDto>>(businessRuleMaps);
        }


        [HttpPut("InsertRuleMap")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> InsertBusinessRuleMap([FromBody] BusinessRuleMapCommand command)
        {
            if (command.IsBadInsertRequest())
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "moduleApiId and SubscriptionApiId empty");

            var insertRuleMapModel = mapper.Map<BusinessRuleMapInsertModel>(command);
            var insertRuleMapResult = await businessRuleService.InsertBusinessRuleMapAsync(insertRuleMapModel);

            try
            {
                if (insertRuleMapResult)
                {
                    if (insertRuleMapModel.SubscriptionApiId != null)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(insertRuleMapModel.SubscriptionApiId.GetValueOrDefault());
                    else
                        await moduleApiService.ClearModuleApiCacheById(insertRuleMapModel.ModuleApiId.GetValueOrDefault());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return insertRuleMapResult;
        }

        [HttpPut("UpdateRuleMap")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> UpdateBusinessRuleMap([FromBody] BusinessRuleMapCommand command)
        {
            if (command.IsBadUpdateRequest())
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "moduleApiId and SubscriptionApiId Or Id empty");

            var updateRuleMapModel = mapper.Map<BusinessRuleMapUpdateModel>(command);
            var updateRuleMapResult = await businessRuleService.UpdateBusinessRuleMapAsync(updateRuleMapModel);

            try
            {
                if (updateRuleMapResult)
                {
                    if (updateRuleMapModel.SubscriptionApiId != null)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(updateRuleMapModel.SubscriptionApiId.GetValueOrDefault());
                    else
                        await moduleApiService.ClearModuleApiCacheById(updateRuleMapModel.ModuleApiId.GetValueOrDefault());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }

            return updateRuleMapResult;
        }

        [HttpDelete("DeleteRuleMap/{businessRuleMapId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> DeleteBusinessRuleMap([FromRoute] Guid businessRuleMapId)
        {
            try
            {
                var businessRuleMap = await businessRuleService.GetBusinessRuleMapByIdAsync(businessRuleMapId);
                var subApiId = businessRuleMap.SubscriptionApiId;
                var moduleApiId = businessRuleMap.ModuleApiId;
                var deleteResult = await businessRuleService.DeleteBusinessRuleMapAsync(businessRuleMapId);

                if (deleteResult)
                {
                    if (subApiId != null)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(subApiId.GetValueOrDefault());
                    else
                        await moduleApiService.ClearModuleApiCacheById(moduleApiId.GetValueOrDefault());
                }

                return deleteResult;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                return false;
            }
        }

        [HttpPost("RuleMaps/ExportRuleMapFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<FileResult> ExportRuleMapFile([FromBody] BusinessRuleMapExportModel model)
        {
            if (model.BusinessRuleMapIds.Count == 0)
            {
                logger.LogError("Selected BusinessRuleMap is empty.");
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "Selected BusinessRuleMap is empty.");
            }

            string result = await businessRuleService.ExportRuleMapListAsync(model);
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }

        [HttpPost("RuleMaps/ExportRuleMapString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<string> ExportRuleMapString([FromBody] BusinessRuleMapExportModel model)
        {
            if (model.BusinessRuleMapIds.Count == 0)
            {
                logger.LogError("Selected BusinessRuleMap is empty.");
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "Selected BusinessRuleMap is empty.");
            }
            string result = await businessRuleService.ExportRuleMapListAsync(model);
            return result;
        }


        [HttpPost("RuleMaps/ImportRuleMapFromFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<bool> ImportRuleMapFromFile([FromForm] ImportBusinessRuleMapFileCommand command)
        {
            int apiId = 0, subsApiId = 0;
            if (int.TryParse(command.ModuleApiId, out int _apiId) && _apiId != 0)
                apiId = _apiId;
            else
            if (int.TryParse(command.SubscriptionApiId, out int _subsApiId) && _subsApiId != 0)
                subsApiId = _subsApiId;

            if (apiId == 0 && subsApiId == 0)
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "ModuleApiId and SubscriptionApiId are 0.");

            string fileString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.File.OpenReadStream()))
            {
                fileString = await streamReader.ReadToEndAsync();
            }
            await businessRuleService.ImportRuleMapFromFile(fileString, apiId, subsApiId);

            return true;
        }

        [HttpPost("RuleMaps/ImportRuleMapFromString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<bool> ImportRuleMapFromString([FromBody] ImportBusinessRuleMapStringCommand command)
        {
            int apiId = 0, subsApiId = 0;
            if (int.TryParse(command.ModuleApiId, out int _apiId) && _apiId != 0)
                apiId = _apiId;
            else
            if (int.TryParse(command.SubscriptionApiId, out int _subsApiId) && _subsApiId != 0)
                subsApiId = _subsApiId;

            if (apiId == 0 && subsApiId == 0)
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "ModuleApiId and SubscriptionApiId are 0.");
            await businessRuleService.ImportRuleMapFromFile(command.Content, apiId, subsApiId);

            return true;
        }


        #endregion

        #region WebService

        [HttpGet("WebService/GetTemplates/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceGetTemplates([FromRoute] int clientId, [FromRoute] string apiKey)
        {
            var result = new WsResponseDTO();
            try
            {
                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey);
                if (checkResult.InternalError || (!checkResult.CanRead))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var businessRuleTemplates = await businessRuleService.GetWsBusinessRuleTemplatesAsync();
                result.Set(businessRuleTemplates);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;
        }

        [HttpPost("WebService/GetBusinessRules/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceGetBusinessRules([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsBusinessRuleCommand command)
        {
            var result = new WsResponseDTO();
            try
            {
                //var subsApiId = await businessRuleService.GetSubsApiId(clientId, command.ModuleName, command.ApiName);
                var subsApiId = await businessRuleService.GetSubsApiId(apiKey, command.ModuleName, command.ApiName);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey);
                if (checkResult.InternalError || (!checkResult.CanRead))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var businessRuleMap = (await GetBusinessRuleMap(0, subsApiId)).ToList();
                result.Set(businessRuleMap);

            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;
        }

        [HttpPost("WebService/AddBusinessRule/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceAddBusinessRule([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsBusinessRuleMapCommand command)
        {
            var result = new WsResponseDTO();
            try
            {
                var subsApiId = await businessRuleService.GetSubsApiId(apiKey, command.ModuleName, command.ApiName);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey);
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanCreate))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var newCommand = new BusinessRuleMapCommand()
                {
                    Id = new Guid(),
                    Title = command.Title,
                    IsActive = command.IsActive,
                    IsOriginal = false,
                    BrId = new Guid(),
                    BrtId = command.TemplateId,
                    GeneralError = command.GeneralError,
                    ErrorStatusCode = command.ErrorStatusCode,
                    SpecialError = command.SpecialError,
                    SubApiId = subsApiId,
                    WebServiceAccess = true
                };



                var insertBusinessRuleMapWithRuleResult = await WsInsertBusinessRuleMapWithRule(newCommand);
                result.Set(insertBusinessRuleMapWithRuleResult);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;


        }

        [HttpPost("WebService/EditBusinessRule/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceEditBusinessRule([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsEditBusinessRuleMapCommand command)
        {
            var result = new WsResponseDTO();
            try
            {

                var checkBusinessRuleClient = await businessRuleService.CheckBusinessRuleClient(command.RuleId, apiKey);
                if (!checkBusinessRuleClient)
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey);
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanUpdate))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var businessRule = await businessRuleService.GetBusinessRuleByIdAsync(command.RuleId);
                if (businessRule == null)
                    throw new MediatorException("BusinessRule not found.", 4033, command.RuleId.ToString());


                var businessRuleMap = businessRule.BusinessRuleMaps.FirstOrDefault(a => a.BusinessRuleId == businessRule.Id);
                if (businessRuleMap == null)
                    throw new MediatorException("BusinessRuleMap Not Found.", 4035, "BusinessRuleId:" + command.RuleId.ToString());


                var newCommand = new BusinessRuleMapCommand()
                {
                    Id = command.RuleId,
                    Title = command.Title,
                    IsActive = command.IsActive,
                    GeneralError = command.GeneralError,
                    ErrorStatusCode = command.ErrorStatusCode,
                    SpecialError = command.SpecialError,
                    SubApiId = businessRuleMap.SubscriptionApiId,
                    WebServiceAccess = businessRuleMap.WebServiceAccess
                };

                var updateBusinessRuleMapWithRuleResult = await UpdateBusinessRuleMapWithRule(newCommand);
                result.Set(updateBusinessRuleMapWithRuleResult);

            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;



        }

        [HttpDelete("WebService/DeleteBusinessRule/{clientId}/{apiKey}/{id}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceDeleteBusinessRule([FromRoute] int clientId, [FromRoute] string apiKey, [FromRoute] Guid id)
        {

            var result = new WsResponseDTO();
            try
            {
                var checkBusinessRuleClient = await businessRuleService.CheckBusinessRuleClient(id, apiKey);
                if (!checkBusinessRuleClient)
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, id.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanDelete))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);


                var deleteBusinessRuleResult = await DeleteBusinessRule(id);
                result.Set(deleteBusinessRuleResult);

            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;


        }


        [HttpGet("WebService/GetBusinessRuleItems/{clientId}/{apiKey}/{businessRuleId}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceGetBusinessRuleItems([FromRoute] int clientId, [FromRoute] string apiKey, [FromRoute] Guid businessRuleId)
        {
            var result = new WsResponseDTO();
            try
            {
                var checkBusinessRuleClient = await businessRuleService.CheckBusinessRuleClient(businessRuleId, apiKey);
                if (!checkBusinessRuleClient)
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, businessRuleId.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanRead))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var getBusinessRuleItemsResult = await GetBusinessRuleItems(businessRuleId);
                result.Set(getBusinessRuleItemsResult);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;

        }

        [HttpPut("WebService/AddBusinessRuleItem/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceAddBusinessRuleItem([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsAddBusinessRuleItemCommand command)
        {
            var result = new WsResponseDTO();
            try
            {
                var checkBusinessRuleClient = await businessRuleService.CheckBusinessRuleClient(command.RuleId, apiKey);
                if (!checkBusinessRuleClient)
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, command.RuleId.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanCreate))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var newCommand = new BusinessRuleItemCommand()
                {
                    BusinessRuleId = command.RuleId,
                    BrtPropOperatorId = command.OperatorId,
                    InputPlace = command.InputPlace,
                    InputSelectorString = command.InputSelectorString,
                    ExpectedValue = command.ExpectedValue,
                    ErrorStatusCode = command.ErrorStatusCode,
                    SpecificError = command.SpecificError,
                    IsActive = command.IsActive,
                    IsMandetory = command.IsMandetory
                };

                var insertOrUpdateItemResult = await WsInsertOrUpdateItem(newCommand);
                result.Set(insertOrUpdateItemResult);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;

        }


        [HttpPut("WebService/EditBusinessRuleItem/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceEditBusinessRuleItem([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsEditBusinessRuleItemCommand command)
        {

            var result = new WsResponseDTO();
            try
            {
                var businessRuleId = await businessRuleService.CheckBusinessRuleItemClient(command.ItemId, apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, businessRuleId.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanUpdate))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var newCommand = new BusinessRuleItemCommand()
                {
                    Guid = command.ItemId,
                    BusinessRuleId = businessRuleId,
                    BrtPropOperatorId = command.OperatorId,
                    InputPlace = command.InputPlace,
                    InputSelectorString = command.InputSelectorString,
                    ExpectedValue = command.ExpectedValue,
                    ErrorStatusCode = command.ErrorStatusCode,
                    SpecificError = command.SpecificError,
                    IsMandetory = command.IsMandetory,
                    IsActive = command.IsActive,

                };
                var insertOrUpdateItemResult = await InsertOrUpdateItem(newCommand);
                result.Set(insertOrUpdateItemResult);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);
            }
            return result;

        }

        [HttpPut("WebService/EditBusinessRuleItemMetaData/{clientId}/{apiKey}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceEditBusinessRuleItemMetaData([FromRoute] int clientId, [FromRoute] string apiKey, [FromBody] WsEditBusinessRuleItemMetaDataCommand command)
        {
            var result = new WsResponseDTO();
            try
            {
                var businessRuleId = await businessRuleService.CheckBusinessRuleItemClient(command.ItemId, apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, businessRuleId.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanUpdateMetaData))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var newCommand = new BusinessRuleItemCommand()
                {
                    Guid = command.ItemId,
                    BusinessRuleId = businessRuleId,
                    ExpectedValue = command.ExpectedValue
                };
                var insertOrUpdateItemResult = await InsertOrUpdateItem(newCommand);
                result.Set(insertOrUpdateItemResult);

            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);

            }
            return result;

        }


        [HttpDelete("WebService/DeleteBusinessRuleItem/{clientId}/{apiKey}/{businessRuleItemId}")]
        [ProducesResponseType(typeof(WsResponseDTO), StatusCodes.Status200OK)]
        public async Task<WsResponseDTO> WebServiceDeleteBusinessRuleItem([FromRoute] int clientId, [FromRoute] string apiKey, [FromRoute] Guid businessRuleItemId)
        {
            var result = new WsResponseDTO();
            try
            {
                var businessRuleId = await businessRuleService.CheckBusinessRuleItemClient(businessRuleItemId, apiKey);

                var checkResult = await businessRuleService.CheckClientBusinessRuleAccess(clientId, apiKey, businessRuleId.ToString());
                if (checkResult.InternalError || !checkResult.WebServicAccess || (!checkResult.CanDelete))
                    throw new MediatorException("You do not have the right to access this service", 1746, clientId.ToString() + "_" + apiKey);

                var deleteBusinessRuleItemResult = await DeleteBusinessRuleItem(businessRuleItemId, businessRuleId);
                result.Set(deleteBusinessRuleItemResult);
            }
            catch (MediatorException ex)
            {
                result.RsCode = ex.RsCode;
                result.Message = ex.Message;
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.ResultData = GetEntityExceptionResultData(ex);

            }
            return result;

        }

        private async Task<string> WsInsertBusinessRuleMapWithRule(BusinessRuleMapCommand command)
        {
            if (command.IsBadInsertRequest())
                throw new ExceptionHandler(HttpStatusCode.BadRequest, "moduleApiId and SubscriptionApiId empty");

            var insertRuleModel = mapper.Map<BusinessRuleInsertModel>(command);
            var insertRuleId = await businessRuleService.InsertBusinessRuleAsync(insertRuleModel);
            var insertRuleMapModel = mapper.Map<BusinessRuleMapInsertModel>(command);
            insertRuleMapModel.BusinessRuleId = insertRuleId;
            var insertRuleMapResult = await businessRuleService.InsertBusinessRuleMapAsync(insertRuleMapModel);

            if (insertRuleMapResult)
            {
                if (insertRuleMapModel.SubscriptionApiId != null)
                    await subscriptionApiService.ClearSubscriptionApiCacheById(insertRuleMapModel.SubscriptionApiId.GetValueOrDefault());
                else
                    await moduleApiService.ClearModuleApiCacheById(insertRuleMapModel.ModuleApiId.GetValueOrDefault());
            }

            return insertRuleId.ToString();
        }

        private async Task<string> WsInsertOrUpdateItem(BusinessRuleItemCommand command)
        {
            var model = mapper.Map<BusinessRuleItemModel>(command);

            var result = await businessRuleService.InsertOrUpdateBusinessRuleItemAsync(model);
            if (result.RuleMaps.Any())
            {
                foreach (var item in result.RuleMaps)
                {
                    if (item.SubscriptionApiId != null)
                        await subscriptionApiService.ClearSubscriptionApiCacheById(item.SubscriptionApiId.GetValueOrDefault());
                    else
                        await moduleApiService.ClearModuleApiCacheById(item.ModuleApiId.GetValueOrDefault());
                }
            }
            return result.BusinessRuleItemId;
        }

        private object GetEntityExceptionResultData(Exception ex)
        {
            object result = null;
            if (ex is EntityException)
            {
                var entity = (EntityException)ex;
                result = new
                {
                    entity.EntityName,
                    entity.EntityId,
                    Entitytype = entity.Entitytype.ToString(),
                    entity.UserMessage
                };
            }
            return result;
        }
        #endregion
    }
}