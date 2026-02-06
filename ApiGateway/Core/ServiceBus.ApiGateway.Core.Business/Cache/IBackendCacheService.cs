using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.Cache
{
    public interface IBackendCacheService
    {
        //Task AddOrUpdateModuleAsync(ModuleModel module, TimeSpan? expiry = null);
        //Task<ModuleModel> GetModuleAsync(string moduleSection);
        Task AddOrUpdateModulePerApiAsync(string absolutePath, string soapAction, ModuleModel module, TimeSpan? expiry = null);
        Task<ModuleModel> GetModulePerApiAsync(string absolutePath, string soapAction, string moduleSection, LogState? logState);
        //Task AddOrUpdateSubscriptionAsync(SubscriptionModel subscription, int moduleId, int clientId, TimeSpan? expiry = null);
        //Task<SubscriptionModel> GetSubscriptionAsync(int moduleId, int clientId);
        //Task RemoveSubscriptionAsnyc(int moduleId, int clientId);
        Task AddOrUpdateSubscriptionPerApiAsync(SubscriptionModel subscription, int moduleId, int moduleApiId, int clientId, TimeSpan? expiry = null);
        Task<SubscriptionModel> GetSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId);
        Task RemoveSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId);
		
        Task<ScopeModuleApiModel> GetScopeModuleApiAsync(string Scope, int moduleApiId);
        Task AddOrUpdateScopeModuleApiSubscriptionAsync(ScopeModuleApiModel model, TimeSpan? expiry = null);
        Task AddOrUpdateThrottleCounterAsync(string key, string value, TimeSpan? expiry = null);
        Task<string> GetThrottleCounterAsync(string key);
        Task RemoveThrottleCounterAsync(string key);
        Task<List<string>> ThrottleExecuteAsync(string match);
        Task IncrementThrottleAsync(string key);
        Task AddOrUpdateClientAsync(ClientModel client, string apiKey,int clientId);
        Task AddOrUpdateClientByIpAsync(ClientModel client, string ipAddress);
        Task AddOrUpdateClientAsync(ClientModel client, int clientId);
        Task AddOrUpdateClientBySsoId(ClientModel client, string ssoId);
        Task<ClientModel> GetClientAsync(string apiKey);
        Task<ClientModel> GetClientByIpAsync(string ipAddress);
        Task<ClientModel> GetClientByIdAsync(int clientId);
        Task<bool> IsMatchAccountNoAndCifStaticPassword(string accountNo, string password);
        Task SetMatchAccountNoAndCifStaticPassword(string accountNo, string password, int client);
        Task RemoveAllClient(ClientModel client);
        //Task<ModuleEndpointCertificateModel> GetModuleEndpointAsync(int moduleEndpointId);
        //Task AddOrUpdateModuleEndpointAsync(ModuleEndpointCertificateModel moduleEndpoint);
        Task<Message> GetResultMsgByRscodeAsync(int rsCode);
        Task<Message> GetResultMsgByTitleAsync(string title);
        Task<ThirdPartyMsgMappingModel> GetThirdPartyMsgAsync(string source, string code);
        Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode);
        Task AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null);
        Task AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null);
        Task AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null);
        Task AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(string source, int rsCode, List<ThirdPartyMsgMappingModel> model, TimeSpan? expiry = null);
        Task BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null);
        Task BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null);
        Task BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null);
        Task SetTransactionId(string key);
        Task<bool> ValidateSepahTransactionId(string key, int expectedValue = 1);
        Task<long> GetSequenceNumber();
        Task<long> GetRefNumber();

        #region CIF
        Task<ClientModel> GetCifSessionAsync(string sessionId);
        Task AddOrUpdateCIFClientAsync(ClientModel client, string nickname);
        Task AddCIFSessionIdAndApiKey(string sessionId, ClientModel client);
        Task RemoveCIFSessionId(string sessionId);
        Task<ClientModel> GetCIFClientAsync(string nickname);
        Task<string> GetClientInfoAccessAsync(string nickname, string ip, string gateType , LogState? logState);
        Task AddOrUpdateClientInfoAccess(string nickname, string ip, string gateType, string access);

        Task<string> GetClientInfoServiceIdAsync(string esbApiId);
        Task AddOrUpdateClientInfoServiceIdAsync(string esbApiId, string clientInfoServiceId);
        #endregion

        #region Basic Auth
        Task<ClientModel> GetBasicAuthClientAsync(string username);
        Task AddOrUpdateBaicAuthClientAsync(ClientModel client, string nickname);
        #endregion

        #region Ard Payment Invoice

        Task AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, TimeSpan expiry);
        Task UpdateArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice);
        Task RemoveArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice);

        //Task<ArdPaymentInvoiceModel> GetArdPaymentInvoiceById(int clientId, string tokenId);

        #endregion

        #region Transaction
        //Task<string> AddOrUpdateTransaction(int clientId, Transaction transaction);

        //Task<Transaction<T>> GetTransaction<T>(string transactionKey) where T : TransactionObject, new();
        Task<Transaction<T>> GetTransaction<T>(string transactionKey) where T : ITransactionObject, new();

        #endregion
        Task<bool> IsAnyKey(string key);
        Task<int> IncrementKey(string key);
        Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry) where T : class;
        Task<bool> SetAsync<T>(string key, T value, JsonSerializerSettings jsonSerializerSettings, TimeSpan? expiry) where T : class;
        Task<bool> DeleteKey(string key);
        Task<T> GetKey<T>(string key) where T : class;
        Task<ArdPaymentInvoiceModel> GetInvoiceByToken(string tokenId);
        Task GetLock(string lockName);
        Task GetLock(string lockName, long expireTime = 120000);
        Task GetLock(string lockName, string lockValue, long expireTime = 120000);
        Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0);
        Task<bool> ReleaseLock(string lockName);
        Task<bool> ReleaseLock(string lockName, string lockValue);
        Task SetKey(string key, string value, TimeSpan? expTime = null);
        Task RemoveKey(string key);
        Task<ClientModel> GetClientBySsoClientId(string ssoClientId);
        Task<bool> SetKeyExpire(string keyName, TimeSpan expireTimeSpan);
        Task AddOrUpdateCircuitBreaker(string circuitBrakerId, CircuiteCacheTemplate circuit);
        Task RemoveCircuitBreaker(string circuitBrakerId);
        Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerId);
        Task RemoveClientAsync(int clientId);
        Task<T> QueuePopAsync<T>(string key);
        Task<long> QueuePushAsync<T>(string key, List<T> values);
        Task<long> QueueLengthAsync(string key);
        Task<T> ListGetByIndexAsync<T>(string key, long index);
    }
}
