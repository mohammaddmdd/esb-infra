using Mediator.Ex.Stamp.BuyStamp.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Stamp.BuyStamp.Models
{
    public class Response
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
        public List<string>? ApiGatewayMessages { get; set; }

        [JsonProperty("apiGatewayData")]
        public List<ApiGatewayData> ApiGatewayDatas { get; set; }
    }
}
