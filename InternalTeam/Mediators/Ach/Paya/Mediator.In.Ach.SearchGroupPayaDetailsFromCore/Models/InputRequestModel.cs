using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// تاریخ تراکنش از
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FromTransactionDate { get; set; }

        /// <summary>
        /// تاریخ تراکنش تا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToTransactionDate { get; set; }

        /// <summary>
        /// شناسه رهگیری تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AsyncTrackerId { get; set; }
    }
}