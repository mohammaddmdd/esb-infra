using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.GSB.Shahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResultData
    {
        public string Result { get; set; }

        public string RequestId { get; set; }

        public long? Response { get; set; }

        public string Comment { get; set; }

        public string Id { get; set; }

        public string TraceId { get; set; }

        public static ResultData CreateSuccess(ResponseData data, string requestId, string traceId = null)
        {
            if (data is null || string.IsNullOrWhiteSpace(requestId))
                return null;

            return new ResultData
            {
                Result = data.Result,
                RequestId = requestId,
                Response = data.Response,
                Comment = data.Comment,
                Id = null,
                TraceId = traceId
            };
        }

        public static ResultData CreateUnSuccess(Message message, string requestId, long? response, string traceId = null)
        {
            if (message is null || string.IsNullOrWhiteSpace(requestId) || response is null)
                return null;

            return new ResultData
            {
                Result = message.EnMessage,
                RequestId = requestId,
                Response = response,
                Comment = message.FaMessage,
                Id = null,
                TraceId = traceId
            };
        }
    }
}
