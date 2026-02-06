using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Test.Unit.Infrastructure
{
    public class MockBackendCacheService : IBackendCacheService
    {
        //public MockBackendService(IInfraCacheService cacheStore, ILogger<BackendCacheService> logger) : base(cacheStore, logger)
        //{            
        //}

        //public static MockBackendService Initialize()
        //{
        //    var backendLogger = new Mock<ILogger<BackendCacheService>>().Object;           
        //    var cacheStore = new MockRedisCacheStore();
        //    return new MockBackendService(cacheStore, backendLogger);
        //}
        public Task AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, TimeSpan expiry)
        {
            throw new NotImplementedException();
        }

        public Task AddCIFSessionIdAndApiKey(string sessionId, ClientModel client)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateBaicAuthClientAsync(ClientModel client, string nickname)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateCIFClientAsync(ClientModel client, string nickname)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateCircuitBreaker(string circuitBrakerId, CircuiteCacheTemplate circuit)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientAsync(ClientModel client, string apiKey, int clientId)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientAsync(ClientModel client, int clientId)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientByIpAsync(ClientModel client, string ipAddress)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientBySsoId(ClientModel client, string ssoId)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientInfoAccess(string nickname, string ip, string gateType, string access)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateClientInfoServiceIdAsync(string esbApiId, string clientInfoServiceId)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateModulePerApiAsync(string absolutePath, string soapAction, ModuleModel module, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateScopeModuleApiSubscriptionAsync(ScopeModuleApiModel model, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateSubscriptionPerApiAsync(SubscriptionModel subscription, int moduleId, int moduleApiId, int clientId, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(string source, int rsCode, List<ThirdPartyMsgMappingModel> model, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdateThrottleCounterAsync(string key, string value, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteKey(string key)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetBasicAuthClientAsync(string username)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetCIFClientAsync(string nickname)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetCifSessionAsync(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerId)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetClientAsync(string apiKey)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetClientByIdAsync(int clientId)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetClientByIpAsync(string ipAddress)
        {
            throw new NotImplementedException();
        }

        public Task<ClientModel> GetClientBySsoClientId(string ssoClientId)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetClientInfoAccessAsync(string nickname, string ip, string gateType)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetClientInfoServiceIdAsync(string esbApiId)
        {
            throw new NotImplementedException();
        }

        public Task<ArdPaymentInvoiceModel> GetInvoiceByToken(string tokenId)
        {
            throw new NotImplementedException();
        }

        public Task<T> GetKey<T>(string key) where T : class
        {
            throw new NotImplementedException();
        }

        public Task GetLock(string lockName)
        {
            throw new NotImplementedException();
        }

        public Task<ModuleModel> GetModulePerApiAsync(string absolutePath, string soapAction, string moduleSection)
        {
            throw new NotImplementedException();
        }

        public Task<long> GetRefNumber()
        {
            throw new NotImplementedException();
        }

        public Task<Message> GetResultMsgByRscodeAsync(int rsCode)
        {
            throw new NotImplementedException();
        }

        public Task<Message> GetResultMsgByTitleAsync(string title)
        {
            throw new NotImplementedException();
        }

        public Task<ScopeModuleApiModel> GetScopeModuleApiAsync(string Scope, int moduleApiId)
        {
            throw new NotImplementedException();
        }

        public Task<long> GetSequenceNumber()
        {
            throw new NotImplementedException();
        }

        public Task<SubscriptionModel> GetSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            throw new NotImplementedException();
        }

        public Task<ThirdPartyMsgMappingModel> GetThirdPartyMsgAsync(string source, string code)
        {
            throw new NotImplementedException();
        }

        public Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetThrottleCounterAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task<Transaction<T>> GetTransaction<T>(string transactionKey) where T : ITransactionObject, new()
        {
            throw new NotImplementedException();
        }

        public Task<int> IncrementKey(string key)
        {
            throw new NotImplementedException();
        }

        public Task IncrementThrottleAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsAnyKey(string key)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsMatchAccountNoAndCifStaticPassword(string accountNo, string password)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ReleaseLock(string lockName)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAllClient(ClientModel client)
        {
            throw new NotImplementedException();
        }

        public Task RemoveArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            throw new NotImplementedException();
        }

        public Task RemoveCIFSessionId(string sessionId)
        {
            throw new NotImplementedException();
        }

        public Task RemoveCircuitBreaker(string circuitBrakerId)
        {
            throw new NotImplementedException();
        }

        public Task RemoveClientAsync(int clientId)
        {
            throw new NotImplementedException();
        }

        public Task RemoveKey(string key)
        {
            throw new NotImplementedException();
        }

        public Task RemoveThrottleCounterAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry) where T : class
        {
            throw new NotImplementedException();
        }

        public Task SetKey(string key, string value, TimeSpan? expTime = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SetKeyExpire(string keyName, TimeSpan expireTimeSpan)
        {
            throw new NotImplementedException();
        }

        public Task SetMatchAccountNoAndCifStaticPassword(string accountNo, string password, int client)
        {
            throw new NotImplementedException();
        }

        public Task SetTransactionId(string key)
        {
            throw new NotImplementedException();
        }

        public Task<List<string>> ThrottleExecuteAsync(string match)
        {
            throw new NotImplementedException();
        }

        public Task UpdateArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ValidateSepahTransactionId(string key, int expectedValue = 1)
        {
            throw new NotImplementedException();
        }
    }
}
