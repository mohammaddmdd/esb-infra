using Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        ///صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل کاربر
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// اطلاعات نقش های کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputCustomerProfileUpdateRequest CustomerProfileUpdateRequest { get; set; }

    }
}
