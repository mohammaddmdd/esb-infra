using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,

            };
        }
    }
}
