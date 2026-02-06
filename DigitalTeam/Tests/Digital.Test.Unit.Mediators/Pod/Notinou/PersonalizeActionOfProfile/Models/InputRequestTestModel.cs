using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.InputRequestModels;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// اطلاعات مورد نیاز برای شخصی‌سازی اکشن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputCustomizationRequestTest CustomizationRequest { get; set; }

        /// <summary>
        ///شناسه اصلی پروفایل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی پروفایل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه اکشن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ActionId { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }
    }
}
