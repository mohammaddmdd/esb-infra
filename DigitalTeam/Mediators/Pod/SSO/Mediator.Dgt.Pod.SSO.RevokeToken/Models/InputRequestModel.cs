using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.RevokeToken.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// توکن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }

        /// <summary>
        /// نوع توکن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TokenTypeHint { get; set; }

        /// <summary>
        /// تایید کننده کد
        /// </summary>
        public string CodeVerifier { get; set; }
    }
}
