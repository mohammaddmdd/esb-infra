using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.CardTokensInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        { 
            if(inputRequest == null) return null;

            return new OutputRequest
            {
                Trace= inputRequest.Trace,
                IranianPaymentAccountReference=inputRequest.IranianPAR
            };
        }
    }
}
