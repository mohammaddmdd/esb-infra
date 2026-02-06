using Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GivePaymentInvoiceLinkToUser.Builders.ResultModelBuilders
{
    public class ResultModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}
