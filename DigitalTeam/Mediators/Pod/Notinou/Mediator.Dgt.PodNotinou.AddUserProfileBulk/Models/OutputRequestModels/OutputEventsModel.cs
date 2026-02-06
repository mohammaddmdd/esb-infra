using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputEvents
    {
        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long EventId { get; set; }

        [JsonProperty("conditions", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputConditions> Conditions { get; set; }

        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        public static OutputEvents Create(InputEvents data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputEvents
            {
                BusinessActivation = data.BusinessActivation,
                EventId = data.EventId,
                Conditions = data.Conditions?.Select(x => OutputConditions.Create(x, logger)).ToList(),
                ContactInfo = data.ContactInfo?.Select(OutputContactInfo.Create).ToList(),
            };
        }
    }
}
