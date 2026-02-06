using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sahand.TokenDelete.Models.SubModels
{
    public class ResultData
    {
        public long? Trace { get; set; }

        public long? Status { get; set; }

        public string Description { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public long? TokenRequestorId { get; set; }

        public static SuccessResultData Set(SahandSuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new SuccessResultData
            {
                Status = response.Status,
                Description = response.Description,
                Trace = !string.IsNullOrWhiteSpace(response.Result.Trace) ? response.Result.Trace.ToSafeLong() : null,
                TokenRequestorId = !string.IsNullOrWhiteSpace(response.Result.TokenRequestorId) ? response.Result.TokenRequestorId.ToSafeLong() : null,
            };
        }
    }

    public class FailedResultData : ResultData
    {
        public static FailedResultData Set(string trace, Response response = null)
        {
            return new FailedResultData()
            {
                Trace = trace.ToSafeLong(),
                Status = response?.Status,
                Description = response?.Description,
            };
        }
    }

}
