using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        public bool InstantCallback { get; set; }
    }
}
