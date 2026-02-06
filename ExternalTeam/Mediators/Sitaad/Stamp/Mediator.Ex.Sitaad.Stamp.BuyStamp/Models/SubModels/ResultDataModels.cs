using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Stamp.BuyStamp.Models.SubModels
{
    public class ResultData
    {
        public bool? ExecutionStatus { get; set; }

        public string ApiGatewayTraceId { get; set; }

        public string TrackingCode { get; set; }

        public bool? ApiGatewayIsSuccess { get; set; }

        public long? ApiGatewayStatusCode { get; set; }

        public List<string> ApiGatewayMessages { get; set; }

        public List<ErrorMessageResult> ErrorMessages { get; set; }

        public List<ApiGatewayDataResult> ApiGatewayData { get; set; }

        public static ResultData Create(Data response, string trackingCode)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                TrackingCode= trackingCode,
                ExecutionStatus = response.ExecutionStatus,
                ApiGatewayTraceId = response.ApiGatewayTraceId,
                ApiGatewayMessages = response.ApiGatewayMessages,
                ApiGatewayIsSuccess = response.ApiGatewayIsSuccess,
                ApiGatewayStatusCode = response.ApiGatewayStatusCode,
                ErrorMessages = response.ErrorMessages.AnyNotNull() ? response.ErrorMessages.Select(ErrorMessageResult.Set).ToList() : null,
                ApiGatewayData = response.ApiGatewayData.AnyNotNull() ? response.ApiGatewayData.Select(ApiGatewayDataResult.Create).ToList() : null,
            };
        }
    }
}
