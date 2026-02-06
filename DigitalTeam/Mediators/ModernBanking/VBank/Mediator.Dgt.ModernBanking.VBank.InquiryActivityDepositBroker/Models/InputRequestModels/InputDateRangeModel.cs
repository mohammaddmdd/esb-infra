using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.InputRequestModels
{
    public class InputDateRange
    {
        // <summary>
        /// تاریخ از
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd HH:mm)=>1194;")]
        public string FromDateTime { get; set; }

        // <summary>
        /// تاریخ تا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd HH:mm)=>1194;")]
        public string ToDateTime { get; set; }
    }
}
