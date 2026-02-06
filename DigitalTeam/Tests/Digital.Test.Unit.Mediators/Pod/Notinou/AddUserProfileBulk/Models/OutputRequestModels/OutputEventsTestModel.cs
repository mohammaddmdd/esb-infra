using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputEventsTest
    {
        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long EventId { get; set; }

        [JsonProperty("conditions", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputConditionsTest> Conditions { get; set; }

        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

        public static OutputEventsTest Create(InputEventsTest data)
        {
            if (data == null)
                return null;

            return new OutputEventsTest
            {
                BusinessActivation = data.BusinessActivation,
                EventId = data.EventId,
                Conditions = data.Conditions?.Select(OutputConditionsTest.Create).ToList(),
                ContactInfo = data.ContactInfo?.Select(OutputContactInfoTest.Create).ToList(),
            };
        }
    }
}
