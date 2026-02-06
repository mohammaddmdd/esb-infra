using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels
{
    public abstract class ResponseBaseInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
