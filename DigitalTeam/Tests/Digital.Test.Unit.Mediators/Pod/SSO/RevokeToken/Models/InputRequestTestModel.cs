using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models
{
    public class InputRequestTest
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
