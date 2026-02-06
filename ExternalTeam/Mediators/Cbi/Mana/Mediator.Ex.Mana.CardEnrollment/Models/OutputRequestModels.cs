using Mediator.Ex.Mana.CardEnrollment.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Mana.CardEnrollment.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("encCardInfo")]
        public DigitalEnvelope EncCardInfo { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("accounts")]
        public string Accounts { get; set; }

        public static OutputRequest Create(InputRequest input, DigitalEnvelope encCardInfo)
        {
            if (input == null) return null;

            return new OutputRequest
            {
                Code = input.Code,
                Trace = input.Trace,
                EncCardInfo = encCardInfo,
                LastName = input.LastName,
                FirstName = input.FirstName,
                PersonType = input.PersonType,
                MobileNumber = !string.IsNullOrWhiteSpace(input.MobileNumber) ? input.MobileNumber?.ToSafeLong().ToSafeString() : string.Empty,
                Iban = !string.IsNullOrWhiteSpace(input.Iban) ? input.Iban : string.Empty,
                Accounts = !string.IsNullOrWhiteSpace(input.Accounts) ? input.Accounts : string.Empty,
            };
        }
    }
}
