using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه یکتای درخواست
        /// </summary>
        public long? UniqueNumber { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "IsIBAN=>1194")]
        public string Iban { get; set; }

        /// <summary>
        /// بازه تاریخ ایجاد
        /// </summary>
        public InputDateRange CreateDateRange { get; set; }

        /// <summary>
        /// وضعیت
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// زمان پایان ارسال گزارش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int PageNumber { get; set; }

        /// <summary>
        /// تعداد ایتم های قابل نمایش در
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::2500)=>1194")]
        public int PageSize { get; set; }
    }
}
