using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Models
{
    public class Response
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("errors")]
        public List<ResponseError> Errors { get; set; }
    }

    public class ResponseError
    {
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("referenceName")]
        public string ReferenceName { get; set; }

        [JsonProperty("originalValue")]
        public string OriginalValue { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
    }
}
