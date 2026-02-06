using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputExtraInfo
    {
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategories> EventCategories { get; set; }

        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEvents> Events { get; set; }

        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        [JsonProperty("withPrimaryContactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public bool? WithPrimaryContactInfo { get; set; }

        [JsonProperty("roles", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Roles { get; set; }

        public static OutputExtraInfo Create(InputExtraInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputExtraInfo
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(OutputContactInfo.Create).ToList(),
                EventCategories = data.EventCategories?.Select(OutputEventCategories.Create).ToList(),
                Events = data.Events?.Select(x => OutputEvents.Create(x, logger)).ToList(),
                WithPrimaryContactInfo = data.WithPrimaryContactInfo,
                Roles = data.Roles
            };
        }
    }
}
