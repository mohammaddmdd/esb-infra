using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models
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
        /// کد ملی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string NationalCode { get; set; }

        /// <summary>
        /// شناسه فعالیت کارگزاری
        /// </summary>
        public string ActionNumber { get; set; }

        /// <summary>
        /// شناسه یکتای کارگزاری
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? Action { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// بازه تاریخ ایجاد
        /// </summary>
        public InputDateRange CreateDateRange { get; set; }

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
