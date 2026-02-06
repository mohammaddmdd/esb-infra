using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.SSO.DigitalSignatureRequest.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DataToBeSigned { get; set; }
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        public bool InstantCallback { get; set; }
        public string ClientId { get; set; }
        public string Provider { get; set; }
        public string MediaType { get; set; }
        public string CertificateType { get; set; }
        public string CmsMode { get; set; }
        public string HashAlgorithm { get; set; }
        public List<InputSigner> Signers { get; set; }
        public int? MinimumRequiredSigner { get; set; }
        public bool? Notify { get; set; }
        public string MobileNumber { get; set; }
        public bool? Required{ get; set; }

        public Dictionary<string, string> Params { get; set; }
    }

    public class InputSigner
    {
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string Provider { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
        public string MobileNumber { get; set; }
        public string CertificateType { get; set; }
        public bool? Required { get; set; }
    }

    public class OutputRequestSigner
    {
        [JsonProperty("owner")]
        public string Owner { get; set; }
        [JsonProperty("holder")]
        public string Holder { get; set; }
        [JsonProperty("provider")]
        public string Provider { get; set; }
        [JsonProperty("certificate_profile_type_id")]
        public string CertificateProfileTypeId { get; set; }
        [JsonProperty("certificate_alias")]
        public string CertificateAlias { get; set; }
        [JsonProperty("mobile_number")]
        public string MobileNumber { get; set; }
        [JsonProperty("certificate_ca_type")]
        public string CertificateType { get; set; }
        [JsonProperty("required")]
        public bool? Required { get; set; }
    }
}
