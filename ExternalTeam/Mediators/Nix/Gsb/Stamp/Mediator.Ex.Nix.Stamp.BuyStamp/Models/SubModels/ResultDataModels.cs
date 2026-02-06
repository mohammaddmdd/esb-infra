using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels
{
    public class ResultData
    {
        public long TrackingCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ApiGatewayDataResult ApiGatewayData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApiGatewayTraceID { get; set; }

        public string TraceId { get; set; }

        public static ResultData Create(Data data, long trackingCode, string traceId = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                TrackingCode = trackingCode,
                ApiGatewayData = data?.ApiGatewayData != null ? ApiGatewayDataResult.Create(data?.ApiGatewayData) : null,
                ApiGatewayTraceID = !string.IsNullOrWhiteSpace(data?.ApiGatewayTraceID) ? data?.ApiGatewayTraceID : null,
                TraceId = traceId
            };
        }
    }
}
