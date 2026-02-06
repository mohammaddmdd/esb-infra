using Newtonsoft.Json;

namespace Mediator.In.SSO.InquiryDigitalSignature.Models
{
    public class ResponseModel
    {
        [JsonProperty("rs_code")]
        public int rs_code { get; set; }

        [JsonProperty("tracking_code")]
        public string TrackingCode { get; set; }

        [JsonProperty("Signature")]
        public string Signature { get; set; }

        [JsonProperty("error_message")]
        public ErrorMessage ErrorMessage { get; set; }
        
        [JsonProperty("signers")]
        public List<Signer> Signers { get; set; }
    }

    public class Signer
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
        public string CertificateCaType { get; set; }
        
        [JsonProperty("required")]
        public bool? Required { get; set; }
        
        [JsonProperty("sign_state")]
        public string SignState { get; set; }

        [JsonProperty("create_date")]
        public string CreateDate { get; set; }

        [JsonProperty("last_state_date")]
        public string LastStateDate { get; set; }
    }

    public class ErrorMessage
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("rs_code")]
        public string RsCode { get; set; }
    }
}
