using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.DeleteProfile.Models
{
    internal class InputRequest
    {
        /// <summary>
        ///شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryIdType { get; set; }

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