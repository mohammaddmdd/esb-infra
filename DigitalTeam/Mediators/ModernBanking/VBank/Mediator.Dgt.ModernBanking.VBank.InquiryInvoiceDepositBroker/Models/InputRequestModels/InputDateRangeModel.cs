using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.InputRequestModels
{
    public class InputDateRange
    {
        // <summary>
        /// تاریخ از
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;pdatetime(yyyy/MM/dd HH:mm)=>1194")]
        public string FromDateTime { get; set; }

        // <summary>
        /// تاریخ تا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;pdatetime(yyyy/MM/dd HH:mm)=>1194")]
        public string ToDateTime { get; set; }
    }
}