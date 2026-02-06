using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models.InputRequestModel
{
    internal class InputPrimaryProfiles
    {
        /// <summary>
        /// شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// لیست نقش های کاربری 
        /// </summary>
        public List<string> SecondaryRoles { get; set; }
    }
}
