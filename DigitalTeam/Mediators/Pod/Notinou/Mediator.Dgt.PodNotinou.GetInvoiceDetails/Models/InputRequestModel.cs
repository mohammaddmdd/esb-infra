using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceDetails.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long InvoiceId { get; set; }

        /// <summary>
        /// آیا صاحب کسب و کار هستید یا خیر؟
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }
    }
}
