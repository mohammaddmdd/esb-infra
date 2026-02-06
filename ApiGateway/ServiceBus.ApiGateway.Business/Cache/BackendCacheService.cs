using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Cache
{
    public interface IBackendCacheServiceTimeCalculator 
    {
        long GetTotalTime();
        void AddTime(long time);
    }

    public class BackendCacheServiceTimeCalculator : IBackendCacheServiceTimeCalculator
    {
        private long _elapsedInMilliseconds = 0;

        public void AddTime(long time)
        {
            _elapsedInMilliseconds += time;
        }
        public long GetTotalTime()
        {
            return _elapsedInMilliseconds;
        }
    }

    public class BackendCacheServiceWithTimeCalculationDecorator : IBackendCacheService 
    {
        private readonly IBackendCacheService _decoratee;
        private readonly IBackendCacheServiceTimeCalculator _timeCalculator;

        public BackendCacheServiceWithTimeCalculationDecorator(BackendCacheService decoratee, IBackendCacheServiceTimeCalculator timeCalculator)
        {
            _decoratee = decoratee;
            _timeCalculator = timeCalculator;
        }


        public async Task AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, TimeSpan expiry)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddArdPaymentInvoice(paymentInvoice, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddCIFSessionIdAndApiKey(string sessionId, ClientModel client)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddCIFSessionIdAndApiKey(sessionId, client);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateBaicAuthClientAsync(ClientModel client, string nickname)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateBaicAuthClientAsync(client, nickname);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateCIFClientAsync(ClientModel client, string nickname)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateCIFClientAsync(client, nickname);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateCircuitBreaker(string circuitBrakerId, CircuiteCacheTemplate circuit)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateCircuitBreaker(circuitBrakerId, circuit);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientAsync(ClientModel client, string apiKey, int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientAsync(client, apiKey, clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientAsync(ClientModel client, int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientAsync(client, clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientByIpAsync(ClientModel client, string ipAddress)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientByIpAsync(client, ipAddress);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientBySsoId(ClientModel client, string ssoId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientBySsoId(client, ssoId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientInfoAccess(string nickname, string ip, string gateType, string access)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientInfoAccess(nickname, ip, gateType, access);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateClientInfoServiceIdAsync(string esbApiId, string clientInfoServiceId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateClientInfoServiceIdAsync(esbApiId, clientInfoServiceId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateModulePerApiAsync(string absolutePath, string soapAction, ModuleModel module, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateModulePerApiAsync(absolutePath, soapAction, module ,expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateResultMsgByRscodeAsync(rsCode, model, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateResultMsgByTitleAsync(title, model, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateScopeModuleApiSubscriptionAsync(ScopeModuleApiModel model, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateScopeModuleApiSubscriptionAsync(model, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateSubscriptionPerApiAsync(SubscriptionModel subscription, int moduleId, int moduleApiId, int clientId, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateSubscriptionPerApiAsync(subscription, moduleId, moduleApiId, clientId, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateThirdPartyMsgAsync(source, code, model, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(string source, int rsCode, List<ThirdPartyMsgMappingModel> model, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(source, rsCode, model, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task AddOrUpdateThrottleCounterAsync(string key, string value, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.AddOrUpdateThrottleCounterAsync(key, value, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.BulkInsertResultMsgByRscodeAsync(models, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.BulkInsertResultMsgByTitleAsync(models, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.BulkInsertThirdPartyMsgAsync(models, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> DeleteKey(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.DeleteKey(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetBasicAuthClientAsync(string username)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetBasicAuthClientAsync(username);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetCIFClientAsync(string nickname)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetCIFClientAsync(nickname);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetCifSessionAsync(string sessionId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetCifSessionAsync(sessionId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetCircuitBreakerAsync(circuitBrakerId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetClientAsync(string apiKey)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientAsync(apiKey);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetClientByIdAsync(int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientByIdAsync(clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetClientByIpAsync(string ipAddress)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientByIpAsync(ipAddress);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ClientModel> GetClientBySsoClientId(string ssoClientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientBySsoClientId(ssoClientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<string> GetClientInfoAccessAsync(string nickname, string ip, string gateType , LogState? logState)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientInfoAccessAsync(nickname, ip, gateType , logState);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<string> GetClientInfoServiceIdAsync(string esbApiId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetClientInfoServiceIdAsync(esbApiId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ArdPaymentInvoiceModel> GetInvoiceByToken(string tokenId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetInvoiceByToken(tokenId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> GetKey<T>(string key) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetKey<T>(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task GetLock(string lockName)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLock(lockName);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task GetLock(string lockName, long expireTime = 120000)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLock(lockName, expireTime);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task GetLock(string lockName, string lockValue, long expireTime = 120000)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLock(lockName, lockValue, expireTime);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<ModuleModel> GetModulePerApiAsync(string absolutePath, string soapAction, string moduleSection , LogState? logState)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetModulePerApiAsync(absolutePath, soapAction, moduleSection , logState);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> GetRefNumber()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetRefNumber();
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<Message> GetResultMsgByRscodeAsync(int rsCode)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetResultMsgByRscodeAsync(rsCode);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<Message> GetResultMsgByTitleAsync(string title)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetResultMsgByTitleAsync(title);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ScopeModuleApiModel> GetScopeModuleApiAsync(string Scope, int moduleApiId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetScopeModuleApiAsync(Scope, moduleApiId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> GetSequenceNumber()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetSequenceNumber();
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<SubscriptionModel> GetSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetSubscriptionPerApiAsync(moduleId, moduleApiId, clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<ThirdPartyMsgMappingModel> GetThirdPartyMsgAsync(string source, string code)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetThirdPartyMsgAsync(source, code);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetThirdPartyMsgByEsbRsCode(sourceName, esbRsCode);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<string> GetThrottleCounterAsync(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetThrottleCounterAsync(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<Transaction<T>> GetTransaction<T>(string transactionKey) where T : ITransactionObject, new()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetTransaction<T>(transactionKey);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<int> IncrementKey(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.IncrementKey(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task IncrementThrottleAsync(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.IncrementThrottleAsync(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> IsAnyKey(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.IsAnyKey(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> IsMatchAccountNoAndCifStaticPassword(string accountNo, string password)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.IsMatchAccountNoAndCifStaticPassword(accountNo, password);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> ListGetByIndexAsync<T>(string key, long index)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ListGetByIndexAsync<T>(key, index);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> QueueLengthAsync(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueueLengthAsync(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> QueuePopAsync<T>(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueuePopAsync<T>(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> QueuePushAsync<T>(string key, List<T> values)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueuePushAsync<T>(key, values);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> ReleaseLock(string lockName)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ReleaseLock(lockName);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> ReleaseLock(string lockName, string lockValue)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ReleaseLock(lockName, lockValue);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task RemoveAllClient(ClientModel client)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveAllClient(client);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveArdPaymentInvoice(paymentInvoice);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveCIFSessionId(string sessionId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveCIFSessionId(sessionId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveCircuitBreaker(string circuitBrakerId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveCircuitBreaker(circuitBrakerId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveClientAsync(int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveClientAsync(clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveKey(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveKey(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveSubscriptionPerApiAsync(moduleId, moduleApiId, clientId);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task RemoveThrottleCounterAsync(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.RemoveThrottleCounterAsync(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetAsync<T>(key, value, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> SetAsync<T>(string key, T value, JsonSerializerSettings jsonSerializerSettings, TimeSpan? expiry) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetAsync<T>(key, value, jsonSerializerSettings, expiry);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task SetKey(string key, string value, TimeSpan? expTime = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.SetKey(key, value, expTime);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> SetKeyExpire(string keyName, TimeSpan expireTimeSpan)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetKeyExpire(keyName, expireTimeSpan);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task SetMatchAccountNoAndCifStaticPassword(string accountNo, string password, int client)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.SetMatchAccountNoAndCifStaticPassword(accountNo, password, client);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task SetTransactionId(string key)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.SetTransactionId(key);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<List<string>> ThrottleExecuteAsync(string match)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ThrottleExecuteAsync(match);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.TryAdd(keyName, ttl, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task UpdateArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.UpdateArdPaymentInvoice(paymentInvoice);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> ValidateSepahTransactionId(string key, int expectedValue = 1)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ValidateSepahTransactionId(key, expectedValue);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }
    }

    public class BackendCacheService : IBackendCacheService
    {
        private readonly IInfraCacheService _cacheService;
        private readonly TimeSpan? _expiry;
        private readonly TimeSpan? _cifSessionExpiry;
        private readonly TimeSpan _tidExpiry;
        private readonly ILogger _logger;

        public BackendCacheService(IInfraCacheService cacheService, ILogger<BackendCacheService> logger)
        {
            _cacheService = cacheService;
            if (int.TryParse(SystemSettings.RequestManagerOptions.CacheExpiryInSecond, out var expiry))
                _expiry = TimeSpan.FromSeconds(expiry);
            else
                _expiry = null;

            _cifSessionExpiry = int.TryParse(SystemSettings.RequestManagerOptions.CIFSessionCacheExpiryInMinutes,
                out int cifExpiryMinutes)
                ? TimeSpan.FromMinutes(cifExpiryMinutes)
                : TimeSpan.FromMinutes(30);

            _tidExpiry = int.TryParse(SystemSettings.RequestManagerOptions.TidExpiryInMinutes, out var tidExpiry)
                ? TimeSpan.FromMinutes(tidExpiry)
                : TimeSpan.FromMinutes(30);

            _logger = logger;
        }

        //public Task<ModuleModel> GetModuleAsync(string moduleSection)
        //{
        //    _logger?.GetModuleFromCache(moduleSection);

        //    string moduleKey = CacheKeys.Module(moduleSection);
        //    return _cacheStore.GetAsync<ModuleModel>(moduleKey);
        //}

        //public async Task AddOrUpdateModuleAsync(ModuleModel module, TimeSpan? expiry = null)
        //{
        //    module.InsertDate = DateTime.Now;
        //    string moduleKey = CacheKeys.Module(module.ModuleSection);
        //    await _cacheStore.AddToSetAsync(CacheKeys.ModuleSet(module.Id), moduleKey);
        //    await _cacheStore.SetAsync(moduleKey, module, expiry);
        //}

        public async Task<ModuleModel> GetModulePerApiAsync(string absolutePath, string soapAction, string moduleSection, LogState? logState)
        {
            _logger?.GetModulePerApiFromCache(absolutePath, soapAction , logState ?? LogState.Trace);

            string modulePerApiKey = CacheKeys.ModulePerApi(absolutePath, soapAction);
            var result = await _cacheService.GetAsync<ModuleModel>(modulePerApiKey);

            if (result == null
                && string.IsNullOrWhiteSpace(soapAction)
                && !string.IsNullOrWhiteSpace(SystemSettings.RequestManagerOptions.ParametricModules)
                && SystemSettings.RequestManagerOptions.ParametricModules.ToLower().SplitString(",").Any(a => a == moduleSection?.ToLower()))
            {
                var apiPath = await GetModulePerApiFromParametricApiAsync(moduleSection, absolutePath , logState);
                if (apiPath != null)
                {
                    modulePerApiKey = CacheKeys.ModulePerApi(apiPath, "");
                    result = await _cacheService.GetAsync<ModuleModel>(modulePerApiKey);
                }
            }

            return result;
        }

        private async Task<string> GetModulePerApiFromParametricApiAsync(string moduleSection, string absolutePath , LogState? logState)
        {
            _logger?.LogWithState($"Try to get api from redis with parametricApi. moduleSection: {moduleSection}, absolutePath: {absolutePath}" , logState);

            string moduleSet = CacheKeys.ParametericModuleApiSet(moduleSection);
            var sets = await _cacheService.GetSetMembersAsync(moduleSet);

            List<string> matches = sets
                .Where(a => new Regex(a).Match(absolutePath.ToLower()).Value == absolutePath.ToLower())
                .ToList();

            return matches
                    ?.Select(a => new
                    {
                        Count = a.Replace("([^/]*)", "{").Where(b => b == '{').Count(),
                        ApiPath = a
                    })
                    .OrderBy(a => a.Count)
                    .FirstOrDefault()?.ApiPath;
        }

        public async Task AddOrUpdateModulePerApiAsync(string absolutePath, string soapAction, ModuleModel module, TimeSpan? expiry = null)
        {
            module.InsertDate = DateTime.Now;

            string modulePerApiKey = CacheKeys.ModulePerApi(absolutePath, soapAction);
            await _cacheService.AddToSetAsync(CacheKeys.ModuleSet(module.Id), modulePerApiKey);
            await _cacheService.SetAsync(modulePerApiKey, module, expiry);
            if (module.RequestModuleApi.ApiUrl.Contains('{'))
            {
                var parametericModuleApiSet = CacheKeys.ParametericModuleApiSet(module.ModuleSection);
                await _cacheService.AddToSetAsync(parametericModuleApiSet, absolutePath.ToLower());
            }
        }

        public async Task<SubscriptionModel> GetSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            _logger?.GetSubscriptionPerApiFromCache(moduleId, moduleApiId, clientId);

            string subscriptionKey = CacheKeys.SubscriptionPerApi(moduleId, moduleApiId, clientId);
            return await _cacheService.GetAsync<SubscriptionModel>(subscriptionKey);
        }

        public async Task RemoveSubscriptionPerApiAsync(int moduleId, int moduleApiId, int clientId)
        {
            _logger?.RemoveSubscriptionPerApiFromCache(moduleId, moduleApiId, clientId);

            string subscriptionKey = CacheKeys.SubscriptionPerApi(moduleId, moduleApiId, clientId);
            await _cacheService.RemoveAsync(subscriptionKey);
        }

        public async Task<ScopeModuleApiModel> GetScopeModuleApiAsync(string Scope, int moduleApiId)
        {
            _logger?.GetScopeModuleApiSubscriptionFromCache(Scope, moduleApiId);

            string scopeApiKey = CacheKeys.ScopeModuleApi(Scope, moduleApiId);
            return await _cacheService.GetAsync<ScopeModuleApiModel>(scopeApiKey);
        }

        public async Task AddOrUpdateScopeModuleApiSubscriptionAsync(ScopeModuleApiModel model, TimeSpan? expiry = null)
        {
            model.InsertDate = DateTime.Now;

            string subscriptionKey = CacheKeys.ScopeModuleApi(model.ScopeName, model.ModuleApiId);
            await _cacheService.SetAsync(subscriptionKey, model, expiry);
        }

        public async Task AddOrUpdateSubscriptionPerApiAsync(SubscriptionModel subscription, int moduleId, int moduleApiId, int clientId, TimeSpan? expiry = null)
        {
            subscription.InsertDate = DateTime.Now;

            string subscriptionKey = CacheKeys.SubscriptionPerApi(moduleId, moduleApiId, clientId);
            await _cacheService.SetAsync(subscriptionKey, subscription, expiry);
        }

        //public async Task<SubscriptionModel> GetSubscriptionAsync(int moduleId, int clientId)
        //{
        //    _logger?.GetSubscriptionFromCache(moduleId, clientId);

        //    string subscriptionKey = CacheKeys.Subscription(moduleId, clientId);
        //    return await _cacheStore.GetAsync<SubscriptionModel>(subscriptionKey);
        //}
        //public async Task RemoveSubscriptionAsnyc(int moduleId, int clientId)
        //{
        //    _logger?.GetSubscriptionFromCache(moduleId, clientId);

        //    string subscriptionKey = CacheKeys.Subscription(moduleId, clientId);
        //    await _cacheStore.RemoveAsync(subscriptionKey);
        //}

        //public async Task AddOrUpdateSubscriptionAsync(SubscriptionModel subscription, int moduleId, int clientId, TimeSpan? expiry = null)
        //{
        //    subscription.InsertDate = DateTime.Now;
        //    string subscriptionKey = CacheKeys.Subscription(moduleId, clientId);
        //    await _cacheStore.SetAsync(subscriptionKey, subscription, expiry);
        //}

        public Task AddOrUpdateThrottleCounterAsync(string key, string value, TimeSpan? expiry = null)
        {
            return _cacheService.SetStringAsync(key, value, expiry);
        }

        public async Task<string> GetThrottleCounterAsync(string key)
        {
            try
            {
                return await _cacheService.GetStringWithoutLocalCache(key);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $"exception happened in converting in {key}");
                throw;
            }
        }

        public Task IncrementThrottleAsync(string key)
        {
            return _cacheService.StringIncrementAsync(key);
        }

        public Task RemoveThrottleCounterAsync(string key)
        {
            return _cacheService.RemoveAsync(key);
        }

        //public async Task AddOrUpdateModuleEndpointAsync(ModuleEndpointCertificateModel moduleEndpoint)
        //{
        //    moduleEndpoint.InsertDate = DateTime.Now;
        //    string moduleEndpointKey = CacheKeys.ModuleEndpoint(moduleEndpoint.Id);
        //    await _cacheStore.SetAsync(moduleEndpointKey, moduleEndpoint, _expiry);
        //}

        //public Task<ModuleEndpointCertificateModel> GetModuleEndpointAsync(int moduleEndpointId)
        //{
        //    _logger?.GetModuleEndpointFromCache(moduleEndpointId);

        //    string moduleEndpointKey = CacheKeys.ModuleEndpoint(moduleEndpointId);
        //    return _cacheStore.GetAsync<ModuleEndpointCertificateModel>(moduleEndpointKey);
        //}

        public Task<Message> GetResultMsgByRscodeAsync(int rsCode)
        {
            _logger.GetResultMessagesAsync();
            return _cacheService.GetAsync<Message>(CacheKeys.ResultMessagesByRscode(rsCode));
        }

        public Task<Message> GetResultMsgByTitleAsync(string title)
        {
            _logger.GetResultMessagesAsync();
            return _cacheService.GetAsync<Message>(CacheKeys.ResultMessagesByTitle(title));
        }

        public async Task<ThirdPartyMsgMappingModel> GetThirdPartyMsgAsync(string source, string code)
        {
            _logger.GetThirdPartyMsgAsync();
            return await _cacheService.GetAsync<ThirdPartyMsgMappingModel>(CacheKeys.ThirdPartyMsg(source, code));
        }

        public async Task<List<ThirdPartyMsgMappingModel>> GetThirdPartyMsgByEsbRsCode(string sourceName, int esbRsCode)
        {
            return await _cacheService.GetAsync<List<ThirdPartyMsgMappingModel>>(CacheKeys.ThirdPartyMsgByEsbRsCode(esbRsCode, sourceName));
        }

        public async Task AddOrUpdateResultMsgByRscodeAsync(int rsCode, Message model, TimeSpan? expiry = null)
        {
            await _cacheService.SetAsync(CacheKeys.ResultMessagesByRscode(rsCode), model, expiry);
        }

        public async Task AddOrUpdateResultMsgByTitleAsync(string title, Message model, TimeSpan? expiry = null)
        {
            await _cacheService.SetAsync(CacheKeys.ResultMessagesByTitle(title), model, expiry);
        }

        public async Task AddOrUpdateThirdPartyMsgAsync(string source, string code, ThirdPartyMsgMappingModel model, TimeSpan? expiry = null)
        {
            await _cacheService.SetAsync(CacheKeys.ThirdPartyMsg(source, code), model, expiry);
        }

        public async Task AddOrUpdateThirdPartyMsgByEsbRsCodeAsync(string source, int rsCode, List<ThirdPartyMsgMappingModel> model, TimeSpan? expiry = null)
        {
            await _cacheService.SetAsync(CacheKeys.ThirdPartyMsgByEsbRsCode(rsCode, source), model, expiry);
        }

        public async Task BulkInsertResultMsgByRscodeAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ResultMessagesByRscode(model.RsCode), model => model.ToSafeJson());
            await _cacheService.BulkSetAsync(dictionary, expiry);
        }

        public async Task BulkInsertResultMsgByTitleAsync(List<Message> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ResultMessagesByTitle(model.Title), model => model.ToSafeJson());
            await _cacheService.BulkSetAsync(dictionary, expiry);
        }

        public async Task BulkInsertThirdPartyMsgAsync(List<ThirdPartyMsgMappingModel> models, TimeSpan? expiry = null)
        {
            var dictionary = models.ToDictionary(model => CacheKeys.ThirdPartyMsg(model.SourceName, model.SourceRsCode), model => model.ToSafeJson());
            await _cacheService.BulkSetAsync(dictionary, expiry);
        }

        public Task SetTransactionId(string key)
        {
            return _cacheService.SetTidAsync("TID:" + key, "0", _tidExpiry);
        }

        public Task<bool> ValidateSepahTransactionId(string key, int expectedValue = 1)
        {
            return _cacheService.ValidateSepahTransactionId("TID:" + key, expectedValue);
        }

        public Task<long> GetSequenceNumber()
        {
            return _cacheService.GetSequenceNumber();
        }

        public Task<long> GetRefNumber()
        {
            return _cacheService.GetRefNumber();
        }

        #region Client

        public Task<ClientModel> GetClientAsync(string apiKey)
        {
            _logger?.GetClientFromCache(apiKey);
            string clientKey = CacheKeys.Client(apiKey);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public Task<ClientModel> GetClientByIdAsync(int clientId)
        {
            _logger.LogTrace($"GetClientByIdAsync from Cache clientId:{clientId}");
            string clientKey = CacheKeys.ClientById(clientId);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public Task<ClientModel> GetClientByIpAsync(string ipAddress)
        {
            _logger?.GetClientFromCache(ipAddress);
            string clientKey = CacheKeys.ClientByIp(ipAddress);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public async Task<bool> IsMatchAccountNoAndCifStaticPassword(string accountNo, string password)
        {
            string cacheKey = CacheKeys.AccountNoAndCIFStaticPass(password, accountNo);
            var clientIdKey = await _cacheService.GetAsync<string>(cacheKey);

            if (string.IsNullOrWhiteSpace(clientIdKey))
                return await Task.FromResult(false);

            return await Task.FromResult(true);
        }

        public async Task SetMatchAccountNoAndCifStaticPassword(string accountNo, string password, int clientId)
        {
            string cacheKey = CacheKeys.AccountNoAndCIFStaticPass(password, accountNo);
            await _cacheService.AddToSetAsync(CacheKeys.ClientSet(clientId), cacheKey);

            await _cacheService.SetAsync(cacheKey, "1", _expiry);
        }

        public async Task AddOrUpdateClientByIpAsync(ClientModel client, string ipAddress)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string clientKey = CacheKeys.ClientByIp(ipAddress);
                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(client.Id), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);
            }
        }

        public async Task AddOrUpdateClientAsync(ClientModel client, string apiKey, int clientId)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string clientKey = CacheKeys.Client(apiKey);

                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(clientId), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);
            }
        }

        public async Task AddOrUpdateClientAsync(ClientModel client, int clientId)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;

                string clientKey = CacheKeys.ClientById(clientId);
                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(client.Id), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);
            }
        }
        public async Task AddOrUpdateClientBySsoId(ClientModel client, string ssoId)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string clientKey = CacheKeys.ClientBySsoId(ssoId);

                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(client.Id), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);

            }
        }

        public async Task RemoveAllClient(ClientModel client)
        {
            if (client != null)
            {
                string clientSetKey = CacheKeys.ClientSet(client.Id);

                string[] keys = await _cacheService.GetSetMembersAsync(clientSetKey);
                foreach (var key in keys)
                    await _cacheService.RemoveAsync(key);

                //await _cacheStore.RemoveAsync(CacheKeys.Client(client.ApiKey));
                //await _cacheStore.RemoveAsync(CacheKeys.ClientById(client.Id));
                //await _cacheStore.RemoveAsync(CacheKeys.BasicAuthClient(client.BasicAuthUsername));
                //await _cacheStore.RemoveAsync(CacheKeys.CIFClient(client.CIFNickname));
                //await _cacheStore.RemoveAsync(CacheKeys.SsoClientSet(client.SSOClientId));
            }
        }

        #endregion

        #region CIF
        public Task<ClientModel> GetCIFClientAsync(string nickname)
        {
            _logger?.GetCIFClientFromCacheWithNickname(nickname);
            string clientKey = CacheKeys.CIFClient(nickname);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public Task<string> GetClientInfoAccessAsync(string nickname, string ip, string gateType , LogState? logState)
        {
            _logger.LogDebug($"Get CifClientAccess async. nickname: {nickname}, ip: {ip}, gateType: {gateType}" , logState);
            var clientKey = CacheKeys.ClientInfoAccess(nickname, ip, gateType);
            return _cacheService.GetAsync<string>(clientKey);
        }
        public Task<string> GetClientInfoServiceIdAsync(string esbApiId)
        {
            _logger.LogDebug($"Get ServiceId async. esbApiId: {esbApiId}.");
            var clientKey = CacheKeys.ClientInfoServiceId(esbApiId);
            return _cacheService.GetAsync<string>(clientKey);
        }

        public async Task AddOrUpdateClientInfoAccess(string nickname, string ip, string gateType, string access)
        {
            string clientKey = CacheKeys.ClientInfoAccess(nickname, ip, gateType);
            await _cacheService.SetAsync(clientKey, access, TimeSpan.FromDays(1));
        }

        public async Task AddOrUpdateClientInfoServiceIdAsync(string esbApiId, string clientInfoServiceId)
        {
            var clientKey = CacheKeys.ClientInfoServiceId(esbApiId);
            await _cacheService.SetAsync(clientKey, clientInfoServiceId, TimeSpan.FromDays(1));
        }


        public async Task AddOrUpdateCIFClientAsync(ClientModel client, string nickname)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string clientKey = CacheKeys.CIFClient(nickname);
                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(client.Id), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);
            }
        }



        public async Task AddCIFSessionIdAndApiKey(string sessionId, ClientModel client)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string cifSessionKey = CacheKeys.CIFSession(sessionId);
                await _cacheService.SetAsync(cifSessionKey, client, _cifSessionExpiry);
            }
        }

        public async Task RemoveCIFSessionId(string sessionId)
        {
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                string cifSessionKey = CacheKeys.CIFSession(sessionId);
                await _cacheService.RemoveAsync(cifSessionKey);
            }
        }

        public Task<ClientModel> GetCifSessionAsync(string sessionId)
        {
            string cifSessionKey = CacheKeys.CIFSession(sessionId);
            return _cacheService.GetAsync<ClientModel>(cifSessionKey);
        }

        #endregion

        #region BasicAuth
        public Task<ClientModel> GetBasicAuthClientAsync(string username)
        {
            _logger?.GetBasicAuthClientFromCacheWithNickname(username);
            string clientKey = CacheKeys.BasicAuthClient(username);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public async Task AddOrUpdateBaicAuthClientAsync(ClientModel client, string username)
        {
            if (client != null)
            {
                client.InsertDate = DateTime.Now;
                string clientKey = CacheKeys.BasicAuthClient(username);
                await _cacheService.AddToSetAsync(CacheKeys.ClientSet(client.Id), clientKey);
                await _cacheService.SetAsync(clientKey, client, _expiry);
            }
        }


        #endregion

        public Task<bool> IsAnyKey(string key)
        {
            return _cacheService.IsAnyKey(key);
        }

        public Task<int> IncrementKey(string key)
        {
            return _cacheService.IncrementKey(key);
        }

        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry) where T : class
        {
            return _cacheService.SetAsync(key, value, expiry);
        }

        public Task<bool> SetAsync<T>(string key, T value, JsonSerializerSettings jsonSerializerSettings, TimeSpan? expiry) where T : class
        {
            return _cacheService.SetAsync(key, value, expiry , jsonSerializerSettings);
        }

        public async Task<bool> DeleteKey(string key)
        {
            return await _cacheService.DeleteKey(key);
        }

        public async Task<T> GetKey<T>(string key) where T : class
        {
            return await _cacheService.GetAsync<T>(key);
        }

        #region Ard Invoice

        public async Task AddArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice, TimeSpan expiry)
        {
            if (paymentInvoice != null)
            {
                var invoiceKey = CacheKeys.ArdPaymentInvoice(paymentInvoice.TokenId);
                await _cacheService.SetAsync(invoiceKey, paymentInvoice, expiry);
            }
        }
        public async Task UpdateArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            if (paymentInvoice != null)
            {
                var invoiceKey = CacheKeys.ArdPaymentInvoice(paymentInvoice.TokenId);
                await _cacheService.SetWithoutExpiryChangeAsync(invoiceKey, paymentInvoice);
            }
        }
        public async Task RemoveArdPaymentInvoice(ArdPaymentInvoiceModel paymentInvoice)
        {
            if (paymentInvoice != null)
            {
                var invoiceKey = CacheKeys.ArdPaymentInvoice(paymentInvoice.TokenId);
                await _cacheService.RemoveAsync(invoiceKey);
            }
        }
        //public async Task<ArdPaymentInvoiceModel> GetArdPaymentInvoiceById(int clientId, string tokenId)
        //{
        //    var invoiceKey = CacheKeys.ArdPaymentInvoice(clientId, tokenId);

        //    return await _cacheStore.GetAsync<ArdPaymentInvoiceModel>(invoiceKey);
        //}

        public async Task<ArdPaymentInvoiceModel> GetInvoiceByToken(string tokenId)
        {
            var pattern = CacheKeys.ArdPaymentInvoice(tokenId);
            //var key = _cacheStore.GetKeysByPattern(pattern);

            //if (key.Count != 0)
            //    return await _cacheStore.GetAsync<ArdPaymentInvoiceModel>(key[0]);
            return await _cacheService.GetAsync<ArdPaymentInvoiceModel>(pattern);
            //return null;
        }

        #endregion

        #region Transaction
        //public async Task<string> AddOrUpdateTransaction(int clientId, Transaction transaction)
        //{
        //    string transactionKey = CacheKeys.Transaction(clientId, transaction.TransactionId);
        //    await _cacheStore.SetAsync(transactionKey, transaction, null, true);
        //    return transactionKey;
        //}

        public async Task<Transaction<T>> GetTransaction<T>(string transactionKey) where T : ITransactionObject, new()
        {
            return await _cacheService.GetAsync<Transaction<T>>(transactionKey);
        }

        #endregion

        public Task GetLock(string lockName)
        {
            return _cacheService.GetLock(lockName, 0, 0);
        }

        public Task GetLock(string lockName, long expireTime = 120000)
        {
            return _cacheService.GetLock(lockName, expireTime, 0, 0);
        }

        public Task GetLock(string lockName, string lockValue , long expireTime = 120000)
        {
            return _cacheService.GetLockByValue(lockName, lockValue, expireTime);
        }
        public Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            return _cacheService.TryAdd(keyName, ttl);
        }
        public Task<bool> ReleaseLock(string lockName)
        {
            return _cacheService.ReleaseLock(lockName);
        }

        public Task<bool> ReleaseLock(string lockName, string lockValue)
        {
            return _cacheService.ReleaseLockByValue(lockName, lockValue);
        }

        public Task SetKey(string key, string value, TimeSpan? expTime = null)
        {
            return _cacheService.SetAsync(key, value, expTime);
        }

        public Task RemoveKey(string key)
        {
            return _cacheService.RemoveAsync(key);
        }

        public Task<ClientModel> GetClientBySsoClientId(string ssoClientId)
        {
            _logger.LogInformation($"GetClientBySsoId from Cache SsoId:{ssoClientId}");
            string clientKey = CacheKeys.ClientBySsoId(ssoClientId);
            return _cacheService.GetAsync<ClientModel>(clientKey);
        }

        public Task<bool> SetKeyExpire(string keyName, TimeSpan expireTimeSpan)
        {
            return _cacheService.SetKeyExpireAsync(keyName, expireTimeSpan);
        }

        public Task<List<string>> ThrottleExecuteAsync(string match)
        {
            return _cacheService.ExecuteAsync(match);
        }

        public async Task AddOrUpdateCircuitBreaker(string circuitBrakerKey, CircuiteCacheTemplate circuit)
        {
            await _cacheService.SetAsync(circuitBrakerKey, circuit, null);
        }

        public async Task RemoveCircuitBreaker(string circuitBrakerKey)
        {
            await _cacheService.RemoveAsync(circuitBrakerKey);
        }

        public async Task<CircuiteCacheTemplate> GetCircuitBreakerAsync(string circuitBrakerKey)
        {
            return await _cacheService.GetAsync<CircuiteCacheTemplate>(circuitBrakerKey);
        }

        public async Task RemoveClientAsync(int clientId)
        {
            string clientSetKey = CacheKeys.ClientSet(clientId);

            string[] keys = await _cacheService.GetSetMembersAsync(clientSetKey);
            foreach (var key in keys)
            {
                _logger.LogInformation($"Remove Client from redis. key: {key}");
                await _cacheService.RemoveFromSetMembersAsync(clientSetKey, key);
                await _cacheService.RemoveAsync(key);
            }
        }

        public async Task<T> QueuePopAsync<T>(string key)
        {
            return await _cacheService.QueuePopAsync<T>(key);
        }

        public async Task<long> QueuePushAsync<T>(string key, List<T> values)
        {
            return await _cacheService.QueuePushAsync<T>(key, values);
        }

        public async Task<long> QueueLengthAsync(string key)
        {
            return await _cacheService.QueueLengthAsync(key);
        }

        public async Task<T> ListGetByIndexAsync<T>(string key, long index)
        {
            return await _cacheService.ListGetByIndexAsync<T>(key, index);
        }
    }
}