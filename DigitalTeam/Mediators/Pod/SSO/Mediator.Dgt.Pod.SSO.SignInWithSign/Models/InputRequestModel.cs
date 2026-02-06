using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.SignInWithSign.Models
{
    public class InputRequest
    {
        /// <summary>
        ///وضعیت
        /// </summary>
        public string State { get; set; }

        /// <summary>
        ///شناسه مشتری	
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        ///آدرس بازگشتی		
        /// </summary>
        public string RedirectUri { get; set; }

        /// <summary>
        ///آدرس ارسال پاسخ		
        /// </summary>
        public string CallbackUri { get; set; }

        /// <summary>
        ///نوع اطلاعات درخواستی		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ResponseType { get; set; }

        /// <summary>
        ///اسکوپ	
        /// </summary>
        public string Scope { get; set; }

        /// <summary>
        ///شناسه کاربر	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identity { get; set; }

        /// <summary>
        ///نوع شناسه کاربر		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentityType { get; set; }

        /// <summary>
        ///کد تایید		
        /// </summary>
        public string CodeChallenge { get; set; }

        /// <summary>
        ///نحوه دریافت کد تایید		
        /// </summary>
        public string CodeChallengeMethod { get; set; }

        /// <summary>
        ///معرف	
        /// </summary>
        public string Referrer { get; set; }

        /// <summary>
        ///نوع معرف	
        /// </summary>
        public string ReferrerType { get; set; }

        /// <summary>
        ///کلید
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string KeyId { get; set; }

        /// <summary>
        ///زمان	
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        ///نحوه ی دریافت لینک لاگین	
        /// </summary>
        public string LinkDeliveryType { get; set; }

        /// <summary>
        ///آدرس بازگشت	
        /// </summary>
        public string DisContinueUrl { get; set; }

        /// <summary>
        ///آدرس بازیابی رمز عبور		
        /// </summary>
        public string ResetPasswordUrl { get; set; }
    }
}