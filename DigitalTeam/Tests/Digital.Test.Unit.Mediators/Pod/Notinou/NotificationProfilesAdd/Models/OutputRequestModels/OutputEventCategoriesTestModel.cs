using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputEventCategoriesTest
    {
        /// <summary>
        /// اطلاعات تماس ، برای لیست دسته بندی ها
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

        /// <summary>
        /// در صورتیکه شناسه دسته بندی وارد نشود ، باید نام دسته بندی وارد شود
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public long? Id { get; set; }

    }
}
