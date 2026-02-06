using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Api.Helpers;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ModuleApiService : IModuleApiService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IModuleApiExceptionFactory _moduleApiExceptionFactory;
        private readonly IModuleApiStepsExceptionFactory _moduleApiStepExceptionFactory;
        IModuleApiRegexExceptionFactory _apiRegexExceptionFactory;
        IModuleApiInputOutputTypeExceptionFactory _apiInputOutputTypeExceptionFactory;
        private readonly MediatorsSettingOption _mediatorsSettingOption;
        private readonly IModuleApiCacheItemExceptionFactory _moduleApicacheItemExceptionFactory;
        private const string mediatorPropMapperNameSpace = "Mediator.Infra.ValueAssigner";
        private const string mediatorDataMapperNameSpace = "Mediator.Infra.DataMapper";
        private const string mediatoDecisionNameSpace = "Mediator.Infra.Decisions";
        private readonly ILogger<ModuleApiService> _logger;
        private readonly IClientExceptionFactory _clientExceptionFactory;
        private readonly IModuleApiStepClientExceptionFactory _moduleApiStepClientExceptionFactory;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public ModuleApiService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IModuleApiExceptionFactory moduleApiExceptionFactory,
            IModuleApiStepsExceptionFactory moduleApiStepExceptionFactory,
            IModuleApiRegexExceptionFactory apiRegexExceptionFactory,
            IModuleApiInputOutputTypeExceptionFactory apiInputOutputTypeExceptionFactory,
            MediatorsSettingOption mediatorsSettingOption,
            IModuleApiCacheItemExceptionFactory moduleApicacheItemExceptionFactory,
            ILogger<ModuleApiService> logger,
            IClientExceptionFactory clientExceptionFactory,
            IModuleApiStepClientExceptionFactory moduleApiStepClientExceptionFactory,
            IBulkUpdateFieldService bulkUpdateFieldService
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _moduleApiExceptionFactory = moduleApiExceptionFactory;
            _moduleApiStepExceptionFactory = moduleApiStepExceptionFactory;
            _apiRegexExceptionFactory = apiRegexExceptionFactory;
            _apiInputOutputTypeExceptionFactory = apiInputOutputTypeExceptionFactory;
            _mediatorsSettingOption = mediatorsSettingOption;
            _moduleApicacheItemExceptionFactory = moduleApicacheItemExceptionFactory;
            _logger = logger;
            _clientExceptionFactory = clientExceptionFactory;
            _moduleApiStepClientExceptionFactory = moduleApiStepClientExceptionFactory;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        //ToDo : Move to the shared dll as extention method 
        private string ListIntToStringConverter(
            IEnumerable<int> numbers,
            char delimiter = ',',
            string nullValue = "null")
        {
            if (numbers == null || !numbers.Any())
                return null;

            return string.Join(delimiter,
                numbers.Select(n => n.ToString() ?? nullValue));
        }

        public async Task<ModuleApiStep> AddModuleApiStepAsync(ModuleApiStepCreateModel moduleApiStepCreateModel, int moduleApiId)
        {
            var moduleApiStep = new ModuleApiStep();

            _logger.LogInformation($"moduleApiId: {moduleApiId}, moduleApiStepCreateModel: {moduleApiStepCreateModel.ToSafeJson()}");

            try
            {
                var mediator = context.Mediators.Include(x => x.RequestEndPoint).Single(x => x.Id == moduleApiStepCreateModel.MediatorId);

                _logger.LogInformation($"mediator found: {mediator.ToSafeJson()}");

                int step = 0;
                var apisteps = await context.ModuleApiSteps
                    .Where(m => m.ModuleApi.Id == moduleApiId && m.OperationKind == moduleApiStepCreateModel.OperationKind)
                    .ToListAsync();

                _logger.LogInformation($"apisteps: {apisteps.ToSafeJson()}");

                if (apisteps.Count > 0)
                {
                    step = apisteps.Max(x => x.Step) + 1;
                    _logger.LogInformation($"Calculated new step number: {step} , moduleApiId :{moduleApiId}");
                }

                moduleApiStep.Name = mediator.Name.Trim(' ');
                moduleApiStep.NameSpace = mediator.NameSpace.Trim(' ');
                moduleApiStep.RequestEndPoint = mediator.RequestEndPoint;
                moduleApiStep.Reversible = mediator.Reversible;
                moduleApiStep.Step = step;
                moduleApiStep.SkipProviderErrors = mediator.SkipProviderErrors;
                moduleApiStep.Zone = mediator.Zone.Trim(' ');
                moduleApiStep.AttachPath = mediator.AttachPath?.Trim(' ');
                moduleApiStep.RequestTimeout = mediator.RequestTimeout;
                moduleApiStep.ModuleApi = context.ModuleApis.Single(x => x.Id == moduleApiId);
                moduleApiStep.Mediator = mediator;
                moduleApiStep.UseSimulator = moduleApiStepCreateModel.UseSimulator;
                moduleApiStep.PersistEndpointReq = moduleApiStepCreateModel.PersistEndpointReq;
                moduleApiStep.MediatorStepKind = moduleApiStepCreateModel.MediatorStepKind;
                moduleApiStep.StepRunningKind = moduleApiStepCreateModel.StepRunningKind;
                moduleApiStep.UsingVersion = mediator.UsingVersion;
                moduleApiStep.SendAckBeforeProcess = moduleApiStepCreateModel.SendAckBeforeProcess;
                moduleApiStep.UseHttpRequestQueue = moduleApiStepCreateModel.UseHttpRequestQueue;
                moduleApiStep.OperationKind = moduleApiStepCreateModel.OperationKind;
                moduleApiStep.ParentStepId = moduleApiStepCreateModel.ParentStepId;
                moduleApiStep.ClientAccessKind = moduleApiStepCreateModel.ClientAccessKind;
                moduleApiStep.RequestQueue = moduleApiStepCreateModel.RequestQueue;
                moduleApiStep.ResponseQueue = moduleApiStepCreateModel.ResponseQueue;
                moduleApiStep.RecordStepData = ListIntToStringConverter(moduleApiStepCreateModel.RecordStepData);
                moduleApiStep.RequestBodyLogState = moduleApiStepCreateModel.RequestBodyLogState;
                moduleApiStep.ResponseBodyLogState = moduleApiStepCreateModel.ResponseBodyLogState;

                _logger.LogInformation($"ModuleApiStep properties set successfully: Name={moduleApiStep.Name}, StepNumber={moduleApiStep.Step}");

                context.ModuleApiSteps.Add(moduleApiStep);

                try
                {
                    await context.SaveChangesAsync(true);

                    _logger.LogInformation($"ModuleApiStep added successfully: moduleApiStepId: {moduleApiStep.Id}");

                    ReIndexAllApiSteps(moduleApiId, moduleApiStepCreateModel.OperationKind);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    var moduleApi = context.ModuleApis.First(a => a.Id == moduleApiId);
                    await cacheService.RemoveModuleApiAsync(moduleApiStep.ModuleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });
                }

                return moduleApiStep;
            }
            catch (Exception ex)
            {
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiStepsError(moduleApiStep.NameSpace, moduleApiStep.Id, ex.InnerException.ToString());
            }
        }

        public async Task<ModuleApiStep> AddModuleApiStepFromImportAsync(ModuleApiStepImportModel moduleApiStepModel, ModuleApi moduleApi, bool allowDuplicateStepInsert)
        {
            _logger.LogInformation($"Starting AddModuleApiStepFromImportAsync: allowDuplicateStepInsert: {allowDuplicateStepInsert}, moduleApiId: {moduleApi?.Id}, mediatorId: {moduleApiStepModel?.MediatorId}, step: {moduleApiStepModel?.Step}, operationKind: {moduleApiStepModel?.OperationKind}");
            _logger.LogDebug($"Starting AddModuleApiStepFromImportAsync: moduleApiStepModel : {moduleApiStepModel?.ToSafeJson()} , allowDuplicateStepInsert: {allowDuplicateStepInsert}, moduleApiId: {moduleApi?.Id}, mediatorId: {moduleApiStepModel?.MediatorId}, step: {moduleApiStepModel?.Step}, operationKind: {moduleApiStepModel?.OperationKind}");

            ModuleApiStep moduleApiStep;
            if (moduleApi.Module.ModuleType == ModuleType.Soap)
                moduleApiStep = await context.ModuleApiSteps.Where(m => m.Mediator.Id == moduleApiStepModel.MediatorId && m.ModuleApi.SoapAction == moduleApi.SoapAction && m.ModuleApi.Id == moduleApi.Id && m.Step == moduleApiStepModel.Step
                    && m.OperationKind == moduleApiStepModel.OperationKind && m.ParentStepId == moduleApiStepModel.ParentStepId).FirstOrDefaultAsync();
            else
                moduleApiStep = await context.ModuleApiSteps.Where(m => m.Mediator.Id == moduleApiStepModel.MediatorId && m.ModuleApi.OperationId == moduleApi.OperationId && m.ModuleApi.Id == moduleApi.Id && m.Step == moduleApiStepModel.Step
                    && m.OperationKind == moduleApiStepModel.OperationKind && m.ParentStepId == moduleApiStepModel.ParentStepId).FirstOrDefaultAsync();

            if (allowDuplicateStepInsert)
            {
                moduleApiStep = null;
            }

            try
            {
                if (moduleApiStep != null)
                {
                    _logger.LogInformation($"ModuleApiStep found and fetched for update operation . moduleApiStep : {moduleApiStep.ToSafeJson()}");

                    moduleApiStep.Name = moduleApiStepModel.Name;
                    moduleApiStep.Reversible = Convert.ToInt32(moduleApiStepModel.Reversible);
                    moduleApiStep.SkipProviderErrors = Convert.ToInt32(moduleApiStepModel.SkipProviderErrors);
                    moduleApiStep.Step = moduleApiStepModel.Step;
                    moduleApiStep.AttachPath = moduleApiStepModel.AttachPath;
                    moduleApiStep.RequestTimeout = moduleApiStepModel.RequestTimeout;
                    moduleApiStep.IsIgnoreCookie = moduleApiStepModel.IsIgnoreCookie;
                    moduleApiStep.CryptographyAlgorithm = moduleApiStepModel.CryptographyAlgorithm;
                    moduleApiStep.IsActive = false;
                    moduleApiStep.MediatorStepKind = moduleApiStepModel.MediatorStepKind;
                    moduleApiStep.StepRunningKind = moduleApiStepModel.StepRunningKind;
                    moduleApiStep.UsingVersion = moduleApiStepModel.UsingVersion;
                    moduleApiStep.SendAckBeforeProcess = moduleApiStepModel.SendAckBeforeProcess;
                    moduleApiStep.UseHttpRequestQueue = moduleApiStepModel.UseHttpRequestQueue;
                    moduleApiStep.OperationKind = moduleApiStepModel.OperationKind;
                    moduleApiStep.ParentStepId = moduleApiStepModel.ParentStepId;
                    moduleApiStep.ClientAccessKind = moduleApiStepModel.ClientAccessKind;
                    moduleApiStep.RecordStepData = moduleApiStepModel.RecordStepData;
                    moduleApiStep.Mediator = await context.Mediators.Include(x => x.RequestEndPoint).SingleOrDefaultAsync(x => x.Id == moduleApiStepModel.MediatorId);
                    moduleApiStep.RequestQueue = moduleApiStepModel.RequestQueue;
                    moduleApiStep.ResponseQueue = moduleApiStepModel.RequestQueue;
                    moduleApiStep.IsServiceLevelTransaction = moduleApiStepModel.IsServiceLevelTransaction;
                    moduleApiStep.RequestBodyLogState = moduleApiStepModel.RequestBodyLogState;
                    moduleApiStep.ResponseBodyLogState = moduleApiStepModel.ResponseBodyLogState;

                    _logger.LogInformation($"Mediator found: {moduleApiStep.Mediator.ToSafeJson()}");
                    _logger.LogInformation($"Update ModuleApiStep fields from import to the context: {moduleApiStep.Id}");

                }
                else
                {
                    ModuleApiStep otherModuleApiStep;
                    if (moduleApi.Module.ModuleType == ModuleType.Soap)
                        otherModuleApiStep = await context.ModuleApiSteps.Include(x => x.ModuleApi).Where(x => x.ModuleApi.SoapAction == moduleApi.SoapAction && x.ModuleApi.Id == moduleApi.Id && x.Mediator.Id != moduleApiStepModel.MediatorId && x.Step == moduleApiStepModel.Step
                            && x.OperationKind == moduleApiStepModel.OperationKind && x.ParentStepId == moduleApiStepModel.ParentStepId).FirstOrDefaultAsync();
                    else
                        otherModuleApiStep = await context.ModuleApiSteps.Include(x => x.ModuleApi).Where(x => x.ModuleApi.OperationId == moduleApi.OperationId && x.ModuleApi.Id == moduleApi.Id && x.Mediator.Id != moduleApiStepModel.MediatorId && x.Step == moduleApiStepModel.Step
                            && x.OperationKind == moduleApiStepModel.OperationKind && x.ParentStepId == moduleApiStepModel.ParentStepId).FirstOrDefaultAsync();


                    if (otherModuleApiStep != null)
                        UpdateOtherApiSteps(moduleApi.Id, moduleApiStepModel.Step, moduleApiStepModel.OperationKind);

                    var mediator = await context.Mediators.Include(x => x.RequestEndPoint).SingleOrDefaultAsync(x => x.Id == moduleApiStepModel.MediatorId);
                    _logger.LogInformation($"mediator found: {mediator?.ToSafeJson()}");

                    var endpoint = await context.RequestEndPoints.FirstOrDefaultAsync(x => x.Id == moduleApiStepModel.EndpointAddressId);
                    _logger.LogInformation($"endPoint found: {endpoint?.ToSafeJson()}");

                    moduleApiStep = new ModuleApiStep();
                    moduleApiStep.Name = moduleApiStepModel.Name;
                    moduleApiStep.NameSpace = mediator.NameSpace;
                    moduleApiStep.Reversible = moduleApiStepModel.Reversible;
                    moduleApiStep.Step = moduleApiStepModel.Step;
                    moduleApiStep.SkipProviderErrors = moduleApiStepModel.SkipProviderErrors;
                    moduleApiStep.Zone = moduleApiStepModel.Zone;
                    moduleApiStep.AttachPath = moduleApiStepModel.AttachPath;
                    moduleApiStep.RequestQueue = moduleApiStepModel.RequestQueue;
                    moduleApiStep.ResponseQueue = moduleApiStepModel.ResponseQueue;
                    moduleApiStep.RequestTimeout = moduleApiStepModel.RequestTimeout;
                    moduleApiStep.Mediator = mediator;
                    moduleApiStep.IsIgnoreCookie = moduleApiStepModel.IsIgnoreCookie;
                    moduleApiStep.CryptographyAlgorithm = moduleApiStepModel.CryptographyAlgorithm;
                    moduleApiStep.IsActive = false;
                    moduleApiStep.MediatorStepKind = moduleApiStepModel.MediatorStepKind;
                    moduleApiStep.StepRunningKind = moduleApiStepModel.StepRunningKind;
                    moduleApiStep.RecordStepData = moduleApiStepModel.RecordStepData;
                    moduleApiStep.UsingVersion = moduleApiStepModel.UsingVersion;
                    moduleApiStep.SendAckBeforeProcess = moduleApiStepModel.SendAckBeforeProcess;
                    moduleApiStep.UseHttpRequestQueue = moduleApiStepModel.UseHttpRequestQueue;
                    moduleApiStep.OperationKind = moduleApiStepModel.OperationKind;
                    moduleApiStep.ParentStepId = moduleApiStepModel.ParentStepId;
                    moduleApiStep.ClientAccessKind = moduleApiStepModel.ClientAccessKind;
                    moduleApiStep.IsServiceLevelTransaction = moduleApiStepModel.IsServiceLevelTransaction;
                    moduleApiStep.RequestBodyLogState = moduleApiStepModel.RequestBodyLogState;
                    moduleApiStep.ResponseBodyLogState = moduleApiStepModel.ResponseBodyLogState;


                    if (endpoint != null)
                        moduleApiStep.RequestEndPoint = endpoint;
                    if (moduleApi != null)
                        moduleApiStep.ModuleApi = moduleApi;

                    context.ModuleApiSteps.Add(moduleApiStep);

                    _logger.LogInformation($"New ModuleApiStep added from import to the context: {moduleApiStep.Name}");
                    //await cacheService.RemoveModuleApiAsync(moduleApi.Id);
                    //await cacheService.RemoveModuleAsync(moduleApi.ModuleId);
                }

                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ModuleApiStepId added from import : {moduleApiStep.Id}");

                return moduleApiStep;
                //ReIndexAllApiSteps(moduleApi.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Add ModuleApiStep From Import Error: {ex.Message}");
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiStepsError(moduleApiStep.NameSpace, moduleApiStep.Id, ex.InnerException.ToString());
            }
        }

        private void UpdateOtherApiSteps(int apiId, int step, ApiStepOperationKind operationKind)
        {
            var apiSteps = context.ModuleApiSteps.Include(x => x.ModuleApi).Where(x => x.ModuleApi.Id == apiId && x.OperationKind == operationKind).ToList();
            _logger.LogInformation($"Founded OtherApiSteps by apiId: moduleApiId = {apiId} , operationKind: {operationKind}");

            foreach (var apiStep in apiSteps)
            {
                if (apiStep.Step >= step)
                {
                    apiStep.Step++;
                }
            }

            context.SaveChanges();
        }

        private void ReIndexAllApiSteps(int apiId, ApiStepOperationKind operationKind)
        {
            var apiSteps = context.ModuleApiSteps.Include(x => x.ModuleApi).Where(x => x.ModuleApi.Id == apiId && x.OperationKind == operationKind).OrderBy(x => x.Step).ToList();
            var index = 0;
            foreach (var apiStep in apiSteps)
            {
                apiStep.Step = index;
                index++;
            }

            context.SaveChanges();
            _logger.LogInformation($"All of apiSteps were Re-Index. apiId : {apiId} , operationKind: {operationKind}");
        }

        public async Task<List<ModuleApiStep>> GetModuleApiStepListAsync(int moduleApiId)
        {
            _logger.LogInformation($"Starting Getting ModuleApiStepListAsync: moduleApiId: {moduleApiId}");

            var moduleApiStep = await context.ModuleApiSteps
                .Include(a => a.ModuleApi)
                .ThenInclude(a => a.Module)
                .Include(x => x.RequestEndPoint)
                .Include(x => x.Mediator)
                .Where(a => a.ModuleApi.Id == moduleApiId)
                .ToListAsync();

            if (moduleApiStep != null )
                _logger.LogInformation($"ModuleApiStep list fetched successfully: moduleApiId: {moduleApiId} , Item count : {moduleApiStep.Count}");

            return moduleApiStep;
        }

        public async Task<ModuleApiStep> UpdateModuleApiStepsAsync(int moduleApiId, ModuleApiStepUpdateModel moduleApiStepUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateModuleApiStepsAsync: moduleApiId: {moduleApiId}, moduleApiStepUpdateModel : {moduleApiStepUpdateModel?.ToSafeJson()}");

            ModuleApi moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogDebug($"moduleApi fetched . moduleApi : {moduleApi.ToSafeJson()}");

            if (await context.ModuleApiSteps.AnyAsync(m => m.ModuleApi.Id == moduleApiId && m.Id != moduleApiStepUpdateModel.Id && m.Step == moduleApiStepUpdateModel.Step))
            {
                UpdateOtherApiSteps(moduleApiId, moduleApiStepUpdateModel.Step, moduleApiStepUpdateModel.OperationKind);
                _logger.LogInformation($"Updated OtherApiSteps : moduleApiId: {moduleApiId}, stepId: {moduleApiStepUpdateModel.Step}");
            }

            var tobeModified = await context.ModuleApiSteps.Where(m => m.Id == moduleApiStepUpdateModel.Id).FirstOrDefaultAsync();
            if (tobeModified == null)
                throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(moduleApiStepUpdateModel.Id);

            _logger.LogDebug($"ModuleApiStep fetched for update . tobeModified : {tobeModified.ToSafeJson()}");

            tobeModified.Name = moduleApiStepUpdateModel.Name.Trim(' ');
            tobeModified.Reversible = Convert.ToInt32(moduleApiStepUpdateModel.Reversible);
            tobeModified.SkipProviderErrors = Convert.ToInt32(moduleApiStepUpdateModel.SkipProviderErrors);
            tobeModified.RequestEndPoint = context.RequestEndPoints.Where(x => x.Id == moduleApiStepUpdateModel.EndpointAddressId).FirstOrDefault();
            tobeModified.RequestEndPoint_Id = tobeModified.RequestEndPoint == null ? null : tobeModified.RequestEndPoint.Id;
            tobeModified.Step = moduleApiStepUpdateModel.Step;
            tobeModified.AttachPath = moduleApiStepUpdateModel.AttachPath?.Trim(' ');
            tobeModified.ResponseQueue = moduleApiStepUpdateModel.ResponseQueue;
            tobeModified.RequestQueue = moduleApiStepUpdateModel.RequestQueue;
            tobeModified.RequestTimeout = moduleApiStepUpdateModel.RequestTimeout;
            tobeModified.Zone = moduleApiStepUpdateModel.Zone;
            tobeModified.UseSimulator = moduleApiStepUpdateModel.UseSimulator;
            tobeModified.PersistEndpointReq = moduleApiStepUpdateModel.PersistEndpointReq;
            tobeModified.IsIgnoreCookie = moduleApiStepUpdateModel.IsIgnoreCookie;
            tobeModified.CryptographyAlgorithm = moduleApiStepUpdateModel.CryptographyAlgorithm;
            tobeModified.MediatorStepKind = moduleApiStepUpdateModel.MediatorStepKind;
            tobeModified.StepRunningKind = moduleApiStepUpdateModel.StepRunningKind;
            tobeModified.IsActive = moduleApiStepUpdateModel.IsActive;
            tobeModified.UsingVersion = moduleApiStepUpdateModel.UsingVersion;
            tobeModified.SendAckBeforeProcess = moduleApiStepUpdateModel.SendAckBeforeProcess;
            tobeModified.UseHttpRequestQueue = moduleApiStepUpdateModel.UseHttpRequestQueue;
            tobeModified.ClientAccessKind = moduleApiStepUpdateModel.ClientAccessKind;
            tobeModified.RecordStepData = ListIntToStringConverter(moduleApiStepUpdateModel.RecordStepData);
            tobeModified.IsServiceLevelTransaction = moduleApiStepUpdateModel.IsServiceLevelTransaction;
            tobeModified.RequestBodyLogState = moduleApiStepUpdateModel.RequestBodyLogState;
            tobeModified.ResponseBodyLogState = moduleApiStepUpdateModel.ResponseBodyLogState;

            _logger.LogInformation($"ModuleApiStep properties updated at context: apiStepId: {tobeModified.Id}");

            try
            {
                context.Entry(tobeModified).State = EntityState.Modified;
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ApiStep updated successfuly: apiStepId: {tobeModified.Id}");

                ReIndexAllApiSteps(moduleApiId, moduleApiStepUpdateModel.OperationKind);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });

            }

            return tobeModified;
        }

        public async Task<bool> BulkUpdateModuleApiStepsEnabledAsync(int moduleApiId, IEnumerable<Guid> moduleApiStepsIds, bool enabled, CancellationToken cancellationToken)
        {
            _logger.LogInformation($"Starting BulkUpdateModuleApiStepsEnabledAsync: moduleApiId: {moduleApiId}, enabled: {enabled}, moduleApiStepsIds: {moduleApiStepsIds?.ToSafeJson()}");

            if (!moduleApiStepsIds?.Any() ?? false)
                throw new ArgumentException("module api steps ids to be updated is null or empty.");

            ModuleApi moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"{nameof(BulkUpdateModuleApiStepsEnabledAsync)} => ModuleApi founded by Id . moduleApi : {moduleApi.ToSafeJson()}");

            var moduleApiSteps = await context.ModuleApiSteps
                .Where(x => x.ModuleApi.Id == moduleApiId && moduleApiStepsIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (moduleApiSteps == null || !moduleApiSteps.Any())
                throw new ArgumentException("Not any module api steps associated to the given moduleApiId were found");

            if (moduleApiSteps.Count < moduleApiStepsIds.Count())
                throw new ArgumentException("Some of the requested module api steps associated to the given moduleApiId not found.");

            _logger.LogInformation($"{nameof(BulkUpdateModuleApiStepsEnabledAsync)} => ModuleApiSteps founded by moduleApiId . moduleApiId : {moduleApiId} , moduleApiSteps : {moduleApiSteps.ToSafeJson()}");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<ModuleApiStep, Guid, bool>(context, moduleApiStepsIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                _logger.LogInformation($"Bulk update ModuleApiStep completed: moduleApiId: {moduleApiId}, updatedCount: {moduleApiSteps.Count}, enabled: {enabled}");

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });
            }

            return result;
        }

        public async Task DeleteModuleApiStepAsync(Guid moduleApiStepId, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting DeleteModuleApiStepAsync: moduleApiStepId: {moduleApiStepId}, flushRedis: {flushRedis}");

            ModuleApiStep moduleApiStep = await context.ModuleApiSteps
                .Include(x => x.ModuleApi)
                .Include(s => s.Headers)
                .Include(s => s.ModuleApiStepClients)
                .Where(x => x.Id == moduleApiStepId).FirstOrDefaultAsync();

            if (moduleApiStep == null)
                throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(moduleApiStepId);

            var hasChildSteps = await context.ModuleApiSteps.AnyAsync(m => m.ParentStepId == moduleApiStepId);
            if (hasChildSteps)
                throw _moduleApiStepExceptionFactory.InvalidModuleApiStepDelete(moduleApiStep.Name, moduleApiStepId);

            _logger.LogDebug($"ModuleApiStep fetched for deletion. moduleApiStep  {moduleApiStep.ToSafeJson()} ");

            var moduleApiId = moduleApiStep.ModuleApi.Id;
            //await cacheService.RemoveModuleApiStepsAsync(moduleApiStepId);
            //await cacheService.RemoveModuleApiAsync(moduleApiStep.ModuleApi.Id);

            foreach (var header in moduleApiStep.Headers.ToList())
                context.Headers.Remove(header);

            foreach (var moduleApiStepClient in moduleApiStep.ModuleApiStepClients.ToList())
                context.ModuleApiStepClients.Remove(moduleApiStepClient);


            context.ModuleApiSteps.Remove(moduleApiStep);
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"ModuleApiStep deleted successfully: moduleApiStepId: {moduleApiStepId}, moduleApiId: {moduleApiId}");

                    ReIndexAllApiSteps(moduleApiId, moduleApiStep.OperationKind);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    if (flushRedis)
                        await cacheService.RemoveModuleApiAsync(moduleApiStep.ModuleApi.ModuleId, new ModuleApiModel { Id = moduleApiStep.ModuleApi.Id, ApiUrl = moduleApiStep.ModuleApi.ApiUrl });
                }
            }
            catch (DbUpdateException exception)
            {
                throw _moduleApiStepExceptionFactory.InvalidModuleApiStepDelete(moduleApiStep.Name, moduleApiStepId);
            }
        }

        public async Task<ModuleApiStep> GetModuleApiStepAsync(Guid moduleApiStepId)
        {
            _logger.LogInformation($"Starting GetModuleApiStepAsync: moduleApiStepId: {moduleApiStepId}");

            var moduleApiStep = await context.ModuleApiSteps
                .Include(a => a.ModuleApi)
                .ThenInclude(a => a.Module)
                .Include(a => a.RequestEndPoint)
                .FirstOrDefaultAsync(a => a.Id == moduleApiStepId);
            if (moduleApiStep == null)
                throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(moduleApiStepId);

            _logger.LogDebug($"ModuleApiStep fetched successfully: moduleApiStep : {moduleApiStep.ToSafeJson()}");

            return moduleApiStep;
        }

        public async Task<ModuleApi> GetModuleApi(int moduleApiId)
        {
            _logger.LogInformation($"Starting GetModuleApi: moduleApiId: {moduleApiId}");

            ModuleApi moduleApi = await context.ModuleApis.Include(x => x.Module).Include(x => x.ModuleApiInputOutputTypes).Where(m => m.Id == moduleApiId).FirstOrDefaultAsync();
            if (moduleApi == null)
            {
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);
            }

            _logger.LogDebug($"Fetched and Founded moduleApi: {moduleApi.ToSafeJson()}");

            return moduleApi;
        }

        public Task<List<SoapModuleApiReplaceItem>> GetSoapModuleApiReplaceItemsAsync(int moduleApiId)
        {
            _logger.LogInformation($"Starting GetSoapModuleApiReplaceItemsAsync: moduleApiId: {moduleApiId}");

            var items = context
                    .SoapModuleApiReplaceItems.Where(s => s.ModuleApiId == moduleApiId)
                    .ToListAsync();

            _logger.LogInformation($"SoapModuleApiReplaceItems fetched successfully: moduleApiId: {moduleApiId}");

            return items;
        }

        public async Task UpdateSoapModuleApiReplaceItemsAsync(int moduleApiId, List<SoapModuleApiReplaceItemUpdateModel> soapModuleApiReplaceItemUpdateModels)
        {
            _logger.LogInformation($"Starting UpdateSoapModuleApiReplaceItemsAsync: moduleApiId: {moduleApiId}, soapModuleApiReplaceItemUpdateModels : {soapModuleApiReplaceItemUpdateModels?.ToSafeJson()}");

            var moduleApi = await context.ModuleApis.Where(m => m.Id == moduleApiId).FirstOrDefaultAsync();
            if (moduleApi.ModuleId == 0)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"ModuleApi found and fetched . moduleApi : {moduleApi.ToSafeJson()}");

            var checkDuplicateResult = soapModuleApiReplaceItemUpdateModels.GroupBy(s => s.ItemRoute).Select(group => new
            {
                ItemRoute = group.Key,
                Count = group.Count()
            });
            var duplicateItem = checkDuplicateResult.Where(d => d.Count > 1).FirstOrDefault();
            if (duplicateItem != null)
            {
                throw _moduleApiExceptionFactory.DuplicateItemRoute(duplicateItem.ItemRoute);
            }

            int[] changedIds = soapModuleApiReplaceItemUpdateModels.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<SoapModuleApiReplaceItem> toBeModifiedSoapModuleApiReplaceItems =
                await context.SoapModuleApiReplaceItems.Where(c => c.ModuleApiId == moduleApiId).ToListAsync();
            int wrongId = changedIds.Where(i => !toBeModifiedSoapModuleApiReplaceItems.Select(a => a.Id).Contains(i)).FirstOrDefault();
            if (wrongId > 0)
            {
                throw _moduleApiExceptionFactory.RecordNotBelongToModuleApi(wrongId, moduleApiId);
            }


            IEnumerable<SoapModuleApiReplaceItemUpdateModel> addedSoapModuleApiReplaceItems =
                soapModuleApiReplaceItemUpdateModels.Where(c => c.EntityStatus == EntityStatus.Added);
            SoapModuleApiReplaceItem soapModuleApiReplaceItem = null;
            foreach (var item in addedSoapModuleApiReplaceItems)
            {
                if (toBeModifiedSoapModuleApiReplaceItems.Any(s => s.ItemRoute == item.ItemRoute))
                {
                    throw _moduleApiExceptionFactory.DuplicateItemRoute(item.ItemRoute);
                }
                soapModuleApiReplaceItem = mapper.Map<SoapModuleApiReplaceItem>(item);
                soapModuleApiReplaceItem.ModuleApiId = moduleApiId;
                context.SoapModuleApiReplaceItems.Add(soapModuleApiReplaceItem);

                _logger.LogInformation($"Added SoapModuleApiReplaceItem to the context");
            }

            IEnumerable<SoapModuleApiReplaceItemUpdateModel> modifiedSoapModuleApiReplaceItems =
                soapModuleApiReplaceItemUpdateModels.Where(c => c.EntityStatus == EntityStatus.Modified);
            SoapModuleApiReplaceItem toBeModifiedSoapModuleApiReplaceItem = null;
            foreach (var item in modifiedSoapModuleApiReplaceItems)
            {
                if (toBeModifiedSoapModuleApiReplaceItems.Any(s => s.ItemRoute == item.ItemRoute && s.Id != item.Id))
                {
                    throw _moduleApiExceptionFactory.DuplicateItemRoute(item.ItemRoute);
                }
                toBeModifiedSoapModuleApiReplaceItem = toBeModifiedSoapModuleApiReplaceItems.Find(m => m.Id == item.Id);
                toBeModifiedSoapModuleApiReplaceItem.ReplaceName = item.ReplaceName;
                toBeModifiedSoapModuleApiReplaceItem.ItemRoute = item.ItemRoute;

                _logger.LogInformation($"Modified SoapModuleApiReplaceItem into the context : SoapModuleApiReplaceItemId : {toBeModifiedSoapModuleApiReplaceItem?.Id}");
            }

            IEnumerable<SoapModuleApiReplaceItemUpdateModel> deletedSoapModuleApiReplaceItems =
                soapModuleApiReplaceItemUpdateModels.Where(m => m.EntityStatus == EntityStatus.Deleted);
            SoapModuleApiReplaceItem toBeDeletedSoapModuleApiReplaceItem = null;
            foreach (var item in deletedSoapModuleApiReplaceItems)
            {
                toBeDeletedSoapModuleApiReplaceItem = toBeModifiedSoapModuleApiReplaceItems.Find(m => m.Id == item.Id);
                context.SoapModuleApiReplaceItems.Remove(toBeDeletedSoapModuleApiReplaceItem);

                _logger.LogInformation($"Deleted item from context : {toBeDeletedSoapModuleApiReplaceItem.Id}");
            }

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"SoapModuleApiReplaceItems updated successfully: moduleApiId: {moduleApiId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });
            }
        }

        public async Task<List<ModuleApiRegex>> GetApiRegexListAsync(int apiId)
        {
            _logger.LogInformation($"Starting GetApiRegexListAsync: apiId: {apiId}");

            var result = await context.ModuleApiRegexes.Include(a => a.RegexRoll).Where(a => a.ModuleApi.Id == apiId).OrderByDescending(x => x.UpdatedAt).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"ApiRegexListAsync Fetched successfully: apiId: {apiId} , Item count : {result.Count}");

            return result;
        }

        public async Task UpdateApiRegexAsync(int apiId, ApiRegexUpdateModel apiRegexUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateApiRegexAsync: moduleApiId: {apiId}, apiRegexUpdateModel : {apiRegexUpdateModel?.ToSafeJson()}");

            ModuleApi moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == apiId);

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(apiId);

            _logger.LogInformation($"ModuleApi found and fetched . moduleApi : {moduleApi.ToSafeJson()}");

            var apiRegex = await context.ModuleApiRegexes
                .Include(x => x.ModuleApi)
                .Where(m => m.RegexInput == apiRegexUpdateModel.RegexInput &&
                       m.LogPort == apiRegexUpdateModel.ModuleApiLogPort &&
                       m.ModuleApi.Id == apiId &&
                       m.Id != apiRegexUpdateModel.Id)
                .FirstOrDefaultAsync();

            if (apiRegex != null)
                throw _apiRegexExceptionFactory.DuplicateRegexForInput(apiRegex.RegexInput);

            var tobeModified = await context.ModuleApiRegexes
                .Include(x => x.ModuleApi.ModuleApiSteps)
                .ThenInclude(s => s.ModuleApi)
                .Include(x => x.RegexRoll)
                .Where(m => m.Id == apiRegexUpdateModel.Id)
                .FirstOrDefaultAsync();

            if (tobeModified == null)
                throw _apiRegexExceptionFactory.ApiRegexNotFound(tobeModified.Id);

            _logger.LogDebug($"ModuleApiRegexes found and fetched for update operation . tobeModified : {tobeModified.ToSafeJson()}");

            tobeModified.LogPort = apiRegexUpdateModel.ModuleApiLogPort;
            tobeModified.RegexInput = apiRegexUpdateModel.RegexInput;
            tobeModified.ReplacePattern = apiRegexUpdateModel.ReplacePattern;
            tobeModified.IsActive = apiRegexUpdateModel.IsActive;
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ApiRegex updated successfully: apiRegexId: {tobeModified.Id}, moduleApiId: {apiId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });

            }
        }

        public async Task<bool> BulkUpdateRegexEnabledFieldAsync(int moduleApiId, IEnumerable<Guid> moduleApiIds, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateRegexEnabledFieldAsync: moduleApiId: {moduleApiId}, moduleApiIds: {moduleApiIds?.ToSafeJson()}, enabled: {enabled}");

            ModuleApi moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"ModuleApi found . moduleApi : {moduleApi.ToSafeJson()}");

            var apiRegexex = await context.ModuleApiRegexes
                .Include(x => x.ModuleApi)
                .Where(x => x.ModuleApi.Id == moduleApiId && moduleApiIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (apiRegexex == null || !apiRegexex.Any())
                throw new ArgumentException("Not any regexes associated to the given ids and moduleApiId were found");

            if (apiRegexex.Count < moduleApiIds.Count())
                throw new ArgumentException("Some of the requested regexes associated to the given ids and moduleApiId not found.");

            _logger.LogInformation($"Found {apiRegexex.Count} regexes for moduleApiId for bulk update operation . moduleApiId : {moduleApiId}");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<ModuleApiRegex, Guid, bool>(context, moduleApiIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                _logger.LogInformation($"Bulk update completed successfully: moduleApiId: {moduleApiId}, updated count: {apiRegexex.Count}, enabled: {enabled}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                List<Task> cacheTasks = new();

                foreach (var regex in apiRegexex)
                {
                    cacheTasks.Add(cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl }));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "error while bulk deleting mediator regexes caches.");
                    throw;
                }
            }

            return result;
        }

        public async Task<ModuleApiRegex> AddApiRegexAsync(ApiRegexCreateModel apiRegexCreateModel, ModuleApi moduleApi, bool importedFromFile, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting AddApiRegexAsync: moduleApi: {moduleApi?.ToSafeJson()}, apiRegexCreateModel : {apiRegexCreateModel?.ToSafeJson()}, importedFromFile: {importedFromFile}, flushRedis: {flushRedis}");

            ModuleApiRegex apiRegex = new ModuleApiRegex();

            try
            {
                ModuleApiRegex moduleApiRegex;
                if (moduleApi.Module.ModuleType == ModuleType.Soap)
                    moduleApiRegex = await context.ModuleApiRegexes
                                  .FirstOrDefaultAsync(m => m.RegexInput == apiRegexCreateModel.RegexInput &&
                                  m.LogPort == apiRegexCreateModel.ModuleApiLogPort &&
                                  m.ModuleApi.SoapAction == moduleApi.SoapAction &&
                                  m.ModuleApi.Id == moduleApi.Id &&
                                  m.RegexRoll.Id == apiRegexCreateModel.RegexRollId);
                else
                    moduleApiRegex = await context.ModuleApiRegexes
                        .FirstOrDefaultAsync(m => m.RegexInput == apiRegexCreateModel.RegexInput &&
                                  m.LogPort == apiRegexCreateModel.ModuleApiLogPort &&
                                  m.ModuleApi.OperationId == moduleApi.OperationId &&
                                  m.ModuleApi.Id == moduleApi.Id &&
                                  m.RegexRoll.Id == apiRegexCreateModel.RegexRollId);

                if (moduleApiRegex != null)
                {
                    _logger.LogInformation($"ModuleApiRegex found for update operation . moduleApiRegex : {moduleApiRegex.ToSafeJson()}");

                    if (!importedFromFile)
                        throw _apiRegexExceptionFactory.DuplicateRegexForInput(apiRegexCreateModel.RegexInput);

                    else
                    {
                        _logger.LogInformation($"Updating existing regex from file: moduleApiRegexId: {moduleApiRegex.Id}, regexInput: {apiRegexCreateModel.RegexInput}");

                        moduleApiRegex.ReplacePattern = apiRegexCreateModel.ReplacePattern;

                        try
                        {
                            await context.SaveChangesAsync(true);
                            _logger.LogInformation($"ModuleApiRegex updated successfully: moduleApiRegexId: {moduleApiRegex.Id}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "SaveChangeError");
                            throw;
                        }
                        finally
                        {
                            if (flushRedis)
                                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });
                        }

                        return moduleApiRegex;
                    }
                }

                apiRegex.LogPort = apiRegexCreateModel.ModuleApiLogPort;
                apiRegex.ModuleApi = moduleApi;
                apiRegex.RegexRoll = context.RegexRolls.Single(x => x.Id == apiRegexCreateModel.RegexRollId);
                apiRegex.RegexInput = apiRegexCreateModel.RegexInput;
                apiRegex.ReplacePattern = apiRegexCreateModel.ReplacePattern;
                apiRegex.IsActive = apiRegexCreateModel.IsActive;

                context.ModuleApiRegexes.Add(apiRegex);

                _logger.LogInformation($"Added new apiRegex to context. moduleApiId: {moduleApi?.Id}, regexInput: {apiRegex?.RegexInput}");

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"ModuleApiRegex added successfully: moduleApiRegexId: {apiRegex.Id}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    if (flushRedis)
                        await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId, new ModuleApiModel { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl });
                }

                return apiRegex;
            }
            catch (Exception ex)
            {
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiRegexError(apiRegex.RegexInput, apiRegex.Id, ex.InnerException.ToString());
            }
        }

        public async Task DeleteApiRegexAsync(Guid apiRegexId)
        {
            _logger.LogInformation($"Starting DeleteApiRegexAsync: apiRegexId: {apiRegexId}");

            ModuleApiRegex apiRegex = await context.ModuleApiRegexes
              .Include(x => x.ModuleApi)
              .FirstOrDefaultAsync(m => m.Id == apiRegexId);

            if (apiRegex == null)
                throw _apiRegexExceptionFactory.ApiRegexNotFound(apiRegexId);

            _logger.LogInformation($"Found ApiRegex . apiRegex : {apiRegex.ToSafeJson()}");

            context.ModuleApiRegexes.Remove(apiRegex);
            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"ApiRegex deleted successfully: apiRegexId: {apiRegexId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await cacheService.RemoveModuleApiAsync(apiRegex.ModuleApi.ModuleId, new ModuleApiModel { Id = apiRegex.ModuleApi.Id, ApiUrl = apiRegex.ModuleApi.ApiUrl });
                }
            }
            catch (DbUpdateException exception)
            {
                throw _apiRegexExceptionFactory.InvalidApiRegexDelete(apiRegexId, apiRegex.RegexInput);
            }
        }

        public async Task<ModuleApiInputOutputType> AddApiInputOutputTypeAsync(ApiInputOutputTypeCreateModel apiInputOutputTypeCreateModel, int moduleApiId, bool importedFromFile, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting AddApiInputOutputTypeAsync: moduleApiId: {moduleApiId}, apiInputOutputTypeCreateModel : {apiInputOutputTypeCreateModel?.ToSafeJson()}, importedFromFile: {importedFromFile}, flushRedis: {flushRedis}");

            var moduleApi = await context.ModuleApis.Where(m => m.Id == moduleApiId).FirstOrDefaultAsync();
            if (moduleApi == null)
            {
                if (importedFromFile) return null;
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);
            }

            _logger.LogInformation($"Founded moduleApi : {moduleApi.ToSafeJson()}");

            var bank = await context.Banks.Where(m => m.Id == apiInputOutputTypeCreateModel.BankId).FirstOrDefaultAsync();
            if (bank == null)
            {
                if (importedFromFile) return null;
                throw _moduleApiExceptionFactory.BankNotFound(apiInputOutputTypeCreateModel.BankId.ToString());
            }

            _logger.LogInformation($"Founded bank : {bank.ToSafeJson()}");

            var moduleApiInputOutputTypes = await context.ModuleApiInputOutputTypes
                .Include(a => a.ModuleApi)
                .Where(m => m.Bank.Id == apiInputOutputTypeCreateModel.BankId && m.ModuleApi.Id == moduleApi.Id && m.IsOutput == apiInputOutputTypeCreateModel.IsOutput)
                .FirstOrDefaultAsync();

            _logger.LogInformation($"Founded moduleApiInputOutputTypes : {moduleApiInputOutputTypes.ToSafeJson()}");

            if (moduleApiInputOutputTypes != null)
            {
                _logger.LogInformation($"Duplicate InputOutputType found: inputOutputTypeId: {moduleApiInputOutputTypes.Id}, moduleApiId: {moduleApiId}, bankId: {bank.Id}");

                if (importedFromFile)
                {
                    moduleApiInputOutputTypes.Description = apiInputOutputTypeCreateModel.Description;
                    moduleApiInputOutputTypes.Cs = apiInputOutputTypeCreateModel.Cs;
                    moduleApiInputOutputTypes.Dll = apiInputOutputTypeCreateModel.Dll;
                    moduleApiInputOutputTypes.IsActive = apiInputOutputTypeCreateModel.IsActive;

                    try
                    {
                        await context.SaveChangesAsync(true);
                        _logger.LogInformation($"InputOutputType updated successfully: inputOutputTypeId: {moduleApiInputOutputTypes.Id}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "SaveChangeError");
                        throw;
                    }
                    finally
                    {
                        if (flushRedis)
                            await RemoveApiInputOutputTypeCacheKeyes(moduleApiInputOutputTypes);
                    }

                    return moduleApiInputOutputTypes;
                }
                throw _moduleApiExceptionFactory.DuplicateInputType(bank.Name, moduleApiInputOutputTypes.Id.ToString());
            }

            if (!importedFromFile)
            {
                _logger.LogInformation($"Compiling CS code for moduleApiId: {moduleApiId}, isOutput: {apiInputOutputTypeCreateModel.IsOutput}");

                var compileResult = apiInputOutputTypeCreateModel.Cs.ToSafeDll(_mediatorsSettingOption.DllsForCompile, apiInputOutputTypeCreateModel.IsOutput);
                if (compileResult.hasError)
                {
                    if (importedFromFile) return null;
                    throw _moduleApiExceptionFactory.InputTypeCompileError(compileResult.errors.ToString());
                }
                apiInputOutputTypeCreateModel.Dll = compileResult.dll;
            }

            var moduleApiInputOutputType = new ModuleApiInputOutputType();

            try
            {
                moduleApiInputOutputType.Bank = bank;
                moduleApiInputOutputType.Description = apiInputOutputTypeCreateModel.Description;
                moduleApiInputOutputType.Cs = apiInputOutputTypeCreateModel.Cs;
                moduleApiInputOutputType.Dll = apiInputOutputTypeCreateModel.Dll;
                moduleApiInputOutputType.ModuleApi = moduleApi;
                moduleApiInputOutputType.IsOutput = apiInputOutputTypeCreateModel.IsOutput;
                moduleApiInputOutputType.IsActive = apiInputOutputTypeCreateModel.IsActive;
                context.ModuleApiInputOutputTypes.Add(moduleApiInputOutputType);


                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"InputOutputType added successfully: inputOutputTypeId: {moduleApiInputOutputType.Id}, moduleApiId: {moduleApiId}, bankId: {bank.Id}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    if (flushRedis)
                        await RemoveApiInputOutputTypeCacheKeyes(moduleApiInputOutputType);
                }

                return moduleApiInputOutputType;
            }
            catch (Exception ex)
            {
                if (importedFromFile) return null;
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiRegexError(moduleApiInputOutputType.Id, ex.InnerException.ToString());
            }

        }

        public async Task<List<ModuleApiInputOutputType>> GetApiInputOutputTypeListAsync(int apiId)
        {
            _logger.LogInformation($"Starting GetApiInputOutputTypeListAsync: apiId: {apiId}");

            var result = await context.ModuleApiInputOutputTypes.Include(a => a.Bank).Include(a => a.ModuleApi).Where(a => a.ModuleApi.Id == apiId).OrderByDescending(x => x.UpdatedAt).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"ApiInputOutputTypeListAsync Fetched successfully: apiId: {apiId}");

            return result;
        }

        public async Task UpdateApiInputOutputTypeAsync(int apiId, ApiInputOutputTypeUpdateModel apiInputOutputTypeUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateApiInputOutputTypeAsync: apiId: {apiId}, apiInputOutputTypeUpdateModel : {apiInputOutputTypeUpdateModel?.ToSafeJson()}");

            var moduleApi = await context.ModuleApis
                .Where(m => m.Id == apiId).FirstOrDefaultAsync();

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(apiId);

            var apiInputOutputType = await context.ModuleApiInputOutputTypes
                .Include(x => x.ModuleApi)
                .Include(x => x.Bank)
                .Where(m =>
                            m.Bank.Id == apiInputOutputTypeUpdateModel.BankId
                            && m.ModuleApi.Id == apiId
                            && m.IsOutput == apiInputOutputTypeUpdateModel.IsOutput
                            && m.Id != apiInputOutputTypeUpdateModel.Id
                            ).FirstOrDefaultAsync();

            var bank = await context.Banks.Where(m => m.Id == apiInputOutputTypeUpdateModel.BankId).FirstOrDefaultAsync();
            if (bank == null)
                throw _moduleApiExceptionFactory.BankNotFound(apiInputOutputTypeUpdateModel.BankId.ToString());

            if (apiInputOutputType != null)
                throw _apiInputOutputTypeExceptionFactory.DuplicateInputOutputType(bank.Name, apiInputOutputType.Id.ToString());

            _logger.LogInformation($"apiInputOutputType founded . apiInputOutputType : {apiInputOutputType?.ToSafeJson()}");
            _logger.LogInformation($"bank founded . bank : {bank?.ToSafeJson()}");

            var toBeModified = await context.ModuleApiInputOutputTypes
                .Include(x => x.ModuleApi)
                .Where(m => m.Id == apiInputOutputTypeUpdateModel.Id).FirstOrDefaultAsync();

            if (toBeModified == null)
                throw _apiInputOutputTypeExceptionFactory.ApiInputOutputTypeNotFound(apiInputOutputTypeUpdateModel.Id);

            _logger.LogInformation($"Compiling CS code for inputOutputTypeId: {apiInputOutputTypeUpdateModel?.Id}, isOutput: {apiInputOutputTypeUpdateModel?.IsOutput}");

            var compileResult = apiInputOutputTypeUpdateModel.Cs.ToSafeDll(_mediatorsSettingOption.DllsForCompile, apiInputOutputTypeUpdateModel.IsOutput);
            if (compileResult.hasError)
                throw _moduleApiExceptionFactory.InputTypeCompileError(compileResult.errors.ToString());

            _logger.LogInformation($"CS code compiled successfully for inputOutputTypeId: {apiInputOutputTypeUpdateModel?.Id}");

            toBeModified.Cs = apiInputOutputTypeUpdateModel.Cs;
            toBeModified.Dll = compileResult.dll;
            toBeModified.Description = apiInputOutputTypeUpdateModel.Description;
            toBeModified.Bank = bank;
            toBeModified.IsOutput = apiInputOutputTypeUpdateModel.IsOutput;
            toBeModified.IsActive = apiInputOutputTypeUpdateModel.IsActive;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"InputOutputType updated successfully: inputOutputTypeId: {apiInputOutputTypeUpdateModel.Id}, apiId: {apiId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await RemoveApiInputOutputTypeCacheKeyes(toBeModified);
            }
        }

        public async Task<bool> BulkUpdateInputOutputEnabledFieldAsync(int moduleApiId, IEnumerable<Guid> inputOutputIds, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateInputOutputEnabledFieldAsync: moduleApiId: {moduleApiId}, enabled: {enabled}, inputOutputIds : {inputOutputIds?.ToSafeJson()}");

            ModuleApi moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"moduleApi founded . moduleApi : {moduleApi.ToSafeJson()}");

            var apiInputOutputTypes = await context.ModuleApiInputOutputTypes
                .Include(x => x.ModuleApi)
                .Where(x => x.ModuleApi.Id == moduleApiId && inputOutputIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (apiInputOutputTypes == null || !apiInputOutputTypes.Any())
                throw new ArgumentException("Not any inpust/outputs associated to the given ids and moduleApiId were found");

            if (apiInputOutputTypes.Count < inputOutputIds.Count())
                throw new ArgumentException("Some of the requested inputs/outputs associated to the given ids and moduleApiId not found.");

            _logger.LogInformation($"ApiInputOutputTypes founded for update operation . apiInputOutputTypes : {apiInputOutputTypes.ToSafeJson()}");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<ModuleApiInputOutputType, Guid, bool>(context, inputOutputIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                _logger.LogInformation($"Bulk update completed: moduleApiId: {moduleApiId}, updated count: {apiInputOutputTypes.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                List<Task> cacheTasks = new();

                foreach (var item in apiInputOutputTypes)
                {
                    cacheTasks.Add(RemoveApiInputOutputTypeCacheKeyes(item));
                }

                try
                {
                    await Task.WhenAll(cacheTasks);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "error while bulk deleting module api inputs/outputs caches.");
                    throw;
                }
            }

            return result;
        }

        public async Task DeleteApiInputOutputTypeAsync(int apiId, Guid apiInputOutputTypeId)
        {
            _logger.LogInformation($"Starting DeleteApiInputOutputTypeAsync: apiId: {apiId}, inputOutputTypeId: {apiInputOutputTypeId}");

            var apiInputOutputType = await context.ModuleApiInputOutputTypes
                .Include(a => a.ModuleApi)
                .FirstOrDefaultAsync(m => m.ModuleApi.Id == apiId && m.Id == apiInputOutputTypeId);

            if (apiInputOutputType == null)
                throw _apiInputOutputTypeExceptionFactory.ApiInputOutputTypeNotFound(apiInputOutputTypeId);

            _logger.LogInformation($"ApiInputOutputType founded for Deletation operation . apiInputOutputType : {apiInputOutputType.ToSafeJson()}");

            try
            {
                context.ModuleApiInputOutputTypes.Remove(apiInputOutputType);
                _logger.LogInformation($"InputOutputType marked for deletion: inputOutputTypeId: {apiInputOutputTypeId}");

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"InputOutputType deleted successfully: inputOutputTypeId: {apiInputOutputTypeId}, apiId: {apiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await RemoveApiInputOutputTypeCacheKeyes(apiInputOutputType);
                }

            }
            catch (DbUpdateException ex)
            {
                throw _apiInputOutputTypeExceptionFactory.InvalidApiInputOutputTypeDelete(apiId, apiInputOutputTypeId);
            }
        }

        public async Task<bool> ClearModuleApiCacheById(int moduleApiId)
        {
            _logger.LogInformation($"Starting ClearModuleApiCacheById: moduleApiId: {moduleApiId}");

            var dbModel = await context.ModuleApis.FirstOrDefaultAsync(f => f.Id == moduleApiId);
            if (dbModel != null)
                await cacheService.RemoveModuleApiAsync(dbModel.ModuleId, new ModuleApiModel { Id = dbModel.Id, ApiUrl = dbModel.ApiUrl });

            _logger.LogInformation($"{nameof(ClearModuleApiCacheById)} finished successfully.");

            return true;
        }


        private async Task RemoveApiInputOutputTypeCacheKeyes(ModuleApiInputOutputType apiInputType)
        {
            await cacheService.RemoveModuleApiAsync(apiInputType.ModuleApi.ModuleId, new ModuleApiModel { Id = apiInputType.ModuleApi.Id, ApiUrl = apiInputType.ModuleApi.ApiUrl });
        }

        public async Task<ModuleApiCacheItem> AddApiCacheItemAsync(ModuleApiCacheItemCreateModel moduleApiCacheItemCreateModel, int moduleApiId, bool importedFromFile, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting AddApiCacheItemAsync: moduleApiId: {moduleApiId}, moduleApiCacheItemCreateModel : {moduleApiCacheItemCreateModel?.ToSafeJson()}, importedFromFile: {importedFromFile}, flushRedis: {flushRedis}");

            var moduleApi = await context.ModuleApis.Where(m => m.Id == moduleApiId).FirstOrDefaultAsync();
            if (moduleApi == null)
            {
                if (importedFromFile) return null;
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);
            }

            _logger.LogInformation($"ModuleApi founded . moduleApi : {moduleApi.ToSafeInt()}");

            var moduleApiCacheItems = await context.ModuleApiCacheItems.Where(m => m.ModuleApi.Id == moduleApi.Id && m.InputSelectorString == moduleApiCacheItemCreateModel.InputSelectorString).FirstOrDefaultAsync();
            if (moduleApiCacheItems != null)
            {
                if (importedFromFile) return null;
                throw _moduleApicacheItemExceptionFactory.DuplicateCacheItem(moduleApiCacheItems.InputSelectorString, moduleApiCacheItems.Id.ToString());
            }

            var moduleApiCacheItem = new ModuleApiCacheItem();

            try
            {
                moduleApiCacheItem.ModuleApiId = moduleApiId;
                moduleApiCacheItem.InputSelectorString = moduleApiCacheItemCreateModel.InputSelectorString;
                context.ModuleApiCacheItems.Add(moduleApiCacheItem);

                _logger.LogInformation($"CacheItem added to context: moduleApiId: {moduleApiId}");

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"CacheItem saved successfully: cacheItemId: {moduleApiCacheItem.Id}, moduleApiId: {moduleApiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    moduleApiCacheItem.ModuleApi = moduleApi;

                    if (flushRedis)
                        await RemoveApiCacheItemCacheKeyes(moduleApiCacheItem);
                }

                return moduleApiCacheItem;
            }
            catch (Exception ex)
            {
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiRegexError(moduleApiCacheItem.Id, ex.InnerException.ToString());
            }
        }

        public async Task<List<ModuleApiCacheItem>> GetApiCacheItemAsync(int apiId)
        {
            _logger.LogInformation($"Starting GetApiCacheItemAsync: apiId: {apiId}");

            var result = await context.ModuleApiCacheItems.Include(a => a.ModuleApi).Where(a => a.ModuleApi.Id == apiId).OrderByDescending(x => x.UpdatedAt).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"ApiCacheItemsAsync Fetched successfully: apiId: {apiId} , Item count : {result.Count}");

            return result;
        }

        public async Task UpdateApiCacheItemAsync(int apiId, ModuleApiCacheItemUpdateModel moduleApiCacheItemUpdateModel)
        {
            _logger.LogInformation($"Starting UpdateApiCacheItemAsync: apiId: {apiId}, moduleApiCacheItemUpdateModel : {moduleApiCacheItemUpdateModel?.ToSafeJson()}");

            var moduleApi = await context.ModuleApis
                .Where(m => m.Id == apiId).FirstOrDefaultAsync();

            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(apiId);

            _logger.LogInformation($"ModuleApi founded . moduleApi : {moduleApi.ToSafeInt()}");


            var apiCacheItem = await context.ModuleApiCacheItems
                .Include(x => x.ModuleApi)
                .Where(m => m.ModuleApi.Id == apiId
                            && m.Id != moduleApiCacheItemUpdateModel.Id
                            && m.InputSelectorString == moduleApiCacheItemUpdateModel.InputSelectorString
                            ).FirstOrDefaultAsync();

            if (apiCacheItem != null)
                throw _moduleApicacheItemExceptionFactory.DuplicateCacheItem(apiCacheItem.InputSelectorString, apiCacheItem.Id.ToString());

            var toBeModified = await context.ModuleApiCacheItems
              .Include(x => x.ModuleApi)
              .Where(m => m.Id == moduleApiCacheItemUpdateModel.Id).FirstOrDefaultAsync();

            if (toBeModified == null)
                throw _moduleApicacheItemExceptionFactory.ApiCacheItemNotFound(moduleApiCacheItemUpdateModel.Id);

            _logger.LogDebug($"ModuleApiCacheItems founded successfully for Update operation . toBeModified : {toBeModified.ToSafeJson()} ");

            try
            {
                toBeModified.InputSelectorString = moduleApiCacheItemUpdateModel.InputSelectorString;

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"CacheItem updated successfully: cacheItemId: {toBeModified.Id}, apiId: {apiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await RemoveApiCacheItemCacheKeyes(toBeModified);
                }
            }
            catch (Exception ex)
            {
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiRegexError(apiCacheItem.Id, ex.InnerException.ToString());
            }
        }

        public async Task DeleteApiCacheItemAsync(int apiId, Guid apiCacheItemId)
        {
            _logger.LogInformation($"Starting DeleteApiCacheItemAsync: apiId: {apiId}, apiCacheItemId: {apiCacheItemId}");

            var apiCacheItem = await context.ModuleApiCacheItems
                .Include(a => a.ModuleApi)
                .FirstOrDefaultAsync(m => m.ModuleApi.Id == apiId && m.Id == apiCacheItemId);

            if (apiCacheItem == null)
                throw _moduleApicacheItemExceptionFactory.ApiCacheItemNotFound(apiCacheItemId);

            _logger.LogDebug($"ApiCacheItem founded for Delete operation . apiCacheItem : {apiCacheItem.ToSafeJson()}");

            try
            {
                context.ModuleApiCacheItems.Remove(apiCacheItem);

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"CacheItem deleted successfully: cacheItemId: {apiCacheItemId}, apiId: {apiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await RemoveApiCacheItemCacheKeyes(apiCacheItem);
                }
            }
            catch (DbUpdateException ex)
            {
                throw _moduleApicacheItemExceptionFactory.InvalidApiCacheItemDelete(apiId, apiCacheItemId);
            }
        }

        private async Task RemoveApiCacheItemCacheKeyes(ModuleApiCacheItem apiCacheItem)
        {
            await cacheService.RemoveModuleApiAsync(apiCacheItem.ModuleApi.ModuleId, new ModuleApiModel { Id = apiCacheItem.ModuleApi.Id, ApiUrl = apiCacheItem.ModuleApi.ApiUrl });
        }

        public async Task CheckModuleApiStepsFromImportAsync(List<ModuleApiStepImportModel> moduleApiStep, ModuleApi moduleApi)
        {
            _logger.LogInformation($"Starting CheckModuleApiStepsFromImportAsync: moduleApiId: {moduleApi?.Id}, importStepsCount: {moduleApiStep?.Count ?? 0}");
            _logger.LogDebug ($"Starting CheckModuleApiStepsFromImportAsync: moduleApi : {moduleApi?.ToSafeJson()} , moduleApiStep : {moduleApiStep?.ToSafeJson()}");

            var moduleApiSteps = await context.ModuleApiSteps.Include(p => p.Mediator).Where(s => s.ModuleApi.Id == moduleApi.Id).ToListAsync();

            _logger.LogDebug($"Existing ModuleApiSteps found. moduleApiSteps : {moduleApiSteps?.ToSafeJson()}");

            List<ModuleApiStep> lst = moduleApiSteps.Where(s => !moduleApiStep.Any(p => p.MediatorId == s.Mediator.Id && moduleApi.Id == s.ModuleApi.Id && moduleApi.OperationId == s.ModuleApi.OperationId)).ToList();

            _logger.LogInformation($"Steps to be deleted: count: {lst?.Count ?? 0}, moduleApiId: {moduleApi.Id}");

            foreach (var item in lst)
                await DeleteModuleApiStepAsync(item.Id, false);

            _logger.LogInformation($"CheckModuleApiStepsFromImportAsync completed: moduleApiId: {moduleApi.Id}");
        }


        public async Task<List<ModuleApiProp>> GetModuleApiProps(int moduleApiId)
        {
            _logger.LogInformation($"Starting GetModuleApiProps: moduleApiId: {moduleApiId}");

            var props = await context.ModuleApiProps.Where(m => m.ModuleApi.Id == moduleApiId).ToListAsync();

            if (props != null && props.Any())
                _logger.LogInformation($"ModuleApiProps fetched successfully: moduleApiId: {moduleApiId}");

            return props;
        }

        public async Task AddModuleApiProp(int moduleApiId, ModuleApiProp moduleApiProp, int userId)
        {
            _logger.LogInformation($"Starting AddModuleApiProp: moduleApiId: {moduleApiId}, moduleApiProp : {moduleApiProp?.ToSafeJson()}, userId: {userId}");

            var moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);
            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"moduleApi founded . moduleApi : {moduleApi.ToSafeJson()}");

            var moduleApiExist = await context.ModuleApiProps.Include(m => m.ModuleApi)
                .FirstOrDefaultAsync(m => m.ModuleApi.Id == moduleApiId && m.Name == moduleApiProp.Name);
            //if (moduleApiExist != null)
            //    throw _moduleApiExceptionFactory.ModuleApiPropExists(moduleApiProp.Name);

            if (moduleApiExist == null)
            {
                moduleApiProp.SetCreateData(userId);
                moduleApiProp.ModuleApi = moduleApi;

                context.ModuleApiProps.Add(moduleApiProp);

                _logger.LogInformation($"ModuleApiProp added to context: propName: {moduleApiProp.Name}, moduleApiId: {moduleApiId}");

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"ModuleApiProp saved successfully: propName: {moduleApiProp.Name}, moduleApiId: {moduleApiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }
                finally
                {
                    await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
                }
            }
            else
            {
                _logger.LogInformation($"ModuleApiProp already exists (skipping): propName: {moduleApiProp.Name}, moduleApiId: {moduleApiId}");
            }
        }

        public async Task UpdateModuleApiProp(ModuleApiProp moduleApiProp, int userId)
        {
            _logger.LogInformation($"Starting UpdateModuleApiProp: moduleApiProp : {moduleApiProp?.ToSafeJson()}, userId: {userId}");

            var currentModuleApiProp = await context.ModuleApiProps.Include(m => m.ModuleApi).FirstOrDefaultAsync(m => m.Id == moduleApiProp.Id);
            if (currentModuleApiProp == null)
                throw _moduleApiExceptionFactory.ModuleApiPropNotFound(moduleApiProp.Id);

            _logger.LogDebug($"ModuleApiProp found for update operation . ModuleApiProps  : {currentModuleApiProp.ToSafeJson()}");

            currentModuleApiProp.SetUpdateData(userId);
            currentModuleApiProp.Name = moduleApiProp.Name;
            currentModuleApiProp.DefaultValue = moduleApiProp.DefaultValue;
            currentModuleApiProp.Description = moduleApiProp.Description;

            _logger.LogInformation($"ModuleApiProp updated in context: ModuleApiPropId: {currentModuleApiProp.Id}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiProp saved successfully: ModuleApiPropId: {currentModuleApiProp.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(currentModuleApiProp.ModuleApi.ModuleId);
            }
        }

        public async Task DeleteModuleApiProp(Guid propId, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting DeleteModuleApiProp: propId: {propId}, flushRedis: {flushRedis}");

            var currentModuleApiProp = await context.ModuleApiProps.Include(m => m.ModuleApi).FirstOrDefaultAsync(m => m.Id == propId);
            if (currentModuleApiProp == null)
                throw _moduleApiExceptionFactory.ModuleApiPropNotFound(propId);

            _logger.LogDebug($"ModuleApiProp found for deletion. currentModuleApiProp : {currentModuleApiProp.ToSafeJson()}");

            context.Remove(currentModuleApiProp);

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiProp deleted successfully: propId: {propId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                if (flushRedis)
                    await cacheService.RemoveModuleApiAsync(currentModuleApiProp.ModuleApi.ModuleId);
            }
        }

        public async Task<List<ModuleApiStepPropMapping>> GetModuleApiPropMappings(int moduleApiId, Guid apiStepId)
        {
            _logger.LogInformation($"Starting GetModuleApiPropMappings: moduleApiId: {moduleApiId}, apiStepId: {apiStepId}");

            var mappings = await context.ModuleApiStepPropMappings
                .Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .Where(m => m.ModuleApiStep.Id == apiStepId && m.ModuleApiStep.ModuleApi.Id == moduleApiId).ToListAsync();

            if (mappings != null && mappings.Any())
                _logger.LogDebug($"ModuleApiPropMappings fetched successfully: moduleApiId: {moduleApiId}, apiStepId: {apiStepId} , fetched items count : {mappings.ToSafeJson()}");

            return mappings;
        }

        public async Task<ModuleApiStepPropMapping> AddModuleApiPropMapping(int moduleApiId, ModuleApiStepPropMapping moduleApiPropMapping, Guid? moduleApiStepId,
			Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, int userId, List<int> recordStepData , LogState requestBodyLogState , LogState responseBodyLogState)
        {
            _logger.LogInformation($"Starting AddModuleApiPropMapping: moduleApiId: {moduleApiId} , operationKind: {operationKind}, moduleApiPropMapping : {moduleApiPropMapping?.ToSafeJson()} , userId: {userId}");

            var moduleApi = await context.ModuleApis.Include(m => m.ModuleApiSteps).FirstOrDefaultAsync(m => m.Id == moduleApiId);
            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogInformation($"ModuleApi found: moduleApiId: {moduleApiId}");

            ModuleApiStep moduleApiStep;
            if (moduleApiStepId.HasValue && moduleApiStepId.Value != Guid.Empty)
            {
                moduleApiStep = await context.ModuleApiSteps.Include(m => m.ModuleApiStepPropMappings).FirstOrDefaultAsync(m => m.Id == moduleApiStepId);
                _logger.LogDebug($"Using existing ModuleApiStep: moduleApiStep: {moduleApiStep?.ToSafeJson()}");
            }
            else
            {
                _logger.LogInformation($"Creating new ModuleApiStep for PropMapper");

                var mediator = await context.Mediators.Where(m => m.NameSpace == mediatorPropMapperNameSpace)
                    .OrderByDescending(m => m.Version).FirstOrDefaultAsync();
                if (mediator == null)
                    throw _moduleApiExceptionFactory.MediatorNotFound(mediatorPropMapperNameSpace);

                _logger.LogInformation($"Mediator found for PropMapper: mediatorId: {mediator.Id}, namespace: {mediator.NameSpace}");

                moduleApiStep = new ModuleApiStep
                {
                    Name = string.IsNullOrWhiteSpace(moduleApiStepName) ? mediator.Name : moduleApiStepName,
                    NameSpace = mediator.NameSpace,
                    Zone = mediator.Zone,
                    Reversible = mediator.Reversible,
                    Step = moduleApi.ModuleApiSteps.Any(m => m.OperationKind == operationKind) ? (moduleApi.ModuleApiSteps.Where(m => m.OperationKind == operationKind).Max(m => m.Step) + 1) : 0,
                    Mediator = mediator,
                    ModuleApi = moduleApi,
                    RequestTimeout = mediator.RequestTimeout,
                    SkipProviderErrors = mediator.SkipProviderErrors,
                    UseSimulator = false,
                    PersistEndpointReq = false,
                    IsIgnoreCookie = false,
                    MediatorStepKind = MediatorStepKind.AutoServicePropMapping,
                    StepRunningKind = StepRunningKind.Sync,
                    IsActive = true,
                    UsingVersion = mediator.UsingVersion,
                    ParentStepId = parentStepId,
                    OperationKind = operationKind,
                    RecordStepData = ListIntToStringConverter(recordStepData),
                    IsServiceLevelTransaction = false,
                    ModuleApiStepPropMappings = new List<ModuleApiStepPropMapping>(),
                    RequestBodyLogState = requestBodyLogState,
                    ResponseBodyLogState = responseBodyLogState,
                };
                moduleApiStep.SetCreateData(userId);
                context.ModuleApiSteps.Add(moduleApiStep);

                _logger.LogInformation($"New ModuleApiStep created into the context: name: {moduleApiStep.Name}, step: {moduleApiStep.Step}, operationKind: {operationKind}");

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"New ModuleApiStep saved successfully. moduleApiId : {moduleApiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError");
                    throw;
                }


            }

            var propMapping = new ModuleApiStepPropMapping
            {
                PropName = moduleApiPropMapping.PropName,
                PropValuePaths = moduleApiPropMapping.PropValuePaths,
                ValuePlace = moduleApiPropMapping.ValuePlace,
                ContentType = moduleApiPropMapping.ContentType,
                ModuleApiStep = moduleApiStep
                //ModuleApiStep = moduleApiStep,
                //ModuleApiStepId = moduleApiStep.Id
            };
            propMapping.SetCreateData(userId);

            context.ModuleApiStepPropMappings.Add(propMapping);

            _logger.LogInformation($"ModuleApiStepPropMapping created into the context: propName: {propMapping.PropName}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiStepPropMapping saved successfully: propName: {propMapping.PropName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
            }


            return propMapping;
        }


        public async Task<ModuleApiStepPropMapping> UpdateModuleApiPropMapping(ModuleApiStepPropMapping moduleApiPropMapping, int userId)
        {
            _logger.LogInformation($"Starting UpdateModuleApiPropMapping. moduleApiPropMapping: {moduleApiPropMapping?.ToSafeJson()}, userId: {userId}");

            var currentModuleApiStepPropMapping = await context.ModuleApiStepPropMappings.Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .FirstOrDefaultAsync(m => m.Id == moduleApiPropMapping.Id);
            if (currentModuleApiStepPropMapping == null)
                throw _moduleApiExceptionFactory.ModuleApiStepPropMappingNotFound(moduleApiPropMapping.Id);

            _logger.LogDebug($"ModuleApiStepPropMapping found: currentModuleApiStepPropMapping: {currentModuleApiStepPropMapping.ToSafeJson()}");

            currentModuleApiStepPropMapping.PropName = moduleApiPropMapping.PropName;
            currentModuleApiStepPropMapping.ValuePlace = moduleApiPropMapping.ValuePlace;
            currentModuleApiStepPropMapping.PropValuePaths = moduleApiPropMapping.PropValuePaths;
            currentModuleApiStepPropMapping.ContentType = moduleApiPropMapping.ContentType;
            currentModuleApiStepPropMapping.SetUpdateData(userId);

            _logger.LogInformation($"ModuleApiStepPropMapping updated in context: mappingId: {moduleApiPropMapping.Id}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiStepPropMapping saved successfully: mappingId: {moduleApiPropMapping.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(currentModuleApiStepPropMapping.ModuleApiStep.ModuleApi.ModuleId);
            }
            return currentModuleApiStepPropMapping;
        }

        public async Task DeleteModuleApiPropMapping(Guid propId, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting DeleteModuleApiPropMapping: propId: {propId}, flushRedis: {flushRedis}");

            var currentModuleApiStepPropMapping = await context.ModuleApiStepPropMappings.Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .FirstOrDefaultAsync(m => m.Id == propId);
            if (currentModuleApiStepPropMapping == null)
                throw _moduleApiExceptionFactory.ModuleApiStepPropMappingNotFound(propId);

            _logger.LogDebug($"ModuleApiStepPropMapping found for deletation: currentModuleApiStepPropMapping: {currentModuleApiStepPropMapping.ToSafeJson()}");

            context.Remove(currentModuleApiStepPropMapping);

            _logger.LogInformation($"ModuleApiStepPropMapping removed from context: propId: {propId}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiStepPropMapping deleted successfully: propId: {propId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                if (flushRedis)
                    await cacheService.RemoveModuleApiAsync(currentModuleApiStepPropMapping.ModuleApiStep.ModuleApi.ModuleId);
            }
        }

        public async Task<ModuleApiStepDataMapping> GetModuleApiDataMapping(int moduleApiId, Guid apiStepId)
        {
            _logger.LogInformation($"Starting GetModuleApiDataMapping: moduleApiId: {moduleApiId}, apiStepId: {apiStepId}");

            var result =  await context.ModuleApiStepDataMapping
                .Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .Where(m => m.ModuleApiStep.Id == apiStepId && m.ModuleApiStep.ModuleApi.Id == moduleApiId)
                .Select(s => new ModuleApiStepDataMapping
                {
                    Id = s.Id,
                    MappingArea = s.MappingArea,
                    ModuleApiStepId = s.ModuleApiStepId,
                    Content = s.Content ?? null,
                    ContentArray = s.ContentArray ?? null,
                    ContentType = s.ContentType ?? null,
                    Headers = s.Headers,
                    HttpStatusCode = s.HttpStatusCode,
                    ModuleApiStep = s.ModuleApiStep,
                    MergeContent = s.MergeContent
                }).FirstOrDefaultAsync();

            if (result != null)
                _logger.LogDebug($"ModuleApiStepDataMapping found . result : {result.ToSafeJson()}");

            return result;
        }

        public async Task<ModuleApiStepDataMapping> SaveModuleApiDataMapping(int moduleApiId, ModuleApiStepDataMapping moduleApiDataMapping, Guid? moduleApiStepId,
            Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, string moduleApiStepAddress,
			string moduleApiStepRequestQueue, string moduleApiStepResponseQueue, int userId, List<int> recordStepData , LogState requestBodyLogState , LogState responseBodyLogState)
        {
            _logger.LogInformation($"Starting SaveModuleApiDataMapping: moduleApiId: {moduleApiId}, operationKind: {operationKind} , moduleApiDataMapping: {moduleApiDataMapping?.ToSafeJson()}");

            var moduleApi = await context.ModuleApis.Include(m => m.ModuleApiSteps).FirstOrDefaultAsync(m => m.Id == moduleApiId);


            try
            {
                if (moduleApi == null)
                    throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

                _logger.LogDebug($"ModuleApi found: moduleApi: {moduleApi.ToSafeJson()}");

                ModuleApiStep moduleApiStep;
                if (moduleApiStepId.HasValue)
                {
                    moduleApiStep = await context.ModuleApiSteps.Include(m => m.ModuleApiStepDataMapping).FirstOrDefaultAsync(m => m.Id == moduleApiStepId.Value);

                    _logger.LogDebug($"Updating existing ModuleApiStep: moduleApiStep : {moduleApiStep?.ToSafeJson()}");

                    moduleApiStep.SetUpdateData(userId);
                    //moduleApiStep.ModuleApiStepDataMapping = moduleApiDataMapping;
                    //moduleApiStep.Name = moduleApiStepName;
                    //moduleApiStep.AttachPath = moduleApiStepAddress;

                    if (moduleApiStep?.ModuleApiStepDataMapping != null)
                    {
                        _logger.LogInformation($"Updating existing ModuleApiStepDataMapping for stepId: {moduleApiStepId.Value}");

                        moduleApiStep.ModuleApiStepDataMapping.Content = moduleApiDataMapping.Content;
                        moduleApiStep.ModuleApiStepDataMapping.Headers = moduleApiDataMapping.Headers;
                        moduleApiStep.ModuleApiStepDataMapping.ContentArray = moduleApiDataMapping.ContentArray;
                        moduleApiStep.ModuleApiStepDataMapping.ContentType = moduleApiDataMapping.ContentType;
                        moduleApiStep.ModuleApiStepDataMapping.HttpStatusCode = moduleApiDataMapping.HttpStatusCode;
                        moduleApiStep.ModuleApiStepDataMapping.MappingArea = moduleApiDataMapping.MappingArea;
                        moduleApiStep.ModuleApiStepDataMapping.MergeContent = moduleApiDataMapping.MergeContent;

                        //var moduleApiDataMappingdb = await context.ModuleApiStepDataMapping.FirstOrDefaultAsync(m => m.Id == moduleApiStepId.Value);
                        moduleApiDataMapping.SetUpdateData(userId);
                        await context.SaveChangesAsync(true);

                        _logger.LogInformation($"ModuleApiStepDataMapping updated successfully for stepId: {moduleApiStepId.Value}");

                        moduleApiDataMapping.ModuleApiStep = moduleApiStep;
                    }
                    else
                    {
                        _logger.LogInformation($"Creating new ModuleApiStepDataMapping for existing stepId: {moduleApiStepId.Value}");

                        moduleApiDataMapping.ModuleApiStep = moduleApiStep;
                        context.ModuleApiStepDataMapping.Add(moduleApiDataMapping);
                        await context.SaveChangesAsync(true);

                        _logger.LogInformation($"New ModuleApiStepDataMapping created for stepId: {moduleApiStepId.Value}");
                    }
                }
                else
                {
                    _logger.LogInformation($"Creating new ModuleApiStep for DataMapping");

                    var mediator = await context.Mediators.Where(m => m.NameSpace == mediatorDataMapperNameSpace)
                        .OrderByDescending(m => m.Version).FirstOrDefaultAsync();
                    if (mediator == null)
                        throw _moduleApiExceptionFactory.MediatorNotFound(mediatorPropMapperNameSpace);

                    _logger.LogInformation($"Mediator found for DataMapping: mediatorId: {mediator.Id}");

                    moduleApiStep = new ModuleApiStep
                    {
                        Name = string.IsNullOrWhiteSpace(moduleApiStepName) ? mediator.Name : moduleApiStepName,
                        NameSpace = mediator.NameSpace,
                        AttachPath = moduleApiStepAddress,
                        RequestQueue = moduleApiStepRequestQueue,
                        ResponseQueue = moduleApiStepResponseQueue,
                        Zone = mediator.Zone,
                        Reversible = mediator.Reversible,
                        Step = moduleApi.ModuleApiSteps.Any(m => m.OperationKind == operationKind) ? (moduleApi.ModuleApiSteps.Where(m => m.OperationKind == operationKind).Max(m => m.Step) + 1) : 0,
                        Mediator = mediator,
                        ModuleApi = moduleApi,
                        RequestTimeout = mediator.RequestTimeout,
                        SkipProviderErrors = mediator.SkipProviderErrors,
                        UseSimulator = false,
                        PersistEndpointReq = false,
                        IsIgnoreCookie = false,
                        MediatorStepKind = MediatorStepKind.AutoServiceDataMapping,
                        StepRunningKind = StepRunningKind.Sync,
                        IsActive = true,
                        UsingVersion = mediator.UsingVersion,
                        ParentStepId = parentStepId,
                        OperationKind = operationKind,
                        RecordStepData = ListIntToStringConverter(recordStepData),
                        IsServiceLevelTransaction = false,
                        RequestBodyLogState = requestBodyLogState,
                        ResponseBodyLogState = responseBodyLogState,
                        ModuleApiStepPropMappings = new List<ModuleApiStepPropMapping>()
                    };

                    moduleApiStep.SetCreateData(userId);
                    context.ModuleApiSteps.Add(moduleApiStep);
                    await context.SaveChangesAsync(true);

                    _logger.LogInformation($"New ModuleApiStep created and saved: name: {moduleApiStep.Name}, step: {moduleApiStep.Step}");

                    moduleApiDataMapping.ModuleApiStep = moduleApiStep;
                    moduleApiDataMapping.SetCreateData(userId);
                    context.ModuleApiStepDataMapping.Add(moduleApiDataMapping);
                    await context.SaveChangesAsync(true);

                    _logger.LogInformation($"New ModuleApiStepDataMapping created and saved for new stepId: {moduleApiStep.Id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
            }

            return moduleApiDataMapping;
        }

        public async Task<List<ModuleApiStepDecision>> GetModuleApiDecisionMappings(int moduleApiId, Guid apiStepId)
        {
            _logger.LogInformation($"Starting GetModuleApiDecisionMappings: moduleApiId: {moduleApiId}, apiStepId: {apiStepId}");

            var result =  await context.ModuleApiStepDecisions
                .Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .Where(m => m.ModuleApiStep.Id == apiStepId && m.ModuleApiStep.ModuleApi.Id == moduleApiId).OrderBy(m => m.Index).ToListAsync();

            if (result != null && result.Any())
                _logger.LogDebug($"GetModuleApiDecisionMappings Fetched successfully . moduleApiId: {moduleApiId}, apiStepId: {apiStepId} , fetched items count : {result.ToSafeJson()}");

            return result;
        }

        public async Task<ModuleApiStepDecision> AddModuleApiDecisionMapping(int moduleApiId, ModuleApiStepDecision moduleApiDecisionMapping, Guid? moduleApiStepId,
			Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, int userId, List<int> recordStepData , 
			LogState requestBodyLogState , LogState responseBodyLogState)
        {
            _logger.LogInformation($"Starting AddModuleApiDecisionMapping: moduleApiId: {moduleApiId}, operationKind: {operationKind} , moduleApiDecisionMapping : {moduleApiDecisionMapping?.ToSafeJson()}");

            var moduleApi = await context.ModuleApis.Include(m => m.ModuleApiSteps).FirstOrDefaultAsync(m => m.Id == moduleApiId);
            if (moduleApi == null)
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);

            _logger.LogDebug($"ModuleApi found: moduleApiId: {moduleApi.ToSafeJson()}");

            ModuleApiStepDecision apiStepDecision;

            ModuleApiStep moduleApiStep;
            if (moduleApiStepId.HasValue && moduleApiStepId.Value != Guid.Empty)
            {
                moduleApiStep = await context.ModuleApiSteps.Include(m => m.ModuleApiStepDecisions).FirstOrDefaultAsync(m => m.Id == moduleApiStepId.Value);

                _logger.LogDebug($"Using existing ModuleApiStep: moduleApiStep: {moduleApiStep?.ToSafeJson()}");

                moduleApiDecisionMapping.SetUpdateData(userId);
                moduleApiDecisionMapping.SetCreateData(userId);
                moduleApiDecisionMapping.ModuleApiStep = moduleApiStep;
                //context.ModuleApiStepDecisions.Add(moduleApiDecisionMapping);
                //moduleApiStep.Name = moduleApiStepName;

                //var indx = moduleApiStep.ModuleApiStepDecisions.Max(m => m.Index);
                //decisionMapping.Index = indx + 1;
                //await context.SaveChangesAsync(true);

                _logger.LogInformation($"ModuleApiStep retrieved: stepId: {moduleApiStep.Id}");
            }
            else
            {
                _logger.LogInformation($"Creating new ModuleApiStep for DecisionMapping");

                var mediator = await context.Mediators.Where(m => m.NameSpace == mediatoDecisionNameSpace)
                    .OrderByDescending(m => m.Version).FirstOrDefaultAsync();
                if (mediator == null)
                    throw _moduleApiExceptionFactory.MediatorNotFound(mediatoDecisionNameSpace);

                _logger.LogInformation($"Mediator found for DecisionMapping. mediator : {mediator.ToSafeJson()}");

                moduleApiStep = new ModuleApiStep()
                {
                    Name = string.IsNullOrWhiteSpace(moduleApiStepName) ? mediator.Name : moduleApiStepName,
                    NameSpace = mediator.NameSpace,
                    Zone = mediator.Zone,
                    Reversible = mediator.Reversible,
                    Step = moduleApi.ModuleApiSteps.Any(m => m.OperationKind == operationKind) ? (moduleApi.ModuleApiSteps.Where(m => m.OperationKind == operationKind).Max(m => m.Step) + 1) : 0,
                    Mediator = mediator,
                    ModuleApi = moduleApi,
                    RequestTimeout = mediator.RequestTimeout,
                    SkipProviderErrors = mediator.SkipProviderErrors,
                    UseSimulator = false,
                    PersistEndpointReq = false,
                    IsIgnoreCookie = false,
                    MediatorStepKind = MediatorStepKind.AutoServiceDecision,
                    StepRunningKind = StepRunningKind.Sync,
                    IsActive = true,
                    UsingVersion = mediator.UsingVersion,
                    ParentStepId = parentStepId,
                    OperationKind = operationKind,
                    RecordStepData = ListIntToStringConverter(recordStepData),
                    IsServiceLevelTransaction = false,
                    ModuleApiStepDecisions = new List<ModuleApiStepDecision>(),
                    RequestBodyLogState = requestBodyLogState ,
                    ResponseBodyLogState = responseBodyLogState
                };
                moduleApiStep.SetCreateData(userId);
                moduleApiStep.SetUpdateData(userId);
                context.ModuleApiSteps.Add(moduleApiStep);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"New ModuleApiStep created and saved : stepId: {moduleApiStep.Id}, name: {moduleApiStep.Name}, step: {moduleApiStep.Step}");
            }

            apiStepDecision = new ModuleApiStepDecision
            {
                Index = moduleApiDecisionMapping.Index,
                GotoIndex = moduleApiDecisionMapping.GotoIndex,
                Value = moduleApiDecisionMapping.Value,
                ContentType = moduleApiDecisionMapping.ContentType,
                Condition = moduleApiDecisionMapping.Condition,
                HttpStatusCode = moduleApiDecisionMapping.HttpStatusCode,
                Response = moduleApiDecisionMapping.Response,
                Parameter = moduleApiDecisionMapping.Parameter,
                ParamType = moduleApiDecisionMapping.ParamType,
                Kind = moduleApiDecisionMapping.Kind,
                ModuleApiStep = moduleApiStep
            };

            apiStepDecision.SetCreateData(userId);
            context.ModuleApiStepDecisions.Add(apiStepDecision);

            _logger.LogInformation($"ModuleApiStepDecision created at context: index: {apiStepDecision.Index}, kind: {apiStepDecision.Kind}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiStepDecision saved successfully for moduleApiId: {moduleApiId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
            }

            return apiStepDecision;
        }

        public async Task<ModuleApiStepDecision> UpdateModuleApiDecisionMapping(ModuleApiStepDecision moduleApiDecisionMapping, int userId)
        {
            _logger.LogInformation($"Starting UpdateModuleApiDecisionMapping: moduleApiDecisionMapping: {moduleApiDecisionMapping.ToSafeJson()}, userId: {userId}");

            var currentModuleApiStepDecisionMapping = await context.ModuleApiStepDecisions.Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi)
                .FirstOrDefaultAsync(m => m.Id == moduleApiDecisionMapping.Id);
            if (currentModuleApiStepDecisionMapping == null)
                throw _moduleApiExceptionFactory.ModuleApiStepDecisionMappingNotFound(moduleApiDecisionMapping.Id);

            _logger.LogDebug($"{nameof(UpdateModuleApiDecisionMapping)} => ModuleApiStepDecision found: decisionId . currentModuleApiStepDecisionMapping : {currentModuleApiStepDecisionMapping.ToSafeJson()}");

            //if (currentModuleApiStepDecisionMapping.Index != moduleApiDecisionMapping.Index)
            //{
            //    var decitions = await context.ModuleApiStepDecisions.Include(m => m.ModuleApiStep)
            //        .Where(m =>
            //        m.ModuleApiStep.Id == currentModuleApiStepDecisionMapping.ModuleApiStep.Id &&
            //        m.Index >= moduleApiDecisionMapping.Index
            //        ).ToListAsync();
            //    foreach (var item in decitions)
            //    {
            //        item.Index++;
            //    }
            //    await context.SaveChangesAsync(true);
            //}

            currentModuleApiStepDecisionMapping.Index = moduleApiDecisionMapping.Index;
            currentModuleApiStepDecisionMapping.Parameter = moduleApiDecisionMapping.Parameter;
            currentModuleApiStepDecisionMapping.ParamType = moduleApiDecisionMapping.ParamType;
            currentModuleApiStepDecisionMapping.Condition = moduleApiDecisionMapping.Condition;
            currentModuleApiStepDecisionMapping.Value = moduleApiDecisionMapping.Value;
            currentModuleApiStepDecisionMapping.Kind = moduleApiDecisionMapping.Kind;
            currentModuleApiStepDecisionMapping.ContentType = moduleApiDecisionMapping.ContentType;
            currentModuleApiStepDecisionMapping.HttpStatusCode = moduleApiDecisionMapping.HttpStatusCode;
            currentModuleApiStepDecisionMapping.Response = moduleApiDecisionMapping.Response;
            currentModuleApiStepDecisionMapping.GotoIndex = moduleApiDecisionMapping.GotoIndex;
            currentModuleApiStepDecisionMapping.MergeContent = moduleApiDecisionMapping.MergeContent;

            currentModuleApiStepDecisionMapping.SetUpdateData(userId);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiStepDecision updated successfully: decisionId: {moduleApiDecisionMapping.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(currentModuleApiStepDecisionMapping.ModuleApiStep.ModuleApi.ModuleId);
            }
            return currentModuleApiStepDecisionMapping;

        }

        public async Task DeleteModuleApiDecisionMapping(Guid decisionMappingId, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting DeleteModuleApiDecisionMapping: decisionMappingId: {decisionMappingId}, flushRedis: {flushRedis}");

            var currentModuleApiProp = await context.ModuleApiStepDecisions.Include(m => m.ModuleApiStep).ThenInclude(m => m.ModuleApi).FirstOrDefaultAsync(m => m.Id == decisionMappingId);
            if (currentModuleApiProp == null)
                throw _moduleApiExceptionFactory.ModuleApiStepDecisionMappingNotFound(decisionMappingId);

            _logger.LogDebug($"ModuleApiStepDecision found fpr deletation . currentModuleApiProp : {currentModuleApiProp.ToSafeJson()}");

            context.Remove(currentModuleApiProp);
            await context.SaveChangesAsync(true);

            _logger.LogInformation($"ModuleApiStepDecision deleted successfully: decisionMappingId: {decisionMappingId}");

            if (flushRedis)
                await cacheService.RemoveModuleApiAsync(currentModuleApiProp.ModuleApiStep.ModuleApi.Id);
        }
        #region ModuleApiStepClient
        public async Task<List<ModuleApiStepClient>> GetModuleApiStepClients(Guid apiStepId)
        {
            _logger.LogInformation($"Starting GetModuleApiStepClients: apiStepId: {apiStepId}");

            var result = await context.ModuleApiStepClients
                //.Include(m => m.ModuleApiStep)
                .Include(m => m.Client).ThenInclude(s => s.Customer)
                .Where(m => m.ModuleApiStepId == apiStepId).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"ModuleApiStepClients fetched successfully: apiStepId: {apiStepId} , fetched items count : {result.Count}");

            return result;
        }


        public async Task AddModuleApiStepClient(Guid moduleApiStepId, int clientId, bool importedFromFile = false, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting AddModuleApiStepClient: moduleApiStepId: {moduleApiStepId}, clientId: {clientId}, importedFromFile: {importedFromFile}, flushRedis: {flushRedis}");

            var moduleApiStep = await context.ModuleApiSteps.
                Include(x => x.ModuleApi).
                FirstOrDefaultAsync(m => m.Id == moduleApiStepId);
            if (moduleApiStep == null)
                throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(moduleApiStepId);

            _logger.LogInformation($"ModuleApiStep found. moduleApiStepId: {moduleApiStepId}, moduleApiId: {moduleApiStep.ModuleApi?.Id}");

            var client = await context.Clients.FirstOrDefaultAsync(m => m.Id == clientId);
            if (client == null)
                throw _clientExceptionFactory.ClientNotFound(clientId);

            _logger.LogInformation($"Client found. client: {client.ToSafeJson()}");

            var prevModuleApiStepClient = await context.ModuleApiStepClients.
                FirstOrDefaultAsync(x => x.ModuleApiStepId == moduleApiStepId && x.ClientId == clientId);
            if (prevModuleApiStepClient != null)
            {
                _logger.LogInformation($"Duplicate ModuleApiStepClient found: moduleApiStepId: {moduleApiStepId}, clientId: {clientId}, importedFromFile: {importedFromFile}");

                if (importedFromFile)
                    return;

                throw _moduleApiStepClientExceptionFactory.DuplicateModuleApiStepClient(moduleApiStepId, clientId);
            }

            try
            {
                context.ModuleApiStepClients.Add(new ModuleApiStepClient
                {
                    ModuleApiStepId = moduleApiStepId,
                    ClientId = clientId
                });
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ModuleApiStepClient added successfully: moduleApiStepId: {moduleApiStepId}, clientId: {clientId}");

                if (flushRedis)
                    await cacheService.RemoveModuleApiAsync(moduleApiStep.ModuleApi.ModuleId,
                        new ModuleApiModel { Id = moduleApiStep.ModuleApi.Id, ApiUrl = moduleApiStep.ModuleApi.ApiUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Add ModuleApiStepClient Error: {ex.Message}");
                throw _moduleApiStepClientExceptionFactory.InsertModuleApiStepClientError(moduleApiStepId, clientId, ex.InnerException?.ToString());
            }
        }

        public async Task DeleteModuleApiStepClient(Guid moduleApiStepId, int clientId, bool flushRedis = true)
        {
            _logger.LogInformation($"Starting DeleteModuleApiStepClient: moduleApiStepId: {moduleApiStepId}, clientId: {clientId}, flushRedis: {flushRedis}");

            var moduleApiStep = await context.ModuleApiSteps.
                Include(x => x.ModuleApi).
                FirstOrDefaultAsync(x => x.Id == moduleApiStepId);
            if (moduleApiStep == null)
            {
                throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(moduleApiStepId);
            }

            _logger.LogDebug($"ModuleApiStep found . moduleApiStep : {moduleApiStep.ToSafeJson()}");

            ModuleApiStepClient moduleApiStepClient = await context.ModuleApiStepClients
              //.Include(x => x.ModuleApiStep)
              .FirstOrDefaultAsync(m => m.ModuleApiStepId == moduleApiStepId && m.ClientId == clientId);

            if (moduleApiStepClient == null)
                throw _moduleApiStepClientExceptionFactory.ModuleApiStepClientNotFound(moduleApiStepId, clientId);

            _logger.LogInformation($"ModuleApiStepClient found for deletation .  moduleApiStepClient : {moduleApiStepClient.ToSafeJson()}");

            context.ModuleApiStepClients.Remove(moduleApiStepClient);
            try
            {
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ModuleApiStepClient deleted successfully: moduleApiStepId: {moduleApiStepId}, clientId: {clientId}");
            }
            catch (Exception ex)
            {
                throw _moduleApiStepClientExceptionFactory.InvalidModuleApiStepClientDelete(moduleApiStepId, clientId, ex);
            }

            if (flushRedis)
                await cacheService.RemoveModuleApiAsync(moduleApiStep.ModuleApi.ModuleId,
                    new ModuleApiModel { Id = moduleApiStep.ModuleApi.Id, ApiUrl = moduleApiStep.ModuleApi.ApiUrl });
        }

        #endregion
    }
}