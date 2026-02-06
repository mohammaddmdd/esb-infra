using Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.BatchProfileEventsActivation.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// اطلاعات مورد نظر برای فعال و غیر فعال سازی رویداد(ها) برای پروفایل(های) کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputProfileEvent> ProfileEvents { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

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