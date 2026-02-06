using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.Ipg.Calculator.Models
{
    public class InputRequest
    {
        public string TransactionId { get; set; }

        public string SourceCardNumber { get; set; }

        public TransactionKind? TransKind { get; set; }
    }
}
