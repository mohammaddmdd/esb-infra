using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Ex.Sahand.TokenEnrollment.Models.SubModels
{
    public class ResultDataBase
    {
        public long? Trace { get; set; }

        public long? Status { get; set; }

        public string Description { get; set; }
    }

    public class SuccessResultData : ResultDataBase
    {
        public long? TokenRequestorId { get; set; }
        public string PanUniqueReference { get; set; }
        public string TermsAndConditions { get; set; }
        public string DataValidUntilTimestamp { get; set; }
        public string NextSessionKey { get; set; }

        internal static SuccessResultData Set(SahandSuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new SuccessResultData
            {
                Status = response.Status,
                Description = response.Description,
                Trace = !string.IsNullOrWhiteSpace(response.Result.Trace) ? response.Result.Trace.ToSafeLong() : null,
                TokenRequestorId = !string.IsNullOrWhiteSpace(response.Result.TokenRequestorId) ? response.Result.TokenRequestorId.ToSafeLong() : null,
                TermsAndConditions = response.Result.TermsAndConditions,
                PanUniqueReference=response.Result.PanUniqueReference,  
                DataValidUntilTimestamp= response.Result.DataValidUntilTimestamp,
                NextSessionKey= Convert.ToBase64String(response.Result.NextSessionKey.ConvertToBytes())
            };

    }
    }

    public class FailedResultData : ResultDataBase
    {
        internal static FailedResultData Set(string trace, SahandResponse response = null)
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
