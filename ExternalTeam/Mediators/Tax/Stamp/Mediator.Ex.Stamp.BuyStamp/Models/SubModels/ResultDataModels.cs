
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Stamp.BuyStamp.Models.SubModels
{
    public class ResultData
    {
        public string TrackingCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ApiGatewayDataResult> ApiGatewayData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApiGatewayTraceID { get; set; }

        public static ResultData Create(Response response, string trackingCode)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                TrackingCode = trackingCode,
                ApiGatewayData = response.ApiGatewayDatas != null && response.ApiGatewayDatas.Count > 0 ? response.ApiGatewayDatas.Select(ApiGatewayDataResult.Create).ToList() : null,
                ApiGatewayTraceID = !string.IsNullOrWhiteSpace(response.ApiGatewayTraceID) ? response.ApiGatewayTraceID : null
            };
        }
    }
}
