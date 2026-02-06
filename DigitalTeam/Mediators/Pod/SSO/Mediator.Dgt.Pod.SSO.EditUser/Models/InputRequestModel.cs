using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.EditUser.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identity { get; set; }

        /// <summary>
        /// نوع شناسه
        /// </summary>
        public string IdentityType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DeviceUid { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string PreferredUsername { get; set; }

        /// <summary>
        /// نام کاربر جدید
        /// </summary>
        public string GivenName { get; set; }

        /// <summary>
        /// نام خانوادگی کاربر
        /// </summary>
        public string FamilyName { get; set; }

        /// <summary>
        /// شماره همراه کاربر
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// ایمیل کاربر
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// تصویر کاربر
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// اطلاعات اضافه کاربر
        /// </summary>
        public string UserMetadata { get; set; }

        /// <summary>
        /// اطلاعات اضافه	
        /// </summary>
        public string ClientMetadata { get; set; }

        /// <summary>
        /// تصویر امضای کاربر
        /// </summary>
        public string SignatureImage { get; set; }

        /// <summary>
        /// کدملی کاربر
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// کد فراگیر اتباع
        /// </summary>
        public string ForeignCode { get; set; }

        /// <summary>
        /// تاریخ تولد کاربر
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string Birthdate { get; set; }

        /// <summary>
        /// کد بورسی کاربر
        /// </summary>
        public string ExchangeCode { get; set; }

        /// <summary>
        ///  کد سجام کاربر
        /// </summary>
        public string SejamCode { get; set; }

        /// <summary>
        /// سریال کارت ملی کاربر
        /// </summary>
        public string NationalCodeSerial { get; set; }
    }
}