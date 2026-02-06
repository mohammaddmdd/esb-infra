using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Infrastructures.CircuitBreaker.Infra.Configs;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using System;
using System.Threading;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    public class CircuitBreakerProtectionSterategy : ICircuitBreakerProtectionSteratey, IApiCircuitBreakerProtector
    {
        #region properties & constructors
        private readonly CircuitBreakerConfigurations _circuitBreakerConfigurations;
        private readonly ICircuitBreakerContainer _circuitBreakerContainer;
        private readonly ILogger _logger;
        private ModuleModel _module;
        private ICircuitBreakerConfigableLogger _configgableLogger;

        public CircuitBreakerProtectionSterategy(ICircuitBreakerContainer circuitBreakerContainer,
            CircuitBreakerConfigurations circuitBreakerConfigurations,
            ILogger<CircuitBreakerProtectionSterategy> logger,
            ICircuitBreakerConfigableLogger configableLogger )
        {
            _circuitBreakerContainer = circuitBreakerContainer;
            _circuitBreakerConfigurations = circuitBreakerConfigurations;
            _logger = logger;
            _configgableLogger = configableLogger;
        }
        #endregion

        public async Task Protect(ModuleModel module, Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null)
        {
            _logger.LogWithState($"protect with cb with moduleApi id: {module.RequestModuleApi.Id}" , module?.RequestModuleApi?.LogState);
            _module = module;
            _module.RequestModuleApi.CircuitBreakerProtectionSteratey = this;

            if (!IsActive()) return;

            var requestedServiceAddress = GetRequestedServiceAddress(module);

            var circuit = await _circuitBreakerContainer.Get(
                requestedServiceAddress,
                _module.RequestModuleApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds,
                _module.RequestModuleApi.CircuitBreakerFailureTreshholdOnClosedState, _circuitBreakerConfigurations , 
                _module.RequestModuleApi?.LogState);
            try
            {
                circuit.Gaurd(intervalLastUpdateTime, semaphore);
                _module.RequestModuleApi.CircuitBreaker = circuit;
                _logger.LogWithState($"request with path: {requestedServiceAddress} protected with cb. cb is closed" , _module?.RequestModuleApi?.LogState);
                return;
            }
            catch (CircuitIsOpenException)
            {
                _logger.LogWithState($"cb is open - request path : {requestedServiceAddress}", _module?.RequestModuleApi?.LogState);
                throw ServiceBusServerException.ServiceUnavailable(requestedServiceAddress);
            }
        }

        public void CheckResult(SummaryResponseMessageForCB responseMessage, string brokenMediator = null)
        {
            _configgableLogger.LogTrace($"check result with cb with moduleApi id: {_module.RequestModuleApi.Id}-  responseMessage.IsSuccessStatusCode {responseMessage.IsSuccessStatusCode}");

            if (!IsActive()) return;

            if (responseMessage.IsSuccessStatusCode)
            {
                _module.RequestModuleApi.CircuitBreaker.Succed();
                _logger.LogWithState($"cb checkResult: Succed request. moduleApi id: {_module.RequestModuleApi.Id}", _module?.RequestModuleApi?.LogState);

                return;
            }

            var failingStatusCodes = GetFailingCodes();
            if (!failingStatusCodes.Contains(responseMessage.HttpStatusCode))
            {
                _module.RequestModuleApi.CircuitBreaker.Succed();
                _logger.LogWithState($"cb checkResult: Succed. code is NOT in cb broken range. moduleApi id: {_module.RequestModuleApi.Id}" , _module?.RequestModuleApi?.LogState);
                return;
            }

            _module.RequestModuleApi.CircuitBreaker.FailureCode = responseMessage.HttpStatusCode.ToString();
            
            _module.RequestModuleApi.CircuitBreaker.FailureContent = $"reqId:{responseMessage.ReqId} - endpointUri : {responseMessage.EndpointUri} - FailureContent : {responseMessage.Content?.ToString()}";
            _logger.LogWithState($"cb checkResult: Trip: request code is in cb broken range. moduleApi id: {_module.RequestModuleApi.Id}", _module?.RequestModuleApi?.LogState);

            _module.RequestModuleApi.CircuitBreaker.Trip(brokenMediator);
            _configgableLogger.LogTrace($"cb checkResult -Trip- ends: moduleApi id: {_module.RequestModuleApi.Id}");


        }

        #region private methods
        private bool IsActive()
        {
            
            if (!_module.RequestModuleApi.IsCircuitBreakerActive)
                return false;

            if (_module.ModuleType == ModuleType.Restful || _module.ModuleType == ModuleType.Soap)
            {
                _logger.LogWithState($"cb is active" , _module?.RequestModuleApi?.LogState);
                return true;
            }

            _configgableLogger.LogTrace($" moduleApi with id: {_module.RequestModuleApi.Id} has ModuleType: {_module.ModuleType}. this type is not supported to protect by cb");
            return false;
        }
        private string GetRequestedServiceAddress(ModuleModel module)
        {
            return $"{module.ModuleSection}/{module.RequestModuleApi.ApiUrl}";
        }
        private List<int> GetFailingCodes()
        {
            _configgableLogger.LogTrace($"failing statusCode for generalConfig is :{_circuitBreakerConfigurations.FailureHttpStatusCodes} and for moduleApi is set to {_module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes}");

            if (string.IsNullOrWhiteSpace(_module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes))
                return _circuitBreakerConfigurations.FailureHttpStatusCodes;

            return CircuitBreakerFailureHttpStatusCodeExtractor.Extract(_module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes);
        }
        
        #endregion
    }
}

