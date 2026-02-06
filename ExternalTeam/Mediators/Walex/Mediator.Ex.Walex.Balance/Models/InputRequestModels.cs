using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Walex.Balance.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کاربری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:10)=>1114")]
        public string Identifier { get; set; }
    }
}
