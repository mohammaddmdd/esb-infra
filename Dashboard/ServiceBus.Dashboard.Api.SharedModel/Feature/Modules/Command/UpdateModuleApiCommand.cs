using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class UpdateModuleApiCommand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "نام اجباری است")]
        public string Name { get; set; }
        [Required(ErrorMessage = "آدرس سرویس اجباری است")]
        public string Path { get; set; }
        [Display(Name = "SoapAction")]
        public string SoapAction { get; set; }
        [Required(ErrorMessage = "شناسه سرویس اجباری است")]
        public string OperationId { get; set; }
        public string SoapOutputTag { get; set; }
        public bool IsEnabled { get; set; }
        [EnumDataType(typeof(HttpMethodType), ErrorMessage = "نوع متد صحیح نیست")]
        public HttpMethodType MethodType { get; set; }
        [StringLength(150, ErrorMessage = "MaxLength")]
        [Display(Name = "NoLogItems")]
        public string NoLogItems { get; set; }
        public EntityStatus EntityStatus { get; set; }
        [StringLength(1000, ErrorMessage = "MaxLength")]
        [Display(Name = "MediatorNamespace")]
        public string MediatorNameSpace { get; set; }
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "IrreversibleMediator")]
        public string IrreversibleMediator { get; set; }
        public bool IrReversibleByClient { get; set; }
        public bool SkipFailedReverse { get; set; }
        public bool ExecuteMode { get; set; } = true;
        public int RequestTimeout { get; set; }
        [Required(ErrorMessage ="بستر ارتباطی اجباری است")]
        public string Zone { get; set; }
        public string ZoneTypeText { get; set; }
        public int RunningStrategy { get; set; }
        public int LastIterationMediatorIndex { get; set; }
        public int MaxCountInGroupServices { get; set; }
        public bool EnableCaching { get; set; }
        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "CacheValidResponse")]
        public string CacheValidResponse { get; set; }
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "CacheExpireTime")]
        public string CacheExpireTime { get; set; }
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "CacheId")]
        public string CacheId { get; set; }
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "SameSessionPattern")]
        public string SameSessionPattern { get; set; }
        public bool EnableTransactionGroup { get; set; }
        public int CountTransactionGroup { get; set; }
        public int ReverseGroupConfig { get; set; }
        public bool EnableTransactionReverseGroup { get; set; }
        [StringLength(4000, ErrorMessage = "MaxLength")]
        [Display(Name = "Description")]
        public string Description { get; set; }
        public bool DisableRequestLog { get; set; }
        public bool InsertRequestBody { get; set; }
        public bool InsertResponseBody { get; set; }
        public bool IsIgnoreCookie { get; set; }
        public bool IsCircuitBreakerActive { get; set; }
        public string CircuitBreakerFailingHttpStatusCodes { get; set; }
        public int CircuitBreakerFailureTreshholdOnClosedState { get; set; }
        public int CircuitBreakerTimeToWaitToChangeStateAsHalfOpenInSeconds { get; set; }
        public string RsCodePath { get; set; }
        public bool ValidateRequestByInputType { get; set; }
        public bool? SendAckBeforeProcess { get; set; }
        public int? SendAckBeforeProcessUI { get; set; }
        public bool ForceExecPostOperations { get; set; }
        public bool? BufferBigSizeReq { get; set; }
        public int? BufferBigSizeReqUI { get; set; }
        public string AuthenticationSchema { get; set; }
        public string TransactionQueue { get; set; }
        public bool ShowSystemResponseHeaders { get; set; } = true;
        public LogState LogState { get; set; }
        public LogState RequestBodyLogState { get; set; }
        public LogState ResponseBodyLogState { get; set; }
    }
}