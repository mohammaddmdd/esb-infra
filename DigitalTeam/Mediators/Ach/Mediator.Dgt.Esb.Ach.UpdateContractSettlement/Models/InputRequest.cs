using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Esb.Ach.UpdateContractSettlement.Models
{
    public class InputRequest
    {
        ///
        /// شناسه پذیرندگی
        ///
        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1417")]
        public string MerchantId { get; set; }


        /// <summary>
        /// شماره حساب
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:50)=>1417")]
        public string TerminalId { get; set; }


        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1417")]
        public string Iban { get; set; }


        /// <summary>
        /// کد پاسارگاد
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:2000)=>1417")]
        public string PspCodes { get; set; }


        /// <summary>
        /// وضعیت
        /// </summary>
        public bool? Enable { get; set; }


        /// <summary>
        /// فرمت شرح بند سند
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:2000)=>1417")]
        public string DocItemCommentFormat { get; set; }


        /// <summary>
        /// فرمت شناسه واریز
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:2000)=>1417")]
        public string BillNumberFormat { get; set; }

        //// <summary>
        /// ابتدای تاریخ قرارداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string ApplyDateFrom { get; set; }

        /// <summary>
        /// انتهای تاریخ قرارداد
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string ApplyDateTo { get; set; }

    }
}