using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.DeleteBlockedIdentity.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مشخصه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identity { get; set; }

        /// <summary>
        /// نوع مشخصه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentityType { get; set; }

        /// <summary>
        /// توضیح مسدود شدن کاربر
        /// </summary>
        public string Description { get; set; }
    }
}