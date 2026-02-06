using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                IssuerNN = inputRequest.IssuerNN,
                IssuerSanaCode = inputRequest.IssuerSanaCode,
                PromissoryId = inputRequest.PromissoryId
            };
        }
    }
}
