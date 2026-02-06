using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseEvent
    {
        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }
    }
}
