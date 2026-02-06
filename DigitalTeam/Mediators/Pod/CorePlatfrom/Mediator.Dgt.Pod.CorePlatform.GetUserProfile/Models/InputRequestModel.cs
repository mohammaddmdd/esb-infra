using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شناسه مشتری
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        ///ClientSecret
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        ///توکن دریافت شده مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }
    }
}
