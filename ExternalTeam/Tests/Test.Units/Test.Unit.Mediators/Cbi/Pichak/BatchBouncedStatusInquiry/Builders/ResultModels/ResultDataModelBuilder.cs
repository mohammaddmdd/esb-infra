using System.Linq;
using Mediator.Pichak.BatchBouncedStatusInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.BatchBouncedStatusInquiry.Builders.ResultModels
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response, string traceId)
        {            
            return new ResultData
            {
                RequestTraceId = traceId,
                CustomerInfo = response.CustomerInfo.Select(s => new ResultCustomerInfo
                {
                    Bounced = new ResultBounced { Sum = s.Bounced.Sum },
                    Cleared = new ResultCleared { Sum = s.Cleared.Sum },
                    OnGoing = new ResultOnGoing { Sum = s.OnGoing.Sum },
                    Customer = new ResultCustomer { IdCode = s.Customer.IdCode, IdType = s.Customer.IdType }
                }).ToList()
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
