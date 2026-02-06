using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class BusinessRuleService : IBusinessRuleService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IBusinessRuleExceptionFactory _businessRuleExceptionFactory;
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;
        private readonly ILogger _logger;
        private readonly IMediatorService _mediatorService;
        private readonly IEndpointService _endpointService;
        private readonly IRegexRollService _regexRollService;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public BusinessRuleService(BaseContext context, IDashboardCacheService cacheService, IBusinessRuleExceptionFactory businessRuleExceptionFactory, IStringLocalizer<ServicesResource> stringLocalizer,
            ILogger<BusinessRuleService> logger,
            IMediatorService mediatorService,
            IEndpointService endpointService,
            IRegexRollService regexRollService,
            IBulkUpdateFieldService bulkUpdateFieldService
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            _businessRuleExceptionFactory = businessRuleExceptionFactory;
            _stringLocalizer = stringLocalizer;
            _logger = logger;
            _endpointService = endpointService;
            _mediatorService = mediatorService;
            _regexRollService = regexRollService;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        #region BusinessRuleTemplate

        public async Task<BusinessRuleTemplate> FindBusinessRuleTemplateAsync(Guid brtId)
        {
            _logger.LogInformation("Starting FindBusinessRuleTemplateAsync: brtId: {BrtId}", brtId);
            var result = await context.BusinessRuleTemplates.FindAsync(brtId);
            _logger.LogInformation("FindBusinessRuleTemplateAsync completed: result: {result}", result?.ToSafeJson());
            return result;
        }
        public Task<List<BusinessRuleTemplate>> GetBusinessRuleTemplatesAsync(bool? isActive)
        {
            _logger.LogInformation("Starting GetBusinessRuleTemplatesAsync: isActive: {IsActive}", isActive);
            var query = context.BusinessRuleTemplates.AsQueryable();
            if (isActive != null)
                query = query.Where(w => w.IsActive == isActive);
            return query.AsNoTracking().ToListAsync();
        }
        public async Task<BusinessRuleTemplate> AddBusinessRuleTemplateAsync(BusinessRuleTemplateModel businessRuleTemplateModel)
        {
            _logger.LogInformation($"Starting AddBusinessRuleTemplateAsync. businessRuleTemplateModel : {businessRuleTemplateModel?.ToSafeJson()}");

            var businessRuleTemplate = new BusinessRuleTemplate();

            try
            {
                if (businessRuleTemplateModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplates.AnyAsync(a => a.Title == businessRuleTemplateModel.Title))
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplate), businessRuleTemplateModel.Title);
                }
                else
                {
                    var businessRuleTemplates = await context.BusinessRuleTemplates.Where(a => a.Id == businessRuleTemplateModel.Id).FirstOrDefaultAsync();
                    if (businessRuleTemplates != null)
                    {
                        if (await context.BusinessRuleTemplates.AnyAsync(p => p.Title == businessRuleTemplateModel.Title && p.Id != businessRuleTemplateModel.Id))
                            throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplate), businessRuleTemplateModel.Title);

                        businessRuleTemplates.Title = businessRuleTemplateModel.Title;
                        businessRuleTemplates.RuleType = (RuleTemplateType)businessRuleTemplateModel.RuleType;
                        businessRuleTemplates.IsActive = businessRuleTemplateModel.IsActive;
                        businessRuleTemplates.WebServiceAccess = businessRuleTemplateModel.WebServiceAccess;

                        await context.SaveChangesAsync(true);

                        return businessRuleTemplates;
                    }
                }

                if (await context.BusinessRuleTemplates.AnyAsync(a => a.Title == businessRuleTemplateModel.Title))
                    throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplate), businessRuleTemplateModel.Title);

                businessRuleTemplate.Title = businessRuleTemplateModel.Title;
                businessRuleTemplate.RuleType = (RuleTemplateType)businessRuleTemplateModel.RuleType;
                businessRuleTemplate.IsActive = businessRuleTemplateModel.IsActive;
                businessRuleTemplate.WebServiceAccess = businessRuleTemplateModel.WebServiceAccess;

                if (businessRuleTemplateModel.Id != Guid.Empty)
                    businessRuleTemplate.Id = businessRuleTemplateModel.Id;

                context.BusinessRuleTemplates.Add(businessRuleTemplate);
                await context.SaveChangesAsync(true);

                _logger.LogInformation("BusinessRuleTemplate added successfully: Id: {Id}, Title: {Title}", businessRuleTemplate.Id, businessRuleTemplate.Title);
                return businessRuleTemplate;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning("EntityException while adding BusinessRuleTemplate: Title: {Title}, Message: {Message}", businessRuleTemplateModel?.Title, eex.Message);
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding BusinessRuleTemplate: Title: {Title}", businessRuleTemplateModel?.Title);
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", businessRuleTemplate.Title, ex.Message], typeof(BusinessRuleTemplate), businessRuleTemplate.Id.ToString());
            }

        }
        public async Task<BusinessRuleTemplate> UpdateBusinessRuleTemplateAsync(BusinessRuleTemplateModel _businessRuleTemplate)
        {
            _logger.LogInformation($"Starting UpdateBusinessRuleTemplateAsync. businessRuleTemplate : {_businessRuleTemplate?.ToSafeJson()}");

            var businessRuleTemplate = await context.BusinessRuleTemplates
                .FirstOrDefaultAsync(c => c.Id == _businessRuleTemplate.Id);
            if (businessRuleTemplate == null)
            {
                _logger.LogWarning("BusinessRuleTemplate not found for update: Id: {Id}", _businessRuleTemplate?.Id);
                throw new EntityNotFoundException(typeof(BusinessRuleTemplate), _businessRuleTemplate.Id.ToString());
            }

            if (businessRuleTemplate.RuleType != (RuleTemplateType)_businessRuleTemplate.RuleType)
                throw _businessRuleExceptionFactory.FieldUpdatingImpossible(nameof(RuleTemplateType));

            if (await context.BusinessRuleTemplates.AnyAsync(a => a.Title == _businessRuleTemplate.Title && a.Id != _businessRuleTemplate.Id))
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplate), _businessRuleTemplate.Title);

            _logger.LogInformation($"businessRuleTemplate founded for update . businessRuleTemplate : {businessRuleTemplate.ToSafeJson()}");

            businessRuleTemplate.Title = _businessRuleTemplate.Title;
            businessRuleTemplate.IsActive = _businessRuleTemplate.IsActive;
            businessRuleTemplate.WebServiceAccess = _businessRuleTemplate.WebServiceAccess;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("BusinessRuleTemplate updated successfully: Id: {Id}, Title: {Title}", businessRuleTemplate.Id, businessRuleTemplate.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating BusinessRuleTemplate: Id: {Id}", _businessRuleTemplate?.Id);
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", businessRuleTemplate.Title, ex.Message], typeof(BusinessRuleTemplate), businessRuleTemplate.Id.ToString());
            }

            return businessRuleTemplate;
        }
        public async Task DeleteBusinessRuleTemplateAsync(Guid businessRuleTemplateId)
        {
            _logger.LogInformation("Starting DeleteBusinessRuleTemplateAsync: businessRuleTemplateId: {BusinessRuleTemplateId}", businessRuleTemplateId);

            var businessRuleTemplate = await context.BusinessRuleTemplates
              .FirstOrDefaultAsync(m => m.Id == businessRuleTemplateId);

            try
            {
                if (businessRuleTemplate == null)
                {
                    _logger.LogWarning("BusinessRuleTemplate not found for deletion: businessRuleTemplateId: {BusinessRuleTemplateId}", businessRuleTemplateId);
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplate), businessRuleTemplateId.ToString());
                }

                _logger.LogInformation("BusinessRuleTemplate found for deletion. businessRuleTemplate : {businessRuleTemplate}", businessRuleTemplate.ToSafeJson());

                await StageRemovingOfBusinessRuleAsync(businessRuleTemplateId, true);

                context.BusinessRuleTemplates.Remove(businessRuleTemplate);

                await context.SaveChangesAsync(true);
                _logger.LogInformation("BusinessRuleTemplate deleted successfully : businessRuleTemplateId: {BusinessRuleTemplateId}", businessRuleTemplateId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException, "Failed to delete BusinessRuleTemplate");
                throw new InvalidDeleteEntityException("UnableToDelete " + businessRuleTemplate.Title, typeof(BusinessRuleTemplate), businessRuleTemplateId.ToString());
            }
        }

        public async Task<bool> IsExistBusinessRuleTemplateAsync(BusinessRuleTemplateModel businessRuleTemplate)
        {
            _logger.LogInformation("Starting IsExistBusinessRuleTemplateAsync: Id: {Id}", businessRuleTemplate?.Id);
            return await context.BusinessRuleTemplates.AnyAsync(a => a.Id == businessRuleTemplate.Id);
        }

        public async Task<string> ExportBrtListAsync(Guid businessRuleTemplateId)
        {
            _logger.LogInformation("Starting ExportBrtListAsync: businessRuleTemplateId: {BusinessRuleTemplateId}", businessRuleTemplateId);
            string result = null;
            try
            {

                var businessRuleTemplates = await context.BusinessRuleTemplates.Where(a => a.Id == businessRuleTemplateId)
                    .Include("BusinessRuleTemplateMediators.Mediator.MediatorRegexs.RegexRoll")
                    .Include("BusinessRuleTemplateMediators.Mediator.RequestEndPoint")
                    .Include("BusinessRuleTemplateProps.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators")
                    .Include("BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType.BusinessRuleTemplateProps")
                    .Include("BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators")
                    .Include("BusinessRuleTemplateProps.BusinessRuleTemplatePropType")
                    .ToListAsync();

                var brtMediators = businessRuleTemplates.SelectMany(x => x.BusinessRuleTemplateMediators).ToList();
                var mediators = brtMediators.Select(x => x.Mediator).ToList();
                var mediatorRegexs = mediators.SelectMany(x => x.MediatorRegexs).ToList();
                var endPoints = mediators.Select(x => x.RequestEndPoint).ToList();
                var regexRolls = mediatorRegexs.Select(x => x.RegexRoll).ToList();

                var businessRuleTemplateProps = businessRuleTemplates.SelectMany(x => x.BusinessRuleTemplateProps).ToList();
                var businessRuleTemplatePropTypeMaps = businessRuleTemplates.SelectMany(x => x.BusinessRuleTemplatePropTypeMaps).ToList();
                var businessRuleTemplatePropTypes = businessRuleTemplatePropTypeMaps.Select(x => x.BusinessRuleTemplatePropType).ToList();

                var businessRuleTemplateProps_brtPropTypes = businessRuleTemplatePropTypes.Union(businessRuleTemplateProps.Select(x => x.BusinessRuleTemplatePropType)).Distinct().ToList();
                var businessRuleTemplatePropOperators = businessRuleTemplateProps_brtPropTypes.SelectMany(x => x.BusinessRuleTemplatePropOperators).ToList();

                var response = new
                {
                    BusinessRuleTemplates = businessRuleTemplates?.Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.RuleType,
                        x.IsActive,
                        x.WebServiceAccess
                    }
                    ).ToList(),
                    BusinessRuleTemplateMediators = brtMediators?.Select(x => new
                    {
                        x.Id,
                        x.BrtId,
                        x.MediatorId,
                    }
                    ).ToList(),
                    Mediators = mediators?.Select(x => new
                    {
                        Guid = x.Id,
                        x.Name,
                        Namespace = x.NameSpace,
                        x.Reversible,
                        x.SkipProviderErrors,
                        x.Zone,
                        x.RequestTimeout,
                        x.AttachPath,
                        x.MediatorType,
                        EndpointAddressId = x.RequestEndPoint?.Id,
                    }).ToList(),
                    Endpoints = endPoints?.Where(x => x != null).Select(x => new
                    {
                        Address = "x",
                        x.Id,
                        x.Name,
                        x.ThumbPrint,
                        x.IncludeCertificate
                    }).ToList(),
                    RegexRolls = regexRolls?.Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.Description,
                        x.Pattern,
                    }).ToList(),
                    MediatorRegexs = mediatorRegexs?.Select(x => new
                    {
                        MediatorId = x.Mediator.Id,
                        RegexRollId = x.RegexRoll.Id,
                        x.RegexInput,
                        x.LogPort,
                        x.ReplacePattern,
                    }).ToList(),
                    BusinessRuleTemplateProps = businessRuleTemplateProps?.Select(x => new
                    {
                        x.Id,
                        x.BrtId,
                        x.PropTypeId,
                        x.PropName,
                        x.PropTitle
                    }).ToList(),
                    BusinessRuleTemplatePropTypeMaps = businessRuleTemplatePropTypeMaps?.Select(x => new
                    {
                        x.Id,
                        x.BrtId,
                        PropTypeId = x.BrtptId
                    }).ToList(),
                    BusinessRuleTemplatePropTypes = businessRuleTemplateProps_brtPropTypes?.Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.Title
                    }).ToList(),
                    BusinessRuleTemplatePropOperators = businessRuleTemplatePropOperators?.Select(x => new
                    {
                        x.Id,
                        x.PropTypeId,
                        x.Name,
                        x.Title,
                        x.InputType
                    }).ToList()
                };
                result = response.ToJson();

                _logger.LogInformation("ExportBrtListAsync Finished successfully : businessRuleTemplateId: {BusinessRuleTemplateId}", businessRuleTemplateId);
                _logger.LogDebug("ExportBrtListAsync Finished successfully : result: {result}", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in exporting BusinessRuleTemplates in {businessRuleTemplateId}");
                throw;
            }
            return result;
        }

        public async Task ImportBrtFromFile(string fileString)
        {
            _logger.LogDebug($"Starting ImportBrtFromFile: fileString: {fileString?.ToSafeJson()}");

            try
            {
                var desetilizedModel = fileString.JsonDeserialize<DeserilizedBrtModel>(); //serializer.Deserialize<DeserilizedBrtModel>(fileString);

                var businessRuleTemplate = desetilizedModel.BusinessRuleTemplates.FirstOrDefault();
                if (businessRuleTemplate != null)
                {

                    _logger.LogInformation($"businessRuleTemplate found . businessRuleTemplate : {businessRuleTemplate.ToSafeJson()}"); 

                    foreach (var endpoint in desetilizedModel.Endpoints)
                        await _endpointService.AddEndpointAsync(endpoint, true);

                    foreach (var regexRoll in desetilizedModel.RegexRolls)
                        await _regexRollService.AddRegexRollAsync(regexRoll);

                    foreach (var mediator in desetilizedModel.Mediators)
                        await _mediatorService.AddMediatorAsync(mediator);

                    foreach (var mediatorRegex in desetilizedModel.MediatorRegexs)
                        await _mediatorService.AddMediatorRegexAsync(mediatorRegex, true);

                    foreach (var brtPropType in desetilizedModel.BusinessRuleTemplatePropTypes)
                        await AddBrtPropTypeAsync(brtPropType);

                    await AddBusinessRuleTemplateAsync(businessRuleTemplate);

                    foreach (var brtProp in desetilizedModel.BusinessRuleTemplateProps)
                        await AddBrtPropAsync(businessRuleTemplate.Id, brtProp);

                    foreach (var brtPropOperator in desetilizedModel.BusinessRuleTemplatePropOperators)
                        await AddBrtPropOperatorAsync(brtPropOperator);

                    foreach (var brtMediator in desetilizedModel.BusinessRuleTemplateMediators)
                        await AddBrtMediatorAsync(businessRuleTemplate.Id, brtMediator);

                    foreach (var brtPropTypeMap in desetilizedModel.BusinessRuleTemplatePropTypeMaps)
                        await AddBrtPropTypeMapAsync(businessRuleTemplate.Id, brtPropTypeMap);
                }
            }
            catch (Exception)
            {
                throw _businessRuleExceptionFactory.InvalidFile();
            }

        }

        public async Task<bool> ExistImportBrtFromFile(string fileString)
        {
            _logger.LogDebug($"Starting ExistImportBrtFromFile: fileString: {fileString?.ToSafeJson()}");
            try
            {
                var desetilizedModel = JsonConvert.DeserializeObject<DeserilizedBrtModel>(fileString);

                var businessRuleTemplate = desetilizedModel.BusinessRuleTemplates.FirstOrDefault();
                if (businessRuleTemplate != null)
                {
                    _logger.LogInformation($"businessRuleTemplate found . businessRuleTemplate : {businessRuleTemplate.ToSafeJson()}");

                    if (await IsExistBusinessRuleTemplateAsync(businessRuleTemplate))
                    {
                        foreach (var brtProp in desetilizedModel.BusinessRuleTemplateProps)
                            if (await ExistBrtPropAsync(brtProp)) return true;

                        foreach (var brtPropOperator in desetilizedModel.BusinessRuleTemplatePropOperators)
                            if (await ExistBrtPropOperatorAsync(brtPropOperator)) return true;

                        foreach (var brtMediator in desetilizedModel.BusinessRuleTemplateMediators)
                            if (await ExistBrtMediatorAsync(brtMediator)) return true;

                        foreach (var brtPropTypeMap in desetilizedModel.BusinessRuleTemplatePropTypeMaps)
                            if (await ExistBrtPropTypeMapAsync(brtPropTypeMap)) return true;

                        foreach (var brtPropType in desetilizedModel.BusinessRuleTemplatePropTypes)
                            if (await ExistBrtPropTypesAsync(brtPropType)) return true;
                    }
                    return false;
                }
                throw _businessRuleExceptionFactory.InvalidFile();
            }
            catch (Exception)
            {
                throw _businessRuleExceptionFactory.InvalidFile();
            }
        }

        public async Task ImportRuleMapFromFile(string fileString, int moduleApiId, int subscriptionApiId)
        {

            if (moduleApiId == 0 && subscriptionApiId == 0)
                throw new Exception($"ModuleApiId and SubscriptionApiId are both zero.");

            try
            {
                var desetilizedModel = fileString.JsonDeserialize<DeserilizedRuleMapModel>();

                var notExistTemplate = desetilizedModel.BusinessRules.Select(x => x.BusinessRuleTemplateId).Distinct().
                    Except(context.BusinessRuleTemplates.Select(x => x.Id)).FirstOrDefault();

                if (notExistTemplate != null && notExistTemplate != Guid.Empty)
                    throw new Exception($"Not found in BusinessRuleMapTemplate. {notExistTemplate}");


                foreach (var ruleMap in desetilizedModel.BusinessRuleMaps)
                {
                    var businessRuleInModel = desetilizedModel.BusinessRules.FirstOrDefault(x => x.Id == ruleMap.BusinessRuleId);
                    if (businessRuleInModel == null)
                        throw new Exception($"Not found in BusinessRule. {ruleMap.BusinessRuleId}");

                    var insertRuleId = await InsertBusinessRuleAsync(new BusinessRuleInsertModel
                    {
                        Title = businessRuleInModel.Title,
                        IsActive = false,
                        BusinessRuleTemplateId = businessRuleInModel.BusinessRuleTemplateId,
                        GeneralError = businessRuleInModel.GeneralError,
                        ErrorStatusCode = businessRuleInModel.ErrorStatusCode,
                        SpecialError = businessRuleInModel.SpecialError
                    }, true);

                    var insertRuleMapResult = await InsertBusinessRuleMapAsync(new BusinessRuleMapInsertModel
                    {
                        BusinessRuleId = insertRuleId,
                        Title = ruleMap.Title,
                        IsActive = false,
                        ModuleApiId = moduleApiId != 0 ? moduleApiId : (int?)null,
                        SubscriptionApiId = (moduleApiId == 0 && subscriptionApiId != 0) ? subscriptionApiId : (int?)null,
                        GeneralError = ruleMap.GeneralError,
                        ErrorStatusCode = ruleMap.ErrorStatusCode,
                        SpecialError = ruleMap.SpecialError,
                        IsOriginal = ruleMap.IsOriginal,
                        WebServiceAccess = ruleMap.WebServiceAccess
                    });

                    foreach (var item in desetilizedModel.BusinessRuleItems.Where(x => x.BusinessRuleId == ruleMap.BusinessRuleId))
                    {
                        var insertRuleIdResult = await InsertOrUpdateBusinessRuleItemAsync(new Core.Business.DashboardModels.BusinessRuleItemModel
                        {
                            BusinessRuleId = insertRuleId,
                            BrtPropId = item.BrtPropId,
                            BrtPropOperatorId = item.BrtPropOperatorId,
                            InputPlace = item.InputPlace,
                            InputSelectorString = item.InputSelectorString,
                            SpecificError = item.SpecificError,
                            ErrorStatusCode = item.ErrorStatusCode,
                            ExpectedValue = item.ExpectedValue,
                            DeletePath = item.DeletePath,
                            IsMandetory = item.IsMandetory,
                            IsActive = item.IsActive

                        });
                    }
                    foreach (var item in desetilizedModel.BusinessRuleOutputTypes.Where(x => x.BusinessRuleId == ruleMap.BusinessRuleId))
                    {
                        var insertRuleIdResult = await InsertOrUpdateBusinessRuleOutputAsync(new BusinessRuleOutputModel
                        {
                            BrId = insertRuleId,
                            IsBlackList = item.IsBlackList,
                            Items = item.Items,
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in importing BusinessRuleMaps for ModuleApiId = {moduleApiId} SubscriptionApiId = {subscriptionApiId}");
                throw;
            }

        }

        public async Task UpdateBusinessRuleTemplateAsync(string fileString)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrWhiteSpace(fileString))
                    throw _businessRuleExceptionFactory.InvalidFile();

                var deserializeModel = JsonConvert.DeserializeObject<DeserilizedBrtModel>(fileString);
                if (deserializeModel == null)
                    throw _businessRuleExceptionFactory.InvalidFile();

                var deserializedBrt = deserializeModel.BusinessRuleTemplates?.FirstOrDefault();
                if (deserializedBrt == null)
                    throw _businessRuleExceptionFactory.InvalidFile();

                var originalBrt = await FindBusinessRuleTemplateAsync(deserializedBrt.Id);
                if (originalBrt == null)
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplate), deserializedBrt.Id.ToString());

                var clearableCacheModel = await StageBrtChangesAsync(originalBrt, deserializeModel);

                await context.SaveChangesAsync(PersistHistory: true);
                await transaction.CommitAsync();

                if (clearableCacheModel != null)
                    await ClearBrtCacheAsync(clearableCacheModel);
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "JSON deserialization failed for BRT update");
                throw _businessRuleExceptionFactory.InvalidFile();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update business rule template");
                throw;
            }
        }

        private async Task<ClearCashAfterCommitBrtChangesModel> StageBrtChangesAsync(
           BusinessRuleTemplate originalBrt,
           DeserilizedBrtModel deserializedBrtModel)
        {
            try
            {
                if (originalBrt.RuleType == RuleTemplateType.ServiceOriented)
                {
                    if (await CheckingServiceOrientedBrtUsageAsync(originalBrt.Id))
                        throw new InvalidOperationException(
                            $"Cannot update service oriented BRT {originalBrt.Id} because it's used in ModuleApiServices");

                    await StageRemovingOfBrtDependenciesAsync(originalBrt.Id);
                }

                return await StageCreatingOfBusinessRuleTemplateAsync(originalBrt, deserializedBrtModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to stage BRT changes. BrtId: {BrtId}", originalBrt.Id);
                throw;
            }
        }

        private async Task<bool> CheckingServiceOrientedBrtUsageAsync(Guid brtId)
        {
            return await context.BusinessRules
                .Where(br => br.BusinessRuleTemplateId == brtId)
                .Join(context.BusinessRuleMaps,
                    br => br.Id,
                    rm => rm.BusinessRuleId,
                    (br, rm) => rm)
                .AnyAsync();
        }

        private async Task StageRemovingOfBrtDependenciesAsync(Guid brtId)
        {
            try
            {
                await StageRemovingOfBrtPropsAsync(brtId);
                await StageRemovingOfBusinessRuleAsync(brtId);
                await StageRemovingOfBrtPropTypeMapsAsync(brtId);
                await StageRemovingOfBrtMediatorAsync(brtId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove BRT dependencies. BrtId: {BrtId}", brtId);
                throw;
            }
        }

        private async Task<ClearCashAfterCommitBrtChangesModel> StageCreatingOfBusinessRuleTemplateAsync(
            BusinessRuleTemplate originalBrt,
            DeserilizedBrtModel deserializedBrtModel)
        {
            try
            {
                await StageCreationOfBrtPropTypesAsync(
                deserializedBrtModel.BusinessRuleTemplatePropTypes,
                deserializedBrtModel.BusinessRuleTemplatePropOperators);

                await ApplyBusinessRuleTemplateChangesAsync(
                        originalBrt,
                        deserializedBrtModel.BusinessRuleTemplates.FirstOrDefault());

                await StageCreationOfBrtPropsAsync(
                    originalBrt.Id,
                    deserializedBrtModel.BusinessRuleTemplateProps);

                await StageCreationOfBrtPropTypeMapsAsync(
                    originalBrt.Id,
                    deserializedBrtModel.BusinessRuleTemplatePropTypeMaps);

                var stagedMediatorRegexes = await StageCreationOfBrtMediatorAsync(
                    originalBrt.Id,
                    deserializedBrtModel.Endpoints,
                    deserializedBrtModel.RegexRolls,
                    deserializedBrtModel.Mediators,
                    deserializedBrtModel.MediatorRegexs,
                    deserializedBrtModel.BusinessRuleTemplateMediators);

                return new ClearCashAfterCommitBrtChangesModel(originalBrt.Id, stagedMediatorRegexes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create BRT . BrtId: {BrtId}", originalBrt.Id);
                throw;
            }
        }

        private async Task ClearBrtCacheAsync(ClearCashAfterCommitBrtChangesModel model)
        {
            try
            {
                if (model != null)
                {
                    if (model.MediatorRegexes != null && model.MediatorRegexes.Any())
                        await _mediatorService.RemoveCacheKeyes(model.MediatorRegexes);
                }

                _logger.LogInformation("Cleared cache for BRT {TemplateId}", model.BrtId);
            }
            catch (Exception ex)
            {
                //ToDo : Delete comment after pass code review
                //Add Log but don't throw ex - cache clearance failure shouldn't fail the operation
                _logger.LogWarning(ex, "Failed to clear cache for BRT {TemplateId}", model.BrtId);
            }
        }

        private async Task ApplyBusinessRuleTemplateChangesAsync(BusinessRuleTemplate originalBrt, BusinessRuleTemplateModel brtModel)
        {
            try
            {
                if (await context.BusinessRuleTemplates.AnyAsync(p => p.Title == brtModel.Title && p.Id != originalBrt.Id))
                    throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplate), brtModel.Title);

                originalBrt.Title = brtModel.Title;
                originalBrt.RuleType = (RuleTemplateType)brtModel.RuleType;
                originalBrt.IsActive = brtModel.IsActive;
                originalBrt.WebServiceAccess = brtModel.WebServiceAccess;

                context.BusinessRuleTemplates.Update(originalBrt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Invalid Brt's field datas . BrtId : {brtId}", originalBrt.Id);
                throw;
            }
        }

        public async Task<bool> IsExistImportBrtFromUploadedFile(string fileString)
        {
            if (string.IsNullOrEmpty(fileString))
                throw _businessRuleExceptionFactory.InvalidFile();

            var desetilizedModel = JsonConvert.DeserializeObject<DeserilizedBrtModel>(fileString);
            var businessRuleTemplate = desetilizedModel.BusinessRuleTemplates.FirstOrDefault();

            return await IsExistBusinessRuleTemplateAsync(businessRuleTemplate);
        }

        public async Task<bool> BulkUpdateBusinessRuleTemplateEnabledAsync(IEnumerable<Guid> ids, bool enabled, CancellationToken cancellationToken = default)
        {
            return await _bulkUpdateFieldService.UpdateAsync<BusinessRuleTemplate, Guid, bool>(context, ids, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);
        }

        #endregion

        #region BrtProps
        public async Task<List<BusinessRuleTemplateProp>> GetBrtPropsAsync(Guid brtId)
        {
            _logger.LogInformation($"Starting GetBrtPropsAsync. BrtId={brtId}");
            var result = await context
                .BusinessRuleTemplateProps.Where(x => x.BrtId == brtId)
                .Include(c => c.BusinessRuleTemplatePropType)
                .ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"GetBrtPropsAsync completed. BrtId={brtId}, ResultCount={result.Count}");

            return result;
        }
        public async Task<BusinessRuleTemplateProp> AddBrtPropAsync(Guid brtId, BrtPropModel brtPropModel)
        {
            _logger.LogInformation($"Starting AddBrtPropAsync. BrtId={brtId}, BrtPropModel: {brtPropModel?.ToSafeJson()}");

            var businessRuleTemplateProp = new BusinessRuleTemplateProp();

            try
            {
                if (brtPropModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplateProps.AnyAsync(a => a.BrtId == brtId && a.PropName == brtPropModel.PropName))
                    {
                        _logger.LogWarning($"Duplicate BrtProp detected. BrtId={brtId}, PropName={brtPropModel.PropName}");
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplateProp), brtPropModel.PropName);
                    }
                }
                else
                {
                    var businessRuleTemplateProps = await context.BusinessRuleTemplateProps.Where(a => a.Id == brtPropModel.Id).FirstOrDefaultAsync();
                    if (businessRuleTemplateProps != null)
                    {
                        _logger.LogInformation($"Updating existing BrtProp. businessRuleTemplateProps : {businessRuleTemplateProps.ToSafeJson()}");
                        businessRuleTemplateProps.PropName = brtPropModel.PropName;
                        businessRuleTemplateProps.PropTitle = brtPropModel.PropTitle;

                        await context.SaveChangesAsync(true);
                        _logger.LogInformation($"BrtProp updated successfully. Id={brtPropModel.Id}");

                        return businessRuleTemplateProps;
                    }
                }

                if (!await context.BusinessRuleTemplates.AnyAsync(a => a.Id == brtId))
                {
                    _logger.LogWarning($"BusinessRuleTemplate not found. BrtId={brtId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplate), brtId.ToString());
                }

                if (!await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Id == brtPropModel.PropTypeId))
                {
                    _logger.LogWarning($"BusinessRuleTemplatePropType not found. PropTypeId={brtPropModel.PropTypeId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropType), brtPropModel.PropTypeId.ToString());
                }

                businessRuleTemplateProp.BrtId = brtId;
                businessRuleTemplateProp.PropTypeId = brtPropModel.PropTypeId;
                businessRuleTemplateProp.PropName = brtPropModel.PropName;
                businessRuleTemplateProp.PropTitle = brtPropModel.PropTitle;

                if (brtPropModel.Id != Guid.Empty)
                    businessRuleTemplateProp.Id = brtPropModel.Id;

                context.BusinessRuleTemplateProps.Add(businessRuleTemplateProp);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BrtProp added successfully. businessRuleTemplateProp : {businessRuleTemplateProp.ToSafeJson()}");
                return businessRuleTemplateProp;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning($"EntityException in AddBrtPropAsync. BrtId={brtId}, PropName={brtPropModel?.PropName}, Message={eex.Message}");
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddBrtPropAsync. BrtId={brtId}, PropName={brtPropModel?.PropName}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropModel.PropName, ex.Message], typeof(BusinessRuleTemplateProp), brtPropModel.Id.ToString());
            }
        }
        public async Task<BusinessRuleTemplateProp> UpdateBrtPropAsync(Guid brtId, BrtPropModel _brtProp)
        {
            _logger.LogInformation($"Starting UpdateBrtPropAsync. BrtId={brtId}, BrtProp: {_brtProp?.ToSafeJson()}");

            var brtProp = await context.BusinessRuleTemplateProps
                .FirstOrDefaultAsync(c => c.Id == _brtProp.Id);
            if (brtProp == null)
            {
                _logger.LogWarning($"BrtProp not found for update. Id={_brtProp.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplateProp), _brtProp.Id.ToString());
            }

            if (await context.BusinessRuleTemplateProps.AnyAsync(a => a.PropName == _brtProp.PropName && a.Id != _brtProp.Id &&
                 a.BrtId == brtId))
            {
                _logger.LogWarning($"Duplicate BrtProp detected for update. BrtId={brtId}, PropName={_brtProp.PropName}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplateProp), _brtProp.PropName);
            }

            _logger.LogInformation($"brtProp founded for update operation . brtProp :{brtProp.ToSafeJson()}");

            brtProp.PropName = _brtProp.PropName;
            brtProp.PropTitle = _brtProp.PropTitle;
            brtProp.PropTypeId = _brtProp.PropTypeId;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtProp updated successfully. Id={brtProp.Id}, PropName={brtProp.PropName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating BrtProp. Id={brtProp.Id}, PropName={brtProp.PropName}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtProp.PropName, ex.Message], typeof(BusinessRuleTemplateProp), brtProp.Id.ToString());
            }

            return brtProp;
        }
        public async Task DeleteBrtPropAsync(Guid brtPropId)
        {
            _logger.LogInformation($"Starting DeleteBrtPropAsync. BrtPropId={brtPropId}");

            var brtProp = await context.BusinessRuleTemplateProps
              .FirstOrDefaultAsync(m => m.Id == brtPropId);

            if (brtProp == null)
            {
                _logger.LogWarning($"BrtProp not found for deletion. BrtPropId={brtPropId}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplateProp), brtPropId.ToString());
            }

            _logger.LogInformation($"BrtProp found for deletion. brtProp : {brtProp.ToSafeJson()}");

            context.BusinessRuleTemplateProps.Remove(brtProp);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtProp deleted successfully. Id={brtPropId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting BrtProp. Id={brtPropId}, PropName={brtProp.PropName}");
                throw new InvalidDeleteEntityException("UnableToDelete " + brtProp.PropName, typeof(BusinessRuleTemplateProp), brtPropId.ToString());
            }
        }

        private async Task<bool> ExistBrtPropAsync(BrtPropModel brtPropModel)
        {
            return await context.BusinessRuleTemplateProps.AnyAsync(a => a.Id == brtPropModel.Id);
        }

        private async Task StageCreationOfBrtPropsAsync(Guid brtId,
             List<BrtPropModel> brtProps)
        {
            if (brtProps == null || !brtProps.Any())
                return;

            var existingPropIds = await context.BusinessRuleTemplateProps
                .Where(p => p.BrtId == brtId)
                .Select(p => p.Id)
                .ToListAsync();

            var newBrtProps = new List<BusinessRuleTemplateProp>();

            foreach (var brtProp in brtProps)
            {
                if (brtProp.Id == Guid.Empty || existingPropIds.Contains(brtProp.Id))
                    continue;

                newBrtProps.Add(new BusinessRuleTemplateProp()
                {
                    Id = brtProp.Id,
                    BrtId = brtId,
                    PropTypeId = brtProp.PropTypeId,
                    PropName = brtProp.PropName,
                    PropTitle = brtProp.PropTitle
                });
            }

            if (newBrtProps != null && newBrtProps.Any())
                context.BusinessRuleTemplateProps.AddRange(newBrtProps);
        }

        private async Task StageRemovingOfBrtPropsAsync(Guid brtId)
        {
            var propsWithItems = await context.BusinessRuleTemplateProps
                .Where(p => p.BrtId == brtId)
                .Select(p => new
                {
                    Prop = p,
                    BusinessRuleItems = context.BusinessRuleItems
                        .Where(i => i.BrtPropId == p.Id)
                        .ToList()
                })
                .ToListAsync();

            if (!propsWithItems.Any())
                return;

            var allBusinessRuleItems = propsWithItems
                .SelectMany(x => x.BusinessRuleItems)
                .ToList();

            if (allBusinessRuleItems.Any())
                context.BusinessRuleItems.RemoveRange(allBusinessRuleItems);

            var allProps = propsWithItems.Select(x => x.Prop).ToList();
            context.BusinessRuleTemplateProps.RemoveRange(allProps);
        }

        #endregion

        #region BrtMediators
        public async Task<List<BusinessRuleTemplateMediator>> GetBrtMediatorsAsync(Guid brtId)
        {
            _logger.LogInformation($"Starting GetBrtMediatorsAsync. BrtId={brtId}");
            return await context
                .BusinessRuleTemplateMediators.Where(x => x.BrtId == brtId)
                .Include(c => c.Mediator)
                .ToListAsync();
        }
        public async Task<BusinessRuleTemplateMediator> AddBrtMediatorAsync(Guid brtId, BrtMediatorModel brtMediatorModel)
        {
            _logger.LogInformation($"Starting AddBrtMediatorAsync. BrtId={brtId}, brtMediatorModel : {brtMediatorModel.ToSafeJson()}");

            var businessRuleTemplateMediator = new BusinessRuleTemplateMediator();

            try
            {
                if (brtMediatorModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplateMediators.AnyAsync(a => a.BrtId == brtId && a.MediatorId == brtMediatorModel.MediatorId))
                    {
                        _logger.LogWarning($"Duplicate BrtMediator detected. BrtId={brtId}, MediatorId={brtMediatorModel.MediatorId}");
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplateMediator), "مدیاتور ");
                    }
                }
                else
                {
                    if (await context.BusinessRuleTemplateMediators.AnyAsync(a => a.MediatorId == brtMediatorModel.MediatorId && a.BrtId == brtId))
                    {
                        _logger.LogWarning($"BrtMediator already exists. BrtId={brtId}, MediatorId={brtMediatorModel.MediatorId}. Returning null.");
                        return null;
                    }
                }

                if (!await context.BusinessRuleTemplates.AnyAsync(a => a.Id == brtId))
                {
                    _logger.LogWarning($"BusinessRuleTemplate not found. BrtId={brtId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplate), brtId.ToString());
                }

                if (!await context.Mediators.AnyAsync(a => a.Id == brtMediatorModel.MediatorId))
                {
                    _logger.LogWarning($"Mediator not found. MediatorId={brtMediatorModel.MediatorId}");
                    throw new EntityNotFoundException(typeof(Core.Business.Entities.Mediator), brtMediatorModel.MediatorId.ToString());
                }

                int step = 0;
                var brtSteps = await context.BusinessRuleTemplateMediators.Where(m => m.BrtId == brtId).ToListAsync();
                if (brtSteps.Count > 0)
                    step = brtSteps.Max(x => x.Step) + 1;

                _logger.LogInformation($"Calculated step for new BrtMediator. BrtId={brtId}, Step={step}");

                businessRuleTemplateMediator.BrtId = brtId;
                businessRuleTemplateMediator.MediatorId = brtMediatorModel.MediatorId;
                businessRuleTemplateMediator.Step = step;

                if (brtMediatorModel.Id != Guid.Empty)
                    businessRuleTemplateMediator.Id = businessRuleTemplateMediator.Id;

                context.BusinessRuleTemplateMediators.Add(businessRuleTemplateMediator);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BrtMediator added successfully. Id={businessRuleTemplateMediator.Id}, BrtId={brtId}, MediatorId={brtMediatorModel.MediatorId}, Step={step}");
                //ReIndexAllBrtMediators(brtMediatorModel.BrtId);
                return businessRuleTemplateMediator;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning($"EntityException in AddBrtMediatorAsync. BrtId={brtId}, MediatorId={brtMediatorModel?.MediatorId}, Message={eex.Message}");
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddBrtMediatorAsync. BrtId={brtId}, MediatorId={brtMediatorModel?.MediatorId}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtMediatorModel.Step.ToString(), ex.Message], typeof(BusinessRuleTemplateMediator), brtMediatorModel.Id.ToString());
            }
        }

        private void ReIndexAllBrtMediatorsOnDelete(Guid brtId)
        {
            var brtMediators = context.BusinessRuleTemplateMediators.Where(x => x.BrtId == brtId).OrderBy(x => x.Step).ToList();
            var index = 0;
            foreach (var brtMediator in brtMediators)
            {
                brtMediator.Step = index;
                index++;
            }

            context.SaveChanges();
        }

        public async Task DeleteBrtMediatorAsync(Guid brtMediatorId)
        {
            _logger.LogInformation($"Starting DeleteBrtMediatorAsync. BrtMediatorId={brtMediatorId}");

            var brtMediator = await context.BusinessRuleTemplateMediators
              .FirstOrDefaultAsync(m => m.Id == brtMediatorId);

            if (brtMediator == null)
            {
                _logger.LogWarning($"BrtMediator not found for deletion. BrtMediatorId={brtMediatorId}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplateMediator), brtMediatorId.ToString());
            }

            _logger.LogInformation($"BrtMediator found for deletion. brtMediator : {brtMediator.ToSafeJson()}");

            context.BusinessRuleTemplateMediators.Remove(brtMediator);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtMediator deleted successfully. Id={brtMediatorId}");
                ReIndexAllBrtMediatorsOnDelete(brtMediator.BrtId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting BrtMediator. Id={brtMediatorId}, MediatorId={brtMediator.MediatorId}");
                throw new InvalidDeleteEntityException("UnableToDelete " + brtMediator.MediatorId, typeof(BusinessRuleTemplateMediator), brtMediatorId.ToString());
            }
        }


        public async Task<BusinessRuleTemplateMediator> UpdateBrtMediatorAsync(Guid brtId, BrtMediatorModel _brtMediator)
        {
            _logger.LogInformation($"Starting UpdateBrtMediatorAsync. BrtId={brtId}, _brtMediator : {_brtMediator.ToSafeJson()}");

            var brtMediator = await context.BusinessRuleTemplateMediators
                .FirstOrDefaultAsync(c => c.Id == _brtMediator.Id);
            if (brtMediator == null)
            {
                _logger.LogWarning($"BrtMediator not found for update. Id={_brtMediator.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplateMediator), _brtMediator.Id.ToString());
            }

            if (await context.BusinessRuleTemplateMediators.AnyAsync(a => a.MediatorId == _brtMediator.MediatorId && a.Id != _brtMediator.Id &&
                 a.BrtId == brtId))
            {
                _logger.LogWarning($"Duplicate BrtMediator detected for update. BrtId={brtId}, MediatorId={_brtMediator.MediatorId}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplateMediator), "مدیاتور");
            }

            _logger.LogInformation($"brtMediator founded for update : {brtMediator.ToSafeJson()}");

            brtMediator.MediatorId = _brtMediator.MediatorId;
            brtMediator.Step = _brtMediator.Step;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtMediator updated successfully. Id={brtMediator.Id}, MediatorId={brtMediator.MediatorId}, Step={brtMediator.Step}");
                ReIndexAllBrtMediatorsOnUpdate(brtId, _brtMediator.Id, _brtMediator.Step);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating BrtMediator. Id={brtMediator.Id}, MediatorId={brtMediator.MediatorId}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtMediator.MediatorId.ToString(), ex.Message], typeof(BusinessRuleTemplateMediator), brtMediator.Id.ToString());
            }
            return brtMediator;
        }

        private async Task<List<MediatorRegex>> StageCreationOfBrtMediatorAsync(Guid brtId,
            List<RequestEndPoint> requestEndPointModels,
            List<RegexRoll> regexRollModels,
            List<MediatorCreateModel> mediatorCreateModels,
            List<MediatorRegexCreateModel> mediatorRegexs,
            List<BrtMediatorModel> brtMediatorModels,
            CancellationToken cancellationToken = default)
        {
            List<Core.Business.Entities.Mediator> mediators = new List<Core.Business.Entities.Mediator>();
            List<MediatorRegex> stagedMediatorRegexes = new List<MediatorRegex>();
            int step = 0;

            // Bulk stage endpoints
            var endPoints = requestEndPointModels != null
                ? await _endpointService.StageCreationOfEndpointsAsync(requestEndPointModels, true)
                : new List<RequestEndPoint>();

            // Bulk stage regex rolls
            var regexRolls = regexRollModels != null
                ? await _regexRollService.StageCreationOfRegexRollsAsync(regexRollModels)
                : new List<RegexRoll>();

            if (mediatorCreateModels != null && mediatorCreateModels.Any())
            {
                foreach (var mediator in mediatorCreateModels)
                {
                    var mediatorResult = await _mediatorService.StageCreatingMediatorOperationAsync(mediator,
                            endPoints.FirstOrDefault(p => p.Id == mediator.EndpointAddressId));

                    if (mediatorResult == null)
                        continue;

                    if (mediatorResult.Id != Guid.Empty && mediatorRegexs != null && mediatorRegexs.Any(p => p.MediatorId == mediatorResult.Id))
                    {
                        foreach (var mediatorRegex in mediatorRegexs.Where(p => p.MediatorId == mediatorResult.Id))
                        {
                            var mediatorRegexResult = await _mediatorService.StageMediatorRegexChangesAsync(mediatorRegex,
                                            mediatorResult,
                                            regexRolls.FirstOrDefault(p => p.Id == mediatorRegex.RegexRollId),
                                            true);

                            if (mediatorRegexResult != null)
                                stagedMediatorRegexes.Add(mediatorRegexResult);
                        }
                    }

                    mediators.Add(mediatorResult);
                }
            }

            var existBrtMediators = await context.BusinessRuleTemplateMediators
                .Where(p => p.BrtId == brtId)
                .Select(p => p.Id)
                .ToListAsync();

            if (brtMediatorModels != null && brtMediatorModels.Any())
            {
                foreach (var brtMediatorModel in brtMediatorModels)
                {
                    if (brtMediatorModel.Id != Guid.Empty && !existBrtMediators.Contains(brtMediatorModel.Id))
                    {
                        await StageCreatingOfBrtMediatorAsync(brtId,
                            step,
                            brtMediatorModel,
                            mediators);

                        step++;
                    }
                }
            }

            return stagedMediatorRegexes;
        }

        private async Task StageCreatingOfBrtMediatorAsync(Guid brtId,
            int step,
            BrtMediatorModel brtMediatorModel,
            List<Core.Business.Entities.Mediator> mediators)
        {
            if (await IsExistBrtMediatorAsync(brtId, brtMediatorModel.Id))
                return;

            if (!mediators.Any(p => p.Id == brtMediatorModel.MediatorId))
                throw new EntityNotFoundException(typeof(Core.Business.Entities.Mediator), brtMediatorModel.MediatorId.ToString());

            var brtMediator = new BusinessRuleTemplateMediator()
            {
                BrtId = brtId,
                MediatorId = brtMediatorModel.MediatorId,
                Step = step
            };

            if (brtMediatorModel.Id != Guid.Empty)
                brtMediator.Id = brtMediatorModel.Id;

            context.BusinessRuleTemplateMediators.Add(brtMediator);
        }

        public async Task<bool> IsExistBrtMediatorAsync(Guid brtId, Guid brtMediatorId)
        {
            return await context.BusinessRuleTemplateMediators.AnyAsync(p => p.BrtId == brtId && p.Id == brtMediatorId);
        }

        private async Task StageRemovingOfBrtMediatorAsync(Guid brtId)
        {
            if (!await IsExistBrtMediatorByBrtIdAsync(brtId))
                return;

            var brtMediators = await GetAllBrtMediatorsByBrtIdAsync(brtId);
            context.BusinessRuleTemplateMediators.RemoveRange(brtMediators);
        }

        public async Task<List<BusinessRuleTemplateMediator>> GetAllBrtMediatorsByBrtIdAsync(Guid brtId)
        {
            return await context.BusinessRuleTemplateMediators.Where(p => p.BrtId == brtId).ToListAsync();
        }

        public async Task<bool> IsExistBrtMediatorByBrtIdAsync(Guid brtId)
        {
            return await context.BusinessRuleTemplateMediators.AnyAsync(p => p.BrtId == brtId);
        }


        #region ReIndexAllBrtMediatorsOnUpdate helper Methods
        private async Task ReIndexAllBrtMediatorsOnUpdate(Guid brtId, Guid id, int newStep)
        {
            var brtMediators = await FetchAllBrtMediatorsBasedOnBrtId(brtId);
            newStep = EditNewStepIfItIsGreaterOrEqualToBrtCount(brtMediators.Count, newStep);
            var remainingItems = RemoveUpdatedBrtMediatorFromList(brtMediators, id);
            ReorderRemainingList(remainingItems);
            (var beoreItems, var aferItems) = SplitReorderedListToItemsBeforNewStepAndItemsAfterIt(remainingItems, newStep);
            SetUpdatedRecordWithNewStep(brtMediators, id, newStep);
            ReorderItemsInAfterListBasedOnNewStep(aferItems, newStep);
            context.SaveChanges();
        }

        private async Task<List<BusinessRuleTemplateMediator>> FetchAllBrtMediatorsBasedOnBrtId(Guid brtId)
        {
            return await context.BusinessRuleTemplateMediators.Where(x => x.BrtId == brtId).OrderBy(x => x.Step).ToListAsync();
        }

        private int EditNewStepIfItIsGreaterOrEqualToBrtCount(int brtMediatorsCount, int newStep)
        {
            if (newStep >= brtMediatorsCount)
                return brtMediatorsCount - 1;

            return newStep;
        }

        private List<BusinessRuleTemplateMediator> RemoveUpdatedBrtMediatorFromList(List<BusinessRuleTemplateMediator> brtMediators, Guid id)
        {
            return brtMediators.Except(brtMediators.Where(a => a.Id == id)).ToList();
        }

        private void ReorderRemainingList(List<BusinessRuleTemplateMediator> remainingItems)
        {
            var index = 0;
            foreach (var brtMediator in remainingItems)
            {
                brtMediator.Step = index;
                index++;
            }
        }

        private (List<BusinessRuleTemplateMediator>, List<BusinessRuleTemplateMediator>) SplitReorderedListToItemsBeforNewStepAndItemsAfterIt(List<BusinessRuleTemplateMediator> brtMediators, int newStep)
        {
            var aferIems = brtMediators.Where(a => a.Step >= newStep).ToList();

            var beforeItems = brtMediators.Except(aferIems).ToList();

            return (beforeItems, aferIems);
        }

        private void SetUpdatedRecordWithNewStep(List<BusinessRuleTemplateMediator> brtMediators, Guid id, int newStep)
        {
            var editedBrt = brtMediators.Where(a => a.Id == id).First();
            editedBrt.Step = newStep;
        }

        private void ReorderItemsInAfterListBasedOnNewStep(List<BusinessRuleTemplateMediator> aferItems, int newStep)
        {
            var index = newStep + 1;
            foreach (var brtMediator in aferItems)
            {
                brtMediator.Step = index;
                index++;
            }
        }

        #endregion

        private async Task<bool> ExistBrtMediatorAsync(BrtMediatorModel brtMediatorModel)
        {
            return await context.BusinessRuleTemplateMediators.AnyAsync(a => a.Id == brtMediatorModel.Id);
        }


        #endregion

        #region BrtPropTypes
        public async Task<List<BusinessRuleTemplatePropType>> GetBrtPropTypesAsync()
        {
            _logger.LogInformation($"Starting GetBrtPropTypesAsync. Retrieving all BrtPropTypes.");
            return await context
                .BusinessRuleTemplatePropTypes
                .ToListAsync();
        }
        public async Task<BusinessRuleTemplatePropType> AddBrtPropTypeAsync(BrtPropTypeModel brtPropTypeModel)
        {
            _logger.LogInformation($"Starting AddBrtPropTypeAsync. BrtPropTypeModel: {brtPropTypeModel?.ToSafeJson()}");

            var brtPropType = new BusinessRuleTemplatePropType();
            try
            {
                if (brtPropTypeModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Name == brtPropTypeModel.Name))
                    {
                        _logger.LogWarning($"Duplicate BrtPropType detected. Name={brtPropTypeModel.Name}");
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropType), brtPropTypeModel.Name);
                    }
                }
                else
                {
                    var brtPropTypes = await context.BusinessRuleTemplatePropTypes.Where(a => a.Id == brtPropTypeModel.Id).FirstOrDefaultAsync();
                    if (brtPropTypes != null)
                    {
                        _logger.LogInformation($"Updating existing BrtPropType. brtPropTypeModel : {brtPropTypeModel.ToSafeJson()}");
                        brtPropTypes.Name = brtPropTypeModel.Name;
                        brtPropTypes.Title = brtPropTypeModel.Title;
                        await context.SaveChangesAsync(true);

                        await RemoveBrtPropTypeCacheKeyes(brtPropTypes);
                        _logger.LogInformation($"BrtPropType updated and cache cleared. Id={brtPropTypeModel.Id}");
                        return brtPropTypes;
                    }
                }

                brtPropType.Name = brtPropTypeModel.Name;
                brtPropType.Title = brtPropTypeModel.Title;
                if (brtPropTypeModel.Id != Guid.Empty)
                    brtPropType.Id = brtPropTypeModel.Id;

                context.BusinessRuleTemplatePropTypes.Add(brtPropType);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BrtPropType added successfully. Id={brtPropType.Id}, Name={brtPropType.Name}");
                return brtPropType;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning($"EntityException in AddBrtPropTypeAsync. Name={brtPropTypeModel?.Name}, Message={eex.Message}");
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddBrtPropTypeAsync. Name={brtPropTypeModel?.Name}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropTypeModel.Name, ex.Message], typeof(BusinessRuleTemplatePropType), brtPropTypeModel.Id.ToString());
            }
        }
        public async Task<BusinessRuleTemplatePropType> UpdateBrtPropTypeAsync(BrtPropTypeModel brtPropTypeModel)
        {
            _logger.LogInformation($"Starting UpdateBrtPropTypeAsync. BrtPropTypeModel: {brtPropTypeModel?.ToSafeJson()}");

            var brtPropType = await context.BusinessRuleTemplatePropTypes
                .FirstOrDefaultAsync(c => c.Id == brtPropTypeModel.Id);
            if (brtPropType == null)
            {
                _logger.LogWarning($"BrtPropType not found for update. Id={brtPropTypeModel.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropType), brtPropTypeModel.Id.ToString());
            }

            if (await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Name == brtPropTypeModel.Name && a.Id != brtPropTypeModel.Id))
            {
                _logger.LogWarning($"Duplicate BrtPropType detected for update. Name={brtPropTypeModel.Name}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropType), brtPropTypeModel.Name);
            }

            _logger.LogInformation($"brtPropType found for update operation . brtPropType : {brtPropType.ToSafeJson()}");

            brtPropType.Name = brtPropTypeModel.Name;
            brtPropType.Title = brtPropTypeModel.Title;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropType updated successfully. Id={brtPropType.Id}, Name={brtPropType.Name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating BrtPropType. Id={brtPropType.Id}, Name={brtPropType.Name}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropType.Name, ex.Message], typeof(BusinessRuleTemplatePropType), brtPropType.Id.ToString());
            }

            //await RemoveBrtPropTypeCacheKeyes(brtPropType);

            return brtPropType;
        }
        public async Task DeleteBrtPropTypeAsync(Guid brtPropTypeId)
        {
            _logger.LogInformation($"Starting DeleteBrtPropTypeAsync. BrtPropTypeId={brtPropTypeId}");

            var brtPropType = await context.BusinessRuleTemplatePropTypes
              .FirstOrDefaultAsync(m => m.Id == brtPropTypeId);

            if (brtPropType == null)
            {
                _logger.LogWarning($"BrtPropType not found for deletion. BrtPropTypeId={brtPropTypeId}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropType), brtPropTypeId.ToString());
            }

            _logger.LogInformation($"BrtPropType found for deletion. brtPropType : {brtPropType.ToSafeJson()}");

            //await RemoveBrtPropTypeCacheKeyes(brtPropType);
            context.BusinessRuleTemplatePropTypes.Remove(brtPropType);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropType deleted successfully. Id={brtPropTypeId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting BrtPropType. Id={brtPropTypeId}, Name={brtPropType.Name}");
                throw new InvalidDeleteEntityException("UnableToDelete " + brtPropType.Name, typeof(BusinessRuleTemplatePropType), brtPropTypeId.ToString());
            }
        }
        private async Task RemoveBrtPropTypeCacheKeyes(BusinessRuleTemplatePropType businessRuleTemplatePropType)
        {
            //await cacheService.RemoveBrtPropTypeAsync(businessRuleTemplatePropType.Id);
        }
        public async Task<bool> ExistBrtPropTypesAsync(BrtPropTypeModel brtPropTypeModel)
        {
            return await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Id == brtPropTypeModel.Id);
        }
        public async Task<bool> IsExistBrtPropTypeAsync(Guid brtPropTypeId)
        {
            return await context.BusinessRuleTemplatePropTypes.AnyAsync(p => p.Id == brtPropTypeId);
        }

        private async Task StageCreationOfBrtPropTypesAsync(
            List<BrtPropTypeModel> brtPropTypes,
            List<BrtPropOperatorModel> brtPropOperators)
        {
            if (brtPropTypes == null || !brtPropTypes.Any())
                return;

            var newBrtPropTypes = new List<BusinessRuleTemplatePropType>();

            foreach (BrtPropTypeModel brtPropType in brtPropTypes)
            {
                if (brtPropType.Id != Guid.Empty && !await IsExistBrtPropTypeAsync(brtPropType.Id))
                    newBrtPropTypes.Add(new BusinessRuleTemplatePropType()
                    {
                        Id = brtPropType.Id,
                        Name = brtPropType.Name,
                        Title = brtPropType.Title,
                    });

                var inCommingBrtPropOperator = brtPropOperators.Where(p => p.PropTypeId == brtPropType.Id).ToList();
                await StageCreationOfBrtPropOperatorAsync(brtPropType.Id, inCommingBrtPropOperator);
            }

            if (newBrtPropTypes != null && newBrtPropTypes.Any())
                context.BusinessRuleTemplatePropTypes.AddRange(newBrtPropTypes);
        }
        #endregion

        #region BrtPropTypeMaps
        public async Task<List<BusinessRuleTemplatePropTypeMap>> GetBrtPropTypeMapsAsync(Guid brtId)
        {
            _logger.LogInformation($"Starting GetBrtPropTypeMapsAsync. BrtId={brtId}");
            return await context
                .BusinessRuleTemplatePropTypeMaps
                .Where(x => x.BrtId == brtId)
                .Include(c => c.BusinessRuleTemplatePropType)
                .ToListAsync();
        }
        public async Task<BusinessRuleTemplatePropTypeMap> AddBrtPropTypeMapAsync(Guid brtId, BrtPropTypeMapModel brtPropTypeMapModel)
        {
            _logger.LogInformation($"Starting AddBrtPropTypeMapAsync. BrtId={brtId}, BrtPropTypeMapModel: {brtPropTypeMapModel?.ToSafeJson()}");

            var brtPropTypeMap = new BusinessRuleTemplatePropTypeMap();
            try
            {
                if (brtPropTypeMapModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplatePropTypeMaps.AnyAsync(a => a.BrtId == brtId && a.BrtptId == brtPropTypeMapModel.PropTypeId))
                    {
                        _logger.LogWarning($"Duplicate BrtPropTypeMap detected. BrtId={brtId}, PropTypeId={brtPropTypeMapModel.PropTypeId}");
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropTypeMap), "نوع ");
                    }
                }
                else
                {
                    var brtPropTypeMaps = await context.BusinessRuleTemplatePropTypeMaps.Where(a => a.Id == brtPropTypeMapModel.Id).FirstOrDefaultAsync();
                    if (brtPropTypeMaps != null)
                    {
                        _logger.LogInformation($"Updating existing BrtPropTypeMap. brtPropTypeMaps : {brtPropTypeMaps.ToSafeJson()}");
                        brtPropTypeMaps.BrtptId = brtPropTypeMapModel.PropTypeId;
                        await context.SaveChangesAsync(true);

                        _logger.LogInformation($"BrtPropTypeMap updated successfully. Id={brtPropTypeMapModel.Id}");
                        //await RemoveBrtPropTypeMapCacheKeyes(brtPropTypeMaps);
                        return brtPropTypeMaps;
                    }
                }

                if (!await context.BusinessRuleTemplates.AnyAsync(a => a.Id == brtId))
                {
                    _logger.LogWarning($"BusinessRuleTemplate not found. BrtId={brtId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplate), brtId.ToString());
                }

                if (!await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Id == brtPropTypeMapModel.PropTypeId))
                {
                    _logger.LogWarning($"BusinessRuleTemplatePropType not found. PropTypeId={brtPropTypeMapModel.PropTypeId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropType), brtPropTypeMapModel.PropTypeId.ToString());
                }

                brtPropTypeMap.BrtId = brtId;
                brtPropTypeMap.BrtptId = brtPropTypeMapModel.PropTypeId;
                if (brtPropTypeMapModel.Id != Guid.Empty)
                    brtPropTypeMap.Id = brtPropTypeMapModel.Id;

                context.BusinessRuleTemplatePropTypeMaps.Add(brtPropTypeMap);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BrtPropTypeMap added successfully. Id={brtPropTypeMap.Id}, BrtId={brtId}, PropTypeId={brtPropTypeMapModel.PropTypeId}");
                return brtPropTypeMap;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning($"EntityException in AddBrtPropTypeMapAsync. BrtId={brtId}, PropTypeId={brtPropTypeMapModel?.PropTypeId}, Message={eex.Message}");
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddBrtPropTypeMapAsync. BrtId={brtId}, PropTypeId={brtPropTypeMapModel?.PropTypeId}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropTypeMapModel.PropTypeId, ex.Message], typeof(BusinessRuleTemplatePropTypeMap), brtPropTypeMapModel.Id.ToString());
            }
        }
        public async Task<BusinessRuleTemplatePropTypeMap> UpdateBrtPropTypeMapAsync(Guid brtId, BrtPropTypeMapModel brtPropTypeMapModel)
        {
            _logger.LogInformation($"Starting UpdateBrtPropTypeMapAsync. BrtId={brtId}, BrtPropTypeMapModel: {brtPropTypeMapModel?.ToSafeJson()}");

            var brtPropTypeMap = await context.BusinessRuleTemplatePropTypeMaps
                .FirstOrDefaultAsync(c => c.Id == brtPropTypeMapModel.Id);
            if (brtPropTypeMap == null)
            {
                _logger.LogWarning($"BrtPropTypeMap not found for update. Id={brtPropTypeMapModel.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropTypeMap), brtPropTypeMapModel.Id.ToString());
            }


            if (await context.BusinessRuleTemplatePropTypeMaps.AnyAsync(a => a.BrtptId == brtPropTypeMapModel.PropTypeId && a.Id != brtPropTypeMapModel.Id &&
                 a.BrtId == brtId))
            {
                _logger.LogWarning($"Duplicate BrtPropTypeMap detected for update. BrtId={brtId}, PropTypeId={brtPropTypeMapModel.PropTypeId}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropTypeMap), "نوع");
            }

            _logger.LogInformation($"brtPropTypeMap found for update operation . brtPropTypeMap : {brtPropTypeMap.ToSafeJson()}");

            brtPropTypeMap.BrtptId = brtPropTypeMapModel.PropTypeId;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropTypeMap updated successfully. Id={brtPropTypeMap.Id}, PropTypeId={brtPropTypeMap.BrtptId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating BrtPropTypeMap. Id={brtPropTypeMap.Id}, PropTypeId={brtPropTypeMap.BrtptId}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropTypeMap.BrtptId, ex.Message], typeof(BusinessRuleTemplatePropTypeMap), brtPropTypeMap.Id.ToString());
            }

            //await RemoveBrtPropTypeMapCacheKeyes(brtPropTypeMap);

            return brtPropTypeMap;
        }
        public async Task DeleteBrtPropTypeMapAsync(Guid brtPropTypeMapId)
        {
            _logger.LogInformation($"Starting DeleteBrtPropTypeMapAsync. BrtPropTypeMapId={brtPropTypeMapId}");

            var brtPropTypeMap = await context.BusinessRuleTemplatePropTypeMaps
              .FirstOrDefaultAsync(m => m.Id == brtPropTypeMapId);

            if (brtPropTypeMap == null)
            {
                _logger.LogWarning($"BrtPropTypeMap not found for deletion. BrtPropTypeMapId={brtPropTypeMapId}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropTypeMap), brtPropTypeMapId.ToString());
            }

            _logger.LogInformation($"BrtPropTypeMap found for deletion. brtPropTypeMap : {brtPropTypeMap.ToSafeJson()}");

            //await RemoveBrtPropTypeMapCacheKeyes(brtPropTypeMap);
            context.BusinessRuleTemplatePropTypeMaps.Remove(brtPropTypeMap);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropTypeMap deleted successfully. Id={brtPropTypeMapId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting BrtPropTypeMap. Id={brtPropTypeMapId}");
                throw new InvalidDeleteEntityException("UnableToDelete " + brtPropTypeMap.BusinessRuleTemplatePropType.Name, typeof(BusinessRuleTemplatePropTypeMap), brtPropTypeMap.BusinessRuleTemplatePropType.Name);
            }
        }
        private async Task RemoveBrtPropTypeMapCacheKeyes(BusinessRuleTemplatePropTypeMap businessRuleTemplatePropTypeMap)
        {
            //await cacheService.RemoveBrtPropTypeMapAsync(businessRuleTemplatePropTypeMap.Id);
        }
        public async Task<bool> ExistBrtPropTypeMapAsync(BrtPropTypeMapModel brtPropTypeMapModel)
        {
            return await context.BusinessRuleTemplatePropTypeMaps.AnyAsync(a => a.Id == brtPropTypeMapModel.Id);
        }

        private async Task StageCreationOfBrtPropTypeMapsAsync(Guid brtId,
            List<BrtPropTypeMapModel> brtPropTypeMaps)
        {
            if (brtPropTypeMaps == null || !brtPropTypeMaps.Any())
                return;

            var existingPropTypeMapIds = await context.BusinessRuleTemplatePropTypeMaps
                .Where(m => m.BrtId == brtId && brtPropTypeMaps.Select(x => x.Id).Contains(m.Id))
                .Select(m => m.Id)
                .ToListAsync();

            var newBrtPropTypeMaps = brtPropTypeMaps
                .Where(map => map.Id != Guid.Empty && !existingPropTypeMapIds.Contains(map.Id))
                .Select(map => new BusinessRuleTemplatePropTypeMap()
                {
                    Id = map.Id,
                    BrtId = brtId,
                    BrtptId = map.PropTypeId
                })
                .ToList();

            if (newBrtPropTypeMaps != null && newBrtPropTypeMaps.Any())
                context.BusinessRuleTemplatePropTypeMaps.AddRange(newBrtPropTypeMaps);
        }

        private async Task StageRemovingOfBrtPropTypeMapsAsync(Guid brtId)
        {
            var brtPtopTypeMaps = await GetAllBrtPropTypeMapsByBrtIdAsync(brtId);

            if (brtPtopTypeMaps != null && brtPtopTypeMaps.Any())
                context.BusinessRuleTemplatePropTypeMaps.RemoveRange(brtPtopTypeMaps);
        }

        public async Task<List<BusinessRuleTemplatePropTypeMap>> GetAllBrtPropTypeMapsByBrtIdAsync(Guid brtId)
        {
            return await context.BusinessRuleTemplatePropTypeMaps.Where(p => p.BrtId == brtId).ToListAsync();
        }

        #endregion

        #region BrtPropOperators
        public Task<List<BusinessRuleTemplatePropOperator>> GetBrtPropOperatorsAsync()
        {
            _logger.LogInformation($"Starting GetBrtPropOperatorsAsync. Retrieving all BrtPropOperators.");
            return context
                .BusinessRuleTemplatePropOperators
                .Include(c => c.BusinessRuleTemplatePropType)
                .ToListAsync();
        }
        public async Task<BusinessRuleTemplatePropOperator> AddBrtPropOperatorAsync(BrtPropOperatorModel brtPropOperatorModel)
        {
            _logger.LogInformation($"Starting AddBrtPropOperatorAsync. BrtPropOperatorModel . brtPropOperatorModel : {brtPropOperatorModel?.ToSafeJson()}");

            var brtPropOperator = new BusinessRuleTemplatePropOperator();
            try
            {
                if (brtPropOperatorModel.Id == Guid.Empty)
                {
                    if (await context.BusinessRuleTemplatePropOperators.AnyAsync(a => a.PropTypeId == brtPropOperatorModel.PropTypeId && a.Name == brtPropOperatorModel.Name))
                    {
                        _logger.LogWarning($"Duplicate BrtPropOperator detected. PropTypeId={brtPropOperatorModel.PropTypeId}, Name={brtPropOperatorModel.Name}");
                        throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropOperator), brtPropOperatorModel.Name);
                    }
                }
                else
                {
                    var brtPropOperators = await context.BusinessRuleTemplatePropOperators.Where(a => a.Id == brtPropOperatorModel.Id).FirstOrDefaultAsync();
                    if (brtPropOperators != null)
                    {
                        _logger.LogInformation($"Updating existing BrtPropOperator. brtPropOperatorModel : {brtPropOperatorModel.ToSafeJson()}");
                        brtPropOperators.Name = brtPropOperatorModel.Name;
                        brtPropOperators.Title = brtPropOperatorModel.Title;
                        brtPropOperators.InputType = brtPropOperatorModel.InputType;

                        await context.SaveChangesAsync(true);

                        _logger.LogInformation($"BrtPropOperator updated successfully. Id={brtPropOperatorModel.Id}");
                        //await RemoveBrtPropOperatorCacheKeyes(brtPropOperators);
                        return brtPropOperators;
                    }
                }

                if (!await context.BusinessRuleTemplatePropTypes.AnyAsync(a => a.Id == brtPropOperatorModel.PropTypeId))
                {
                    _logger.LogWarning($"BusinessRuleTemplatePropType not found. PropTypeId={brtPropOperatorModel.PropTypeId}");
                    throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropType), brtPropOperatorModel.PropTypeId.ToString());
                }

                brtPropOperator.PropTypeId = brtPropOperatorModel.PropTypeId;
                brtPropOperator.Name = brtPropOperatorModel.Name;
                brtPropOperator.Title = brtPropOperatorModel.Title;
                brtPropOperator.InputType = brtPropOperatorModel.InputType;
                if (brtPropOperatorModel.Id != Guid.Empty)
                    brtPropOperator.Id = brtPropOperatorModel.Id;

                context.BusinessRuleTemplatePropOperators.Add(brtPropOperator);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BrtPropOperator added successfully. Id={brtPropOperator.Id}, Name={brtPropOperator.Name}");
                return brtPropOperator;
            }
            catch (Exceptions.EntityException eex)
            {
                _logger.LogWarning($"EntityException in AddBrtPropOperatorAsync. Name={brtPropOperatorModel?.Name}, Message={eex.Message}");
                throw eex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in AddBrtPropOperatorAsync. Name={brtPropOperatorModel?.Name}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropOperatorModel.Name, ex.Message], typeof(BusinessRuleTemplatePropOperator), brtPropOperatorModel.Id.ToString());
            }
        }
        public async Task<BusinessRuleTemplatePropOperator> UpdateBrtPropOperatorAsync(BrtPropOperatorModel brtPropOperatorModel)
        {
            _logger.LogInformation($"Starting UpdateBrtPropOperatorAsync. BrtPropOperatorModel. brtPropOperatorModel : {brtPropOperatorModel?.ToSafeJson()}");

            var brtPropOperator = await context.BusinessRuleTemplatePropOperators
                .FirstOrDefaultAsync(c => c.Id == brtPropOperatorModel.Id);
            if (brtPropOperator == null)
            {
                _logger.LogWarning($"BrtPropOperator not found for update. Id={brtPropOperatorModel.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropOperator), brtPropOperatorModel.Id.ToString());
            }

            if (await context.BusinessRuleTemplatePropOperators.AnyAsync(a => a.Name == brtPropOperatorModel.Name && a.PropTypeId == brtPropOperatorModel.PropTypeId && a.InputType == brtPropOperatorModel.InputType && a.Id != brtPropOperatorModel.Id))
            {
                _logger.LogWarning($"Duplicate BrtPropOperator detected for update. Name={brtPropOperatorModel.Name}, PropTypeId={brtPropOperatorModel.PropTypeId}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleTemplatePropOperator), brtPropOperatorModel.Name);
            }

            _logger.LogInformation($"brtPropOperator found for update operation . brtPropOperator : {brtPropOperator.ToSafeJson()}");

            brtPropOperator.Name = brtPropOperatorModel.Name;
            brtPropOperator.Title = brtPropOperatorModel.Title;
            brtPropOperator.InputType = brtPropOperatorModel.InputType;
            brtPropOperator.PropTypeId = brtPropOperatorModel.PropTypeId;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropOperator updated successfully. Id={brtPropOperator.Id}, Name={brtPropOperator.Name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating BrtPropOperator. Id={brtPropOperator.Id}, Name={brtPropOperator.Name}");
                throw new EntityException("InsertOrUpdateError", _stringLocalizer["InsertOrUpdateError", "‌", brtPropOperator.Name, ex.Message], typeof(BusinessRuleTemplatePropOperator), brtPropOperator.Id.ToString());
            }

            //await RemoveBrtPropOperatorCacheKeyes(brtPropOperator);

            return brtPropOperator;
        }
        public async Task DeleteBrtPropOperatorAsync(Guid brtPropOperatorId)
        {
            _logger.LogInformation($"Starting DeleteBrtPropOperatorAsync. BrtPropOperatorId={brtPropOperatorId}");

            var brtPropOperator = await context.BusinessRuleTemplatePropOperators
              .FirstOrDefaultAsync(m => m.Id == brtPropOperatorId);

            if (brtPropOperator == null)
            {
                _logger.LogWarning($"BrtPropOperator not found for deletion. BrtPropOperatorId={brtPropOperatorId}");
                throw new EntityNotFoundException(typeof(BusinessRuleTemplatePropOperator), brtPropOperatorId.ToString());
            }

            _logger.LogInformation($"BrtPropOperator found for deletion. brtPropOperator : {brtPropOperator.ToSafeJson()}");

            //await RemoveBrtPropOperatorCacheKeyes(brtPropOperator);
            context.BusinessRuleTemplatePropOperators.Remove(brtPropOperator);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"BrtPropOperator deleted successfully. Id={brtPropOperatorId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting BrtPropOperator. Id={brtPropOperatorId}, Name={brtPropOperator.Name}");
                throw new InvalidDeleteEntityException("UnableToDelete " + brtPropOperator.Name, typeof(BusinessRuleTemplatePropOperator), brtPropOperatorId.ToString());
            }
        }
        //private async Task RemoveBrtPropOperatorCacheKeyes(BusinessRuleTemplatePropOperator businessRuleTemplatePropOperator)
        //{
        //    await cacheService.RemoveBrtPropOperatorAsync(businessRuleTemplatePropOperator.Id);
        //}
        public async Task<bool> ExistBrtPropOperatorAsync(BrtPropOperatorModel brtPropOperatorModel)
        {
            return await context.BusinessRuleTemplatePropOperators.AnyAsync(a => a.Id == brtPropOperatorModel.Id);
        }

        private async Task StageCreationOfBrtPropOperatorAsync(
            Guid brtPropTypeId,
            List<BrtPropOperatorModel> brtPropOperators)
        {
            if (brtPropOperators == null || !brtPropOperators.Any())
                return;

            var newBrtPropOperators = new List<BusinessRuleTemplatePropOperator>();
            var existingRecords = await context.BusinessRuleTemplatePropOperators
                .Where(p => p.PropTypeId == brtPropTypeId)
                .ToListAsync();

            foreach (BrtPropOperatorModel brtPropOperatorModel in brtPropOperators)
            {
                if (brtPropOperatorModel.Id != Guid.Empty && !existingRecords.Any(p => p.Id == brtPropOperatorModel.Id))
                    newBrtPropOperators.Add(new BusinessRuleTemplatePropOperator()
                    {
                        Id = brtPropOperatorModel.Id,
                        Name = brtPropOperatorModel.Name,
                        Title = brtPropOperatorModel.Title,
                        PropTypeId = brtPropOperatorModel.PropTypeId,
                        InputType = brtPropOperatorModel.InputType
                    });
            }

            if (newBrtPropOperators != null && newBrtPropOperators.Any())
                context.BusinessRuleTemplatePropOperators.AddRange(newBrtPropOperators);
        }

        #endregion

        #region BusinessRule

        public async Task<BusinessRule> GetBusinessRuleIncludeMapAndTemplateByIdAsync(Guid businessRuleId)
        {
            _logger.LogInformation("Starting GetBusinessRuleIncludeMapAndTemplateByIdAsync: businessRuleId: {BusinessRuleId}", businessRuleId);

            var dbModel = await context.BusinessRules
                .Include(i => i.BusinessRuleMaps)
                .Include(i => i.BusinessRuleTemplate)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == businessRuleId);

            if (dbModel == null)
            {
                _logger.LogWarning("BusinessRule not found: businessRuleId: {BusinessRuleId}", businessRuleId);
                throw new EntityNotFoundException(typeof(BusinessRule), businessRuleId.ToString());
            }

            _logger.LogInformation("BusinessRule found . BusinessRule : {BusinessRule} " , dbModel.ToSafeJson());
            return dbModel;
        }

        public Task<List<BusinessRule>> GetBusinessRuleAsync(int moduleApiId, int subscriptionApiId, Guid? businessRuleId)
        {
            _logger.LogInformation("Starting GetBusinessRuleAsync: moduleApiId: {ModuleApiId}, subscriptionApiId: {SubscriptionApiId}, businessRuleId: {BusinessRuleId}",
                moduleApiId, subscriptionApiId, businessRuleId);

            var query = context.BusinessRules
                .Include(i => i.BusinessRuleMaps)
                .Include(i => i.BusinessRuleTemplate)
                .AsQueryable();

            if (moduleApiId != 0)
                query = query.Where(w => w.BusinessRuleMaps.Any(a => a.ModuleApiId == moduleApiId));
            if (subscriptionApiId != 0)
                query = query.Where(w => w.BusinessRuleMaps.Any(a => a.SubscriptionApiId == subscriptionApiId));
            if (businessRuleId != null)
                query = query.Where(w => w.BusinessRuleTemplateId == businessRuleId);

            return query.AsNoTracking().ToListAsync();
        }

        public async Task<BusinessRule> GetBusinessRuleByIdAsync(Guid businessRuleId)
        {
            _logger.LogInformation("Starting GetBusinessRuleByIdAsync: businessRuleId: {BusinessRuleId}", businessRuleId);
            return await context.BusinessRules.Include(i => i.BusinessRuleMaps).FirstOrDefaultAsync(f => f.Id == businessRuleId);
        }

        public async Task<Guid> InsertBusinessRuleAsync(BusinessRuleInsertModel insertModel, bool isFromFile = false)
        {
            _logger.LogInformation($"Starting InsertBusinessRuleAsync. insertModel : {insertModel?.ToSafeJson()}");

            var dbModel = new BusinessRule
            {
                BusinessRuleTemplateId = insertModel.BusinessRuleTemplateId,
                IsActive = insertModel.IsActive,
                Title = insertModel.Title,
                GeneralError = insertModel.GeneralError,
                SpecialError = insertModel.SpecialError,
                ErrorStatusCode = insertModel.ErrorStatusCode
            };
            context.BusinessRules.Add(dbModel);

            await context.SaveChangesAsync(true);

            _logger.LogInformation("BusinessRule inserted successfully: Id: {Id}, Title: {Title}", dbModel.Id, dbModel.Title);
            return dbModel.Id;
        }

        public async Task<List<BusinessRuleMap>> UpdateBusinessRuleAsync(BusinessRuleUpdateModel updateModel)
        {
            _logger.LogInformation($"Starting UpdateBusinessRuleAsync. updateModel : updateModel : {updateModel?.ToSafeJson()}");

            var dbModel = await context.BusinessRules
                .Include(i => i.BusinessRuleMaps)
                .FirstOrDefaultAsync(f => f.Id == updateModel.Id);

            if (dbModel == null)
            {
                _logger.LogWarning("BusinessRule not found for update: Id: {Id}", updateModel?.Id);
                throw new EntityNotFoundException(typeof(BusinessRule), updateModel.Id.ToString());
            }

            _logger.LogInformation("BusinessRule found for update: Id: {Id}, CurrentTitle: {CurrentTitle}", updateModel.Id, dbModel.Title);

            dbModel.Title = updateModel.Title;
            dbModel.IsActive = updateModel.IsActive;
            dbModel.GeneralError = updateModel.GeneralError;
            dbModel.SpecialError = updateModel.SpecialError;
            dbModel.ErrorStatusCode = updateModel.ErrorStatusCode;
            await context.SaveChangesAsync(true);

            _logger.LogInformation("BusinessRule updated successfully: Id: {Id}, Title: {Title}", updateModel.Id, updateModel.Title);
            return dbModel.BusinessRuleMaps;
        }

        public async Task<bool> BulkUpdateBusinessRuleEnabledFieldAsync(IEnumerable<Guid> businessRulesIds, bool enabled, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting BulkUpdateBusinessRuleEnabledFieldAsync: Ids: {Ids}, Enabled: {Enabled}", businessRulesIds?.ToSafeJson(), enabled);
            try
            {
                var result = await _bulkUpdateFieldService.UpdateAsync<BusinessRule, Guid, bool>(context, businessRulesIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);
                _logger.LogInformation("BulkUpdateBusinessRuleEnabledFieldAsync completed: IdsCount: {IdsCount}, Enabled: {Enabled}, Result: {Result}", businessRulesIds?.Count() ?? 0, enabled, result);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while bulk updating BusinessRules: IdsCount: {IdsCount}", businessRulesIds?.Count() ?? 0);
                throw;
            }
        }

        public async Task<bool> DeleteBusinessRuleAsync(Guid businessRuleId)
        {
            _logger.LogInformation("Starting DeleteBusinessRuleAsync: businessRuleId: {BusinessRuleId}", businessRuleId);

            var dbModel = await context.BusinessRules.FirstOrDefaultAsync(f => f.Id == businessRuleId);

            if (dbModel == null)
            {
                _logger.LogWarning("BusinessRule not found for deletion: businessRuleId: {BusinessRuleId}", businessRuleId);
                throw new EntityNotFoundException(typeof(BusinessRule), businessRuleId.ToString());
            }

            _logger.LogInformation("BusinessRule found for deletion. BusinessRule : {BusinessRule}", dbModel.ToSafeJson());

            context.BusinessRules.Remove(dbModel);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation("BusinessRule deleted successfully: businessRuleId: {BusinessRuleId}", businessRuleId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting BusinessRule: businessRuleId: {BusinessRuleId}", businessRuleId);
                throw new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", dbModel.Title], typeof(BusinessRule), businessRuleId.ToString());
            }

            return true;
        }

        private async Task StageRemovingOfBusinessRuleAsync(Guid brtId, bool usageChecking = false)
        {
            var businessRulesData = await context.BusinessRules
                .Where(br => br.BusinessRuleTemplateId == brtId)
                .ToListAsync();

            if (businessRulesData == null || !businessRulesData.Any())
                return;

            foreach (var businessRule in businessRulesData)
                await StageRemovingBusinessRuleDependencies(businessRule.Id, usageChecking);

            context.BusinessRules.RemoveRange(businessRulesData);
        }

        public async Task RemoveBusinessRuleAsync(Guid businessRuleId)
        {
            _logger.LogInformation($"{nameof(RemoveBusinessRuleAsync)} is starting . businessRuleId : {businessRuleId}");
            try
            {
                var businessRulesData = await context.BusinessRules
                    .FirstOrDefaultAsync(p => p.Id == businessRuleId);

                if (businessRulesData == null)
                    throw new EntityNotFoundException(typeof(BusinessRule), businessRuleId.ToString());

                _logger.LogInformation($"businessRulesData found for update operation .businessRulesData : {businessRulesData.ToSafeJson()}");

                await StageRemovingBusinessRuleDependencies(businessRuleId);

                context.BusinessRules.Remove(businessRulesData);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"BusinessRule deleted successfully . businessRuleId : {businessRuleId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Faild to remove BusinessRule , BrId : {brId}", businessRuleId);
                throw;
            }
        }

        public async Task StageRemovingBusinessRuleDependencies(Guid businessRuleId, bool usageChecking = false)
        {
            var businessRuleMaps = await context.BusinessRuleMaps
                .Where(p => p.BusinessRuleId == businessRuleId)
                .ToListAsync();

            if (usageChecking && businessRuleMaps != null && businessRuleMaps.Any())
                throw new Exception("Faild to remove BusinessRule because of it's usage in ModuleApi");

            var businessRuleItems = await context.BusinessRuleItems
                  .Where(p => p.BusinessRuleId == businessRuleId)
                  .ToListAsync();

            var businessRuleOutPutTypes = await context.BusinessRuleOutputTypes
                .Where(p => p.BusinessRuleId == businessRuleId)
                .ToListAsync();

            if (businessRuleItems != null && businessRuleItems.Any())
                context.BusinessRuleItems.RemoveRange(businessRuleItems);

            if (businessRuleMaps != null && businessRuleMaps.Any())
                context.BusinessRuleMaps.RemoveRange(businessRuleMaps);

            if (businessRuleOutPutTypes != null && businessRuleOutPutTypes.Any())
                context.BusinessRuleOutputTypes.RemoveRange(businessRuleOutPutTypes);
        }

        private async Task<List<BusinessRule>> GetNewBusinessRulesAsync(Guid brtId, List<BusinessRuleUpdateModel> businessRules)
        {
            if (businessRules == null || !businessRules.Any())
                return new List<BusinessRule>();

            var existingBusinessRuleIds = await context.BusinessRules
                                               .Where(br => br.BusinessRuleTemplateId == brtId)
                                               .Select(br => br.Id)
                                               .ToListAsync();

            var newBusinessRules = businessRules
                .Where(br => br.Id != Guid.Empty && !existingBusinessRuleIds.Contains(br.Id))
                .Select(p => new BusinessRule()
                {
                    Id = p.Id,
                    Title = p.Title,
                    BusinessRuleTemplateId = p.BusinessRuleTemplateId,
                    IsActive = p.IsActive,
                    GeneralError = p.GeneralError,
                    ErrorStatusCode = p.ErrorStatusCode,
                    SpecialError = p.SpecialError
                })
                .ToList();

            return newBusinessRules;
        }

        #endregion

        #region BusinessRuleItem

        public async Task<BusinessRule> GetBusinessRuleItemsServiceAsync(Guid businessRuleId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleItemsServiceAsync. BusinessRuleId={businessRuleId}");

            var dbModel = await context.BusinessRules
                    .Include(i => i.BusinessRuleTemplate)
                    .Include("BusinessRuleTemplate.BusinessRuleTemplateProps")
                    .Include("BusinessRuleTemplate.BusinessRuleTemplateProps.BusinessRuleTemplatePropType")
                    .Include("BusinessRuleTemplate.BusinessRuleTemplateProps.BusinessRuleItems")
                    .Where(w => w.Id == businessRuleId)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRule not found. BusinessRuleId={businessRuleId}");
                throw new EntityNotFoundException(typeof(BusinessRule), businessRuleId.ToString());
            }

            foreach (var prop in dbModel.BusinessRuleTemplate.BusinessRuleTemplateProps)
                prop.BusinessRuleItems = prop.BusinessRuleItems.Where(w => w.BusinessRuleId == businessRuleId).ToList();

            _logger.LogDebug($"GetBusinessRuleItemsServiceAsync completed. BusinessRule : {dbModel.ToSafeJson()}");
            return dbModel;
        }

        public async Task<BusinessRule> GetBusinessRuleItemsInternalAsync(Guid businessRuleId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleItemsInternalAsync. BusinessRuleId={businessRuleId}");

            var dbModel = await context.BusinessRules
                .Include(i => i.BusinessRuleTemplate)
                .Include(i => i.BusinessRuleItems)
                .Include("BusinessRuleItems.BusinessRuleTemplatePropOperator")
                .Include("BusinessRuleItems.BusinessRuleTemplatePropOperator.BusinessRuleTemplatePropType")
                .Include("BusinessRuleTemplate.BusinessRuleTemplatePropTypeMaps")
                .Include("BusinessRuleTemplate.BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType")
                .Include("BusinessRuleTemplate.BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators")
                .Where(w => w.Id == businessRuleId)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRule not found. BusinessRuleId={businessRuleId}");
                throw new EntityNotFoundException(typeof(BusinessRule), businessRuleId.ToString());
            }

            _logger.LogDebug($"GetBusinessRuleItemsInternalAsync completed. BusinessRule : {dbModel.ToSafeJson()}");
            return dbModel;
        }

        public async Task<(List<BusinessRuleMap> RuleMaps, string BusinessRuleItemId)> InsertOrUpdateBusinessRuleItemAsync(Core.Business.DashboardModels.BusinessRuleItemModel model)
        {
            _logger.LogInformation($"Starting InsertOrUpdateBusinessRuleItemAsync. Model: {model?.ToSafeJson()}");

            var isUpdateMetaData = false;

            var brDbModel = await context.BusinessRules
                .Include(i => i.BusinessRuleMaps)
                .Include(i => i.BusinessRuleItems)
                .FirstOrDefaultAsync(f => f.Id == model.BusinessRuleId);

            if (brDbModel == null || (brDbModel != null && brDbModel.BusinessRuleMaps.Count == 0))
            {
                _logger.LogWarning($"BusinessRule not found or has no maps. BusinessRuleId={model.BusinessRuleId}");
                throw new EntityNotFoundException(typeof(BusinessRule), model.BusinessRuleId.ToString());
            }

            var briDbModel = brDbModel.BusinessRuleItems.FirstOrDefault(f => f.Id == model.Id);

            if (briDbModel == null)
            {
                if (model.BrtPropOperatorId != null && brDbModel.BusinessRuleItems.Any(a => a.BrtPropOperatorId == model.BrtPropOperatorId && a.InputSelectorString == model.InputSelectorString))
                {
                    _logger.LogWarning($"Duplicate BusinessRuleItem detected. BusinessRuleId={model.BusinessRuleId}, BrtPropOperatorId={model.BrtPropOperatorId}");
                    throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleItem), "شرط");
                }

                _logger.LogInformation($"Creating new BusinessRuleItem. BusinessRuleId={model.BusinessRuleId}");
                briDbModel = new BusinessRuleItem
                {
                    BrtPropId = model.BrtPropId,
                    BrtPropOperatorId = model.BrtPropOperatorId,
                    BusinessRuleId = model.BusinessRuleId,
                    ErrorStatusCode = model.ErrorStatusCode,
                    InputPlace = model.InputPlace,
                    ExpectedValue = model.ExpectedValue,
                    InputSelectorString = model.InputSelectorString,
                    SpecificError = model.SpecificError,
                    DeletePath = model.DeletePath,
                    IsMandetory = model.IsMandetory,
                    IsActive = model.IsActive

                };
                context.BusinessRuleItems.Add(briDbModel);
            }
            else
            {
                _logger.LogInformation($"Updating existing BusinessRuleItem. Id={model.Id}");
                if (model.BrtPropOperatorId == null)
                {
                    model.BrtPropOperatorId = briDbModel.BrtPropOperatorId;
                    isUpdateMetaData = true;
                }

                if (model.BrtPropOperatorId != null && brDbModel.BusinessRuleItems.Any(a => a.BrtPropOperatorId == model.BrtPropOperatorId && a.InputSelectorString == model.InputSelectorString && a.Id != model.Id))
                {
                    _logger.LogWarning($"Duplicate BusinessRuleItem detected for update. Id={model.Id}, BrtPropOperatorId={model.BrtPropOperatorId}");
                    throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleItem), "شرط");
                }

                if (!isUpdateMetaData)
                {
                    briDbModel.BrtPropId = model.BrtPropId;
                    briDbModel.BrtPropOperatorId = model.BrtPropOperatorId;
                    briDbModel.BusinessRuleId = model.BusinessRuleId;
                    briDbModel.ErrorStatusCode = model.ErrorStatusCode;
                    briDbModel.InputPlace = model.InputPlace;
                    briDbModel.ExpectedValue = model.ExpectedValue;
                    briDbModel.InputSelectorString = model.InputSelectorString;
                    briDbModel.SpecificError = model.SpecificError;
                    briDbModel.DeletePath = model.DeletePath;
                    briDbModel.IsMandetory = model.IsMandetory;
                    briDbModel.IsActive = model.IsActive;
                }
                else
                {
                    _logger.LogInformation($"Updating metadata only for BusinessRuleItem. Id={model.Id}");
                    briDbModel.ExpectedValue = model.ExpectedValue;
                    briDbModel.IsMandetory = model.IsMandetory;
                    briDbModel.IsActive = model.IsActive;
                }

            }

            await context.SaveChangesAsync(true);

            _logger.LogInformation($"InsertOrUpdateBusinessRuleItemAsync completed successfully. BusinessRuleItemId={briDbModel.Id}");
            return (brDbModel.BusinessRuleMaps, briDbModel.Id.ToString());
        }

        public async Task<bool> DeleteBusinessRuleItemAsync(Guid businessRuleItemId)
        {
            _logger.LogInformation($"Starting DeleteBusinessRuleItemAsync. BusinessRuleItemId={businessRuleItemId}");

            var dbModel = await context.BusinessRuleItems.FirstOrDefaultAsync(f => f.Id == businessRuleItemId);

            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRuleItem not found for deletion. BusinessRuleItemId={businessRuleItemId}");
                throw new EntityNotFoundException(typeof(BusinessRuleItem), businessRuleItemId.ToString());
            }

            _logger.LogInformation($"BusinessRuleItem found for deletion. RuleItem : {dbModel.ToSafeJson()}");

            context.BusinessRuleItems.Remove(dbModel);
            await context.SaveChangesAsync(true);

            _logger.LogInformation($"BusinessRuleItem deleted successfully. BusinessRuleItemId={businessRuleItemId}");
            return true;
        }

        #endregion

        #region BusinessRuleMap

        public Task<List<BusinessRuleMap>> GetBusinessRuleMapsAsync(int moduleApiId, int subscriptionApiId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleMapsAsync. ModuleApiId={moduleApiId}, SubscriptionApiId={subscriptionApiId}");

            var query = context.BusinessRuleMaps.Include("BusinessRule.BusinessRuleTemplate").AsQueryable();

            if (moduleApiId != 0)
                query = query.Where(w => w.ModuleApiId == moduleApiId);
            if (subscriptionApiId != 0)
                query = query.Where(w => w.SubscriptionApiId == subscriptionApiId);

            return query.AsNoTracking().ToListAsync();
        }


        public Task<List<BusinessRuleMap>> GetBusinessRuleMapsAsync(Guid businessRuleTemplateId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleMapsAsync. BusinessRuleTemplateId={businessRuleTemplateId}");

            var query = context.BusinessRuleMaps.
                Include(c => c.BusinessRule).
                Include(c => c.ModuleApi).
                Include(c => c.ModuleApi.Module).
                Include(c => c.SubscriptionApi).
                Include(c => c.SubscriptionApi.ModuleApi).
                Include(c => c.SubscriptionApi.ModuleApi.Module).
                Include(c => c.SubscriptionApi.Subscription.Client.Customer).
                Where(x => x.BusinessRule.BusinessRuleTemplateId == businessRuleTemplateId);

            return query.AsNoTracking().ToListAsync();
        }

        public async Task<bool> InsertBusinessRuleMapAsync(BusinessRuleMapInsertModel insertModel)
        {
            _logger.LogInformation($"Starting InsertBusinessRuleMapAsync. InsertModel: {insertModel?.ToSafeJson()}");

            var dbModel = await context.BusinessRuleMaps.FirstOrDefaultAsync(f => f.BusinessRuleId == insertModel.BusinessRuleId);

            if (dbModel != null)
            {
                _logger.LogWarning($"Duplicate BusinessRuleMap detected. BusinessRuleId={insertModel.BusinessRuleId}, Title={insertModel.Title}");
                throw _businessRuleExceptionFactory.DuplicateEntity(typeof(BusinessRuleMap), insertModel.Title);
            }

            context.BusinessRuleMaps.Add(new BusinessRuleMap
            {
                ModuleApiId = insertModel.ModuleApiId,
                SubscriptionApiId = insertModel.SubscriptionApiId,
                BusinessRuleId = insertModel.BusinessRuleId,
                IsActive = insertModel.IsActive,
                Title = insertModel.Title,
                GeneralError = insertModel.GeneralError,
                SpecialError = insertModel.SpecialError,
                ErrorStatusCode = insertModel.ErrorStatusCode,
                IsOriginal = insertModel.IsOriginal,
                WebServiceAccess = insertModel.WebServiceAccess,

            });
            var result = await context.SaveChangesAsync(true) > 0;
            _logger.LogInformation($"BusinessRuleMap inserted successfully. BusinessRuleId={insertModel.BusinessRuleId}, Title={insertModel.Title}, Result={result}");
            return result;
        }

        public async Task<bool> UpdateBusinessRuleMapAsync(BusinessRuleMapUpdateModel updateModel)
        {
            _logger.LogInformation($"Starting UpdateBusinessRuleMapAsync. UpdateModel: {updateModel?.ToSafeJson()}");

            var dbModel = await context.BusinessRuleMaps.FirstOrDefaultAsync(f => f.BusinessRuleId == updateModel.Id);

            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRuleMap not found for update. Id={updateModel.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleMap), updateModel.Id.ToString());
            }

            _logger.LogInformation($"RuleMap found for update . RuleMap : {dbModel.ToSafeJson()}");

            dbModel.Title = updateModel.Title;
            dbModel.IsActive = updateModel.IsActive;
            dbModel.GeneralError = updateModel.GeneralError;
            dbModel.SpecialError = updateModel.SpecialError;
            dbModel.ErrorStatusCode = updateModel.ErrorStatusCode;
            dbModel.WebServiceAccess = updateModel.WebServiceAccess;
            await context.SaveChangesAsync(true);

            _logger.LogInformation($"BusinessRuleMap updated successfully. Id={updateModel.Id}, Title={updateModel.Title}");
            return true;
        }

        public async Task<bool> DeleteBusinessRuleMapAsync(Guid businessRuleMapId)
        {
            _logger.LogInformation($"Starting DeleteBusinessRuleMapAsync. BusinessRuleMapId={businessRuleMapId}");

            var dbModel = await context.BusinessRuleMaps.FirstOrDefaultAsync(f => f.Id == businessRuleMapId);
            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRuleMap not found for deletion. BusinessRuleMapId={businessRuleMapId}");
                throw new EntityNotFoundException(typeof(BusinessRuleMap), businessRuleMapId.ToString());
            }

            _logger.LogInformation($"BusinessRuleMap found for deletion. businessRuleMap : {dbModel.ToSafeJson()}");

            await RemoveBusinessRuleAsync(dbModel.BusinessRuleId);

            _logger.LogInformation($"BusinessRuleMap deleted successfully. BusinessRuleMapId={businessRuleMapId}");
            return true;
        }

        public Task<BusinessRuleMap> GetBusinessRuleMapByIdAsync(Guid businessRuleMapId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleMapByIdAsync. BusinessRuleMapId={businessRuleMapId}");
            return context.BusinessRuleMaps.FirstOrDefaultAsync(f => f.Id == businessRuleMapId);
        }

        public async Task<string> ExportRuleMapListAsync(BusinessRuleMapExportModel model)
        {
            _logger.LogDebug($"{nameof(ExportRuleMapListAsync)} started . model : {model?.ToSafeJson()}");

            string result = null;
            try
            {
                var businessRuleMaps = (await GetBusinessRuleMapsAsync(model.ModuleApiId, model.SubscriptionApiId)).Where(s => model.BusinessRuleMapIds.Contains(s.Id.ToString()));
                var businessRules = businessRuleMaps.Select(x => x.BusinessRule).ToList();
                var businessRuleItems = context.BusinessRuleItems.Where(x => businessRules.Select(y => y.Id).Contains(x.BusinessRuleId)).ToList();
                var businessRuleOutputTypes = context.BusinessRuleOutputTypes.Where(x => businessRules.Select(y => y.Id).Contains(x.BusinessRuleId)).ToList();

                var response = new
                {
                    BusinessRuleMaps = businessRuleMaps?.Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.GeneralError,
                        x.SpecialError,
                        x.ErrorStatusCode,
                        x.IsActive,
                        x.IsOriginal,
                        x.BusinessRuleId,
                        x.WebServiceAccess
                    }
                    ).ToList(),
                    BusinessRules = businessRules?.Select(x => new
                    {
                        x.Id,
                        x.Title,
                        x.IsActive,
                        x.SpecialError,
                        x.GeneralError,
                        x.ErrorStatusCode,
                        x.BusinessRuleTemplateId,
                    }
                    ).ToList(),
                    BusinessRuleItems = businessRuleItems?.Select(x => new
                    {
                        x.Id,
                        x.BusinessRuleId,
                        x.BrtPropId,
                        x.BrtPropOperatorId,
                        x.InputPlace,
                        x.InputSelectorString,
                        x.SpecificError,
                        x.ErrorStatusCode,
                        x.ExpectedValue,
                        x.DeletePath,
                        x.IsActive,
                        x.IsMandetory,
                    }).ToList(),
                    BusinessRuleOutputTypes = businessRuleOutputTypes?.Select(x => new
                    {
                        x.BusinessRuleId,
                        x.IsBlackList,
                        x.Items,
                    })
                };
                result = response.ToJson();

                _logger.LogDebug($"result : {result}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"exception happened in exporting BusinessRuleMaps in ModuleApiId = {model.ModuleApiId} SubscriptionApiId = {model.SubscriptionApiId}");
                throw;
            }
            return result;
        }

        #endregion

        #region BusinessRuleOutput

        public async Task<BusinessRuleOutputType> GetBusinessRuleOutputAsync(Guid brId)
        {
            _logger.LogInformation($"Starting GetBusinessRuleOutputAsync. BrId={brId}");
            return await context.BusinessRuleOutputTypes.FirstOrDefaultAsync(f => f.BusinessRuleId == brId);
        }

        public async Task<bool> InsertOrUpdateBusinessRuleOutputAsync(BusinessRuleOutputModel outputModel)
        {
            _logger.LogInformation($"Starting InsertOrUpdateBusinessRuleOutputAsync. OutputModel: {outputModel?.ToSafeJson()}");

            var dbModel = await context.BusinessRuleOutputTypes.FirstOrDefaultAsync(f => f.BusinessRuleId == outputModel.BrId);
            if (dbModel != null)
            {
                _logger.LogInformation($"Updating existing BusinessRuleOutput. outputModel={outputModel.ToSafeJson()}");
                dbModel.Items = outputModel.Items?.ToLower();
                dbModel.IsBlackList = outputModel.IsBlackList;
            }
            else
            {
                _logger.LogInformation($"Creating new BusinessRuleOutput. BrId={outputModel.BrId}");
                context.BusinessRuleOutputTypes.Add(new BusinessRuleOutputType
                {
                    Items = outputModel.Items?.ToLower(),
                    BusinessRuleId = outputModel.BrId,
                    IsBlackList = outputModel.IsBlackList
                });
            }

            await context.SaveChangesAsync(true);

            _logger.LogInformation($"InsertOrUpdateBusinessRuleOutputAsync completed successfully. BrId={outputModel.BrId}");
            return true;
        }

        public async Task<bool> UpdateBusinessRuleOutputAsync(BusinessRuleOutputModel outputModel)
        {
            _logger.LogInformation($"Starting UpdateBusinessRuleOutputAsync. OutputModel: {outputModel?.ToSafeJson()}");

            var dbModel = await context.BusinessRuleOutputTypes.FirstOrDefaultAsync(f => f.BusinessRuleId == outputModel.Id);
            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRuleOutput not found for update. Id={outputModel.Id}");
                throw new EntityNotFoundException(typeof(BusinessRuleOutputType), outputModel.Id.ToString());
            }

            _logger.LogInformation($"BusinessRuleOutputTypes found for update operation . BusinessRuleOutputTypes : {dbModel.ToSafeJson()}");

            dbModel.Items = outputModel.Items;
            dbModel.IsBlackList = outputModel.IsBlackList;
            dbModel.BusinessRuleId = outputModel.BrId;

            await context.SaveChangesAsync(true);

            _logger.LogInformation($"BusinessRuleOutput updated successfully. Id={outputModel.Id}, BrId={outputModel.BrId}");
            return true;
        }

        public async Task<bool> DeleteBusinessRuleOutputAsync(Guid id)
        {
            _logger.LogInformation($"Starting DeleteBusinessRuleOutputAsync. Id={id}");

            var dbModel = await context.BusinessRuleOutputTypes.FirstOrDefaultAsync(f => f.BusinessRuleId == id);
            if (dbModel == null)
            {
                _logger.LogWarning($"BusinessRuleOutput not found for deletion. Id={id}");
                throw new EntityNotFoundException(typeof(BusinessRuleOutputType), id.ToString());
            }

            _logger.LogInformation($"BusinessRuleOutput found for deletion. BusinessRuleOutput={dbModel.ToSafeJson()}");

            context.BusinessRuleOutputTypes.Remove(dbModel);
            await context.SaveChangesAsync(true);

            _logger.LogInformation($"BusinessRuleOutput deleted successfully. Id={id}");
            return true;
        }

        #endregion

        #region WebServiceBusinessRule

        public async Task<List<BusinessRuleTemplate>> GetWsBusinessRuleTemplatesAsync()
        {
            _logger.LogInformation($"Starting GetWsBusinessRuleTemplatesAsync. Retrieving active WebService BusinessRuleTemplates.");

            var result = await context
                .BusinessRuleTemplates.Where(x => x.IsActive && x.WebServiceAccess && x.RuleType == 0)
                    .Include("BusinessRuleTemplateProps.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators")
                    .Include("BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType.BusinessRuleTemplateProps")
                    .Include("BusinessRuleTemplatePropTypeMaps.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators")
                    .Include("BusinessRuleTemplateProps.BusinessRuleTemplatePropType")
                .ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"GetWsBusinessRuleTemplatesAsync completed. ResultCount={result.Count}");

            return result;
        }

        public async Task<CheckClientBusinessRuleAccessModel> CheckClientBusinessRuleAccess(int clientId, string apiKey, string businessRuleId = "")
        {
            _logger.LogInformation($"Starting CheckClientBusinessRuleAccess. ClientId={clientId}, ApiKey={apiKey}, BusinessRuleId={businessRuleId}");

            var result = new CheckClientBusinessRuleAccessModel();
            result.InternalError = true;
            var chidClient = await context.Clients.FirstOrDefaultAsync(w => w.ApiKey == apiKey && w.Enabled);
            if (chidClient == null)
            {
                _logger.LogWarning($"Active client not found. ApiKey={apiKey}");
                throw new MediatorException("Not Found ActiveClient", 814, apiKey.ToString());
            }

            _logger.LogInformation($"Child client found. ChildClient : {chidClient.ToSafeJson()}");

            var clientBusinessRuleAccess = await context.ClientBusinessRuleAccesses.FirstOrDefaultAsync(w => w.ParentId == clientId &&
                w.ChildId == chidClient.Id);
            if (clientBusinessRuleAccess == null)
            {
                _logger.LogWarning($"ClientBusinessRuleAccess not found. ParentId={clientId}, ChildId={chidClient.Id}");
                throw new MediatorException("ClientBusinessRuleAccess Not Found", 4036, clientId.ToString() + "_" + chidClient.Id.ToString());
            }

            bool webServiceAccess = false;
            if (!string.IsNullOrEmpty(businessRuleId))
            {
                var businessRule = context.BusinessRules
                    .Include(i => i.BusinessRuleTemplate)
                    .Include(i => i.BusinessRuleMaps)
                    .FirstOrDefault(w => w.Id.ToString() == businessRuleId);
                if (businessRule == null)
                {
                    _logger.LogWarning($"BusinessRule not found. BusinessRuleId={businessRuleId}");
                    throw new MediatorException("BusinessRule Not Found.", 4033, businessRuleId);
                }

                if (businessRule.BusinessRuleTemplate.WebServiceAccess && businessRule.BusinessRuleMaps.All(a => a.WebServiceAccess))
                    webServiceAccess = true;

                _logger.LogInformation($"BusinessRule WebServiceAccess checked. BusinessRuleId={businessRuleId}, WebServiceAccess={webServiceAccess}");
            }
            else
                webServiceAccess = true;


            result.InternalError = false;


            //this is for temp
            //var clientBusinessRuleAccess = new ClientBusinessRuleAccess()
            //{
            //    CanCreate = true,
            //    CanRead = true,
            //    CanDelete = true,
            //    CanUpdate = true
            //};
            //webServiceAccess = true;
            //


            result.CanRead = clientBusinessRuleAccess.CanRead;
            result.CanCreate = clientBusinessRuleAccess.CanCreate;
            result.CanUpdate = clientBusinessRuleAccess.CanUpdate;
            result.CanUpdateMetaData = clientBusinessRuleAccess.CanUpdateMetaData;
            result.CanDelete = clientBusinessRuleAccess.CanDelete;
            result.WebServicAccess = webServiceAccess;

            _logger.LogInformation($"CheckClientBusinessRuleAccess completed. ClientId={clientId}, CanRead={result.CanRead}, CanCreate={result.CanCreate}, CanUpdate={result.CanUpdate}, CanDelete={result.CanDelete}, WebServiceAccess={webServiceAccess}");
            return result;
        }

        public async Task<int> GetSubsApiId(int clientId, string moduleName, string apiName)
        {
            _logger.LogInformation($"Starting GetSubsApiId. ClientId={clientId}, ModuleName={moduleName}, ApiName={apiName}");

            var result = -1;

            var subscriptionApis = await context.SubscriptionApis.
                Include(s => s.ModuleApi).
                Include(s => s.ModuleApi.Module).
                Include(s => s.Subscription).
                Where(w => w.ModuleApi.Module.ModuleSection.ToLower() == moduleName.ToLower() &&
                w.ModuleApi.OperationId.ToLower() == apiName.ToLower() &&
                w.Subscription.ClientId == clientId &&
                w.Subscription.ModuleId == w.ModuleApi.ModuleId).ToListAsync();
            if (subscriptionApis.Count != 1)
            {
                _logger.LogWarning($"Permission not found or ambiguous. ClientId={clientId}, ModuleName={moduleName}, ApiName={apiName}, Count={subscriptionApis.Count}");
                throw new MediatorException("Not Existed Permission", 810, clientId.ToString() + "_" + moduleName + "_" + apiName);
            }

            result = subscriptionApis.FirstOrDefault().Id;

            _logger.LogInformation($"GetSubsApiId completed. ClientId={clientId}, ModuleName={moduleName}, ApiName={apiName}, Result={result}");
            return result;
        }


        public async Task<int> GetSubsApiId(string apiKey, string moduleName, string apiName)
        {
            _logger.LogInformation($"Starting GetSubsApiId. ApiKey={apiKey}, ModuleName={moduleName}, ApiName={apiName}");

            var result = -1;

            var subscriptionApis = await context.SubscriptionApis.
                Include(s => s.ModuleApi).
                Include(s => s.ModuleApi.Module).
                Include(s => s.Subscription).
                Include(s => s.Subscription.Client).
                Where(w => w.ModuleApi.Module.ModuleSection.ToLower() == moduleName.ToLower() &&
                w.ModuleApi.OperationId.ToLower() == apiName.ToLower() &&
                w.Subscription.Client.ApiKey == apiKey &&
                w.Subscription.ModuleId == w.ModuleApi.ModuleId).ToListAsync();
            if (subscriptionApis.Count != 1)
            {
                _logger.LogWarning($"Permission not found or ambiguous. ApiKey={apiKey}, ModuleName={moduleName}, ApiName={apiName}, Count={subscriptionApis.Count}");
                throw new MediatorException("Not Existed Permission", 810, apiKey + "_" + moduleName + "_" + apiName);
            }

            result = subscriptionApis.FirstOrDefault().Id;

            _logger.LogDebug($"GetSubsApiId completed. ApiKey={apiKey}, ModuleName={moduleName}, ApiName={apiName}, Result={result}");
            return result;


        }


        public async Task<bool> CheckBusinessRuleClient(Guid businessRuleId, string apiKey)
        {
            _logger.LogInformation($"Starting CheckBusinessRuleClient. BusinessRuleId={businessRuleId}, ApiKey={apiKey}");

            var businessRule = await context.BusinessRuleMaps.
                Include(s => s.SubscriptionApi).
                Include(s => s.SubscriptionApi.Subscription).
                Include(s => s.SubscriptionApi.Subscription.Client).
                FirstOrDefaultAsync(x => x.BusinessRuleId == businessRuleId && x.SubscriptionApi.Subscription.Client.ApiKey == apiKey);
            if (businessRule == null)
            {
                _logger.LogWarning($"Client does not have access to BusinessRule. BusinessRuleId={businessRuleId}, ApiKey={apiKey}");
                throw new MediatorException("You do not have the right to access this service.", 1746, "BusinessRuleId:" + businessRuleId.ToString());
            }

            _logger.LogDebug($"businessRule found . businessRule : {businessRule.ToSafeJson()}");

            _logger.LogInformation($"CheckBusinessRuleClient completed successfully. BusinessRuleId={businessRuleId}, ApiKey={apiKey}");
            return true;
        }


        public async Task<Guid> CheckBusinessRuleItemClient(Guid businessRuleItemId, string apiKey)
        {
            _logger.LogInformation($"Starting CheckBusinessRuleItemClient. BusinessRuleItemId={businessRuleItemId}, ApiKey={apiKey}");

            var businessRuleItem = await context.BusinessRuleItems.FirstOrDefaultAsync(x => x.Id == businessRuleItemId);
            if (businessRuleItem == null)
            {
                _logger.LogWarning($"BusinessRuleItem not found. BusinessRuleItemId={businessRuleItemId}");
                throw new MediatorException("BusinessRuleItem not found.", 4034, "BusinessRuleId:" + businessRuleItemId.ToString());
            }

            _logger.LogInformation($"BusinessRuleItem found. businessRuleItem  : {businessRuleItem.ToSafeJson()}");

            await CheckBusinessRuleClient(businessRuleItem.BusinessRuleId, apiKey);

            _logger.LogInformation($"CheckBusinessRuleItemClient completed successfully. BusinessRuleItemId={businessRuleItemId}, BusinessRuleId={businessRuleItem.BusinessRuleId}");
            return businessRuleItem.BusinessRuleId;
        }

        #endregion
    }

    class DeserilizedBrtModel
    {
        public List<BusinessRuleTemplateModel> BusinessRuleTemplates { get; set; }
        public List<BrtMediatorModel> BusinessRuleTemplateMediators { get; set; }
        public List<MediatorCreateModel> Mediators { get; set; }
        public List<RequestEndPoint> Endpoints { get; set; }
        public List<RegexRoll> RegexRolls { get; set; }
        public List<MediatorRegexCreateModel> MediatorRegexs { get; set; }
        public List<BrtPropModel> BusinessRuleTemplateProps { get; set; }
        public List<BrtPropTypeMapModel> BusinessRuleTemplatePropTypeMaps { get; set; }
        public List<BrtPropTypeModel> BusinessRuleTemplatePropTypes { get; set; }
        public List<BrtPropOperatorModel> BusinessRuleTemplatePropOperators { get; set; }
    }

    class DeserilizedRuleMapModel
    {
        public List<BusinessRuleUpdateModel> BusinessRules { get; set; }
        public List<BaseBusinessRuleMapModel> BusinessRuleMaps { get; set; }
        public List<Core.Business.DashboardModels.BusinessRuleItemModel> BusinessRuleItems { get; set; }
        public List<BusinessRuleOutputType> BusinessRuleOutputTypes { get; set; }
    }

    record ClearCashAfterCommitBrtChangesModel(
        Guid BrtId,
        List<MediatorRegex> MediatorRegexes);
}