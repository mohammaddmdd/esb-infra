using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class ModuleApiModelBuilder
    {
        #region properties & constructors

        private int _id = 25579;
        private string _apiUrl = "/GetCustomerDeposits";
        private bool _isActive = true;
        private HttpMethodType _methodType = HttpMethodType.Post;
        private List<SoapModuleApiReplaceItemModel> _soapModuleApiReplaceItems = new List<SoapModuleApiReplaceItemModel>();
        private string _soapAction = string.Empty;
        private string _requestSoapAction = string.Empty;
        private string _soapOutputTag = string.Empty;
        private string _noLogItems = string.Empty;
        private string _name = "GetCustomerDeposits";
        private string _mediatorNamespace = "Mediator.Core.GetCustomerDeposits";
        private string _irreversibleMediator = string.Empty;
        private List<ModuleApiStepModel> _moduleApiSteps = new List<ModuleApiStepModel>();
        //private ActiveMqQueueName _zone = ActiveMqQueueName.Dmz;
        private TimeSpan _requestTimeout = new TimeSpan(0, 2, 0);
        private int _executeMode = 1;
        private bool _skipFailedReverse = false;
        private bool _enableCaching = true;
        private string _cacheValidResponse = "\"rsCode\":0";
        private string _cacheExpireTime = "1H";
        private string _cacheId = "5e4aa660-fefd-4751-96e9-54a54870d36b";
        private bool _enableTransactionGroup = false;
        private bool _enableTransactionReverseGroup = false;
        private int _countTransactionGroup = 0;
        private int _reverseGroupConfig = 0;
        private List<ModuleApiRegexSmallModel> _moduleApiRegexes = new List<ModuleApiRegexSmallModel>();
        private int _runningStrategy = 0; //0: normal,1: iterateInputSync,2: iterateInputAsync
        private int _lastIterationMediatorIndex = 0;
        private int _maxCountInGroupServices = 0;
        private List<BusinessRuleModel> _businessRules = new List<BusinessRuleModel>();
        private List<ModuleApiCacheItemSmalModel> _moduleApiCacheItems = new List<ModuleApiCacheItemSmalModel>();
        private List<ModuleApiAppSettingModel> _moduleApiAppSettings = new List<ModuleApiAppSettingModel>();
        private List<StaticValueModel> _staticValues = new List<StaticValueModel>();
        private string _sameSessionPattern = string.Empty;

        private bool _isCircuitBreakerActive = false;
        private int CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds = 30;
        private int CircuitBreakerFailureTreshholdOnClosedState = 5;
        public string CircuitBreakerFailingHttpStatusCodes = "";

        #endregion

        #region method

        public ModuleApiModelBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        public ModuleApiModelBuilder WithApiUrl(string apiUrl)
        {
            _apiUrl = apiUrl;
            return this;
        }
        public ModuleApiModelBuilder WithIsActive(bool isActive)
        {
            _isActive = isActive;
            return this;
        }

        public ModuleApiModelBuilder WithMethodType(HttpMethodType methodType)
        {
            _methodType = methodType;
            return this;
        }

        public ModuleApiModelBuilder WithSoapModuleApiReplaceItems(List<SoapModuleApiReplaceItemModel> soapModuleApiReplaceItems)
        {
            _soapModuleApiReplaceItems = soapModuleApiReplaceItems;
            return this;
        }

        public ModuleApiModelBuilder WithSoapAction(string soapAction)
        {
            _soapAction = soapAction;
            return this;
        }

        public ModuleApiModelBuilder WithRequestSoapAction(string requestSoapAction)
        {
            _requestSoapAction = requestSoapAction;
            return this;
        }

        public ModuleApiModelBuilder WithSoapOutputTag(string soapOutputTag)
        {
            _soapOutputTag = soapOutputTag;
            return this;
        }

        public ModuleApiModelBuilder WithNoLogItems(string noLogItems)
        {
            _noLogItems = noLogItems;
            return this;
        }

        public ModuleApiModelBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ModuleApiModelBuilder WithMediatorNamespace(string mediatorNamespace)
        {
            _mediatorNamespace = mediatorNamespace;
            return this;
        }

        public ModuleApiModelBuilder WithIrreversibleMediator(string irreversibleMediator)
        {
            _irreversibleMediator = irreversibleMediator;
            return this;
        }

        public ModuleApiModelBuilder WithModuleApiSteps(List<ModuleApiStepModel> moduleApiSteps)
        {
            _moduleApiSteps = moduleApiSteps;
            return this;
        }

        //public ModuleApiModelBuilder WithZone(ActiveMqQueueName zone)
        //{
        //    _zone = zone;
        //    return this;
        //}

        public ModuleApiModelBuilder WithRequestTimeout(TimeSpan requestTimeout)
        {
            _requestTimeout = requestTimeout;
            return this;
        }

        public ModuleApiModelBuilder WithExecuteMode(int executeMode)
        {
            _executeMode = executeMode;
            return this;
        }

        public ModuleApiModelBuilder WithSkipFailedReverse(bool skipFailedReverse)
        {
            _skipFailedReverse = skipFailedReverse;
            return this;
        }

        public ModuleApiModelBuilder WithEnableCaching(bool enableCaching)
        {
            _enableCaching = enableCaching;
            return this;
        }

        public ModuleApiModelBuilder WithCacheValidResponse(string cacheValidResponse)
        {
            _cacheValidResponse = cacheValidResponse;
            return this;
        }

        public ModuleApiModelBuilder WithCacheExpireTime(string cacheExpireTime)
        {
            _cacheExpireTime = cacheExpireTime;
            return this;
        }

        public ModuleApiModelBuilder WithCacheId(string cacheId)
        {
            _cacheId = cacheId;
            return this;
        }

        public ModuleApiModelBuilder WithEnableTransactionGroup(bool enableTransactionGroup)
        {
            _enableTransactionGroup = enableTransactionGroup;
            return this;
        }

        public ModuleApiModelBuilder WithEnableTransactionReverseGroup(bool enableTransactionReverseGroup)
        {
            _enableTransactionReverseGroup = enableTransactionReverseGroup;
            return this;
        }

        public ModuleApiModelBuilder WithCountTransactionGroup(int countTransactionGroup)
        {
            _countTransactionGroup = countTransactionGroup;
            return this;
        }

        public ModuleApiModelBuilder WithReverseGroupConfig(int reverseGroupConfig)
        {
            _reverseGroupConfig = reverseGroupConfig;
            return this;
        }

        public ModuleApiModelBuilder WithModuleApiRegexes(List<ModuleApiRegexSmallModel> moduleApiRegexes)
        {
            _moduleApiRegexes = moduleApiRegexes;
            return this;
        }

        public ModuleApiModelBuilder WithRunningStrategy(int runningStrategy)
        {
            _runningStrategy = runningStrategy;
            return this;
        }

        public ModuleApiModelBuilder WithLastIterationMediatorIndex(int lastIterationMediatorIndex)
        {
            _lastIterationMediatorIndex = lastIterationMediatorIndex;
            return this;
        }

        public ModuleApiModelBuilder WithMaxCountInGroupServices(int maxCountInGroupServices)
        {
            _maxCountInGroupServices = maxCountInGroupServices;
            return this;
        }

        public ModuleApiModelBuilder WithBusinessRules(List<BusinessRuleModel> businessRules)
        {
            _businessRules = businessRules;
            return this;
        }

        public ModuleApiModelBuilder WithModuleApiCacheItems(List<ModuleApiCacheItemSmalModel> moduleApiCacheItems)
        {
            _moduleApiCacheItems = moduleApiCacheItems;
            return this;
        }

        public ModuleApiModelBuilder WithModuleApiCacheItem(ModuleApiCacheItemSmalModel moduleApiCacheItem)
        {
            _moduleApiCacheItems.Add(moduleApiCacheItem);
            return this;
        }

        public ModuleApiModelBuilder WithModuleApiAppSettings(List<ModuleApiAppSettingModel> moduleApiAppSettings)
        {
            _moduleApiAppSettings = moduleApiAppSettings;
            return this;
        }

        public ModuleApiModelBuilder WithStaticValues(List<StaticValueModel> staticValues)
        {
            _staticValues = staticValues;
            return this;
        }

        public ModuleApiModelBuilder WithSameSessionPattern(string sameSessionPattern)
        {
            _sameSessionPattern = sameSessionPattern;
            return this;
        }
        public ModuleApiModelBuilder WithCircuitBreakerActivation(bool isCircuitBreakerActive)
        {
            _isCircuitBreakerActive = isCircuitBreakerActive;
            return this;
        }

        public ModuleApiModelBuilder WithCircuitBreakerFailingHttpStatusCodes(string codes)
        {
            CircuitBreakerFailingHttpStatusCodes = codes;
            return this;
        }

        public ModuleApiModel Build()
        {
            var moduleApi = new ModuleApiModel
            {
                ApiUrl = _apiUrl,
                BusinessRules = _businessRules,
                CacheExpireTime = _cacheExpireTime,
                CacheId = _cacheId,
                CacheValidResponse = _cacheValidResponse,
                CountTransactionGroup = _countTransactionGroup,
                EnableCaching = _enableCaching,
                EnableTransactionGroup = _enableTransactionGroup,
                EnableTransactionReverseGroup = _enableTransactionReverseGroup,
                ExecuteMode = _executeMode,
                Id = _id,
                IrreversibleMediator = _irreversibleMediator,
                IsActive = _isActive,
                LastIterationMediatorIndex = _lastIterationMediatorIndex,
                MaxCountInGroupServices = _maxCountInGroupServices,
                MediatorNamespace = _mediatorNamespace,
                MethodType = _methodType,
                ModuleApiAppSettings = _moduleApiAppSettings,
                ModuleApiCacheItems = _moduleApiCacheItems,
                ModuleApiRegexes = _moduleApiRegexes,
                ModuleApiSteps = _moduleApiSteps,
                Name = _name,
                NoLogItems = _noLogItems,
                RequestSoapAction = _requestSoapAction,
                RequestTimeout = _requestTimeout,
                ReverseGroupConfig = _reverseGroupConfig,
                RunningStrategy = _runningStrategy,
                SameSessionPattern = _sameSessionPattern,
                SkipFailedReverse = _skipFailedReverse,
                SoapAction = _soapAction,
                SoapModuleApiReplaceItems = _soapModuleApiReplaceItems,
                SoapOutputTag = _soapOutputTag,
                StaticValues = _staticValues,
                //todo: incomplete
                //Zone = _zone
            };
            moduleApi.IsCircuitBreakerActive = _isCircuitBreakerActive;
            moduleApi.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds = CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds;
            moduleApi.CircuitBreakerFailureTreshholdOnClosedState = CircuitBreakerFailureTreshholdOnClosedState;
            moduleApi.CircuitBreakerFailingHttpStatusCodes = CircuitBreakerFailingHttpStatusCodes;
            return moduleApi;
        }

        #endregion
    }
}
