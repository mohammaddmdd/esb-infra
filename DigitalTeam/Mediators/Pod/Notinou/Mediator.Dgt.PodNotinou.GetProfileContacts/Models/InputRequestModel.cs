using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetProfileContacts.Models
{
    internal class InputRequest
    {
        /// <summary>
        ///شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه ثانویه
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        public long? EventId { get; set; }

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