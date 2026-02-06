using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IInfraAppSettingService
    {
        Task<List<InfraAppSetting>> GetInfraAppSettingListAsync(string appName);
        Task<List<InfraAppSetting>> GetInfraAppSettingListAsync(string appName, long version);
        Task<InfraAppSetting> GetInfraAppSettingWithDetailsAsync(string appName, string key, Guid id);
        Task<InfraAppSetting> GetInfraAppSetting(Guid id);
        Task<InfraAppSetting> AddInfraAppSettingAsync(InfraAppSetting infraAppSetting);
        Task<InfraAppSetting> UpdateInfraAppSettingAsync(InfraAppSetting infraAppSettinge);
        Task DeleteInfraAppSettingAsync(Guid infraAppSettingId);
        Task<string> EncryptRsaAsync(string txt);
        Task<string> DecryptRsaAsync(string txt);
        Task<string> DownloadAsync(string appName);
        Task UploadAsync(string appName,string usingVersion, string file);

        Task<List<InfraAppSettingValue>> GetInfraAppSettingValueListAsync(Guid infraAppSettingId);
		Task<InfraAppSettingValue> GetInfraAppSettingValueWithDetailsAsync(Guid infraAppSettingValueId);
		Task<InfraAppSettingValue> AddInfraAppSettingValueAsync(Guid InfraAppSettingId, InfraAppSettingValue infraAppSettingValue);
		Task UpdateInfraAppSettingValueAsync(InfraAppSettingValue infraAppSettingeValue);
		Task<(string node_key,string app_name)> DeleteInfraAppSettingValueAsync(Guid infraAppSettingId, Guid infraAppSettingValueId);

        Task UpdateAppSettingAsync(UpdateInfraAppSetting updateInfraAppSetting, long using_version);
        Task<List<InfraAppSettingsResponseModel>> GetInfraAppSettingCompareAsync(string appName, long toVersion, string bankName);
        Task UpdateInfraAppSettingCompareAsync(Guid infraAppSettingId, string bankName, string key, string value);
        Task<List<InfraAppSettingValueUserModel>> GetInfraAppSettingValueUser(string node);
        Task<(string node_key, string app_name)> DeleteInfraAppSettingValueAsync(Guid infraAppSettingValueId);
        Task<List<string>> GetAllVersionsAsync();
    }
}