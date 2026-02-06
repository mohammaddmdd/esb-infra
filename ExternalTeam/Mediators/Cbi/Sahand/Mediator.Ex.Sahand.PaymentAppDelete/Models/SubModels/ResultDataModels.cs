using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.PaymentAppDelete.Models.SubModels
{
    public class EsbResultData
    {
        public long? Trace { get; set; }

        public long? Status { get; set; }

        public string Description { get; set; }
    }

    public class SuccessResultData : EsbResultData
    {
        public long? TokenRequestorId { get; set; }

        public List<string> TokenUniqueReferences { get; set; }

        internal static SuccessResultData Set(SuccessResponse response)
        {
            if (response?.SuccesResult is null)
                return null;

            var successResponse = response.SuccesResult;
            return new SuccessResultData
            {
                Status = (long)response.Status,
                Description = response.Description,
                Trace = !string.IsNullOrWhiteSpace(successResponse.Trace) ? successResponse.Trace.ToSafeLong() : null,
                TokenRequestorId = !string.IsNullOrWhiteSpace(successResponse.TokenRequestorId) ? successResponse.TokenRequestorId.ToSafeLong() : null,
                TokenUniqueReferences = successResponse.TokenUniqueReferences
            };
        }
    }

    public class FailedResultData : EsbResultData
    {
        internal static FailedResultData Set(long trace, Response response = null)
        {
            return new FailedResultData()
            {
                Trace = trace,
                Status = (long)response?.Status,
                Description= response?.Description,
            };
        }
    }
}
