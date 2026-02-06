using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileContacts.Models.InputRequestModels;
using Newtonsoft.Json;
using System;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileContacts.Models
{
    internal class InputRequestTest
    {
        /// <summary>
        /// آیا کاربر، صاحب کسب‌وکار است و یا مشتری یک کسب‌وکار.
        /// </summary>
        public Boolean? Owner { get; set; }

        /// <summary>
        /// شناسه اطلاعات ارتباطی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ContactId { get; set; }

        /// <summary>
        /// پروفایل کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputContactInfoTest ContactInfo { get; set; }
    }
}

