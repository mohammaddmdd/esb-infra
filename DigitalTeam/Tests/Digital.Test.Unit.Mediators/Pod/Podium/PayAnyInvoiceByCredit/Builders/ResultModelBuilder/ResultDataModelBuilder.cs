using Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PayAnyInvoiceByCredit.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Count = response.Count,
                ReferenceNumber = response.ReferenceNumber,
                Ott = response.Ott,
                Result = response.Result
            };
        }
    }
}
