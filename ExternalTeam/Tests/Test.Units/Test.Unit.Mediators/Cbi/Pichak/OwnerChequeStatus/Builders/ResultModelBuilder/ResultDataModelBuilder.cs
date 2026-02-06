using System.Linq;
using Mediator.Pichak.OwnerChequeStatus.Models.ResultModels;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response, string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId,
                OwnersInfo = response.OwnersInfo.Select(c => new ResultOwnersInfo
                {
                    Bounced = c.Bounced,
                    Cleared = c.Cleared,
                    IdType = c.IdType,
                    IdCode = c.IdCode
                }).ToList(),
                OnGoing = response.OnGoing,
            };
        }

        public ResultData CreateFailed(string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId
            };
        }
    }
}
