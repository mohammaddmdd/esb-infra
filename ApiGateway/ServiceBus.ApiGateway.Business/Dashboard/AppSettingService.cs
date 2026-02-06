using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class AppSettingService : IAppSettingService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;
        private readonly IAppSettingExceptionFactory _appSettingExceptionFactory;
        private readonly IModuleApiExceptionFactory _moduleApiExceptionFactory;
        private readonly IModuleApiAppSettingExceptionFactory _ModuleApiAppSettingExceptionFactory;
        private readonly ILogger<AppSettingService> _logger;

        public AppSettingService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IAppSettingExceptionFactory appSettingExceptionFactory,
            IModuleApiExceptionFactory moduleApiExceptionFactory,
            IModuleApiAppSettingExceptionFactory moduleApiAppSettingExceptionFactory,
            ILogger<AppSettingService> logger
            )
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
            _appSettingExceptionFactory = appSettingExceptionFactory;
            _moduleApiExceptionFactory = moduleApiExceptionFactory;
            _ModuleApiAppSettingExceptionFactory = moduleApiAppSettingExceptionFactory;
            _logger = logger;
        }

        public async Task<AppSetting> AddAppSettingAsync(AppSetting appSetting, bool importedFromFile = false)
        {
            _logger.LogInformation($"{nameof(AddAppSettingAsync)} started with appSetting: {appSetting?.ToSafeJson()}, importedFromFile: {importedFromFile}");

            try
            {
                if (await context.AppSettings.AnyAsync(a => a.Key == appSetting.Key))
                {
                    if (!importedFromFile)
                    {
                        _logger.LogWarning($"Duplicate AppSetting Key detected: {appSetting.Key}");
                        throw _appSettingExceptionFactory.DuplicateAppSetting(appSetting.Key);
                    }
                    else
                    {
                        _logger.LogWarning($"Duplicate AppSetting Key {appSetting.Key} ignored due to importedFromFile=true");
                        return null;
                    }
                }

                if (await context.AppSettings.AnyAsync(a => a.Id == appSetting.Id))
                {
                    if (!importedFromFile)
                    {
                        _logger.LogWarning($"Duplicate AppSetting Id detected: {appSetting.Id}");
                        throw _appSettingExceptionFactory.DuplicateAppSetting(appSetting.Key);
                    }
                    else
                    {
                        _logger.LogWarning($"Duplicate AppSetting Id {appSetting.Id} ignored due to importedFromFile=true");
                        return null;
                    }
                }

                context.AppSettings.Add(appSetting);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"AppSetting added successfully with Id: {appSetting.Id}");
                return appSetting;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding AppSetting with Key: {appSetting.Key}, Id: {appSetting.Id}");
                throw _appSettingExceptionFactory.InsertAppSettingError(appSetting.Key, appSetting.Id, ex.InnerException?.ToString());
            }

        }

        public async Task<List<AppSetting>> GetAppSettingListAsync()
        {
            _logger.LogInformation($"{nameof(GetAppSettingListAsync)} started");

            return await context.AppSettings.Where(x => x.Key != Constants.SuperAdminKey && x.Key != Constants.SuperAdminKeyAccess && x.Key != Constants.SuperAdminDashboardV2).ToListAsync();
        }

        public async Task<List<AppSetting>> GetSuperAdminAppSetting()
        {
            _logger.LogInformation($"{nameof(GetSuperAdminAppSetting)} started");

            return await context.AppSettings.Where(x => x.Key == Constants.SuperAdminKey || x.Key == Constants.SuperAdminKeyAccess).ToListAsync();
        }

        public async Task<AppSetting> GetAppSettingWithDetailsAsync(Guid appSettingId)
        {
            _logger.LogInformation($"{nameof(GetAppSettingWithDetailsAsync)} started with appSettingId: {appSettingId}");

            var appSetting = await context
                .AppSettings
                .FirstOrDefaultAsync(a => a.Id == appSettingId);

            if (appSetting == null)
            {
                _logger.LogWarning($"AppSetting not found with Id: {appSettingId}");
                throw _appSettingExceptionFactory.AppSettingNotFound(appSettingId);
            }

            _logger.LogInformation($"AppSetting found . ");

            return appSetting;
        }
        public async Task<AppSetting> UpdateAppSettingAsync(string key, Guid id, string value, bool isEncrypted, string description, string group, ConfigType configType)
        {
            _logger.LogInformation($"{nameof(UpdateAppSettingAsync)} started with key: {key}, id: {id}, value: {(isEncrypted ? "***MASKED***" : value?.Substring(0, Math.Min(50, value?.Length ?? 0)))}, isEncrypted: {isEncrypted}, description: {description}, group: {group}, configType: {configType}");

            var appSetting = await context.AppSettings
                .FirstOrDefaultAsync(c => c.Id == id);

            if (appSetting == null)
            {
                _logger.LogWarning($"AppSetting not found with Id: {id}");
                throw _appSettingExceptionFactory.AppSettingNotFound(id);
            }

            if (await context.AppSettings.AnyAsync(a => a.Key == key && a.Id != id))
            {
                _logger.LogWarning($"Duplicate AppSetting Key detected during update: {key}");
                throw _appSettingExceptionFactory.DuplicateAppSetting(key);
            }

            appSetting.Key = key;
            appSetting.Value = value;
            appSetting.Description = description;
            appSetting.Group = group;
            appSetting.IsEncrypted = isEncrypted;
            appSetting.ConfigType = configType;

            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"AppSetting updated successfully with Id: {id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving AppSetting changes for Id: {id}");
                throw;
            }
            finally
            {
                var moduleApis = await context.ModuleApiAppSettings
                    .Where(x => x.AppSettingId == id)
                    .Include(x => x.ModuleApi)
                    .ToListAsync();

                if (moduleApis != null)
                    foreach (var item in moduleApis)
                        await cacheService.RemoveModuleApiAsync(item.ModuleApi.ModuleId);
            }
            return appSetting;
        }

        public async Task UpdateSuperAdminAppSetting(string access, string users)
        {
            _logger.LogInformation($"{nameof(UpdateSuperAdminAppSetting)} started with access: masked ... , users: {users}");

            var appSetting = await context.AppSettings
                .FirstOrDefaultAsync(c => c.Key == Constants.SuperAdminKey);

            if (appSetting == null)
            {
                _logger.LogError($"SuperAdmin AppSetting not found with Key: {Constants.SuperAdminKey}");
                throw new Exception(Constants.ErrorInSuperAdminRecord);
            }
            appSetting.Value = users;

            var appSettingAccess = await context.AppSettings
                .FirstOrDefaultAsync(c => c.Key == Constants.SuperAdminKeyAccess);

            if (appSettingAccess == null)
            {
                _logger.LogWarning($"SuperAdminKeyAccess not found, creating new one");
                appSettingAccess = new AppSetting()
                {
                    Value = access,
                    Key = Constants.SuperAdminKeyAccess
                };

                context.AppSettings.Add(appSettingAccess);
            }
            else
                appSettingAccess.Value = access;

            try
            {
                await context.SaveChangesAsync(false);
                _logger.LogInformation($"SuperAdmin AppSetting updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SuperAdmin AppSetting");
                throw;
            }
        }

        public async Task UpdateSuperAdminDashboardV2AppSetting(string appSettingValue)
        {
            _logger.LogInformation($"{nameof(UpdateSuperAdminDashboardV2AppSetting)} started .");

            var appSetting = await context.AppSettings
                .FirstOrDefaultAsync(c => c.Key == Constants.SuperAdminDashboardV2);

            if (appSetting == null)
            {
                _logger.LogWarning($"SuperAdminDashboardV2 not found, creating new one");
                appSetting = new AppSetting()
                {
                    IsEncrypted = false,
                    ConfigType = ConfigType.Operation,
                    Group = "",
                    Description = "",
                    Key = Constants.SuperAdminDashboardV2,
                    Value = appSettingValue
                };

                await context.AddAsync(appSetting);
            }
            else
            {
                appSetting.Value = appSettingValue;
            }

            try
            {
                await context.SaveChangesAsync(false);
                _logger.LogInformation($"SuperAdminDashboardV2 AppSetting updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SuperAdminDashboardV2 AppSetting");
                throw;
            }
        }
        public async Task<string> GetSuperAdminDashboardV2AppSetting()
        {
            _logger.LogInformation($"{nameof(GetSuperAdminDashboardV2AppSetting)} started");

            var appSetting = await context.AppSettings.FirstOrDefaultAsync(c => c.Key == Constants.SuperAdminDashboardV2);
            if (appSetting == null)
            {
                _logger.LogWarning($"SuperAdminDashboardV2 not found");
            }

            return appSetting?.Value;
        }

        public async Task<List<ModuleApiAppSetting>> GetModuleApiAppSettingsAsync()
        {
            _logger.LogInformation($"{nameof(GetModuleApiAppSettingsAsync)} started");

            return await context.ModuleApiAppSettings.ToListAsync();
        }

        public async Task<List<ModuleApiAppSetting>> GetModuleApiAppSettingsAsync(int moduleApiId)
        {
            _logger.LogInformation($"{nameof(GetModuleApiAppSettingsAsync)} started with moduleApiId: {moduleApiId}");

            return await context.ModuleApiAppSettings.Where(x => x.ModuleApiId == moduleApiId).
                Include(x => x.AppSetting).
                ToListAsync();
        }


        public async Task DeleteAppSettingAsync(Guid appSettingId)
        {
            _logger.LogInformation($"{nameof(DeleteAppSettingAsync)} started with appSettingId: {appSettingId}");

            AppSetting appSetting = await context.AppSettings
              .FirstOrDefaultAsync(m => m.Id == appSettingId);

            if (appSetting == null)
            {
                _logger.LogWarning($"AppSetting not found for deletion with Id: {appSettingId}");
                throw _appSettingExceptionFactory.AppSettingNotFound(appSettingId);
            }

            try
            {
                context.AppSettings.Remove(appSetting);
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"AppSetting deleted successfully with Id: {appSettingId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting AppSetting with Id: {appSettingId}");
                throw _appSettingExceptionFactory.InvalidAppSettingDelete(appSettingId, ex);
            }

        }

        public async Task<string> EncryptRsaAsync(string txt)
        {
            _logger.LogInformation($"{nameof(EncryptRsaAsync)} started . txt length : {txt?.Length ?? 0}");

            string result = string.Empty;
            var systemSetting = await context.SystemSettings.FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(txt) && systemSetting != null)
            {
                var csp = new RSACryptoServiceProvider();
                csp.FromXmlString(systemSetting.EncryptionKey);

                try
                {
                    var bytesPlainTextData = csp.Encrypt(Encoding.UTF8.GetBytes(txt), false);
                    var bytesCypherText = Convert.ToBase64String(bytesPlainTextData);

                    result = bytesCypherText;

                    _logger.LogInformation($"RSA encryption completed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during RSA encryption");
                    throw _appSettingExceptionFactory.EncrytError(ex);
                }
            }
            else
            {
                _logger.LogWarning($"EncryptRsa skipped due to empty text or missing SystemSetting");
            }
            return result;

        }

        public async Task<string> DecryptRsaAsync(string txt)
        {
            _logger.LogInformation($"{nameof(DecryptRsaAsync)} started . txt length : {txt?.Length ?? 0}");

            string result = string.Empty;
            var systemSetting = await context.SystemSettings.FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(txt) && systemSetting != null)
            {
                var csp = new RSACryptoServiceProvider();
                csp.FromXmlString(systemSetting.EncryptionKey);

                try
                {
                    var bytesCypherText = Convert.FromBase64String(txt);
                    var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

                    result = Encoding.UTF8.GetString(bytesPlainTextData);
                    _logger.LogInformation($"RSA decryption completed successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during RSA decryption");
                    throw;
                }
            }
            else
            {
                _logger.LogWarning($"DecryptRsa skipped due to empty text or missing SystemSetting");
            }

            return result;

        }

        public async Task AddModuleApiAppSettingAsync(ModuleApiAppSetting moduleApiAppSetting, bool importedFromFile = false, bool flushRedis = true)
        {
            _logger.LogInformation($"{nameof(AddModuleApiAppSettingAsync)} started with moduleApiAppSetting: {moduleApiAppSetting?.ToSafeJson()}, importedFromFile: {importedFromFile}, flushRedis: {flushRedis}");

            var appSetting = await context.AppSettings.FirstOrDefaultAsync(x => x.Id == moduleApiAppSetting.AppSettingId);
            if (appSetting == null)
            {
                _logger.LogWarning($"AppSetting not found with Id: {moduleApiAppSetting.AppSettingId}");
                throw _appSettingExceptionFactory.AppSettingNotFound(moduleApiAppSetting.AppSettingId);
            }

            var moduleApi = await context.ModuleApis.FirstOrDefaultAsync(x => x.Id == moduleApiAppSetting.ModuleApiId);
            if (moduleApi == null)
            {
                _logger.LogWarning($"ModuleApi not found with Id: {moduleApiAppSetting.ModuleApiId}");
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiAppSetting.ModuleApiId);
            }

            var prevModuleApiAppSetting = await context.ModuleApiAppSettings.
                FirstOrDefaultAsync(x => x.AppSettingId == moduleApiAppSetting.AppSettingId && x.ModuleApiId == moduleApiAppSetting.ModuleApiId
                    );
            if (prevModuleApiAppSetting != null)
            {
                if (importedFromFile)
                {
                    _logger.LogWarning($"Duplicate ModuleApiAppSetting ignored due to importedFromFile=true, AppSettingId: {moduleApiAppSetting.AppSettingId}, ModuleApiId: {moduleApiAppSetting.ModuleApiId}");
                    return;
                }

                _logger.LogWarning($"Duplicate ModuleApiAppSetting detected, AppSettingId: {moduleApiAppSetting.AppSettingId}, ModuleApiId: {moduleApiAppSetting.ModuleApiId}");
                throw _ModuleApiAppSettingExceptionFactory.DuplicateModuleApiAppSetting(moduleApiAppSetting.AppSettingId.ToString(), moduleApiAppSetting.ModuleApiId);
            }

            try
            {
                context.ModuleApiAppSettings.Add(moduleApiAppSetting);
                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"ModuleApiAppSetting added successfully, AppSettingId: {moduleApiAppSetting.AppSettingId}, ModuleApiId: {moduleApiAppSetting.ModuleApiId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error saving ModuleApiAppSetting, AppSettingId: {moduleApiAppSetting.AppSettingId}, ModuleApiId: {moduleApiAppSetting.ModuleApiId}");
                    throw;
                }
                finally
                {
                    if (flushRedis)
                        await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
                    //await cacheService.RemoveModuleApiAsync(moduleApi.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Add ModuleApiAppSetting Error: {ex.Message}");
                throw _ModuleApiAppSettingExceptionFactory.InsertModuleApiAppSettingError(moduleApiAppSetting.AppSettingId, moduleApiAppSetting.ModuleApiId, ex.InnerException?.ToString());
            }
        }

        public async Task DeleteModuleApiAppSettingAsync(int moduleApiId, Guid appSettingId)
        {
            _logger.LogInformation($"{nameof(DeleteModuleApiAppSettingAsync)} started with moduleApiId: {moduleApiId}, appSettingId: {appSettingId}");

            var moduleApi = await context.ModuleApis.FirstOrDefaultAsync(x => x.Id == moduleApiId);
            if (moduleApi == null)
            {
                _logger.LogWarning($"ModuleApi not found with Id: {moduleApiId}");
                throw _moduleApiExceptionFactory.ModuleApiNotFound(moduleApiId);
            }

            ModuleApiAppSetting moduleApiAppSetting = await context.ModuleApiAppSettings
              .Include(x => x.ModuleApi)
              .FirstOrDefaultAsync(m => m.ModuleApiId == moduleApiId && m.AppSettingId == appSettingId);

            if (moduleApiAppSetting == null)
            {
                _logger.LogWarning($"ModuleApiAppSetting not found for deletion, ModuleApiId: {moduleApiId}, AppSettingId: {appSettingId}");
                throw _appSettingExceptionFactory.AppSettingNotFound(appSettingId);
            }

            context.ModuleApiAppSettings.Remove(moduleApiAppSetting);
            try
            {
                await context.SaveChangesAsync(true);
                _logger.LogInformation($"ModuleApiAppSetting deleted successfully, ModuleApiId: {moduleApiId}, AppSettingId: {appSettingId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting ModuleApiAppSetting, ModuleApiId: {moduleApiId}, AppSettingId: {appSettingId}");
                throw _appSettingExceptionFactory.InvalidAppSettingDelete(appSettingId, ex);
            }
            finally
            {
                await cacheService.RemoveModuleApiAsync(moduleApi.ModuleId);
            }

        }

        public async Task<string> DownloadAsync()
        {
            _logger.LogInformation($"{nameof(DownloadAsync)} started");

            try
            {
                var appSettingList = await context.AppSettings.ToListAsync();
                var response = new
                {
                    appSettingList = appSettingList.Select(appSetting => new
                    {
                        Guid = appSetting.Id,
                        appSetting.Key,
                        appSetting.Value,
                        appSetting.Description,
                        appSetting.Group,
                        appSetting.IsEncrypted,
                        appSetting.ConfigType,
                    })
                };

                var json = response.ToSafeJson();
                _logger.LogInformation($"Download completed successfully, Total AppSettings: {appSettingList.Count}");
                return json;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Download");
                throw;
            }

        }

        public async Task ImportAsync(string fileString)
        {

            try
            {
                var desetilizedModel = fileString.JsonDeserialize<DeserilizedAppSettingModel>();
                foreach (var appSetting in desetilizedModel.appSettingList)
                {
                    await AddAppSettingAsync(appSetting, true);
                }
            }
            catch
            {
                _appSettingExceptionFactory.InvalidFile();
            }

        }
        class DeserilizedAppSettingModel
        {
            public List<AppSetting> appSettingList { get; set; }
        }


        public async Task<List<ModuleApi>> GetModuleApisAsync(Guid appSettingId)
        {
            return await context.ModuleApiAppSettings.Where(x => x.AppSettingId == appSettingId).
                Include(x => x.ModuleApi).
                Include(x => x.ModuleApi.Module).
                Select(s => s.ModuleApi).
                ToListAsync();
        }

    }
}