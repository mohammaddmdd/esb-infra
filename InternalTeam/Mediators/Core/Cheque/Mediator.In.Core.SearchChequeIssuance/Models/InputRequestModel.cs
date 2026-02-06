using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchChequeIssuance.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شعبه درخواست دهنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestedBranchCode { get; set; }

        /// <summary>
        /// شناسه
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// تاریخ درخواست از
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string DateFrom { get; set; }

        /// <summary>
        /// تاریخ درخواست تا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string DateTo { get; set; }

        /// <summary>
        /// چک رمزدار است یا خیر؟
        /// </summary>
        public bool? Certified { get; set; }

        /// <summary>
        /// وضعیت درخواست
        /// </summary>
        public bool? Status { get; set; }

        /// <summary>
        /// کد بانک مقصد
        /// </summary>
        public string AcquireBankCode { get; set; }

        /// <summary>
        /// کد شعبه مقصد
        /// </summary>
        public string AcquireBranchCode { get; set; }
    }
}
