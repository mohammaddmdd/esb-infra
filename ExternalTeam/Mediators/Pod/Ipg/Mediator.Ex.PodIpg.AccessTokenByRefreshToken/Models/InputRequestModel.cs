using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models
{
    /// <summary>
    /// client will send json of this
    /// </summary>
    public class InputRequest
    {
        /// <summary>
        ///رفرش توکن  دریافتی در سرویس قبل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RefreshToken { get; set; }

        public string RedirectUri { get; set; }
    }
}
