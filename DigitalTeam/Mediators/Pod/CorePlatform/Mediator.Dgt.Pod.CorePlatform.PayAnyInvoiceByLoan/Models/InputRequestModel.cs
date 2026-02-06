using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه فاکتور کاربر دیگر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        /// <summary>
        /// شناسه قرارداد تسهیلاتی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ContractId { get; set; }

        /// <summary>
        /// شناسه طرح فروش اقساطی
        /// </summary>
        public string PlanId { get; set; }

        /// <summary>
        /// مبلغ پیش پرداخت	
        /// </summary>
        public string PrimaryAmount { get; set; }

        /// <summary>
        /// شماره وثیقه	
        /// </summary>
        public List<string> AssuranceNumber { get; set; }

        /// <summary>
        /// کد نوع دوره تنفس طرح باز پرداخت
        /// </summary>
        public string BreathingPeriodType { get; set; }

        /// <summary>
        /// تعداد دوره تنفس طرح باز پرداخت
        /// </summary>
        public string BreathingPeriodCount { get; set; }

        /// <summary>
        /// تاریخ جاری
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// امضا
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// شناسه کلید تولید شده
        /// </summary>
        public string KeyId { get; set; }

        /// <summary>
        /// اکسس توکن کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Token { get; set; }
    }
}