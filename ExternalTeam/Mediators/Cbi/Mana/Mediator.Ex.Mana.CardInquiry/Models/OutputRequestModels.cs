using Mediator.Ex.Mana.CardInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Mana.CardInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("encCardInfo")]
        public DigitalEnvelope EncCardInfo { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, DigitalEnvelope encCardnfo)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                Trace = inputRequest.Trace,
                EncCardInfo = encCardnfo
            };
        }
    }
}
