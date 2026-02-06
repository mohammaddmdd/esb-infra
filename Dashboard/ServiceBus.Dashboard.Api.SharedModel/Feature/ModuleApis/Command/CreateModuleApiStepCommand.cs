using System;
using System.Diagnostics.CodeAnalysis;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class CreateModuleApiStepCommand
    {
        public Guid? ParentStepId { get; set; }
        public Guid MediatorId { get; set; }
        public string StepName { get; set; }
        public string StepNameSpace { get; set; }
        public string StepAttachPath { get; set; }
        public string RequestQueue { get; set; }
        public string ResponseQueue { get; set; }
        public Guid StepEndpointAddressId { get; set; }
        public string StepZone { get; set; }
        public int StepRequestTimeout { get; set; }
        public bool StepSkipProviderErrors { get; set; }
        public bool StepReversible { get; set; }
        public bool UseSimulator { get; set; }
        public bool PersistEndpointReq { get; set; }
        public bool IsIgnoreCookie { get; set; }
        public CryptographyAlgorithmType? CryptographyAlgorithm { get; set; }
        public int CryptographyAlgorithmInt
        {
            get
            {
                if (CryptographyAlgorithm is null)
                    return 10;
                return (int)CryptographyAlgorithm;
            }
            set
            {
                if (value > 9)
                    CryptographyAlgorithm = (CryptographyAlgorithmType?)null;
                else
                    CryptographyAlgorithm = (CryptographyAlgorithmType?)value;
            }
        }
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
		public bool IsServiceLevelTransaction { get; set; } = false;
		public LogState RequestBodyLogState { get; set; } = LogState.Info;
		public LogState ResponseBodyLogState { get; set; } = LogState.Info;
	}
}
