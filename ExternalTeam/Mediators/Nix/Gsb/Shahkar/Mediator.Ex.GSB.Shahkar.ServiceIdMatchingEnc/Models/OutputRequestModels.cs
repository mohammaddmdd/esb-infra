using System;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("identificationType")]
        public string IdentificationType { get; set; }

        [JsonProperty("identificationNo")]
        public string IdentificationNo { get; set; }

        [JsonProperty("serviceType")]
        public string ServiceType { get; set; }

        [JsonProperty("serviceNumber")]
        public string ServiceNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest,DateTime requestTime, string identificationNo, string serviceNumber,string providerCode)
        {
            if (inputRequest is null)
                return null;
           
            return new OutputRequest
            {
                IdentificationNo = identificationNo,
                ServiceNumber = serviceNumber,
                ServiceType = inputRequest.ServiceType,
                IdentificationType = inputRequest.IdentificationType,
                RequestId = $"{providerCode}{requestTime:yyyyMMddHHmmssffffff}"
            };
        }
    }
}
