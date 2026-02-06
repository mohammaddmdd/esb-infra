using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SaftehV3Hovita.MyPromissoryInquiry.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره/شناسه ملی فرد مورد نظر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string NationalNumber { get; set; }

        /// <summary>
        /// نقش فرد
        /// </summary>       
        public string Role { get; set; }
              
        public string TerminalId { get; set; }
        
        [JsonProperty(Required = Required.Always)]        
        public long Page { get; set; }
        
        [JsonProperty(Required = Required.Always)]        
        public long Size { get; set; }

        /// <summary>
        /// شناسه کلاینت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
