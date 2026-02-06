using Mediator.Dgt.PodNotinou.InsertProfileContacts.Models.InputRequestModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InsertProfileContacts.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی پروفایل های برگردانده شده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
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
        /// نام دسته بندی رویداد
        /// </summary>
        public string EventCategoryName { get; set; }

        /// <summary>
        /// اطلاعات تماسی پروفایل کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputCommunications> Communications { get; set; }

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