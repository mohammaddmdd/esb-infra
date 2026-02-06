using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مشخصه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identity { get; set; }

        /// <summary>
        /// نوع مشخصه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentityType { get; set; }

        /// <summary>
        /// میزان اعتبار کاربر
        /// </summary>
        public int? Credit { get; set; }

        /// <summary>
        /// بازه زمانی اعتبار فراخوانی سرویس‌ها
        /// </summary>
        public int? CreditInterval { get; set; }

        /// <summary>
        /// واحد زمانی مورد نظر برای بازه زمانی
        /// </summary>
        public string TimeUnit { get; set; }
    }
}