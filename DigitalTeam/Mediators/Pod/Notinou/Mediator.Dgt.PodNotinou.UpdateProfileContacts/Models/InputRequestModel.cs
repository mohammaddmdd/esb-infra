using Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// آیا کاربر، صاحب کسب‌وکار است و یا مشتری یک کسب‌وکار.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه اطلاعات ارتباطی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ContactId { get; set; }

        /// <summary>
        /// پروفایل کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputContactInfo ContactInfo { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }
    }
}