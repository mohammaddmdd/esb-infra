//using AutoMapper;
//using JsonFlatten;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using ServiceBus.ApiGateway.Business.DashboardException;
//using ServiceBus.ApiGateway.Core.Business;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using ServiceBus.ApiGateway.Core.Business.Dashboard;
//using ServiceBus.ApiGateway.Core.Business.Entities;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Infra.DataContext.EF;
//using System.Security.Cryptography;
//using System.Text;
//using System.Text.RegularExpressions;

//namespace ServiceBus.ApiGateway.Business.Dashboard
//{
//    public class InfraAppSettingService : IInfraAppSettingService
//    {
//        private readonly BaseContext context;
//        private readonly IDashboardCacheService cacheService;
//        private readonly IMapper mapper;
//        private readonly IInfraAppSettingExceptionFactory _infraAppSettingExceptionFactory;
//        private readonly ILogger<InfraAppSettingService> _logger;
//        private readonly InfraAppSettingHandler _infraAppSettingHandler;

//        public InfraAppSettingService(BaseContext context,
//            IDashboardCacheService cacheService,
//            IMapper mapper,
//            IInfraAppSettingExceptionFactory infraAppSettingExceptionFactory,
//            ILogger<InfraAppSettingService> logger,
//            InfraAppSettingHandler infraAppSettingHandler
//            )
//        {
//            this.context = context;
//            this.cacheService = cacheService;
//            this.mapper = mapper;
//            _infraAppSettingExceptionFactory = infraAppSettingExceptionFactory;
//            _logger = logger;
//            _infraAppSettingHandler = infraAppSettingHandler;
//        }

//        public async Task<InfraAppSetting> AddInfraAppSettingAsync(InfraAppSetting infraAppSetting)
//        {
//            try
//            {
//                var version = _infraAppSettingHandler.GetVersionFile(infraAppSetting.Using_Version.ToString());

//                if (await context.InfraAppSettings.AnyAsync(a => a.Path == infraAppSetting.Path && a.App_Name == infraAppSetting.App_Name
//                && a.Using_Version == version))
//                    throw _infraAppSettingExceptionFactory.DuplicateInfraAppSetting(infraAppSetting.Path, infraAppSetting.App_Name);

//                if (await context.AppSettings.AnyAsync(a => a.Id == infraAppSetting.Id))
//                    throw _infraAppSettingExceptionFactory.DuplicateInfraAppSetting(infraAppSetting.Path, infraAppSetting.App_Name);

//                infraAppSetting.Path = infraAppSetting.Path.Trim();
//                if (infraAppSetting.Path.EndsWith(']') && Regex.Match(infraAppSetting.Path, @"(\[+\d+\]$)").Success)
//                {
//                    infraAppSetting.Path = Regex.Replace(infraAppSetting.Path, @"(\[+\d+\]$)", string.Empty);
//                    var count = await context.InfraAppSettings.CountAsync(a => a.Path.Contains(infraAppSetting.Path) && a.App_Name == infraAppSetting.App_Name && a.Using_Version == version);
//                    infraAppSetting.Path = infraAppSetting.Path + $"[{count}]";
//                }

//                infraAppSetting.Using_Version = version;
//                infraAppSetting.App_Name = infraAppSetting.App_Name.ToUpper();
//                infraAppSetting.InsertDate = DateTime.Now;
//                context.InfraAppSettings.Add(infraAppSetting);
//                await context.SaveChangesAsync(true);
//                return infraAppSetting;
//            }
//            catch (Exception ex)
//            {
//                throw _infraAppSettingExceptionFactory.InsertInfraAppSettingError(infraAppSetting.Path, infraAppSetting.Id, ex.InnerException?.ToString());
//            }
//        }
//        public async Task<List<InfraAppSetting>> GetInfraAppSettingListAsync(string appName)
//        {
//            return await context.InfraAppSettings.Where(s => s.App_Name == appName).ToListAsync();
//        }

//        public async Task<List<InfraAppSetting>> GetInfraAppSettingListAsync(string appName, long version)
//        {
//            return await context.InfraAppSettings.Where(s => s.App_Name == appName && s.Using_Version == version).OrderBy(s => s.Path).ToListAsync();
//        }

//        public async Task<InfraAppSetting> UpdateInfraAppSettingAsync(InfraAppSetting infraAppSetting)
//        {
//            var infraApp = await context.InfraAppSettings.FirstOrDefaultAsync(c => c.Id == infraAppSetting.Id);
//            if (infraApp == null)
//                throw _infraAppSettingExceptionFactory.DuplicateInfraAppSetting(infraAppSetting.Path, infraAppSetting.App_Name);

//            var version = _infraAppSettingHandler.GetVersionFile(infraAppSetting.Using_Version.ToString());

//            if (await context.InfraAppSettings.AnyAsync(a => a.Path == infraAppSetting.Path && a.Id != infraAppSetting.Id && a.App_Name == infraAppSetting.App_Name && a.Using_Version == version))
//                throw _infraAppSettingExceptionFactory.DuplicateInfraAppSetting(infraAppSetting.Path, infraAppSetting.App_Name);

//            //if (infraAppSetting.Path.EndsWith(']') && Regex.Match(infraAppSetting.Path, @"(\[+\d+\]$)").Success && infraApp.Path != infraAppSetting.Path)
//            //{
//            //    var pathIndex = Convert.ToInt32(infraAppSetting.Path.SplitString("[")[1].Trim(']'));
//            //    infraAppSetting.Path = Regex.Replace(infraAppSetting.Path, @"(\[+\d+\]$)", string.Empty);
//            //    var paths = await context.InfraAppSettings.Where(a => a.Path.Contains(infraAppSetting.Path) && a.App_Name == infraAppSetting.App_Name && a.Using_Version == version).ToListAsync();
//            //    infraAppSetting.Path = infraAppSetting.Path + $"[{pathIndex}]";
//            //}

//            infraApp.Path = infraAppSetting.Path;
//            infraApp.Default_Value = infraAppSetting.Default_Value;
//            infraApp.Description = infraAppSetting.Description;
//            infraApp.App_Name = infraAppSetting.App_Name.ToUpper();
//            infraApp.IsEncrypted = infraAppSetting.IsEncrypted;
//            infraApp.Using_Version = version;
//            infraApp.InsertDate = DateTime.Now;

//            try
//            {
//                await context.SaveChangesAsync(true);

//                if (infraAppSetting.Path.EndsWith(']') && Regex.Match(infraAppSetting.Path, @"(\[+\d+\]$)").Success && infraApp.Path != infraAppSetting.Path)
//                {
//                    infraAppSetting.Path = Regex.Replace(infraAppSetting.Path, @"(\[+\d+\]$)", string.Empty);
//                    var paths = await context.InfraAppSettings.Where(a => a.Path.Contains(infraAppSetting.Path) && a.App_Name == infraAppSetting.App_Name && a.Using_Version == version).ToListAsync();
//                    for (int i = 0; i < paths.Count; i++)
//                    {
//                        var path = Regex.Replace(paths[i].Path, @"(\[+\d+\]$)", string.Empty);
//                        paths[i].Path = path + $"[{i}]";
//                    }
//                    await context.SaveChangesAsync(true);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "SaveChangeError");
//                throw;
//            }

//            return infraApp;
//        }
//        public async Task DeleteInfraAppSettingAsync(Guid infraAppSettingId)
//        {
//            InfraAppSetting appSetting = await context.InfraAppSettings
//              .FirstOrDefaultAsync(m => m.Id == infraAppSettingId);

//            if (appSetting == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingNotFound(infraAppSettingId);

//            try
//            {
//                context.InfraAppSettings.Remove(appSetting);
//                await context.SaveChangesAsync(true);
//            }
//            catch (Exception ex)
//            {
//                throw _infraAppSettingExceptionFactory.InvalidInfraAppSettingDelete(infraAppSettingId, ex);
//            }

//        }
//        public async Task<InfraAppSetting> GetInfraAppSettingWithDetailsAsync(string appName, string key, Guid id)
//        {
//            var infraAppSetting = await context
//                .InfraAppSettings
//                .FirstOrDefaultAsync(a => a.App_Name == appName && a.Path == key && a.Id == id);

//            if (infraAppSetting == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingNotFound(key, appName);

//            return infraAppSetting;
//        }

//        public async Task<List<string>> GetAllVersionsAsync()
//        {
//            var versions = new List<string>();
//            var lst = await context.InfraAppSettings.Select(m => m.Using_Version).Distinct().ToListAsync();
//            lst.ForEach(s => versions.Add(s.ToFileVersion()));
//            return versions;
//        }
//        public async Task<string> EncryptRsaAsync(string txt)
//        {
//            if (txt.EndsWith(Constants.IsEncrypted))
//                return txt;

//            string result = string.Empty;
//            var systemSetting = await context.SystemSettings.FirstOrDefaultAsync();
//            if (!string.IsNullOrEmpty(txt) && systemSetting != null)
//            {
//                var csp = new RSACryptoServiceProvider();
//                csp.FromXmlString(systemSetting.EncryptionKey);

//                try
//                {
//                    var bytesPlainTextData = csp.Encrypt(Encoding.UTF8.GetBytes(txt), false);
//                    var bytesCypherText = Convert.ToBase64String(bytesPlainTextData);

//                    result = bytesCypherText;

//                }
//                catch (Exception ex)
//                {
//                    throw _infraAppSettingExceptionFactory.EncrytError(ex);
//                }
//            }
//            return result + Constants.IsEncrypted;

//        }
//        public async Task<string> DecryptRsaAsync(string txt)
//        {
//            if (!txt.EndsWith(Constants.IsEncrypted))
//                return txt;

//            string result = string.Empty;
//            var systemSetting = await context.SystemSettings.FirstOrDefaultAsync();
//            if (!string.IsNullOrEmpty(txt) && systemSetting != null)
//            {
//                txt = txt.Replace(Constants.IsEncrypted, string.Empty);

//                var csp = new RSACryptoServiceProvider();
//                csp.FromXmlString(systemSetting.EncryptionKey);

//                var bytesCypherText = Convert.FromBase64String(txt);
//                var bytesPlainTextData = csp.Decrypt(bytesCypherText, false);

//                result = Encoding.UTF8.GetString(bytesPlainTextData);
//            }
//            return result;

//        }

//        public async Task<string> DownloadAsync(string appName)
//        {
//            var appSettingList = await context.InfraAppSettings.Where(s => s.App_Name == appName).ToListAsync();
//            var response = new
//            {
//                appSettingList = appSettingList.Select(appSetting => new
//                {
//                    appSetting.Path,
//                    appSetting.Default_Value,
//                })
//            };

//            var json = response.ToSafeJson();
//            return json;

//        }


//        public async Task<InfraAppSettingValue> AddInfraAppSettingValueAsync(Guid InfraAppSettingId, InfraAppSettingValue infraAppSettingValue)
//        {
//            var appSetting = await context.InfraAppSettings.FirstOrDefaultAsync(x => x.Id == InfraAppSettingId);
//            if (appSetting == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingNotFound(InfraAppSettingId);

//            var prevInfraAppSettingVal = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).
//                FirstOrDefaultAsync(x => x.InfraAppSetting.Id == InfraAppSettingId
//                && x.Bank_Name == infraAppSettingValue.Bank_Name && x.Node_Key == infraAppSettingValue.Node_Key);
//            if (prevInfraAppSettingVal != null)
//                throw _infraAppSettingExceptionFactory.DuplicateInfraAppSettingValue(InfraAppSettingId.ToString(), infraAppSettingValue.Bank_Name);

//            try
//            {
//                if (appSetting.IsEncrypted)
//                    infraAppSettingValue.Value = await EncryptRsaAsync(infraAppSettingValue.Value);

//                infraAppSettingValue.InfraAppSetting = appSetting;
//                infraAppSettingValue.Bank_Name = infraAppSettingValue.Bank_Name.ToLower();
//                infraAppSettingValue.Node_Key = infraAppSettingValue.Node_Key;
//                infraAppSettingValue.InsertDate = DateTime.Now;
//                infraAppSettingValue.IsEnabled = infraAppSettingValue.IsEnabled;
//                context.InfraAppSettingValues.Add(infraAppSettingValue);
//                try
//                {
//                    await context.SaveChangesAsync(true);
//                    return infraAppSettingValue;
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "SaveChangeError");
//                    throw;
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"Add InfraAppSettingValue Error: {ex.Message}");
//                throw _infraAppSettingExceptionFactory.InsertInfraAppSettingValueError(infraAppSettingValue.InfraAppSetting.Path, InfraAppSettingId, ex.InnerException?.ToString());
//            }
//        }

//        public async Task<(string node_key, string app_name)> DeleteInfraAppSettingValueAsync(Guid infraAppSettingId, Guid infraAppSettingValueId)
//        {
//            (string, string) res;

//            var appSetting = await context.InfraAppSettings.FirstOrDefaultAsync(x => x.Id == infraAppSettingId);
//            if (appSetting == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingNotFound(infraAppSettingId);

//            InfraAppSettingValue infraAppSettingValue = await context.InfraAppSettingValues
//              .Include(x => x.InfraAppSetting)
//              .FirstOrDefaultAsync(m => m.InfraAppSetting.Id == infraAppSettingId && m.Id == infraAppSettingValueId);

//            if (infraAppSettingValue == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingValueNotFound(infraAppSettingValueId);

//            context.InfraAppSettingValues.Remove(infraAppSettingValue);
//            try
//            {
//                await context.SaveChangesAsync(true);
//                res.Item1 = infraAppSettingValue.Node_Key;
//                res.Item2 = infraAppSettingValue.InfraAppSetting.App_Name;
//            }
//            catch (Exception ex)
//            {
//                throw _infraAppSettingExceptionFactory.InvalidInfraAppSettingValueDelete(infraAppSettingValueId, ex);
//            }

//            return res;
//        }


//        public async Task<(string node_key, string app_name)> DeleteInfraAppSettingValueAsync(Guid infraAppSettingValueId)
//        {
//            (string, string) res;

//            InfraAppSettingValue infraAppSettingValue = await context.InfraAppSettingValues
//              .Include(x => x.InfraAppSetting)
//              .FirstOrDefaultAsync(m => m.Id == infraAppSettingValueId);

//            if (infraAppSettingValue == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingValueNotFound(infraAppSettingValueId);

//            context.InfraAppSettingValues.Remove(infraAppSettingValue);
//            try
//            {
//                await context.SaveChangesAsync(true);
//                res.Item1 = infraAppSettingValue.Node_Key;
//                res.Item2 = infraAppSettingValue.InfraAppSetting.App_Name;
//            }
//            catch (Exception ex)
//            {
//                throw _infraAppSettingExceptionFactory.InvalidInfraAppSettingValueDelete(infraAppSettingValueId, ex);
//            }

//            return res;
//        }

//        public Task<List<InfraAppSettingValue>> GetInfraAppSettingValueListAsync(Guid infraAppSettingId)
//        {
//            return context.InfraAppSettingValues.Include(s => s.InfraAppSetting).Where(s => s.InfraAppSetting.Id == infraAppSettingId).ToListAsync();
//        }
//        public async Task UpdateInfraAppSettingValueAsync(InfraAppSettingValue infraAppSettingValue)
//        {
//            var prevInfraAppSettingVal = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).
//              FirstOrDefaultAsync(x => x.Id == infraAppSettingValue.Id);
//            if (prevInfraAppSettingVal == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingValueNotFound(infraAppSettingValue.InfraAppSetting.Id);

//            var prevInfraAppSettingValue = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).
//                FirstOrDefaultAsync(x => x.InfraAppSetting.Id == infraAppSettingValue.Id && x.Bank_Name == infraAppSettingValue.Bank_Name);
//            if (prevInfraAppSettingValue == null)
//                prevInfraAppSettingVal.Bank_Name = infraAppSettingValue.Bank_Name.ToLower();

//            prevInfraAppSettingVal.Value = infraAppSettingValue.Value;
//            prevInfraAppSettingVal.Node_Key = infraAppSettingValue.Node_Key;
//            prevInfraAppSettingVal.InsertDate = DateTime.Now;
//            prevInfraAppSettingVal.IsEnabled = infraAppSettingValue.IsEnabled;

//            try
//            {
//                await context.SaveChangesAsync(true);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "SaveChangeError");
//                throw;
//            }
//        }
//        public async Task<InfraAppSettingValue> GetInfraAppSettingValueWithDetailsAsync(Guid infraAppSettingValueId)
//        {
//            var infraAppSettingValue = await context
//                .InfraAppSettingValues.Include(s => s.InfraAppSetting)
//                .FirstOrDefaultAsync(a => a.Id == infraAppSettingValueId);

//            if (infraAppSettingValue == null)
//                throw _infraAppSettingExceptionFactory.InfraAppSettingValueNotFound(infraAppSettingValueId);

//            return infraAppSettingValue;
//        }

//        public async Task UploadAsync(string appName, string usingVersion, string file)
//        {
//            try
//            {
//                var _environment = Environment.GetEnvironmentVariable("ESB_EnvironmentName")?.ToLower();
//                var version = _infraAppSettingHandler.GetVersionFile(usingVersion.ToString());
//                var settingsFileJsonObject = JObject.Parse(file);
//                var dic = settingsFileJsonObject.Flatten();

//                var lst = new List<InfraAppSetting>();
//                var obj = JsonConvert.SerializeObject(new object(), Formatting.Indented);

//                foreach (var item in dic)
//                {
//                    string val = string.Empty;

//                    if (item.Value == Enumerable.Empty<object>())
//                        continue;
//                    else if (JsonConvert.SerializeObject(item.Value, Formatting.Indented) == obj)
//                        val = JsonConvert.SerializeObject(new object(), Formatting.Indented);
//                    else
//                        val = item.Value?.ToString() ?? string.Empty;

//                    var infraAppSettingValue = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).FirstOrDefaultAsync(a =>
//                       a.InfraAppSetting.App_Name == appName.ToUpper() && a.InfraAppSetting.Using_Version == version &&
//                       a.InfraAppSetting.Path == item.Key && a.Bank_Name == _environment);
//                    if (infraAppSettingValue != null)
//                    {
//                        infraAppSettingValue.Value = val;
//                        context.SaveChanges(true);
//                    }
//                    else
//                    {
//                        var infraAppSetting = await context.InfraAppSettings.SingleOrDefaultAsync(a => a.Path == item.Key &&
//                                                    a.App_Name == appName.ToUpper() && a.Using_Version == version);
//                        if (infraAppSetting != null && infraAppSetting.Default_Value != val)
//                        {
//                            infraAppSetting.Default_Value = val;
//                            infraAppSetting.InsertDate = DateTime.Now;
//                            context.SaveChanges(true);
//                        }
//                        else if (infraAppSetting == null)
//                        {
//                            var infra = new InfraAppSetting();
//                            infra.IsEncrypted = val.EndsWith(Constants.IsEncrypted) ? true : false;
//                            infra.App_Name = appName.ToUpper();
//                            infra.InsertDate = DateTime.Now;
//                            infra.Path = item.Key.Trim();
//                            infra.Default_Value = val;
//                            infra.Using_Version = version;
//                            lst.Add(infra);
//                        }
//                    }
//                }

//                if (lst.Count > 0)
//                {
//                    context.InfraAppSettings.AddRange(lst);
//                    context.SaveChanges(true);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "UploadAsyncError");
//                throw;
//            }
//        }

//        public async Task UpdateAppSettingAsync(UpdateInfraAppSetting updateInfraAppSetting, long using_version)
//        {
//            try
//            {
//                var lst = new List<InfraAppSetting>();
//                var obj = JsonConvert.SerializeObject(new object(), Formatting.Indented);
//                var _environment = Environment.GetEnvironmentVariable("ESB_EnvironmentName")?.ToLower();

//                foreach (var item in updateInfraAppSetting.KeyValues)
//                {
//                    string val = string.Empty;

//                    if (item.Value == Enumerable.Empty<object>())
//                        continue;
//                    else if (JsonConvert.SerializeObject(item.Value, Formatting.Indented) == obj)
//                        val = JsonConvert.SerializeObject(new object(), Formatting.Indented);
//                    else
//                        val = item.Value?.ToString() ?? string.Empty;

//                    var infraAppSettingValue = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).FirstOrDefaultAsync(a =>
//                        a.InfraAppSetting.App_Name == updateInfraAppSetting.App_Name.ToUpper() && a.InfraAppSetting.Using_Version == using_version &&
//                        a.InfraAppSetting.Path == item.Key && a.Bank_Name == _environment && (a.Node_Key == updateInfraAppSetting.Node_Key || a.Node_Key == null));
//                    //if (infraAppSettingValue != null)
//                    //{
//                    //    infraAppSettingValue.Value = val;
//                    //    context.SaveChanges(true);
//                    //}
//                    //else
//                    if (infraAppSettingValue == null)
//                    {
//                        var infraAppSetting = await context.InfraAppSettings.SingleOrDefaultAsync(a => a.Path == item.Key &&
//                                                    a.App_Name == updateInfraAppSetting.App_Name.ToUpper() && a.Using_Version == using_version);
//                        //if (infraAppSetting != null && infraAppSetting.Default_Value != val)
//                        //{
//                        //    infraAppSetting.Default_Value = val;
//                        //    infraAppSetting.InsertDate = DateTime.Now;
//                        //    context.SaveChanges(true);
//                        //}
//                        /*else*/
//                        if (infraAppSetting == null)
//                        {
//                            var infra = new InfraAppSetting();

//                            infra.IsEncrypted = val.EndsWith(Constants.IsEncrypted) ? true : false;
//                            infra.App_Name = updateInfraAppSetting.App_Name.ToUpper();
//                            infra.InsertDate = DateTime.Now;
//                            infra.Path = item.Key.Trim();
//                            infra.Default_Value = val;
//                            infra.Using_Version = using_version;

//                            if (!string.IsNullOrWhiteSpace(updateInfraAppSetting.Node_Key))
//                            {
//                                infra.InfraAppSettingValues = new List<InfraAppSettingValue>()
//                                {
//                                    new InfraAppSettingValue
//                                    {
//                                       Node_Key = updateInfraAppSetting.Node_Key,
//                                       Value = val,
//                                       InsertDate = DateTime.Now,
//                                       Bank_Name = _environment
//                                    }
//                                };
//                            }

//                            lst.Add(infra);
//                        }
//                    }
//                }

//                if (lst.Count > 0)
//                {
//                    context.InfraAppSettings.AddRange(lst);
//                    context.SaveChanges(true);
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "UploadAsyncError");
//                throw;
//            }
//        }

//        public async Task<InfraAppSetting> GetInfraAppSetting(Guid id)
//        {
//            return await context.InfraAppSettings.FirstOrDefaultAsync(a => a.Id == id);
//        }

//        public async Task<List<InfraAppSettingsResponseModel>> GetInfraAppSettingCompareAsync(string appName, long toVersion, string bankName)
//        {
//            var bankVersoin = await context.BankVersions.Where(s => s.Bank_Name == bankName).MaxAsync(s => s.Using_Version);
//            var query = await context.InfraAppSettings.Where(s => s.Using_Version > bankVersoin && s.Using_Version <= toVersion && s.App_Name == appName)
//                             .ToListAsync();

//            var GroupByMultipleKeysMS = query.GroupBy(x => new { x.Path })
//                               .Select(g => new InfraAppSettingsResponseModel
//                               {
//                                   Path = g.Key.Path,
//                                   Value = g.OrderByDescending(x => x.Using_Version).FirstOrDefault().Default_Value,
//                                   Id = g.OrderByDescending(x => x.Using_Version).FirstOrDefault().Id
//                               }).ToList();

//            return GroupByMultipleKeysMS;
//        }

//        public async Task UpdateInfraAppSettingCompareAsync(Guid infraAppSettingId, string bankName, string key, string value)
//        {
//            var infraAppSettingValue = await context.InfraAppSettingValues.Include(s => s.InfraAppSetting).FirstOrDefaultAsync(a =>
//                a.InfraAppSettingId == infraAppSettingId && a.Bank_Name == bankName && (a.Node_Key == key || a.Node_Key == null));
//            if (infraAppSettingValue != null)
//            {
//                infraAppSettingValue.Value = value;
//                context.SaveChanges(true);
//            }
//            else
//            {
//                var infraAppSetting = await context.InfraAppSettings.SingleOrDefaultAsync(a => a.Id == infraAppSettingId);
//                if (infraAppSetting != null)
//                {
//                    var infraValue = new InfraAppSettingValue
//                    {
//                        Node_Key = key,
//                        Value = value,
//                        InsertDate = DateTime.Now,
//                        Bank_Name = bankName,
//                        InfraAppSettingId = infraAppSetting.Id,
//                        IsEnabled = true
//                    };
//                    context.InfraAppSettingValues.Add(infraValue);
//                    context.SaveChanges(true);
//                }
//            }
//        }

//        public async Task<List<InfraAppSettingValueUserModel>> GetInfraAppSettingValueUser(string node)
//        {
//            List<InfraAppSettingValueUserModel> infraAppSettingValue = await context.InfraAppSettingValues
//                         .Include(x => x.InfraAppSetting).Where(m => m.Node_Key == node)
//                         .Select(s => new InfraAppSettingValueUserModel
//                         {
//                             App_Name = s.InfraAppSetting.App_Name,
//                             Path = s.InfraAppSetting.Path,
//                             Node_Key = node,
//                             Bank_Name = s.Bank_Name,
//                             Value = s.Value,
//                             InsertDate = s.InsertDate,
//                             InfraAppSettingValueId = s.Id,
//                             IsEncrypted = s.InfraAppSetting.IsEncrypted,
//                             Version = s.InfraAppSetting.Using_Version,
//                             IsEnabled = s.IsEnabled
//                         })
//                        .ToListAsync();

//            return infraAppSettingValue;
//        }
//    }
//}