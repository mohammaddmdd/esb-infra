using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.CardChangeState.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }
        internal static OutputRequest Set(InputRequest request)
        {
            if (request == null)
                return null;
            return new OutputRequest
            {
                Trace = request.Trace,
                IranianPaymentAccountReference = request.IranianPAR,
                Status = request.Status
            };
        }
    }
}
