using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Ex.Sahand.PaymentAppEnrollment.Models.SubModels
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

        public string NextSessionKey { get; set; }

        public static SuccessResultData Create(SahandSuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new SuccessResultData
            {
                Status = response.Status,
                Description = response.Description,
                Trace = !string.IsNullOrWhiteSpace(response.Result.Trace) ? response.Result.Trace.ToSafeLong() : null,
                TokenRequestorId = !string.IsNullOrWhiteSpace(response.Result.TokenRequestorId) ? response.Result.TokenRequestorId.ToSafeLong() : null,
                NextSessionKey = Convert.ToBase64String(response.Result.NextSessionKey.ConvertToBytes())
            };
        }
    }

    public class FailedResultData : ResultDataBase
    {
        
        public static FailedResultData Create(long trace, Response response = null)
        {
            return new FailedResultData()
            {
                Trace = trace,
                Status = response?.Status,
                Description = response?.Description,
            };
        }
    }
}
