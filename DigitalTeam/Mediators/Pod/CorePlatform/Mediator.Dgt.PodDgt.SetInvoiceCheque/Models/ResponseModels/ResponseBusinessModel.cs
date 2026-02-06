using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResponseModels
{
    public class ResponseBusiness
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumOfProducts { get; set; }

        [JsonProperty("rate")]
        public ResponseRate Rate { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }
    }
}