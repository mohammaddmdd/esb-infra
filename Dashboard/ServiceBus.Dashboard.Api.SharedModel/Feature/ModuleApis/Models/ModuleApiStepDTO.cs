using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ModuleApiStepDTO
    {
        public Guid Guid { get; set; }
        public Guid? ParentStepId { get; set; }
        //public string ParentStepName { get; set; }
        public Guid MediatorId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ModuleApiId { get; set; }
        public string ModuleApiName { get; set; }
        public int Step { get; set; }
        public string StepName { get; set; }
        public string StepNameSpace { get; set; }
        public string StepAttachPath { get; set; }
        public string RequestQueue { get; set; }
        public string ResponseQueue { get; set; }
        public string StepZone { get; set; }
        public int StepRequestTimeout { get; set; }
        public bool StepSkipProviderErrors { get; set; }
        public bool StepReversible { get; set; }
        public string StepEndpointAddressName { get; set; }
        public Guid StepEndpointAddressId { get; set; }
        public string EndpointAddressPath { get; set; }
        public bool UseSimulator { get; set; }
        public bool PersistEndpointReq { get; set; }
        public bool IsIgnoreCookie { get; set; }
        public Nullable<CryptographyAlgorithmType> CryptographyAlgorithm { get; set; }
        public StepRunningKind StepRunningKind { get; set; } = StepRunningKind.Sync;
        public MediatorStepKind MediatorStepKind { get; set; } = MediatorStepKind.Standard;
        public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
        public List<int> RecordStepData { get; set; }
        public bool IsActive { get; set; }
        public string UsingVersion { get; set; }
        public bool? SendAckBeforeProcess { get; set; }
        public int? SendAckBeforeProcessUI { get; set; }
        public bool UseHttpRequestQueue { get; set; }
        public ClientAccessKind ClientAccessKind { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
        public LogState RequestBodyLogState { get; set; } = LogState.Info;
        public LogState ResponseBodyLogState { get; set; } = LogState.Info;
    }
}