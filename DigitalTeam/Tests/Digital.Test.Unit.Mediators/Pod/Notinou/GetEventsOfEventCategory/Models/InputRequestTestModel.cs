using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models
{
    public class InputRequestTest
    {
        /// <summary>
        ///شماره اولین آیتم 
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        ///اندازه لیست خروجی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        ///صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        /// <summary>
        ///شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی پروفایل	
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        ///شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        ///نوع شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه یا نام دسته بندی رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdOrName { get; set; }

        /// <summary>
        /// نمایش رویدادهای فعال
        /// </summary>
        public bool? BusinessActivation { get; set; }

        internal bool? IsSizeExeeded(long maxSize) => Size > maxSize;
    }
}
