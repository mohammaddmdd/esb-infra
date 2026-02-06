using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiStep : Entity
    {
        public ModuleApiStep()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid? ParentStepId { get; set; }
        public string Name { get; set; }
        public string NameSpace { get; set; }
        public string Zone { get; set; }
        //public ExecutorZone ExecutorZone { get; set; }
        public int SkipProviderErrors { get; set; } = 0;
        public int Reversible { get; set; } = 0;
        public RequestEndPoint RequestEndPoint { get; set; }
        public Guid? RequestEndPoint_Id { get; set; }
        public string AttachPath { get; set; }
		public string RequestQueue { get; set; }
		public string ResponseQueue { get; set; }
		public int Step { get; set; } = 0;
        public ModuleApi ModuleApi { get; set; }
        public Mediator Mediator { get; set; }
        public bool UseSimulator { get; set; }
        public int RequestTimeout { get; set; }
        public bool PersistEndpointReq { get; set; }
        public bool IsIgnoreCookie { get; set; } = false;
        public Nullable<CryptographyAlgorithmType> CryptographyAlgorithm { get; set; }
        public bool IsActive { get; set; }
        public StepRunningKind StepRunningKind { get; set; } = StepRunningKind.Sync;
        public MediatorStepKind MediatorStepKind { get; set; } = MediatorStepKind.Standard;
        public ApiStepOperationKind OperationKind { get; set; } = ApiStepOperationKind.Standard;
        public string RecordStepData { get; set; }
        public string UsingVersion { get; set; }
		public bool? SendAckBeforeProcess { get; set; }
        public bool UseHttpRequestQueue { get; set; }
        public ClientAccessKind ClientAccessKind { get; set; }
		public bool IsServiceLevelTransaction { get; set; } = false;
        public List<ModuleApiStepPropMapping> ModuleApiStepPropMappings { get; set; }
        public ModuleApiStepDataMapping ModuleApiStepDataMapping { get; set; } 
        public List<ModuleApiStepDecision> ModuleApiStepDecisions { get; set; }
        public List<Header> Headers { get; set; }
        public List<ModuleApiStepClient> ModuleApiStepClients { get; set; }
        public LogState RequestBodyLogState { get; set; } = LogState.Info;
        public LogState ResponseBodyLogState { get; set; } = LogState.Info;
    }
}

