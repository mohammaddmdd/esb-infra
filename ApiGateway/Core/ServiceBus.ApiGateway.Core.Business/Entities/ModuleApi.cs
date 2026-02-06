using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApi : Entity
    {
        public ModuleApi()
        {
            SubscriptionApis = new List<SubscriptionApi>();
            SoapModuleApiReplaceItems = new List<SoapModuleApiReplaceItem>();
            ModuleApiSteps = new List<ModuleApiStep>();
            ModuleApiRegexes = new List<ModuleApiRegex>();
            ModuleApiInputOutputTypes = new List<ModuleApiInputOutputType>();
            BusinessRuleMaps = new List<BusinessRuleMap>();
            ModuleCacheApiItems = new List<ModuleApiCacheItem>();
            ModuleApiAppSettings = new List<ModuleApiAppSetting>();
            StaticValues = new List<StaticValue>();
            ModuleApiProps = new List<ModuleApiProp>();
        }

        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string ApiName { get; set; }
        public string ApiUrl { get; set; }
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public string NoLogItems { get; set; }
        public bool IsActive { get; set; }
        public HttpMethodType MethodType { get; set; }
        public Module Module { get; set; }
        public List<SubscriptionApi> SubscriptionApis { get; set; }
        public List<SoapModuleApiReplaceItem> SoapModuleApiReplaceItems { get; set; }
        public string SoapOutputTag { get; set; }
        public string MediatorNamespace { get; set; }
        public string IrreversibleMediator { get; set; }
		public bool IrReversibleByClient { get; set; }
		public List<ModuleApiStep> ModuleApiSteps { get; set; }
        public string Zone { get; set; }
        //public ExecutorZone ExecutorZone { get; set; }
        public int RequestTimeout { get; set; }
        public int ExecuteMode { get; set; }
        public bool SkipFailedReverse { get; set; }
        public bool EnableCaching { get; set; }
        public string CacheValidResponse { get; set; }
        public string CacheExpireTime { get; set; }
        public string CacheId { get; set; }
        public bool EnableTransactionGroup { get; set; }
        public bool EnableTransactionReverseGroup { get; set; }
        public int CountTransactionGroup { get; set; }
        public int ReverseGroupConfig { get; set; }
        public List<ModuleApiRegex> ModuleApiRegexes { get; set; }
        public int RunningStrategy { get; set; } = 0; //0: normal,1: iterateInputSync,2: iterateInputAsync
        public int LastIterationMediatorIndex { get; set; } = 1000;
        public int MaxCountInGroupServices { get; set; } = 1000;
        public virtual List<ModuleApiInputOutputType> ModuleApiInputOutputTypes { get; set; }
        public List<BusinessRuleMap> BusinessRuleMaps { get; set; }
        public List<ModuleApiCacheItem> ModuleCacheApiItems { get; set; }
        public virtual List<ModuleApiAppSetting> ModuleApiAppSettings { get; set; }
        public List<StaticValue> StaticValues { get; set; }
        public string SameSessionPattern { get; set; }
        public string Description { get; set; }
        public bool InsertRequestBody { get; set; } = true;
        public bool InsertResponseBody { get; set; } = true;
        public bool DisableRequestLog { get; set; } = false;
        public List<EventBusTopicModuleApi> EventBusTopicModuleApis { get; set; }
        public bool IsIgnoreCookie { get; set; } = false;
        public bool IsCircuitBreakerActive { get; set; } = false;
        public string CircuitBreakerFailingHttpStatusCodes { get; set; } = "";
        public int CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds { get; set; } = 0;
        public int CircuitBreakerFailureTreshholdOnClosedState { get; set; } = 0;
        public List<ModuleApiProp> ModuleApiProps { get; set; }
        public string RsCodePath { get; set; }
        public List<Header> Headers { get; set; }
        public bool ValidateRequestByInputType { get; set; } = false;
        public bool? SendAckBeforeProcess { get; set; }
        public int? MonitoringDayCount { get; set; }
        public int? MonitoringFailurePercentThreshhold { get; set; }
        public int? MonitoringResponseTimeThreshhold { get; set; }
        public int? MonitoringTimePeriodInMinute { get; set; }
        public string AcceptableMonitoringStatusCodes { get; set; }
        public bool? CheckOnMonitoring { get; set; }
        public int? MaximumMonitoringCarePercentage { get; set; }
        public int? CloneFromApiId { get; set; }
        public bool ForceExecPostOperations { get; set; }
		public bool? BufferBigSizeReq { get; set; }
        public string AuthenticationSchema { get; set; }
        public string TransactionQueue { get; set; }
        public bool ShowSystemResponseHeaders { get; set; }
        public LogState LogState { get; set; } = LogState.Debug;
        public LogState RequestBodyLogState { get; set; } = LogState.Info;
        public LogState ResponseBodyLogState { get; set; } = LogState.Info;
    }
}