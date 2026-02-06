using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("encCardnfo")]
        public DigitalEnvelopeTest EncCardnfo { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public long Code { get; set; }

        [JsonProperty("mobileNumber")]
        public long MobileNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("accounts")]
        public string Accounts { get; set; }

        public static OutputRequestTest Set(InputRequestTest input, DigitalEnvelopeTest encCardInfo)
        {
            if (input == null) return null;

            return new OutputRequestTest
            {
                Trace = input.Trace.ToSafeLong(),
                EncCardnfo = encCardInfo,
                FirstName = input.FirstName,
                LastName = input.LastName,
                PersonType = input.PersonType,
                Code = input.Code.ToSafeLong(),
                MobileNumber = input.MobileNumber.ToSafeLong(),
                Iban = input.Iban,
                Accounts = input.Accounts,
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
