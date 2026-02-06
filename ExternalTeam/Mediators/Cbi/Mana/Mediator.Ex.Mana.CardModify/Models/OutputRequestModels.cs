using Mediator.Ex.Mana.CardModify.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Mana.CardModify.Models
{
    public class OutputRequest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("encCardInfo")]
        public DigitalEnvelope EncCardInfo { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("accounts")]
        public string Accounts { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, DigitalEnvelope encryptedCardInfo)
        {
            if (inputRequest == null)
                return null;
            return new OutputRequest
            {
                MobileNumber = !string.IsNullOrWhiteSpace(inputRequest.MobileNumber) ? inputRequest.MobileNumber?.ToSafeLong().ToSafeString() : string.Empty,
                Accounts = !string.IsNullOrWhiteSpace(inputRequest.Accounts) ? inputRequest.Accounts : string.Empty,
                Iban = !string.IsNullOrWhiteSpace(inputRequest.Iban) ? inputRequest.Iban : string.Empty,
                PersonType = inputRequest.PersonType,
                FirstName = inputRequest.FirstName,
                LastName = inputRequest.LastName,
                EncCardInfo = encryptedCardInfo,
                State = inputRequest.State,
                Trace = inputRequest.Trace,
                Code = inputRequest.Code,
            };
        }
    }
}
