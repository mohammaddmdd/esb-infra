using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Insurance.InquirySalesTransaction.Models
{
    public class ResponseModelTest
    {
       
        public string TransactionDate { get; set; }
        public TransactionState State { get; set; }
        public string ResponseBody { get; set; }
    }
}