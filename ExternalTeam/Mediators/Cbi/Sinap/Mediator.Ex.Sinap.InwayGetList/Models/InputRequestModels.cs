using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sinap.InwayGetList.Models
{
    public class InputRequest
    {
        /// <summary>
        /// وضعیت وجوه در راه		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string SendingStatus { get; set; }

        /// <summary>
        /// کد شعبه / خزانه 	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(7:7)=>1114;NumericString=>1194;")]
        public string Branch { get; set; }

        /// <summary>
        /// تاریخ درخواست		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string InwayDate { get; set; }
    }
}
