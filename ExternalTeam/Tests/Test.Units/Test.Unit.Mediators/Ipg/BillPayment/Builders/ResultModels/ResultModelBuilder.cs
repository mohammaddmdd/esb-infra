using System.Linq;
using Mediator.Ipg.BillPayment.Models;

namespace Test.Unit.Mediators.Ipg.BillPayment.Builders.ResultModels
{
    public class ResultModelBuilder
    {
        public Result Create(BillPaymentActionResult response)
        {
            return new Result
            {
                RefrenceNumber = response.RefrenceNumber,
                SeqNumber = response.SeqNumber,
                TransDate = response.TransDate
            };
        }
    }
}
