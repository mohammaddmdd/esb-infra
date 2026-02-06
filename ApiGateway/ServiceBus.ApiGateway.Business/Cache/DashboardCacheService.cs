using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;

namespace ServiceBus.ApiGateway.Business.Cache
{
    public class DashboardCacheService : IDashboardCacheService
    {
        private readonly IInfraCacheService _cahceService;
        private readonly ILogger<DashboardCacheService> _logger;
		private static readonly string currentAppVersion = CacheKeys.AppVersion;
		public DashboardCacheService(IInfraCacheService cacheStore, ILogger<DashboardCacheService> logger)
        {
            _cahceService = cacheStore;
            _logger = logger;
        }
        public async Task RemoveClientAsync(int clientId)
        {
            string clientSetKey = CacheKeys.ClientSet(clientId);

            string[] keys = await _cahceService.GetSetMembersAsync(clientSetKey);
            foreach (var key in keys)
            {
                _logger.LogInformation($"Remove Client from redis. key: {key}");
                await _cahceService.RemoveFromSetMembersAsync(clientSetKey, key);
                await _cahceService.RemoveAsync(key);
            }
            //string clientKey = CacheKeys.ClientById(clientId);
            //string[] clientKeys = await cacheStore.GetSetMembersAsync(clientKey);
            //foreach (var key in clientKeys)
            //    await cacheStore.RemoveAsync(key);

            //await cacheStore.RemoveAsync(clientKey);
        }

        public async Task RemoveModuleApiAsync(int moduleId, ModuleApiModel api = null)
        {
            var moduleSetKey = CacheKeys.ModuleSet(moduleId);
			var keysForAllVersions = await _cahceService.GetSetMembersAsync(moduleSetKey);
            var keysForCurrentVersion = keysForAllVersions.Where(x => x.EndsWith(currentAppVersion)).ToArray();
            _logger.LogInformation($"Removing moduleSetKey: {moduleSetKey}, api: {api.ToJson()}, keys: {keysForCurrentVersion.ToJson()}");
            if (api != null)
                if (api.ApiUrl.Contains("{"))
                {
					keysForCurrentVersion = keysForCurrentVersion
					   .Where(a => (a.Trim('/').Replace("([^/]*)", "") + '/').Count(b => b == '/') == ('/' + api.ApiUrl.Trim('/') + '/').Count(b => b == '/'))
                       .ToArray();

                    //
                    //{ "Id":26339,"ApiUrl":"/{ShebaID}/{BusinessStatus}","IsActive":false,"MethodType":0,"SoapModuleApiReplaceItems":null,"SoapAction":null,"RequestSoapAction":null,"SoapOutputTag":null,"NoLogItems":null,"Name":null,"MediatorNamespace":null,"IrreversibleMediator":null,"ModuleApiSteps":null,"Zone":null,"RequestTimeout":"00:00:00","ExecuteMode":0,"SkipFailedReverse":false,"EnableCaching":false,"CacheValidResponse":null,"CacheExpireTime":null,"CacheId":null,"EnableTransactionGroup":false,"EnableTransactionReverseGroup":false,"CountTransactionGroup":0,"ReverseGroupConfig":0,"ModuleApiRegexes":null,"RunningStrategy":0,"LastIterationMediatorIndex":0,"MaxCountInGroupServices":0,"BusinessRules":null,"ModuleApiCacheItems":null,"ModuleApiAppSettings":null,"StaticValues":[],"SameSessionPattern":null,"OperationId":null,"InsertRequestBody":true,"InsertResponseBody":true,"IsIgnoreCookie":false,"RsCodePath":null,"ModuleApiProps":null,"TransformHeaders":[],"StaticHeaders":[],"SystemHeaders":[],"TotalHeaderKeys":[]}, keys: ["ModulePerApi:businessaccount/([^/]*)/([^/]*)","\"ModulePerApi:businessaccount/([^/]*)/([^/]*)\"","ModulePerApi:businessaccount/([^/]*)",
                    //"\"ModulePerApi:businessaccount/test/([^/]*)\""]
                }
                else
                {
					keysForCurrentVersion = (await GetApis(keysForCurrentVersion))
                        .Where(a => a.Value.Id == api.Id)
                        .Select(a => a.Key)
                        .ToArray();
                    _logger.LogInformation($"Removing 2");

                }

            _logger.LogInformation($"Removing keys: {keysForCurrentVersion.ToJson()}");

            foreach (var key in keysForCurrentVersion)
            {
                await _cahceService.RemoveFromSetMembersAsync(moduleSetKey, key);
                await _cahceService.RemoveAsync(key);
            }
        }
        private async Task<IEnumerable<KeyValuePair<string, ModuleApiModel>>> GetApis(string[] keys)
        {
            var result = new List<KeyValuePair<string, ModuleApiModel>>();

            foreach (var item in keys)
            {
                var modulePerApi = await _cahceService.GetAsync<ModuleModel>(item);
                if (modulePerApi != null)
                    result.Add(new KeyValuePair<string, ModuleApiModel>(item, modulePerApi.RequestModuleApi));
            }
            return result;
        }
        //public async Task RemoveRegexRollAsync(Guid regexRollId)
        //{
        //    string regexRollSetKey = CacheKeys.RegexRollSet(regexRollId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(regexRollSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(regexRollSetKey);
        //}

        //public async Task RemoveMediatorAsync(Guid mediatorId)
        //{
        //    string mediatorSetKey = CacheKeys.MediatorSet(mediatorId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(mediatorSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(mediatorSetKey);
        //}
        //public async Task RemoveMediatorRegexAsync(Guid mediatorRegexId)
        //{
        //    string mediatorRegexSetKey = CacheKeys.MediatorRegexSet(mediatorRegexId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(mediatorRegexSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(mediatorRegexSetKey);
        //}
        //public async Task RemoveRegexRollAsync(Guid regexRollId)
        //{
        //    string regexRollSetKey = CacheKeys.RegexRollSet(regexRollId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(regexRollSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(regexRollSetKey);
        //}
        //public async Task RemoveApiRegexAsync(Guid apiRegexId)
        //{
        //    string apiRegexSetKey = CacheKeys.ApiRegexSet(apiRegexId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(apiRegexSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(apiRegexSetKey);
        //}
        //public async Task RemoveApiInputTypeAsync(Guid apiInputTypeId)
        //{
        //    string apiInputTypeSetKey = CacheKeys.ApiInputTypeSet(apiInputTypeId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(apiInputTypeSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(apiInputTypeSetKey);
        //}
        //public async Task RemoveEndpointAsync(Guid endpointId)
        //{
        //    string endpointSetKey = CacheKeys.EndpointSet(endpointId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(endpointSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(endpointSetKey);
        //}
        //public async Task RemoveModuleApiStepsAsync(Guid moduleApiStepId)
        //{
        //    string moduleApiStepSetKey = CacheKeys.ModuleApiStepSet(moduleApiStepId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(moduleApiStepSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(moduleApiStepSetKey);
        //}
        //public async Task RemoveModuleApiAsync(int moduleApi)
        //{
        //    string apiSetKey = CacheKeys.ModuleApiSet(moduleApi);

        //    string[] keys = await cacheStore.GetSetMembersAsync(apiSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(apiSetKey);
        //}
        //public async Task RemoveSubscriptionAsync(int moduleId, int clientId)
        //{
        //    string subsccriptionKey = CacheKeys.Subscription(moduleId, clientId);
        //    await cacheStore.RemoveAsync(subsccriptionKey);
        //}
        public async Task RemoveSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            string subsccriptionKey = CacheKeys.SubscriptionPerApi(moduleId, moduleApiId, clientId);
            var pattern = CacheKeys.CalculateKeyPatterns(subsccriptionKey);
            var keysForAllVersions = await _cahceService.ExecuteAsync(pattern);
			var keysForCurrentVersion = keysForAllVersions.Where(x => x.EndsWith(currentAppVersion)).ToArray();
			foreach (var item in keysForCurrentVersion)
                await _cahceService.RemoveAsync(item);
        }
        public async Task RemoveSubscriptionApiRulesAsync(int subscriptionApiId, List<RulePeriodType> rulePeriodTypes)
        {
            foreach (var item in rulePeriodTypes)
            {
                var keys = await _cahceService.ExecuteAsync($"Throttle:{subscriptionApiId}-{item}*");
                foreach (var key in keys)
                    await _cahceService.RemoveAsync(key);
            }
        }

        public async Task RemoveScopeApi(string scopeName, int moduleApiId)
        {
            string scopeApi = CacheKeys.ScopeModuleApi(scopeName, moduleApiId);
            await _cahceService.RemoveAsync(scopeApi);
        }

        //public async Task RemoveModuleEndpointAsync(int moduleEndpointId)
        //{
        //    string moduleEndpointKey = CacheKeys.ModuleEndpoint(moduleEndpointId);
        //    await cacheStore.RemoveAsync(moduleEndpointKey);
        //}
        public async Task RemoveResultMessagesByRscodeAsync(int rscode)
        {
            await _cahceService.RemoveAsync(CacheKeys.ResultMessagesByRscode(rscode));
        }
        public async Task RemoveResultMessagesByTitleAsync(string title)
        {
            await _cahceService.RemoveAsync(CacheKeys.ResultMessagesByTitle(title));
        }
        public async Task RemoveResultMessages(int rscode, string title)
        {
            await RemoveResultMessagesByRscodeAsync(rscode);
            await RemoveResultMessagesByTitleAsync(title);
        }

        public async Task RemoveThirdPartyMsgAsync(string source, string code)
        {
            await _cahceService.RemoveAsync(CacheKeys.ThirdPartyMsg(source, code));
        }
        //public async Task RemoveEndpoinAsync(Guid endpointId)
        //{

        //    string endpointSetKey = CacheKeys.EndpointSet(endpointId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(endpointSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(endpointSetKey);
        //}

        //public async Task RemoveAppSettingAsync(Guid appSetting)
        //{

        //    string appSettingSetKey = CacheKeys.AppSettingSet(appSetting);

        //    string[] keys = await cacheStore.GetSetMembersAsync(appSettingSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(appSettingSetKey);
        //}

        //public async Task RemoveModuleApiAppSettingAsync(int moduleApiId, Guid appSetting)
        //{
        //    string appSettingSetKey = CacheKeys.ModuleApiAppSettingSet(moduleApiId, appSetting);

        //    string[] keys = await cacheStore.GetSetMembersAsync(appSettingSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(appSettingSetKey);
        //}


        public async Task<bool> AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null)
        {
            return await _cahceService.SetAsync(CacheKeys.ResultMessagesByRscode(rsCode), model, expiry);
        }

        public async Task<bool> AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null)
        {
            return await _cahceService.SetAsync(CacheKeys.ResultMessagesByTitle(title), model, expiry);
        }

        public async Task<bool> AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null)
        {
            return await _cahceService.SetAsync(CacheKeys.ThirdPartyMsg(source, code), model, expiry);
        }

        public async Task<bool[]> BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ResultMessagesByRscode(model.RsCode), model => model.ToSafeJson());
            return await _cahceService.BulkSetAsync(dictionary, expiry);
        }

        public async Task<bool[]> BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ResultMessagesByTitle(model.Title), model => model.ToSafeJson());
            return await _cahceService.BulkSetAsync(dictionary, expiry);
        }
        public async Task<bool[]> BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ThirdPartyMsg(model.SourceName, model.SourceRsCode), model => model.ToSafeJson());
            return await _cahceService.BulkSetAsync(dictionary, expiry);
        }

        public async Task RemoveClientInfoAccessAsync(string userName, string ip, string gateType)
        {
            var clientSetKey = CacheKeys.ClientInfoAccess(userName, ip, gateType);
            await _cahceService.RemoveAsync(clientSetKey);
        }


        public async Task RemoveClientInfoServiceAsync(string esbApiId)
        {
            var clientSetKey = CacheKeys.ClientInfoServiceId(esbApiId);
            await _cahceService.RemoveAsync(clientSetKey);
        }

        //public async Task RemoveBrtPropTypeAsync(Guid brtPropTypeId)
        //{
        //    string brtPropTypeSetKey = CacheKeys.BrtPropTypeSet(brtPropTypeId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(brtPropTypeSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(brtPropTypeSetKey);
        //}

        //public async Task RemoveBrtPropTypeMapAsync(Guid brtPropTypeMapId)
        //{
        //    string brtPropTypeMapSetKey = CacheKeys.BrtPropTypeSet(brtPropTypeMapId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(brtPropTypeMapSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(brtPropTypeMapSetKey);
        //}


        //public async Task RemoveBrtPropOperatorAsync(Guid brtPropOperatorId)
        //{
        //    string brtPropOperatorSetKey = CacheKeys.BrtPropOperatorSet(brtPropOperatorId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(brtPropOperatorSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(brtPropOperatorSetKey);
        //}

        //public async Task RemoveApiCacheItemAsync(Guid apiCacheItemId)
        //{
        //    string apiCacheItemSetKey = CacheKeys.ApiCacheItemSet(apiCacheItemId);

        //    string[] keys = await cacheStore.GetSetMembersAsync(apiCacheItemSetKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(apiCacheItemSetKey);
        //}

        public async Task RestoreThrottleAsync(Dictionary<string, string> Throttles)
        {
            foreach (var item in Throttles)
                await _cahceService.SetStringAsync(item.Key, item.Value, null);
        }

        public async Task<List<string>> BackupThrottleAsync(string match)
        {
            return await _cahceService.ExecuteAsync(match);
        }

        public async Task<string> GetThrottleAsync(string key)
        {
            return await _cahceService.GetAsync<string>(key);
        }

        public Task RemoveAsync(string key)
        {
            return _cahceService.RemoveAsync(key);
        }
        //public async Task RemoveClientBusinessRuleAccessAsync(Guid id)
        //{

        //    var clientBusinessRuleAccessKey = CacheKeys.ClientBusinessRuleAccessSet(id);

        //    string[] keys = await cacheStore.GetSetMembersAsync(clientBusinessRuleAccessKey);
        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        await cacheStore.RemoveAsync(keys[i]);
        //    }

        //    await cacheStore.RemoveAsync(clientBusinessRuleAccessKey);
        //}

        public async Task AddOrUpdateCircuitBreaker(string circuitBrakerKey, CircuiteCacheTemplate circuit)
        {
            await _cahceService.SetAsync(circuitBrakerKey, circuit, null);
        }

        public async Task RemoveCircuitBreaker(string circuitBrakerKey)
        {
            await _cahceService.RemoveAsync(circuitBrakerKey);
        }

        public async Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerKey)
        {
            return await _cahceService.GetAsync<CircuiteCacheTemplate>(circuitBrakerKey);
        }

        public async Task<string> GetUserResetCodeAsync(int id)
        {
            return await _cahceService.GetAsync<string>(CacheKeys.UserResetCodeSet(id));
        }

        public async Task<bool> SetUserResetCodeAsync(int id, string resetCode, TimeSpan? expiry = null)
        {
            return await _cahceService.SetAsync(CacheKeys.UserResetCodeSet(id), resetCode, expiry);
        }
        public async Task RemoveUserResetCodeAsync(int id)
        {
            await _cahceService.RemoveAsync(CacheKeys.UserResetCodeSet(id));
        }
    }
}