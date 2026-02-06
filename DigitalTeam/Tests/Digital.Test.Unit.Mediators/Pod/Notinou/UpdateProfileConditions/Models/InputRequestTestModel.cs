using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// لیستی از شروط برای شخصی‌سازی در پروفایل کاربر 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputConditionTest> Conditions { get; set; }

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
        public bool? Owner { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        public bool IsConditionsEmpty()
        {
            return !Conditions.Any();
        }
    }
}