using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Cache
{
    public interface IDashboardCacheService
    {
        //Task RemoveEndpoinAsync(Guid endpointId);
        //Task RemoveRegexRollAsync(Guid regexRollId);
        //Task RemoveApiRegexAsync(Guid apiRegexId);
        //Task RemoveApiInputTypeAsync(Guid apiInputTypeId);
        Task RemoveModuleApiAsync(int moduleId, ModuleApiModel api = null);
        //Task RemoveMediatorAsync(Guid mediatorId);
        //Task RemoveMediatorRegexAsync(Guid mediatorRegexId);
        //Task RemoveModuleApiStepsAsync(Guid moduleApiStepId);
        //Task RemoveModuleApiAsync(int moduleApiId);
        Task RemoveSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId);
        Task RemoveSubscriptionApiRulesAsync(int subscriptionApiId, List<RulePeriodType> rulePeriodTypes);
        Task RemoveScopeApi(string scopeName, int moduleApiId);
        Task RemoveClientAsync(int clientId);
        Task RemoveResultMessages(int rscode, string title);
        Task RemoveResultMessagesByRscodeAsync(int rscode);
        Task RemoveResultMessagesByTitleAsync(string title);
        Task RemoveThirdPartyMsgAsync(string source, string code);
        Task<bool> AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null);
        Task<bool> AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null);
        Task<bool> AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null);
        Task<bool[]> BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null);
        Task<bool[]> BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null);
        Task<bool[]> BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null);
        Task RemoveClientInfoAccessAsync(string userName, string ip, string gateType);
        Task RemoveClientInfoServiceAsync(string esbApiId);
        //Task RemoveBrtPropTypeAsync(Guid brtPropTypeId);
        //Task RemoveBrtPropTypeMapAsync(Guid brtPropTypeId);
        //Task RemoveBrtPropOperatorAsync(Guid brtPropOperatorId);
        //Task RemoveApiCacheItemAsync(Guid apiCacheItemId);
        Task RestoreThrottleAsync(Dictionary<string, string> Throttles);
        Task<List<string>> BackupThrottleAsync(string match);
        Task<string> GetThrottleAsync(string key);
        Task RemoveAsync(string key);
        //Task RemoveClientBusinessRuleAccessAsync(Guid id);

        Task AddOrUpdateCircuitBreaker(string circuitBrakerId, CircuiteCacheTemplate circuit);
        Task RemoveCircuitBreaker(string circuitBrakerId);
        Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerId);
        Task<string> GetUserResetCodeAsync(int id);
        Task<bool> SetUserResetCodeAsync(int id, string resetCode, TimeSpan? expiry = null);
        Task RemoveUserResetCodeAsync(int id);

    }
}