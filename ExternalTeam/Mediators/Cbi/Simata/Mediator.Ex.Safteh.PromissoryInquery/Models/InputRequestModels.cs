using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره/شناسه ملی دارنده سفته 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string IssuerNN { get; set; }

        /// <summary>
        /// کد ثنای دارنده سفته
        /// </summary>
        public string IssuerSanaCode { get; set; }

        /// <summary>
        /// شناسه یکتای سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PromissoryId { get; set; }

        /// <summary>
        /// شناسه کلاینت
        /// </summary>        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
