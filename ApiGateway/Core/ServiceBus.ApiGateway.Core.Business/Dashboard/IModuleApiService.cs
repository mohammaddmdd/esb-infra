using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IModuleApiService
    {
        Task<ModuleApiStep> AddModuleApiStepAsync(ModuleApiStepCreateModel moduleApiStep, int apiId);
        Task<ModuleApiStep> AddModuleApiStepFromImportAsync(ModuleApiStepImportModel moduleApiStep, ModuleApi moduleApi, bool allowDuplicateStepInsert = false);
        Task CheckModuleApiStepsFromImportAsync(List<ModuleApiStepImportModel> moduleApiSteps, ModuleApi moduleApi);
        Task<List<ModuleApiStep>> GetModuleApiStepListAsync(int moduleApiId);
        Task<ModuleApiStep> UpdateModuleApiStepsAsync(int apiId, ModuleApiStepUpdateModel moduleApiStepUpdateModel);
        Task<bool> BulkUpdateModuleApiStepsEnabledAsync(int moduleApiId, IEnumerable<Guid> moduleApiStepsIds, bool enabled, CancellationToken cancellationToken);
        Task<List<SoapModuleApiReplaceItem>> GetSoapModuleApiReplaceItemsAsync(int moduleApiId);
        Task UpdateSoapModuleApiReplaceItemsAsync(int moduleApiId, List<SoapModuleApiReplaceItemUpdateModel> soapModuleApiReplaceItemUpdateModels);
        Task<ModuleApi> GetModuleApi(int moduleApiId);
        Task DeleteModuleApiStepAsync(Guid moduleApiStepId, bool flushRedis = true);
        Task<ModuleApiStep> GetModuleApiStepAsync(Guid moduleApiStepId);
        Task DeleteApiRegexAsync(Guid apiRegexId);
        Task<ModuleApiRegex> AddApiRegexAsync(ApiRegexCreateModel apiRegex, ModuleApi moduleApi, bool importedFromFile, bool flushRedis = true);
        Task<List<ModuleApiRegex>> GetApiRegexListAsync(int apiId);
        Task UpdateApiRegexAsync(int apiId, ApiRegexUpdateModel apiRegexUpdateModel);
        Task<bool> BulkUpdateRegexEnabledFieldAsync(int moduleApiId, IEnumerable<Guid> regexIds, bool enabled, CancellationToken cancellationToken = default);
        Task<ModuleApiInputOutputType> AddApiInputOutputTypeAsync(ApiInputOutputTypeCreateModel apiInputTypeCreateModel, int moduleApiId, bool importedFromFile, bool flushRedis = true);
        Task<List<ModuleApiInputOutputType>> GetApiInputOutputTypeListAsync(int apiId);
        Task UpdateApiInputOutputTypeAsync(int apiId, ApiInputOutputTypeUpdateModel apiInputTypeUpdateModel);
        Task<bool> BulkUpdateInputOutputEnabledFieldAsync(int moduleApiId, IEnumerable<Guid> inputOutputIds, bool enabled, CancellationToken cancellationToken = default);
        Task DeleteApiInputOutputTypeAsync(int apiId, Guid apiInputTypeId);
        Task<bool> ClearModuleApiCacheById(int moduleApiId);
        Task<ModuleApiCacheItem> AddApiCacheItemAsync(ModuleApiCacheItemCreateModel moduleApiCacheItemCreateModel, int moduleApiId, bool importedFromFile, bool flushRedis = true);
        Task<List<ModuleApiCacheItem>> GetApiCacheItemAsync(int apiId);
        Task UpdateApiCacheItemAsync(int apiId, ModuleApiCacheItemUpdateModel moduleApiCacheItemUpdateModel);
        Task DeleteApiCacheItemAsync(int apiId, Guid apiCacheItemId);


        Task<List<ModuleApiProp>> GetModuleApiProps(int moduleApiId);
        Task AddModuleApiProp(int moduleApiId, ModuleApiProp moduleApiProp, int userId);
        Task UpdateModuleApiProp(ModuleApiProp moduleApiProp, int userId);
        Task DeleteModuleApiProp(Guid propId, bool flushRedis = true);


        Task<List<ModuleApiStepPropMapping>> GetModuleApiPropMappings(int moduleApiId, Guid apiStepId);
        Task<ModuleApiStepPropMapping> AddModuleApiPropMapping(int moduleApiId, ModuleApiStepPropMapping moduleApiPropMapping, Guid? moduleApiStepId, Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, int userId, List<int> recordStepData , LogState requestBodylogState , LogState responseBodyLogState);
        Task<ModuleApiStepPropMapping> UpdateModuleApiPropMapping(ModuleApiStepPropMapping moduleApiPropMapping, int userId);
        Task DeleteModuleApiPropMapping(Guid propMappingId, bool flushRedis = true);


        Task<ModuleApiStepDataMapping> GetModuleApiDataMapping(int moduleApiId, Guid apiStepId);
        Task<ModuleApiStepDataMapping> SaveModuleApiDataMapping(int moduleApiId, ModuleApiStepDataMapping moduleApiDataMapping, Guid? moduleApiStepId, Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, string moduleApiStepAddress, string moduleApiStepRequestQueue, string moduleApiStepResponseQueue, int userId, List<int> recordStepData, LogState requestBodylogState, LogState responseBodyLogState);


        Task<List<ModuleApiStepDecision>> GetModuleApiDecisionMappings(int moduleApiId, Guid apiStepId);
        Task<ModuleApiStepDecision> AddModuleApiDecisionMapping(int moduleApiId, ModuleApiStepDecision moduleApiDecisionMapping, Guid? moduleApiStepId, Guid? parentStepId, ApiStepOperationKind operationKind, string moduleApiStepName, int userId, List<int> recordStepData,  LogState requestBodylogState, LogState responseBodyLogState);
        Task<ModuleApiStepDecision> UpdateModuleApiDecisionMapping(ModuleApiStepDecision moduleApiDecisionMapping, int userId);
        Task DeleteModuleApiDecisionMapping(Guid decisionMappingId, bool flushRedis = true);

        Task<List<ModuleApiStepClient>> GetModuleApiStepClients(Guid moduleApiStepId);
        Task AddModuleApiStepClient(Guid moduleApiStepId, int clientId, bool importedFromFile = false, bool flushRedis = true);
        Task DeleteModuleApiStepClient(Guid moduleApiStepId, int clientId, bool flushRedis = true);

    }
}
