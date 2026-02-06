using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Crypto;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Business.Service;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ModuleService : IModuleService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IRestApiHelper _restApiHelper;
        //private readonly ISoapApiHelper _soapApiHelper;
        private readonly IModuleExceptionFactory _moduleExceptionFactory;
        private readonly IModuleApiExceptionFactory _moduleApiExceptionFactory;
        private readonly IModuleApiStepsExceptionFactory _moduleApiStepExceptionFactory;
        private readonly IModuleEndpointExceptionFactory _moduleEndpointExceptionFactory;
        private readonly WsdlSettingOptions _wsdlSettingOptions;
        private readonly IModuleApiService _apiService;
        private readonly IStaticValueService _staticValueService;
        private readonly IMediatorService _mediatorService;
        private readonly IEndpointService _endpointService;
        private readonly IRegexRollService _regexRollService;
        private readonly IAppSettingService _appSettingService;
        private readonly ILogger<ModuleService> _logger;
        private readonly IBulkUpdateFieldService _bulkUpdateFieldService;

        public ModuleService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IRestApiHelper restApiHelper,
            //ISoapApiHelper soapApiHelper,
            IModuleExceptionFactory moduleExceptionFactory,
            IModuleApiExceptionFactory moduleApiExceptionFactory,
            IModuleEndpointExceptionFactory moduleEndpointExceptionFactory,
            IModuleApiStepsExceptionFactory moduleApiStepExceptionFactory,
            WsdlSettingOptions wsdlSettingOptions,
            IModuleApiService apiService,
            IMediatorService mediatorService,
            IEndpointService endpointService,
            IRegexRollService regexRollService,
            IAppSettingService appSettingService,
            IStaticValueService staticValueService,
            ILogger<ModuleService> logger,
            IBulkUpdateFieldService bulkUpdateFieldService
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _restApiHelper = restApiHelper;
            _moduleExceptionFactory = moduleExceptionFactory;
            _moduleApiExceptionFactory = moduleApiExceptionFactory;
            _moduleEndpointExceptionFactory = moduleEndpointExceptionFactory;
            _moduleApiStepExceptionFactory = moduleApiStepExceptionFactory;
            //_soapApiHelper = soapApiHelper;
            _wsdlSettingOptions = wsdlSettingOptions;
            _apiService = apiService;
            _endpointService = endpointService;
            _mediatorService = mediatorService;
            _regexRollService = regexRollService;
            _appSettingService = appSettingService;
            _staticValueService = staticValueService;
            _logger = logger;
            _bulkUpdateFieldService = bulkUpdateFieldService;
        }

        #region Public Methods

        //ToDo : Must move to the shared dll as extention method 
        private List<int> StringToIntListConverter(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new List<int>();

            return input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                       .Select(part => int.TryParse(part, out int num) ? num : (int?)null)
                       .Where(num => num.HasValue)
                       .Select(num => num.Value)
                       .ToList();
        }

        public async Task AddModuleAsync(Module module)
        {
            _logger.LogInformation($"Starting module creation for module: {module?.ToSafeJson()}");

            bool isModuleExist = await DoesModuleExistsAsync(module.ModuleSection);
            if (isModuleExist)
            {
                throw _moduleExceptionFactory.DuplicateModuleSection();
            }

            if (module.ModuleType != ModuleType.Soap)
            {
                module.ESBConnectionType = ESBConnectionType.PassThrough;
            }

            List<Header> headers = new List<Header>();
            headers.Add(new SystemHeader() { OutgoingName = "ClientIP", SystemHeaderType = SystemHeaderType.ClientIp });
            module.Headers = headers;

            _logger.LogInformation($"Headers added to new module. Headers : {headers.ToSafeJson()} , ModuleName : {module.Name}");

            if (module.ModuleType == ModuleType.Soap && module.ESBConnectionType == ESBConnectionType.PassThrough)
            {
                ModuleApi moduleApi = new ModuleApi()
                {
                    ApiName = "*",
                    ApiUrl = "/",
                    OperationId = "*",
                    IsActive = true,
                    MethodType = HttpMethodType.Post
                };
                module.ModuleApis?.Add(moduleApi);

                _logger.LogInformation($"Default ModuleApi added to new soap module. moduleApi : {moduleApi.ToSafeJson()} , ModuleName : {module.Name}");
            }

            module.ModuleEndPoints.Add(new ModuleEndPoint
            {
                Url = "http://127.0.0.1",
                SSLPolicy = ModuleEndpointSSLPolicy.NoCertificate,
            });
            _logger.LogInformation($"Default endpoint added to module. ModuleName : {module.Name}");

            context.Modules.Add(module);

            await context.SaveChangesAsync(true);

            _logger.LogInformation($"Module created successfully , ModuleId: {module.Id}");
        }

        public async Task<Module> UpdateModuleAsync(
            int moduleId,
            string name,
            string moduleSection,
            string soapTargetNamespace,
            ModuleType moduleType,
            bool IsActive,
            string authenticationSchema,
            ESBConnectionType esbConnectionType,
            bool bufferBigSizeReq)
        {
            _logger.LogInformation($"Starting update module for ModuleId: {moduleId} with => name : {name} , moduleSection: {moduleSection} , soapTargetNamespace : {soapTargetNamespace} , IsActive : {IsActive} , authenticationSchema : {authenticationSchema}");

            Module module = await context.Modules.FirstOrDefaultAsync(c => c.Id == moduleId);
            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            if (module.ModuleType == ModuleType.Soap
                && esbConnectionType == ESBConnectionType.GenerateRestApi
                && string.IsNullOrWhiteSpace(soapTargetNamespace)
                && await context.ModuleApis.AnyAsync(c => c.ModuleId == moduleId))
                throw _moduleExceptionFactory.SoapTargetNamespaceIsRequired();

            bool isModuleExist = await DoesModuleExistsAsync(moduleSection, module.Id);
            if (isModuleExist)
                throw _moduleExceptionFactory.DuplicateModuleSection();

            _logger.LogDebug($"Module fetched successfully by Module: {module.ToSafeJson()} ");

            module.Name = name;
            module.ModuleSection = moduleSection;
            module.ModuleType = moduleType;
            module.IsActive = IsActive;
            module.AuthenticationSchema = authenticationSchema;
            module.SoapTargetNamespace = soapTargetNamespace;
            module.ESBConnectionType = moduleType != ModuleType.Soap ? ESBConnectionType.PassThrough : esbConnectionType;
            module.BufferBigSizeReq = bufferBigSizeReq;

            _logger.LogInformation($"Module properties updated for ModuleId: {moduleId}, ModuleSection: {moduleSection}, ModuleType: {moduleType} , name : {name}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"Module updated successfully in database for ModuleId: {moduleId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(module.Id);
            }
            return module;

        }

        public async Task DeleteModuleAsync(int moduleId)
        {
            _logger.LogInformation($"Starting module deletion process for ModuleId: {moduleId}");

            Module module = await GetModuleWithHeadersAsync(moduleId);
            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            _logger.LogDebug($"Module fetched successfully by module: {module.ToSafeJson()} ");

            bool canDelete = await CanDeleteModuleAsync(moduleId);
            if (!canDelete)
                throw _moduleExceptionFactory.InvalidModuleDelete(module.Name, moduleId);

            _logger.LogInformation($"Module validations passed for deletion, ModuleId: {moduleId}, ModuleName: {module.Name}");

            foreach (var header in module.Headers.ToList())
                context.Headers.Remove(header);

            _logger.LogInformation($"Removed headers from context for ModuleId: {moduleId}");

            context.Modules.Remove(module);

            try
            {
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"Module deleted successfully for ModuleId: {moduleId}");
                }
                catch (DbUpdateException exception)
                {
                    throw _moduleExceptionFactory.InvalidModuleDelete(module.Name, moduleId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleId);
            }
        }

        public async Task UpdateModuleApisAsync(int moduleId, List<ModuleApiUpdateModel> moduleApiUpdateModels)
        {
            _logger.LogInformation($"Starting module APIs update process for ModuleId: {moduleId}");
            _logger.LogDebug($"Starting module APIs update process for Module . moduleId : {moduleId} , moduleApiUpdateModels: {moduleApiUpdateModels?.ToSafeJson()}");

            Module module = await context.Modules.Where(m => m.Id == moduleId).FirstOrDefaultAsync();
            //await CheckDuplicateOperationIdAsync(moduleId, moduleApiUpdateModels);
            await CheckDuplicateApiUrlAsync(moduleId, moduleApiUpdateModels);

            _logger.LogDebug($"Module fetched successfully by module: {module?.ToSafeJson()}");

            //if (module.ModuleType == ModuleType.Soap && module.ESBConnectionType == ESBConnectionType.GenerateRestApi)
            //{
            //    ModuleApiUpdateModel emptySoapActionModuleApi =
            //        moduleApiUpdateModels.Where(a => string.IsNullOrWhiteSpace(a.SoapAction) && a.IsActive && a.EntityStatus != EntityStatus.Deleted).FirstOrDefault();
            //    /*  if (emptySoapActionModuleApi != null)
            //          throw _moduleApiExceptionFactory.RequireSoapAction(emptySoapActionModuleApi.ApiName);*/
            //}

            int[] changedIds = moduleApiUpdateModels.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<ModuleApi> toBeModifiedModuleApis =
                await context.ModuleApis.Where(c => changedIds.Contains(c.Id) && c.ModuleId == moduleId).ToListAsync();

            CheckModuleDetailRecordsIsValid(toBeModifiedModuleApis.Select(i => i.Id), changedIds, moduleId, typeof(ModuleApi));

            IEnumerable<ModuleApiUpdateModel> addedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Added);
            ModuleApi moduleApi = null;
            foreach (var addedModuleApi in addedModuleApis)
            {
                addedModuleApi.SoapOutputTag =
                    (module.ModuleType == ModuleType.Soap && string.IsNullOrEmpty(addedModuleApi.SoapOutputTag))
                    ? addedModuleApi.ApiUrl.Trim('/') + "Result"
                    : addedModuleApi.SoapOutputTag;
                moduleApi = mapper.Map<ModuleApi>(addedModuleApi);
                if (string.IsNullOrWhiteSpace(moduleApi.NoLogItems))
                    moduleApi.NoLogItems = null;
                moduleApi.ModuleId = moduleId;
                context.ModuleApis.Add(moduleApi);
            }

            if (addedModuleApis != null && addedModuleApis.Any())
                _logger.LogInformation($"Added {addedModuleApis.Count()} new ModuleApis into context for ModuleId: {moduleId}");


            IEnumerable<ModuleApiUpdateModel> modifiedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Modified);
            int[] modifiedIds = modifiedModuleApis.Select(c => c.Id).ToArray();
            ModuleApi toBeModifiedModuleApi = null;
            foreach (var modifiedModuleApi in modifiedModuleApis)
            {
                toBeModifiedModuleApi = toBeModifiedModuleApis.Find(m => m.Id == modifiedModuleApi.Id);
                if (toBeModifiedModuleApi == null)
                    throw _moduleApiExceptionFactory.ModuleApiNotFound(modifiedModuleApi.Id);

                toBeModifiedModuleApi.ApiName = modifiedModuleApi.ApiName;
                toBeModifiedModuleApi.ApiUrl = modifiedModuleApi.ApiUrl;
                toBeModifiedModuleApi.Zone = modifiedModuleApi.Zone;
                toBeModifiedModuleApi.SkipFailedReverse = modifiedModuleApi.SkipFailedReverse;
                toBeModifiedModuleApi.RequestTimeout = modifiedModuleApi.RequestTimeout;
                toBeModifiedModuleApi.ExecuteMode = modifiedModuleApi.ExecuteMode;
                toBeModifiedModuleApi.SoapAction = modifiedModuleApi.SoapAction;
                toBeModifiedModuleApi.OperationId = modifiedModuleApi.OperationId;
                if (string.IsNullOrWhiteSpace(modifiedModuleApi.NoLogItems))
                    toBeModifiedModuleApi.NoLogItems = null;
                else
                    toBeModifiedModuleApi.NoLogItems = modifiedModuleApi.NoLogItems;
                toBeModifiedModuleApi.IsActive = modifiedModuleApi.IsActive;
                toBeModifiedModuleApi.MethodType = modifiedModuleApi.MethodType;
                toBeModifiedModuleApi.MediatorNamespace = modifiedModuleApi.MediatorNamespace;
                toBeModifiedModuleApi.IrreversibleMediator = modifiedModuleApi.IrreversibleMediator;
                toBeModifiedModuleApi.IrReversibleByClient = modifiedModuleApi.IrReversibleByClient;
                toBeModifiedModuleApi.RunningStrategy = modifiedModuleApi.RunningStrategy;
                toBeModifiedModuleApi.LastIterationMediatorIndex = modifiedModuleApi.LastIterationMediatorIndex;
                toBeModifiedModuleApi.MaxCountInGroupServices = modifiedModuleApi.MaxCountInGroupServices;
                toBeModifiedModuleApi.EnableCaching = modifiedModuleApi.EnableCaching;
                toBeModifiedModuleApi.CacheValidResponse = modifiedModuleApi.CacheValidResponse;
                toBeModifiedModuleApi.CacheExpireTime = modifiedModuleApi.CacheExpireTime;
                toBeModifiedModuleApi.CacheId = modifiedModuleApi.CacheId;
                toBeModifiedModuleApi.SameSessionPattern = modifiedModuleApi.SameSessionPattern;
                toBeModifiedModuleApi.CountTransactionGroup = modifiedModuleApi.CountTransactionGroup;
                toBeModifiedModuleApi.EnableTransactionGroup = modifiedModuleApi.EnableTransactionGroup;
                toBeModifiedModuleApi.ReverseGroupConfig = modifiedModuleApi.ReverseGroupConfig;
                toBeModifiedModuleApi.EnableTransactionReverseGroup = modifiedModuleApi.EnableTransactionReverseGroup;
                toBeModifiedModuleApi.Description = modifiedModuleApi.Description;
                toBeModifiedModuleApi.InsertResponseBody = modifiedModuleApi.InsertResponseBody;
                toBeModifiedModuleApi.InsertRequestBody = modifiedModuleApi.InsertRequestBody;
                toBeModifiedModuleApi.DisableRequestLog = modifiedModuleApi.DisableRequestLog;
                toBeModifiedModuleApi.IsIgnoreCookie = modifiedModuleApi.IsIgnoreCookie;
                toBeModifiedModuleApi.IsCircuitBreakerActive = modifiedModuleApi.IsCircuitBreakerActive;
                toBeModifiedModuleApi.CircuitBreakerFailingHttpStatusCodes = modifiedModuleApi.CircuitBreakerFailingHttpStatusCodes;
                toBeModifiedModuleApi.CircuitBreakerFailureTreshholdOnClosedState = modifiedModuleApi.CircuitBreakerFailureTreshholdOnClosedState;
                toBeModifiedModuleApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds = modifiedModuleApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds;
                toBeModifiedModuleApi.RsCodePath = modifiedModuleApi.RsCodePath;
                toBeModifiedModuleApi.ValidateRequestByInputType = modifiedModuleApi.ValidateRequestByInputType;
                toBeModifiedModuleApi.SendAckBeforeProcess = modifiedModuleApi.SendAckBeforeProcess;
                toBeModifiedModuleApi.ForceExecPostOperations = modifiedModuleApi.ForceExecPostOperations;
                toBeModifiedModuleApi.BufferBigSizeReq = modifiedModuleApi.BufferBigSizeReq;
                toBeModifiedModuleApi.AuthenticationSchema = modifiedModuleApi.AuthenticationSchema;
                toBeModifiedModuleApi.TransactionQueue = modifiedModuleApi.TransactionQueue;
                toBeModifiedModuleApi.ShowSystemResponseHeaders = modifiedModuleApi.ShowSystemResponseHeaders;
                toBeModifiedModuleApi.LogState = modifiedModuleApi.LogState;
                toBeModifiedModuleApi.RequestBodyLogState = modifiedModuleApi.RequestBodyLogState;
                toBeModifiedModuleApi.ResponseBodyLogState = modifiedModuleApi.ResponseBodyLogState;
            }

            if (modifiedModuleApis != null && modifiedModuleApis.Any())
                _logger.LogInformation($"Modified {modifiedModuleApis.Count()} existing APIs from context for ModuleId: {moduleId}");

            IEnumerable<ModuleApiUpdateModel> deletedModuleApis = moduleApiUpdateModels.Where(m => m.EntityStatus == EntityStatus.Deleted);
            int[] deletedIds = deletedModuleApis.Select(m => m.Id).ToArray();
            ModuleApi toBeDeletedModuleApi = null;
            foreach (var deletedModuleApi in deletedModuleApis)
            {
                toBeDeletedModuleApi = toBeModifiedModuleApis.Find(m => m.Id == deletedModuleApi.Id);
                if (toBeDeletedModuleApi == null)
                    throw _moduleApiExceptionFactory.ModuleApiNotFound(deletedModuleApi.Id);

                if (!await CanDeleteModuleApiAsync(toBeDeletedModuleApi.Id))
                    throw _moduleApiExceptionFactory.InvalidModuleApiDelete(toBeDeletedModuleApi.ApiName, deletedModuleApi.Id);

                context.ModuleApis.Remove(toBeDeletedModuleApi);
            }

            if (deletedModuleApis != null && deletedModuleApis.Any())
                _logger.LogInformation($"Deleted {deletedModuleApis.Count()} APIs from context for ModuleId: {moduleId}");

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleAPIs updated successfully for ModuleId: {moduleId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                foreach (var item in deletedModuleApis.Union(modifiedModuleApis))
                    await cacheService.RemoveModuleApiAsync(moduleId, new ModuleApiModel { Id = item.Id, ApiUrl = item.ApiUrl });
            }
        }

        public async Task<ModuleApi> AddModuleApiFromImportAsync(ModuleApiCreateModel moduleApiCreateModel, int moduleId, bool isClone)
        {
            _logger.LogInformation($"Starting AddModuleApiFromImportAsync for ModuleId: {moduleId}, IsClone: {isClone}, moduleApiCreateModel: {moduleApiCreateModel.ToSafeJson()}");

            ModuleApi moduleApi;
            string apiName = "";
            string operationId = "";
            try
            {
                var module = context.Modules.FirstOrDefault(x => x.Id == moduleId);

                if (module != null)
                    _logger.LogDebug($"Module fetched successfully by Module : {module.ToSafeJson()}");

                if (module == null)
                    _logger.LogInformation($"Module was not found by entered moduleId : {moduleId}");

                if (module.ModuleType == ModuleType.Soap)
                    moduleApi = await context.ModuleApis.FirstOrDefaultAsync(a => a.SoapAction == moduleApiCreateModel.SoapAction && a.ModuleId == moduleId);
                else
                    moduleApi = await context.ModuleApis.FirstOrDefaultAsync(a => a.OperationId == moduleApiCreateModel.OperationId && a.ModuleId == moduleId);

                if (moduleApi != null && !isClone)
                {
                    _logger.LogInformation($"Updating existing ModuleAPI for ModuleId: {moduleId}, ApiId: {moduleApi.Id}");

                    moduleApi.ApiName = moduleApiCreateModel.ApiName;
                    moduleApi.ApiUrl = moduleApiCreateModel.ApiUrl;
                    moduleApi.SkipFailedReverse = moduleApiCreateModel.SkipFailedReverse;
                    moduleApi.RequestTimeout = moduleApiCreateModel.RequestTimeout;
                    moduleApi.SoapAction = moduleApiCreateModel.SoapAction;
                    moduleApi.OperationId = moduleApiCreateModel.OperationId;
                    if (string.IsNullOrWhiteSpace(moduleApiCreateModel.NoLogItems))
                        moduleApi.NoLogItems = null;
                    else
                        moduleApi.NoLogItems = moduleApiCreateModel.NoLogItems;
                    moduleApi.IsActive = moduleApiCreateModel.IsActive;
                    moduleApi.MethodType = moduleApiCreateModel.MethodType;
                    moduleApi.MediatorNamespace = moduleApiCreateModel.MediatorNamespace;
                    moduleApi.IrreversibleMediator = moduleApiCreateModel.IrreversibleMediator;
                    moduleApi.IrReversibleByClient = moduleApiCreateModel.IrReversibleByClient;
                    moduleApi.RunningStrategy = moduleApiCreateModel.RunningStrategy;
                    moduleApi.LastIterationMediatorIndex = moduleApiCreateModel.LastIterationMediatorIndex;
                    moduleApi.ExecuteMode = moduleApiCreateModel.ExecuteMode;
                    moduleApi.MaxCountInGroupServices = moduleApiCreateModel.MaxCountInGroupServices;
                    moduleApi.EnableCaching = moduleApiCreateModel.EnableCaching;
                    moduleApi.CacheValidResponse = moduleApiCreateModel.CacheValidResponse;
                    moduleApi.CacheExpireTime = moduleApiCreateModel.CacheExpireTime;
                    moduleApi.CacheId = moduleApiCreateModel.CacheId;
                    moduleApi.SameSessionPattern = moduleApiCreateModel.SameSessionPattern;
                    moduleApi.EnableTransactionReverseGroup = moduleApiCreateModel.EnableTransactionReverseGroup;
                    moduleApi.EnableTransactionGroup = moduleApiCreateModel.EnableTransactionGroup;
                    moduleApi.ReverseGroupConfig = moduleApiCreateModel.ReverseGroupConfig;
                    moduleApi.CountTransactionGroup = moduleApiCreateModel.CountTransactionGroup;
                    moduleApi.Description = moduleApiCreateModel.Description;
                    moduleApi.InsertRequestBody = moduleApiCreateModel.InsertRequestBody;
                    moduleApi.InsertResponseBody = moduleApiCreateModel.InsertResponseBody;
                    moduleApi.DisableRequestLog = moduleApiCreateModel.DisableRequestLog;
                    moduleApi.IsIgnoreCookie = moduleApiCreateModel.IsIgnoreCookie;
                    moduleApi.RsCodePath = moduleApiCreateModel.RsCodePath;
                    moduleApi.ValidateRequestByInputType = moduleApiCreateModel.ValidateRequestByInputType;
                    moduleApi.SendAckBeforeProcess = moduleApiCreateModel.SendAckBeforeProcess;
                    moduleApi.ShowSystemResponseHeaders = moduleApiCreateModel.ShowSystemResponseHeaders;
                    moduleApi.LogState = moduleApiCreateModel.LogState;
                    moduleApi.RequestBodyLogState = moduleApiCreateModel.RequestBodyLogState;
                    moduleApi.ResponseBodyLogState = moduleApiCreateModel.ResponseBodyLogState;
                    moduleApi.TransactionQueue = moduleApiCreateModel.TransactionQueue;

                    if (module != null)
                    {
                        moduleApi.Module = module;
                        moduleApi.ModuleId = module.Id;
                    }

                    _logger.LogInformation($"Finish update existing ModuleAPI for ModuleId: {moduleId}, ApiId: {moduleApi.Id}");
                }
                else
                {
                    _logger.LogInformation($"Creating new ModuleAPI for ModuleId: {moduleId}, IsClone: {isClone}");

                    if (isClone)
                    {
                        var key = Guid.NewGuid().ToString().Split('-').LastOrDefault();
                        moduleApiCreateModel.ApiUrl += $"cln0{moduleApiCreateModel?.Id}{key}";
                        moduleApiCreateModel.OperationId += $"cln0{moduleApiCreateModel?.Id}{key}";

                        _logger.LogInformation($"Clone suffix added for ModuleId: {moduleId}, New OperationId: {moduleApiCreateModel.OperationId}");
                    }

                    var newModuleApi = new ModuleApi
                    {
                        CloneFromApiId = isClone ? moduleApiCreateModel?.Id : (int?)null,
                        ApiName = moduleApiCreateModel.ApiName,
                        ApiUrl = moduleApiCreateModel.ApiUrl,
                        IrreversibleMediator = moduleApiCreateModel.IrreversibleMediator,
                        IrReversibleByClient = moduleApiCreateModel.IrReversibleByClient,
                        MethodType = moduleApiCreateModel.MethodType,
                        IsActive = moduleApiCreateModel.IsActive,
                        MediatorNamespace = moduleApiCreateModel.MediatorNamespace,
                        NoLogItems = string.IsNullOrWhiteSpace(moduleApiCreateModel.NoLogItems) ? null : moduleApiCreateModel.NoLogItems,
                        OperationId = moduleApiCreateModel.OperationId,
                        RequestTimeout = moduleApiCreateModel.RequestTimeout,
                        SoapAction = moduleApiCreateModel.SoapAction,
                        SoapOutputTag =
                            (module.ModuleType == ModuleType.Soap && string.IsNullOrEmpty(moduleApiCreateModel.SoapOutputTag))
                            ? moduleApiCreateModel.ApiUrl.Trim('/') + "Result"
                            : moduleApiCreateModel.SoapOutputTag,
                        Zone = moduleApiCreateModel.Zone,
                        SkipFailedReverse = moduleApiCreateModel.SkipFailedReverse,
                        ExecuteMode = moduleApiCreateModel.ExecuteMode,
                        RunningStrategy = moduleApiCreateModel.RunningStrategy,
                        LastIterationMediatorIndex = moduleApiCreateModel.LastIterationMediatorIndex,
                        MaxCountInGroupServices = moduleApiCreateModel.MaxCountInGroupServices,
                        EnableCaching = moduleApiCreateModel.EnableCaching,
                        CacheValidResponse = moduleApiCreateModel.CacheValidResponse,
                        CacheExpireTime = moduleApiCreateModel.CacheExpireTime,
                        CacheId = moduleApiCreateModel.CacheId,
                        SameSessionPattern = moduleApiCreateModel.SameSessionPattern,
                        EnableTransactionReverseGroup = moduleApiCreateModel.EnableTransactionReverseGroup,
                        EnableTransactionGroup = moduleApiCreateModel.EnableTransactionGroup,
                        ReverseGroupConfig = moduleApiCreateModel.ReverseGroupConfig,
                        CountTransactionGroup = moduleApiCreateModel.CountTransactionGroup,
                        Description = moduleApiCreateModel.Description,
                        InsertResponseBody = moduleApiCreateModel.InsertResponseBody,
                        InsertRequestBody = moduleApiCreateModel.InsertRequestBody,
                        DisableRequestLog = moduleApiCreateModel.DisableRequestLog,
                        IsIgnoreCookie = moduleApiCreateModel.IsIgnoreCookie,
                        RsCodePath = moduleApiCreateModel.RsCodePath,
                        ValidateRequestByInputType = moduleApiCreateModel.ValidateRequestByInputType,
                        SendAckBeforeProcess = moduleApiCreateModel.SendAckBeforeProcess,
                        ShowSystemResponseHeaders = moduleApiCreateModel.ShowSystemResponseHeaders,
                        LogState = moduleApiCreateModel.LogState,
                        RequestBodyLogState = moduleApiCreateModel.RequestBodyLogState,
                        ResponseBodyLogState = moduleApiCreateModel.ResponseBodyLogState,
                        TransactionQueue = moduleApiCreateModel.TransactionQueue
                    };

                    if (module != null)
                    {
                        newModuleApi.Module = module;
                        newModuleApi.ModuleId = module.Id;
                    }
                    context.ModuleApis.Add(newModuleApi);
                    moduleApi = newModuleApi;

                    _logger.LogInformation($"Finish Creating new ModuleAPI for ModuleId: {moduleId}, IsClone: {isClone}");
                }
                apiName = moduleApiCreateModel.ApiName;
                operationId = moduleApiCreateModel.OperationId;

                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ModuleAPI imported successfully for ModuleId: {moduleId}, ApiName: {apiName}, OperationId: {operationId}");

                return moduleApi;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"ModuleApi Error: {ex.Message}");
                throw _moduleApiExceptionFactory.InsertOrUpdateModuleApiError(apiName, operationId, ex.InnerException.ToString());
            }
        }

        public async Task AddSoapModuleApiReplaceItemFromImportAsync(SoapModuleApiReplaceItemImportModel soapModuleApiReplaceItemImportModel, ModuleApi moduleApi)
        {
            var soapModuleApiReplaceItem = new SoapModuleApiReplaceItem();
            try
            {
                _logger.LogInformation($"Starting AddSoapModuleApiReplaceItemFromImportAsync for moduleApi: {moduleApi?.ToSafeJson()}, soapModuleApiReplaceItemImportModel: {soapModuleApiReplaceItemImportModel?.ToSafeJson()}");

                if (await context.SoapModuleApiReplaceItems.AnyAsync(a => a.ItemRoute == soapModuleApiReplaceItemImportModel.ItemRoute && a.ModuleApiId == moduleApi.Id))
                {
                    _logger.LogInformation($"SoapModuleApi replace item already exists for ModuleApiId: {moduleApi.Id}, ItemRoute: {soapModuleApiReplaceItemImportModel.ItemRoute} - Skipping import");
                    return;
                }


                soapModuleApiReplaceItem.ModuleApi = moduleApi;
                soapModuleApiReplaceItem.ModuleApiId = moduleApi.Id;
                soapModuleApiReplaceItem.ItemRoute = soapModuleApiReplaceItemImportModel.ItemRoute;
                soapModuleApiReplaceItem.ReplaceName = soapModuleApiReplaceItemImportModel.ReplaceName;
                context.SoapModuleApiReplaceItems.Add(soapModuleApiReplaceItem);


                await context.SaveChangesAsync(true);

                _logger.LogInformation($"SoapModuleApi replace item imported successfully for ModuleApiId: {moduleApi.Id}");
            }
            catch (Exception ex)
            {
                throw _moduleApiExceptionFactory.InsertOrUpdateSoapModuleApiReplaceItemError(soapModuleApiReplaceItem.ItemRoute, soapModuleApiReplaceItem.Id, ex.InnerException.ToString());
            }
        }

        public async Task<bool> DoesModuleExistsAsync(string moduleSection)
        {
            return await context.Modules.AnyAsync(a => a.ModuleSection == moduleSection);
        }

        public async Task<bool> DoesModuleExistsAsync(string moduleSection, int moduleId)
        {
            return await context.Modules.AnyAsync(a => a.ModuleSection == moduleSection && a.Id != moduleId);
        }

        public async Task<List<ModuleApi>> GetModuleApiListAsync(int moduleId)
        {
            _logger.LogInformation($"{nameof(GetModuleApiListAsync)} started by moduleId : {moduleId}");
            var result = await context.ModuleApis.Include(m => m.Module).Include(a => a.SoapModuleApiReplaceItems).Where(a => a.ModuleId == moduleId).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"{nameof(GetModuleApiListAsync)} finished successfully by moduleId : {moduleId} , fetched items : {result.Count}");

            return result;
        }

        public async Task<List<ModuleApi>> GetModuleApiListAsync(string mediatorName)
        {
            _logger.LogInformation($"{nameof(GetModuleApiListAsync)} started by mediatorName : {mediatorName}");

            var result = await context.ModuleApis.Include(a => a.Module).Where
                (
                    a =>
                    a.ModuleApiSteps.Any(x => x.NameSpace.ToLower().Contains(mediatorName.ToLower()))

                ).ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"{nameof(GetModuleApiListAsync)} finished successfully by mediatorName : {mediatorName} , fetched items : {result.Count}");

            return result;
        }

        public async Task<List<ModuleApi>> GetModuleApiListAsync()
        {
            _logger.LogInformation($"{nameof(GetModuleApiListAsync)} started .");

            var result = await context.ModuleApis
                .Include(a => a.Module)
                .ToListAsync();

            if (result != null && result.Any())
                _logger.LogInformation($"{nameof(GetModuleApiListAsync)} finished successfully . fetched items : {result.Count}");

            return result;
        }

        public async Task<List<ModuleEndpointGetModel>> GetModuleEndPointListAsync(int moduleId)
        {
            return await context.ModuleEndPoints.Where(a => a.ModuleId == moduleId).
                 Select(m => new ModuleEndpointGetModel
                 {
                     Id = m.Id,
                     Url = m.Url,
                     HasCertificate = (m.Certificate.Length != null && m.Certificate.Length > 0) ? true : false,
                     SSLPolicy = m.SSLPolicy
                 }).ToListAsync();
        }

        public async Task<List<Module>> GetModuleListAsync()
        {
            return await context.Modules.ToListAsync();
        }

        public async Task<bool> BulkUpdateModuleEnabledAsync(IEnumerable<int> moduleIds, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateModuleEnabledAsync for moduleIds : {moduleIds?.ToSafeJson()}  , enabled={enabled}");

            var result = await _bulkUpdateFieldService.UpdateAsync<Module, int, bool>(context, moduleIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

            _logger.LogInformation($"BulkUpdateModuleEnabled completed for {moduleIds.ToSafeJson()} modules. enabled set to {enabled}. Result: {result}");

            return result;
        }

        public async Task<bool> BulkUpdateModuleApisEnabledAsync(int moduleId, IEnumerable<int> moduleApiIds, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateModuleApisEnabledAsync. ModuleId: {moduleId}, moduleApiIds: {moduleApiIds?.ToSafeJson()}, enabled: {enabled}");

            if (!moduleApiIds?.Any() ?? false)
                throw new ArgumentException("module apis ids to be updated is null or empty.");

            var module = await context.Modules.FirstOrDefaultAsync(x => x.Id == moduleId, cancellationToken);

            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            _logger.LogInformation($"Module Fetched successfully. module: {module.ToSafeJson()}");

            var moduleApis = await context.ModuleApis
                .Where(x => x.ModuleId == moduleId && moduleApiIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (moduleApis == null || !moduleApis.Any())
                throw new ArgumentException("Not any module apis associated to the given moduleId were found");

            if (moduleApis.Count < moduleApiIds.Count())
                throw new ArgumentException("Some of the requested module apis associated to the given moduleId not found.");

            _logger.LogDebug($"Found {moduleApis.ToSafeJson()} module APIs to update for ModuleId: {moduleId}");

            bool result = false;

            try
            {
                result = await _bulkUpdateFieldService.UpdateAsync<ModuleApi, int, bool>(context, moduleApiIds, enabled,
                x => x.Id, x => x.IsActive, cancellationToken: cancellationToken);

                _logger.LogInformation($"Bulk update completed successfully. ModuleId: {moduleId}, UpdatedModuleApiCount: {moduleApis.Count}, enabled: {enabled}, Result: {result}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                foreach (var item in moduleApis)
                    await cacheService.RemoveModuleApiAsync(moduleId, new ModuleApiModel { Id = item.Id, ApiUrl = item.ApiUrl });
            }

            return result;
        }

        public async Task<Module> GetModuleWithDetailsAsync(int moduleId)
        {
            _logger.LogInformation($"Starting GetModuleWithDetailsAsync (Details are => ModuleApis and ModuleEndPoints and Headers). ModuleId: {moduleId}");

            var module = await context
                .Modules
                .Include(a => a.ModuleApis)
                .Include(a => a.ModuleEndPoints)
                .Include(a => a.Headers)
                .FirstOrDefaultAsync(a => a.Id == moduleId);

            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            _logger.LogDebug($"Module with details Fetched successfully. module: {module.ToSafeJson()}");

            return module;
        }

        public async Task<bool> CanDeleteModuleAsync(int moduleId)
        {
            return !await context.Subscriptions.AnyAsync(s => s.ModuleId == moduleId);
        }

        public async Task<List<Header>> GetModuleHeadersAsync(HeaderIdsModel ids)
        {
            _logger.LogInformation($"Strating GetModuleHeadersAsync . ModuleId: {ids.ModuleId}, ModuleApiId: {ids.ModuleApiId}, ModuleApiStepId: {ids?.ModuleApiStepId}");

            List<Header> headers = new List<Header>();

            if (ids.ModuleId != 0)
                headers = await context.Headers.Where(a => a.ModuleId == ids.ModuleId).ToListAsync();
            else if (ids.ModuleApiId != 0)
                headers = await context.Headers.Where(a => a.ModuleApiId == ids.ModuleApiId).ToListAsync();
            else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                headers = await context.Headers.Where(a => a.ModuleApiStepId == ids.ModuleApiStepId).ToListAsync();

            _logger.LogInformation($"Headers fetched successfully. ResultCount: {headers.Count}, ModuleId: {ids.ModuleId}, ModuleApiId: {ids.ModuleApiId}, ModuleApiStepId: {ids.ModuleApiStepId}");

            return headers;
        }

        public async Task UpdateModuleHeadersAsync(HeaderIdsModel ids, IEnumerable<StaticHeaderUpdateModel> staticHeaders, IEnumerable<TransformHeaderUpdateModel> transformHeaders, IEnumerable<SystemHeaderUpdateModel> systemHeaders)
        {
            _logger.LogInformation($"Starting UpdateModuleHeadersAsync. ModuleId: {ids?.ModuleId}, ModuleApiId: {ids?.ModuleApiId}, ModuleApiStepId: {ids?.ModuleApiStepId}, staticHeaders: {staticHeaders?.ToSafeJson()}, transformHeaders: {transformHeaders?.ToSafeJson()}, systemHeaders: {systemHeaders?.ToSafeJson()}");

            await CheckModuleIsExistAsync(ids);

            _logger.LogInformation($"Module existence validated. ModuleId: {ids.ModuleId}");

            await UpdateStaticHeadersAsync(ids, staticHeaders);
            await UpdateTransformHeadersAsync(ids, transformHeaders);
            await UpdateSystemHeadersAsync(ids, systemHeaders);

            _logger.LogInformation($"All header types(Statics and Trasnforms and SystemHeaders) updated. ModuleId: {ids.ModuleId}, ModuleApiId: {ids.ModuleApiId}, ModuleApiStepId: {ids.ModuleApiStepId}");

            try
            {
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"Headers changes saved successfully. ModuleId: {ids.ModuleId}, ModuleApiId: {ids.ModuleApiId}, ModuleApiStepId: {ids.ModuleApiStepId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                if (ids.ModuleId != 0 || ids.ModuleApiId != 0)
                    await cacheService.RemoveModuleApiAsync(ids.ModuleId != 0 ? ids.ModuleId : GetModuleId(ids.ModuleApiId, null).Result.ModuleId, ids.ModuleApiId != 0 ? GetModuleId(ids.ModuleApiId, null).Result.ModuleApi : null);
                else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                {
                    var result = await GetModuleId(0, ids.ModuleApiStepId);
                    await cacheService.RemoveModuleApiAsync(result.ModuleId, result.ModuleApi);
                }
            }
        }

        public async Task<bool> BulkUpdateHeadersEnabledFieldAsync(HeaderIdsModel ownerIds, IEnumerable<int> staticHeaders, IEnumerable<int> transformHeaders, IEnumerable<int> systemHeaders, bool enabled, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation($"Starting BulkUpdateHeadersEnabledFieldAsync. ModuleId: {ownerIds?.ModuleId}, ModuleApiId: {ownerIds?.ModuleApiId}, ModuleApiStepId: {ownerIds?.ModuleApiStepId}, staticHeaders: {staticHeaders?.ToSafeJson()}, transformHeaders: {transformHeaders?.ToSafeJson()}, systemHeaders: {systemHeaders?.ToSafeJson()} , enabled : {enabled}");

            bool bulkUpdateResult = true;

            await CheckModuleIsExistAsync(ownerIds);

            _logger.LogInformation($"Owner Module/ModuleApi/ModuelApiStep existence validated. ModuleId: {ownerIds.ModuleId}, ModuleApiId: {ownerIds.ModuleApiId} , ModuleStepId : {ownerIds.ModuleApiStepId}");

            try
            {
                if (staticHeaders != null && staticHeaders.Any())
                {
                    await _bulkUpdateFieldService.UpdateAsync<StaticHeader, int, bool>(context, staticHeaders, enabled,
                                    x => x.Id, x => x.IsActive, saveChanges: false, cancellationToken: cancellationToken);

                    _logger.LogInformation($"Static headers bulk updated from context. staticHeadersId: {staticHeaders.ToSafeJson()}, enabled: {enabled}");
                }
                if (transformHeaders != null && transformHeaders.Any())
                {
                    await _bulkUpdateFieldService.UpdateAsync<TransformHeader, int, bool>(context, transformHeaders, enabled,
                                    x => x.Id, x => x.IsActive, saveChanges: false, cancellationToken: cancellationToken);

                    _logger.LogInformation($"Transform headers bulk updated from context. transformHeadersId: {transformHeaders.ToSafeJson()}, enabled: {enabled}");
                }
                if (systemHeaders != null && systemHeaders.Any())
                {
                    await _bulkUpdateFieldService.UpdateAsync<SystemHeader, int, bool>(context, systemHeaders, enabled,
                                    x => x.Id, x => x.IsActive, saveChanges: false, cancellationToken: cancellationToken);

                    _logger.LogInformation($"System headers bulk updated from context. SystemHeadersId: {systemHeaders.ToSafeJson()}, enabled: {enabled}");
                }

                await context.SaveChangesAsync(true);

                _logger.LogInformation($"All headers changes saved successfully. ModuleId: {ownerIds.ModuleId}, ModuleApiId: {ownerIds.ModuleApiId}, ModuleApiStepId: {ownerIds.ModuleApiStepId}");
            }
            catch (Exception ex)
            {
                bulkUpdateResult = false;
                _logger.LogError(ex, "error while bulk updating");
                throw;
            }
            finally
            {
                if (ownerIds.ModuleId != 0 || ownerIds.ModuleApiId != 0)
                    await cacheService.RemoveModuleApiAsync(ownerIds.ModuleId != 0 ? ownerIds.ModuleId : GetModuleId(ownerIds.ModuleApiId, null).Result.ModuleId, ownerIds.ModuleApiId != 0 ? GetModuleId(ownerIds.ModuleApiId, null).Result.ModuleApi : null);
                else if (ownerIds.ModuleApiStepId != null || ownerIds.ModuleApiStepId != Guid.Empty)
                {
                    var result = await GetModuleId(0, ownerIds.ModuleApiStepId);
                    await cacheService.RemoveModuleApiAsync(result.ModuleId, result.ModuleApi);
                }
            }

            return bulkUpdateResult;
        }

        public async Task<List<SwaggerActionComaper>> ImportSwaggerAsync(int moduleId, string swaggerJson)
        {
            _logger.LogInformation($"Starting ImportSwagger. ModuleId: {moduleId} , swaggerJson : {swaggerJson}");

            List<ModuleApiImportModel> newActions = await _restApiHelper.GetApisAsync(swaggerJson);

            _logger.LogInformation($"Parsed Swagger JSON. ModuleId: {moduleId}");

            List<ModuleApi> newModuleApis = newActions
                .Select(a => new ModuleApi
                {
                    ApiName = a.Name ?? "",
                    ApiUrl = a.Path,
                    MethodType = a.Method,
                    OperationId = a.OperationId
                })
                .ToList();

            List<ModuleApi> oldModuleApis = await GetModuleApiListAsync(moduleId);

            if (oldModuleApis != null && oldModuleApis.Any())
                _logger.LogInformation($"Existing ModuleApis fetched. oldModuleApis: {oldModuleApis.ToSafeJson()}");

            List<SwaggerActionComaper> actionsCompareModel = new List<SwaggerActionComaper>();

            foreach (ModuleApi oldModuleApi in oldModuleApis)
                actionsCompareModel.Add(new SwaggerActionComaper
                {
                    ModuleApiId = oldModuleApi.Id,
                    OperationId = oldModuleApi.OperationId,
                    ApiUrl = oldModuleApi.ApiUrl,
                    OldAction = new ModuleApiImportModel
                    {
                        Method = oldModuleApi.MethodType,
                        Name = oldModuleApi.ApiName ?? "",
                        Path = oldModuleApi.ApiUrl ?? ""
                    }
                });

            List<SwaggerActionComaper> actions = null;
            foreach (ModuleApi newModuleApi in newModuleApis)
            {
                actions = actionsCompareModel.Where(a => a.ApiUrl.ToSafeUrl() == newModuleApi.ApiUrl.ToSafeUrl()).ToList();
                if (actions?.Count > 1)
                    throw _moduleApiExceptionFactory.DuplicateApiUrl(actions[0].ApiUrl);

                if (actions?.Count == 1)
                    actions[0].NewAction = new ModuleApiImportModel
                    {
                        Method = newModuleApi.MethodType,
                        Name = newModuleApi.ApiName,
                        Path = newModuleApi.ApiUrl
                    };
                else
                    actionsCompareModel.Add(new SwaggerActionComaper
                    {
                        OperationId = newModuleApi.OperationId,
                        ApiUrl = newModuleApi.ApiUrl,
                        NewAction = new ModuleApiImportModel
                        {
                            Method = newModuleApi.MethodType,
                            Name = newModuleApi.ApiName,
                            Path = newModuleApi.ApiUrl
                        }
                    });
            }

            _logger.LogInformation($"Swagger import comparison completed. ModuleId: {moduleId}");

            return actionsCompareModel;
        }

        public async Task<List<WsdlActionComaper>> ImportWsdlAsync(int moduleId, string wsdlString)
        {
            _logger.LogInformation($"Starting WSDL import. ModuleId: {moduleId} , wsdlString : {wsdlString}");

            if (!await context.Modules.AnyAsync(m => m.Id == moduleId))
            {
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);
            }

            _logger.LogInformation($"Module existence validated. ModuleId: {moduleId}");

			XDocument wsdl;
			try
			{
				wsdl = XDocument.Parse(wsdlString);

				_logger.LogInformation($"WSDL parsed successfully. ModuleId: {moduleId}");
			}
			catch (Exception)
			{
				throw _moduleExceptionFactory.WsdlContentIsNotValid();
			}

			// namespaces
			XNamespace wsdlNs = "http://schemas.xmlsoap.org/wsdl/";

			// معادل wsdl.TargetNamespace
			string soapTargetNamespace =
				wsdl.Root?.Attribute("targetNamespace")?.Value
				?? throw _moduleExceptionFactory.WsdlContentIsNotValid();

			List<ModuleApiImportModel> actions = null /*_soapApiHelper.GetApis(wsdl)*/;

            List<ModuleApi> newModuleApis = actions
                .Select(a => new ModuleApi
                {
                    ApiName = a.Name ?? "",
                    ApiUrl = a.Path,
                    MethodType = a.Method,
                    OperationId = a.OperationId,
                    SoapAction = a.SoapAction,
                    SoapModuleApiReplaceItems = a.SoapElementReplaces
                                                ?.Select(s => new SoapModuleApiReplaceItem
                                                {
                                                    ItemRoute = s.ItemRoute,
                                                    ReplaceName = s.ReplaceName
                                                }).ToList()
                })
                .ToList();

            List<ModuleApi> oldModuleApis = await GetModuleApiListAsync(moduleId);

            List<WsdlActionComaper> actionsCompareModel = new List<WsdlActionComaper>();

            foreach (ModuleApi oldModuleApi in oldModuleApis)
                actionsCompareModel.Add(new WsdlActionComaper
                {
                    ModuleApiId = oldModuleApi.Id,
                    OperationId = oldModuleApi.OperationId,
                    ApiUrl = oldModuleApi.ApiUrl,
                    SoapTargetNamespace = soapTargetNamespace,
                    OldAction = new ModuleApiImportModel
                    {
                        Method = oldModuleApi.MethodType,
                        Name = oldModuleApi.ApiName ?? "",
                        Path = oldModuleApi.ApiUrl ?? "",
                        SoapAction = oldModuleApi.SoapAction,
                        SoapElementReplaces = oldModuleApi.SoapModuleApiReplaceItems
                                                        ?.Select(s => new SoapItemReplaceModel
                                                        {
                                                            ItemRoute = s.ItemRoute,
                                                            ReplaceName = s.ReplaceName
                                                        }).ToList() ?? new List<SoapItemReplaceModel>()
                    }
                });

            List<WsdlActionComaper> wsdlActions = null;
            foreach (ModuleApi newModuleApi in newModuleApis)
            {
                wsdlActions = actionsCompareModel.Where(a => a.ApiUrl.ToSafeUrl() == newModuleApi.ApiUrl.ToSafeUrl()).ToList();
                if (wsdlActions?.Count > 1)
                    throw _moduleApiExceptionFactory.DuplicateApiUrl(wsdlActions[0].ApiUrl);
                else if (wsdlActions?.Count == 1)
                {
                    wsdlActions[0].NewAction = new ModuleApiImportModel
                    {
                        Method = newModuleApi.MethodType,
                        Name = newModuleApi.ApiName,
                        Path = newModuleApi.ApiUrl,
                        SoapAction = newModuleApi.SoapAction,
                        SoapElementReplaces = newModuleApi.SoapModuleApiReplaceItems
                                                      ?.Select(s => new SoapItemReplaceModel
                                                      {
                                                          ItemRoute = s.ItemRoute,
                                                          ReplaceName = s.ReplaceName
                                                      }).ToList() ?? new List<SoapItemReplaceModel>()
                    };
                }
                else
                {
                    actionsCompareModel.Add(new WsdlActionComaper
                    {
                        OperationId = newModuleApi.OperationId,
                        ApiUrl = newModuleApi.ApiUrl,
                        SoapTargetNamespace = soapTargetNamespace,
                        NewAction = new ModuleApiImportModel
                        {
                            Method = newModuleApi.MethodType,
                            Name = newModuleApi.ApiName,
                            Path = newModuleApi.ApiUrl,
                            SoapAction = newModuleApi.SoapAction,
                            SoapElementReplaces = newModuleApi.SoapModuleApiReplaceItems
                                                      ?.Select(s => new SoapItemReplaceModel
                                                      {
                                                          ItemRoute = s.ItemRoute,
                                                          ReplaceName = s.ReplaceName
                                                      }).ToList() ?? new List<SoapItemReplaceModel>()
                        }
                    });
                }
            }

            _logger.LogInformation($"WSDL import comparison completed. ModuleId: {moduleId}");

            return actionsCompareModel;
        }

        public async Task DeleteWsdlAsync(int moduleId)
        {
            _logger.LogInformation($"Starting WSDL deletion. ModuleId: {moduleId}");

            Module module = await context.Modules.Where(m => m.Id == moduleId).FirstOrDefaultAsync();
            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            _logger.LogInformation($"Module found. module: {module.ToSafeJson()}");

            if (!string.IsNullOrWhiteSpace(module.WsdlPath))
            {
                System.IO.File.Delete(module.WsdlPath);

                _logger.LogInformation($"WSDL file deleted from disk. WsdlPath: {module.WsdlPath}, ModuleId: {moduleId}");

                module.WsdlPath = null;
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"WSDL path cleared. ModuleId: {moduleId}");
            }
            else
            {
                _logger.LogInformation($"No WSDL file to delete (path was null or empty). ModuleId: {moduleId}");
            }
        }

        public async Task ConfirmActionCompareAsync(int moduleId, List<ConfirmActionCompare> actions)
        {
            _logger.LogInformation($"Starting ConfirmActionCompareAsync. ModuleId: {moduleId}, TotalActions: {actions?.Count ?? 0}");
            _logger.LogDebug($"Starting ConfirmActionCompareAsync. ModuleId: {moduleId}, Actions: {actions?.ToSafeJson()}");

            Module module = await context.Modules.Where(m => m.Id == moduleId).FirstOrDefaultAsync();
            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            _logger.LogInformation($"Module found. module: {module.ToSafeJson()}");

            if (actions != null && actions.Count > 0)
            {
                module.SoapTargetNamespace = actions[0].SoapTargetNamespace;

                _logger.LogInformation($"SOAP TargetNamespace updated. ModuleId: {moduleId}, TargetNamespace: {actions[0].SoapTargetNamespace}");
            }

            List<ModuleApi> moduleApis =
               await context.ModuleApis.Include(m => m.SoapModuleApiReplaceItems)
               .Where(m => m.ModuleId == moduleId).ToListAsync();

            _logger.LogDebug($"Existing module Apis fetched. ModuleId: {moduleId}, moduleApis: {moduleApis.ToSafeJson()}");

            List<ModuleApi> addedModuleApis =
                actions.Where(a => a.State == ImportActionState.Added)
                .Select(a => new ModuleApi
                {
                    ApiName = a.NewAction.Name,
                    ApiUrl = a.NewAction.Path,
                    MethodType = a.NewAction.Method,
                    SoapAction = a.NewAction.SoapAction,
                    SoapOutputTag = module.ModuleType == ModuleType.Soap ? (a.NewAction.Name + "Result") : null,
                    SoapModuleApiReplaceItems = a.NewAction.SoapElementReplaces
                                                    ?.Select(b => new SoapModuleApiReplaceItem
                                                    {
                                                        ItemRoute = b.ItemRoute,
                                                        ReplaceName = b.ReplaceName
                                                    }).ToList(),
                    ModuleId = moduleId,
                    OperationId = a.OperationId,
                    IsActive = true,
                })
                .ToList();

            foreach (ModuleApi addedModuleApi in addedModuleApis)
                context.ModuleApis.Add(addedModuleApi);

            _logger.LogInformation($"New ModuleApis Added to the context. ModuleId: {moduleId}, AddedModuleApisCount: {addedModuleApis.Count}");
            _logger.LogDebug($"New ModuleApis Added to the context. ModuleId: {moduleId}, addedModuleApis: {addedModuleApis?.ToSafeJson()}");

            List<ConfirmActionCompare> deactivatedModuleApis =
                actions.Where(a => a.State == ImportActionState.Deactivated)
                .ToList();

            foreach (var deactivatedModuleApi in deactivatedModuleApis)
            {
                ModuleApi moduleApi = moduleApis.First(m => m.Id == deactivatedModuleApi.ModuleApiId);
                moduleApi.IsActive = false;
            }

            _logger.LogInformation($"ModuleApis marked for deactivation. ModuleId: {moduleId}, DeactivatedModuleApisCount: {deactivatedModuleApis.Count}");
            _logger.LogDebug($"ModuleApis marked for deactivation. ModuleId: {moduleId}, deactivatedModuleApis: {deactivatedModuleApis?.ToSafeJson()}");

            List<ConfirmActionCompare> changedModuleApis =
                actions.Where(a => a.State == ImportActionState.Changed)
                .ToList();

            foreach (ConfirmActionCompare changedModuleApi in changedModuleApis)
            {
                ModuleApi moduleApi = moduleApis.First(m => m.Id == changedModuleApi.ModuleApiId);

                moduleApi.ApiName = changedModuleApi.NewAction.Name;
                moduleApi.ApiUrl = changedModuleApi.NewAction.Path;
                moduleApi.MethodType = changedModuleApi.NewAction.Method;
                moduleApi.SoapAction = changedModuleApi.NewAction.SoapAction;

                if (changedModuleApi.SoapItemsChanged)
                {
                    foreach (var soapModuleApiReplaceItem in moduleApi.SoapModuleApiReplaceItems.ToList())
                        context.SoapModuleApiReplaceItems.Remove(soapModuleApiReplaceItem);

                    moduleApi.SoapModuleApiReplaceItems =
                        changedModuleApi.NewAction.SoapElementReplaces
                        .Select(s => new SoapModuleApiReplaceItem { ItemRoute = s.ItemRoute, ReplaceName = s.ReplaceName }).ToList();
                }
            }

            _logger.LogInformation($"moduleApis updated with changes. ModuleId: {moduleId}, ChangedModuleApisCount: {changedModuleApis.Count}");
            _logger.LogDebug($"moduleApis updated with changes. ModuleId: {moduleId}, changedModuleApis: {changedModuleApis?.ToSafeJson()}");

            try
            {
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"ConfirmActionCompare completed successfully. ModuleId: {moduleId}, Added: {addedModuleApis.Count}, Deactivated: {deactivatedModuleApis.Count}, Changed: {changedModuleApis.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleId);
            }
        }

        public async Task AddModuleEndpointAsync(ModuleEndPoint moduleEndPoint)
        {
            _logger.LogInformation($"Starting AddModuleEndpoint. moduleEndPoint : {moduleEndPoint?.ToSafeJson()}");

            if (!Uri.TryCreate(moduleEndPoint.Url, UriKind.Absolute, out _))
                throw _moduleEndpointExceptionFactory.InvalidUrl();

            _logger.LogInformation($"Endpoint URL format validated. ModuleId: {moduleEndPoint.ModuleId}, Url: {moduleEndPoint.Url}");

            await CheckDuplicateUrlAsync(moduleEndPoint.ModuleId, moduleEndPoint.Url);

            _logger.LogInformation($"Duplicate URL check passed. ModuleId: {moduleEndPoint.ModuleId}, Url: {moduleEndPoint.Url}");

            context.ModuleEndPoints.Add(moduleEndPoint);

            try
            {
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"Endpoint added successfully. ModuleId: {moduleEndPoint.ModuleId}, Url: {moduleEndPoint.Url}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleEndPoint.ModuleId);
            }
        }

        public async Task<MemoryStream> DownloadWsdlAsync(int moduleId)
        {
            _logger.LogInformation($"Starting WSDL download. ModuleId: {moduleId}");

            var module = await context.Modules
                .Where(m => m.Id == moduleId)
                .Select(m => new { m.WsdlPath, m.ModuleSection }).FirstOrDefaultAsync();

            if (module != null)
                _logger.LogInformation($"Module fetched successfully. module: {module.ToSafeJson()}");

            if (string.IsNullOrWhiteSpace(module?.WsdlPath))
                throw _moduleExceptionFactory.WsdlIsNotSaved(moduleId);

            if (!System.IO.File.Exists(module?.WsdlPath))
                throw _moduleExceptionFactory.WsdlFileNotFound(module?.WsdlPath);

            _logger.LogInformation($"WSDL file exists on disk and founded. ModuleId: {moduleId}, Path: {module.WsdlPath}");

			XDocument wsdl;
			try
			{
				wsdl = XDocument.Load(module!.WsdlPath);
				_logger.LogInformation($"WSDL file read successfully. ModuleId: {moduleId}");
			}
			catch (Exception)
			{
				throw _moduleExceptionFactory.WsdlContentIsNotValid();
			}

			// namespaces
			XNamespace wsdlNs = "http://schemas.xmlsoap.org/wsdl/";
			XNamespace soap11 = "http://schemas.xmlsoap.org/wsdl/soap/";
			XNamespace soap12 = "http://schemas.xmlsoap.org/wsdl/soap12/";

			bool updated = false;

			foreach (var service in wsdl.Descendants(wsdlNs + "service"))
			{
				foreach (var port in service.Elements(wsdlNs + "port"))
				{
					var address11 = port.Element(soap11 + "address");
					var address12 = port.Element(soap12 + "address");

					if (address11 != null)
					{
						address11.SetAttributeValue(
							"location",
							_wsdlSettingOptions.SoapAddress + module.ModuleSection + "/");
						updated = true;
					}

					if (address12 != null)
					{
						address12.SetAttributeValue(
							"location",
							_wsdlSettingOptions.SoapAddress + module.ModuleSection + "/");
						updated = true;
					}
				}
			}

			_logger.LogInformation(
				$"SoapAddress updated in WSDL. ModuleId: {moduleId}, NewBaseAddress: {_wsdlSettingOptions.SoapAddress}{module.ModuleSection}/");

			MemoryStream memory = new MemoryStream();
			wsdl.Save(memory);
			memory.Position = 0;

			_logger.LogInformation($"WSDL download completed successfully. ModuleId: {moduleId}");

			return memory;
		}

        public async Task SaveWsdlAsync(int moduleId, string url)
        {
            _logger.LogInformation($"Starting SaveWsdlAsync. ModuleId: {moduleId}, Url: {url}");

            string wsdlString = string.Empty;
            using (HttpClient httpClient = new HttpClient())
            {
                using (HttpResponseMessage response = await httpClient.GetAsync(url))
                {
                    _logger.LogInformation($"WSDL downloaded from URL. ModuleId: {moduleId}, StatusCode: {response.StatusCode}");

                    wsdlString = await response.Content.ReadAsStringAsync();
                }
            }

            _logger.LogInformation($"WSDL content retrieved. ModuleId: {moduleId}");

            await SaveWsdlAsync(wsdlString, moduleId);

            _logger.LogInformation($"WSDL save completed successfully. ModuleId: {moduleId}, Url: {url}");
        }

        public async Task SaveWsdlAsync(int moduleId, Stream wsdlStream)
        {
            string wsdlString = string.Empty;
            using (StreamReader streamReader = new StreamReader(wsdlStream))
            {
                wsdlString = await streamReader.ReadToEndAsync();
            }

            await SaveWsdlAsync(wsdlString, moduleId);
        }

        #endregion

        #region PrivateMethods
        private async Task SaveWsdlAsync(string wsdlString, int moduleId)
        {
            if (string.IsNullOrWhiteSpace(wsdlString))
                throw _moduleExceptionFactory.WsdlContentIsNotValid();

			XDocument wsdl;
			try
			{
				wsdl = XDocument.Parse(wsdlString);
			}
			catch (Exception)
			{
				throw _moduleExceptionFactory.WsdlContentIsNotValid();
			}

			Module module = await context.Modules
				.Where(m => m.Id == moduleId)
				.FirstOrDefaultAsync();

			if (module == null)
				throw _moduleExceptionFactory.ModuleNotFound(moduleId);

			if (!string.IsNullOrWhiteSpace(module.WsdlPath))
				System.IO.File.Delete(module.WsdlPath);

			string path = _wsdlSettingOptions.Path + Guid.NewGuid() + ".wsdl";
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);

			// معادل wsdl.Write(path)
			wsdl.Save(path);

			module.WsdlPath = Path.GetFullPath(path);


            try
            {
                await context.SaveChangesAsync(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SaveChangeError");
                throw;
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleId);
            }

        }
        private void CheckWsdlContent(string wsdlString)
        {
            if (string.IsNullOrWhiteSpace(wsdlString))
                throw _moduleExceptionFactory.WsdlContentIsNotValid();

			XDocument wsdl;
			try
			{
				wsdl = XDocument.Parse(wsdlString);
			}
			catch (Exception)
            {
                throw _moduleExceptionFactory.WsdlContentIsNotValid();
            }
        }

        private async Task CheckDuplicateUrlAsync(int moduleId, string url)
        {
            if (await context.ModuleEndPoints.AnyAsync(m => m.Url.Trim().ToLower() == url.Trim().ToLower() && m.ModuleId == moduleId))
                throw _moduleEndpointExceptionFactory.DuplicateModuleEndpointUrl(url);
        }

        private async Task UpdateSystemHeadersAsync(HeaderIdsModel ids, IEnumerable<SystemHeaderUpdateModel> systemHeaders)
        {
            int[] changedIds = systemHeaders.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<SystemHeader> toBeModifiedHeaders = new List<SystemHeader>();
            if (ids.ModuleId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<SystemHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleId == ids.ModuleId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(SystemHeader));
            }
            else if (ids.ModuleApiId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<SystemHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiId == ids.ModuleApiId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(SystemHeader));
            }
            else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
            {
                toBeModifiedHeaders = await context.Headers.OfType<SystemHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiStepId == ids.ModuleApiStepId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(SystemHeader));
            }

            IEnumerable<SystemHeaderUpdateModel> addedHeaders = systemHeaders.Where(c => c.EntityStatus == EntityStatus.Added);
            IEnumerable<SystemHeaderUpdateModel> modifiedOrUnchangedHeaders = systemHeaders.Where(c => c.EntityStatus == EntityStatus.Unchanged || c.EntityStatus == EntityStatus.Modified);

            foreach (var addedHeader in addedHeaders)
            {
                if (addedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.SystemHeaderType == addedHeader.SystemHeaderType) > 1)
                {
                    throw _moduleExceptionFactory.DuplicateHeader();
                }

                if (modifiedOrUnchangedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.SystemHeaderType == addedHeader.SystemHeaderType) > 0)
                {
                    throw _moduleExceptionFactory.DuplicateHeader();
                }
                SystemHeader header = new SystemHeader();

                if (ids.ModuleId != 0)
                    header.ModuleId = ids.ModuleId;
                else if (ids.ModuleApiId != 0)
                    header.ModuleApiId = ids.ModuleApiId;
                else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                    header.ModuleApiStepId = ids.ModuleApiStepId;

                header.OutgoingName = addedHeader.OutgoingName;
                header.SystemHeaderType = addedHeader.SystemHeaderType;
                header.IsActive = addedHeader.IsActive;

                context.SystemHeaders.Add(header);
            }

            IEnumerable<SystemHeaderUpdateModel> modifiedheaders = systemHeaders.Where(c => c.EntityStatus == EntityStatus.Modified);
            int[] modifiedIds = modifiedheaders.Select(c => c.Id).ToArray();
            SystemHeader toBeModifiedHeader = null;
            foreach (var modifiedHeader in modifiedheaders)
            {
                toBeModifiedHeader = toBeModifiedHeaders.Find(c => c.Id == modifiedHeader.Id);
                if (toBeModifiedHeader == null)
                {
                    throw _moduleExceptionFactory.HeaderNotFound(modifiedHeader.Id);
                }
                toBeModifiedHeader.OutgoingName = modifiedHeader.OutgoingName;
                toBeModifiedHeader.SystemHeaderType = modifiedHeader.SystemHeaderType;
                toBeModifiedHeader.IsActive = modifiedHeader.IsActive;
            }

            IEnumerable<SystemHeaderUpdateModel> deletedHeaders = systemHeaders.Where(c => c.EntityStatus == EntityStatus.Deleted);
            int[] deletedIds = deletedHeaders.Select(c => c.Id).ToArray();
            SystemHeader toBeDeletedHeader = null;
            foreach (var deletedHeader in deletedHeaders)
            {
                toBeDeletedHeader = toBeModifiedHeaders.Find(c => c.Id == deletedHeader.Id);
                if (toBeDeletedHeader == null)
                    throw _moduleExceptionFactory.HeaderNotFound(deletedHeader.Id);

                context.SystemHeaders.Remove(toBeDeletedHeader);
            }
        }

        private async Task UpdateTransformHeadersAsync(HeaderIdsModel ids, IEnumerable<TransformHeaderUpdateModel> transformHeaders)
        {
            int[] changedIds = transformHeaders.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<TransformHeader> toBeModifiedHeaders = new List<TransformHeader>();
            if (ids.ModuleId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<TransformHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleId == ids.ModuleId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(TransformHeader));
            }
            else if (ids.ModuleApiId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<TransformHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiId == ids.ModuleApiId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(TransformHeader));
            }
            else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
            {
                toBeModifiedHeaders = await context.Headers.OfType<TransformHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiStepId == ids.ModuleApiStepId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(TransformHeader));
            }

            IEnumerable<TransformHeaderUpdateModel> addedHeaders = transformHeaders.Where(c => c.EntityStatus == EntityStatus.Added);
            IEnumerable<TransformHeaderUpdateModel> modifiedOrUnchangedHeaders = transformHeaders.Where(c => c.EntityStatus == EntityStatus.Unchanged || c.EntityStatus == EntityStatus.Modified);

            foreach (var addedHeader in addedHeaders)
            {
                if (addedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.IncomingName == addedHeader.IncomingName) > 1)
                    throw _moduleExceptionFactory.DuplicateHeader();

                if (modifiedOrUnchangedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.IncomingName == addedHeader.IncomingName) > 0)
                    throw _moduleExceptionFactory.DuplicateHeader();

                TransformHeader header = new TransformHeader();
                if (ids.ModuleId != 0)
                    header.ModuleId = ids.ModuleId;
                else if (ids.ModuleApiId != 0)
                    header.ModuleApiId = ids.ModuleApiId;
                else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                    header.ModuleApiStepId = ids.ModuleApiStepId;

                header.OutgoingName = addedHeader.OutgoingName;
                header.IncomingName = addedHeader.IncomingName;
                header.HeaderType = addedHeader.HeaderType;
                header.IsActive = addedHeader.IsActive;

                context.TransformHeaders.Add(header);
            }

            IEnumerable<TransformHeaderUpdateModel> modifiedheaders = transformHeaders.Where(c => c.EntityStatus == EntityStatus.Modified);
            int[] modifiedIds = modifiedheaders.Select(c => c.Id).ToArray();
            TransformHeader toBeModifiedHeader = null;
            foreach (var modifiedHeader in modifiedheaders)
            {
                toBeModifiedHeader = toBeModifiedHeaders.Find(c => c.Id == modifiedHeader.Id);
                if (toBeModifiedHeader == null)
                    throw _moduleExceptionFactory.HeaderNotFound(modifiedHeader.Id);
                toBeModifiedHeader.OutgoingName = modifiedHeader.OutgoingName;
                toBeModifiedHeader.IncomingName = modifiedHeader.IncomingName;
                toBeModifiedHeader.HeaderType = modifiedHeader.HeaderType;
                toBeModifiedHeader.IsActive = modifiedHeader.IsActive;
            }

            IEnumerable<TransformHeaderUpdateModel> deletedHeaders = transformHeaders.Where(c => c.EntityStatus == EntityStatus.Deleted);
            int[] deletedIds = deletedHeaders.Select(c => c.Id).ToArray();
            TransformHeader toBeDeletedHeader = null;
            foreach (var deletedHeader in deletedHeaders)
            {
                toBeDeletedHeader = toBeModifiedHeaders.Find(c => c.Id == deletedHeader.Id);
                if (toBeDeletedHeader == null)
                    throw _moduleExceptionFactory.HeaderNotFound(deletedHeader.Id);

                context.TransformHeaders.Remove(toBeDeletedHeader);
            }
        }

        private async Task UpdateStaticHeadersAsync(HeaderIdsModel ids, IEnumerable<StaticHeaderUpdateModel> staticHeaders)
        {
            int[] changedIds = staticHeaders.Where(m => m.EntityStatus != EntityStatus.Added).Select(m => m.Id).ToArray();
            List<StaticHeader> toBeModifiedHeaders = new List<StaticHeader>();
            if (ids.ModuleId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<StaticHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleId == ids.ModuleId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(StaticHeader));
            }
            else if (ids.ModuleApiId != 0)
            {
                toBeModifiedHeaders = await context.Headers.OfType<StaticHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiId == ids.ModuleApiId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(StaticHeader));
            }
            else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
            {
                toBeModifiedHeaders = await context.Headers.OfType<StaticHeader>().Where(c => changedIds.Contains(c.Id) && c.ModuleApiStepId == ids.ModuleApiStepId).ToListAsync();
                CheckModuleDetailRecordsIsValid(toBeModifiedHeaders.Select(i => i.Id), changedIds, ids, typeof(StaticHeader));
            }


            IEnumerable<StaticHeaderUpdateModel> addedHeaders = staticHeaders.Where(c => c.EntityStatus == EntityStatus.Added);
            IEnumerable<StaticHeaderUpdateModel> modifiedOrUnchangedHeaders = staticHeaders.Where(c => c.EntityStatus == EntityStatus.Unchanged || c.EntityStatus == EntityStatus.Modified);

            foreach (var addedHeader in addedHeaders)
            {
                if (addedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.Value == addedHeader.Value) > 1)
                    throw _moduleExceptionFactory.DuplicateHeader();

                if (modifiedOrUnchangedHeaders.Count(x => x.OutgoingName == addedHeader.OutgoingName && x.Value == addedHeader.Value) > 0)
                    throw _moduleExceptionFactory.DuplicateHeader();

                StaticHeader header = new StaticHeader();
                if (ids.ModuleId != 0)
                    header.ModuleId = ids.ModuleId;
                else if (ids.ModuleApiId != 0)
                    header.ModuleApiId = ids.ModuleApiId;
                else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                    header.ModuleApiStepId = ids.ModuleApiStepId;

                header.OutgoingName = addedHeader.OutgoingName;
                header.Value = addedHeader.Value;
                header.IsActive = addedHeader.IsActive;

                context.StaticHeaders.Add(header);
            }

            IEnumerable<StaticHeaderUpdateModel> modifiedheaders = staticHeaders.Where(c => c.EntityStatus == EntityStatus.Modified);
            int[] modifiedIds = modifiedheaders.Select(c => c.Id).ToArray();

            StaticHeader toBeModifiedHeader = null;
            foreach (var modifiedHeader in modifiedheaders)
            {
                toBeModifiedHeader = toBeModifiedHeaders.Find(c => c.Id == modifiedHeader.Id);
                if (toBeModifiedHeader == null)
                    throw _moduleExceptionFactory.HeaderNotFound(modifiedHeader.Id);
                toBeModifiedHeader.OutgoingName = modifiedHeader.OutgoingName;
                toBeModifiedHeader.Value = modifiedHeader.Value;
                toBeModifiedHeader.IsActive = modifiedHeader.IsActive;
            }

            IEnumerable<StaticHeaderUpdateModel> deletedHeaders = staticHeaders.Where(c => c.EntityStatus == EntityStatus.Deleted);
            int[] deletedIds = deletedHeaders.Select(c => c.Id).ToArray();

            StaticHeader toBeDeletedHeader = null;
            foreach (var deletedHeader in deletedHeaders)
            {
                toBeDeletedHeader = toBeModifiedHeaders.Find(c => c.Id == deletedHeader.Id);
                if (toBeDeletedHeader == null)
                    throw _moduleExceptionFactory.HeaderNotFound(deletedHeader.Id);

                context.StaticHeaders.Remove(toBeDeletedHeader);
            }
        }

        private async Task<Module> GetModuleWithHeadersAsync(int moduleId)
        {
            Module module = await context.Modules
                .Include(m => m.Headers)
                .FirstOrDefaultAsync(m => m.Id == moduleId);

            if (module == null)
                throw _moduleExceptionFactory.ModuleNotFound(moduleId);

            return module;
        }

        private async Task<bool> CanDeleteModuleApiAsync(int moduleApiId)
        {
            return !(await context.SubscriptionApis.AnyAsync(s => s.ModuleApiId == moduleApiId) ||
                await context.ModuleApiSteps.Include(x => x.ModuleApi).AnyAsync(x => x.ModuleApi.Id == moduleApiId) ||
                await context.ModuleApiProps.Include(x => x.ModuleApi).AnyAsync(x => x.ModuleApi.Id == moduleApiId) ||
                await context.ModuleApiRegexes.Include(x => x.ModuleApi).AnyAsync(x => x.ModuleApi.Id == moduleApiId) ||
                await context.ModuleApiAppSettings.Include(x => x.ModuleApi).AnyAsync(x => x.ModuleApi.Id == moduleApiId) ||
                await context.Headers.Include(x => x.ModuleApi).AnyAsync(x => x.ModuleApi.Id == moduleApiId));

        }

        private void CheckModuleDetailRecordsIsValid(IEnumerable<int> toBeModifiedIds, int[] modifiedIds, HeaderIdsModel ids, Type typeOfDetailRecord)
        {
            int wrongId = modifiedIds.Where(i => !toBeModifiedIds.Contains(i)).FirstOrDefault();
            if (wrongId > 0)
            {
                if (ids.ModuleId != 0)
                    throw _moduleExceptionFactory.RecordNotBelongToModule(wrongId, ids.ModuleId, typeOfDetailRecord);
                else if (ids.ModuleApiId != 0)
                    throw _moduleApiExceptionFactory.RecordNotBelongToModuleApi(wrongId, ids.ModuleApiId, typeOfDetailRecord);
                else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                    throw _moduleApiStepExceptionFactory.RecordNotBelongToModuleApiStep(wrongId, ids.ModuleApiStepId, typeOfDetailRecord);
            }
        }

        private void CheckModuleDetailRecordsIsValid(IEnumerable<int> toBeModifiedIds, int[] modifiedIds, int moduleId, Type typeOfDetailRecord)
        {
            int wrongId = modifiedIds.Where(i => !toBeModifiedIds.Contains(i)).FirstOrDefault();
            if (wrongId > 0)
                throw _moduleExceptionFactory.RecordNotBelongToModule(wrongId, moduleId, typeOfDetailRecord);
        }

        private async Task CheckModuleIsExistAsync(HeaderIdsModel ids)
        {
            if (ids.ModuleId != 0)
                if (!await context.Modules.AnyAsync(m => m.Id == ids.ModuleId))
                    throw _moduleExceptionFactory.ModuleNotFound(ids.ModuleId);
                else if (ids.ModuleApiId != 0)
                    if (!await context.ModuleApis.AnyAsync(m => m.Id == ids.ModuleApiId))
                        throw _moduleApiExceptionFactory.ModuleApiNotFound(ids.ModuleApiId);
                    else if (ids.ModuleApiStepId != null || ids.ModuleApiStepId != Guid.Empty)
                        if (!await context.ModuleApiSteps.AnyAsync(m => m.Id == ids.ModuleApiStepId))
                            throw _moduleApiStepExceptionFactory.ModuleApiStepNotFound(ids.ModuleApiStepId);
        }

        private async Task<(int ModuleId, ModuleApiModel ModuleApi)> GetModuleId(int moduleApiId, Guid? moduleApiStepId)
        {
            (int ModuleId, ModuleApiModel ModuleApi) result = (0, null);
            if (moduleApiStepId != null)
            {
                var moduleApiStep = await context.ModuleApiSteps.Include(s => s.ModuleApi).FirstOrDefaultAsync(m => m.Id == moduleApiStepId);
                result.ModuleId = moduleApiStep.ModuleApi.ModuleId;
                result.ModuleApi = new ModuleApiModel() { Id = moduleApiStep.ModuleApi.Id, ApiUrl = moduleApiStep.ModuleApi.ApiUrl };
            }
            else
            {
                var moduleApi = await context.ModuleApis.FirstOrDefaultAsync(m => m.Id == moduleApiId);
                result.ModuleId = moduleApi.ModuleId;
                result.ModuleApi = new ModuleApiModel() { Id = moduleApi.Id, ApiUrl = moduleApi.ApiUrl };
            }
            return result;
        }

        private async Task CheckDuplicateApiUrlAsync(int moduleId, List<ModuleApiUpdateModel> moduleApiUpdateModels)
        {
            if (moduleApiUpdateModels.Count(s => s.SoapAction != null) > 0)
            {
                var checkDuplicateResult = moduleApiUpdateModels.GroupBy(s => s.SoapAction).Select(group => new
                {
                    SoapAction = group.Key,
                    Count = group.Count()
                });
                var duplicateItem = checkDuplicateResult.Where(d => d.Count > 1).FirstOrDefault();
                if (duplicateItem != null)
                    throw _moduleApiExceptionFactory.DuplicateSoapAction(duplicateItem.SoapAction);

                IEnumerable<ModuleApiUpdateModel> addedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Added);
                IEnumerable<ModuleApiUpdateModel> modifiedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Modified);
                List<string> addedApiUrls = addedModuleApis.Select(a => a.SoapAction).ToList();
                List<string> modifiedApiUrls = modifiedModuleApis.Select(a => a.SoapAction).ToList();
                List<int> modifiedIds = modifiedModuleApis.Select(m => m.Id).ToList();

                List<ModuleApi> moduleApis = await context.ModuleApis.Where(m => !modifiedIds.Contains(m.Id) && m.ModuleId == moduleId).ToListAsync();

                ModuleApi moduleApi = moduleApis.FirstOrDefault(m => addedApiUrls.Contains(m.SoapAction) || modifiedApiUrls.Contains(m.SoapAction));

                if (moduleApi != null)
                    throw _moduleApiExceptionFactory.DuplicateSoapAction(moduleApi.SoapAction);
            }
            else
            {
                var checkDuplicateResult = moduleApiUpdateModels.GroupBy(s => s.ApiUrl.ToSafeUrl()).Select(group => new
                {
                    ApiUrl = group.Key,
                    Count = group.Count()
                });
                var duplicateItem = checkDuplicateResult.Where(d => d.Count > 1).FirstOrDefault();
                if (duplicateItem != null)
                    throw _moduleApiExceptionFactory.DuplicateApiUrl(duplicateItem.ApiUrl);

                IEnumerable<ModuleApiUpdateModel> addedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Added);
                IEnumerable<ModuleApiUpdateModel> modifiedModuleApis = moduleApiUpdateModels.Where(c => c.EntityStatus == EntityStatus.Modified);
                List<string> addedApiUrls = addedModuleApis.Select(a => a.ApiUrl.ToSafeUrl()).ToList();
                List<string> modifiedApiUrls = modifiedModuleApis.Select(a => a.ApiUrl.ToSafeUrl()).ToList();
                List<int> modifiedIds = modifiedModuleApis.Select(m => m.Id).ToList();
                //ModuleApi moduleApi = await context.ModuleApis.Where(m => (addedApiUrls.Contains(m.ApiUrl.TrimStartEndSlash())
                //  || (modifiedApiUrls.Contains(m.ApiUrl.TrimStartEndSlash()) && !modifiedIds.Contains(m.Id))) && m.ModuleId == moduleId)
                //  .FirstOrDefaultAsync();

                List<ModuleApi> moduleApis = await context.ModuleApis.Where(m => !modifiedIds.Contains(m.Id) && m.ModuleId == moduleId).ToListAsync();

                ModuleApi moduleApi = moduleApis.FirstOrDefault(m => addedApiUrls.Contains(m.ApiUrl.ToSafeUrl()) || modifiedApiUrls.Contains(m.ApiUrl.ToSafeUrl()));

                if (moduleApi != null)
                    throw _moduleApiExceptionFactory.DuplicateApiUrl(moduleApi.ApiUrl);
            }
        }


        private async Task AddModuleApiAndStepHeaderFromImportAsync(HeadersModel headersModel)
        {
            if (headersModel.HeaderInput == "TransformHeader")
            {
                TransformHeader transformHeader;
                if (headersModel.ModuleApiId != null)
                {
                    transformHeader = await context.Headers.OfType<TransformHeader>().Where(c => c.IncomingName == headersModel.IncomingName && c.ModuleApiId == headersModel.ModuleApiId).FirstOrDefaultAsync();
                    AddOrUpdateTransformHeaderFromImport(transformHeader, headersModel);
                }
                else if (headersModel.ModuleApiStepId != null)
                {
                    transformHeader = await context.Headers.OfType<TransformHeader>().Where(c => c.IncomingName == headersModel.IncomingName && c.ModuleApiStepId == headersModel.ModuleApiStepId).FirstOrDefaultAsync();
                    AddOrUpdateTransformHeaderFromImport(transformHeader, headersModel);
                }
            }
            else if (headersModel.HeaderInput == "StaticHeader")
            {
                StaticHeader staticHeader;
                if (headersModel.ModuleApiId != null)
                {
                    staticHeader = await context.Headers.OfType<StaticHeader>().Where(c => c.OutgoingName == headersModel.OutgoingName && c.ModuleApiId == headersModel.ModuleApiId).FirstOrDefaultAsync();
                    AddOrUpdateStaticHeaderFromImport(staticHeader, headersModel);
                }
                else if (headersModel.ModuleApiStepId != null)
                {
                    staticHeader = await context.Headers.OfType<StaticHeader>().Where(c => c.OutgoingName == headersModel.OutgoingName && c.ModuleApiStepId == headersModel.ModuleApiStepId).FirstOrDefaultAsync();
                    AddOrUpdateStaticHeaderFromImport(staticHeader, headersModel);
                }
            }
            else if (headersModel.HeaderInput == "SystemHeader")
            {
                SystemHeader systemHeader;
                if (headersModel.ModuleApiId != null)
                {
                    systemHeader = await context.Headers.OfType<SystemHeader>().Where(c => c.SystemHeaderType == headersModel.SystemHeaderType && c.ModuleApiId == headersModel.ModuleApiId).FirstOrDefaultAsync();
                    AddOrUpdateSystemHeaderFromImport(systemHeader, headersModel);
                }
                else if (headersModel.ModuleApiStepId != null)
                {
                    systemHeader = await context.Headers.OfType<SystemHeader>().Where(c => c.SystemHeaderType == headersModel.SystemHeaderType && c.ModuleApiStepId == headersModel.ModuleApiStepId).FirstOrDefaultAsync();
                    AddOrUpdateSystemHeaderFromImport(systemHeader, headersModel);
                }
            }

            await context.SaveChangesAsync(true);
        }
        private void AddOrUpdateTransformHeaderFromImport(TransformHeader transformHeader, HeadersModel headersModel)
        {
            if (transformHeader == null)
            {
                transformHeader = new TransformHeader();

                if (headersModel.ModuleApiId != null)
                    transformHeader.ModuleApiId = headersModel.ModuleApiId;
                else if (headersModel.ModuleApiStepId != null)
                    transformHeader.ModuleApiStepId = headersModel.ModuleApiStepId;

                transformHeader.OutgoingName = headersModel.OutgoingName;
                transformHeader.IsActive = headersModel.IsActive;
                transformHeader.IncomingName = headersModel.IncomingName;
                transformHeader.HeaderType = headersModel.HeaderType;

                context.TransformHeaders.Add(transformHeader);
            }
            else
            {
                transformHeader.OutgoingName = headersModel.OutgoingName;
                transformHeader.IsActive = headersModel.IsActive;
                transformHeader.IncomingName = headersModel.IncomingName;
                transformHeader.HeaderType = headersModel.HeaderType;
            }
        }
        private void AddOrUpdateStaticHeaderFromImport(StaticHeader staticHeader, HeadersModel headersModel)
        {
            if (staticHeader == null)
            {
                staticHeader = new StaticHeader();

                if (headersModel.ModuleApiId != null)
                    staticHeader.ModuleApiId = headersModel.ModuleApiId;
                else if (headersModel.ModuleApiStepId != null)
                    staticHeader.ModuleApiStepId = headersModel.ModuleApiStepId;

                staticHeader.OutgoingName = headersModel.OutgoingName;
                staticHeader.IsActive = headersModel.IsActive;
                staticHeader.Value = headersModel.Value;
                context.StaticHeaders.Add(staticHeader);
            }
            else
            {
                staticHeader.OutgoingName = headersModel.OutgoingName;
                staticHeader.IsActive = headersModel.IsActive;
                staticHeader.Value = headersModel.Value;
            }
        }
        private void AddOrUpdateSystemHeaderFromImport(SystemHeader systemHeader, HeadersModel headersModel)
        {
            if (systemHeader == null)
            {
                systemHeader = new SystemHeader();

                if (headersModel.ModuleApiId != null)
                    systemHeader.ModuleApiId = headersModel.ModuleApiId;
                else if (headersModel.ModuleApiStepId != null)
                    systemHeader.ModuleApiStepId = headersModel.ModuleApiStepId;

                systemHeader.OutgoingName = headersModel.OutgoingName;
                systemHeader.IsActive = headersModel.IsActive;
                systemHeader.SystemHeaderType = headersModel.SystemHeaderType;

                context.SystemHeaders.Add(systemHeader);
            }
            else
            {
                systemHeader.OutgoingName = headersModel.OutgoingName;
                systemHeader.IsActive = headersModel.IsActive;
                systemHeader.SystemHeaderType = headersModel.SystemHeaderType;
            }
        }

        #endregion
        public async Task<string> DownloadApiListAsync(int moduleId, int moduleApiId, List<Guid> selectedApiStepList)
        {
            _logger.LogInformation($"Starting DownloadApiListAsync. ModuleId: {moduleId}, ModuleApiId: {moduleApiId}, selectedApiStepList: {selectedApiStepList?.ToSafeJson()}");

            var apiList = await context.ModuleApis.Where(a => a.ModuleId == moduleId &&
                (moduleApiId == 0 || (moduleApiId != 0 && a.Id == moduleApiId)))
                .Include(a => a.Module)
                .Include(a => a.ModuleCacheApiItems)
                .Include(a => a.ModuleApiAppSettings).ThenInclude(x => x.AppSetting)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.Mediator).ThenInclude(x => x.RequestEndPoint)
                .Include(a => a.SoapModuleApiReplaceItems).ThenInclude(x => x.ModuleApi)
                .Include(a => a.ModuleApiRegexes).ThenInclude(x => x.RegexRoll)
                .Include(a => a.Headers)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.Headers)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.RequestEndPoint)
                .Include(a => a.StaticValues)

                .Include(a => a.ModuleApiProps)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepDataMapping)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepPropMappings)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepDecisions)

                .Include("ModuleApiSteps.ModuleApi")
                .ToListAsync();

            _logger.LogInformation($"ModuleApis with all of details Fetched . ModuleId: {moduleId}, moduleApis: {apiList.Count}");

            if (selectedApiStepList == null)
                selectedApiStepList = new List<Guid>();


            var apiStepList = apiList.SelectMany(x => x.ModuleApiSteps.Where(s => s.Mediator != null)).ToList();
            var apiRegexList = apiList.SelectMany(x => x.ModuleApiRegexes).ToList();
            var soapModuleApiReplaceItemList = apiList.SelectMany(x => x.SoapModuleApiReplaceItems);
            var moduleApiInputOutputTypeList = apiList.SelectMany(x => x.ModuleApiInputOutputTypes);
            var moduleApiCacheItemList = apiList.SelectMany(x => x.ModuleCacheApiItems);
            var moduleApiAppSettingList = apiList.SelectMany(x => x.ModuleApiAppSettings);

            _logger.LogInformation($"Related entities extracted. ModuleId: {moduleId}, ApiSteps: {apiStepList.Count}, ApiRegexes: {apiRegexList.Count()}, SoapReplaceItems: {soapModuleApiReplaceItemList.Count()}, InputOutputTypes: {moduleApiInputOutputTypeList.Count()}, CacheItems: {moduleApiCacheItemList.Count()}, AppSettings: {moduleApiAppSettingList.Count()}");

            var moduleApiHeaderList = apiList.SelectMany(x => x.Headers);
            var transformApiHeaders = moduleApiHeaderList.OfType<TransformHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName ?? a.IncomingName, IsActive = a.IsActive, IncomingName = a.IncomingName, HeaderType = a.HeaderType, HeaderInput = "TransformHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, ApiUrl = a.ModuleApi.ApiUrl });
            var staticApiHeaders = moduleApiHeaderList.OfType<StaticHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, IsActive = a.IsActive, HeaderInput = "StaticHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, ApiUrl = a.ModuleApi.ApiUrl, Value = a.Value });
            var systemApiHeaders = moduleApiHeaderList.OfType<SystemHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, IsActive = a.IsActive, HeaderInput = "SystemHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, ApiUrl = a.ModuleApi.ApiUrl, SystemHeaderType = a.SystemHeaderType });
            var apiHeaders = transformApiHeaders.Union(staticApiHeaders).Union(systemApiHeaders);

            var moduleApiStepHeaderList = apiList.SelectMany(x => x.ModuleApiSteps.SelectMany(s => s.Headers)).ToList();
            var transformStepHeaders = moduleApiStepHeaderList.OfType<TransformHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName ?? a.IncomingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, IncomingName = a.IncomingName, HeaderType = a.HeaderType, HeaderInput = "TransformHeader", SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var staticStepHeaders = moduleApiStepHeaderList.OfType<StaticHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, HeaderInput = "StaticHeader", Value = a.Value, SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var systemStepHeaders = moduleApiStepHeaderList.OfType<SystemHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, HeaderInput = "SystemHeader", SystemHeaderType = a.SystemHeaderType, SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var apiStepHeaders = transformStepHeaders.Union(staticStepHeaders).Union(systemStepHeaders);

            _logger.LogInformation($"Headers processed. ModuleId: {moduleId}, ApiHeaders: {apiHeaders.Count()}, ApiStepHeaders: {apiStepHeaders.Count()}, Transform: {transformApiHeaders.Count() + transformStepHeaders.Count()}, Static: {staticApiHeaders.Count() + staticStepHeaders.Count()}, System: {systemApiHeaders.Count() + systemStepHeaders.Count()}");

            var mediatorList = apiStepList.Where(x => x.Mediator != null).Select(s => s.Mediator).Distinct().ToList();
            var endPointList = apiStepList.Where(x => x.RequestEndPoint != null).Select(s => s.RequestEndPoint).Distinct().ToList();
            //var mediatorList = await context.Mediators..ToListAsync();
            //var mediatorList = await context.Mediators.Where(x => mediatorIdList.Contains(x.Id)).ToListAsync();
            //var mediatorRegexList = await context.MediatorRegexs.ToListAsync();
            var mediatorRegexList = await context.MediatorRegexs.Where(x => mediatorList.Select(y => y.Id).Contains(x.Mediator.Id)).ToListAsync();
            //var endPointList = await context.RequestEndPoints.ToListAsync();
            //var endPointList = await context.RequestEndPoints.Where(x => endPointIdList.Contains(x.Id)).ToListAsync();
            var regexRollList = await context.RegexRolls.ToListAsync();
            var appSettingList = await context.AppSettings.ToListAsync();

            _logger.LogInformation($"Supporting data loaded. ModuleId: {moduleId}, Mediators: {mediatorList.Count}, Endpoints: {endPointList.Count}, MediatorRegexes: {mediatorRegexList.Count}, RegexRolls: {regexRollList.Count}, AppSettings: {appSettingList.Count}");

            var moduleApiPropList = apiList.SelectMany(x => x.ModuleApiProps);
            var staticValueList = apiList.SelectMany(x => x.StaticValues);
            var moduleApiStepDataMappingList = apiStepList.Where(x => x.ModuleApiStepDataMapping != null).Select(s => s.ModuleApiStepDataMapping).Distinct().ToList();
            var moduleApiStepPropMappingList = apiStepList.Where(x => x.ModuleApiStepPropMappings != null).SelectMany(x => x.ModuleApiStepPropMappings).Distinct().ToList();
            var moduleApiStepDecisionList = apiStepList.Where(x => x.ModuleApiStepDecisions != null).SelectMany(x => x.ModuleApiStepDecisions).Distinct().ToList();

            var inputTypeList = await context.ModuleApiInputOutputTypes.Where(x => x.ModuleApi.ModuleId == moduleId)
                .Include(a => a.Bank)
                .Include(a => a.ModuleApi)
                .ToListAsync();

            _logger.LogInformation($"API configuration data extracted. ModuleId: {moduleId}, Props: {moduleApiPropList.Count()}, StaticValues: {staticValueList.Count()}, DataMappings: {moduleApiStepDataMappingList.Count}, PropMappings: {moduleApiStepPropMappingList.Count}, Decisions: {moduleApiStepDecisionList.Count}, InputTypes: {inputTypeList.Count}");

            var response = new
            {
                MediatorList = mediatorList.Select(mediator => new
                {
                    Guid = mediator.Id,
                    mediator.Name,
                    Namespace = mediator.NameSpace,
                    mediator.Reversible,
                    mediator.SkipProviderErrors,
                    mediator.Zone,
                    mediator.RequestTimeout,
                    mediator.AttachPath,
                    mediator.MediatorType,
                    EndpointAddressId = mediator.RequestEndPoint?.Id,
                }).ToList(),
                RegexRollList = regexRollList.Select(regexRoll => new
                {
                    regexRoll.Id,
                    regexRoll.Name,
                    regexRoll.Description,
                    regexRoll.Pattern,
                }).ToList(),
                MediatorRegexList = mediatorRegexList.Select(regex => new
                {
                    MediatorId = regex.Mediator.Id,
                    RegexRollId = regex.RegexRoll.Id,
                    regex.RegexInput,
                    regex.LogPort,
                    regex.ReplacePattern,
                    regex.IsActive
                }).ToList(),
                ApiRegexList = apiRegexList.Select(regex => new
                {
                    ApiSoapAction = regex.ModuleApi.SoapAction,
                    ApiOperationId = regex.ModuleApi.OperationId,
                    ApiApiUrl = regex.ModuleApi.ApiUrl,
                    RegexRollId = regex.RegexRoll.Id,
                    regex.RegexInput,
                    ModuleApiLogPort = regex.LogPort,
                    regex.ReplacePattern,
                    regex.IsActive
                }).ToList(),
                EndpointList = endPointList.Select(endpoint => new
                {
                    Address = "x",
                    endpoint.Id,
                    endpoint.Name,
                    endpoint.CommunicationType,
                    endpoint.ThumbPrint,
                    endpoint.IncludeCertificate,
                    endpoint.QueueUsername,
                    endpoint.QueuePassword,
                    endpoint.UpdateAt
                }).ToList(),
                ApiStepList = apiStepList.Select(apiStep => new
                {
                    apiStep.Id,
                    apiStep.AttachPath,
                    MediatorId = apiStep.Mediator.Id,
                    ModuleApiSoapAction = apiStep.ModuleApi.SoapAction,
                    ModuleApiOperationId = apiStep.ModuleApi.OperationId,
                    ModuleApiApiUrl = apiStep.ModuleApi.ApiUrl,
                    apiStep.Name,
                    apiStep.NameSpace,
                    EndpointAddressId = apiStep.RequestEndPoint?.Id,
                    apiStep.RequestTimeout,
                    apiStep.Reversible,
                    apiStep.Step,
                    apiStep.RequestQueue,
                    apiStep.ResponseQueue,
                    apiStep.OperationKind,
                    apiStep.SkipProviderErrors,
                    apiStep.Zone,
                    apiStep.IsIgnoreCookie,
                    apiStep.CryptographyAlgorithm,
                    apiStep.IsActive,
                    apiStep.MediatorStepKind,
                    apiStep.StepRunningKind,
                    apiStep.SendAckBeforeProcess,
                    apiStep.UsingVersion,
                    apiStep.ParentStepId,
                    apiStep.UseSimulator,
                    apiStep.PersistEndpointReq,
                    apiStep.UseHttpRequestQueue,
                    apiStep.ClientAccessKind,
                    apiStep.RecordStepData,
                    apiStep.IsServiceLevelTransaction,
                    apiStep.RequestBodyLogState,
                    apiStep.ResponseBodyLogState
                }).ToList(),
                ApiStepHeaderList = apiStepHeaders.Select(apiStepHeader => new
                {
                    apiStepHeader.Id,
                    apiStepHeader.IsActive,
                    apiStepHeader.OutgoingName,
                    apiStepHeader.MediatorId,
                    apiStepHeader.IncomingName,
                    apiStepHeader.HeaderType,
                    apiStepHeader.HeaderInput,
                    apiStepHeader.Value,
                    apiStepHeader.SystemHeaderType,
                    apiStepHeader.SoapAction,
                    apiStepHeader.OperationId,
                    apiStepHeader.ApiUrl,
                    apiStepHeader.ModuleApiStepId
                }).ToList(),
                ApiList = apiList.Select(api => new
                {
                    api.Id,
                    api.Module.ModuleType,
                    api.ApiName,
                    api.ApiUrl,
                    api.IrreversibleMediator,
                    api.IrReversibleByClient,
                    api.IsActive,
                    api.MediatorNamespace,
                    api.MethodType,
                    api.NoLogItems,
                    api.OperationId,
                    api.SoapAction,
                    api.RequestTimeout,
                    api.SoapOutputTag,
                    api.Zone,
                    api.SkipFailedReverse,
                    api.RunningStrategy,
                    api.LastIterationMediatorIndex,
                    api.MaxCountInGroupServices,
                    api.EnableCaching,
                    api.CacheValidResponse,
                    api.CacheExpireTime,
                    api.CacheId,
                    api.ExecuteMode,
                    api.SameSessionPattern,
                    api.EnableTransactionGroup,
                    api.EnableTransactionReverseGroup,
                    api.CountTransactionGroup,
                    api.ReverseGroupConfig,
                    api.InsertRequestBody,
                    api.InsertResponseBody,
                    api.DisableRequestLog,
                    api.IsIgnoreCookie,
                    api.RsCodePath,
                    api.Description,
                    api.ValidateRequestByInputType,
                    api.SendAckBeforeProcess,
                    api.ShowSystemResponseHeaders,
                    api.LogState,
                    api.RequestBodyLogState,
                    api.ResponseBodyLogState,
                    api.TransactionQueue
                }).ToList(),
                SoapModuleApiReplaceItemList = soapModuleApiReplaceItemList.Select(s => new
                {
                    s.ItemRoute,
                    s.ModuleApiId,
                    s.ReplaceName,
                    s.ModuleApi.OperationId,
                    s.ModuleApi.ApiUrl,
                    s.ModuleApi.SoapAction
                }).ToList(),
                InputTypeList = moduleApiInputOutputTypeList.Select(inputType => new
                {
                    inputType.Id,
                    BankId = inputType.Bank.Id,
                    inputType.Cs,
                    inputType.Dll,
                    inputType.Description,
                    inputType.IsOutput,
                    inputType.IsActive,
                    ModuleApiId = inputType.ModuleApi.Id,
                    ApiOperationId = inputType.ModuleApi.OperationId,
                    ApiApiUrl = inputType.ModuleApi.ApiUrl,
                    ApiSoapAction = inputType.ModuleApi.SoapAction,
                }).ToList(),
                CacheItemList = moduleApiCacheItemList.Select(cacheItem => new
                {
                    cacheItem.Id,
                    cacheItem.InputSelectorString,
                    ModuleApiId = cacheItem.ModuleApi.Id,
                    ApiOperationId = cacheItem.ModuleApi.OperationId,
                    ApiApiUrl = cacheItem.ModuleApi.ApiUrl,
                    ApiSoapAction = cacheItem.ModuleApi.SoapAction,
                }).ToList(),
                ModuleApiAppSettingList = moduleApiAppSettingList.Select(apiAppSetting => new
                {
                    apiAppSetting.AppSettingId,
                    apiAppSetting.ModuleApi.SoapAction,
                    apiAppSetting.ModuleApi.OperationId,
                    apiAppSetting.ModuleApi.ApiUrl,
                }).ToList(),
                AppSettingList = appSettingList.Select(appSetting => new
                {
                    appSetting.Id,
                    appSetting.Key,
                    Value = appSetting.ConfigType == ConfigType.Business ? appSetting.Value : "x",
                    appSetting.Group,
                    appSetting.Description,
                    appSetting.ConfigType,
                    IsEncrypted = appSetting.ConfigType == ConfigType.Business ? appSetting.IsEncrypted : false
                }).ToList(),
                ModuleApiPropList = moduleApiPropList.Select(moduleApiProp => new
                {
                    moduleApiProp.Id,
                    moduleApiProp.Name,
                    moduleApiProp.DefaultValue,
                    moduleApiProp.Description,
                    moduleApiProp.ModuleApi.SoapAction,
                    moduleApiProp.ModuleApi.OperationId,
                    moduleApiProp.ModuleApi.ApiUrl,
                }).ToList(),
                ModuleApiStaticValueList = staticValueList.Select(staticValue => new
                {
                    staticValue.Id,
                    staticValue.Name,
                    staticValue.Value,
                    staticValue.Description,
                    staticValue.ModuleApi.SoapAction,
                    staticValue.ModuleApi.OperationId,
                    staticValue.ModuleApi.ApiUrl,
                }).ToList(),

                ModuleApiStepDataMappingList = moduleApiStepDataMappingList.Select(moduleApiStepDataMapping => new
                {
                    moduleApiStepDataMapping.Id,
                    moduleApiStepDataMapping.MappingArea,
                    moduleApiStepDataMapping.ContentType,
                    moduleApiStepDataMapping.Headers,
                    moduleApiStepDataMapping.Content,
                    moduleApiStepDataMapping.ContentArray,
                    moduleApiStepDataMapping.HttpStatusCode,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepDataMapping.ModuleApiStep.Step,
                    moduleApiStepDataMapping.ModuleApiStep.OperationKind,
                    ModuleApiStepId = moduleApiStepDataMapping.ModuleApiStep.Id,
                }).ToList(),

                ModuleApiStepPropMappingList = moduleApiStepPropMappingList.Select(moduleApiStepPropMapping => new
                {
                    moduleApiStepPropMapping.Id,
                    moduleApiStepPropMapping.ValuePlace,
                    moduleApiStepPropMapping.PropName,
                    moduleApiStepPropMapping.PropValuePaths,
                    moduleApiStepPropMapping.ContentType,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepPropMapping.ModuleApiStep.Step,
                    moduleApiStepPropMapping.ModuleApiStep.OperationKind,
                    ModuleApiStepId = moduleApiStepPropMapping.ModuleApiStep.Id,
                }).ToList(),

                ModuleApiStepDecisionList = moduleApiStepDecisionList.Select(moduleApiStepDecision => new
                {
                    moduleApiStepDecision.Id,
                    moduleApiStepDecision.Index,
                    moduleApiStepDecision.Kind,
                    moduleApiStepDecision.Parameter,
                    moduleApiStepDecision.ParamType,
                    moduleApiStepDecision.Condition,
                    moduleApiStepDecision.Value,
                    moduleApiStepDecision.GotoIndex,
                    moduleApiStepDecision.Response,
                    moduleApiStepDecision.HttpStatusCode,
                    moduleApiStepDecision.ContentType,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepDecision.ModuleApiStep.Step,
                    moduleApiStepDecision.ModuleApiStep.OperationKind,
                    ModuleApiStepId = moduleApiStepDecision.ModuleApiStep.Id,
                }).ToList(),

                ApiHeaderList = apiHeaders.Select(apiHeader => new
                {
                    apiHeader.Id,
                    apiHeader.IsActive,
                    apiHeader.OutgoingName,
                    apiHeader.IncomingName,
                    apiHeader.HeaderType,
                    apiHeader.SoapAction,
                    apiHeader.OperationId,
                    apiHeader.ApiUrl,
                    apiHeader.HeaderInput,
                    apiHeader.Value,
                    apiHeader.SystemHeaderType
                }).ToList(),

                SelectedApiStepIdList = selectedApiStepList.ToList(),

            };
            var json = response.ToSafeJson();

            _logger.LogDebug($"response json : {json}");
            _logger.LogInformation($"ModuleApi list download completed successfully. ModuleId: {moduleId}");

            return json;

        }

        public async Task<object> GetFullModuleApi(int moduleId, int moduleApiId)
        {
            _logger.LogInformation($"Starting GetFullModuleApi. ModuleId: {moduleId}, ModuleApiId: {moduleApiId}");

            var apiList = await context.ModuleApis.Where(a => a.ModuleId == moduleId && a.Id == moduleApiId)
                .Include(a => a.Module)
                .Include(a => a.ModuleCacheApiItems)
                .Include(a => a.ModuleApiAppSettings).ThenInclude(x => x.AppSetting)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.Mediator).ThenInclude(x => x.RequestEndPoint)
                .Include(a => a.SoapModuleApiReplaceItems).ThenInclude(x => x.ModuleApi)
                .Include(a => a.ModuleApiRegexes).ThenInclude(x => x.RegexRoll)
                .Include(a => a.Headers)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.Headers)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.RequestEndPoint)

                .Include(a => a.ModuleApiProps)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepDataMapping)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepPropMappings)
                .Include(a => a.ModuleApiSteps).ThenInclude(x => x.ModuleApiStepDecisions)

                .Include("ModuleApiSteps.ModuleApi")
                .ToListAsync();

            _logger.LogInformation($"Main ModuleApis query completed. ModuleId: {moduleId}, ModuleApiId: {moduleApiId}, ApisLoaded: {apiList.Count}");
            _logger.LogDebug($"Main ModuleApis query completed. apiList : {apiList?.ToSafeJson()}");

            var apiStepList = apiList.SelectMany(x => x.ModuleApiSteps).ToList();
            var apiRegexList = apiList.SelectMany(x => x.ModuleApiRegexes).ToList();
            var soapModuleApiReplaceItemList = apiList.SelectMany(x => x.SoapModuleApiReplaceItems);
            var moduleApiInputOutputTypeList = apiList.SelectMany(x => x.ModuleApiInputOutputTypes);
            var moduleApiCacheItemList = apiList.SelectMany(x => x.ModuleCacheApiItems);
            var moduleApiAppSettingList = apiList.SelectMany(x => x.ModuleApiAppSettings);

            var moduleApiHeaderList = apiList.SelectMany(x => x.Headers);
            var transformApiHeaders = moduleApiHeaderList.OfType<TransformHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName ?? a.IncomingName, IsActive = a.IsActive, IncomingName = a.IncomingName, HeaderType = a.HeaderType, HeaderInput = "TransformHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, ApiUrl = a.ModuleApi.ApiUrl });
            var staticApiHeaders = moduleApiHeaderList.OfType<StaticHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, IsActive = a.IsActive, HeaderInput = "StaticHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, Value = a.Value, ApiUrl = a.ModuleApi.ApiUrl });
            var systemApiHeaders = moduleApiHeaderList.OfType<SystemHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, IsActive = a.IsActive, HeaderInput = "SystemHeader", SoapAction = a.ModuleApi.SoapAction, OperationId = a.ModuleApi.OperationId, SystemHeaderType = a.SystemHeaderType, ApiUrl = a.ModuleApi.ApiUrl });
            var apiHeaders = transformApiHeaders.Union(staticApiHeaders).Union(systemApiHeaders);

            var moduleApiStepHeaderList = apiList.SelectMany(x => x.ModuleApiSteps.SelectMany(s => s.Headers)).ToList();
            var transformStepHeaders = moduleApiStepHeaderList.OfType<TransformHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName ?? a.IncomingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, IncomingName = a.IncomingName, HeaderType = a.HeaderType, HeaderInput = "TransformHeader", SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var staticStepHeaders = moduleApiStepHeaderList.OfType<StaticHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, HeaderInput = "StaticHeader", Value = a.Value, SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var systemStepHeaders = moduleApiStepHeaderList.OfType<SystemHeader>().Select(a => new HeadersModel() { Id = a.Id, OutgoingName = a.OutgoingName, MediatorId = a.ModuleApiStep.Mediator.Id, IsActive = a.IsActive, HeaderInput = "SystemHeader", SystemHeaderType = a.SystemHeaderType, SoapAction = a.ModuleApiStep?.ModuleApi?.SoapAction, OperationId = a.ModuleApiStep?.ModuleApi?.OperationId, ApiUrl = a.ModuleApiStep?.ModuleApi?.ApiUrl, ModuleApiStepId = a.ModuleApiStep?.Id });
            var apiStepHeaders = transformStepHeaders.Union(staticStepHeaders).Union(systemStepHeaders);

            var mediatorList = apiStepList.Select(s => s.Mediator).Distinct().ToList();
            var endPointList = apiStepList.Where(x => x.RequestEndPoint != null).Select(s => s.RequestEndPoint).Distinct().ToList();
            //var mediatorList = await context.Mediators..ToListAsync();
            //var mediatorList = await context.Mediators.Where(x => mediatorIdList.Contains(x.Id)).ToListAsync();
            //var mediatorRegexList = await context.MediatorRegexs.ToListAsync();
            var mediatorRegexList = await context.MediatorRegexs.Where(x => mediatorList.Select(y => y.Id).Contains(x.Mediator.Id)).ToListAsync();
            //var endPointList = await context.RequestEndPoints.ToListAsync();
            //var endPointList = await context.RequestEndPoints.Where(x => endPointIdList.Contains(x.Id)).ToListAsync();
            var regexRollList = await context.RegexRolls.ToListAsync();
            var appSettingList = await context.AppSettings.ToListAsync();

            _logger.LogInformation($"Supporting data loaded. ModuleId: {moduleId}, Mediators: {mediatorList.Count}, " +
                                   $"Endpoints: {endPointList.Count}, MediatorRegexes: {mediatorRegexList.Count}, " +
                                   $"RegexRolls: {regexRollList.Count}, AppSettings: {appSettingList.Count}");

            var moduleApiPropList = apiList.SelectMany(x => x.ModuleApiProps);
            var moduleApiStaticValueList = apiList.SelectMany(x => x.StaticValues);

            var moduleApiStepDataMappingList = apiStepList.Where(x => x.ModuleApiStepDataMapping != null).Select(s => s.ModuleApiStepDataMapping).Distinct().ToList();
            var moduleApiStepPropMappingList = apiStepList.Where(x => x.ModuleApiStepPropMappings != null).SelectMany(x => x.ModuleApiStepPropMappings).Distinct().ToList();
            var moduleApiStepDecisionList = apiStepList.Where(x => x.ModuleApiStepDecisions != null).SelectMany(x => x.ModuleApiStepDecisions).Distinct().ToList();

            var inputTypeList = await context.ModuleApiInputOutputTypes.Where(x => x.ModuleApi.ModuleId == moduleId)
                .Include(a => a.Bank)
                .Include(a => a.ModuleApi)
                .ToListAsync();

            _logger.LogInformation($"Advanced entities extracted. ModuleId: {moduleId},  " +
                                    $"DataMappings: {moduleApiStepDataMappingList.Count}, " +
                                    $"PropMappings: {moduleApiStepPropMappingList.Count}, Decisions: {moduleApiStepDecisionList.Count}, " +
                                    $"InputTypes: {inputTypeList.Count}");

            var response = new
            {
                apiList.FirstOrDefault()?.Module,
                MediatorList = mediatorList.Select(mediator => new
                {
                    Guid = mediator.Id,
                    mediator.Name,
                    Namespace = mediator.NameSpace,
                    mediator.Reversible,
                    mediator.SkipProviderErrors,
                    mediator.Zone,
                    mediator.RequestTimeout,
                    mediator.AttachPath,
                    mediator.MediatorType,
                    EndpointAddressId = mediator.RequestEndPoint?.Id,
                }).ToList(),
                RegexRollList = regexRollList.Select(regexRoll => new
                {
                    regexRoll.Id,
                    regexRoll.Name,
                    regexRoll.Description,
                    regexRoll.Pattern,
                }).ToList(),
                MediatorRegexList = mediatorRegexList.Select(regex => new
                {
                    MediatorId = regex.Mediator.Id,
                    RegexRollId = regex.RegexRoll.Id,
                    regex.RegexInput,
                    regex.LogPort,
                    regex.ReplacePattern,
                    regex.IsActive
                }).ToList(),
                ApiRegexList = apiRegexList.Select(regex => new
                {
                    ApiSoapAction = regex.ModuleApi.SoapAction,
                    ApiOperationId = regex.ModuleApi.OperationId,
                    ApiApiUrl = regex.ModuleApi.ApiUrl,
                    RegexRollId = regex.RegexRoll.Id,
                    regex.RegexInput,
                    ModuleApiLogPort = regex.LogPort,
                    regex.ReplacePattern,
                    regex.IsActive
                }).ToList(),
                EndpointList = endPointList.Select(endpoint => new
                {
                    Address = "x",
                    endpoint.Id,
                    endpoint.Name,
                    endpoint.ThumbPrint,
                    endpoint.IncludeCertificate
                }).ToList(),
                ApiStepList = apiStepList.Select(apiStep => new
                {
                    ApiStepId = apiStep.Id,
                    apiStep.AttachPath,
                    apiStep.RequestQueue,
                    apiStep.ResponseQueue,
                    MediatorId = apiStep.Mediator.Id,
                    ModuleApiSoapAction = apiStep.ModuleApi.SoapAction,
                    ModuleApiOperationId = apiStep.ModuleApi.OperationId,
                    ModuleApiApiUrl = apiStep.ModuleApi.ApiUrl,
                    apiStep.Name,
                    apiStep.NameSpace,
                    EndpointAddressId = apiStep.RequestEndPoint?.Id,
                    EndpointAddressName = apiStep.RequestEndPoint?.Name,
                    apiStep.RequestTimeout,
                    apiStep.Reversible,
                    apiStep.Step,
                    apiStep.SkipProviderErrors,
                    apiStep.Zone,
                    apiStep.IsIgnoreCookie,
                    apiStep.CryptographyAlgorithm,
                    apiStep.IsActive,
                    MediatorStepKind = apiStep.MediatorStepKind.ToString(),
                    StepRunningKind = apiStep.StepRunningKind.ToString(),
                    apiStep.SendAckBeforeProcess,
                    apiStep.UsingVersion,
                    apiStep.UseSimulator,
                    apiStep.PersistEndpointReq,
                    apiStep.UseHttpRequestQueue,
                    apiStep.OperationKind,
                    apiStep.ParentStepId,
                    ClientAccessKind = apiStep.ClientAccessKind.ToString(),
                    apiStep.RecordStepData,
                    apiStep.IsServiceLevelTransaction,
                    apiStep.RequestBodyLogState,
                    apiStep.ResponseBodyLogState,
                }).OrderBy(m => m.Step).ToList(),
                ApiStepHeaderList = apiStepHeaders.Select(apiStepHeader => new
                {
                    apiStepHeader.Id,
                    apiStepHeader.IsActive,
                    apiStepHeader.OutgoingName,
                    apiStepHeader.MediatorId,
                    apiStepHeader.IncomingName,
                    apiStepHeader.HeaderType,
                    apiStepHeader.HeaderInput,
                    apiStepHeader.Value,
                    apiStepHeader.SystemHeaderType,
                    apiStepHeader.SoapAction,
                    apiStepHeader.ApiUrl,
                    apiStepHeader.OperationId,
                    apiStepHeader.ModuleApiStepId
                }).ToList(),
                ApiList = apiList.Select(api => new
                {
                    api.Id,
                    api.Module.ModuleType,
                    api.ApiName,
                    api.ApiUrl,
                    api.IrreversibleMediator,
                    api.IrReversibleByClient,
                    api.IsActive,
                    api.MediatorNamespace,
                    MethodType = api.MethodType.ToString(),
                    api.NoLogItems,
                    api.OperationId,
                    api.SoapAction,
                    api.RequestTimeout,
                    api.SoapOutputTag,
                    api.Zone,
                    api.SkipFailedReverse,
                    api.RunningStrategy,
                    api.LastIterationMediatorIndex,
                    api.MaxCountInGroupServices,
                    api.EnableCaching,
                    api.CacheValidResponse,
                    api.CacheExpireTime,
                    api.CacheId,
                    api.ExecuteMode,
                    api.SameSessionPattern,
                    api.EnableTransactionGroup,
                    api.EnableTransactionReverseGroup,
                    api.CountTransactionGroup,
                    api.ReverseGroupConfig,
                    api.InsertRequestBody,
                    api.InsertResponseBody,
                    api.DisableRequestLog,
                    api.IsIgnoreCookie,
                    api.RsCodePath,
                    api.Description,
                    api.ValidateRequestByInputType,
                    api.SendAckBeforeProcess,
                    api.IsCircuitBreakerActive,
                    api.ShowSystemResponseHeaders,
                    api.LogState,
                    api.RequestBodyLogState,
                    api.ResponseBodyLogState,
                    api.TransactionQueue,
                }).ToList(),
                SoapModuleApiReplaceItemList = soapModuleApiReplaceItemList.Select(s => new
                {
                    s.ItemRoute,
                    s.ModuleApiId,
                    s.ReplaceName,
                    s.ModuleApi.OperationId,
                    s.ModuleApi.ApiUrl,
                    s.ModuleApi.SoapAction
                }).ToList(),
                InputTypeList = moduleApiInputOutputTypeList.Select(inputType => new
                {
                    inputType.Id,
                    BankId = inputType.Bank.Id,
                    inputType.Cs,
                    inputType.Dll,
                    inputType.Description,
                    inputType.IsOutput,
                    inputType.IsActive,
                    ModuleApiId = inputType.ModuleApi.Id,
                    ApiOperationId = inputType.ModuleApi.OperationId,
                    ApiApiUrl = inputType.ModuleApi.ApiUrl,
                    ApiSoapAction = inputType.ModuleApi.SoapAction,
                }).ToList(),
                CacheItemList = moduleApiCacheItemList.Select(cacheItem => new
                {
                    cacheItem.Id,
                    cacheItem.InputSelectorString,
                    ModuleApiId = cacheItem.ModuleApi.Id,
                    ApiOperationId = cacheItem.ModuleApi.OperationId,
                    ApiApiUrl = cacheItem.ModuleApi.ApiUrl,
                    ApiSoapAction = cacheItem.ModuleApi.SoapAction,
                }).ToList(),
                ModuleApiAppSettingList = moduleApiAppSettingList.Select(apiAppSetting => new
                {
                    apiAppSetting.AppSettingId,
                    apiAppSetting.ModuleApi.SoapAction,
                    apiAppSetting.ModuleApi.ApiUrl,
                    apiAppSetting.ModuleApi.OperationId,
                }).ToList(),
                AppSettingList = appSettingList.Select(appSetting => new
                {
                    appSetting.Id,
                    appSetting.Key,
                    Value = appSetting.ConfigType == ConfigType.Business ? appSetting.Value : "x",
                    appSetting.Group,
                    appSetting.Description,
                    appSetting.ConfigType,
                    IsEncrypted = appSetting.ConfigType == ConfigType.Business ? appSetting.IsEncrypted : false
                }).ToList(),
                ModuleApiPropList = moduleApiPropList.Select(moduleApiProp => new
                {
                    moduleApiProp.Id,
                    moduleApiProp.Name,
                    moduleApiProp.DefaultValue,
                    moduleApiProp.Description,
                    moduleApiProp.ModuleApi.SoapAction,
                    moduleApiProp.ModuleApi.ApiUrl,
                    moduleApiProp.ModuleApi.OperationId,
                }).ToList(),
                ModuleApiStaticValueList = moduleApiStaticValueList.Select(moduleApiStaticValue => new
                {
                    moduleApiStaticValue.Id,
                    moduleApiStaticValue.Name,
                    moduleApiStaticValue.Value,
                    moduleApiStaticValue.Description,
                    moduleApiStaticValue.ModuleApi.SoapAction,
                    moduleApiStaticValue.ModuleApi.ApiUrl,
                    moduleApiStaticValue.ModuleApi.OperationId,
                }).ToList(),

                ModuleApiStepDataMappingList = moduleApiStepDataMappingList.Select(moduleApiStepDataMapping => new
                {
                    moduleApiStepDataMapping.Id,
                    moduleApiStepDataMapping.MappingArea,
                    moduleApiStepDataMapping.ContentType,
                    moduleApiStepDataMapping.Headers,
                    moduleApiStepDataMapping.Content,
                    moduleApiStepDataMapping.ContentArray,
                    moduleApiStepDataMapping.HttpStatusCode,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepDataMapping.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepDataMapping.ModuleApiStep.Step,
                    ModuleApiStepId = moduleApiStepDataMapping.ModuleApiStep.Id,
                    moduleApiStepDataMapping.ModuleApiStep.ParentStepId,
                }).ToList(),

                ModuleApiStepPropMappingList = moduleApiStepPropMappingList.Select(moduleApiStepPropMapping => new
                {
                    moduleApiStepPropMapping.Id,
                    moduleApiStepPropMapping.ValuePlace,
                    moduleApiStepPropMapping.PropName,
                    moduleApiStepPropMapping.PropValuePaths,
                    moduleApiStepPropMapping.ContentType,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepPropMapping.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepPropMapping.ModuleApiStep.Step,
                    ModuleApiStepId = moduleApiStepPropMapping.ModuleApiStep.Id,
                    moduleApiStepPropMapping.ModuleApiStep.ParentStepId,

                }).ToList(),

                ModuleApiStepDecisionList = moduleApiStepDecisionList.Select(moduleApiStepDecision => new
                {
                    moduleApiStepDecision.Id,
                    moduleApiStepDecision.Index,
                    moduleApiStepDecision.Kind,
                    moduleApiStepDecision.Parameter,
                    moduleApiStepDecision.ParamType,
                    moduleApiStepDecision.Condition,
                    moduleApiStepDecision.Value,
                    moduleApiStepDecision.GotoIndex,
                    moduleApiStepDecision.Response,
                    moduleApiStepDecision.HttpStatusCode,
                    moduleApiStepDecision.ContentType,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.SoapAction,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.OperationId,
                    moduleApiStepDecision.ModuleApiStep.ModuleApi.ApiUrl,
                    moduleApiStepDecision.ModuleApiStep.Step,
                    ModuleApiStepId = moduleApiStepDecision.ModuleApiStep.Id,
                    moduleApiStepDecision.ModuleApiStep.ParentStepId,

                }).ToList(),

                ApiHeaderList = apiHeaders.Select(apiHeader => new
                {
                    apiHeader.Id,
                    apiHeader.IsActive,
                    apiHeader.OutgoingName,
                    apiHeader.IncomingName,
                    apiHeader.HeaderType,
                    apiHeader.SoapAction,
                    apiHeader.OperationId,
                    apiHeader.ApiUrl,
                    apiHeader.HeaderInput,
                    apiHeader.Value,
                    apiHeader.SystemHeaderType
                }).ToList(),

            };

            _logger.LogDebug($"response json : {response.ToSafeJson()}");
            _logger.LogInformation($"Full ModuleApi retrieval completed successfully. ModuleId: {moduleId}, ModuleApiId: {moduleApiId}");

            return response;
        }

        public async Task<List<string>> ImportApisAsync(string fileString, List<ModuleApiCreateModel> moduleApiCreateModels, int moduleId, bool isClone)
        {
            _logger.LogInformation($"Starting ImportApisAsync. ModuleId: {moduleId}, ApiCount: {moduleApiCreateModels?.Count ?? 0}, IsClone: {isClone}");
            _logger.LogDebug($"Starting ImportApisAsync. ModuleId: {moduleId}, ApiCount: {moduleApiCreateModels?.ToSafeJson()}, IsClone: {isClone}");

            var desetilizedModel = fileString.JsonDeserialize<DeserilizedApiModel>();  //serializer.Deserialize<DeserilizedApiModel>(fileString);
            var parentStepIdList = new Dictionary<string, string>();
            var selectedApiStepIdJson = desetilizedModel?.SelectedApiStepIdList?.ToSafeJson();

            var isImportStep = (moduleId == 0) && (moduleApiCreateModels.Count == 1);

            _logger.LogInformation($"Import mode determined. IsImportStep: {isImportStep}, ModuleId: {moduleId}");

            if (isImportStep)
            {
                var moduleApiCreateModel = moduleApiCreateModels.FirstOrDefault();

                var firstApi = desetilizedModel.ApiList.FirstOrDefault();
                if (firstApi == null || desetilizedModel?.ApiList?.Count() != 1 || moduleApiCreateModel == null || string.IsNullOrEmpty(selectedApiStepIdJson))
                {
                    throw _moduleApiExceptionFactory.InvalidFile();
                }
                moduleApiCreateModel.OperationId = firstApi.OperationId;
                moduleApiCreateModel.ApiUrl = firstApi.ApiUrl;

                _logger.LogInformation($"Import step configured. OperationId: {firstApi.OperationId}, ApiUrl: {firstApi.ApiUrl}");
            }
            //foreach (var endpoint in desetilizedModel.EndpointList)
            //    await _endpointService.AddEndpointAsync(endpoint, true);

            if (!isImportStep)
            {
                foreach (var regexRoll in desetilizedModel.RegexRollList)
                    await _regexRollService.AddRegexRollAsync(regexRoll);

                _logger.LogInformation($"RegexRoll import completed");
            }

            //foreach (var mediator in desetilizedModel.MediatorList)
            //    await _mediatorService.AddMediatorAsync(mediator);

            //foreach (var mediatorRegex in desetilizedModel.MediatorRegexList)
            //    await _mediatorService.AddMediatorRegexAsync(mediatorRegex, true);

            List<string> appSettingAdded = new List<string>();
            if (!isImportStep)
            {
                _logger.LogInformation($"Starting AppSetting import. ");

                foreach (var appSetting in desetilizedModel.AppSettingList)
                {
                    if (desetilizedModel.ModuleApiAppSettingList.Any(x => x.AppSettingId == appSetting.Id))
                    {
                        if (await _appSettingService.AddAppSettingAsync(appSetting, true) != null)
                            appSettingAdded.Add(appSetting.Id.ToString());
                    }
                }

                _logger.LogInformation($"AppSetting import completed.");
            }

            _logger.LogInformation($"Starting moduleApi processing loop. ApiCount: {moduleApiCreateModels.Count}");

            foreach (var moduleApiCreateModel in moduleApiCreateModels)
            {
                string
                    orgOperId = moduleApiCreateModel.OperationId.ToString(),
                    orgApiUrl = moduleApiCreateModel.ApiUrl.ToString();

                ModuleApi existModuleApi;
                if (!isImportStep)
                    existModuleApi = await AddModuleApiFromImportAsync(moduleApiCreateModel, moduleId, isClone);
                else
                {
                    existModuleApi = await context.ModuleApis.
                        Include(s => s.Module).
                        FirstOrDefaultAsync(s => s.Id == moduleApiCreateModel.Id);
                    if (existModuleApi == null)
                    {
                        _logger.LogError($"ModuleApiId {moduleApiCreateModel.Id} not found.");
                        throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiCreateModel.Id.Value);
                    }
                    moduleApiCreateModel.ModuleType = existModuleApi.Module.ModuleType;

                    _logger.LogDebug($"Existing ModuleApi fetched. existModuleApi: {existModuleApi.ToSafeJson()}");
                }


                List<SoapModuleApiReplaceItemImportModel> selectedSoapModuleApiReplaces = new List<SoapModuleApiReplaceItemImportModel>();
                List<ModuleApiStepImportModel> selectedApiSteps = new List<ModuleApiStepImportModel>();
                List<ApiRegexCreateModel> selectedApiRegexes = new List<ApiRegexCreateModel>();
                List<ApiInputOutputTypeCreateModel> selectedApiInputTypes = new List<ApiInputOutputTypeCreateModel>();
                List<ModuleApiCacheItemCreateModel> selectedApiCacheItems = new List<ModuleApiCacheItemCreateModel>();
                List<ModuleApiAppSettingCreateModel> selectedApiModuleApiAppSettings = new List<ModuleApiAppSettingCreateModel>();
                List<HeadersModel> selectedApiModuleApiHeaders = new List<HeadersModel>();
                List<HeadersModel> selectedModuleApiStepHeaders = new List<HeadersModel>();
                List<ModuleApiPropImportModel> selectedModuleApiProps = new List<ModuleApiPropImportModel>();
                List<ModuleApiStaticValueImportModel> selectedModuleApiStaticValues = new List<ModuleApiStaticValueImportModel>();
                List<ModuleApiStepDataMappingImportModel> selectedModuleApiStepDataMappings = new List<ModuleApiStepDataMappingImportModel>();
                List<ModuleApiStepPropMappingImportModel> selectedModuleApiStepPropMappings = new List<ModuleApiStepPropMappingImportModel>();
                List<ModuleApiStepDecisionImportModel> selectedModuleApiStepDecisions = new List<ModuleApiStepDecisionImportModel>();

                var existStaticValue = new List<ServiceBus.ApiGateway.Core.Business.Entities.StaticValue>();

                if (!isImportStep)
                {
                    existStaticValue = await _staticValueService.GetStaticValueWithTableNameAsync("moduleApi", existModuleApi.Id);
                }

                if (!isImportStep)
                {
                    if (moduleApiCreateModel.ModuleType == ModuleType.Soap)
                    {
                        selectedSoapModuleApiReplaces = desetilizedModel.SoapModuleApiReplaceItemList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        selectedApiSteps = desetilizedModel.ApiStepList.Where(x => x.ModuleApiSoapAction == existModuleApi.SoapAction).OrderBy(s => s.ParentStepId).ToList();
                        selectedApiRegexes = desetilizedModel.ApiRegexList.Where(x => x.ApiSoapAction == existModuleApi.SoapAction).ToList();
                        selectedApiInputTypes = desetilizedModel.InputTypeList.Where(x => x.ApiSoapAction == existModuleApi.SoapAction).ToList();
                        selectedApiCacheItems = desetilizedModel.CacheItemList.Where(x => x.ApiSoapAction == existModuleApi.SoapAction).ToList();
                        selectedApiModuleApiAppSettings = desetilizedModel.ModuleApiAppSettingList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ApiHeaderList != null && desetilizedModel.ApiHeaderList.Any())
                            selectedApiModuleApiHeaders = desetilizedModel.ApiHeaderList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ApiStepHeaderList != null && desetilizedModel.ApiStepHeaderList.Any())
                            selectedModuleApiStepHeaders = desetilizedModel.ApiStepHeaderList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiPropList != null && desetilizedModel.ModuleApiPropList.Any())
                            selectedModuleApiProps = desetilizedModel.ModuleApiPropList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStaticValueList != null && desetilizedModel.ModuleApiStaticValueList.Any())
                            selectedModuleApiStaticValues = desetilizedModel.ModuleApiStaticValueList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepDataMappingList != null && desetilizedModel.ModuleApiStepDataMappingList.Any())
                            selectedModuleApiStepDataMappings = desetilizedModel.ModuleApiStepDataMappingList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepPropMappingList != null && desetilizedModel.ModuleApiStepPropMappingList.Any())
                            selectedModuleApiStepPropMappings = desetilizedModel.ModuleApiStepPropMappingList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepDecisionList != null && desetilizedModel.ModuleApiStepDecisionList.Any())
                            selectedModuleApiStepDecisions = desetilizedModel.ModuleApiStepDecisionList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                    }
                    else
                    {
                        selectedSoapModuleApiReplaces = desetilizedModel.SoapModuleApiReplaceItemList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        selectedApiSteps = desetilizedModel.ApiStepList.Where(x => x.ModuleApiApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).OrderBy(s => s.ParentStepId).ToList();
                        selectedApiRegexes = desetilizedModel.ApiRegexList.Where(x => x.ApiApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        selectedApiInputTypes = desetilizedModel.InputTypeList.Where(x => x.ApiApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        selectedApiCacheItems = desetilizedModel.CacheItemList.Where(x => x.ApiApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        selectedApiModuleApiAppSettings = desetilizedModel.ModuleApiAppSettingList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ApiHeaderList != null && desetilizedModel.ApiHeaderList.Any())
                            selectedApiModuleApiHeaders = desetilizedModel.ApiHeaderList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ApiStepHeaderList != null && desetilizedModel.ApiStepHeaderList.Any())
                            selectedModuleApiStepHeaders = desetilizedModel.ApiStepHeaderList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiPropList != null && desetilizedModel.ModuleApiPropList.Any())
                            selectedModuleApiProps = desetilizedModel.ModuleApiPropList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStaticValueList != null && desetilizedModel.ModuleApiStaticValueList.Any())
                            selectedModuleApiStaticValues = desetilizedModel.ModuleApiStaticValueList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();

                        if (desetilizedModel.ModuleApiStepDataMappingList != null && desetilizedModel.ModuleApiStepDataMappingList.Any())
                            selectedModuleApiStepDataMappings = desetilizedModel.ModuleApiStepDataMappingList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStepPropMappingList != null && desetilizedModel.ModuleApiStepPropMappingList.Any())
                            selectedModuleApiStepPropMappings = desetilizedModel.ModuleApiStepPropMappingList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStepDecisionList != null && desetilizedModel.ModuleApiStepDecisionList.Any())
                            selectedModuleApiStepDecisions = desetilizedModel.ModuleApiStepDecisionList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                    }
                }
                else
                {
                    if (moduleApiCreateModel.ModuleType == ModuleType.Soap)
                    {
                        selectedApiSteps = desetilizedModel.ApiStepList.Where(x => x.ModuleApiSoapAction == existModuleApi.SoapAction).OrderBy(s => s.ParentStepId).ToList();
                        if (desetilizedModel.ApiStepHeaderList != null && desetilizedModel.ApiStepHeaderList.Any())
                            selectedModuleApiStepHeaders = desetilizedModel.ApiStepHeaderList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiPropList != null && desetilizedModel.ModuleApiPropList.Any())
                            selectedModuleApiProps = desetilizedModel.ModuleApiPropList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepDataMappingList != null && desetilizedModel.ModuleApiStepDataMappingList.Any())
                            selectedModuleApiStepDataMappings = desetilizedModel.ModuleApiStepDataMappingList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepPropMappingList != null && desetilizedModel.ModuleApiStepPropMappingList.Any())
                            selectedModuleApiStepPropMappings = desetilizedModel.ModuleApiStepPropMappingList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                        if (desetilizedModel.ModuleApiStepDecisionList != null && desetilizedModel.ModuleApiStepDecisionList.Any())
                            selectedModuleApiStepDecisions = desetilizedModel.ModuleApiStepDecisionList.Where(x => x.SoapAction == existModuleApi.SoapAction).ToList();
                    }
                    else
                    {
                        selectedApiSteps = desetilizedModel.ApiStepList.Where(x => x.ModuleApiApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).OrderBy(s => s.ParentStepId).ToList();
                        if (desetilizedModel.ApiStepHeaderList != null && desetilizedModel.ApiStepHeaderList.Any())
                            selectedModuleApiStepHeaders = desetilizedModel.ApiStepHeaderList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiPropList != null && desetilizedModel.ModuleApiPropList.Any())
                            selectedModuleApiProps = desetilizedModel.ModuleApiPropList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStepDataMappingList != null && desetilizedModel.ModuleApiStepDataMappingList.Any())
                            selectedModuleApiStepDataMappings = desetilizedModel.ModuleApiStepDataMappingList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStepPropMappingList != null && desetilizedModel.ModuleApiStepPropMappingList.Any())
                            selectedModuleApiStepPropMappings = desetilizedModel.ModuleApiStepPropMappingList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                        if (desetilizedModel.ModuleApiStepDecisionList != null && desetilizedModel.ModuleApiStepDecisionList.Any())
                            selectedModuleApiStepDecisions = desetilizedModel.ModuleApiStepDecisionList.Where(x => x.ApiUrl.ToSafeUrl() == orgApiUrl.ToSafeUrl()).ToList();
                    }
                }

                _logger.LogInformation($"Selected entities for API. ModuleApiId: {existModuleApi.Id}, Steps: {selectedApiSteps.Count}, " +
                                        $"SoapReplaces: {selectedSoapModuleApiReplaces.Count}, Regexes: {selectedApiRegexes.Count}, " +
                                        $"InputTypes: {selectedApiInputTypes.Count}, CacheItems: {selectedApiCacheItems.Count}, " +
                                        $"AppSettings: {selectedApiModuleApiAppSettings.Count}, ApiHeaders: {selectedApiModuleApiHeaders.Count}, " +
                                        $"StepHeaders: {selectedModuleApiStepHeaders.Count}, Props: {selectedModuleApiProps.Count}, " +
                                        $"StaticValues: {selectedModuleApiStaticValues.Count}, DataMappings: {selectedModuleApiStepDataMappings.Count}, " +
                                        $"PropMappings: {selectedModuleApiStepPropMappings.Count}, Decisions: {selectedModuleApiStepDecisions.Count}");

                //

                _logger.LogInformation($"Starting endpoint import.  ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                foreach (var endPoint in desetilizedModel.EndpointList.Where(x => (selectedApiSteps.Select(s => s.EndpointAddressId).ToList().Contains(x.Id))))
                    await _endpointService.AddEndpointAsync(endPoint, true);

                _logger.LogInformation($"Finish endpoint import.  ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                _logger.LogInformation($"Starting mediator import.  ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                foreach (var mediator in desetilizedModel.MediatorList.Where(x => (selectedApiSteps.Select(s => s.MediatorId).ToList().Contains(x.Guid))))
                    await _mediatorService.AddMediatorAsync(mediator); //Mediators

                _logger.LogInformation($"Finish mediator import.  ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                _logger.LogInformation($"Starting mediator regex import.");

                foreach (var mediatorRegex in desetilizedModel.MediatorRegexList.Where(x => (selectedApiSteps.Select(s => s.MediatorId).ToList().Contains(x.MediatorId))))
                    await _mediatorService.AddMediatorRegexAsync(mediatorRegex, true, false);

                _logger.LogInformation($"Finish mediator regex import. ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");
                //

                _logger.LogInformation($"Starting SoapModuleApi replace items import.");

                foreach (var soapModuleApiReplaceItem in selectedSoapModuleApiReplaces)
                    await AddSoapModuleApiReplaceItemFromImportAsync(soapModuleApiReplaceItem, existModuleApi);

                _logger.LogInformation($"Starting SoapModuleApi replace items import. ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                if (!isImportStep)
                {
                    await _apiService.CheckModuleApiStepsFromImportAsync(selectedApiSteps, existModuleApi);

                    _logger.LogInformation($"Checked module API steps from import. ModuleApiId: {existModuleApi.Id}");
                }

                if (!isImportStep)
                {
                    //This delete all steps 
                    await RemoveOldNoMediatorServiceRecords(existModuleApi.Id);

                    _logger.LogInformation($"Removed all old no-mediator service records. ModuleApiId: {existModuleApi.Id}");
                }

                _logger.LogInformation($"Starting module API props import . ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                foreach (var moduleApiProp in selectedModuleApiProps)
                {
                    await _apiService.AddModuleApiProp(existModuleApi.Id,
                        new ModuleApiProp()
                        {
                            DefaultValue = moduleApiProp.DefaultValue,
                            Name = moduleApiProp.Name,
                            Description = moduleApiProp.Description
                        }, 0);
                }

                _logger.LogInformation($"Finished module API props import . ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                if (!isImportStep)
                {
                    _logger.LogInformation($"Starting static values import.ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                    foreach (var moduleApiStaticValue in selectedModuleApiStaticValues)
                    {
                        if (!existStaticValue.Any(x => x.Name.ToLower() == moduleApiStaticValue.Name.ToLower()))
                        {
                            await _staticValueService.AddStaticValueAsync(new StaticValue()
                            {
                                Value = moduleApiStaticValue.Value,
                                Name = moduleApiStaticValue.Name,
                                Description = moduleApiStaticValue.Description,
                                ModuleApiId = existModuleApi.Id
                            });
                        }
                    }

                    _logger.LogInformation($"Finished static values import.ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");
                }

                var allowDuplicateStepInsert = false;

                _logger.LogInformation($"Starting API steps processing.ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                foreach (var apiStep in selectedApiSteps)
                {
                    allowDuplicateStepInsert = false;
                    //Check for ParentId
                    if (isImportStep && apiStep.Id.HasValue && !string.IsNullOrEmpty(selectedApiStepIdJson) && !selectedApiStepIdJson.Contains(apiStep.Id.Value.ToString()))
                        continue;

                    if (apiStep.Id.HasValue && !parentStepIdList.ContainsKey(apiStep.Id.Value.ToString()))
                        parentStepIdList.Add(apiStep.Id.Value.ToString(), null);
                    if (apiStep.ParentStepId != null && apiStep.ParentStepId.HasValue &&
                        parentStepIdList.ContainsKey(apiStep.ParentStepId.ToString()) && parentStepIdList[apiStep.ParentStepId.Value.ToString()] != null)
                    {
                        if (Guid.TryParse(parentStepIdList[apiStep.ParentStepId.Value.ToString()], out Guid parentStepId))
                        {
                            apiStep.ParentStepId = parentStepId;
                        }
                        else
                            apiStep.ParentStepId = null;
                    }


                    if (moduleApiCreateModel.DestStepOperationKind != null && moduleApiCreateModel.DestStepOperationKind.HasValue
                        )
                    {
                        apiStep.OperationKind = moduleApiCreateModel.DestStepOperationKind.Value;
                        apiStep.ParentStepId = moduleApiCreateModel.DestParentStepId;
                        allowDuplicateStepInsert = true;

                    }

                    var moduleApiStep = await _apiService.AddModuleApiStepFromImportAsync(apiStep, existModuleApi, allowDuplicateStepInsert);
                    parentStepIdList[apiStep.Id.Value.ToString()] = moduleApiStep.Id.ToString();

                    if (desetilizedModel.ApiStepHeaderList != null && desetilizedModel.ApiStepHeaderList.Any())
                        foreach (var apiStepHeader in selectedModuleApiStepHeaders.Where(s => s.MediatorId == moduleApiStep.Mediator.Id &&
                                s.ModuleApiStepId == apiStep.Id))
                        {
                            apiStepHeader.ModuleApiStepId = moduleApiStep.Id;
                            await AddModuleApiAndStepHeaderFromImportAsync(apiStepHeader);
                        }



                    foreach (var item in selectedModuleApiStepPropMappings.Where(x => x.Step == moduleApiStep.Step
                                    && (x.OperationKind == moduleApiStep.OperationKind)
                                    && (x.ModuleApiStepId == apiStep.Id)
                                    ))
                    {
                        await _apiService.AddModuleApiPropMapping(existModuleApi.Id, new ModuleApiStepPropMapping
                        {
                            ValuePlace = item.ValuePlace,
                            PropName = item.PropName,
                            PropValuePaths = item.PropValuePaths,
                            ContentType = item.ContentType,
                        }, moduleApiStep.Id, apiStep.ParentStepId, moduleApiStep.OperationKind, moduleApiStep.Name, 0, StringToIntListConverter(apiStep.RecordStepData) , apiStep.RequestBodyLogState , apiStep.ResponseBodyLogState);
                    }

                    foreach (var item in selectedModuleApiStepDecisions.Where(x => x.Step == moduleApiStep.Step
                                    && (x.OperationKind == moduleApiStep.OperationKind)
                                    && (x.ModuleApiStepId == apiStep.Id)
                                    ))
                    {
                        await _apiService.AddModuleApiDecisionMapping(existModuleApi.Id, new ModuleApiStepDecision
                        {
                            ContentType = item.ContentType,
                            Condition = item.Condition,
                            GotoIndex = item.GotoIndex,
                            HttpStatusCode = item.HttpStatusCode,
                            Index = item.Index,
                            Kind = item.Kind,
                            Parameter = item.Parameter,
                            ParamType = item.ParamType,
                            Response = item.Response,
                            Value = item.Value,
                        }, moduleApiStep.Id, apiStep.ParentStepId, moduleApiStep.OperationKind, moduleApiStep.Name, 0 , StringToIntListConverter(apiStep.RecordStepData) , apiStep.RequestBodyLogState , apiStep.ResponseBodyLogState);
                    }

                    foreach (var item in selectedModuleApiStepDataMappings.Where(x => x.Step == moduleApiStep.Step
                                    && (x.OperationKind == moduleApiStep.OperationKind)
                                    && (x.ModuleApiStepId == apiStep.Id)
                                    ))
                    {
                        await _apiService.SaveModuleApiDataMapping(existModuleApi.Id, new ModuleApiStepDataMapping
                        {
                            HttpStatusCode = item.HttpStatusCode,
                            Content = item.Content,
                            ContentArray = item.ContentArray,
                            ContentType = item.ContentType,
                            Headers = item.Headers,
                            MappingArea = item.MappingArea,
                            ModuleApiStepId = moduleApiStep.Id
                        }, moduleApiStep.Id, apiStep.ParentStepId, moduleApiStep.OperationKind, moduleApiStep.Name, moduleApiStep.AttachPath, moduleApiStep.RequestQueue , moduleApiStep.ResponseQueue, 0, StringToIntListConverter(apiStep.RecordStepData), apiStep.RequestBodyLogState, apiStep.ResponseBodyLogState);
                    }

                }

                _logger.LogInformation($"ModuleApi steps processing completed. ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                if (!isImportStep)
                {
                    _logger.LogInformation($"Starting additional API components import. Regexes: {selectedApiRegexes?.Count}, " +
                                           $"InputTypes: {selectedApiInputTypes?.Count}, CacheItems: {selectedApiCacheItems?.Count}, " +
                                           $"AppSettings: {selectedApiModuleApiAppSettings?.Count} . ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");

                    foreach (var apiRegex in selectedApiRegexes)
                        await _apiService.AddApiRegexAsync(apiRegex, existModuleApi, true, false);

                    foreach (var apiInputType in selectedApiInputTypes)
                        await _apiService.AddApiInputOutputTypeAsync(apiInputType, existModuleApi.Id, true, false);

                    foreach (var cacheItem in selectedApiCacheItems)
                        await _apiService.AddApiCacheItemAsync(cacheItem, existModuleApi.Id, true, false);

                    foreach (var moduleApiAppSetting in selectedApiModuleApiAppSettings)
                    {
                        var _moduleApiAppSetting = new ModuleApiAppSetting()
                        {
                            AppSettingId = moduleApiAppSetting.AppSettingId,
                            ModuleApiId = existModuleApi.Id
                        };
                        await _appSettingService.AddModuleApiAppSettingAsync(_moduleApiAppSetting, true, false);
                    }

                    _logger.LogInformation($"Finished additional API components import. ModuleId : {moduleId} , ModuleApiId: {existModuleApi.Id}");
                }

                if (selectedApiModuleApiHeaders != null && selectedApiModuleApiHeaders.Any())
                {
                    _logger.LogInformation($"Starting API headers import. Count: {selectedApiModuleApiHeaders.Count}");

                    foreach (var apiHeader in selectedApiModuleApiHeaders)
                    {
                        apiHeader.ModuleApiId = existModuleApi.Id;
                        await AddModuleApiAndStepHeaderFromImportAsync(apiHeader);
                    }
                }

                _logger.LogInformation($"API processing completed. ModuleApiId: {existModuleApi.Id}");
            }

            await cacheService.RemoveModuleApiAsync(moduleId);

            _logger.LogInformation($"ModuleApi import completed successfully. ModuleId: {moduleId}");

            return appSettingAdded;
        }

        private async Task RemoveOldNoMediatorServiceRecords(int moduleApiId)
        {
            _logger.LogInformation($"Starting Remove old non-mediator service records for ModuleApiId: {moduleApiId}");

            try
            {
                var moduleApiProps = await context.ModuleApiProps.Where(s => s.ModuleApi.Id == moduleApiId).ToListAsync();

                if (moduleApiProps != null && moduleApiProps.Any())
                    _logger.LogInformation($"Found {moduleApiProps.Count} ModuleApiProps to delete for ModuleApiId: {moduleApiId}");

                foreach (var item in moduleApiProps)
                {
                    await _apiService.DeleteModuleApiProp(item.Id, false);
                }

                _logger.LogInformation($"Successfully deleted {moduleApiProps.Count} ModuleApiProps . ModuleApiId: {moduleApiId}");

                var moduleApiStepIdList = await context.ModuleApiSteps.Where(s => s.ModuleApi.Id == moduleApiId).OrderBy(s => s.ParentStepId).Select(s => s.Id).ToListAsync();

                _logger.LogInformation($"Found {moduleApiStepIdList.Count} ModuleApiSteps for ModuleApiId: {moduleApiId}");

                var moduleApiStepDecisions = await context.ModuleApiStepDecisions.Where(s => moduleApiStepIdList.Contains(s.ModuleApiStep.Id)).ToListAsync();

                _logger.LogInformation($"Found {moduleApiStepDecisions.Count} StepDecisions to delete . ModuleApiId: {moduleApiId}");

                foreach (var item in moduleApiStepDecisions)
                {
                    await _apiService.DeleteModuleApiDecisionMapping(item.Id, false);
                }

                _logger.LogInformation($"Successfully deleted {moduleApiStepDecisions.Count} StepDecisions . ModuleApiId: {moduleApiId}");

                var moduleApiStepPropMappings = await context.ModuleApiStepPropMappings.Where(s => moduleApiStepIdList.Contains(s.ModuleApiStep.Id)).ToListAsync();

                _logger.LogInformation($"Found {moduleApiStepPropMappings.Count} StepPropMappings to delete . ModuleApiId: {moduleApiId}");

                foreach (var item in moduleApiStepPropMappings)
                {
                    await _apiService.DeleteModuleApiPropMapping(item.Id, false);
                }

                _logger.LogInformation($"Successfully deleted {moduleApiStepPropMappings.Count} StepPropMappings . ModuleApiId: {moduleApiId}");

                _logger.LogInformation($"Starting deletion of {moduleApiStepIdList.Count} ModuleApiSteps . ModuleApiId: {moduleApiId}");

                //var moduleApiStepDataMappings = await context.ModuleApiStepDataMapping.Where(s => moduleApiStepIdList.Contains(s.ModuleApiStep.Id)).ToListAsync();
                foreach (var item in moduleApiStepIdList)
                {
                    await _apiService.DeleteModuleApiStepAsync(item, false);
                }

                _logger.LogInformation($"Successfully completed remove of all old non-mediator service records for ModuleApiId: {moduleApiId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "");
                throw;
            }
        }

        public List<ModuleApiCreateModel> GetApiListFromFile(string fileString)
        {

            try
            {
                var desetilizedModel = fileString.JsonDeserialize<DeserilizedApiModel>();//serializer.Deserialize<DeserilizedApiModel>(fileString);
                return desetilizedModel.ApiList;
            }
            catch (Exception)
            {
                throw _moduleApiExceptionFactory.InvalidFile();
            }

        }

        public async Task CloneApiSubmit(int moduleId, List<int> apis)
        {
            _logger.LogInformation($"Starting CloneApiSubmit for ModuleId: {moduleId} with {apis?.Count} Apis");

            foreach (var apiId in apis)
            {
                var cloneApi = await context.ModuleApis
                                        .Include(m => m.SubscriptionApis) //for remove
                                        .ThenInclude(m => m.RequestLogs) // del
                                                                         //.Include(m=>m.SoapModuleApiReplaceItems)
                                        .Include(m => m.ModuleApiSteps)
                                        .Include(m => m.ModuleApiRegexes)
                                        .Include(m => m.ModuleApiInputOutputTypes)
                                        .Include(m => m.BusinessRuleMaps)
                                        .Include(m => m.ModuleCacheApiItems)
                                        .Include(m => m.ModuleApiAppSettings)
                                        .Include(m => m.StaticValues)
                                        .Include(m => m.EventBusTopicModuleApis)
                                        .Include(m => m.ModuleApiProps)
                                        .Include(m => m.Headers)
                                        .FirstOrDefaultAsync(m => m.Id == apiId);

                if (cloneApi != null)
                {
                    _logger.LogInformation($"Loaded CloneApi with {cloneApi.ModuleApiSteps?.Count ?? 0} Steps");
                    _logger.LogDebug($"Loaded CloneApi : {cloneApi.ToSafeJson()} ");
                }

                if (cloneApi.CloneFromApiId.HasValue)
                {
                    _logger.LogInformation($"CloneApi has CloneFromApiId: {cloneApi.CloneFromApiId.Value}, Fetching main ModuleApi.");

                    //var steps= await context.ModuleApiSteps.Where(m=>m.ModuleApi)
                    var mainApi = await context.ModuleApis
                                        //.Include(m => m.SubscriptionApis) 
                                        //.Include(m => m.SoapModuleApiReplaceItems)
                                        .Include(m => m.ModuleApiSteps)
                                        .Include(m => m.ModuleApiRegexes)
                                        .Include(m => m.ModuleApiInputOutputTypes)
                                        .Include(m => m.BusinessRuleMaps)
                                        .Include(m => m.ModuleCacheApiItems)
                                        .Include(m => m.ModuleApiAppSettings)
                                        .Include(m => m.StaticValues)
                                        .Include(m => m.EventBusTopicModuleApis)
                                        .Include(m => m.ModuleApiProps)
                                        .Include(m => m.Headers)
                                        .FirstOrDefaultAsync(m => m.Id == cloneApi.CloneFromApiId);

                    if (mainApi != null)
                    {
                        _logger.LogInformation($"Fetched MainModuleApi (Id: {mainApi.Id}), starting property synchronization");
                        _logger.LogDebug($"Loaded mainApi : {mainApi.ToSafeJson()} ");
                    }

                    mainApi.SoapAction = cloneApi.SoapAction;
                    mainApi.SameSessionPattern = cloneApi.SameSessionPattern;
                    mainApi.CacheExpireTime = cloneApi.CacheExpireTime;
                    mainApi.CacheId = cloneApi.CacheId;
                    mainApi.EnableCaching = cloneApi.EnableCaching;
                    mainApi.EnableTransactionGroup = cloneApi.EnableTransactionGroup;
                    mainApi.CacheValidResponse = cloneApi.CacheValidResponse;
                    mainApi.CircuitBreakerFailingHttpStatusCodes = cloneApi.CircuitBreakerFailingHttpStatusCodes;
                    mainApi.CircuitBreakerFailureTreshholdOnClosedState = cloneApi.CircuitBreakerFailureTreshholdOnClosedState;
                    mainApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds = cloneApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds;
                    mainApi.CountTransactionGroup = cloneApi.CountTransactionGroup;
                    mainApi.EnableTransactionReverseGroup = cloneApi.EnableTransactionReverseGroup;
                    mainApi.Description = cloneApi.Description;
                    mainApi.ExecuteMode = cloneApi.ExecuteMode;
                    mainApi.InsertRequestBody = cloneApi.InsertRequestBody;
                    mainApi.DisableRequestLog = cloneApi.DisableRequestLog;
                    mainApi.InsertResponseBody = cloneApi.InsertResponseBody;
                    mainApi.IrreversibleMediator = cloneApi.IrreversibleMediator;
                    mainApi.IrReversibleByClient = cloneApi.IrReversibleByClient;
                    mainApi.IsActive = cloneApi.IsActive;
                    mainApi.IsCircuitBreakerActive = cloneApi.IsCircuitBreakerActive;
                    mainApi.IsIgnoreCookie = cloneApi.IsIgnoreCookie;
                    mainApi.LastIterationMediatorIndex = cloneApi.LastIterationMediatorIndex;
                    mainApi.MaxCountInGroupServices = cloneApi.MaxCountInGroupServices;
                    mainApi.MethodType = cloneApi.MethodType;
                    mainApi.RequestTimeout = cloneApi.RequestTimeout;
                    mainApi.ReverseGroupConfig = cloneApi.ReverseGroupConfig;
                    mainApi.RsCodePath = cloneApi.RsCodePath;
                    mainApi.SendAckBeforeProcess = cloneApi.SendAckBeforeProcess;
                    mainApi.SameSessionPattern = cloneApi.SameSessionPattern;
                    mainApi.RunningStrategy = cloneApi.RunningStrategy;
                    mainApi.Zone = cloneApi.Zone;
                    mainApi.Version = cloneApi.Version;
                    mainApi.SkipFailedReverse = cloneApi.SkipFailedReverse;
                    mainApi.SoapOutputTag = cloneApi.SoapOutputTag;
                    mainApi.TransactionQueue = cloneApi.TransactionQueue;
                    mainApi.ShowSystemResponseHeaders = cloneApi.ShowSystemResponseHeaders;
                    mainApi.LogState = cloneApi.LogState;
                    mainApi.RequestBodyLogState = cloneApi.RequestBodyLogState;
                    mainApi.ResponseBodyLogState = cloneApi.ResponseBodyLogState;

                    _logger.LogInformation($"Synchronized MainModuleApi (Id: {mainApi.Id}) properties.");

                    mainApi.ModuleApiSteps.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleApiSteps)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleApiSteps.Add(item);
                    }

                    _logger.LogInformation($"ModuleApiSteps Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.ModuleApiRegexes.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleApiRegexes)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleApiRegexes.Add(item);
                    }

                    _logger.LogInformation($"ModuleApiRegexes Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.ModuleApiInputOutputTypes.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleApiInputOutputTypes)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleApiInputOutputTypes.Add(item);
                    }

                    _logger.LogInformation($"ModuleApiInputOutputTypes Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.BusinessRuleMaps.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.BusinessRuleMaps)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.BusinessRuleMaps.Add(item);
                    }

                    _logger.LogInformation($"BusinessRuleMaps Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.ModuleCacheApiItems.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleCacheApiItems)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleCacheApiItems.Add(item);
                    }

                    _logger.LogInformation($"ModuleCacheApiItems Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.ModuleApiAppSettings.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleApiAppSettings)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleApiAppSettings.Add(item);
                    }

                    _logger.LogInformation($"ModuleApiAppSettings Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.StaticValues.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.StaticValues)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.StaticValues.Add(item);
                    }

                    mainApi.StaticValues.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.StaticValues)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.StaticValues.Add(item);
                    }

                    _logger.LogInformation($"StaticValues Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.EventBusTopicModuleApis.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.EventBusTopicModuleApis)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.EventBusTopicModuleApis.Add(item);
                    }

                    _logger.LogInformation($"EventBusTopicModuleApis Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.ModuleApiProps.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.ModuleApiProps)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.ModuleApiProps.Add(item);
                    }

                    _logger.LogInformation($"ModuleApiProps Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    mainApi.Headers.RemoveAll(m => m.ModuleApi.Id == mainApi.Id);
                    foreach (var item in cloneApi.Headers)
                    {
                        item.ModuleApi = mainApi;
                        mainApi.Headers.Add(item);
                    }

                    _logger.LogInformation($"Headers Synced successfully . mainApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    _logger.LogInformation($"Synchronized additional entities of ModuleApi . MainModuleApiId : {mainApi.Id} , cloneApiId : {cloneApi.Id}");

                    foreach (var item in cloneApi.SubscriptionApis)
                    {
                        // del
                        foreach (var itemLogs in item.RequestLogs)
                            context.Remove(itemLogs);
                        // del

                        context.Remove(item);
                    }

                    _logger.LogInformation($"Marked {cloneApi.SubscriptionApis?.Count ?? 0} SubscriptionApis and RequestLogs for deletion");

                    context.Remove(cloneApi);

                    _logger.LogInformation($"Marked CloneApi (Id: {apiId}) for deletion");

                    await context.SaveChangesAsync(true);

                    _logger.LogInformation($"Successfully completed clone submit for ApiId: {apiId}, changes saved to database");
                }

            }
        }
    }
    class DeserilizedApiModel
    {
        public List<MediatorCreateModel> MediatorList { get; set; }
        public List<RegexRoll> RegexRollList { get; set; }
        public List<RequestEndPoint> EndpointList { get; set; }
        public List<MediatorRegexCreateModel> MediatorRegexList { get; set; }
        public List<ApiRegexCreateModel> ApiRegexList { get; set; }
        public List<ModuleApiCreateModel> ApiList { get; set; }
        public List<ModuleApiStepImportModel> ApiStepList { get; set; }
        public List<SoapModuleApiReplaceItemImportModel> SoapModuleApiReplaceItemList { get; set; }
        public List<ApiInputOutputTypeCreateModel> InputTypeList { get; set; }
        public List<ModuleApiCacheItemCreateModel> CacheItemList { get; set; }
        public List<ModuleApiAppSettingCreateModel> ModuleApiAppSettingList { get; set; }
        public List<AppSetting> AppSettingList { get; set; }
        public List<HeadersModel> ApiHeaderList { get; set; }
        public List<HeadersModel> ApiStepHeaderList { get; set; }
        public List<ModuleApiPropImportModel> ModuleApiPropList { get; set; }
        public List<ModuleApiStepDataMappingImportModel> ModuleApiStepDataMappingList { get; set; }
        public List<ModuleApiStepPropMappingImportModel> ModuleApiStepPropMappingList { get; set; }
        public List<ModuleApiStepDecisionImportModel> ModuleApiStepDecisionList { get; set; }
        public List<ModuleApiStaticValueImportModel> ModuleApiStaticValueList { get; set; }
        public List<Guid> SelectedApiStepIdList { get; set; }

    }
}