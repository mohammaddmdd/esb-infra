using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IModuleService
    {
        Task<List<Module>> GetModuleListAsync();
        Task<bool> DoesModuleExistsAsync(string moduleSection);
        Task AddModuleAsync(Module module);
        Task<bool> BulkUpdateModuleEnabledAsync(IEnumerable<int> moduleIds, bool enabled, CancellationToken cancellationToken);
        Task<bool> BulkUpdateModuleApisEnabledAsync(int moduleId, IEnumerable<int> moduleApiIds, bool enabled, CancellationToken cancellationToken);
        Task<List<ModuleEndpointGetModel>> GetModuleEndPointListAsync(int moduleId);
        Task<List<ModuleApi>> GetModuleApiListAsync(int moduleId);
        Task<List<ModuleApi>> GetModuleApiListAsync(string mediatorName);
        Task<List<ModuleApi>> GetModuleApiListAsync();

        Task<Module> GetModuleWithDetailsAsync(int moduleId);
        Task<bool> CanDeleteModuleAsync(int moduleId);
        Task<List<Header>> GetModuleHeadersAsync(HeaderIdsModel ids);
        Task UpdateModuleHeadersAsync(HeaderIdsModel ids, IEnumerable<StaticHeaderUpdateModel> staticHeaders, IEnumerable<TransformHeaderUpdateModel> transformHeaders, IEnumerable<SystemHeaderUpdateModel> systemHeaders);
        Task<bool> BulkUpdateHeadersEnabledFieldAsync(HeaderIdsModel ownerIds, IEnumerable<int> staticHeaders, IEnumerable<int> transformHeaders, IEnumerable<int> systemHeaders, bool enabled, CancellationToken cancellationToken = default);
        Task<Module> UpdateModuleAsync(int moduleId, string name, string moduleSection, string soapTargetNamespace, 
            ModuleType moduleType, bool IsActive, string authenticationSchema, ESBConnectionType esbConnectionType, bool bufferBigSizeReq);
        Task DeleteModuleAsync(int moduleId);
        Task UpdateModuleApisAsync(int moduleId, List<ModuleApiUpdateModel> moduleApiUpdateModels);
        Task<List<SwaggerActionComaper>> ImportSwaggerAsync(int moduleId, string swaggerJson);
        Task<List<WsdlActionComaper>> ImportWsdlAsync(int moduleId, string wsdlString);
        Task DeleteWsdlAsync(int moduleId);
        Task AddModuleEndpointAsync(ModuleEndPoint moduleEndPoint);
        Task ConfirmActionCompareAsync(int moduleId, List<ConfirmActionCompare> actions);
        Task<MemoryStream> DownloadWsdlAsync(int moduleId);
        Task SaveWsdlAsync(int moduleId, string url);
        Task SaveWsdlAsync(int moduleId, Stream wsdlStream);
        Task<string> DownloadApiListAsync(int moduleId, int moduleApiId = 0, List<Guid> selectedApiStepList = null);
        Task<object> GetFullModuleApi(int moduleId, int moduleApiId);
        Task<List<string>> ImportApisAsync(string fileString, List<ModuleApiCreateModel> moduleApiStepUpdateModels, int moduleId, bool isClone);
        List<ModuleApiCreateModel> GetApiListFromFile(string fileString);
        Task CloneApiSubmit(int moduleId, List<int> apis);
    }
}