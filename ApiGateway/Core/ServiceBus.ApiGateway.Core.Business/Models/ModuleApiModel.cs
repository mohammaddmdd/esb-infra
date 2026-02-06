using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiModel
	{
		public int Id { get; set; }
		public string ApiUrl { get; set; }
		public bool IsActive { get; set; }
		public HttpMethodType MethodType { get; set; }
		public List<SoapModuleApiReplaceItemModel> SoapModuleApiReplaceItems { get; set; }
		public string SoapAction { get; set; }
		public string RequestSoapAction { get; set; }
		public string SoapOutputTag { get; set; }
		public string NoLogItems { get; set; }
		public string Name { get; set; }
		public string MediatorNamespace { get; set; }
		public string IrreversibleMediator { get; set; }
		public bool IrReversibleByClient { get; set; }

		public List<ModuleApiStepModel> ModuleApiSteps { get; set; }
		public List<ModuleApiStepModel> ModuleApiPreOperationSteps { get; set; }
		public List<ModuleApiStepModel> ModuleApiPostOperationSteps { get; set; }
		public List<ModuleApiStepModel> ModuleApiInlineOperationSteps { get; set; }
		public QueueExecutorZone Zone { get; set; }
		public TimeSpan RequestTimeout { get; set; }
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
		public List<ModuleApiRegexSmallModel> ModuleApiRegexes { get; set; }
		/// <summary>
		/// 0: normal,1: iterateInputSync,2: iterateInputAsync
		/// </summary>
		public int RunningStrategy { get; set; }
		public int LastIterationMediatorIndex { get; set; }
		public int MaxCountInGroupServices { get; set; }
		public List<BusinessRuleModel> BusinessRules { get; set; }
		public List<ModuleApiCacheItemSmalModel> ModuleApiCacheItems { get; set; }
		public List<ModuleApiAppSettingModel> ModuleApiAppSettings { get; set; }
		public List<StaticValueModel> StaticValues { get; set; } = new List<StaticValueModel>();
		public string SameSessionPattern { get; set; }
		public string OperationId { get; set; }
		public bool InsertRequestBody { get; set; } = true;
		public bool InsertResponseBody { get; set; } = true;
		public bool DisableRequestLog { get; set; } = false;
		public bool IsIgnoreCookie { get; set; } = false;
		public string RsCodePath { get; set; }
		public bool IsCircuitBreakerActive { get; set; } = false;
		public string CircuitBreakerFailingHttpStatusCodes { get; set; } = "";
		public int CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds { get; set; } = 0;
		public int CircuitBreakerFailureTreshholdOnClosedState { get; set; } = 0;
		[JsonIgnore]
		public ICircuitBreaker CircuitBreaker { get; set; }
		[JsonIgnore]
		public ICircuitBreakerProtectionSteratey CircuitBreakerProtectionSteratey { get; set; }
		public List<ModuleApiPropModel> ModuleApiProps { get; set; }
		public List<TransformHeaderModel> TransformHeaders { get; set; } = new List<TransformHeaderModel>();
		public List<StaticHeaderModel> StaticHeaders { get; set; } = new List<StaticHeaderModel>();
		public List<SystemHeaderModel> SystemHeaders { get; set; } = new List<SystemHeaderModel>();
		public List<TotalHeadersModel> TotalHeaderKeys => TransformHeaders
		   .Select(a => new TotalHeadersModel() { Name = a.OutgoingName ?? a.IncomingName, Type = a.HeaderType })
		   .Union(SystemHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
		   .Union(StaticHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
		   .ToList();

		public ModuleApiInputTypeModel ApiInputType { get; set; }
		public bool ValidateRequestByInputType { get; set; }
		public bool? SendAckBeforeProcess { get; set; }
		public bool ForceExecPostOperations { get; set; }
		public string AuthenticationSchema { get; set; }
		public bool? BufferBigSizeReq { get; set; }
		public bool ShowSystemResponseHeaders { get; set; } = true;
		public LogState LogState { get; set; } = LogState.Debug;
		public LogState RequestBodyLogState { get; set; } = LogState.Info;
		public LogState ResponseBodyLogState { get; set; } = LogState.Info;
        public string TransactionQueue {  get; set; }

        public static ModuleApiModel Set(ModuleApi model)
		{
			if (model == null)
				return null;

			var timeout = model.RequestTimeout == 0 ? SystemSettings.DispatcherOptions.RequestTimeout : model.RequestTimeout;
			var apiInputOutputTypes = model.ModuleApiInputOutputTypes.Where(w => w.IsActive && !w.IsOutput && w.Dll != null);
			var apiInputOutputType = apiInputOutputTypes?.FirstOrDefault(x => x.Bank?.Name?.ToLower() == SystemSettings.RequestManagerOptions.MediatorOptions["BankName"].ToLower()) ??
				apiInputOutputTypes?.FirstOrDefault(x => x.Bank?.Name?.ToLower() == "default");

			var result = new ModuleApiModel
			{
				ApiUrl = model.ApiUrl,
				Id = model.Id,
				Name = model.ApiName,
				IsActive = model.IsActive,
				SoapAction = model.SoapAction,
				SoapOutputTag = model.SoapOutputTag,
				MethodType = model.MethodType,
				NoLogItems = model.NoLogItems,
				IrreversibleMediator = model.IrreversibleMediator,
				IrReversibleByClient = model.IrReversibleByClient,
				EnableCaching = model.EnableCaching,
				CacheValidResponse = model.CacheValidResponse,
				SoapModuleApiReplaceItems = model.SoapModuleApiReplaceItems.Select(param => new SoapModuleApiReplaceItemModel
				{
					ItemRoute = param.ItemRoute,
					ReplaceName = param.ReplaceName
				}).ToList(),
				MediatorNamespace = model.MediatorNamespace,
				ModuleApiSteps = model.ModuleApiSteps.Where(x => x.OperationKind == ApiStepOperationKind.Standard).Select(s => ModuleApiStepModel.Set(s, timeout)).OrderBy(o => o.Step).ToList(),
				ModuleApiPreOperationSteps = model.ModuleApiSteps.Where(x => x.OperationKind == ApiStepOperationKind.PreApiOperation).Select(s => ModuleApiStepModel.Set(s, timeout)).OrderBy(o => o.Step).ToList(),
				ModuleApiPostOperationSteps = model.ModuleApiSteps.Where(x => x.OperationKind == ApiStepOperationKind.PostApiOperation).Select(s => ModuleApiStepModel.Set(s, timeout)).OrderBy(o => o.Step).ToList(),
				ModuleApiInlineOperationSteps = model.ModuleApiSteps.Where(x => (int)x.OperationKind <= 6 && (int)x.OperationKind >= 3).Select(s => ModuleApiStepModel.Set(s, timeout)).OrderBy(o => o.Step).ToList(),

				Zone = QueueExecutorZoneManager.Deserialize(model.Zone),
				RequestTimeout = TimeSpan.FromMilliseconds(timeout),
				ExecuteMode = model.ExecuteMode,
				SkipFailedReverse = model.SkipFailedReverse,

				ModuleApiRegexes = model.ModuleApiRegexes?.Where(s => s.IsActive).Select(ModuleApiRegexSmallModel.Set).ToList(),
				RunningStrategy = model.RunningStrategy,
				LastIterationMediatorIndex = model.LastIterationMediatorIndex,
				MaxCountInGroupServices = model.MaxCountInGroupServices,
				BusinessRules = model.BusinessRuleMaps.Where(w => w.IsActive && w.BusinessRule.IsActive)
				.OrderBy(a => a.InsertDate)
				.Select(BusinessRuleModel.Set)
				.ToList(),
				ModuleApiCacheItems = model.ModuleCacheApiItems.Select(ModuleApiCacheItemSmalModel.Set).ToList(),
				ModuleApiAppSettings = model.ModuleApiAppSettings.Select(s => ModuleApiAppSettingModel.Set(s.AppSetting)).ToList(),
				CacheExpireTime = model.CacheExpireTime,
				CacheId = model.CacheId,
				StaticValues = model.StaticValues.Select(StaticValueModel.Set).ToList(),
				EnableTransactionGroup = model.EnableTransactionGroup,
				CountTransactionGroup = model.CountTransactionGroup,
				ReverseGroupConfig = model.ReverseGroupConfig,
				EnableTransactionReverseGroup = model.EnableTransactionReverseGroup,
				SameSessionPattern = model.SameSessionPattern,
				OperationId = model.OperationId,
				InsertRequestBody = model.InsertRequestBody,
				InsertResponseBody = model.InsertResponseBody,
				DisableRequestLog = model.DisableRequestLog,
				IsIgnoreCookie = model.IsIgnoreCookie,

				IsCircuitBreakerActive = model.IsCircuitBreakerActive,
				CircuitBreakerFailingHttpStatusCodes = model.CircuitBreakerFailingHttpStatusCodes,
				CircuitBreakerFailureTreshholdOnClosedState = model.CircuitBreakerFailureTreshholdOnClosedState,
				CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds = model.CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds,
				ModuleApiProps = model.ModuleApiProps.Select(ModuleApiPropModel.Set).ToList(),
				RsCodePath = model.RsCodePath,
				ValidateRequestByInputType = model.ValidateRequestByInputType,
				ApiInputType = ModuleApiInputTypeModel.Set(apiInputOutputType),
				SendAckBeforeProcess = model.SendAckBeforeProcess,
				ForceExecPostOperations = model.ForceExecPostOperations,
				BufferBigSizeReq = model.BufferBigSizeReq,
				AuthenticationSchema = model.AuthenticationSchema,
                ShowSystemResponseHeaders = model.ShowSystemResponseHeaders,
				LogState = model.LogState,
                RequestBodyLogState = model.RequestBodyLogState,
                ResponseBodyLogState = model.ResponseBodyLogState,
                TransactionQueue = model.TransactionQueue
            };

			var mooduleApiHeaders = model.Headers.Where(s => s.IsActive).ToList();
			if (mooduleApiHeaders != null && mooduleApiHeaders.Any())
			{
				result.TransformHeaders = mooduleApiHeaders.OfType<TransformHeader>()?.Select(TransformHeaderModel.Set).ToList();
				result.StaticHeaders = mooduleApiHeaders.OfType<StaticHeader>()?.Select(StaticHeaderModel.Set).ToList();
				result.SystemHeaders = mooduleApiHeaders.OfType<SystemHeader>()?.Select(SystemHeaderModel.Set).ToList();
			}

			return result;

		}
	}
}
