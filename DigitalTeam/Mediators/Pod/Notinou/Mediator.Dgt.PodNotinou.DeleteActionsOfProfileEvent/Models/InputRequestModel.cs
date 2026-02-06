using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.DeleteActionsOfProfileEvent.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه اصلی کاربر
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی کاربر
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        /// <summary>
        /// شناسه اکشن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ActionId { get; set; }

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