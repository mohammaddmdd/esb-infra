using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.PodIpg.HandShake.Order.Models
{
    internal class InputRequest
    {
        #region HandShake

        /// <summary>
        /// نام دستگاه کاربر
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// سیستم عامل دستگاه
        /// </summary>
        public string DeviceOs { get; set; }

        /// <summary>
        /// نسخه نرم افزار دستگاه
        /// </summary>
        public string DeviceAppVersion { get; set; }

        /// <summary>
        /// نسخه سیستم عامل دستگاه
        /// </summary>
        public string DeviceOsVersion { get; set; }

        /// <summary>
        /// نوع دستگاه
        /// </summary>
        public string DeviceType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeviceLat { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeviceLon { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeviceAppName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeviceClientIp { get; set; }

        /// <summary>
        /// الگوریتم کلید
        /// </summary>
        public string Algorithm { get; set; }

        #endregion

        #region SignInWithSign

        /// <summary>
        /// کلید
        /// </summary>
        public string KeyId { get; set; }

        /// <summary>
        /// وضعیت
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// آدرس بازگشتی
        /// </summary>
        public string RedirectUri { get; set; }

        /// <summary>
        /// آدرس ارسال پاسخ
        /// </summary>
        public string CallbackUri { get; set; }

        /// <summary>
        /// نوع اطلاعات درخواستی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ResponseType { get; set; }

        /// <summary>
        /// اسکوپ
        /// </summary>
        public string Scope { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identity { get; set; }

        /// <summary>
        /// نوع شناسه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentityType { get; set; }

        /// <summary>
        /// کد تایید
        /// </summary>
        public string CodeChallenge { get; set; }

        /// <summary>
        /// نحوه دریافت کد تایید
        /// </summary>
        public string CodeChallengeMethod { get; set; }

        /// <summary>
        /// معرف
        /// </summary>
        public string Referrer { get; set; }

        /// <summary>
        /// نوع معرف
        /// </summary>
        public string ReferrerType { get; set; }

        /// <summary>
        /// نحوه ی دریافت لینک لاگین
        /// </summary>
        public string LinkDeliveryType { get; set; }

        /// <summary>
        /// آدرس بازگشت
        /// </summary>
        public string DisContinueUrl { get; set; }

        /// <summary>
        /// آدرس بازیابی رمز عبور
        /// </summary>
        public string ResetPasswordUrl { get; set; }

        #endregion
    }
}