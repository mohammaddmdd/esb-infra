using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
	public record ModuleApiStepModel
	{
		public string NameSpace { get; set; }
		public QueueExecutorZone Zone { get; set; }
		public int SkipProviderErrors { get; set; }
		public int Reversible { get; set; }
		public RequestEndPointModel EndPoint { get; set; }
		public string RequestQueue { get; set; }
		public string ResponseQueue { get; set; }
		public int Step { get; set; }
		public List<MediatorRegexSmallModel> MediatorRegexs { get; set; }
		public TimeSpan RequestTimeout { get; set; }
		public bool UseSimulator { get; set; }
		public bool PersistEndpointReq { get; set; }
		public Guid Id { get; set; }
		public Guid? ParentStepId { get; set; }
		public bool IsIgnoreCookie { get; set; } = false;
		public Nullable<CryptographyAlgorithmType> CryptographyAlgorithm { get; set; }
		public StepRunningKind StepRunningKind { get; set; } = StepRunningKind.Sync;
		public MediatorStepKind MediatorStepKind { get; set; } = MediatorStepKind.Standard;
		public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
		public string RecordStepData { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
		public string UsingVersion { get; set; }
		public bool? SendAckBeforeProcess { get; set; }
		public bool UseHttpRequestQueue { get; set; }
		public MediatorModel Mediator { get; set; }
		public ModuleApiStepDataMappingModel ModuleApiStepDataMapping { get; set; } = new ModuleApiStepDataMappingModel();
		public List<ModuleApiStepDecisionModel> ModuleApiStepDecisions { get; set; } = new List<ModuleApiStepDecisionModel>();
		public List<ModuleApiStepPropMappingModel> ModuleApiStepPropMappings { get; set; } = new List<ModuleApiStepPropMappingModel>();
		public List<TransformHeaderModel> TransformHeaders { get; set; } = new List<TransformHeaderModel>();
		public List<StaticHeaderModel> StaticHeaders { get; set; } = new List<StaticHeaderModel>();
		public List<SystemHeaderModel> SystemHeaders { get; set; } = new List<SystemHeaderModel>();
		public ClientAccessKind ClientAccessKind { get; set; } = ClientAccessKind.BlackList;
		public bool IsActive { get; set; } = false;
		public List<ModuleApiStepClient> ModuleApiStepClients { get; set; } = new List<ModuleApiStepClient>();
		public List<TotalHeadersModel> TotalHeaderKeys => TransformHeaders
		   .Select(a => new TotalHeadersModel() { Name = a.OutgoingName ?? a.IncomingName, Type = a.HeaderType })
		   .Union(SystemHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
		   .Union(StaticHeaders.Select(a => new TotalHeadersModel() { Name = a.OutgoingName, Type = HeaderType.Input }))
			.ToList();
        public LogState RequestBodyLogState { get; set; } = LogState.Info;
        public LogState ResponseBodyLogState { get; set; } = LogState.Info;


        public static ModuleApiStepModel Set(ModuleApiStep model, int apiRequestTimeout)
		{
			if (model == null)
				return null;


			var result = new ModuleApiStepModel
			{
				NameSpace = model.NameSpace,
				Zone = QueueExecutorZoneManager.Deserialize(model.Zone),
				SkipProviderErrors = model.SkipProviderErrors,
				Reversible = model.Reversible,
				EndPoint = RequestEndPointModel.Set(model),
				Step = model.Step,
				MediatorRegexs = model.Mediator?.MediatorRegexs?.Where(s => s.IsActive).Select(MediatorRegexSmallModel.Set).ToList(),
				RequestTimeout = TimeSpan.FromMilliseconds(model.RequestTimeout == 0 ? apiRequestTimeout : model.RequestTimeout),
				UseSimulator = model.UseSimulator,
				PersistEndpointReq = model.PersistEndpointReq,
				Id = model.Id,
				IsIgnoreCookie = model.IsIgnoreCookie,
				CryptographyAlgorithm = model.CryptographyAlgorithm,
				ModuleApiStepDataMapping = ModuleApiStepDataMappingModel.Set(model.ModuleApiStepDataMapping),
				ModuleApiStepDecisions = model.ModuleApiStepDecisions?.Select(ModuleApiStepDecisionModel.Set).ToList(),
				ModuleApiStepPropMappings = model.ModuleApiStepPropMappings?.Select(ModuleApiStepPropMappingModel.Set).ToList(),
				MediatorStepKind = model.MediatorStepKind,
				StepRunningKind = model.StepRunningKind,
				UsingVersion = model.UsingVersion,
				Mediator = MediatorModel.Set(model.Mediator),
				SendAckBeforeProcess = model.SendAckBeforeProcess,
				UseHttpRequestQueue = model.UseHttpRequestQueue,
				ParentStepId = model.ParentStepId,
				OperationKind = model.OperationKind,
				ModuleApiStepClients = model.ModuleApiStepClients,
				ClientAccessKind = model.ClientAccessKind,
				IsActive = model.IsActive,
				RequestQueue = model.RequestQueue,
				ResponseQueue = model.ResponseQueue,
				RecordStepData = model.RecordStepData,
				IsServiceLevelTransaction = model.IsServiceLevelTransaction,
				RequestBodyLogState = model.RequestBodyLogState,
				ResponseBodyLogState = model.ResponseBodyLogState
			};


			var mooduleApiStepHeaders = model.Headers.Where(s => s.IsActive).ToList();
			if (mooduleApiStepHeaders != null && mooduleApiStepHeaders.Any())
			{
				result.TransformHeaders?.AddRange(mooduleApiStepHeaders.OfType<TransformHeader>()?.Select(TransformHeaderModel.Set).ToList());
				result.StaticHeaders?.AddRange(mooduleApiStepHeaders.OfType<StaticHeader>()?.Select(StaticHeaderModel.Set).ToList());
				result.SystemHeaders?.AddRange(mooduleApiStepHeaders.OfType<SystemHeader>()?.Select(SystemHeaderModel.Set).ToList());
			}

			return result;
		}

		public static ModuleApiStepModel Create(BusinessRuleTemplateMediatorModel model)
		{
			if (model == null)
				return null;

			var result = new ModuleApiStepModel
			{
				NameSpace = model.NameSpace,
				Zone = QueueExecutorZoneManager.Deserialize(model.Zone.QueueName),
				SkipProviderErrors = model.SkipProviderErrors,
				Reversible = model.Reversible,
				EndPoint = model.EndPoint,
				Step = model.Step,
				MediatorRegexs = model.MediatorRegexs,
				RequestTimeout = model.RequestTimeout,
				IsActive = true
			};

			return result;
		}

	}
}
