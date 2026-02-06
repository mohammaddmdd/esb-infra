using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// آیا صاحب کسب و کار هستید یا خیر؟
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// تعداد ایتم بازگشتی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// شماره اولین آیتم
        /// </summary>
        public int? Offset { get; set; }
    }
}