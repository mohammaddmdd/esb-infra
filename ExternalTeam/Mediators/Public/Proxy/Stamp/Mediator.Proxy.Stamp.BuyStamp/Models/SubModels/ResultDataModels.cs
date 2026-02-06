using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Stamp.BuyStamp.Models.SubModels
{
    public class SiraadResultData
    {
        public bool? ExecutionStatus { get; set; }

        public string ApiGatewayTraceId { get; set; }

        public string TrackingCode { get; set; }

        public bool? ApiGatewayIsSuccess { get; set; }

        public long? ApiGatewayStatusCode { get; set; }

        public List<string> ApiGatewayMessages { get; set; }

        public List<ErrorMessageResponse> ErrorMessages { get; set; }

        public List<ApiGatewayDataResponse> ApiGatewayData { get; set; }
    }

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

        public static ResultData Create(SiraadResultData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                TrackingCode = response.TrackingCode,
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
