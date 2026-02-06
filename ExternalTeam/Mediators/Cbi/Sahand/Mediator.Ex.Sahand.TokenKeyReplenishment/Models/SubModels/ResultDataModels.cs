using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Models.SubModels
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

        public string NextSessionKey { get; set; }

        public DigitalEnvelope EncSukSet { get; set; }

        public static SuccessResultData Set(SahandSuccessResponse response)
        {
            if (response?.Result is null)
                return null;

            return new SuccessResultData
            {
                Status = response.Status,
                Trace = response.Result.Trace,
                Description = response.Description,
                TokenRequestorId = response.Result.TokenRequestorId,                
                NextSessionKey = Convert.ToBase64String(response.Result.NextSessionKey.ConvertToBytes()),
                EncSukSet = response.Result.EncSukSet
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
