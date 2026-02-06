using System.Linq;
using Mediator.Pichak.TransfersChain.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.ResultModels
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response, string traceId)
        {
            return new ResultData
            {
                RequestTraceId = traceId,
                Chain = response.Chain.Select(s => new ResultChain
                {
                    RoleType = s.RoleType,
                    Customers = s.Customers.Select(c => new ResultCustomer
                    {
                        IdCode = c.IdCode,
                        IdType = c.IdType,
                        Name = c.Name,
                        ShahabId = c.ShahabId
                    }).ToList()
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
