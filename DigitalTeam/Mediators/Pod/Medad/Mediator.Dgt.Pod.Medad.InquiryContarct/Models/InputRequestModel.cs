using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.InquiryContract.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شناسه یکتا قرارداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomId { get; set; }

        /// <summary>
        /// نوع سند
        /// </summary>
        public string CustomType { get; set; }

        /// <summary>
        /// صفحه مورد نظر قرارداد
        /// </summary>
        public int? PageNumber { get; set; }

        /// <summary>
        /// تاریخ اعتبار سند
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string ValidateTime { get; set; }
    }
}
