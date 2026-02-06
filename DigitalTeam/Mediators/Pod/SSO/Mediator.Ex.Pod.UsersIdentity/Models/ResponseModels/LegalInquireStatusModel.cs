using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels
{
    public class ResponseLegalInquireStatus
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("lastUpdateTime")]
        public long? LastUpdateTime { get; set; }

        [JsonProperty("inquiryTime")]
        public long? InquiryTime { get; set; }

        [JsonProperty("insertTime")]
        public long? InsertTime { get; set; }

        [JsonProperty("legalAuthority")]
        public string LegalAuthority { get; set; }

        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        [JsonProperty("birthdate")]
        public string BirthDate { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("foreignCode")]
        public string ForeignCode { get; set; }

        [JsonProperty("legalAuthorityResult")]
        public string LegalAuthorityResult { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }

        [JsonProperty("legalImageUrl")]
        public string LegalImageUrl { get; set; }

        [JsonProperty("legalVideoUrl")]
        public string LegalVideoUrl { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("tryCount")]
        public long? TryCount { get; set; }

        [JsonProperty("inquiryTimeShamsi")]
        public string InquiryTimeShamsi { get; set; }

        [JsonProperty("inquiryType")]
        public string InquiryType { get; set; }

        [JsonProperty("insertTimeShamsi")]
        public string InsertTimeShamsi { get; set; }

        [JsonProperty("lastUpdateTimeShamsi")]
        public string LastUpdateTimeShamsi { get; set; }
    }
}
