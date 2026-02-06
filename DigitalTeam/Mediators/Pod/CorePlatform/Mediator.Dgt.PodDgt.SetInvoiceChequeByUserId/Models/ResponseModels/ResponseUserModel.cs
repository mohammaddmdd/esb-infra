using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels
{
    public class ResponseUser
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }
    }
}