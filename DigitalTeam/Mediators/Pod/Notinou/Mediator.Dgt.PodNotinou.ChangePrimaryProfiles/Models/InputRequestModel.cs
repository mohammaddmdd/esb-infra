using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models.InputRequestModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// اطلاعات پروفایل اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputPrimaryProfiles> PrimaryProfiles { get; set; }

        /// <summary>
        /// شناسه ثانویه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        public bool PrimaryProfilesHasAnyItem()
        {
            return PrimaryProfiles.Any();
        }

        public bool HasExceedMaxItem(int maxSize)
        {
            bool isValid = true;

            if (PrimaryProfiles?.Count > maxSize)
                isValid = false;

            return isValid;
        }
    }
}
