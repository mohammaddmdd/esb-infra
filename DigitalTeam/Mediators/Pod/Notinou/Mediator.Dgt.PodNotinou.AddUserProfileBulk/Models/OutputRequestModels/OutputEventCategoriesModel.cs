using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputEventCategories
    {
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        public static OutputEventCategories Create(InputEventCategories data)
        {
            if (data == null)
                return null;

            return new OutputEventCategories
            {
                Name = data.Name,
                BusinessActivation = data.BusinessActivation,
                ContactInfo = data.ContactInfo?.Select(OutputContactInfo.Create).ToList()
            };
        }
    }
}
