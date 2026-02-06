using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.SignNamadByUserId.Models
{
    public class InputRequest
    {
        /// <summary>
        /// الگوریتم مورد استفاده جهت رمزنگاری
        /// </summary>
        public string Algorithm { get; set; }

        /// <summary>
        /// اطلاعات مورد نظر جهت رمزنگاری	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Payload { get; set; }

        /// <summary>
        /// توکن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccessToken { get; set; }
    }
}