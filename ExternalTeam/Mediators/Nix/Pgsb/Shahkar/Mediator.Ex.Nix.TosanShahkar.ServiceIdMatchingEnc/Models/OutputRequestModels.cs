using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("serviceNumber")]
        public string ServiceNumber { get; set; }

        [JsonProperty("identificationNo")]
        public string IdentificationNo { get; set; }

        [JsonProperty("identificationType")]
        public string IdentificationType { get; set; }

        [JsonProperty("serviceType")]
        public int ServiceType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest,DateTime requestTime, string identificationNo, string serviceNumber,string providerCode)
        {
            if (inputRequest is null)
                return null;
           
            return new OutputRequest
            {
                IdentificationNo = identificationNo,
                ServiceNumber = serviceNumber,
                ServiceType = inputRequest.ServiceType.ToSafeInt(),
                IdentificationType = inputRequest.IdentificationType,
                RequestId = $"{providerCode}{requestTime:yyyyMMddHHmmssffffff}"
            };
        }
    }
}
