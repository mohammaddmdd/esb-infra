using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Bi.RePaymentScore.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شناسه کاربر 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UserId { get; set; }

        /// <summary>
        /// از تاریخ
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1882;")]
        public string StartDate { get; set; }

        /// <summary>
        /// تا تاریخ
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1882;")]
        public string EndDate { get; set; }
    }
}
