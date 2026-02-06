using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

public class DataResponse
{
    [JsonProperty("executionStatus")]
    public bool? ExecutionStatus { get; set; }

    //[JsonProperty("errorMessages")]
    //public List<errorMessageResponse> ErrorMessages { get; set; }

    [JsonProperty("apiGatewayData")]
    public ApiGatewayDataResponse ApiGatewayData { get; set; }

    [JsonProperty("apiGatewayTraceID")]
    public string ApiGatewayTraceId { get; set; }

    [JsonProperty("apiGatewayIsSuccess")]
    public bool? ApiGatewayIsSuccess { get; set; }

    [JsonProperty("apiGatewayStatusCode")]
    public long? ApiGatewayStatusCode { get; set; }

    [JsonProperty("apiGatewayMessages")]
    public List<string> ApiGatewayMessages { get; set; }
}
