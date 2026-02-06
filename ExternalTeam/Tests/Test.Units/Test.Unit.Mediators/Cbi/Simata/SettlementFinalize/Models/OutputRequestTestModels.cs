using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("signedPdf")]
        public string SignedPdf { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = inputRequest.SignedPdf
            };
        }
    }
}
