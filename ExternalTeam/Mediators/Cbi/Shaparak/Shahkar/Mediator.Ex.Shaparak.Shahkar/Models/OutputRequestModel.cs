using Newtonsoft.Json;

namespace Mediator.Ex.Shaparak.Shahkar.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("serviceNumber")]
        public string ServiceNumber { get; set; }

        [JsonProperty("serviceType")]
        public int ServiceType { get; set; }

        [JsonProperty("identificationType")]
        public int IdentificationType { get; set; }

        [JsonProperty("identificationNo")]
        public string IdentificationNo { get; set; }

        internal static OutputRequest Set(InputRequest requestModel,string requestId)
        {
            if (requestModel == null)
                return null;

            return new OutputRequest
            {
                RequestId = requestId,
                ServiceNumber = requestModel.ServiceNumber,
                ServiceType = requestModel.ServiceType,
                IdentificationNo = requestModel.IdentificationNo,
                IdentificationType = requestModel.IdentificationType
            };
        }
    }
}
