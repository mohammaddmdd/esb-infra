using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Cms.CreditCard.ChangeCardAccountState.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long FileNumber { get; set; }

        /// <summary>
        /// وضعیت جدید پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int NewState { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}
