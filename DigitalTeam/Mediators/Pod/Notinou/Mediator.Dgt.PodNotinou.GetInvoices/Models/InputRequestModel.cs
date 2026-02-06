using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.GetInvoices.Models
{
    internal class InputRequest
    {
        /// <summary>
        ///شناسه پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }


        /// <summary>
        /// شناسه فاکتور
        /// </summary>
        public long? InvoiceId { get; set; }

        /// <summary>
        /// شناسه درخواست
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        /// شناسه تتنظیمات فاکتور
        /// </summary>
        public long? InvoiceSettingId { get; set; }

        /// <summary>
        /// آیا صاحب کسب و کار هستید یا خیر؟
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// تعداد آیتم ها بازگشت داده شده در پاسخ
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// شماره صفحه در پارامترهای صفحه بندی
        /// </summary>
        public int? Offset { get; set; }
    }
}