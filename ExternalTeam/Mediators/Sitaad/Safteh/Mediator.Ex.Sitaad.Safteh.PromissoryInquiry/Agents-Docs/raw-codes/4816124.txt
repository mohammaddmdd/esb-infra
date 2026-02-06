using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null)
                return null;
            return new OutputRequest
            {
                IssuerNN = input.IssuerNN,
                PromissoryId = input.PromissoryId
            };
        }
    }
}
