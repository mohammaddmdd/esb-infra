using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels
{
    public class Data
    {
        [JsonProperty("executionStatus")]
        public bool? ExecutionStatus { get; set; }

        [JsonProperty("errorMessages")]
        public List<ErrorMessage> ErrorMessages { get; set; }

        [JsonProperty("apiGatewayTraceID")]
        public string ApiGatewayTraceID { get; set; }

        [JsonProperty("apiGatewayIsSuccess")]
        public bool? ApiGatewayIsSuccess { get; set; }

        [JsonProperty("apiGatewayStatusCode")]
        public long? ApiGatewayStatusCode { get; set; }

        [JsonProperty("apiGatewayMessages")]
        public List<string> ApiGatewayMessages { get; set; }

        [JsonProperty("apiGatewayData")]
        public ApiGatewayData ApiGatewayData { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatuses { get; set; }
    }
}
