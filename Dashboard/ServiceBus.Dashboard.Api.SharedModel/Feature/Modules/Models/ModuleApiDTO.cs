using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{
    public class ModuleApiDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string SoapAction { get; set; }
        public string SoapOutputTag { get; set; }
        public string OperationId { get; set; }
        public bool IsEnabled { get; set; }
        public HttpMethodType MethodType { get; set; }
        public ModuleType ModuleType { get; set; }
        public ESBConnectionType ESBConnectionType{ get; set; }
        public string MediatorNamespace { get; set; }
        public string IrreversibleMediator { get; set; }
        public bool IrReversibleByClient { get; set; }
        public bool SkipFailedReverse { get; set; }
        public int ExecuteMode { get; set; }
        public int RequestTimeout { get; set; }
        public string Zone { get; set; }
        public string NoLogItems { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int RunningStrategy { get; set; }
        public int LastIterationMediatorIndex { get; set; }
        public int MaxCountInGroupServices { get; set; }
        public bool? EnableCaching { get; set; }
        public string CacheValidResponse { get; set; }
        public string CacheExpireTime { get; set; }
        public string CacheId { get; set; }
        public bool EnableTransactionGroup { get; set; }
        public int CountTransactionGroup { get; set; }
        public int ReverseGroupConfig { get; set; }
        public bool EnableTransactionReverseGroup { get; set; }
        public string SameSessionPattern { get; set; }
        public string Description { get; set; }
        public bool InsertRequestBody { get; set; }
        public bool InsertResponseBody { get; set; }
        public bool DisableRequestLog { get; set; }
        public bool IsIgnoreCookie { get; set; }
        public bool IsCircuitBreakerActive { get; set; }
        public string CircuitBreakerFailingHttpStatusCodes { get; set; }
        public int CircuitBreakerFailureTreshholdOnClosedState { get; set; }
        public int CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds { get; set; }
        public string RsCodePath { get; set; }
        public bool ValidateRequestByInputType { get; set; }
        public bool? SendAckBeforeProcess { get; set; }
        public bool? BufferBigSizeReq { get; set; }

        public int SendAckBeforeProcessUI
        {
            get
            {
                if (SendAckBeforeProcess == true)
                    return 1;
                else if (SendAckBeforeProcess == false)
                    return 0;
                else
                    return -1;
            }
            set
            {
                if (value == 1)
                    SendAckBeforeProcess = true;
                else if (value == 0)
                    SendAckBeforeProcess = false;
                else
                    SendAckBeforeProcess = null;
            }
        }

        public int? CloneFromApiId { get; set; }
        public bool ForceExecPostOperations { get; set; }
        public string AuthenticationSchema { get; set; }
        public bool ShowSystemResponseHeaders { get; set; }
        public LogState LogState { get; set; }
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }
        public string TransactionQueue { get; set; }
    }
}