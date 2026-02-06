using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiStepImportModel
    {
        public Guid? Id { get; set; }
        public Guid? ParentStepId { get; set; }
        public string ModuleApiSoapAction { get; set; }
        public string ModuleApiOperationId { get; set; }
        public Guid MediatorId { get; set; }
        public Guid? EndpointAddressId { get; set; }
        public int Step { get; set; }
        public string Name { get; set; }
        public int SkipProviderErrors { get; set; }
        public int Reversible { get; set; }
        public string Namespace { get; set; }
        public string AttachPath { get; set; }
        public string RequestQueue { get; set; }
        public string ResponseQueue { get; set; }
        public string Zone { get; set; }
        public int RequestTimeout { get; set; }
        public bool UseSimulatior { get; set; }
        public bool PersistEndpointReq { get; set; }
        public bool IsIgnoreCookie { get; set; }
        public Nullable<CryptographyAlgorithmType> CryptographyAlgorithm { get; set; }
        public bool IsActive { get; set; }
        public StepRunningKind StepRunningKind { get; set; }
        public MediatorStepKind MediatorStepKind { get; set; }
        public ApiStepOperationKind OperationKind { get; set; }
        public string RecordStepData { get; set; } 
        public string UsingVersion { get; set; }
        public bool? SendAckBeforeProcess { get; set; }
        public bool UseHttpRequestQueue { get; set; }
        public string ModuleApiApiUrl { get; set; }
        public ClientAccessKind ClientAccessKind { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }
    }
}
