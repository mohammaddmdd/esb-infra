using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.DoPayment.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
       
        public string CustomerNumber { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string TransactionId { get; set; }
        public string SourceDepositCommission { get; set; }
        public string DiscountPercent { get; set; }
        public string BillNumber { get; set; }
        public string Description { get; set; }

    }
}
