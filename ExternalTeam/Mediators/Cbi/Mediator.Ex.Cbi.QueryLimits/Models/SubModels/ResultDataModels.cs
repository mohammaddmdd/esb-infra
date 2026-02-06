using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Cbi.QueryLimits.Models.SubModels
{
    public interface IResultData { }
    public class SuccessResultData :IResultData
    {
        public bool? Result { get; set; }

        public string Description { get; set; }
        public string TrackingCode { get; set; }

        public static SuccessResultData Set(SuccessResponse response)
        {
            if (response is null)
                return null;

            return new SuccessResultData
            {
                Result = response.Result,
                Description = response.Description,
                TrackingCode = response.TrackingCode,
            };
        }
    }

    public class FailedResultData : IResultData
    {
        public int? Status { get; set; }

        public string Type { get; set; }

        public string Title { get; set; }

        public string TraceId { get; set; }

        public object Errors { get; set; }

        public static FailedResultData Set(FailedResponse response)
        {
            if (response is null)
                return null;

            return new FailedResultData
            {
                Status = response.Status,
                TraceId = response.TraceId,
                Type = response.Type,
                Title = response.Title,
                Errors = response.Errors

            };
        }
    }
}
