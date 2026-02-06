using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// انتخاب از بین تنظیمات فاکتور ایجاد شده در سامانه توسط ادمین
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long InvoiceSettingId { get; set; }

        /// <summary>
        /// شناسه مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه مشتری
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه مشتری
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// تاریخ شروع بازه کارمزد
        /// </summary>
        public string FromDate { get; set; }

        /// <summary>
        /// نوع محاسبه کارمزد
        /// </summary>
        public string TimeType { get; set; }

        /// <summary>
        /// تاریخ پایان بازه محاسبه کارمزد
        /// </summary>
        public string ToDate { get; set; }
    }
}