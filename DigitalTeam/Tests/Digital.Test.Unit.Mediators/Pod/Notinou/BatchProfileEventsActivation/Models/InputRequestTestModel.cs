using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// اطلاعات مورد نظر برای فعال و غیر فعال سازی رویداد(ها) برای پروفایل(های) کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputProfileEventTest> ProfileEvents { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        public bool HasExceedMaxItem(int maxSize)
        {
            bool isValid = true;

            if (ProfileEvents?.Count <= maxSize)
                isValid = false;

            return isValid;
        }

        public bool HasAnyItem()
        {
            return ProfileEvents.Any();
        }
    }
}