using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiStepUpdateModel
    {
        public Guid Id { get; set; }
        public Guid? ParentStepId { get; set; }
        public Guid MediatorId { get; set; }
        public Guid EndpointAddressId { get; set; }
        public int Step { get; set; }
        public string Name { get; set; }
        public bool SkipProviderErrors { get; set; }
        public bool Reversible { get; set; }
        public string Namespace { get; set; }
        public string AttachPath { get; set; }
        public string RequestQueue { get; set; }
        public string ResponseQueue { get; set; }
        public string Zone { get; set; }
        public int RequestTimeout { get; set; }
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
        public bool UseHttpRequestQueue { get; set; }
        public ClientAccessKind ClientAccessKind { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }
    }
}
