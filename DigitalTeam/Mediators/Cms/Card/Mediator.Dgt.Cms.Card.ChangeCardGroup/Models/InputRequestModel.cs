using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Cms.Card.ChangeCardGroup.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره کارت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        /// <summary>
        /// نوع گروه کارت جدید
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int CardGroupCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? PassStateChange { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}