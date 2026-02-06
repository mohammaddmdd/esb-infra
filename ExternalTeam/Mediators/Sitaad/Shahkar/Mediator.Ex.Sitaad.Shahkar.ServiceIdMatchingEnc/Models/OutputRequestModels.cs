using System;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models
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

        public static OutputRequest Create(InputRequest inputRequest,string providerCode,DateTime requestTime, string identificationNo, string serviceNumber)
        {
            if (inputRequest is null)
                return null;
           
            return new OutputRequest
            {
                IdentificationNo = identificationNo,
                ServiceNumber = serviceNumber,
                ServiceType = inputRequest.ServiceType,
                IdentificationType = inputRequest.IdentificationType,
                RequestId = $"{providerCode}{requestTime:yyyyMMddHHmmssff}{new Random().Next(1000, 9999)}"
            };
        }
    }
}
