using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseRedirectUri
    {
        [JsonProperty("redirectUri")]
        public string RedirectUri { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }
}
