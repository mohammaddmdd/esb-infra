using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputExtraInfoTest
    {
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategoriesTest> EventCategories { get; set; }

        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventsTest> Events { get; set; }

        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        public static OutputExtraInfoTest Create(InputExtraInfoTest data)
        {
            if (data == null)
                return null;

            return new OutputExtraInfoTest
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(OutputContactInfoTest.Create).ToList(),
                EventCategories = data.EventCategories?.Select(OutputEventCategoriesTest.Create).ToList(),
                Events = data.Events?.Select(OutputEventsTest.Create).ToList(),
            };
        }
    }
}
