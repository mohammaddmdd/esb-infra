using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Stamp.OfflineRevokeInquiry.Models.SubModels
{
    public class SiraadResultData
    {
        public bool? ExecutionStatus { get; set; }

        public List<ErrorMessageResponse> ErrorMessages { get; set; }

        public List<ResultDetailResponse> ApiGatewayData { get; set; }

        public string ApiGatewayTraceId { get; set; }

        public bool? ApiGatewayIsSuccess { get; set; }

        public long? ApiGatewayStatusCode { get; set; }

        public List<string> ApiGatewayMessages { get; set; }
    }

    public class ResultData
    {
        public bool? ExecutionStatus { get; set; }

        public List<ErrorMessageResult> ErrorMessages { get; set; }

        public List<ResultDetailResult> ApiGatewayData { get; set; }

        public string ApiGatewayTraceId { get; set; }

        public bool? ApiGatewayIsSuccess { get; set; }

        public long? ApiGatewayStatusCode { get; set; }

        public List<string> ApiGatewayMessages { get; set; }

        public static ResultData Create(SiraadResultData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                ExecutionStatus = response.ExecutionStatus,
                ErrorMessages = response.ErrorMessages.AnyNotNull() ? response.ErrorMessages.Select(ErrorMessageResult.Set).ToList() : null,
                ApiGatewayData = response.ApiGatewayData.AnyNotNull() ? response.ApiGatewayData.Select(ResultDetailResult.Set).ToList() : null,
                ApiGatewayTraceId = response.ApiGatewayTraceId,
                ApiGatewayIsSuccess = response.ApiGatewayIsSuccess,
                ApiGatewayStatusCode = response.ApiGatewayStatusCode,
                ApiGatewayMessages = response.ApiGatewayMessages
            };
        }
    }
}
