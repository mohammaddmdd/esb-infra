using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.DeleteProfileContacts.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه اطلاعات ارتباطی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ContactId { get; set; }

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