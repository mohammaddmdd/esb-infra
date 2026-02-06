using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models.SubModels
{
    public class Data
    {
        [JsonProperty("executionStatus")]
        public bool? ExecutionStatus { get; set; }

        [JsonProperty("errorMessages")]
        public List<ErrorMessageResponse> ErrorMessages { get; set; }

        [JsonProperty("apiGatewayTraceID")]
        public string ApiGatewayTraceId { get; set; }

        [JsonProperty("apiGatewayIsSuccess")]
        public bool? ApiGatewayIsSuccess { get; set; }

        [JsonProperty("apiGatewayStatusCode")]
        public long? ApiGatewayStatusCode { get; set; }

        [JsonProperty("apiGatewayMessages")]
        public List<string> ApiGatewayMessages { get; set; }
    }
}
