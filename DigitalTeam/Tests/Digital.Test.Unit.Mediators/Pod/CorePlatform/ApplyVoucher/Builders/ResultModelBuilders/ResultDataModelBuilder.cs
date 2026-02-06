using Mediator.Ex.PodIpg.ApplyVoucher.Models;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.ApplyVoucher.Builders.ResultModelBuilders
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response, ILogger logger)
        {
            ResultData result = new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Invoice = ResultInvoice.Create(response.Invoice, logger)
            };
            return result;
        }
    }
}

