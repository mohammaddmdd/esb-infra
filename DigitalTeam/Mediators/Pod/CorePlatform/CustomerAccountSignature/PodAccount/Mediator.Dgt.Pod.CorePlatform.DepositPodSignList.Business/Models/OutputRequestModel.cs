using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models
{
    public class OutputRequest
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
        public decimal? Amount { get; set; }

        /// <summary>
        /// تاریخ در خواست برداشت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string Date { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data==null)
                return null;

            return new OutputRequest()
            {
               DepositOrIban = string.IsNullOrWhiteSpace(data.DepositNumber) ? data.Iban : data.DepositNumber,
               Amount = data.Amount.Value
            };
        }
    }
}
