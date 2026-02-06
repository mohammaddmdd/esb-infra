
namespace Mediator.Pichak.FollowUpInquiry.Models.SubModels
{
    public interface IResultData
    {}

    public class SuccessResultData : IResultData
    {

        public string RequestTraceId { get; set; }
        public string Duration { get; set; }

        public int? ResultType { get; set; }

        public string RequestDate { get; set; }

        public string RequestTime { get; set; }

        public string Result { get; set; }

        internal static SuccessResultData Set(SuccessResponse response, string traceId)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestTraceId = traceId,
                Result = response.Result,
                Duration = response.Duration,
                ResultType = response.ResultType,
                RequestDate = response.RequestDate,
                RequestTime = response.RequestTime,
            };
        }

    }

    public class UnSuccessResultData : IResultData 
    {
        public string RequestTraceId { get; set; }

        internal static UnSuccessResultData Set(string traceId)
        {
            return new UnSuccessResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
