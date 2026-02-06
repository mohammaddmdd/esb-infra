using Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// لیستی از شروط برای شخصی‌سازی در پروفایل کاربر 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputCondition> Conditions { get; set; }

        /// <summary>
        /// شناسه اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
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
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        public bool IsConditionsEmpty()
        {
            return !Conditions.Any();
        }
    }
}