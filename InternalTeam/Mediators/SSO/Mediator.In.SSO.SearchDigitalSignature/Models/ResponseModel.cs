using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.SSO.SearchDigitalSignature.Models
{
    public class ResponseModel
    {
        [JsonProperty("error_message")]
        public ErrorMessage ErrorMessage { get; set; }

        [JsonProperty("rs_code")]
        public string RSCode { get; set; }

        [JsonProperty("signature")]
        public string Signature { get; set; }

        [JsonProperty("signs")]
        public List<Signer> Signs { get; set; }

    }


    public class Signer
    {
        [JsonProperty("request_id")]
        public string RequestId { get; set; }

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

        [JsonProperty("sign_state")]
        public string SignState { get; set; }

        [JsonProperty("create_date")]
        public string CreateDate { get; set; }

        [JsonProperty("last_state_date")]
        public string LastStateDate { get; set; }
        
        [JsonProperty("data_to_be_signed")]
        public string DataToBeSigned { get; set;}
       
        [JsonProperty("data_to_be_displayed")]
        public string DataToBeDisplayed {get; set;}
        
        [JsonProperty("cms_mode")]
        public string CmsMode {get; set;}
        
        [JsonProperty("hash_algorithm")]
        public string HashAlgorithm {get; set;}
        
        [JsonProperty("media_type")]
        public string MediaType {get; set;}
        
        [JsonProperty("raz_profile")]
        public string RazProfile  {get; set; }

        [JsonProperty("params")]
        public Dictionary<string, string> Params { get; set; }
    }

    public class ErrorMessage
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}