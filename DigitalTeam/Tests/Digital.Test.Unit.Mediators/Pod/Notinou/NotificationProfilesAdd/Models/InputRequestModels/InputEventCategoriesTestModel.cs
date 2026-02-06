using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputEventCategoriesTest
    {
        /// <summary>
        /// اطلاعات تماس کاربر
        /// </summary>
        public List<InputContactInfoTest> ContactInfo { get; set; }

        /// <summary>
        /// نام دسته بندی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// فعال یا غیرفعال بودن دسته بندی
        /// </summary>
        public bool? BusinessActivation { get; set; }
    }
}
