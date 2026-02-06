using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models
{
    public class InputRequest
    {
        /// <summary>
        /// تعداد آیتم قابل مشاهده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public long Size { get; set; }

        /// <summary>
        /// فاصله از اولین آیتم
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)=>1194")]
        public long Offset { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// شناسه آدرس
        /// </summary>
        public long? AddressId { get; set; }
    }
}
