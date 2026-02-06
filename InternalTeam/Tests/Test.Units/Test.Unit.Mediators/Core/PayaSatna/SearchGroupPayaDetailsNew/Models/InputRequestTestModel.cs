using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models
{
    public class InputRequestTest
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