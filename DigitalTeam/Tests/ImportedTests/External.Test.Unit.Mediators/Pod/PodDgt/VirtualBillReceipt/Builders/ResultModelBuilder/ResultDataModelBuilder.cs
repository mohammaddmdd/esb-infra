using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
namespace Test.Unit.Mediators.Pod.PodDgt.VirtualBillReceipt.Builders.ResultModelBuilder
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
