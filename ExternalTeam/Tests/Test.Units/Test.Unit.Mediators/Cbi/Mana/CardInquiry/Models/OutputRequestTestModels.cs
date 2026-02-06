using Newtonsoft.Json;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("encCardnfo")]
        public DigitalEnvelopeTest EncCardnfo { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest, DigitalEnvelopeTest encCardnfo)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                Trace = inputRequest.Trace.ToSafeLong(),
                EncCardnfo = encCardnfo
            };
        }
    }

    public class CardInfoOutputRequestTest
    {
        [JsonProperty("pan")]
        public long Pan { get; set; }

        public static CardInfoOutputRequestTest Set(string pan)
        {
            if (string.IsNullOrWhiteSpace(pan)) return null;

            return new CardInfoOutputRequestTest()
            {
                Pan = pan.ToSafeLong()
            };
        }
    }
}
