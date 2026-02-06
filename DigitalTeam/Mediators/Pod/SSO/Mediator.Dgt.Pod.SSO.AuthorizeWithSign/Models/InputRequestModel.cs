using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Models
{
    public class InputRequest
    {
        public string State { get; set; }

        public string RedirectUri { get; set; }

        public string CallbackUri { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ResponseType { get; set; }

        public string Scope { get; set; }

        public string CodeChallenge { get; set; }

        public string CodeChallengeMethod { get; set; }

        public string Referrer { get; set; }

        public string ReferrerType { get; set; }

        public string NationalCode { get; set; }

        public string NationalCodeSerial { get; set; }

        public string Birthdate { get; set; }

        public string LoginAsUserId { get; set; }

        public string LoginAsIdentityType { get; set; }

        public string LoginAsIdentity { get; set; }

        public string LoginAsRelativeNationalCode { get; set; }

        public string LoginAsUsernameChild { get; set; }
    }
}