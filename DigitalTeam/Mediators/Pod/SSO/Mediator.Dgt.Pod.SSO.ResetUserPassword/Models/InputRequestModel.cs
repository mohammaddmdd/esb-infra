using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Models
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
        public string IdentityType { get; set; }

        /// <summary>
        /// حذف رمز عبور قبلی
        /// </summary>
        public bool? ClearPassword { get; set; }

        /// <summary>
        /// حذف رمز عبور قبلی و logout از سامانه های پاد
        /// </summary>
        public bool? ForceLogOut { get; set; }
    }
}