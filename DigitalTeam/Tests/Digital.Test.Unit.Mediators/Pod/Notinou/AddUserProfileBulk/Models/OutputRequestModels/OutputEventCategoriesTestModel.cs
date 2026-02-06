using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputEventCategoriesTest
    {
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        public static OutputEventCategoriesTest Create(InputEventCategoriesTest data)
        {
            if (data == null)
                return null;

            return new OutputEventCategoriesTest
            {
                Name = data.Name,
                BusinessActivation = data.BusinessActivation,
                ContactInfo = data.ContactInfo?.Select(OutputContactInfoTest.Create).ToList()
            };
        }
    }
}
