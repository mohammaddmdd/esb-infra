using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                Trace = inputRequest.Trace,
                IranianPaymentAccountReference = inputRequest.IranianPAR
            };
        }
    }
}
