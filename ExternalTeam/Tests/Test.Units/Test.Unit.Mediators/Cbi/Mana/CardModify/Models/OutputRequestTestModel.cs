using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("trace")]
        public long Trace { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public long Code { get; set; }

        [JsonProperty("encCardnfo")]
        public DigitalEnvelopeTest EncCardnfo { get; set; }

        [JsonProperty("mobileNumber")]
        public long MobileNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("accounts")]
        public string Accounts { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest, DigitalEnvelopeTest envelop)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequestTest
            {
                Accounts = inputRequest.Accounts,
                Code = inputRequest.Code.ToSafeLong(),
                EncCardnfo = envelop,
                FirstName = inputRequest.FirstName,
                Iban = inputRequest.Iban,
                LastName = inputRequest.LastName,
                MobileNumber = inputRequest.MobileNumber.ToSafeLong(),
                PersonType = inputRequest.PersonType,
                State = inputRequest.State,
                Trace = inputRequest.Trace.ToSafeLong()
            };
        }
    }
}
