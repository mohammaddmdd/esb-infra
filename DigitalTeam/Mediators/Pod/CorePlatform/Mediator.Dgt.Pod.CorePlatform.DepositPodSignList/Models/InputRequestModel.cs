using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models
{
    public class InputRequest
    {

        /// <summary>
        /// شماره سپرده حساب
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositOrIban { get; set; }

        /// <summary>
        /// مبلغ برداشت
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// تاریخ در خواست برداشت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string Date { get; set; }

    }
}
