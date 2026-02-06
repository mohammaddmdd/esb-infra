using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// هش تصویر کارت ملی یا تصاویر دیگر فرد بارگذاری شده در پاد اسپیس
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ImageHash { get; set; }

        /// <summary>
        /// به فرمت UUID  
        //شناسه ای که توسط فراخواننده سرویس به عنوان Tracker برای callback تعیین می شود
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Tracker { get; set; }

        /// <summary>
        /// ویدئو سلفی فرد بارگذاری شده در پاد اسپیس
        /// </summary>
        public string VideoHash { get; set; }

    }
}
