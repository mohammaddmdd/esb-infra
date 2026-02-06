using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.RejectSettlement.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه یکتا 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شناسه یکتا ثبت شده در تسویه
        /// </summary>
        public string OriginalTransactionId { get; set; }

        /// <summary>
        /// شناسه تسویه پادی
        /// </summary>
        public string SettlementId { get; set; }
    }
}