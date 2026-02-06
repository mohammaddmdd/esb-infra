using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.StateInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                IssuerNN = inputRequest.IssuerNN,
                PromissoryId = inputRequest.PromissoryId               
            };
        }
    }
}
