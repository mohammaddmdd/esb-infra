using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IAppSettingService
    {
        Task<List<AppSetting>> GetAppSettingListAsync();
        Task<AppSetting> GetAppSettingWithDetailsAsync(Guid appSettingId);
        Task<AppSetting> AddAppSettingAsync(AppSetting appSetting, bool importedFromFile = false);
        Task<AppSetting> UpdateAppSettingAsync(string Key, Guid id, string value, bool isEncrypted, string description, string group, ConfigType configType);
        Task DeleteAppSettingAsync(Guid appSettingId);
        Task<string> EncryptRsaAsync(string txt);
        Task<string> DecryptRsaAsync(string txt);

        Task<List<ModuleApiAppSetting>> GetModuleApiAppSettingsAsync();
        Task<List<ModuleApiAppSetting>> GetModuleApiAppSettingsAsync(int moduleApiId);
        Task AddModuleApiAppSettingAsync(ModuleApiAppSetting moduleApiAppSetting, bool importedFromFile = false, bool flushRedis = true);
        Task DeleteModuleApiAppSettingAsync(int moduleApiId, Guid appSettingId);
        Task<List<AppSetting>> GetSuperAdminAppSetting();
        Task UpdateSuperAdminAppSetting(string access, string users);
        Task UpdateSuperAdminDashboardV2AppSetting(string appSettingValue);
        Task<string> GetSuperAdminDashboardV2AppSetting();
        Task<string> DownloadAsync();
        Task ImportAsync(string fileString);
        Task<List<ModuleApi>> GetModuleApisAsync(Guid appSettingId);



    }
}