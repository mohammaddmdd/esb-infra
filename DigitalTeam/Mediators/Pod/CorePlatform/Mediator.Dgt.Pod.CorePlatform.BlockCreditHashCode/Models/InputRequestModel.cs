using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره موبایل
        /// </summary>
        public string CellPhoneNumber { get; set; }

        /// <summary>
        /// کدملی
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        ///نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شناسه کسب و کارهای مجاز جهت استفاده
        /// </summary>
        public List<string> BusinessIds { get; set; }

        /// <summary>
        /// کد حساب‌های مجاز جهت استفاده
        /// </summary>
        public List<string> GuildCodes { get; set; }

        /// <summary>
        /// شناسه محصولات مجاز جهت استفاده
        /// </summary>
        public List<string> ProductIds { get; set; }

        /// <summary>
        /// تاریخ پایان مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string EndDate { get; set; }

        /// <summary>
        /// استفاده از کارت پادی
        /// </summary>
        public bool? CanUseForCms { get; set; }

        /// <summary>
        /// نام مسدودی
        /// </summary>
        public string Name { get; set; }
    }
}
