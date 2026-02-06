using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره سپرده حساب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        /// <summary>
        /// مبلغ برداشت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// تاریخ درخواست برداشت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string Date { get; set; }

        /// <summary>
        /// شماره مشتری پاسارگادی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> CustomerNumber { get; set; }
    }
}
