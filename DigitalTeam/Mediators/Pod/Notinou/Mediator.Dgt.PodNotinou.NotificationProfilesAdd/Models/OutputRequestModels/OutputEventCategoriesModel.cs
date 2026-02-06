using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputEventCategories
    {
        /// <summary>
        /// اطلاعات تماس ، برای لیست دسته بندی ها
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        /// <summary>
        /// در صورتیکه شناسه دسته بندی وارد نشود ، باید نام دسته بندی وارد شود
        /// </summary>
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
