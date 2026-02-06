using ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IModuleApiPostmanService
    {
        Task<string> DownloadModuleApiPostmanAsync(int moduleApiId, string address);

        Task<string> DownloadModuleApiPostmanAsync(int moduleApiId);

        Task<string> DownloadModulePostmanAsync(int moduleId);

        Task<ModuleApiPostmanItem> AddModuleApiPostmanItemAsync(ModuleApiPostmanItemCreateModel moduleApiPostmanItemCreateModel, int moduleApiId);

        Task DeleteModuleApiPostmanItemsAsync(long moduleApiPostmanItemId);

        Task<ModuleApiPostmanItem> UpdateModuleApiPostmanItemAsync(ModuleApiPostmanItemUpdateModel moduleApiPostmanItemUpdateModel, long moduleApiPostmanItemId);

        Task<List<ModuleApiPostmanItem>> GetItemsList(int apiId);

        Task<string> DownloadAllModulePostmansAsync();
    }
}