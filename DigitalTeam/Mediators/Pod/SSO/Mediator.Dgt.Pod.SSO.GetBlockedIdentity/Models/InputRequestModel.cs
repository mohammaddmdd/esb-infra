using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models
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
        /// نوع مشخصه کاربر
        /// </summary>
        public string BlockerIdentity { get; set; }

        /// <summary>
        /// توضیح مسدود شدن کاربر
        /// </summary>
        public string BlockerIdentityType { get; set; }

        /// <summary>
        /// مبدا رکوردهای مورد نظر
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// تعداد رکوردهای مورد نظر
        /// </summary>
        public int? Size { get; set; }
    }
}